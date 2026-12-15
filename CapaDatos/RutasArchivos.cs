namespace CapaDatos
{
    /// <summary>
    /// Ubicación de los archivos JSON (carpeta Archivos junto al .exe).
    /// </summary>
    public static class RutasArchivos
    {
        private static readonly string carpeta = Path.Combine(AppContext.BaseDirectory, "Archivos");

        public static string Clientes => Path.Combine(carpeta, "clientes.json");
        public static string Cuentas => Path.Combine(carpeta, "cuentas.json");
        public static string Transacciones => Path.Combine(carpeta, "transacciones.json");
    }
}
