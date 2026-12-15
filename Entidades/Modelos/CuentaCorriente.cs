using System.Text.Json.Serialization;

namespace Entidades.Modelos
{
    public class CuentaCorriente : CuentaBancaria
    {
        [JsonInclude] public decimal SobregiroMaximo { get; private set; } = 500m;

        [JsonIgnore] public override string Tipo => "Corriente";

        [JsonConstructor]
        private CuentaCorriente()
        {
        }

        public CuentaCorriente(string numeroCuenta, string identificacionCliente, decimal saldoInicial)
            : base(numeroCuenta, identificacionCliente, saldoInicial)
        {
        }

        /// <summary>Corriente: puede quedar en negativo hasta el sobregiro máximo.</summary>
        public override bool ValidarFondos(decimal monto) => ConsultarSaldo() + SobregiroMaximo >= monto;
    }
}
