using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ActivosTI.Input
{
    public class AltaActivo
    {
        [Required(ErrorMessage = "El NumeroSerie es obligatorio.")]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "El NumeroSerie no cumple con la longitud. ")]
        public string? NumeroSerie { get; set; }

        [Range(1, 3, ErrorMessage = "Categoria invalida")]
        public int Categoria { get; set; }

        [Required(ErrorMessage = "La Marca es obligatorio.")]
        [StringLength(20, MinimumLength = 8, ErrorMessage = "La Marca no cumple con la longitud. ")]
        public string? Marca { get; set; }

        [Required(ErrorMessage = "El Modelo es obligatorio.")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "El Modelo no cumple con la longitud. ")]
        public string? Modelo { get; set; }

        [Required(ErrorMessage = "El Popietario es obligatorio.")]
        public bool Propietario{ get; set; }

        [Required(ErrorMessage = "El Popietario es obligatorio.")]
        public int Proveedor { get; set; }

        [Required(ErrorMessage = "La fecha de compra/renta es obligatoria.")]
        [RegularExpression(@"^\d{2}/\d{2}/\d{4}$",ErrorMessage = "Formato de fecha invalido")]
        [DefaultValue("dd/MM/yyyy")]
        public string? FechaCompraRenta { get; set; }
    }
}
