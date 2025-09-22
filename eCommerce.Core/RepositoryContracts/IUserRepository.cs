using eCommerce.Core.Entities;
using eCommerce.Core.Exceptions.ServerErrors;

namespace eCommerce.Core.RepositoryContracts;

/// <summary>
/// Defines contract for managing <see cref="User"/> entities.
/// Handles database operations such as retrieval, insertion, update, existence checks, and soft deletion.
/// </summary>
/// <remarks>
/// This repository uses Dapper for database access and encapsulates SQL queries against the <c>users</c> table.
/// </remarks>
public interface IUserRepository
{
    /// <summary>
    /// Retrieves a user by their unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the user.</param>
    /// <returns>The matching <see cref="User"/> if found; otherwise, <c>null</c>.</returns>
    /// <exception cref="DatabaseException">Thrown if the query fails.</exception>
    Task<User?> GetById(Guid id);
    
    /// <summary>
    /// Retrieves a user by their email address.
    /// </summary>
    /// <param name="email">The email address to search for.</param>
    /// <returns>The matching <see cref="User"/> if found; otherwise, <c>null</c>.</returns>
    /// <exception cref="DatabaseException">Thrown if the query fails.</exception>
    Task<User?> GetByEmailAsync(string email);

    /// <summary>
    /// Retrieves a user by their phone number.
    /// </summary>
    /// <param name="phoneNumber">The phone number to search for.</param>
    /// <returns>The matching <see cref="User"/> if found; otherwise, <c>null</c>.</returns>
    /// <exception cref="DatabaseException">Thrown if the query fails.</exception>
    Task<User?> GetByPhoneNumberAsync(string phoneNumber);

    /// <summary>
    /// Retrieves a user by either email or phone number.
    /// </summary>
    /// <param name="emailOrPhoneNumber">The email or phone number to search for.</param>
    /// <returns>The matching <see cref="User"/> if found; otherwise, <c>null</c>.</returns>
    /// <exception cref="DatabaseException">Thrown if the query fails.</exception>
    Task<User?> GetByEmailOrPhoneNumberAsync(string emailOrPhoneNumber);
    
    /// <summary>
    /// Retrieves a user by either email or phone number and their password hash.
    /// </summary>
    /// <param name="emailOrPhoneNumber">The email or phone number to search for.</param>
    /// <param name="password">The password hash to match.</param>
    /// <returns>The matching <see cref="User"/> if found; otherwise, <c>null</c>.</returns>
    /// <exception cref="DatabaseException">Thrown if the query fails.</exception>
    Task<User?> GetByEmailOrPhoneNumberAndPasswordAsync(string emailOrPhoneNumber, string password);
    
    /// <summary>
    /// Adds a new user to the database.
    /// </summary>
    /// <param name="user">The <see cref="User"/> entity to insert.</param>
    /// <returns>The inserted <see cref="User"/> entity if successful.</returns>
    /// <exception cref="DatabaseException">Thrown if the insert fails.</exception>
    Task<User> AddUser(User user);
    
    /// <summary>
    /// Updates an existing user in the database.
    /// </summary>
    /// <param name="user">The <see cref="User"/> entity containing updated values.</param>
    /// <returns>The updated <see cref="User"/> if successful; otherwise, <c>null</c> if no user was updated.</returns>
    /// <exception cref="DatabaseException">Thrown if the update fails.</exception>
    Task<User?> UpdateAsync(User user);

    /// <summary>
    /// Performs a soft delete on a user by setting their <c>deleted_at</c> timestamp.
    /// </summary>
    /// <param name="id">The unique identifier of the user to softly delete.</param>
    /// <returns><c>true</c> if the user was softly deleted; otherwise, <c>false</c>.</returns>
    /// <exception cref="DatabaseException">Thrown if the soft delete fails.</exception>
    Task<bool> SoftDeleteAsync(Guid id);

    /// <summary>
    /// Checks if a user exists by email.
    /// </summary>
    /// <param name="email">The email address to search for.</param>
    /// <returns><c>true</c> if a user with the given email exists; otherwise, <c>false</c>.</returns>
    /// <exception cref="DatabaseException">Thrown if the query fails.</exception>
    Task<bool> ExistsByEmailAsync(string email);

    /// <summary>
    /// Checks if a user exists by phone number.
    /// </summary>
    /// <param name="phoneNumber">The phone number to search for.</param>
    /// <returns><c>true</c> if a user with the given phone number exists; otherwise, <c>false</c>.</returns>
    /// <exception cref="DatabaseException">Thrown if the query fails.</exception>
    Task<bool> ExistsByPhoneNumberAsync(string phoneNumber);
}