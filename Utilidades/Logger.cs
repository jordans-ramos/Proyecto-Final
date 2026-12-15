using Entidades.Interfaces;

namespace Utilidades
{
    /// <summary>
    /// Implementa ILog. Anota cada error y evento en el archivo errores.log,
    /// con su fecha y hora. El registro nunca debe detener el sistema,
    /// por eso cualquier problema al escribir se ignora.
    /// </summary>
    public class Logger : ILog
    {
        private static readonly object _bloqueo = new();
        private readonly string _rutaArchivo;

        public Logger() : this(Path.Combine(AppContext.BaseDirectory, "errores.log"))
        {
        }

        public Logger(string rutaArchivo)
        {
            _rutaArchivo = rutaArchivo;
        }

        public void RegistrarError(string mensaje, Exception excepcion)
        {
            string detalle = excepcion is null
                ? "sin detalle"
                : $"{excepcion.GetType().Name}: {excepcion.Message}";

            Escribir($"ERROR  | {mensaje} | {detalle}");
        }

        public void RegistrarEvento(string evento)
        {
            Escribir($"EVENTO | {evento}");
        }

        private void Escribir(string linea)
        {
            try
            {
                lock (_bloqueo)
                {
                    string texto = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {linea}{Environment.NewLine}";
                    File.AppendAllText(_rutaArchivo, texto);
                }
            }
            catch (Exception)
            {
                // Si no se puede escribir el log, se ignora: el registro
                // de errores no debe causar otro error en el sistema.
            }
        }
    }
}
