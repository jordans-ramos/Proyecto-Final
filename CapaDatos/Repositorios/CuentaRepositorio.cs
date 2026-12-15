using Entidades.Interfaces;
using Entidades.Modelos;

namespace CapaDatos
{
    /// <summary>
    /// Repositorio de cuentas (de los 3 tipos). Hereda toda la lógica de JsonRepositorio.
    /// </summary>
    public class CuentaRepositorio : JsonRepositorio<CuentaBancaria>
    {
        public CuentaRepositorio(ILog log) : base(log)
        {
        }
    }
}
