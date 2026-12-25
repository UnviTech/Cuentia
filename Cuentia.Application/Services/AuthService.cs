using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Cuentia.Application.DTOs.Auth;
using Cuentia.Application.DTOs.User;
using Cuentia.Application.Interfaces;
using Cuentia.Application.Responses;
using Cuentia.Domain.Exceptions;
using Cuentia.Domain.Models;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Cuentia.Application.Services;

/// <summary>
/// Servicio de autenticación y registro de usuarios.
/// - Responsable de las operaciones relacionadas con Identity (registro, login y generación de JWT).
/// - Orquesta UserManager/SignInManager y genera respuestas adecuadas para la capa API.
/// - Lanza excepciones tipadas (BadRequestException, NotFoundException) para que el middleware global las transforme
///   en respuestas HTTP apropiadas.
/// </summary>
public class AuthService : IAuthService
{
    #region Fields & Dependencies
    private const string InvalidCredentials = "Invalid email or password.";

    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;
    private readonly IConfiguration _configuration;
    private readonly IUserService _userService;
    #endregion

    #region Constructors
    /// <summary>
    /// Constructor.
    /// </summary>
    public AuthService(UserManager<User> userManager,
        SignInManager<User> signInManager, IConfiguration configuration,
        IUserService userService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
        _userService = userService;
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// Registra un nuevo usuario. Delega en UserService para que registro y alta compartan las mismas reglas.
    /// - El DTO debe contener Email y Password.
    /// - Devuelve un UserReadDto mapeado desde la entidad creada.
    /// </summary>
    /// <param name="dto">DTO con los datos para crear el usuario.</param>
    /// <returns>UserReadDto con los datos del usuario creado.</returns>
    /// <exception cref="BadRequestException">Si la creación falla (errores de Identity).</exception>
    public Task<UserReadDto> Register(UserCreateDto dto) => _userService.Create(dto);

    /// <summary>
    /// Valida credenciales y devuelve un JWT cuando el login es correcto.
    /// - Busca al usuario por email, valida la contraseña y genera el token.
    /// </summary>
    /// <param name="dto">DTO con Email y Password.</param>
    /// <returns>JWTBearerResponse con token y expiración.</returns>
    /// <exception cref="BadRequestException">
    /// Si el usuario no existe, la contraseña es incorrecta o la cuenta está bloqueada.
    /// El mensaje es siempre el mismo para no revelar qué emails están registrados.
    /// </exception>
    public async Task<JWTBearerResponse> Login(LoginUserDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email)
            ?? throw new BadRequestException(InvalidCredentials);

        // lockoutOnFailure: tras varios intentos fallidos la cuenta se bloquea unos minutos
        var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
            throw new BadRequestException(InvalidCredentials);

        return await GenerateJWTBearer(dto.Email);
    }
    #endregion

    #region Private Methods & Helpers
    /// <summary>
    /// Genera un JWT con los claims del usuario y la configuración de la aplicación.
    /// - Incluye el claim de email y cualquier claim adicional asociado al usuario en Identity.
    /// - La clave secreta se obtiene de la configuración (JWT_SECRET).
    /// </summary>
    /// <param name="email">Email del usuario para cargar sus claims.</param>
    /// <returns>JWTBearerResponse con token y fecha de expiración.</returns>
    private async Task<JWTBearerResponse> GenerateJWTBearer(string email)
    {
        // Preparar claims básicos
        List<Claim> claims = new List<Claim>();
        Claim emailClaim = new Claim("email", email);

        // Obtener el usuario y sus claims desde Identity
        User currentUser = await _userManager.FindByEmailAsync(email)
            ?? throw new NotFoundException("User not found");

        claims.Add(emailClaim);
        claims.AddRange(await _userManager.GetClaimsAsync(currentUser));

        // Construir token JWT usando la clave secreta de configuración
        SymmetricSecurityKey jwtSecret = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT_SECRET"]!));
        SigningCredentials credentials = new SigningCredentials(jwtSecret, SecurityAlgorithms.HmacSha256);
        DateTime expirationTime = DateTime.Now.AddMinutes(120);

        JwtSecurityToken jwtSecurityToken = new JwtSecurityToken(issuer: null, audience: null, claims: claims, expires: expirationTime, signingCredentials: credentials);

        string token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);

        return new JWTBearerResponse(token, expirationTime);
    }
    #endregion

}
