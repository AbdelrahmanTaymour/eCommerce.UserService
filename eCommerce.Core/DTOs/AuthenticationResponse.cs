namespace eCommerce.Core.DTOs;

public record AuthenticationResponse(Guid Id, string? Name, string Email, string PhoneNumber, GenderOption Gender, string Token);