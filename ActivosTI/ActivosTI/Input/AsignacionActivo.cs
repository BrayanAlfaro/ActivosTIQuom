using System.ComponentModel.DataAnnotations;

namespace ActivosTI.Input
{
    public class AsignacionActivo
    {
        public int id { get; set; }
        
        [Required(ErrorMessage = "El NumeroEmpleadoAsignado es obligatorio.")]
        [StringLength(5, ErrorMessage = "El NumeroEmpleadoAsignado no cumple con la longitud. ")]
        public string? NumeroEmpleadoAsignado { get; set; }

        [Range(3, 6, ErrorMessage = "Lugar invalida")]
        public int LocationId { get; set; }

        [Required(ErrorMessage = "El NumeroEmpleadoResponsable es obligatorio.")]
        [StringLength(5, ErrorMessage = "El NumeroEmpleadoResponsable no cumple con la longitud. ")]
        public string? NumeroEmpleadoResponsable { get; set; }
    }
}
