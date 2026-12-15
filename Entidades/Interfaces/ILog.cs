namespace Entidades.Interfaces
{
    /// <summary>
    /// Contrato del registro de errores y eventos del sistema.
    /// Lo implementa Logger, que escribe en errores.log.
    /// </summary>
    public interface ILog
    {
        /// <summary>Anota un error con su mensaje y la excepción que lo causó.</summary>
        void RegistrarError(string mensaje, Exception excepcion);

        /// <summary>Anota un evento normal del sistema.</summary>
        void RegistrarEvento(string evento);
    }
}
