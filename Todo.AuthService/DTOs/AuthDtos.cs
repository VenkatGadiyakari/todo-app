using System.ComponentModel.DataAnnotations;

namespace Todo.AuthService.DTOs;

public record RegisterRequestDto(
    [Required][StringLength(100)] string Username,
    [Required][StringLength(50)] string Role
);

public record LoginRequestDto(
    [Required][StringLength(100)] string Username
);