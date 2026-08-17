using DL;
using Microsoft.Data.SqlClient;
using ML;


namespace BL
{
    public class Provedoor
    {
        public Result ConsultaProveedor(int? Id)
        {
            Result result = new();
            result.Objects = [];
            Conexion cn = new Conexion();

            SqlParameter[] sqlParameters = {
                new("@Id", Id)
            };

            var response = cn.ExecuteQuery("ConsultaProveedor", sqlParameters);
            if (response.Count > 0)
            {
                foreach (var item in response)
                {
                    Proveedor proveedor = new();
                    proveedor.Id = Convert.ToInt32(item["Id"]);
                    proveedor.Nombre = item["Nombre"].ToString();
                    if (response.Count == 1)
                    {
                        result.Object = proveedor;
                    }
                    else
                    {
                        result.Objects.Add(proveedor);
                    }
                }
                result.Correct = true;
            }
            else
            {
                result.Correct = false;
                result.ErrorMessage = "Proveedor no encontrado";
            }

            return result;
        }
        public Result AltaProveedor(string Nombre)
        {
            Result result = new();
            result.Objects = [];
            Conexion cn = new Conexion();
            Proveedor proveedor = new();

            SqlParameter[] sqlParameters = {
                new("@Nombre", Nombre)
            };

            var response = cn.ExecuteQuery("AltaProveedor", sqlParameters);

            if (response.Count > 0)
            {
                var item = response.LastOrDefault();

                proveedor.Id = Convert.ToInt32(item["Id"]);
                proveedor.Nombre = item["Nombre"].ToString();
                result.Correct = true;
                result.Object = proveedor;
            }
            else
            {
                result.Correct = false;
                result.ErrorMessage = "No fue posible ingresar el nuevo proveedor";
            }

            return result;
        }
    }
}
