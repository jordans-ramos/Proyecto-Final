using System.Text.Json.Serialization;

namespace Entidades.Modelos
{
    public class CuentaAhorros : CuentaBancaria
    {
        [JsonInclude] public double TasaInteres { get; private set; } = 2.5;

        [JsonIgnore] public override string Tipo => "Ahorros";

        [JsonConstructor]
        private CuentaAhorros()
        {
        }

        public CuentaAhorros(string numeroCuenta, string identificacionCliente, decimal saldoInicial)
            : base(numeroCuenta, identificacionCliente, saldoInicial)
        {
        }

        /// <summary>Ahorros: solo puede usar lo que tiene.</summary>
        public override bool ValidarFondos(decimal monto) => ConsultarSaldo() >= monto;

        public decimal CalcularInteresAnual() => Saldo * (decimal)TasaInteres / 100;
    }
}
