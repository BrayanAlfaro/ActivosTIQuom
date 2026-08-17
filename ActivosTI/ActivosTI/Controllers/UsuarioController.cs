using Microsoft.AspNetCore.Mvc;
using ML;
using System.Text.RegularExpressions;

namespace ActivosTI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        
        [HttpGet]
        public IActionResult Get(string? NumEmpleado)
        {

            Result result = new();
            if (!String.IsNullOrEmpty(NumEmpleado))
            {
                if (!Regex.IsMatch(NumEmpleado, @"^\d{5}$"))
                {
                    result.Correct = false;
                    result.ErrorMessage = "Numero de empleado no valido";
                    return BadRequest(result);
                }
            }            

            BL.Usuario user = new();
            result = user.ConsultaUsuario(NumEmpleado);

            return Ok(result);
        }
        
        [HttpPost]
        public IActionResult Post([FromBody] Input.AltaUsuario altaUsuario)
        {           
            Result result = new();
            BL.Usuario user = new();
            result = user.AltaUsuario(altaUsuario.Nombre, altaUsuario.Email, altaUsuario.Contrasena, altaUsuario.Perfil);
            return Ok(result);
        }
        
        [HttpDelete("{NumEmpleado}")]
        public IActionResult Delete(string NumEmpleado)
        {
            Result result = new();
            if (!Regex.IsMatch(NumEmpleado, @"^\d{5}$"))
            {
                result.Correct = false;
                result.ErrorMessage = "Numero de empleado no valido";
                return BadRequest(result);
            }

            BL.Usuario user = new BL.Usuario();
            result = user.BajaUsuario(NumEmpleado);

            return Ok(result);
        }
    }
}
