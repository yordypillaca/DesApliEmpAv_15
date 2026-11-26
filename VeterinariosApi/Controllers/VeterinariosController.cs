using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinariosApi.Models;

namespace VeterinariosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VeterinariosController : ControllerBase
{
    private readonly IReadOnlyList<Veterinario> _veterinarios;

    public VeterinariosController(IReadOnlyList<Veterinario> veterinarios) =>
        _veterinarios = veterinarios;

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Veterinario>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<IEnumerable<Veterinario>> Get()
    {
        return Ok(_veterinarios);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Veterinario), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Veterinario> GetById(int id)
    {
        var dato = _veterinarios.FirstOrDefault(v => v.Id == id);
        if (dato == null)
            return NotFound();

        return Ok(dato);
    }
}
