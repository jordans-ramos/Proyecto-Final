using CapaNegocio;
using Entidades;
using Entidades.Interfaces;

namespace CapaPresentacion.Forms
{
    /// <summary>
    /// </summary>
    public partial class FrmLogin : Form
    {
        private const int MaximoIntentos = 3;

        private readonly AutenticacionServicio autenticacion;
        private readonly ILog log;
        private int intentosFallidos;

        public FrmLogin(AutenticacionServicio autenticacion, ILog log)
        {
            InitializeComponent();
            this.autenticacion = autenticacion;
            this.log = log;
        }

        private void FrmLogin_Load(object? sender, EventArgs e)
        {
            try
            {
                autenticacion.CrearUsuariosPredefinidos();
            }
            catch (Exception ex)
            {
                log.RegistrarError("No se pudo leer usuarios.json", ex);
                MessageBox.Show("No se pudo leer el archivo de usuarios.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnContinuar.Enabled = false;
            }

            // Ninguna tarjeta viene marcada: el usuario debe elegir su tipo.
            ActiveControl = btnContinuar;
        }

        private void btnContinuar_Click(object? sender, EventArgs e)
        {
            try
            {
                ResultadoLogin resultado = autenticacion.IniciarSesion(
                    txtUsuario.Text,
                    txtClave.Text
                );

                if (resultado.Exitoso)
                {
                    log.RegistrarEvento(
                        $"Inicio de sesión: {Sesion.UsuarioActual!.NombreUsuario} - {Sesion.UsuarioActual.Rol}"
                    );

                    MessageBox.Show(resultado.Mensaje,
                        "Inicio de sesión",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }

                intentosFallidos++;

                if (intentosFallidos >= MaximoIntentos)
                {
                    MessageBox.Show(
                        "Superó el número de intentos permitidos. El sistema se cerrará.",
                        "Acceso bloqueado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    DialogResult = DialogResult.Cancel;
                    Close();
                    return;
                }

                MessageBox.Show(
                    resultado.Mensaje,
                    "Inicio de sesión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUsuario.Clear();
                txtClave.Clear();
                txtUsuario.Focus();
            }
            catch (Exception ex)
            {
                log.RegistrarError("Error al iniciar sesión", ex);

                MessageBox.Show("Ocurrió un error al iniciar sesión.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }
    }
}
