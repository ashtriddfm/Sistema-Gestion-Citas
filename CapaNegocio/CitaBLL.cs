using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaGestionCitas.CapaDatos;
using SistemaGestionCitas.CapaEntidades;

namespace SistemaGestionCitas.CapaNegocio
{
    public class CitaBLL
    {
        private readonly CitaDAL _citaDAL = new CitaDAL();

        public DataTable ListarCitas(string filtro = "")
        {
            return _citaDAL.ListarCitas(filtro);
        }

        public bool Guardar(Cita cita)
        {
            ValidarCita(cita);
            cita.Motivo = cita.Motivo.Trim();
            cita.Estado = cita.Estado.Trim();
            cita.Observaciones = (cita.Observaciones ?? "").Trim();

            if (cita.IdCita == 0)
            {
                return _citaDAL.Insertar(cita);
            }
            return _citaDAL.Actualizar(cita);
        }

        public bool Eliminar(int idCita)
        {
            if (idCita <= 0)
            {
                throw new ArgumentException("Debe seleccionar una cita válida para eliminar.");
            }
            return _citaDAL.Eliminar(idCita);
        }

        private void ValidarCita(Cita cita)
        {
            if (cita == null)
                throw new ArgumentException("Los datos de la cita son inválidos.");
            if (cita.IdPaciente <= 0)
                throw new ArgumentException("Debe seleccionar un paciente.");
            if (cita.IdEspecialista <= 0)
                throw new ArgumentException("Debe seleccionar un especialista.");
            if (cita.IdUsuarioRegistro <= 0)
                throw new ArgumentException("No se detectó un usuario activo válido para el registro.");
            if (string.IsNullOrWhiteSpace(cita.Motivo))
                throw new ArgumentException("El motivo de la cita es obligatorio.");
            if (string.IsNullOrWhiteSpace(cita.Estado))
                throw new ArgumentException("Debe seleccionar un estado para la cita.");
        }
    }
}
