namespace CarService.Application.Auth.Dtos;

public record AuthResponseDto(
    string AccessToken,
    DateTime ExpiresAtUtc,
    string UserId,
    string Username,
    string[] Roles
);

