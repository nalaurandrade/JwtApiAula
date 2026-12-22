using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace JwtApiAula.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private const string UsuarioCorreto = "aluno";
    private const string SenhaCorreta = "Senha@123";
    private const string ChaveJwt =
    "AulaJwt_Chave_Secreta_Com_32_Caracteres_Minimo_2026";
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest dados)
    {
        if (dados.Usuario != UsuarioCorreto ||
        dados.Senha != SenhaCorreta)
        {
            return Unauthorized(new
            {
                mensagem = "Usuário ou senha inválidos."
            });
        }
        var claims = new[]
        {
             new Claim(ClaimTypes.Name, dados.Usuario),
             new Claim(ClaimTypes.Role, "Aluno")
        };
        var chave = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(ChaveJwt));

        var credenciais = new SigningCredentials(
        chave, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(30),
        signingCredentials: credenciais);

        return Ok(new
        {
            token = new JwtSecurityTokenHandler()
                   .WriteToken(token),
            tipo = "Bearer",
            expiraEmMinutos = 30
        });
    }
}
public class LoginRequest
{
    public string Usuario { get; set; } = "";
    public string Senha { get; set; } = "";
}