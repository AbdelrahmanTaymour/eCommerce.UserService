namespace eCommerce.Core.DTOs;

public record UserDto(Guid Id, string? FullName, string Email, string PhoneNumber, GenderOption Gender, bool IsActive, DateTime CreatedAt, DateTime UpdatedAt, DateTime? DeletedAt);