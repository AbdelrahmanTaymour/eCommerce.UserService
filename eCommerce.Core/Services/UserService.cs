using eCommerce.Core.DTOs;
using eCommerce.Core.Exceptions.ClientErrors;
using eCommerce.Core.Mappers;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;
using Microsoft.Extensions.Logging;

namespace eCommerce.Core.Services;

public class UserService(IUserRepository userRepository, ILogger<UserService> logger) : IUserService
{
    /// <inheritdoc />
    public async Task<AuthenticationResponse?> Login(LoginRequest loginRequest)
    {
        // Find user by email or phone number
        var user = await userRepository.GetByEmailOrPhoneNumberAsync(loginRequest.EmailOrPhoneNumber);
        if (user == null)
        {
            logger.LogWarning("Login attempt with non-existent user: {EmailOrPhoneNumber}", loginRequest.EmailOrPhoneNumber);
            throw new UnauthorizedException("Invalid email or password.");
        }
        
        //Verify the password matches the hashed password
        if (!BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid email or password.");
            
        // Check if user is active
        if (!user.IsActive)
        {
            logger.LogWarning("Login attempt for inactive user: {UserId}", user.Id);
            throw new UnauthorizedException("Invalid email or password.");
        }

        logger.LogInformation("User logged in successfully: {UserId}", user.Id);
        return user.MapToAuthenticationResponse("token");
    }

    /// <inheritdoc />
    public async Task<AuthenticationResponse?> Register(RegisterRequest registerRequest)
    {
        // Check if email already exists (if provided)
        var existingEmailUser = await userRepository.ExistsByEmailAsync(registerRequest.Email);
        if (existingEmailUser)
        {
            logger.LogWarning("Registration attempt with existing email: {Email}", registerRequest.Email);
            throw new ConflictException("Email already exists");
        }

        // Check if phone number already exists
        var existingPhoneUser = await userRepository.ExistsByPhoneNumberAsync(registerRequest.PhoneNumber);
        if (existingPhoneUser)
        {
            logger.LogWarning("Registration attempt with existing phone number: {PhoneNumber}", registerRequest.PhoneNumber);
            throw new ConflictException("Phone number already exists");
        }

        // Create new user entity
        var user = registerRequest.MapToUser();
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash); // Hash password
        var createdUser = await userRepository.AddUser(user);

        logger.LogInformation("User registered successfully: {UserId}", createdUser.Id);
        return createdUser.MapToAuthenticationResponse("token");
    }
}