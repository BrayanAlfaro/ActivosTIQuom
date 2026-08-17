using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ML
{
    public class Asignacion
    {
        public int Id { get; set; }
        public int ActivoId { get; set; }
        public int UsuarioAsignadoId { get; set; }
        public DateTime FechaAsignado { get; set; }
        public int UsuarioQueAsignaId { get; set; }
        public DateTime FechaDevuelto { get; set; }
        public int UsuarioQueDevuelveId { get; set; }
        public string? Notas { get; set; }

    }
}
