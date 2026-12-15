using CapaNegocio;
using Entidades;
using Entidades.Interfaces;
using Entidades.Modelos;

namespace CapaPresentacion.Forms
{
    /// <summary>Opción del menú con la que se abrió la pantalla.</summary>
    public enum AccionCliente
    {
        Registrar,
        Modificar,
        Eliminar,
        Consultar
    }

    /// <summary>
    /// Pantalla "Gestión de Clientes" del boceto (página 3).
    /// Solo muestra datos y llama a ClienteServicio; las reglas están en la capa de negocio.
    /// </summary>
    public partial class FrmClientes : Form
    {
        private readonly ClienteServicio servicio;
        private readonly ILog log;
        private readonly AccionCliente accionInicial;

        public FrmClientes(ClienteServicio servicio, ILog log, AccionCliente accionInicial)
        {
            InitializeComponent();
            this.servicio = servicio;
            this.log = log;
            this.accionInicial = accionInicial;
        }

        private void FrmClientes_Load(object? sender, EventArgs e)
        {
            // Botones según el rol (el servicio vuelve a comprobarlo).
            btnRegistrar.Enabled = Sesion.Puede(Permiso.GestionarClientes);
            btnModificar.Enabled = Sesion.Puede(Permiso.GestionarClientes);
            btnEliminar.Enabled = Sesion.Puede(Permiso.EliminarClientes);

            Ejecutar(() => CargarTabla(servicio.ObtenerTodos()));

            // Según la opción del menú, Enter ejecuta ese botón.
            AcceptButton = accionInicial switch
            {
                AccionCliente.Registrar => btnRegistrar,
                AccionCliente.Modificar => btnModificar,
                AccionCliente.Eliminar => btnEliminar,
                _ => btnBuscar
            };
            ActiveControl = txtIdentificacion;
        }

        private void btnRegistrar_Click(object? sender, EventArgs e)
        {
            if (Ejecutar(() => servicio.Registrar(LeerFormulario())))
            {
                MessageBox.Show("Cliente registrado.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarYRecargar();
            }
        }

        private void btnModificar_Click(object? sender, EventArgs e)
        {
            if (!HayIdentificacion())
                return;

            if (Ejecutar(() => servicio.Modificar(LeerFormulario())))
            {
                MessageBox.Show("Cliente modificado.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarYRecargar();
            }
        }

        private void btnEliminar_Click(object? sender, EventArgs e)
        {
            if (!HayIdentificacion())
                return;

            if (MessageBox.Show($"¿Eliminar al cliente {txtIdentificacion.Text.Trim()}?", Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (Ejecutar(() => servicio.Eliminar(txtIdentificacion.Text)))
            {
                MessageBox.Show("Cliente eliminado.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarYRecargar();
            }
        }

        /// <summary>Busca por identificación; si está vacía, por nombre; si ambos están vacíos, muestra todos.</summary>
        private void btnBuscar_Click(object? sender, EventArgs e)
        {
            string texto = txtIdentificacion.Text.Trim().Length > 0 ? txtIdentificacion.Text : txtNombre.Text;

            Ejecutar(() =>
            {
                List<Cliente> resultados = servicio.Buscar(texto);
                CargarTabla(resultados);

                if (resultados.Count == 1)
                    LlenarFormulario(resultados[0]);
                else if (resultados.Count == 0)
                    MessageBox.Show("No se encontraron clientes.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        // Al hacer clic en una fila, sus datos pasan al formulario para modificar o eliminar.
        private void dgvClientes_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvClientes.Rows[e.RowIndex].DataBoundItem is Cliente cliente)
                LlenarFormulario(cliente);
        }

        private Cliente LeerFormulario()
        {
            return new Cliente(txtIdentificacion.Text, txtNombre.Text, txtCorreo.Text, txtTelefono.Text, txtDireccion.Text);
        }

        private void LlenarFormulario(Cliente cliente)
        {
            txtIdentificacion.Text = cliente.Identificacion;
            txtNombre.Text = cliente.Nombre;
            txtCorreo.Text = cliente.Correo;
            txtTelefono.Text = cliente.Telefono;
            txtDireccion.Text = cliente.Direccion;
        }

        private bool HayIdentificacion()
        {
            if (txtIdentificacion.Text.Trim().Length > 0)
                return true;

            MessageBox.Show("Seleccione un cliente de la tabla o búsquelo por identificación.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        private void LimpiarYRecargar()
        {
            foreach (TextBox campo in new[] { txtIdentificacion, txtNombre, txtCorreo, txtTelefono, txtDireccion })
                campo.Clear();

            Ejecutar(() => CargarTabla(servicio.ObtenerTodos()));
            txtIdentificacion.Focus();
        }

        private void CargarTabla(List<Cliente> clientes)
        {
            dgvClientes.DataSource = clientes;
        }

        /// <summary>
        /// Ejecuta una acción y muestra los errores: los de validación como aviso,
        /// los inesperados como error y en errores.log. Devuelve true si salió bien.
        /// </summary>
        private bool Ejecutar(Action accion)
        {
            try
            {
                accion();
                return true;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                log.RegistrarError("Error en Gestión de Clientes", ex);
                MessageBox.Show("Ocurrió un error. Revise errores.log.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }
    }
}
