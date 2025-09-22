using eCommerce.Core.DTOs;
using eCommerce.Core.Exceptions.ClientErrors;
using eCommerce.Core.Exceptions.ServerErrors;

namespace eCommerce.Core.ServiceContracts;

public interface IUserService
{
    /// <summary>
    /// Authenticates a user using email/phoneNumber and password.
    /// </summary>
    /// <param name="loginRequest">The login request containing credentials.</param>
    /// <exception cref="UnauthorizedException">Thrown if the provided password is incorrect or the user is inactive.</exception>
    /// <exception cref="DatabaseException">Thrown if the query fails.</exception>
    /// <returns>An <see cref="AuthenticationResponse"/> if successful; otherwise, null.</returns>
    Task<AuthenticationResponse?> Login(LoginRequest loginRequest);

    /// <summary>
    /// Registers a new user with the provided credentials.
    /// </summary>
    /// <param name="registerRequest">The registration request containing user information.</param>
    /// <exception cref="ConflictException">Thrown if the email or phone number is already taken.</exception>
    /// <exception cref="DatabaseException">Thrown if the query fails.</exception>
    /// <returns>An <see cref="AuthenticationResponse"/> if successful; otherwise, null.</returns>
    Task<AuthenticationResponse?> Register(RegisterRequest registerRequest);

}