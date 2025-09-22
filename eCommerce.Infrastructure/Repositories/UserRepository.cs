using Dapper;
using eCommerce.Core.Entities;
using eCommerce.Core.Exceptions.ServerErrors;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContexts;
using Microsoft.Extensions.Logging;

namespace eCommerce.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for managing <see cref="User"/> entities.
/// Handles database operations such as retrieval, insertion, update, existence checks, and soft deletion.
/// </summary>
/// <inheritdoc cref="IUserRepository"/>
public class UserRepository(DapperDbContext dbContext, ILogger<UserRepository> logger) : IUserRepository
{
    /// <inheritdoc/>
    public async Task<User?> GetById(Guid id)
    {
        const string sql = @"
            SELECT id, full_name, email, phone_number, password_hash, gender, is_active, 
                   created_at, updated_at, deleted_at
            FROM public.users 
            WHERE id = @Id AND deleted_at IS NULL";

        try
        {
            return await dbContext.Connection.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving user by ID: {UserId}", id);
            throw new DatabaseException("Failed to retrieve user", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<User?> GetByEmailAsync(string email)
    {
        const string sql = @"
            SELECT id, full_name, email, phone_number, password_hash, gender, is_active, 
                   created_at, updated_at, deleted_at
            FROM users 
            WHERE email = @Email AND deleted_at IS NULL";

        try
        {
            return await dbContext.Connection.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving user by email: {Email}", email);
            throw new DatabaseException("Failed to retrieve user by email", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<User?> GetByPhoneNumberAsync(string phoneNumber)
    {
        const string sql = @"
            SELECT id, full_name, email, phone_number, password_hash, gender, is_active, 
                   created_at, updated_at, deleted_at
            FROM public.users 
            WHERE phone_number = @PhoneNumber AND deleted_at IS NULL";

        try
        { 
            return await dbContext.Connection.QueryFirstOrDefaultAsync<User>(sql, 
             new { PhoneNumber = phoneNumber });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving user by phoneNumber: {PhoneNumber}", phoneNumber);
            throw new DatabaseException("Failed to retrieve user by phoneNumber", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<User?> GetByEmailOrPhoneNumberAsync(string emailOrPhoneNumber)
    {
        const string sql = @"
            SELECT id, full_name, email, phone_number, password_hash, gender, is_active, 
                   created_at, updated_at, deleted_at
            FROM public.users 
            WHERE (email = @EmailOrPhoneNumber OR phone_number = @EmailOrPhoneNumber) 
                  AND deleted_at IS NULL";

        try
        {
            return await dbContext.Connection.QueryFirstOrDefaultAsync<User>(sql,
                new { EmailOrPhoneNumber = emailOrPhoneNumber });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving user by email or phoneNumber: {emailOrPhoneNumber}", emailOrPhoneNumber);
            throw new DatabaseException("Failed to retrieve user by email or phoneNumber", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<User?> GetByEmailOrPhoneNumberAndPasswordAsync(string emailOrPhoneNumber, string password)
    {
        const string sql = @"
            SELECT id, full_name, email, phone_number, password_hash, gender, is_active, 
                   created_at, updated_at, deleted_at
            FROM public.users 
            WHERE (email = @EmailOrPhoneNumber OR phone_number = @EmailOrPhoneNumber) 
                  AND password_hash = @PasswordHash 
                  AND is_active = true 
                  AND deleted_at IS NULL";

        try
        {
            return await dbContext.Connection.QueryFirstOrDefaultAsync<User>(sql, new 
            { 
                EmailOrPhoneNumber = emailOrPhoneNumber, 
                PasswordHash = password 
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving user by (email or phoneNumber) and password: {emailOrPhoneNumber}", emailOrPhoneNumber);
            throw new DatabaseException("Failed to retrieve user by (email or phoneNumber) and password", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<User> AddUser(User user)
    {
        const string sql = @"
               INSERT INTO public.users (email, phone_number, password_hash, full_name, gender, is_active) 
               VALUES (@Email, @PhoneNumber, @PasswordHash, @FullName,  @Gender, @IsActive)
               RETURNING *;";

        try
        {
            return await dbContext.Connection.QuerySingleAsync<User>(sql, user);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error adding new user with email: {Email}", user.Email);
            throw new DatabaseException("Failed to add new user", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<bool> ExistsByEmailAsync(string email)
    {
        const string sql = @"
            SELECT EXISTS(
	        SELECT 1 FROM public.users
	        WHERE email = @Email AND deleted_at IS NULL)";

        try
        {
            return await dbContext.Connection.ExecuteScalarAsync<bool>(sql, new { Email = email });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error checking if user exists by email: {Email}", email);
            throw new DatabaseException("Failed to check user existence by email", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<bool> ExistsByPhoneNumberAsync(string phoneNumber)
    {
        const string sql = @"
            SELECT EXISTS(
	        SELECT 1 FROM public.users
	        WHERE phone_number = @PhoneNumber AND deleted_at IS NULL)";

        try
        {
            return await dbContext.Connection.ExecuteScalarAsync<bool>(sql, new { PhoneNumber = phoneNumber });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error checking if user exists by phoneNumber: {Phone}", phoneNumber);
            throw new DatabaseException("Failed to check user existence by phoneNumber", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<User?> UpdateAsync(User user)
    {
        const string sql = @"
            UPDATE public.users 
            SET full_name = @FullName, 
                email = @Email, 
                phone_number = @PhoneNumber, 
                password_hash = @PasswordHash, 
                gender = @Gender, 
                is_active = @IsActive, 
                updated_at = @UpdatedAt
            WHERE id = @Id AND deleted_at IS NULL
            RETURNING id, full_name, email, phone_number, password_hash, gender, is_active, created_at, updated_at, deleted_at";

        try
        {
            var affectedRows = await dbContext.Connection.ExecuteAsync(sql, new
            {
                user.Id,
                user.FullName,
                user.Email,
                user.PhoneNumber,
                user.PasswordHash,
                user.Gender,
                user.IsActive,
                DateTime.UtcNow
            });
            
            return affectedRows > 0 ? user : null;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating user: {UserId}", user.Id);
            throw new DatabaseException("Failed to update user", ex);
        }
    }

    /// <inheritdoc/>
    public async Task<bool> SoftDeleteAsync(Guid id)
    {
        const string sql = @"
            UPDATE public.users 
            SET deleted_at = @DeletedAt, updated_at = @UpdatedAt
            WHERE id = @Id AND deleted_at IS NULL";

        try
        {
            var affectedRows = await dbContext.Connection.ExecuteAsync(sql, new
            {
                Id = id,
                DeletedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });

            return affectedRows > 0;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error soft deleting user: {UserId}", id);
            throw new DatabaseException("Failed to softly delete user", ex);
        }
    }
}