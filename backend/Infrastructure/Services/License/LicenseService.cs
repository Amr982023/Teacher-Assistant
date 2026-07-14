using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Application.ServicesInterfaces;
using Microsoft.Win32;

namespace Infrastructure.Services.License
{
    /// <summary>
    /// Offline machine-locked license activation: binds a single master serial
    /// (issued by Novexus Solutions) to this machine's network adapter MAC
    /// address(es) plus its motherboard serial number, so the activation
    /// survives NIC swaps/docking but not a full hardware migration.
    /// The resulting HMAC token is stored in the Windows registry.
    /// On non-Windows hosts (e.g. during development on Linux/macOS) license
    /// enforcement is disabled so the API remains usable for local testing.
    /// </summary>
    public class LicenseService : ILicenseService
    {
        private const string MasterSerial = "NVXS-2026-CENTERAPP-TEACHER-ASSIST";
        private const string RegistryPath = @"SOFTWARE\NovexusSolutions\CenterApp";
        private const string RegistryKey = "LicenseToken";
        private const string RegistryIdsKey = "LicenseIds";

        private static readonly NetworkInterfaceType[] PhysicalTypes =
        {
            NetworkInterfaceType.Ethernet,
            NetworkInterfaceType.Wireless80211,
            NetworkInterfaceType.FastEthernetT,
            NetworkInterfaceType.FastEthernetFx,
            NetworkInterfaceType.GigabitEthernet,
        };

        public bool ValidateAndActivate(string enteredSerial)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return true; // no registry to persist to outside Windows — treat dev hosts as activated

            if (string.IsNullOrWhiteSpace(enteredSerial)) return false;
            if (!string.Equals(enteredSerial.Trim(), MasterSerial, StringComparison.Ordinal))
                return false;

            var ids = GetAllHardwareIds();
            if (ids.Count == 0) return false;

            var combinedKey = string.Join(",", ids.OrderBy(m => m));
            var token = ComputeToken(combinedKey, MasterSerial);

            StoreToken(token, ids);
            return true;
        }

        public bool IsActivated()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return true;

            var stored = ReadToken();
            var storedIds = ReadIds();

            if (string.IsNullOrEmpty(stored) || storedIds.Count == 0)
                return false;

            var combinedKey = string.Join(",", storedIds.OrderBy(m => m));
            var expected = ComputeToken(combinedKey, MasterSerial);
            if (!string.Equals(stored, expected, StringComparison.OrdinalIgnoreCase))
                return false;

            var currentIds = GetAllHardwareIdsWithRetry();
            return currentIds.Any(id => storedIds.Contains(id, StringComparer.OrdinalIgnoreCase));
        }

        public string GetMachineFingerprint()
            => GetAllHardwareIds().FirstOrDefault() ?? "NO-HARDWARE-ID-FOUND";

        private static List<string> GetAllHardwareIdsWithRetry()
        {
            for (int attempt = 0; attempt < 3; attempt++)
            {
                var ids = GetAllHardwareIds();
                if (ids.Count > 0) return ids;
                Thread.Sleep(500);
            }
            return GetAllHardwareIds();
        }

        private static List<string> GetAllHardwareIds()
        {
            var ids = new List<string>();
            ids.AddRange(GetAllPhysicalMacs());

            var boardSerial = GetMotherboardSerial();
            if (!string.IsNullOrWhiteSpace(boardSerial) &&
                !boardSerial.Equals("0", StringComparison.OrdinalIgnoreCase) &&
                !boardSerial.Contains("None", StringComparison.OrdinalIgnoreCase) &&
                !boardSerial.Contains("Default", StringComparison.OrdinalIgnoreCase))
            {
                ids.Add(boardSerial);
            }

            return ids.Distinct().ToList();
        }

        private static List<string> GetAllPhysicalMacs()
        {
            try
            {
                return NetworkInterface.GetAllNetworkInterfaces()
                    .Where(n =>
                        PhysicalTypes.Contains(n.NetworkInterfaceType) &&
                        !n.Description.Contains("Virtual", StringComparison.OrdinalIgnoreCase) &&
                        !n.Description.Contains("VPN", StringComparison.OrdinalIgnoreCase) &&
                        !n.Description.Contains("Hyper-V", StringComparison.OrdinalIgnoreCase) &&
                        !n.Description.Contains("VMware", StringComparison.OrdinalIgnoreCase) &&
                        !n.Description.Contains("VirtualBox", StringComparison.OrdinalIgnoreCase))
                    .Select(n => n.GetPhysicalAddress().ToString())
                    .Where(m => !string.IsNullOrEmpty(m) && m != "000000000000")
                    .Distinct()
                    .ToList();
            }
            catch
            {
                return new List<string>();
            }
        }

        private static string? GetMotherboardSerial()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return null;
            try
            {
                using var searcher = new System.Management.ManagementObjectSearcher(
                    "SELECT SerialNumber FROM Win32_BaseBoard");
                foreach (var obj in searcher.Get())
                {
                    var serial = obj["SerialNumber"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(serial))
                        return serial.Trim();
                }
            }
            catch { /* WMI can be restricted in some environments — ignore */ }
            return null;
        }

        private static string ComputeToken(string data, string serial)
        {
            var key = Encoding.UTF8.GetBytes(serial);
            var bytes = Encoding.UTF8.GetBytes(data);
            using var hmac = new HMACSHA256(key);
            return Convert.ToHexString(hmac.ComputeHash(bytes));
        }

        private static void StoreToken(string token, List<string> ids)
        {
            using var key = Registry.LocalMachine.CreateSubKey(RegistryPath, true);
            key?.SetValue(RegistryKey, token, RegistryValueKind.String);
            key?.SetValue(RegistryIdsKey, string.Join(",", ids), RegistryValueKind.String);
        }

        private static string? ReadToken()
        {
            using var key = Registry.LocalMachine.OpenSubKey(RegistryPath);
            return key?.GetValue(RegistryKey) as string;
        }

        private static List<string> ReadIds()
        {
            using var key = Registry.LocalMachine.OpenSubKey(RegistryPath);
            var raw = key?.GetValue(RegistryIdsKey) as string;
            return string.IsNullOrEmpty(raw) ? new List<string>() : raw.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
        }
    }
}
