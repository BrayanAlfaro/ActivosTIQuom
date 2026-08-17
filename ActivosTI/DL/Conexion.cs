using Microsoft.Data.SqlClient;
using System.Data;

namespace DL
{
    public class Conexion
    {
        internal string ConnectionString { get; set; }
        public Conexion()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
            builder.DataSource = "DESKTOP-I6HE8BB";
            builder.InitialCatalog = "ActivosTI";
            builder.UserID = "";
            builder.Password = "";
            builder.ConnectTimeout = 30;
            builder.TrustServerCertificate = true;
            ConnectionString = builder.ConnectionString;
        }
        public List<Dictionary<string, object>> ExecuteQuery(string procedure,SqlParameter[] parameter)
        {
            Conexion conexion = new Conexion();
            using (SqlConnection connection = new SqlConnection(conexion.ConnectionString))
            {
                try
                {
                    using (SqlCommand cmd = new SqlCommand(procedure, connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        if (parameter != null)
                        {
                            cmd.Parameters.AddRange(parameter);
                        }

                        DataTable dt = new DataTable();

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                        var resultado = dt.AsEnumerable()
                        .Select(row => dt.Columns
                        .Cast<DataColumn>()
                        .ToDictionary(
                            column => column.ColumnName,
                            column => row[column] == DBNull.Value
                                ? null
                                : row[column]
                        )).ToList();

                        return resultado;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }            
        }
    }


}
