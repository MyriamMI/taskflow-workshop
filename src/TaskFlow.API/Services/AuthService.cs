using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace TaskFlow.API.Services;

public class AuthService
{
    private readonly IConfiguration _config;
    private static readonly Dictionary<string, string> _users = new();

    public AuthService(IConfiguration config) => _config = config;

    public bool Inscrire(string email, string motDePasse)
    {
        if (_users.ContainsKey(email)) return false;
        _users[email] = motDePasse;
        return true;
    }

    public string? Connecter(string email, string motDePasse)
    {
        if (!_users.TryGetValue(email, out var mdp) || mdp != motDePasse) return null;
        return GenererToken(email);
    }

    private string GenererToken(string email)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var claims = new[] { new Claim(ClaimTypes.Email, email) };
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(double.Parse(_config["Jwt:ExpireMinutes"]!)),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}