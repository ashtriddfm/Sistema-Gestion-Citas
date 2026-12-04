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
    public class CitaDAL
    {
        private readonly ConexionDB _conexion = new ConexionDB();

        public DataTable ListarCitas(string filtro = "")
        {
            DataTable dt = new DataTable();
            string sql = @"SELECT c.IdCita,
                                  c.IdPaciente,
                                  (p.Nombres + ' ' + p.Apellidos) AS Paciente,
                                  c.IdEspecialista,
                                  (e.Nombres + ' ' + e.Apellidos + ' - ' + e.Especialidad) AS Especialista,
                                  c.IdUsuarioRegistro,
                                  c.FechaCita,
                                  c.HoraCita,
                                  c.Motivo,
                                  c.Estado,
                                  c.Observaciones
                           FROM Citas c
                           INNER JOIN Pacientes p ON c.IdPaciente = p.IdPaciente
                           INNER JOIN Especialistas e ON c.IdEspecialista = e.IdEspecialista
                           WHERE (@Filtro = ''
                                  OR p.Nombres LIKE @Busqueda
                                  OR p.Apellidos LIKE @Busqueda
                                  OR e.Nombres LIKE @Busqueda
                                  OR e.Apellidos LIKE @Busqueda
                                  OR e.Especialidad LIKE @Busqueda
                                  OR c.Estado LIKE @Busqueda
                                  OR c.Motivo LIKE @Busqueda)
                           ORDER BY c.FechaCita DESC, c.HoraCita DESC;";

            using (SqlConnection con = _conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                string limpio = (filtro ?? "").Trim();
                cmd.Parameters.Add("@Filtro", SqlDbType.VarChar, 100).Value = limpio;
                cmd.Parameters.Add("@Busqueda", SqlDbType.VarChar, 102).Value = $"%{limpio}%";

                con.Open();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public bool Insertar(Cita cita)
        {
            string sql = @"INSERT INTO Citas (IdPaciente, IdEspecialista, IdUsuarioRegistro, FechaCita, HoraCita, Motivo, Estado, Observaciones)
                           VALUES (@IdPaciente, @IdEspecialista, @IdUsuarioRegistro, @FechaCita, @HoraCita, @Motivo, @Estado, @Observaciones);";

            using (SqlConnection con = _conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@IdPaciente", SqlDbType.Int).Value = cita.IdPaciente;
                cmd.Parameters.Add("@IdEspecialista", SqlDbType.Int).Value = cita.IdEspecialista;
                cmd.Parameters.Add("@IdUsuarioRegistro", SqlDbType.Int).Value = cita.IdUsuarioRegistro;
                cmd.Parameters.Add("@FechaCita", SqlDbType.Date).Value = cita.FechaCita.Date;
                cmd.Parameters.Add("@HoraCita", SqlDbType.Time).Value = cita.HoraCita;
                cmd.Parameters.Add("@Motivo", SqlDbType.VarChar, 200).Value = cita.Motivo;
                cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 30).Value = cita.Estado;
                cmd.Parameters.Add("@Observaciones", SqlDbType.VarChar, 300).Value =
                    string.IsNullOrWhiteSpace(cita.Observaciones) ? (object)DBNull.Value : cita.Observaciones;

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Actualizar(Cita cita)
        {
            string sql = @"UPDATE Citas
                           SET IdPaciente = @IdPaciente,
                               IdEspecialista = @IdEspecialista,
                               FechaCita = @FechaCita,
                               HoraCita = @HoraCita,
                               Motivo = @Motivo,
                               Estado = @Estado,
                               Observaciones = @Observaciones
                           WHERE IdCita = @IdCita;";

            using (SqlConnection con = _conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@IdCita", SqlDbType.Int).Value = cita.IdCita;
                cmd.Parameters.Add("@IdPaciente", SqlDbType.Int).Value = cita.IdPaciente;
                cmd.Parameters.Add("@IdEspecialista", SqlDbType.Int).Value = cita.IdEspecialista;
                cmd.Parameters.Add("@FechaCita", SqlDbType.Date).Value = cita.FechaCita.Date;
                cmd.Parameters.Add("@HoraCita", SqlDbType.Time).Value = cita.HoraCita;
                cmd.Parameters.Add("@Motivo", SqlDbType.VarChar, 200).Value = cita.Motivo;
                cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 30).Value = cita.Estado;
                cmd.Parameters.Add("@Observaciones", SqlDbType.VarChar, 300).Value =
                    string.IsNullOrWhiteSpace(cita.Observaciones) ? (object)DBNull.Value : cita.Observaciones;

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Eliminar(int idCita)
        {
            string sql = "DELETE FROM Citas WHERE IdCita = @IdCita;";

            using (SqlConnection con = _conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@IdCita", SqlDbType.Int).Value = idCita;

                con.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
