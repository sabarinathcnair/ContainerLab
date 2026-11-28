namespace CategoryService.API.DTOs.Responses;

public sealed record CategoryValidationResponse(
    Guid CategoryId,
    bool Exists,
    bool IsActive,
    bool IsValid);
