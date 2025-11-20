using MediatR;

namespace SalesSystem.Application.Features.Backup.Commands.CreateBackup
{
    public class CreateBackupCommand : IRequest<string>
    {
        public string BackupName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IncludeData { get; set; } = true;
        public bool IncludeFiles { get; set; } = false;
    }
}