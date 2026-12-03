using Microsoft.AspNetCore.Identity;
using Farmaco.Modelos;

namespace Farmaco.Datos;

public static class InicializadorSeguridad
{
    public static async Task EjecutarAsync(IServiceProvider servicios, IConfiguration configuracion)
    {
        var gestorRoles = servicios.GetRequiredService<RoleManager<IdentityRole>>();
        var gestorUsuarios = servicios.GetRequiredService<UserManager<IdentityUser>>();

        // 1. Crear roles si no existen
        List<string> roles = [RolesSistema.Admin, RolesSistema.Empleado, RolesSistema.Cliente];
        foreach (string rol in roles)
        {
            if (!await gestorRoles.RoleExistsAsync(rol))
            {
                await gestorRoles.CreateAsync(new IdentityRole(rol));
            }
        }

        // 2. Crear el primer Admin si no existe
        string correoAdmin = configuracion["Admin:Correo"]!;
        IdentityUser? admin = await gestorUsuarios.FindByEmailAsync(correoAdmin);
        if (admin == null)
        {
            admin = new IdentityUser { UserName = correoAdmin, Email = correoAdmin };
            await gestorUsuarios.CreateAsync(admin, configuracion["Admin:Clave"]!);
            await gestorUsuarios.AddToRoleAsync(admin, RolesSistema.Admin);
        }
    }
}
