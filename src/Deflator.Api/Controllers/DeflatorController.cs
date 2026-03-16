using Deflator.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("deflator")]
public class DeflatorController : ControllerBase
{
    private readonly IRuleResolver _resolver;

    public DeflatorController(IRuleResolver resolver)
    {
        _resolver = resolver;
    }

    [HttpGet]
    public IActionResult Get(string loja, byte modelo, string? categoria)
    {
        var result = _resolver.Resolver(loja, modelo, categoria);

        if (result == null)
            return NotFound();

        return Ok(result);
    }
}