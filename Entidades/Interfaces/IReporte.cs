namespace Entidades.Interfaces
{
    /// <summary>
    /// Contrato de los reportes del sistema. Cada tipo de reporte
    /// (clientes con más movimientos, cuentas con mayor saldo, créditos
    /// aprobados, transferencias y movimientos por fecha) lo implementa a su manera.
    /// </summary>
    public interface IReporte
    {
        /// <summary>Arma el texto completo del reporte.</summary>
        string GenerarReporteDetallado();

        /// <summary>Guarda el reporte en un archivo CSV. Devuelve verdadero si se pudo crear.</summary>
        bool ExportarCSV();

        /// <summary>Guarda el reporte en un archivo TXT. Devuelve verdadero si se pudo crear.</summary>
        bool ExportarTXT();
    }
}
