using Microsoft.AspNetCore.Identity;
using Farmaco.Dtos;
using Farmaco.Excepciones;
using Farmaco.Modelos;


namespace Farmaco.Servicios;

public class ServicioAutenticacion(UserManager<IdentityUser> gestorUsuarios, ServicioToken servicioToken)
{
    public async Task<UsuarioResponse> RegistrarAsync(RegistroRequest request)
    {
        IdentityUser? existente = await gestorUsuarios.FindByEmailAsync(request.Correo);
        if (existente != null)
        {
            throw new ConflictoException("Ya existe un usuario con ese correo");
        }

        IdentityUser usuario = new() { UserName = request.Correo, Email = request.Correo };
        IdentityResult resultado = await gestorUsuarios.CreateAsync(usuario, request.Clave);

        if (!resultado.Succeeded)
        {
            string errores = string.Join(" ", resultado.Errors.Select(e => e.Description));
            throw new ArgumentException(errores);
        }

        await gestorUsuarios.AddToRoleAsync(usuario, RolesSistema.Cliente);
        return new(usuario.Id, usuario.Email!);
    }

    public async Task<TokenResponse> LoginAsync(LoginRequest request)
    {
        IdentityUser? usuario = await gestorUsuarios.FindByEmailAsync(request.Correo);
        if (usuario == null)
        {
            throw new CredencialesInvalidasException();
        }

        bool claveCorrecta = await gestorUsuarios.CheckPasswordAsync(usuario, request.Clave);
        if (!claveCorrecta)
        {
            throw new CredencialesInvalidasException();
        }

        IList<string> roles = await gestorUsuarios.GetRolesAsync(usuario);
        return servicioToken.Generar(usuario, roles);
    }

    public async Task<PerfilResponse> AsignarRolAsync(AsignarRolRequest request)
    {
        IdentityUser? usuario = await gestorUsuarios.FindByEmailAsync(request.Correo);
        if (usuario == null)
            throw new RecursoNoEncontradoException($"No existe un usuario con el correo {request.Correo}");

        if (await gestorUsuarios.IsInRoleAsync(usuario, request.Rol))
            throw new ConflictoException($"El usuario ya tiene el rol {request.Rol}");

        await gestorUsuarios.AddToRoleAsync(usuario, request.Rol);
        IList<string> roles = await gestorUsuarios.GetRolesAsync(usuario);
        return new(usuario.Id, usuario.Email!, roles.ToList());
    }

}