using ActivosTI.Input;
using Microsoft.AspNetCore.Mvc;
using ML;
using System.Globalization;

namespace ActivosTI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActivosController : ControllerBase
    {

        [HttpPost("Asignacion")]
        public IActionResult Post([FromBody] AsignacionActivo altaActivo)
        {
            Result result = new();
            BL.Activo activo = new();

            result = activo.Asignacion(altaActivo.id, altaActivo.NumeroEmpleadoAsignado, altaActivo.LocationId, altaActivo.NumeroEmpleadoResponsable);
            return Ok(result);
        }

        [HttpPut("Devolucion")]
        public IActionResult Put([FromBody] DevActivo devActivo)
        {
            Result result = new();
            BL.Activo activo = new();

            result = activo.Devolucion(devActivo.Id, devActivo.NumEmpleadoQueDevuelve, devActivo.Notas);
            return Ok(result);
        }

        [HttpGet]
        public IActionResult Get(string? search, string? status, string? category, int Id= 0)
        {
            Result result = new();
            BL.Activo activo = new();
            result = activo.GetActivos(search, status, category, Id);
            return Ok(result);
        }

        [HttpPost]
        public IActionResult Post([FromBody] AltaActivo altaActivo)
        {
            Result result = new();
            BL.Activo activo = new();

            if (!DateTime.TryParseExact(altaActivo.FechaCompraRenta, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaCompra))
            {
                result.Correct = false;
                result.ErrorMessage = "Formato de fecha inválido. Use el formato dd/MM/yyyy.";
                return BadRequest(result);
            }

            result = activo.AltaActivo(altaActivo.NumeroSerie, altaActivo.Categoria, altaActivo.Marca, altaActivo.Modelo, altaActivo.Propietario, altaActivo.Proveedor, fechaCompra);
            return Ok(result);
        }

        [HttpPut("Mantenimiento")]
        public IActionResult Put([FromBody] ActActivo actualizaActivo)
        {
            Result result = new();
            BL.Activo activo = new();
            result = activo.ActualizaActivo(actualizaActivo.Id,actualizaActivo.usuarioId, "Actualización");
            return Ok(result);
        }

        [HttpDelete("Baja")]
        public IActionResult Delete([FromBody] ActActivo actualizaActivo)
        {
            Result result = new();
            BL.Activo activo = new();
            result = activo.ActualizaActivo(actualizaActivo.Id, actualizaActivo.usuarioId, "Baja");
            return Ok(result);
        }
    }
}
