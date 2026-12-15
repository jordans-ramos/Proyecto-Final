using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Entidades;

namespace CapaDatos
{
    /// <summary>
    /// Lee y guarda los usuarios en usuarios.json.
    /// </summary>
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly string rutaArchivo;

        private static readonly JsonSerializerOptions opciones = new()
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }   // guarda "Administrador" en vez de 0
        };

        public UsuarioRepositorio(string? rutaArchivo = null)
        {
            this.rutaArchivo = rutaArchivo
                ?? Path.Combine(AppContext.BaseDirectory, "Archivos", "usuarios.json");
        }

        public List<Usuario> ObtenerTodos()
        {
            if (!File.Exists(rutaArchivo))
                return new List<Usuario>();

            string texto = File.ReadAllText(rutaArchivo);
            if (string.IsNullOrWhiteSpace(texto))
                return new List<Usuario>();

            try
            {
                return JsonSerializer.Deserialize<List<Usuario>>(texto, opciones) ?? new List<Usuario>();
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException("El archivo usuarios.json está dañado.", ex);
            }
        }

        public Usuario? BuscarPorNombreUsuario(string nombreUsuario)
        {
            return ObtenerTodos().FirstOrDefault(u =>
                string.Equals(u.NombreUsuario, nombreUsuario, StringComparison.OrdinalIgnoreCase));
        }

        public void GuardarTodos(List<Usuario> usuarios)
        {
            string? carpeta = Path.GetDirectoryName(rutaArchivo);
            if (!string.IsNullOrEmpty(carpeta))
                Directory.CreateDirectory(carpeta);

            File.WriteAllText(rutaArchivo, JsonSerializer.Serialize(usuarios, opciones));
        }
    }
}
