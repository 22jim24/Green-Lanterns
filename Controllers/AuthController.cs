using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Farmaco.Dtos;
using Farmaco.Servicios;
using Farmaco.Modelos;

namespace Farmaco.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(ServicioAutenticacion servicio) : ControllerBase
{
    [HttpPost("registro")]
    public async Task<ActionResult<UsuarioResponse>> Registrar(RegistroRequest request)
    {
        UsuarioResponse usuario = await servicio.RegistrarAsync(request);
        return Created("", usuario);
    }

    [HttpPost("login")]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request)
    {
        return Ok(await servicio.LoginAsync(request));
    }


    [HttpGet("yo")]
    public ActionResult<PerfilResponse> Yo()
    {
        string id = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        string correo = User.FindFirstValue(ClaimTypes.Email)!;
        List<string> roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

        return Ok(new PerfilResponse(id, correo, roles));
    }

    [Authorize(Roles = RolesSistema.Admin)]
    [HttpPost("roles")]
    public async Task<ActionResult<PerfilResponse>> AsignarRol(AsignarRolRequest request)
    {
        return Ok(await servicio.AsignarRolAsync(request));
    }
}