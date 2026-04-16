using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace BucolFramework
{
    public class DatabaseAutoSetup
    {
        private readonly IConfiguration _configuration;

        public DatabaseAutoSetup(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task EnsureDatabaseSetupAsync()
        {
            var connectionString = _configuration.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            var builder = new SqlConnectionStringBuilder(connectionString);
            var databaseName = builder.InitialCatalog;
            var masterConnectionString = connectionString.Replace($"Initial Catalog={databaseName}", "Initial Catalog=master");

            await CreateDatabaseIfNotExistsAsync(masterConnectionString, databaseName);
            await CreateTableIfNotExistsAsync(connectionString);
            await CreateStoredProceduresAsync(connectionString);
        }

        private async Task CreateDatabaseIfNotExistsAsync(string masterConnectionString, string databaseName)
        {
            using var connection = new SqlConnection(masterConnectionString);
            await connection.OpenAsync();

            using var checkCmd = new SqlCommand($"SELECT database_id FROM sys.databases WHERE name = '{databaseName}'", connection);
            var result = await checkCmd.ExecuteScalarAsync();

            if (result == null)
            {
                using var createCmd = new SqlCommand($"CREATE DATABASE [{databaseName}]", connection);
                await createCmd.ExecuteNonQueryAsync();
            }
        }

        private async Task CreateTableIfNotExistsAsync(string connectionString)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            // Create table if it doesn't exist
            var createSql = @"
                IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Staff')
                BEGIN
                    CREATE TABLE [dbo].[Staff]
                    (
                        [StaffId] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                        [StaffName] NVARCHAR(200) NOT NULL,
                        [ContactNumber] NVARCHAR(50) NULL,
                        [Address] NVARCHAR(500) NULL,
                        [Position] NVARCHAR(100) NULL
                    );
                END";

            using (var command = new SqlCommand(createSql, connection))
                await command.ExecuteNonQueryAsync();

            // Add Address column if missing (table may have been created without it)
            var addAddressSql = @"
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Staff') AND name = 'Address')
                BEGIN
                    ALTER TABLE [dbo].[Staff] ADD [Address] NVARCHAR(500) NULL;
                END";

            using (var command = new SqlCommand(addAddressSql, connection))
                await command.ExecuteNonQueryAsync();

            // Add Position column if missing
            var addPositionSql = @"
                IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Staff') AND name = 'Position')
                BEGIN
                    ALTER TABLE [dbo].[Staff] ADD [Position] NVARCHAR(100) NULL;
                END";

            using (var command = new SqlCommand(addPositionSql, connection))
                await command.ExecuteNonQueryAsync();

            // Drop old StaffAddress column if it exists (replaced by Address)
            var dropStaffAddressSql = @"
                IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Staff') AND name = 'StaffAddress')
                BEGIN
                    ALTER TABLE [dbo].[Staff] DROP COLUMN [StaffAddress];
                END";

            using (var command = new SqlCommand(dropStaffAddressSql, connection))
                await command.ExecuteNonQueryAsync();

            // Drop old StaffPosition column if it exists (replaced by Position)
            var dropStaffPositionSql = @"
                IF EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Staff') AND name = 'StaffPosition')
                BEGIN
                    ALTER TABLE [dbo].[Staff] DROP COLUMN [StaffPosition];
                END";

            using (var command = new SqlCommand(dropStaffPositionSql, connection))
                await command.ExecuteNonQueryAsync();
        }

        private async Task CreateStoredProceduresAsync(string connectionString)
        {
            using var connection = new SqlConnection(connectionString);
            await connection.OpenAsync();

            var procedures = new[]
            {
                "IF OBJECT_ID('[dbo].[CreateStaff]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[CreateStaff];",
                @"CREATE PROCEDURE [dbo].[CreateStaff]
                    @StaffName NVARCHAR(200), @ContactNumber NVARCHAR(50) = NULL, @Address NVARCHAR(500) = NULL, @Position NVARCHAR(100) = NULL
                AS BEGIN
                    INSERT INTO [dbo].[Staff] (StaffName, ContactNumber, Address, Position)
                    VALUES (@StaffName, @ContactNumber, @Address, @Position);
                END",

                "IF OBJECT_ID('[dbo].[UpdateStaff]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[UpdateStaff];",
                @"CREATE PROCEDURE [dbo].[UpdateStaff]
                    @Id INT, @StaffName NVARCHAR(200), @ContactNumber NVARCHAR(50) = NULL, @Address NVARCHAR(500) = NULL, @Position NVARCHAR(100) = NULL
                AS BEGIN
                    UPDATE [dbo].[Staff] SET StaffName=@StaffName, ContactNumber=@ContactNumber, Address=@Address, Position=@Position
                    WHERE StaffId=@Id;
                END",

                "IF OBJECT_ID('[dbo].[DeleteStaff]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[DeleteStaff];",
                @"CREATE PROCEDURE [dbo].[DeleteStaff]
                    @Id INT
                AS BEGIN
                    DELETE FROM [dbo].[Staff] WHERE StaffId=@Id;
                END",

                "IF OBJECT_ID('[dbo].[GetAllStaff]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[GetAllStaff];",
                @"CREATE PROCEDURE [dbo].[GetAllStaff]
                AS BEGIN
                    SELECT * FROM [dbo].[Staff] ORDER BY StaffId;
                END",

                "IF OBJECT_ID('[dbo].[ReadStaffById]', 'P') IS NOT NULL DROP PROCEDURE [dbo].[ReadStaffById];",
                @"CREATE PROCEDURE [dbo].[ReadStaffById]
                    @Id INT
                AS BEGIN
                    SELECT * FROM [dbo].[Staff] WHERE StaffId=@Id;
                END"
            };

            foreach (var sql in procedures)
            {
                using var command = new SqlCommand(sql, connection);
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}
