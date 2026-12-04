using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaGestionCitas.CapaEntidades;

namespace SistemaGestionCitas.CapaDatos
{
    public class EspecialistaDAL
    {
        private readonly ConexionDB _conexion = new ConexionDB();

        public List<Especialista> Listar(string filtro = "")
        {
            List<Especialista> lista = new List<Especialista>();
            string sql = @"SELECT IdEspecialista, Nombres, Apellidos, Especialidad, Telefono, Activo
                           FROM Especialistas
                           WHERE Activo = 1
                             AND (@Filtro = '' OR Nombres LIKE @Busqueda OR Apellidos LIKE @Busqueda OR Especialidad LIKE @Busqueda)
                           ORDER BY Apellidos, Nombres;";

            using (SqlConnection con = _conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                string limpio = (filtro ?? "").Trim();
                cmd.Parameters.Add("@Filtro", SqlDbType.VarChar, 100).Value = limpio;
                cmd.Parameters.Add("@Busqueda", SqlDbType.VarChar, 102).Value = $"%{limpio}%";

                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Especialista
                        {
                            IdEspecialista = Convert.ToInt32(dr["IdEspecialista"]),
                            Nombres = dr["Nombres"].ToString(),
                            Apellidos = dr["Apellidos"].ToString(),
                            Especialidad = dr["Especialidad"].ToString(),
                            Telefono = dr["Telefono"] == DBNull.Value ? "" : dr["Telefono"].ToString(),
                            Activo = Convert.ToBoolean(dr["Activo"])
                        });
                    }
                }
            }
            return lista;
        }

        public bool Insertar(Especialista e)
        {
            string sql = @"INSERT INTO Especialistas (Nombres, Apellidos, Especialidad, Telefono, Activo)
                           VALUES (@Nombres, @Apellidos, @Especialidad, @Telefono, 1);";

            using (SqlConnection con = _conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Nombres", SqlDbType.VarChar, 80).Value = e.Nombres;
                cmd.Parameters.Add("@Apellidos", SqlDbType.VarChar, 80).Value = e.Apellidos;
                cmd.Parameters.Add("@Especialidad", SqlDbType.VarChar, 80).Value = e.Especialidad;
                cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 25).Value = (object)e.Telefono ?? DBNull.Value;

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Actualizar(Especialista e)
        {
            string sql = @"UPDATE Especialistas
                           SET Nombres = @Nombres,
                               Apellidos = @Apellidos,
                               Especialidad = @Especialidad,
                               Telefono = @Telefono
                           WHERE IdEspecialista = @IdEspecialista;";

            using (SqlConnection con = _conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@IdEspecialista", SqlDbType.Int).Value = e.IdEspecialista;
                cmd.Parameters.Add("@Nombres", SqlDbType.VarChar, 80).Value = e.Nombres;
                cmd.Parameters.Add("@Apellidos", SqlDbType.VarChar, 80).Value = e.Apellidos;
                cmd.Parameters.Add("@Especialidad", SqlDbType.VarChar, 80).Value = e.Especialidad;
                cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 25).Value = (object)e.Telefono ?? DBNull.Value;

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int idEspecialista)
        {
            string sql = "UPDATE Especialistas SET Activo = 0 WHERE IdEspecialista = @IdEspecialista;";

            using (SqlConnection con = _conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@IdEspecialista", SqlDbType.Int).Value = idEspecialista;

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}