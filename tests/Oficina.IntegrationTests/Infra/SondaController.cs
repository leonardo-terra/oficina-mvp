using Microsoft.AspNetCore.Mvc;

namespace Oficina.IntegrationTests.Infra;

/// <summary>Rota sem atributo de autorização: prova que o padrão é negar.</summary>
[ApiController]
[Route("api/sonda")]
public class SondaController : ControllerBase
{
    [HttpGet]
    public IActionResult Obter() => Ok();
}
