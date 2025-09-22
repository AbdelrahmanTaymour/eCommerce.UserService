using eCommerce.Core.DTOs;
using eCommerce.Core.DTOs.ExceptionsDTOs;
using eCommerce.Core.ServiceContracts;
using Microsoft.AspNetCore.Mvc;

namespace eCommerce.API.Controllers;

/// <summary>
/// Controller for handling user authentication operations including registration, login, logout, and token management.
/// </summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController(IUserService userService) : ControllerBase
{
    /// <summary>
    /// Authenticates a user with email/number and password credentials.
    /// </summary>
    /// <param name="loginRequest">The login request containing user credentials.</param>
    /// <returns>Authentication response with user details and tokens upon successful login.</returns>
    /// <example>POST /api/auth/login</example>
    /// <remarks>
    /// Validates user credentials and provides JWT access and refresh tokens for authenticated sessions.
    ///
    /// Sample request:
    ///
    ///     POST /api/auth/login
    ///     {
    ///         "emailOrPhoneNumber": "user@example.com",
    ///         "password": "UserPassword123!"
    ///     }
    ///
    /// </remarks>
    /// <response code="200">User was authenticated successfully and tokens are provided.</response>
    /// <response code="400">The credentials are invalid or the request is malformed.</response>
    /// <response code="500">An internal server error occurred.</response>
    [HttpPost("login", Name = "Login")]
    [ProducesResponseType(typeof(AuthenticationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ExceptionResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ExceptionResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Login([FromBody] LoginRequest loginRequest)
    {
        var response = await userService.Login(loginRequest);
        return Ok(response);
    }

    /// <summary>
    /// Registers a new user account with email verification.
    /// </summary>
    /// <param name="registerRequest">The registration request containing user details.</param>
    /// <returns>Authentication response with user details and tokens upon successful registration.</returns>
    /// <example>POST /api/auth/register</example>
    /// <remarks>
    /// Creates a new user account and automatically sends an email verification link.
    /// The user receives authentication tokens immediately, but email confirmation may be required
    /// for certain features depending on the system configuration.
    ///
    /// Sample request:
    ///
    ///     POST /api/auth/register
    ///     {
    ///         "name": "John Doe",
    ///         "email": "user@example.com",
    ///         "phoneNumber": "+1234567890",
    ///         "password": "SecurePassword123!",
    ///         "gender": "Male"
    ///     }
    ///
    /// </remarks>
    /// <response code="200">User was registered successfully and authentication tokens are provided.</response>
    /// <response code="400">The request data is invalid or malformed.</response>
    /// <response code="500">An internal server error occurred.</response>
    [HttpPost("register", Name = "Register")]
    [ProducesResponseType(typeof(AuthenticationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ExceptionResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ExceptionResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest registerRequest)
    {
        var response = await userService.Register(registerRequest);
        return Ok(response);
    }
    
}