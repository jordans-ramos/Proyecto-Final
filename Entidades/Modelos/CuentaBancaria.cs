using System.Text.Json.Serialization;
using Entidades.Interfaces;

namespace Entidades.Modelos
{
    /// <summary>
    /// Clase base de todas las cuentas. Es abstracta: no se crea una "cuenta" genérica,
    /// sino una de ahorros, corriente o empresarial.
    /// Cada tipo decide a su manera si tiene fondos (ValidarFondos): eso es polimorfismo.
    /// </summary>
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "TipoCuenta")]
    [JsonDerivedType(typeof(CuentaAhorros), "Ahorros")]
    [JsonDerivedType(typeof(CuentaCorriente), "Corriente")]
    [JsonDerivedType(typeof(CuentaEmpresarial), "Empresarial")]
    public abstract class CuentaBancaria : ITransaccion
    {
        // Los "set" son protegidos: el saldo solo cambia con Depositar y Retirar (encapsulamiento).
        // [JsonInclude] permite que el JSON pueda leerlos y guardarlos igual.
        [JsonInclude] public string NumeroCuenta { get; protected set; } = string.Empty;
        [JsonInclude] public string IdentificacionCliente { get; protected set; } = string.Empty;
        [JsonInclude] public decimal Saldo { get; protected set; }
        [JsonInclude] public DateTime FechaApertura { get; protected set; }
        [JsonInclude] public bool Bloqueada { get; protected set; }

        /// <summary>Nombre del tipo para mostrar en pantalla.</summary>
        [JsonIgnore] public abstract string Tipo { get; }

        /// <summary>Texto para la columna "Estado" de la tabla.</summary>
        [JsonIgnore] public string Estado => Bloqueada ? "Bloqueada" : "Activa";

        protected CuentaBancaria()
        {
        }

        protected CuentaBancaria(string numeroCuenta, string identificacionCliente, decimal saldoInicial)
        {
            if (saldoInicial < 0)
                throw new ArgumentException("Saldo inicial inválido.");

            NumeroCuenta = numeroCuenta;
            IdentificacionCliente = identificacionCliente;
            Saldo = saldoInicial;
            FechaApertura = DateTime.Now;
        }

        /// <summary>Cada tipo de cuenta calcula su dinero disponible a su manera.</summary>
        public abstract bool ValidarFondos(decimal monto);

        public virtual void Depositar(decimal monto)
        {
            if (monto <= 0)
                throw new ArgumentException("Monto inválido.");

            Saldo += monto;
        }

        public virtual void Retirar(decimal monto)
        {
            if (monto <= 0)
                throw new ArgumentException("Monto inválido.");

            if (!ValidarFondos(monto))
                throw new InvalidOperationException("Fondos insuficientes.");

            Saldo -= monto;
        }

        public decimal ConsultarSaldo() => Saldo;

        public void Bloquear() => Bloqueada = true;

        /// <summary>Implementa ITransaccion: aplica un depósito o un retiro sobre esta cuenta.</summary>
        public bool ProcesarTransaccion(decimal monto, string tipo)
        {
            if (monto <= 0 || Bloqueada)
                return false;

            switch (tipo)
            {
                case "Depósito":
                    Depositar(monto);
                    return true;
                case "Retiro":
                    if (!ValidarFondos(monto))
                        return false;
                    Retirar(monto);
                    return true;
                default:
                    return false;
            }
        }
    }
}
