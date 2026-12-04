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
    public class PacienteDAL
    {
        private readonly ConexionDB _conexion = new ConexionDB();

        public List<Paciente> Listar(string filtro = "")
        {
            List<Paciente> lista = new List<Paciente>();
            string sql = @"SELECT IdPaciente, Documento, Nombres, Apellidos, Telefono, Correo, FechaRegistro, Activo
                           FROM Pacientes
                           WHERE Activo = 1
                             AND (@Filtro = '' OR Documento LIKE @Busqueda OR Nombres LIKE @Busqueda OR Apellidos LIKE @Busqueda)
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
                        lista.Add(new Paciente
                        {
                            IdPaciente = Convert.ToInt32(dr["IdPaciente"]),
                            Documento = dr["Documento"].ToString(),
                            Nombres = dr["Nombres"].ToString(),
                            Apellidos = dr["Apellidos"].ToString(),
                            Telefono = dr["Telefono"] == DBNull.Value ? "" : dr["Telefono"].ToString(),
                            Correo = dr["Correo"] == DBNull.Value ? "" : dr["Correo"].ToString(),
                            FechaRegistro = dr["FechaRegistro"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(dr["FechaRegistro"]),
                            Activo = Convert.ToBoolean(dr["Activo"])
                        });
                    }
                }
            }
            return lista;
        }

        public bool Insertar(Paciente p)
        {
            string sql = @"INSERT INTO Pacientes (Documento, Nombres, Apellidos, Telefono, Correo, FechaRegistro, Activo)
                           VALUES (@Documento, @Nombres, @Apellidos, @Telefono, @Correo, @FechaRegistro, 1);";

            using (SqlConnection con = _conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Documento", SqlDbType.VarChar, 25).Value = p.Documento;
                cmd.Parameters.Add("@Nombres", SqlDbType.VarChar, 80).Value = p.Nombres;
                cmd.Parameters.Add("@Apellidos", SqlDbType.VarChar, 80).Value = p.Apellidos;
                cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 25).Value = (object)p.Telefono ?? DBNull.Value;
                cmd.Parameters.Add("@Correo", SqlDbType.VarChar, 100).Value = (object)p.Correo ?? DBNull.Value;
                cmd.Parameters.Add("@FechaRegistro", SqlDbType.DateTime).Value = p.FechaRegistro == DateTime.MinValue ? DateTime.Now : p.FechaRegistro;

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Actualizar(Paciente p)
        {
            string sql = @"UPDATE Pacientes
                           SET Documento = @Documento,
                               Nombres = @Nombres,
                               Apellidos = @Apellidos,
                               Telefono = @Telefono,
                               Correo = @Correo
                           WHERE IdPaciente = @IdPaciente;";

            using (SqlConnection con = _conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@IdPaciente", SqlDbType.Int).Value = p.IdPaciente;
                cmd.Parameters.Add("@Documento", SqlDbType.VarChar, 25).Value = p.Documento;
                cmd.Parameters.Add("@Nombres", SqlDbType.VarChar, 80).Value = p.Nombres;
                cmd.Parameters.Add("@Apellidos", SqlDbType.VarChar, 80).Value = p.Apellidos;
                cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 25).Value = (object)p.Telefono ?? DBNull.Value;
                cmd.Parameters.Add("@Correo", SqlDbType.VarChar, 100).Value = (object)p.Correo ?? DBNull.Value;

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int idPaciente)
        {
            string sql = "UPDATE Pacientes SET Activo = 0 WHERE IdPaciente = @IdPaciente;";

            using (SqlConnection con = _conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@IdPaciente", SqlDbType.Int).Value = idPaciente;

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}