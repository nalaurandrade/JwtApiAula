using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace JwtApiAula.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClimaController : ControllerBase
{
    [HttpGet]
    [Authorize]
    public IActionResult Obter()
    {
        var usuario = User.Identity?.Name ?? "usuário";
        return Ok(new
        {
            mensagem = $"Olá, {usuario}! Você acessou uma rota protegida.",
            temperatura = 24
        });
    }
}
