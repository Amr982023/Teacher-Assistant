using System.Threading;
using System.Threading.Tasks;

namespace Application.ServicesInterfaces
{
    public interface IDatabaseBackupService
    {
        /// <returns>Full path of the created .bak file, or "" if skipped (already backed up recently).</returns>
        Task<string> CreateBackupAsync(CancellationToken ct = default);
        Task<int> ApplyRetentionPolicyAsync(CancellationToken ct = default);
        System.Collections.Generic.IReadOnlyList<BackupFileInfo> ListBackups();
    }

    public record BackupFileInfo(string FileName, long SizeBytes, System.DateTime CreatedAtUtc);
}
