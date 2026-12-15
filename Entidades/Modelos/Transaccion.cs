using System.Text.Json.Serialization;

namespace Entidades.Modelos
{
    /// <summary>
    /// Un movimiento de dinero. Se guarda en transacciones.json.
    /// Depósito: usa CuentaDestino. Retiro: usa CuentaOrigen. Transferencia: usa las dos.
    /// </summary>
    public class Transaccion
    {
        public int IdTransaccion { get; set; }
        public DateTime Fecha { get; set; }
        public TipoTransaccion Tipo { get; set; }
        public decimal Monto { get; set; }
        public string? CuentaOrigen { get; set; }
        public string? CuentaDestino { get; set; }
        public string Descripcion { get; set; } = string.Empty;

        /// <summary>Marca la fecha y arma la descripción del movimiento.</summary>
        public void RegistrarTransaccion()
        {
            Fecha = DateTime.Now;
            Descripcion = ObtenerDetalles();
        }

        public string ObtenerDetalles()
        {
            return $"{NombreTipo(Tipo)} de {Monto:N2} - {CuentasInvolucradas}";
        }

        /// <summary>Texto para la columna "Cuentas" de la tabla.</summary>
        [JsonIgnore]
        public string CuentasInvolucradas => Tipo switch
        {
            TipoTransaccion.Deposito => $"{CuentaDestino}",
            TipoTransaccion.Retiro => $"{CuentaOrigen}",
            _ => $"{CuentaOrigen} → {CuentaDestino}"
        };

        public static string NombreTipo(TipoTransaccion tipo) => tipo switch
        {
            TipoTransaccion.Deposito => "Depósito",
            TipoTransaccion.Retiro => "Retiro",
            _ => "Transferencia"
        };
    }
}
