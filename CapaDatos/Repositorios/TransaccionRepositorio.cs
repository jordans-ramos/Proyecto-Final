using Entidades.Interfaces;
using Entidades.Modelos;

namespace CapaDatos
{
    /// <summary>
    /// Repositorio de transacciones. Hereda toda la lógica de JsonRepositorio.
    /// </summary>
    public class TransaccionRepositorio : JsonRepositorio<Transaccion>
    {
        public TransaccionRepositorio(ILog log) : base(log)
        {
        }
    }
}
