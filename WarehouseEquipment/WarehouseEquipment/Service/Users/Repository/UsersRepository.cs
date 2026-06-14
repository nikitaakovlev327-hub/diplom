using Dapper;
using Domain.Departments;
using Domain.Services.Users;
using Domain.Users;
using Tools;

namespace Service.Users.Repository;

public class UsersRepository : IUsersRepository
{
    public async Task<AppUser?> GetByLoginAsync(string login)
    {
        const string sql = """
            SELECT
                Id,
                Login,
                PasswordHash,
                FullName,
                Email,
                Phone,
                RoleType,
                DepartmentId,
                IsBlocked,
                CreatedDateTime,
                ModifiedDateTime,
                LastLoginDateTime,
                PasswordChangedDateTime,
                IsRemoved
            FROM dbo.AppUsers
            WHERE Login = @Login
              AND IsRemoved = 0;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Login", login);

        return await MainConnector.GetAsync<AppUser>(sql, parameters);
    }

    public async Task<bool> HasAnyUsersAsync()
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.AppUsers
            WHERE IsRemoved = 0;
            """;

        int count = await MainConnector.GetAsync<int>(sql);
        return count > 0;
    }

    public async Task CreateDefaultAdminAsync(string passwordHash)
    {
        const string sql = """
            INSERT INTO dbo.AppUsers
            (
                Id,
                Login,
                PasswordHash,
                FullName,
                Email,
                Phone,
                RoleType,
                DepartmentId,
                IsBlocked,
                CreatedDateTime,
                PasswordChangedDateTime,
                IsRemoved
            )
            VALUES
            (
                @Id,
                @Login,
                @PasswordHash,
                @FullName,
                NULL,
                NULL,
                @RoleType,
                NULL,
                0,
                SYSUTCDATETIME(),
                SYSUTCDATETIME(),
                0
            );
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", Guid.NewGuid());
        parameters.Add("@Login", "admin");
        parameters.Add("@PasswordHash", passwordHash);
        parameters.Add("@FullName", "Администратор");
        parameters.Add("@RoleType", (int)UserRoleType.Administrator);

        await MainConnector.ExecuteAsync(sql, parameters);
    }

    public async Task UpdateLastLoginAsync(Guid userId)
    {
        const string sql = """
            UPDATE dbo.AppUsers
            SET LastLoginDateTime = SYSUTCDATETIME()
            WHERE Id = @Id;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", userId);

        await MainConnector.ExecuteAsync(sql, parameters);
    }

    public async Task<List<AppUserListItem>> GetAllAsync()
    {
        const string sql = """
            SELECT
                u.Id,
                u.Login,
                u.FullName,
                u.Email,
                u.Phone,
                u.RoleType,
                u.DepartmentId,
                d.Name AS DepartmentName,
                u.IsBlocked,
                u.CreatedDateTime,
                u.LastLoginDateTime
            FROM dbo.AppUsers u
            LEFT JOIN dbo.Departments d ON d.Id = u.DepartmentId
            WHERE u.IsRemoved = 0
            ORDER BY u.CreatedDateTime DESC;
            """;

        return await MainConnector.GetListAsync<AppUserListItem>(sql);
    }

    public async Task<bool> LoginExistsAsync(string login, Guid? excludeUserId)
    {
        const string sql = """
            SELECT COUNT(1)
            FROM dbo.AppUsers
            WHERE Login = @Login
              AND IsRemoved = 0
              AND (@ExcludeUserId IS NULL OR Id <> @ExcludeUserId);
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Login", login);
        parameters.Add("@ExcludeUserId", excludeUserId);

        int count = await MainConnector.GetAsync<int>(sql, parameters);
        return count > 0;
    }

    public async Task<Guid> CreateAsync(UserBlank blank, string passwordHash)
    {
        Guid id = Guid.NewGuid();

        const string sql = """
            INSERT INTO dbo.AppUsers
            (
                Id,
                Login,
                PasswordHash,
                FullName,
                Email,
                Phone,
                RoleType,
                DepartmentId,
                IsBlocked,
                CreatedDateTime,
                PasswordChangedDateTime,
                IsRemoved
            )
            VALUES
            (
                @Id,
                @Login,
                @PasswordHash,
                @FullName,
                @Email,
                @Phone,
                @RoleType,
                @DepartmentId,
                @IsBlocked,
                SYSUTCDATETIME(),
                SYSUTCDATETIME(),
                0
            );
            """;
        
        DynamicParameters parameters = new();
        parameters.Add("@Id", id);
        parameters.Add("@Login", blank.Login.Trim());
        parameters.Add("@PasswordHash", passwordHash);
        parameters.Add("@FullName", blank.FullName.Trim());
        parameters.Add("@Email", blank.Email);
        parameters.Add("@Phone", blank.Phone);
        parameters.Add("@RoleType", (int)blank.RoleType);
        parameters.Add("@DepartmentId", blank.DepartmentId);
        parameters.Add("@IsBlocked", blank.IsBlocked);

        await MainConnector.ExecuteAsync(sql, parameters);

        return id;
    }

    public async Task UpdateAsync(UserBlank blank)
    {
        const string sql = """
            UPDATE dbo.AppUsers
            SET
                Login = @Login,
                FullName = @FullName,
                Email = @Email,
                Phone = @Phone,
                RoleType = @RoleType,
                DepartmentId = @DepartmentId,
                IsBlocked = @IsBlocked,
                ModifiedDateTime = SYSUTCDATETIME()
            WHERE Id = @Id
              AND IsRemoved = 0;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", blank.Id);
        parameters.Add("@Login", blank.Login.Trim());
        parameters.Add("@FullName", blank.FullName.Trim());
        parameters.Add("@Email", blank.Email);
        parameters.Add("@Phone", blank.Phone);
        parameters.Add("@RoleType", (int)blank.RoleType);
        parameters.Add("@DepartmentId", blank.DepartmentId);
        parameters.Add("@IsBlocked", blank.IsBlocked);

        await MainConnector.ExecuteAsync(sql, parameters);
    }

    public async Task UpdatePasswordAsync(Guid userId, string passwordHash)
    {
        const string sql = """
            UPDATE dbo.AppUsers
            SET
                PasswordHash = @PasswordHash,
                PasswordChangedDateTime = SYSUTCDATETIME(),
                ModifiedDateTime = SYSUTCDATETIME()
            WHERE Id = @Id
              AND IsRemoved = 0;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", userId);
        parameters.Add("@PasswordHash", passwordHash);

        await MainConnector.ExecuteAsync(sql, parameters);
    }

    public async Task SoftDeleteAsync(Guid id)
    {
        const string sql = """
            UPDATE dbo.AppUsers
            SET
                IsRemoved = 1,
                ModifiedDateTime = SYSUTCDATETIME()
            WHERE Id = @Id;
            """;

        DynamicParameters parameters = new();
        parameters.Add("@Id", id);

        await MainConnector.ExecuteAsync(sql, parameters);
    }
}