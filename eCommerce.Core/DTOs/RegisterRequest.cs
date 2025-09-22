namespace eCommerce.Core.DTOs;

public record RegisterRequest(string? Name, string Email, string PhoneNumber, string Password, GenderOption Gender);