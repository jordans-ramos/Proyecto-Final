namespace Entidades.Modelos
{
    /// <summary>
    /// Cliente del banco. Se guarda en clientes.json.
    /// </summary>
    public class Cliente
    {
        public int Id { get; set; }
        public string Identificacion { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;

        public Cliente()
        {
        }

        public Cliente(string identificacion, string nombre, string correo, string telefono, string direccion)
        {
            Identificacion = identificacion.Trim();
            Nombre = nombre.Trim();
            Correo = correo.Trim();
            Telefono = telefono.Trim();
            Direccion = direccion.Trim();
        }

        /// <summary>
        /// Revisa que no haya campos vacíos y que el teléfono tenga entre 7 y 10 dígitos.
        /// El formato de la cédula y del correo lo revisa el servicio con la clase Validador.
        /// </summary>
        public bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(Identificacion) || string.IsNullOrWhiteSpace(Nombre) ||
                string.IsNullOrWhiteSpace(Correo) || string.IsNullOrWhiteSpace(Telefono) ||
                string.IsNullOrWhiteSpace(Direccion))
                return false;

            return Telefono.Length >= 7 && Telefono.Length <= 10 && Telefono.All(char.IsDigit);
        }

        public string ObtenerInformacion()
        {
            return $"{Identificacion} - {Nombre} ({Correo})";
        }
    }
}
