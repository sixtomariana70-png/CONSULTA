using System.Configuration;
using System.Data.SqlClient;

namespace Datos
{
    public static class Conexion
    {
        // Lee la cadena "NombreConexionBD" del Web.config del proyecto EXAM
        public static SqlConnection Obtener()
        {
            string cadena = ConfigurationManager.ConnectionStrings["NombreConexionBD"].ConnectionString;
            return new SqlConnection(cadena);
        }
    }
}
