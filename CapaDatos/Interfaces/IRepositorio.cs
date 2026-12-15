namespace CapaDatos.Interfaces
{
    /// <summary>
    /// Contrato genérico para leer y guardar listas de datos en archivos JSON.
    /// Los servicios de la capa de negocio dependen de esta interfaz
    /// y no de los repositorios concretos (principio DIP).
    /// </summary>
    public interface IRepositorio<T>
    {
        /// <summary>Lee un archivo JSON. Devuelve una lista vacía si no existe o está dañado.</summary>
        List<T> LeerJson(string rutaArchivo);

        /// <summary>Guarda la lista en un archivo JSON. Devuelve falso si hubo un error.</summary>
        bool GuardarJson(string rutaArchivo, List<T> datos);
    }
}
