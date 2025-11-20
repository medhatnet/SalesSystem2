using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using SalesSystem.Application.Interfaces;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;


namespace SalesSystem.Application.Features.Backup.Commands.CreateBackup
{
    public class CreateBackupCommandHandler : IRequestHandler<CreateBackupCommand, string>
    {
        private readonly IApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public CreateBackupCommandHandler(IApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<string> Handle(CreateBackupCommand request, CancellationToken cancellationToken)
        {
            var backupDir = Path.Combine(Directory.GetCurrentDirectory(), "Backups");
            if (!Directory.Exists(backupDir))
            {
                Directory.CreateDirectory(backupDir);
            }

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var backupFileName = $"Backup_{timestamp}_{request.BackupName}.bak";
            var backupPath = Path.Combine(backupDir, backupFileName);

            // إنشاء نسخة احتياطية من قاعدة البيانات
            await CreateDatabaseBackup(backupPath);

            // حفظ معلومات النسخة الاحتياطية
            var backupInfo = new
            {
                BackupName = request.BackupName,
                FileName = backupFileName,
                FilePath = backupPath,
                Description = request.Description,
                CreatedAt = DateTime.Now,
                Size = new FileInfo(backupPath).Length,
                IncludeData = request.IncludeData,
                IncludeFiles = request.IncludeFiles
            };

            var backupInfoPath = Path.Combine(backupDir, $"BackupInfo_{timestamp}.json");
            await File.WriteAllTextAsync(backupInfoPath,
                System.Text.Json.JsonSerializer.Serialize(backupInfo, new System.Text.Json.JsonSerializerOptions
                {
                    WriteIndented = true
                }));

            return backupPath;
        }

        private async Task CreateDatabaseBackup(string backupPath)
        {
            var connectionString = _context.GetConnectionString();
            using var connection = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
            await connection.OpenAsync();

            var backupCommand = $@"
                BACKUP DATABASE [{connection.Database}] 
                TO DISK = '{backupPath}'
                WITH FORMAT, MEDIANAME = 'SalesSystemBackup', NAME = 'Full Backup of SalesSystem';";

            using var command = new Microsoft.Data.SqlClient.SqlCommand(backupCommand, connection);
            await command.ExecuteNonQueryAsync();
        }
    }
}