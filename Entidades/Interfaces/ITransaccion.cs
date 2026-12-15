namespace Entidades.Interfaces
{
    /// <summary>
    /// Contrato de las operaciones que mueven dinero.
    /// Lo implementa CuentaBancaria, y por herencia CuentaAhorros,
    /// CuentaCorriente y CuentaEmpresarial.
    /// </summary>
    public interface ITransaccion
    {
        /// <summary>Procesa una operación del tipo indicado (Depósito, Retiro o Transferencia).</summary>
        bool ProcesarTransaccion(decimal monto, string tipo);

        /// <summary>Indica si la cuenta puede cubrir el monto según la regla de su tipo.</summary>
        bool ValidarFondos(decimal monto);
    }
}
