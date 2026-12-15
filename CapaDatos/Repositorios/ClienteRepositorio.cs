using Entidades.Interfaces;
using Entidades.Modelos;

namespace CapaDatos
{
    /// <summary>
    /// Repositorio de clientes. Hereda toda la lógica de JsonRepositorio.
    /// </summary>
    public class ClienteRepositorio : JsonRepositorio<Cliente>
    {
        public ClienteRepositorio(ILog log) : base(log)
        {
        }
    }
}
