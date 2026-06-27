namespace CarService.Application.Auth.Dtos;

public record LoginRequestDto(string UsernameOrEmail, string Password);

