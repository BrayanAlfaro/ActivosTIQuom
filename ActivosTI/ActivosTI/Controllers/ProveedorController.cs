using Microsoft.AspNetCore.Mvc;
using ML;
using System.Text.RegularExpressions;


namespace ActivosTI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProveedorController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get(int? Id)
        {
            Result result = new();

            BL.Provedoor proveedor = new();
            result = proveedor.ConsultaProveedor(Id);

            return Ok(result);
        }

        [HttpPost]
        public IActionResult Post([FromBody] string Nombre)
        {            
            Result result = new();
            if (String.IsNullOrEmpty(Nombre))
            {
                result.ErrorMessage = "Nombre no valido";
                result.Correct = false;
                return BadRequest(result);
            }

            BL.Provedoor proveedor = new();
            result = proveedor.AltaProveedor(Nombre);

            return Ok(result);
        }

    }
}
