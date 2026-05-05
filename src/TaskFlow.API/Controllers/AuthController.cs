using Microsoft.AspNetCore.Mvc;
using TaskFlow.API.Services;

namespace TaskFlow.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _auth;
    public AuthController(AuthService auth) => _auth = auth;

    public record LoginDto(string Email, string MotDePasse);
    public record TokenDto(string Token);

    [HttpPost("inscription")]
    public IActionResult Inscrire(LoginDto dto) =>
        _auth.Inscrire(dto.Email, dto.MotDePasse) ? Ok("Compte cree") : Conflict("Email deja utilise");

    [HttpPost("connexion")]
    public IActionResult Connecter(LoginDto dto)
    {
        var token = _auth.Connecter(dto.Email, dto.MotDePasse);
        return token is null ? Unauthorized("Identifiants invalides") : Ok(new TokenDto(token));
    }
}