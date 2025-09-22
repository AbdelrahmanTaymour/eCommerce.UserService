namespace eCommerce.Core.DTOs;

public record LoginRequest(string EmailOrPhoneNumber, string Password);