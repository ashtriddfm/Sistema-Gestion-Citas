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
using SistemaGestionCitas.CapaNegocio;

namespace SistemaGestionCitas.CapaPresentacion
{
    public partial class FrmEspecialistas : Form
    {
        private readonly EspecialistaBLL _especialistaBLL = new EspecialistaBLL();
        private int _idEspecialistaSeleccionado = 0;

        public FrmEspecialistas()
        {
            InitializeComponent();
        }

        private void FrmEspecialistas_Load(object sender, EventArgs e)
        {
            CargarEspecialistas();
            LimpiarCampos();
        }

        private void CargarEspecialistas(string filtro = "")
        {
            dgvEspecialistas.DataSource = null;
            dgvEspecialistas.DataSource = _especialistaBLL.Listar(filtro);

            if (dgvEspecialistas.Columns["Activo"] != null)
                dgvEspecialistas.Columns["Activo"].Visible = false;
        }

        private void LimpiarCampos()
        {
            _idEspecialistaSeleccionado = 0;
            txtNombres.Clear();
            txtApellidos.Clear();
            txtEspecialidad.Clear();
            txtTelefono.Clear();
            txtNombres.Focus();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Especialista esp = new Especialista
                {
                    IdEspecialista = _idEspecialistaSeleccionado,
                    Nombres = txtNombres.Text,
                    Apellidos = txtApellidos.Text,
                    Especialidad = txtEspecialidad.Text,
                    Telefono = txtTelefono.Text
                };

                if (_especialistaBLL.Guardar(esp))
                {
                    MessageBox.Show("Especialista guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarEspecialistas(txtBuscar.Text);
                    LimpiarCampos();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar especialista: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_idEspecialistaSeleccionado <= 0)
                {
                    MessageBox.Show("Seleccione un especialista de la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult resp = MessageBox.Show(
                    "¿Desea eliminar el especialista seleccionado?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resp == DialogResult.Yes && _especialistaBLL.Eliminar(_idEspecialistaSeleccionado))
                {
                    MessageBox.Show("Especialista eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarEspecialistas(txtBuscar.Text);
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar especialista: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarEspecialistas(txtBuscar.Text);
        }

        private void dgvEspecialistas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvEspecialistas.Rows[e.RowIndex].DataBoundItem is Especialista esp)
            {
                _idEspecialistaSeleccionado = esp.IdEspecialista;
                txtNombres.Text = esp.Nombres;
                txtApellidos.Text = esp.Apellidos;
                txtEspecialidad.Text = esp.Especialidad;
                txtTelefono.Text = esp.Telefono;
            }
        }
    }
}