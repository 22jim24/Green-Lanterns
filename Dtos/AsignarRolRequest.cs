using System.ComponentModel.DataAnnotations;

namespace Farmaco.Dtos;

public class AsignarRolRequest
{
    [Required(ErrorMessage = "El correo es obligatorio")]
    [EmailAddress(ErrorMessage = "El correo no tiene un formato válido")]
    public string Correo { get; set; } = "";

    [Required(ErrorMessage = "El rol es obligatorio")]
    [RegularExpression("^(Admin|Empleado|Cliente)$", ErrorMessage = "El rol debe ser Admin, Empleado o Cliente")]
    public string Rol { get; set; } = "";
}
