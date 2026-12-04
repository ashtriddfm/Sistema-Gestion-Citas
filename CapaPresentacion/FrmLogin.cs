using System;
using System.Windows.Forms;
using SistemaGestionCitas.CapaEntidades;
using SistemaGestionCitas.CapaNegocio;

namespace SistemaGestionCitas.CapaPresentacion
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioBLL _usuarioBLL = new UsuarioBLL();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                Usuario usuarioAutenticado = _usuarioBLL.IniciarSesion(txtUsuario.Text, txtClave.Text);

                if (usuarioAutenticado != null)
                {
                    this.Hide();
                    FrmPrincipal principal = new FrmPrincipal(usuarioAutenticado);
                    principal.Show();
                    MessageBox.Show(
                        $"Bienvenido/a, {usuarioAutenticado.NombreCompleto} ({usuarioAutenticado.Rol}).",
                        "Acceso concedido",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Aquí más adelante abriremos FrmPrincipal y ocultaremos/cerraremos FrmLogin
                }
                else
                {
                    MessageBox.Show(
                        "Usuario o contraseña incorrectos, o usuario inactivo.",
                        "Acceso denegado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    txtClave.Clear();
                    txtClave.Focus();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Campos requeridos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error al intentar iniciar sesión: {ex.Message}",
                    "Error del sistema",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        
    }
}
