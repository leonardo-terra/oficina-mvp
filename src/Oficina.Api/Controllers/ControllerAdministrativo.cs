using Microsoft.AspNetCore.Mvc;

namespace Oficina.Api.Controllers;

/// <summary>Base das APIs administrativas. O JWT é exigido pela política padrão.</summary>
[ApiController]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
public abstract class ControllerAdministrativo : ControllerBase;
