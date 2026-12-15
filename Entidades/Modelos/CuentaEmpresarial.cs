using System.Text.Json.Serialization;

namespace Entidades.Modelos
{
    public class CuentaEmpresarial : CuentaBancaria
    {
        [JsonInclude] public decimal ComisionMensual { get; private set; } = 10m;
        [JsonInclude] public decimal LimiteRetiroDiario { get; private set; } = 5000m;

        [JsonIgnore] public override string Tipo => "Empresarial";

        [JsonConstructor]
        private CuentaEmpresarial()
        {
        }

        public CuentaEmpresarial(string numeroCuenta, string identificacionCliente, decimal saldoInicial)
            : base(numeroCuenta, identificacionCliente, saldoInicial)
        {
        }

        /// <summary>Empresarial: no puede pasar el límite por operación y debe tener el saldo.</summary>
        public override bool ValidarFondos(decimal monto)
        {
            if (monto > LimiteRetiroDiario)
                return false;

            return ConsultarSaldo() >= monto;
        }
    }
}
