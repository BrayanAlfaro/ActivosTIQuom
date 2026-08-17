using DL;
using Microsoft.Data.SqlClient;
using ML;
using System;

namespace BL
{
    public class Activo
    {
        public Result GetActivos(string search, string status, string category, int id = 0)
        {
            Result result = new();
            result.Objects = [];
            Conexion cn = new();

            SqlParameter[] sqlParameters = {
                new("@id", id != 0 ? id : null),
                new("@search", !String.IsNullOrEmpty(search) ? search : null),
                new("@status", !String.IsNullOrEmpty(status) ? status : null),
                new("@category", !String.IsNullOrEmpty(category) ? category : null)
            };

            var response = cn.ExecuteQuery("ConsultaActivo", sqlParameters);

            if (response.Count > 0)
            {
                foreach (var item in response)
                {
                    ML.Activo activo = new();
                    activo.Category = new ML.Catalogos.General();
                    activo.OwnershipType = new ML.Catalogos.General();
                    activo.Status = new ML.Catalogos.General();
                    activo.CurrentLocatrion = new ML.Catalogos.General();
                    activo.Supplier = new ML.Proveedor();

                    activo.Id = Convert.ToInt32(item["Id"]);
                    activo.AssetCode = item["AssetCode"]?.ToString();
                    activo.SerialNumber = item["SerialNumber"]?.ToString();
                    activo.Category.Id = Convert.ToInt32(item["CategoryId"]);
                    activo.Category.Descripcion = item["ACDesc"].ToString();
                    activo.Brand = item["Brand"].ToString();
                    activo.Model = item["Model"].ToString();
                    activo.OwnershipType.Id = Convert.ToInt32(item["OwnershipType"]);
                    activo.OwnershipType.Descripcion = activo.OwnershipType.Id == 1 ? "Propio" : "Rentado";
                    activo.Supplier.Id = Convert.ToInt32(item["SupplierId"]);
                    activo.Supplier.Nombre = item["Nombre"].ToString();
                    activo.Status.Id = Convert.ToInt32(item["StatusId"]);
                    activo.Status.Descripcion = item["StatusDesc"].ToString();
                    activo.CurrentLocatrion.Id = Convert.ToInt32(item["CurrentLocation"]);
                    activo.CurrentLocatrion.Descripcion = item["LDesc"]?.ToString();
                    activo.PurchaseDate = item.ContainsKey("PurchaseDate") ? Convert.ToDateTime(item["PurchaseDate"]) : DateTime.MinValue;
                    activo.RentalEndDate = item.ContainsKey("RentalEndDate") ? Convert.ToDateTime(item["RentalEndDate"]) : DateTime.MinValue;
                    activo.CreatedAt = item.ContainsKey("CreatedAt") ? Convert.ToDateTime(item["CreatedAt"]) : DateTime.MinValue;
                    activo.UpdatedAt = item.ContainsKey("UpdatedAt") ? Convert.ToDateTime(item["UpdatedAt"]) : DateTime.MinValue;

                    if (response.Count == 1)
                    {
                        result.Object = activo;
                    }
                    else
                    {
                        result.Objects.Add(activo);
                    }
                }
                result.Correct = true;
            }
            else
            {
                result.Correct = false;
                result.ErrorMessage = "No se encontraron activos.";
            }
            return result;
        }

        public Result AltaActivo(string NumeroSerie, int Categoria, string Marca, string Modelo, bool Propietario, int Proveedor, DateTime FechaCompraRenta)
        {
            Result result = new();
            result.Objects = [];
            Conexion cn = new();

            string fechaCompra = "@RentalEndDate";

            if (Propietario)
            {
                fechaCompra = "@PurchaseDate";
            }

            SqlParameter[] sqlParameters = {
                new("@SerialNumber", NumeroSerie),
                new("@CategoryId", Categoria),
                new("@Brand", Marca),
                new("@Model", Modelo),
                new("@OwnershipType", Propietario),
                new("@SupplierId", Proveedor),
                new(fechaCompra, FechaCompraRenta)
            };

            var response = cn.ExecuteQuery("AltaActivo", sqlParameters);

            if (response.Count > 0)
            {
                var item = response.LastOrDefault();
                result = GetActivos("", "", "", Convert.ToInt32(item["Id"]));
            }
            else
            {
                result.Correct = false;
                result.ErrorMessage = "No se ha podido registrar el activo";

            }
            return result;
        }

        public Result ActualizaActivo(int Id, int usuarioId, string Accion)
        {
            Result result = new();
            result.Objects = [];
            Conexion cn = new();
            int status = 3;
            int location = 1;

            if (Accion == "Baja")
            {
                status = 4;
                location = 2;
            }
            SqlParameter[] sqlParameters = {
                new("@Id", Id),
                new("@TipoMovimiento", Accion),
                new("@statusId", status),
                new("@locationId", location),
                new("@UsuarioId", usuarioId),
            };

            var response = cn.ExecuteQuery("ActualizaActivo", sqlParameters);

            if (response.Count > 0)
            {
                var item = response.LastOrDefault();
                result = GetActivos("", "", "", Convert.ToInt32(item["Id"]));
            }
            else
            {
                result.Correct = false;
                result.ErrorMessage = "No se ha podido registrar el activo";

            }
            return result;
        }

        public Result GetAsignacionesActivas(int IdActivo)
        {
            Result result = new();
            result.Objects = [];
            Conexion cn = new();
            SqlParameter[] sqlParameters = {
                new("@ActivoId", IdActivo)
            };

            var response = cn.ExecuteQuery("ConsultaAsignacionActivas", sqlParameters);
            if (response.Count > 0)
            {
                var item = response.LastOrDefault();

                Asignacion asignacion = new();
                asignacion.Id = Convert.ToInt32(item["Id"]);
                asignacion.ActivoId = Convert.ToInt32(item["ActivoId"]);
                asignacion.UsuarioAsignadoId = Convert.ToInt32(item["UsuarioId"]);
                asignacion.FechaAsignado = Convert.ToDateTime(item["FechaAsignado"]);
                asignacion.UsuarioQueAsignaId = Convert.ToInt32(item["AsigandoPorId"]);
                asignacion.FechaDevuelto = item.ContainsKey("FechaDevuelto") ? Convert.ToDateTime(item["FechaDevuelto"]) : DateTime.MinValue;
                asignacion.UsuarioQueDevuelveId = item.ContainsKey("DevueltoPorId") ? Convert.ToInt32(item["DevueltoPorId"]) : 0;
                if (item["Notas"] != null)
                {
                    asignacion.Notas = item["Notas"].ToString();
                }
                else
                {
                    asignacion.Notas = "";
                }

                    result.Object = asignacion;
                result.Correct = true;
            }
            else
            {
                result.Correct = false;
                result.ErrorMessage = "No se encontraron asignaciones activas.";
            }
            return result;
        }
        public Result Asignar(int Id, int IdEmpleadoAsigando, int LocationId, int IdEmpleadoResponsable)
        {
            Result result = new();
            result.Objects = [];
            Conexion cn = new();
            SqlParameter[] sqlParameters = {
                new("@ActivoId", Id),
                new("@UsuarioId", IdEmpleadoAsigando),
                new("@AsigandoPorId", IdEmpleadoResponsable),
                new("@LocationId", LocationId)
            };
            var response = cn.ExecuteQuery("AsignacionActivo", sqlParameters);
            if (response.Count > 0)
            {
                var item = response.LastOrDefault();
                result = GetAsignacionesActivas(Convert.ToInt32(item["Id"]));
            }
            else
            {
                result.Correct = false;
                result.ErrorMessage = "No se ha podido asignar el activo";
            }
            return result;
        }

        public Result DevolverActivo(int Id, int IdUsuarioQueDevulve, string Observaciones, int AsignacionId)
        {
            Result result = new();
            result.Objects = [];
            Conexion cn = new();
            SqlParameter[] sqlParameters = {
                new("@ActivoId", Id),
                new("@DevueltoPorId", IdUsuarioQueDevulve),
                new("@Notas", Observaciones),
                new("@AsignacionId", AsignacionId)
            };
            var response = cn.ExecuteQuery("DevolucionActivo", sqlParameters);
            if (response.Count > 0)
            {
                var item = response.LastOrDefault();
                result = GetAsignacionesActivas(Convert.ToInt32(item["Id"]));
            }
            else
            {
                result.Correct = false;
                result.ErrorMessage = "No se ha podido devolver el activo";
            }
            return result;
        }

        public Result Asignacion(int Id, string NumEmpleadoAsigando, int LocationId, string NumEmpleadoResponsable)
        {
            Result result = new();
            result.Objects = [];
            Conexion cn = new();

            result = GetActivos("", "", "", Id);

            if (result.Correct)
            {
                ML.Activo activo = (ML.Activo)result.Object;

                if (activo.Status.Id != 1)
                {
                    result = new();
                    result.Correct = false;
                    result.ErrorMessage = "El activo no se encuentra disponible";
                    return result;
                }

                result = new();
                result = new Usuario().ConsultaUsuario(NumEmpleadoAsigando);

                if (!result.Correct)
                {
                    result = new();
                    result.ErrorMessage = "El empleado asignado no existe";
                    return result;
                }

                ML.Usuario empleadoAsignado = (ML.Usuario)result.Object;                

                if (empleadoAsignado.Status == "Inactivo")
                {
                    result = new();
                    result.Correct = false;
                    result.ErrorMessage = "El empleado asignado esta Inactivo";
                    return result;
                }
                
                result = new();
                result = new Usuario().ConsultaUsuario(NumEmpleadoResponsable);

                if (!result.Correct)
                {
                    result.ErrorMessage = "El empleado responsable no existe";
                    return result;
                }

                ML.Usuario empleadoResponsable = (ML.Usuario)result.Object;

                if (empleadoResponsable.Status == "Inactivo")
                {
                    result = new();
                    result.Correct = false;
                    result.ErrorMessage = "El empleado responsable esta Inactivo";
                    return result;
                }

                result = new();
                result = GetAsignacionesActivas(Id);

                if (result.Correct)
                {
                    result = new();
                    result.Correct = false;
                    result.ErrorMessage = "El activo ya se encuentra asignado";
                    return result;
                }

                result = Asignar(Id, empleadoAsignado.Id, LocationId, empleadoResponsable.Id);

            }
            return result;
        }

        public Result Devolucion(int Id, string NumEmpleadoQueDevuelve,string Observaciones)
        {
            Result result = new();
            result.Objects = [];
            Conexion cn = new();

            result = GetAsignacionesActivas(Id);

            if (!result.Correct)
            {
                return result;
            }

            Asignacion asignacion = (Asignacion)result.Object;

            result = new();
            result = new Usuario().ConsultaUsuario(NumEmpleadoQueDevuelve);

            if (!result.Correct)
            {
                result.ErrorMessage = "El empleado responsable no existe";
                return result;
            }

            ML.Usuario empleadoResponsable = (ML.Usuario)result.Object;

            if (empleadoResponsable.Status == "Inactivo")
            {
                result = new();
                result.Correct = false;
                result.ErrorMessage = "El empleado responsable esta Inactivo";
                return result;
            }

            result = new Result();
            result = DevolverActivo(Id, empleadoResponsable.Id, Observaciones, asignacion.Id);

            if (!result.Correct)
            {
                result = new();
                result.Correct = true;
                result.ErrorMessage = "Aignación cerrada.";
            }

            return result;
        }
    }
}
