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
    public partial class FrmCitas : Form
    {
        private readonly CitaBLL _citaBLL = new CitaBLL();
        private readonly PacienteBLL _pacienteBLL = new PacienteBLL();
        private readonly EspecialistaBLL _especialistaBLL = new EspecialistaBLL();
        private readonly Usuario _usuarioActual;
        private int _idCitaSeleccionada = 0;

        public FrmCitas(Usuario usuarioActual)
        {
            InitializeComponent();
            _usuarioActual = usuarioActual;
        }

        private void FrmCitas_Load(object sender, EventArgs e)
        {
            CargarCombos();
            CargarCitas();
            LimpiarCampos();
        }

        private void CargarCombos()
        {
            List<Paciente> pacientes = _pacienteBLL.Listar();
            cmbPaciente.DataSource = null;
            cmbPaciente.DataSource = pacientes;
            cmbPaciente.DisplayMember = "Apellidos";
            cmbPaciente.ValueMember = "IdPaciente";

            List<Especialista> especialistas = _especialistaBLL.Listar();
            cmbEspecialista.DataSource = null;
            cmbEspecialista.DataSource = especialistas;
            cmbEspecialista.DisplayMember = "Apellidos";
            cmbEspecialista.ValueMember = "IdEspecialista";

            if (cmbEstado.Items.Count == 0)
            {
                cmbEstado.Items.AddRange(new object[] { "Pendiente", "Atendida", "Cancelada" });
            }
        }

        private void CargarCitas(string filtro = "")
        {
            dgvCitas.DataSource = null;
            dgvCitas.DataSource = _citaBLL.ListarCitas(filtro);

            foreach (string col in new[] { "IdPaciente", "IdEspecialista", "IdUsuarioRegistro" })
            {
                if (dgvCitas.Columns[col] != null)
                    dgvCitas.Columns[col].Visible = false;
            }
        }

        private void LimpiarCampos()
        {
            _idCitaSeleccionada = 0;
            if (cmbPaciente.Items.Count > 0) cmbPaciente.SelectedIndex = 0;
            if (cmbEspecialista.Items.Count > 0) cmbEspecialista.SelectedIndex = 0;
            dtpFechaCita.Value = DateTime.Today;
            txtHoraCita.Text = "09:00";
            txtMotivo.Clear();
            txtObservaciones.Clear();
            if (cmbEstado.Items.Count > 0) cmbEstado.SelectedItem = "Pendiente";
            txtMotivo.Focus();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!TimeSpan.TryParse(txtHoraCita.Text.Trim(), out TimeSpan hora))
                {
                    MessageBox.Show("Ingrese una hora válida en formato HH:mm (ejemplo: 09:30).", "Hora inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtHoraCita.Focus();
                    return;
                }

                Cita cita = new Cita
                {
                    IdCita = _idCitaSeleccionada,
                    IdPaciente = cmbPaciente.SelectedValue != null ? Convert.ToInt32(cmbPaciente.SelectedValue) : 0,
                    IdEspecialista = cmbEspecialista.SelectedValue != null ? Convert.ToInt32(cmbEspecialista.SelectedValue) : 0,
                    IdUsuarioRegistro = _usuarioActual != null ? _usuarioActual.IdUsuario : 1,
                    FechaCita = dtpFechaCita.Value.Date,
                    HoraCita = hora,
                    Motivo = txtMotivo.Text,
                    Estado = cmbEstado.SelectedItem?.ToString() ?? "Pendiente",
                    Observaciones = txtObservaciones.Text
                };

                if (_citaBLL.Guardar(cita))
                {
                    MessageBox.Show("Cita guardada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarCitas(txtBuscar.Text);
                    LimpiarCampos();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar cita: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_idCitaSeleccionada <= 0)
                {
                    MessageBox.Show("Seleccione una cita de la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                DialogResult resp = MessageBox.Show(
                    "¿Desea eliminar la cita seleccionada?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resp == DialogResult.Yes && _citaBLL.Eliminar(_idCitaSeleccionada))
                {
                    MessageBox.Show("Cita eliminada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarCitas(txtBuscar.Text);
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar cita: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarCitas(txtBuscar.Text);
        }

        private void dgvCitas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCitas.Rows[e.RowIndex].DataBoundItem is DataRowView fila)
            {
                _idCitaSeleccionada = Convert.ToInt32(fila["IdCita"]);
                cmbPaciente.SelectedValue = Convert.ToInt32(fila["IdPaciente"]);
                cmbEspecialista.SelectedValue = Convert.ToInt32(fila["IdEspecialista"]);
                dtpFechaCita.Value = Convert.ToDateTime(fila["FechaCita"]);
                txtHoraCita.Text = fila["HoraCita"] is TimeSpan ts ? ts.ToString(@"hh\:mm") : fila["HoraCita"].ToString();
                txtMotivo.Text = fila["Motivo"]?.ToString() ?? "";
                cmbEstado.SelectedItem = fila["Estado"]?.ToString() ?? "Pendiente";
                txtObservaciones.Text = fila["Observaciones"] == DBNull.Value ? "" : fila["Observaciones"].ToString();
            }
        }
    }
}