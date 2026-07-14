namespace Application.ServicesInterfaces
{
    public record LicenseStatusDto(bool IsActivated, string MachineFingerprint);

    public interface ILicenseService
    {
        bool ValidateAndActivate(string enteredSerial);
        bool IsActivated();
        string GetMachineFingerprint();
    }
}
