using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaGestionCitas.CapaDatos
{
    public class ConexionDB
    {
        private readonly string _cadenaConexion =
            @"Server=DESKTOP-LOE9LLM\SQLEXPRESS01;Database=GestionCitas;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(_cadenaConexion);
        }
    }
}
