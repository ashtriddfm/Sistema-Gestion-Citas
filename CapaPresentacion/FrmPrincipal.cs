using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaGestionCitas.CapaEntidades;

namespace SistemaGestionCitas.CapaPresentacion
{
    public partial class FrmPrincipal : Form
    {
        private readonly Usuario _usuarioActual;
        private bool _cerrandoSesion = false;

        public FrmPrincipal(Usuario usuarioActual)
        {
            InitializeComponent();
            _usuarioActual = usuarioActual;
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            if (_usuarioActual != null)
            {
                lblUsuarioActivo.Text = $"Usuario: {_usuarioActual.NombreCompleto} ({_usuarioActual.NombreUsuario})";
                lblRolActivo.Text = $"Rol: {_usuarioActual.Rol}";
            }
        }

        private void menuPacientes_Click(object sender, EventArgs e)
        {
            FrmPacientes frmPacientes = new FrmPacientes();
            frmPacientes.ShowDialog();
        }

        private void menuEspecialistas_Click(object sender, EventArgs e)
        {
            FrmEspecialistas frmEspecialistas = new FrmEspecialistas();
            frmEspecialistas.ShowDialog();
        }

        private void menuCitas_Click(object sender, EventArgs e)
        {
            FrmCitas frmCitas = new FrmCitas(_usuarioActual);
            frmCitas.ShowDialog();
        }

        private void menuReportes_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Módulo de Reportes en construcción.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void menuCerrarSesion_Click(object sender, EventArgs e)
        {
            _cerrandoSesion = true;
            FrmLogin login = new FrmLogin();
            login.Show();
            this.Close();
        }

        private void menuSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!_cerrandoSesion && e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
    }
}
