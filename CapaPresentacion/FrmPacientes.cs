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
    public partial class FrmPacientes : Form
    {
        private readonly PacienteBLL _pacienteBLL = new PacienteBLL();
        private int _idPacienteSeleccionado = 0;

        public FrmPacientes()
        {
            InitializeComponent();
        }

        private void FrmPacientes_Load(object sender, EventArgs e)
        {
            CargarPacientes();
            LimpiarCampos();
        }

        private void CargarPacientes(string filtro = "")
        {
            dgvPacientes.DataSource = null;
            dgvPacientes.DataSource = _pacienteBLL.Listar(filtro);

            if (dgvPacientes.Columns["Activo"] != null)
                dgvPacientes.Columns["Activo"].Visible = false;
        }

        private void LimpiarCampos()
        {
            _idPacienteSeleccionado = 0;
            txtDocumento.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDocumento.Focus();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Paciente p = new Paciente
                {
                    IdPaciente = _idPacienteSeleccionado,
                    Documento = txtDocumento.Text,
                    Nombres = txtNombres.Text,
                    Apellidos = txtApellidos.Text,
                    Telefono = txtTelefono.Text,
                    Correo = txtCorreo.Text,
                    FechaRegistro = DateTime.Now
                };

                if (_pacienteBLL.Guardar(p))
                {
                    MessageBox.Show("Paciente guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarPacientes(txtBuscar.Text);
                    LimpiarCampos();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar paciente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_idPacienteSeleccionado <= 0)
                {
                    MessageBox.Show("Seleccione un paciente de la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult resp = MessageBox.Show(
                    "¿Desea eliminar el paciente seleccionado?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resp == DialogResult.Yes && _pacienteBLL.Eliminar(_idPacienteSeleccionado))
                {
                    MessageBox.Show("Paciente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarPacientes(txtBuscar.Text);
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar paciente: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarPacientes(txtBuscar.Text);
        }

        private void dgvPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPacientes.Rows[e.RowIndex].DataBoundItem is Paciente pac)
            {
                _idPacienteSeleccionado = pac.IdPaciente;
                txtDocumento.Text = pac.Documento;
                txtNombres.Text = pac.Nombres;
                txtApellidos.Text = pac.Apellidos;
                txtTelefono.Text = pac.Telefono;
                txtCorreo.Text = pac.Correo;
            }
        }
    }
}
