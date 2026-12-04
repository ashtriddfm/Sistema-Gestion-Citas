using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaGestionCitas.CapaDatos;
using SistemaGestionCitas.CapaEntidades;

namespace SistemaGestionCitas.CapaNegocio
{
    public class EspecialistaBLL
    {
        private readonly EspecialistaDAL _especialistaDAL = new EspecialistaDAL();

        public List<Especialista> Listar(string filtro = "")
        {
            return _especialistaDAL.Listar(filtro);
        }

        public bool Guardar(Especialista e)
        {
            ValidarEspecialista(e);
            e.Nombres = e.Nombres.Trim();
            e.Apellidos = e.Apellidos.Trim();
            e.Especialidad = e.Especialidad.Trim();
            e.Telefono = (e.Telefono ?? "").Trim();

            if (e.IdEspecialista == 0)
            {
                return _especialistaDAL.Insertar(e);
            }
            return _especialistaDAL.Actualizar(e);
        }

        public bool Eliminar(int idEspecialista)
        {
            if (idEspecialista <= 0)
            {
                throw new ArgumentException("Debe seleccionar un especialista válido para eliminar.");
            }
            return _especialistaDAL.Eliminar(idEspecialista);
        }

        private void ValidarEspecialista(Especialista e)
        {
            if (e == null)
                throw new ArgumentException("Los datos del especialista son inválidos.");
            if (string.IsNullOrWhiteSpace(e.Nombres))
                throw new ArgumentException("Los nombres son obligatorios.");
            if (string.IsNullOrWhiteSpace(e.Apellidos))
                throw new ArgumentException("Los apellidos son obligatorios.");
            if (string.IsNullOrWhiteSpace(e.Especialidad))
                throw new ArgumentException("La especialidad es obligatoria.");
        }
    }
}
