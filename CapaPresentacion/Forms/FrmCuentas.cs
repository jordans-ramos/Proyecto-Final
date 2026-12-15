using System.Globalization;
using CapaNegocio;
using Entidades;
using Entidades.Interfaces;
using Entidades.Modelos;

namespace CapaPresentacion.Forms
{
    /// <summary>Opción del menú con la que se abrió la pantalla.</summary>
    public enum AccionCuenta
    {
        CrearCuenta,
        ConsultarSaldo,
        Bloquear
    }

    /// <summary>
    /// Pantalla "Gestión de Cuentas Bancarias" del boceto (página 4).
    /// La tabla muestra las cuentas del cliente escrito en "Identificación del cliente" (o todas si está vacío).
    /// </summary>
    public partial class FrmCuentas : Form
    {
        private readonly CuentaServicio servicio;
        private readonly ILog log;
        private readonly AccionCuenta accionInicial;

        public FrmCuentas(CuentaServicio servicio, ILog log, AccionCuenta accionInicial)
        {
            InitializeComponent();
            this.servicio = servicio;
            this.log = log;
            this.accionInicial = accionInicial;
        }

        private void FrmCuentas_Load(object? sender, EventArgs e)
        {
            // Mismo orden que el enum TipoCuenta.
            cmbTipoCuenta.Items.AddRange(new object[] { "Ahorros", "Corriente", "Empresarial" });
            cmbTipoCuenta.SelectedIndex = 0;

            // Botones y campos según el rol (el servicio vuelve a comprobarlo).
            bool puedeOperar = Sesion.Puede(Permiso.OperarCuentas);
            btnCrearCuenta.Enabled = puedeOperar;
            btnDepositar.Enabled = puedeOperar;
            btnRetirar.Enabled = puedeOperar;
            cmbTipoCuenta.Enabled = puedeOperar;
            txtSaldoInicial.Enabled = puedeOperar;
            txtMonto.Enabled = puedeOperar;
            btnConsultarSaldo.Enabled = Sesion.Puede(Permiso.VerCuentas);
            btnBloquear.Enabled = Sesion.Puede(Permiso.BloquearCuentas);

            // El rol Cliente solo trabaja con su propia identificación.
            if (Sesion.UsuarioActual!.Rol == Rol.Cliente)
            {
                txtIdentificacion.Text = Sesion.UsuarioActual.IdentificacionCliente ?? string.Empty;
                txtIdentificacion.ReadOnly = true;
            }

            CargarTabla();

            AcceptButton = accionInicial switch
            {
                AccionCuenta.CrearCuenta => btnCrearCuenta,
                AccionCuenta.Bloquear => btnBloquear,
                _ => btnConsultarSaldo
            };
            ActiveControl = accionInicial == AccionCuenta.CrearCuenta ? txtIdentificacion : txtNumeroCuenta;
        }

        private void btnCrearCuenta_Click(object? sender, EventArgs e)
        {
            if (!LeerDecimal(txtSaldoInicial, permitirCero: true, out decimal saldoInicial))
            {
                Avisar("Ingrese un saldo inicial válido (0 o mayor).");
                txtSaldoInicial.Focus();
                return;
            }

            Ejecutar(() =>
            {
                var tipo = (TipoCuenta)cmbTipoCuenta.SelectedIndex;
                string numero = servicio.CrearCuenta(txtIdentificacion.Text, tipo, saldoInicial);

                txtNumeroCuenta.Text = numero;
                txtSaldoInicial.Clear();
                CargarTabla();
                Informar($"Cuenta creada. N.º de cuenta: {numero}");
            });
        }

        private void btnDepositar_Click(object? sender, EventArgs e) => Mover(servicio.Depositar);

        private void btnRetirar_Click(object? sender, EventArgs e) => Mover(servicio.Retirar);

        /// <summary>Depositar y Retirar hacen lo mismo en pantalla; solo cambia el método del servicio.</summary>
        private void Mover(Func<string, decimal, string> operacion)
        {
            if (!LeerDecimal(txtMonto, permitirCero: false, out decimal monto))
            {
                Avisar("Ingrese un monto válido mayor a cero.");
                txtMonto.Focus();
                return;
            }

            Ejecutar(() =>
            {
                string mensaje = operacion(txtNumeroCuenta.Text, monto);
                txtMonto.Clear();
                CargarTabla();
                Informar(mensaje);
            });
        }

        /// <summary>
        /// Con N.º de cuenta: muestra su saldo.
        /// Sin N.º pero con identificación: muestra en la tabla las cuentas de ese cliente.
        /// </summary>
        private void btnConsultarSaldo_Click(object? sender, EventArgs e)
        {
            if (txtNumeroCuenta.Text.Trim().Length > 0)
            {
                Ejecutar(() => Informar($"Saldo actual de la cuenta {txtNumeroCuenta.Text.Trim()}: {servicio.ConsultarSaldo(txtNumeroCuenta.Text):N2}"));
                return;
            }

            if (txtIdentificacion.Text.Trim().Length > 0)
            {
                CargarTabla();
                if (dgvCuentas.Rows.Count == 0)
                    Informar("El cliente no tiene cuentas registradas.");
                return;
            }

            Avisar("Ingrese el N.º de cuenta, o la identificación del cliente para ver sus cuentas.");
        }

        private void btnBloquear_Click(object? sender, EventArgs e)
        {
            string numero = txtNumeroCuenta.Text.Trim();
            if (numero.Length == 0)
            {
                Avisar("Seleccione una cuenta de la tabla o escriba su número.");
                return;
            }

            if (MessageBox.Show($"¿Bloquear la cuenta {numero}? Ya no podrá recibir depósitos ni retiros.", Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            Ejecutar(() =>
            {
                servicio.Bloquear(numero);
                CargarTabla();
                Informar("Cuenta bloqueada.");
            });
        }

        // Al hacer clic en una fila, su número pasa al formulario.
        private void dgvCuentas_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCuentas.Rows[e.RowIndex].DataBoundItem is not CuentaBancaria cuenta)
                return;

            txtNumeroCuenta.Text = cuenta.NumeroCuenta;
            if (!txtIdentificacion.ReadOnly)
                txtIdentificacion.Text = cuenta.IdentificacionCliente;
        }

        private void CargarTabla()
        {
            Ejecutar(() => dgvCuentas.DataSource = servicio.ObtenerCuentas(txtIdentificacion.Text));
        }

        /// <summary>Acepta punto o coma como separador decimal (100.50 o 100,50).</summary>
        private static bool LeerDecimal(TextBox campo, bool permitirCero, out decimal valor)
        {
            string texto = campo.Text.Trim().Replace(',', '.');
            if (texto.Length == 0 && permitirCero)
            {
                valor = 0;
                return true;
            }

            return decimal.TryParse(texto, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out valor)
                   && (permitirCero ? valor >= 0 : valor > 0);
        }

        private void Informar(string mensaje) =>
            MessageBox.Show(mensaje, Text, MessageBoxButtons.OK, MessageBoxIcon.Information);

        private void Avisar(string mensaje) =>
            MessageBox.Show(mensaje, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        /// <summary>Errores de validación como aviso; los inesperados como error y en errores.log.</summary>
        private void Ejecutar(Action accion)
        {
            try
            {
                accion();
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException || ex is UnauthorizedAccessException)
            {
                Avisar(ex.Message);
            }
            catch (Exception ex)
            {
                log.RegistrarError("Error en Gestión de Cuentas", ex);
                MessageBox.Show("Ocurrió un error. Revise errores.log.", Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
