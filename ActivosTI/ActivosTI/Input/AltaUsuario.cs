using System.ComponentModel.DataAnnotations;

namespace ActivosTI.Input
{
    public class AltaUsuario
    {
        [Required(ErrorMessage = "El Nombre es obligatorio.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El Nombre no cumple con la longitud. ")]
        public string? Nombre { get; set; }

        [Required(ErrorMessage = "El Email  es obligatorio.")]
        [EmailAddress(ErrorMessage = "El Email no cumple con el formato")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "La Contraseña es obligatorio.")]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "La Contraseña no cumple con la longitud.")]
        public string? Contrasena { get; set; }

        [Range(1, 2, ErrorMessage = "Perfil invalido")]
        public int Perfil { get; set; }
    }
}

