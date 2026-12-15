using CapaDatos;
using CapaDatos.Interfaces;
using Entidades;
using Entidades.Interfaces;
using Entidades.Modelos;

namespace CapaNegocio
{
    /// <summary>
    /// Reglas del módulo Gestión de Cuentas Bancarias (pseudocódigo del documento):
    /// crear cuenta, depositar, retirar, consultar saldo y bloquear.
    /// Cada depósito y retiro también se registra en transacciones.json.
    /// </summary>
    public class CuentaServicio
    {
        private const int PrimerNumeroCuenta = 1001;

        private readonly IRepositorio<CuentaBancaria> repositorioCuentas;
        private readonly IRepositorio<Cliente> repositorioClientes;
        private readonly IRepositorio<Transaccion> repositorioTransacciones;
        private readonly ILog log;

        public CuentaServicio(IRepositorio<CuentaBancaria> repositorioCuentas, IRepositorio<Cliente> repositorioClientes,
                              IRepositorio<Transaccion> repositorioTransacciones, ILog log)
        {
            this.repositorioCuentas = repositorioCuentas;
            this.repositorioClientes = repositorioClientes;
            this.repositorioTransacciones = repositorioTransacciones;
            this.log = log;
        }

        /// <summary>
        /// Cuentas para la tabla. Si se indica una identificación, solo las de ese cliente.
        /// El rol Cliente siempre ve solo sus propias cuentas.
        /// </summary>
        public List<CuentaBancaria> ObtenerCuentas(string? identificacionCliente = null)
        {
            Sesion.Exigir(Permiso.VerCuentas);

            if (EsRolCliente())
                identificacionCliente = Sesion.UsuarioActual!.IdentificacionCliente;

            IEnumerable<CuentaBancaria> cuentas = LeerCuentas();
            if (!string.IsNullOrWhiteSpace(identificacionCliente))
                cuentas = cuentas.Where(c => c.IdentificacionCliente == identificacionCliente.Trim());

            return cuentas.OrderBy(c => c.NumeroCuenta).ToList();
        }

        /// <summary>Abre una cuenta y devuelve su número.</summary>
        public string CrearCuenta(string identificacionCliente, TipoCuenta tipo, decimal saldoInicial)
        {
            Sesion.Exigir(Permiso.OperarCuentas);
            identificacionCliente = (identificacionCliente ?? string.Empty).Trim();

            if (!repositorioClientes.LeerJson(RutasArchivos.Clientes).Any(c => c.Identificacion == identificacionCliente))
                throw new InvalidOperationException("Cliente no encontrado. Regístrelo primero en Gestión de Clientes.");

            if (saldoInicial < 0)
                throw new ArgumentException("Saldo inicial inválido.");

            List<CuentaBancaria> cuentas = LeerCuentas();
            string numeroCuenta = GenerarNumeroCuenta(cuentas);

            // SEGÚN tipoCuenta: se crea la clase hija que corresponde.
            CuentaBancaria cuenta = tipo switch
            {
                TipoCuenta.Ahorros => new CuentaAhorros(numeroCuenta, identificacionCliente, saldoInicial),
                TipoCuenta.Corriente => new CuentaCorriente(numeroCuenta, identificacionCliente, saldoInicial),
                TipoCuenta.Empresarial => new CuentaEmpresarial(numeroCuenta, identificacionCliente, saldoInicial),
                _ => throw new ArgumentException("Tipo de cuenta inválido.")
            };

            cuentas.Add(cuenta);
            GuardarCuentas(cuentas);
            log.RegistrarEvento($"Cuenta creada: {numeroCuenta} ({cuenta.Tipo}) para {identificacionCliente} | usuario: {Sesion.UsuarioActual!.NombreUsuario}");
            return numeroCuenta;
        }

        public string Depositar(string numeroCuenta, decimal monto)
        {
            Sesion.Exigir(Permiso.OperarCuentas);
            ValidarMonto(monto);

            List<CuentaBancaria> cuentas = LeerCuentas();
            CuentaBancaria cuenta = BuscarCuentaActiva(cuentas, numeroCuenta);

            cuenta.ProcesarTransaccion(monto, "Depósito");
            RegistrarMovimiento(cuentas, TipoTransaccion.Deposito, monto, cuenta);

            return $"Depósito realizado. Nuevo saldo: {cuenta.ConsultarSaldo():N2}";
        }

        public string Retirar(string numeroCuenta, decimal monto)
        {
            Sesion.Exigir(Permiso.OperarCuentas);
            ValidarMonto(monto);

            List<CuentaBancaria> cuentas = LeerCuentas();
            CuentaBancaria cuenta = BuscarCuentaActiva(cuentas, numeroCuenta);

            // Cada tipo de cuenta valida sus fondos a su manera (polimorfismo).
            if (!cuenta.ValidarFondos(monto))
                throw new InvalidOperationException("Fondos insuficientes.");

            cuenta.ProcesarTransaccion(monto, "Retiro");
            RegistrarMovimiento(cuentas, TipoTransaccion.Retiro, monto, cuenta);

            return $"Retiro realizado. Nuevo saldo: {cuenta.ConsultarSaldo():N2}";
        }

        public decimal ConsultarSaldo(string numeroCuenta)
        {
            Sesion.Exigir(Permiso.VerCuentas);
            CuentaBancaria cuenta = BuscarCuenta(LeerCuentas(), numeroCuenta);

            if (EsRolCliente() && cuenta.IdentificacionCliente != Sesion.UsuarioActual!.IdentificacionCliente)
                throw new UnauthorizedAccessException("Solo puede consultar sus propias cuentas.");

            return cuenta.ConsultarSaldo();
        }

        public void Bloquear(string numeroCuenta)
        {
            Sesion.Exigir(Permiso.BloquearCuentas);

            List<CuentaBancaria> cuentas = LeerCuentas();
            CuentaBancaria cuenta = BuscarCuenta(cuentas, numeroCuenta);

            if (cuenta.Bloqueada)
                throw new InvalidOperationException("La cuenta ya está bloqueada.");

            cuenta.Bloquear();
            GuardarCuentas(cuentas);
            log.RegistrarEvento($"Cuenta bloqueada: {cuenta.NumeroCuenta} | usuario: {Sesion.UsuarioActual!.NombreUsuario}");
        }

        private static bool EsRolCliente() => Sesion.UsuarioActual?.Rol == Rol.Cliente;

        private static void ValidarMonto(decimal monto)
        {
            if (monto <= 0)
                throw new ArgumentException("Monto inválido.");
        }

        /// <summary>Número único: el mayor existente + 1, empezando en 1001.</summary>
        private static string GenerarNumeroCuenta(List<CuentaBancaria> cuentas)
        {
            int mayor = cuentas
                .Select(c => int.TryParse(c.NumeroCuenta, out int n) ? n : 0)
                .DefaultIfEmpty(PrimerNumeroCuenta - 1)
                .Max();

            return Math.Max(mayor + 1, PrimerNumeroCuenta).ToString();
        }

        private static CuentaBancaria BuscarCuenta(List<CuentaBancaria> cuentas, string numeroCuenta)
        {
            numeroCuenta = (numeroCuenta ?? string.Empty).Trim();
            if (numeroCuenta.Length == 0)
                throw new ArgumentException("Ingrese el número de cuenta.");

            return cuentas.FirstOrDefault(c => c.NumeroCuenta == numeroCuenta)
                ?? throw new InvalidOperationException("Cuenta inexistente.");
        }

        private static CuentaBancaria BuscarCuentaActiva(List<CuentaBancaria> cuentas, string numeroCuenta)
        {
            CuentaBancaria cuenta = BuscarCuenta(cuentas, numeroCuenta);
            if (cuenta.Bloqueada)
                throw new InvalidOperationException("La cuenta está bloqueada.");
            return cuenta;
        }

        private List<CuentaBancaria> LeerCuentas() => repositorioCuentas.LeerJson(RutasArchivos.Cuentas);

        private void GuardarCuentas(List<CuentaBancaria> cuentas)
        {
            if (!repositorioCuentas.GuardarJson(RutasArchivos.Cuentas, cuentas))
                throw new IOException("No se pudo guardar la información.");
        }

        /// <summary>Crea la transacción del depósito o retiro y guarda cuentas y movimientos.</summary>
        private void RegistrarMovimiento(List<CuentaBancaria> cuentas, TipoTransaccion tipo, decimal monto, CuentaBancaria cuenta)
        {
            List<Transaccion> transacciones = repositorioTransacciones.LeerJson(RutasArchivos.Transacciones);

            var transaccion = new Transaccion
            {
                IdTransaccion = transacciones.Count == 0 ? 1 : transacciones.Max(t => t.IdTransaccion) + 1,
                Tipo = tipo,
                Monto = monto,
                CuentaOrigen = tipo == TipoTransaccion.Retiro ? cuenta.NumeroCuenta : null,
                CuentaDestino = tipo == TipoTransaccion.Deposito ? cuenta.NumeroCuenta : null
            };
            transaccion.RegistrarTransaccion();
            transacciones.Add(transaccion);

            GuardarCuentas(cuentas);
            if (!repositorioTransacciones.GuardarJson(RutasArchivos.Transacciones, transacciones))
                throw new IOException("No se pudo guardar el movimiento.");

            log.RegistrarEvento($"{transaccion.Descripcion} | usuario: {Sesion.UsuarioActual!.NombreUsuario}");
        }
    }
}
