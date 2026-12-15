using Entidades;

namespace CapaNegocio
{
    public class ResultadoLogin
    {
        public bool Exitoso { get; }
        public string Mensaje { get; }

        private ResultadoLogin(bool exitoso, string mensaje)
        {
            Exitoso = exitoso;
            Mensaje = mensaje;
        }

        public static ResultadoLogin Correcto(Usuario usuario) =>
            new(true, $"Bienvenido, {usuario.NombreCompleto}");

        public static ResultadoLogin Fallido(string mensaje) => new(false, mensaje);
    }
}