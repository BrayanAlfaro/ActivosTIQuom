using System.ComponentModel.DataAnnotations;

namespace ActivosTI.Input
{
    public class DevActivo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El NumeroEmpleadoAsignado es obligatorio.")]
        [StringLength(5, ErrorMessage = "El NumeroEmpleadoAsignado no cumple con la longitud. ")]
        public string NumEmpleadoQueDevuelve{ get; set; }
        public string Notas { get; set; }
    }
}
