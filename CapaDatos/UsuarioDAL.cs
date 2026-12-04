using System;
using System.Data;
using System.Data.SqlClient;
using SistemaGestionCitas.CapaEntidades;

namespace SistemaGestionCitas.CapaDatos
{
    public class UsuarioDAL
    {
        private readonly ConexionDB _conexion = new ConexionDB();

        public Usuario ValidarAcceso(string nombreUsuario, string claveHash)
        {
            Usuario usuario = null;
            string sql = @"SELECT IdUsuario, NombreCompleto, NombreUsuario, Rol, Activo 
                           FROM Usuarios 
                           WHERE NombreUsuario = @Usuario AND ClaveHash = @ClaveHash AND Activo = 1;";

            using (SqlConnection con = _conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Usuario", SqlDbType.VarChar, 50).Value = nombreUsuario;
                cmd.Parameters.Add("@ClaveHash", SqlDbType.VarChar, 64).Value = claveHash;

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        usuario = new Usuario
                        {
                            IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                            NombreCompleto = dr["NombreCompleto"].ToString(),
                            NombreUsuario = dr["NombreUsuario"].ToString(),
                            Rol = dr["Rol"].ToString(),
                            Activo = Convert.ToBoolean(dr["Activo"])
                        };
                    }
                }
            }
            return usuario;
        }
    }
}