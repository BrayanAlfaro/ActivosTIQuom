using DL;
using Microsoft.Data.SqlClient;
using ML;

namespace BL
{
    public class Usuario
    {
        public Result ConsultaUsuario(string? NumEmpleado)
        {
            Result result = new();
            result.Objects = [];
            Conexion cn = new();
            
            SqlParameter[] sqlParameters = {
                new("@NumEmpleado", NumEmpleado)
            };

            var response = cn.ExecuteQuery("ConsultaUsuario", sqlParameters);
            if (response.Count > 0)
            {
                foreach (var item in response)
                {
                    ML.Usuario usuario = new();
                    usuario.perfil = new ML.Catalogos.General();

                    usuario.Id = Convert.ToInt32(item["Id"]);
                    usuario.NumEmpleado = item["NumEmpleado"].ToString();
                    usuario.Nombre = item["Nombre"].ToString();
                    usuario.Email = item["Email"].ToString();
                    usuario.perfil.Id = Convert.ToInt32(item["PerfilId"]);
                    usuario.perfil.Descripcion = item["Descripcion"].ToString();
                    bool status = Convert.ToBoolean(item["Status"]);
                    usuario.Status = status ? "Activo" : "Inactivo";

                    if (response.Count == 1)
                    {
                        result.Object = usuario;
                    }
                    else
                    {
                        result.Objects.Add(usuario);
                    }

                }
                result.Correct = true;

            }
            else
            {
                result.Correct = false;
                result.ErrorMessage = "Usuario no encontrado";
            }

            return result;
        }

        public Result AltaUsuario(string Nombre, string Email, string Contrasena, int Perfil)
        {
            Result result = new();
            Conexion cn = new();
            ML.Usuario usuario = new();
            usuario.perfil = new ML.Catalogos.General();
            SqlParameter[] sqlParameters = {
                new("@Nombre", Nombre),
                new("@Email", Email),
                new("@Contrasena", Contrasena),
                new("@Perfil", Perfil)
            };
            var response = cn.ExecuteQuery("AltaUsuario", sqlParameters);

            if (response.Count > 0)
            {
                var item = response.LastOrDefault();
                result = ConsultaUsuario(item["NumEmpleado"].ToString()!);
            }
            else
            {
                result.Correct = false;
                result.ErrorMessage = "No se ha podido registrar al usuario";
            }

            return result;
        }

        public Result BajaUsuario(string NumEmpleado)
        {
            Result result = new();
            Conexion cn = new();
            ML.Usuario usuario = new();
            usuario.perfil = new ML.Catalogos.General();
            SqlParameter[] sqlParameters = {
                new("@NumEmpleado", NumEmpleado)
            };

            var response = cn.ExecuteQuery("BajaUsuario", sqlParameters);

            if (response.Count > 0)
            {
                var item = response.LastOrDefault();
                result = ConsultaUsuario(item["NumEmpleado"].ToString()!);
            }
            else
            {
                result.Correct = false;
                result.ErrorMessage = "No se ha podido dar de baja al usuario";
            }

            return result;
        }
    }
}
