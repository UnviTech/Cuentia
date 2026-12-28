namespace Cuentia.Shared.DTOs.User;

/// <summary>
/// Usuario con su rol de administrador.
/// Solo lo devuelven los endpoints que ya están protegidos para administradores.
/// </summary>
public class UserWithRoleReadDto : UserReadDto
{
    public bool IsAdmin { get; set; }
}
