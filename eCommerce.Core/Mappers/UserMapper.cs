using eCommerce.Core.DTOs;
using eCommerce.Core.Entities;

namespace eCommerce.Core.Mappers;

public static class UserMapper
{
    public static AuthenticationResponse MapToAuthenticationResponse(this User user, string token)
    {
        return new AuthenticationResponse(
            user.Id,
            user.FullName,
            user.Email,
            user.PhoneNumber,
            user.Gender,
            token
        );
    }
    
    public static User MapToUser(this RegisterRequest registerRequest)
    {
        return new User
        {
            FullName = registerRequest.Name,
            Email = registerRequest.Email,
            PhoneNumber = registerRequest.PhoneNumber,
            PasswordHash = registerRequest.Password,
            Gender = registerRequest.Gender
        };
    }
}