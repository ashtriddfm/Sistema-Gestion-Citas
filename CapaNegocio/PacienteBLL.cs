using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaGestionCitas.CapaDatos;
using SistemaGestionCitas.CapaEntidades;

namespace SistemaGestionCitas.CapaNegocio
{
    public class PacienteBLL
    {
        private readonly PacienteDAL _pacienteDAL = new PacienteDAL();

        public List<Paciente> Listar(string filtro = "")
        {
            return _pacienteDAL.Listar(filtro);
        }

        public bool Guardar(Paciente p)
        {
            ValidarPaciente(p);
            p.Documento = p.Documento.Trim();
            p.Nombres = p.Nombres.Trim();
            p.Apellidos = p.Apellidos.Trim();
            p.Telefono = (p.Telefono ?? "").Trim();
            p.Correo = (p.Correo ?? "").Trim();

            if (p.IdPaciente == 0)
            {
                return _pacienteDAL.Insertar(p);
            }
            return _pacienteDAL.Actualizar(p);
        }

        public bool Eliminar(int idPaciente)
        {
            if (idPaciente <= 0)
            {
                throw new ArgumentException("Debe seleccionar un paciente válido para eliminar.");
            }
            return _pacienteDAL.Eliminar(idPaciente);
        }

        private void ValidarPaciente(Paciente p)
        {
            if (p == null)
                throw new ArgumentException("Los datos del paciente son inválidos.");
            if (string.IsNullOrWhiteSpace(p.Documento))
                throw new ArgumentException("El documento es obligatorio.");
            if (string.IsNullOrWhiteSpace(p.Nombres))
                throw new ArgumentException("Los nombres son obligatorios.");
            if (string.IsNullOrWhiteSpace(p.Apellidos))
                throw new ArgumentException("Los apellidos son obligatorios.");
        }
    }
}
