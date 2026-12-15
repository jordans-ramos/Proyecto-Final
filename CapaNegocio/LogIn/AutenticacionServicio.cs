using CapaDatos;
using Entidades;

namespace CapaNegocio
{
    public class AutenticacionServicio
    {
        private readonly IUsuarioRepositorio repositorio;

        public AutenticacionServicio(IUsuarioRepositorio repositorio)
        {
            this.repositorio = repositorio;
        }

        /// <summary>
        /// Si usuarios.json no existe o está vacío, lo crea con los usuarios definidos del sistema.
        /// Para cambiar usuarios o contraseñas, es necesario editar el archivo usuarios.json. No se permite crear usuarios desde la aplicación.
        /// </summary>
        public void CrearUsuariosPredefinidos()
        {
            if (repositorio.ObtenerTodos().Count > 0)
                return;

            repositorio.GuardarTodos(new List<Usuario>
            {
                new Usuario { Id = 1, NombreUsuario = "admin",   Clave = "Admin123",   NombreCompleto = "Administrador",  Rol = Rol.Administrador },
                new Usuario { Id = 2, NombreUsuario = "cajero",  Clave = "Cajero123",  NombreCompleto = "Cajero",         Rol = Rol.Cajero },
                new Usuario { Id = 3, NombreUsuario = "cliente", Clave = "Cliente123", NombreCompleto = "Cliente",        Rol = Rol.Cliente,
                              IdentificacionCliente = "1710034065" }
            });
        }

        /// <summary>
        /// Inicio de sesión de la pantalla "Tipo de usuario": se elige el rol y se escribe su contraseña.
        /// </summary>
        public ResultadoLogin IniciarSesion(string nombreUsuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                return ResultadoLogin.Fallido("Ingrese su nombre de usuario.");

            if (string.IsNullOrWhiteSpace(clave))
                return ResultadoLogin.Fallido("Ingrese su contraseña.");

            Usuario? usuario = repositorio.ObtenerTodos()
                .FirstOrDefault(u =>
                    u.NombreUsuario.Equals(nombreUsuario.Trim(),
                        StringComparison.OrdinalIgnoreCase)
                    && u.Clave == clave);

            if (usuario == null)
                return ResultadoLogin.Fallido("Usuario o contraseña incorrectos.");

            Sesion.Iniciar(usuario);

            return ResultadoLogin.Correcto(usuario);
        }

        public void CerrarSesion() => Sesion.Cerrar();
    }
}
