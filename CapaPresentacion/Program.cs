using CapaDatos;
using CapaNegocio;
using CapaPresentacion.Forms;
using Entidades.Interfaces;
using Utilidades;

namespace CapaPresentacion
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Todas las dependencias se crean aquí una sola vez y se pasan a los formularios (DIP).
            ILog log = new Logger();

            var repositorioUsuarios = new UsuarioRepositorio();
            var repositorioClientes = new ClienteRepositorio(log);
            var repositorioCuentas = new CuentaRepositorio(log);
            var repositorioTransacciones = new TransaccionRepositorio(log);

            var autenticacion = new AutenticacionServicio(repositorioUsuarios);
            var clienteServicio = new ClienteServicio(repositorioClientes, repositorioCuentas);
            var cuentaServicio = new CuentaServicio(repositorioCuentas, repositorioClientes, repositorioTransacciones, log);


            // Ciclo de inicio y cierre de sesión.
            while (true)
            {
                // 1. Mostrar el menú de selección de usuario.
                using (var login = new FrmLogin(autenticacion, log))
                {
                    if (login.ShowDialog() != DialogResult.OK)
                        break;
                }

                // 2. Abrir el menú principal del usuario seleccionado.
                using (var principal = new FrmPrincipal(clienteServicio, cuentaServicio, log))
                {
                    principal.ShowDialog();
                }

                // 3. Cerrar la sesión actual.
                autenticacion.CerrarSesion();
            }


            /*
            // 1. Tipo de usuario + contraseña. Si no entra, el programa termina.
            using (var login = new FrmLogin(autenticacion, log))
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;
            }

            // 2. Menú principal según el rol.
            Application.Run(new FrmPrincipal(clienteServicio, cuentaServicio, log));
            */
        }
    }
}
