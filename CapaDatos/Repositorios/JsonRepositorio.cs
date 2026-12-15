using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using CapaDatos.Interfaces;
using Entidades.Interfaces;

namespace CapaDatos
{
    /// <summary>
    /// Implementación genérica de IRepositorio: sirve para cualquier lista (clientes, cuentas, transacciones).
    /// Así la lógica de leer y guardar JSON se escribe una sola vez.
    /// </summary>
    public class JsonRepositorio<T> : IRepositorio<T>
    {
        // Opciones de serialización JSON: tildes legibles y enums como texto.
        private static readonly JsonSerializerOptions opciones = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,   // tildes legibles en el archivo
            Converters = { new JsonStringEnumConverter() }   // los enums se guardan como texto
        };

        private readonly ILog log;

        public JsonRepositorio(ILog log)
        {
            this.log = log;
        }

        // los métodos de IRepositorio se implementan en términos de LeerJson y GuardarJson, que son genéricos y no dependen del tipo T.
        public List<T> LeerJson(string rutaArchivo)
        {
            if (!File.Exists(rutaArchivo))
                return new List<T>();

            try
            {
                string texto = File.ReadAllText(rutaArchivo);
                if (string.IsNullOrWhiteSpace(texto))
                    return new List<T>();
                // Si el archivo está dañado, JsonSerializer.Deserialize lanza una excepción y se captura más abajo.
                return JsonSerializer.Deserialize<List<T>>(texto, opciones) ?? new List<T>();
            }
            catch (Exception ex)
            {
                log.RegistrarError("No se pudo leer " + rutaArchivo, ex);
                // Se guarda una copia del archivo dañado para no perder la información.
                try { File.Copy(rutaArchivo, rutaArchivo + ".danado", true); } catch { }
                return new List<T>();
            }
        }

        // GuardarJson devuelve true si pudo guardar, false si hubo un error.
        public bool GuardarJson(string rutaArchivo, List<T> datos)
        {
            try
            {
                string? carpeta = Path.GetDirectoryName(rutaArchivo);
                if (!string.IsNullOrEmpty(carpeta))
                    Directory.CreateDirectory(carpeta);

                // Guardar el archivo con el formato JSON, con tildes legibles y enums como texto.
                File.WriteAllText(rutaArchivo, JsonSerializer.Serialize(datos, opciones));
                return true;
            }
            catch (Exception ex)
            {
                log.RegistrarError("No se pudo guardar " + rutaArchivo, ex);
                return false;
            }
        }
    }
}
