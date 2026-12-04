using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaGestionCitas.CapaEntidades
{
    public class Especialista
    {
        public int IdEspecialista { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Especialidad { get; set; }
        public string Telefono { get; set; }
        public bool Activo { get; set; }
    }
}
