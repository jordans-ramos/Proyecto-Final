using CapaNegocio;
using Entidades;
using Entidades.Interfaces;

namespace CapaPresentacion.Forms
{
    /// <summary>
    /// Menú principal del boceto: opciones arriba con menús desplegables.
    /// Cada opción se muestra solo si el rol del usuario tiene el permiso.
    /// </summary>
    public partial class FrmPrincipal : Form
    {
        private readonly ClienteServicio clienteServicio;
        private readonly CuentaServicio cuentaServicio;
        private readonly ILog log;

        // Qué permiso necesita cada opción del menú.
        private readonly Dictionary<ToolStripMenuItem, Permiso> permisosPorOpcion;

        public FrmPrincipal(ClienteServicio clienteServicio, CuentaServicio cuentaServicio, ILog log)
        {
            InitializeComponent();
            IsMdiContainer = true;
            this.clienteServicio = clienteServicio;
            this.cuentaServicio = cuentaServicio;
            this.log = log;

            permisosPorOpcion = new Dictionary<ToolStripMenuItem, Permiso>
            {
                [mnuRegistrarCliente] = Permiso.GestionarClientes,
                [mnuModificarCliente] = Permiso.GestionarClientes,
                [mnuEliminarCliente] = Permiso.EliminarClientes,
                [mnuConsultarCliente] = Permiso.VerClientes,

                [mnuCrearCuenta] = Permiso.OperarCuentas,
                [mnuConsultarSaldo] = Permiso.VerCuentas,
                [mnuBloquearCuenta] = Permiso.BloquearCuentas,

                [mnuDeposito] = Permiso.EjecutarTransacciones,
                [mnuRetiro] = Permiso.EjecutarTransacciones,
                [mnuTransferencia] = Permiso.EjecutarTransacciones,
                [mnuHistorial] = Permiso.VerTransacciones,

                [mnuSolicitarCredito] = Permiso.SolicitarCreditos,
                [mnuTablaCuotas] = Permiso.VerCreditos,

                [mnuRepClientesMovimientos] = Permiso.VerReportes,
                [mnuRepCuentasSaldo] = Permiso.VerReportes,
                [mnuRepCreditosAprobados] = Permiso.VerReportes,
                [mnuRepTransferencias] = Permiso.VerReportes,
                [mnuRepMovimientosFecha] = Permiso.VerReportes
            };
        }

        private void FrmPrincipal_Load(object? sender, EventArgs e)
        {
            lblPerfil.Text = $"Perfil: {Sesion.UsuarioActual!.Rol}";
            AplicarPermisos();
        }

        private void AplicarPermisos()
        {
            // Se usa Available (no Visible): Visible devuelve false mientras el menú está cerrado.
            foreach (var (opcion, permiso) in permisosPorOpcion)
                opcion.Available = Sesion.Puede(permiso);

            // Una opción de arriba se muestra solo si tiene al menos una opción permitida.
            foreach (ToolStripMenuItem menu in new[] { mnuClientes, mnuCuentas, mnuTransacciones, mnuCreditos, mnuReportes })
                menu.Available = menu.DropDownItems.OfType<ToolStripMenuItem>().Any(o => o.Available);
        }

        // ---------- Clientes ----------
        private void mnuRegistrarCliente_Click(object? sender, EventArgs e) => AbrirClientes(AccionCliente.Registrar);
        private void mnuModificarCliente_Click(object? sender, EventArgs e) => AbrirClientes(AccionCliente.Modificar);
        private void mnuEliminarCliente_Click(object? sender, EventArgs e) => AbrirClientes(AccionCliente.Eliminar);
        private void mnuConsultarCliente_Click(object? sender, EventArgs e) => AbrirClientes(AccionCliente.Consultar);

        // ---------- Cuentas ----------
        private void mnuCrearCuenta_Click(object? sender, EventArgs e) => AbrirCuentas(AccionCuenta.CrearCuenta);
        private void mnuConsultarSaldo_Click(object? sender, EventArgs e) => AbrirCuentas(AccionCuenta.ConsultarSaldo);
        private void mnuBloquearCuenta_Click(object? sender, EventArgs e) => AbrirCuentas(AccionCuenta.Bloquear);

        // ---------- Módulos que todavía no tienen pantalla ----------
        private void ModuloEnDesarrollo_Click(object? sender, EventArgs e)
        {
            string opcion = (sender as ToolStripMenuItem)?.Text ?? "Esta opción";
            MessageBox.Show($"\"{opcion}\" está en desarrollo.", "Sistema Bancario Inteligente",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void mnuSalir_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void AbrirClientes(AccionCliente accion)
        {
            var frm = new FrmClientes(clienteServicio, log, accion);
            frm.MdiParent = this;
            frm.Show();
        }

        private void AbrirCuentas(AccionCuenta accion)
        {
            var frm = new FrmCuentas(cuentaServicio, log, accion);
            frm.MdiParent = this;
            frm.Show();
        }

        /*
        // ---------- Módulos que todavía no tienen pantalla ----------
        private void AbrirCreditos()
        {
            var frm = new FrmCreditos();
            frm.MdiParent = this;
            frm.Show();
        }
        
        private void AbrirTransacciones()
        {
            var frm = new FrmTransacciones();

            frm.MdiParent = this;

            frm.Show();
        }
        
        private void AbrirReportes()
        {
            var frm = new FrmReportes();
            frm.MdiParent = this;
            frm.Show();
        } 
        */
    }
}
