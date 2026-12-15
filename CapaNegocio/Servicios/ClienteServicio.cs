using CapaDatos;
using CapaDatos.Interfaces;
using Entidades;
using Entidades.Modelos;
using Utilidades;

namespace CapaNegocio
{
    /// <summary>
    /// Reglas del módulo Gestión de Clientes (sigue el pseudocódigo del documento).
    /// Lanza ArgumentException o InvalidOperationException con el mensaje para el usuario.
    /// </summary>
    public class ClienteServicio
    {
        private readonly IRepositorio<Cliente> repositorioClientes;
        private readonly IRepositorio<CuentaBancaria> repositorioCuentas;

        public ClienteServicio(IRepositorio<Cliente> repositorioClientes, IRepositorio<CuentaBancaria> repositorioCuentas)
        {
            this.repositorioClientes = repositorioClientes;
            this.repositorioCuentas = repositorioCuentas;
        }

        public List<Cliente> ObtenerTodos()
        {
            Sesion.Exigir(Permiso.VerClientes);
            return LeerClientes().OrderBy(c => c.Nombre).ToList();
        }

        /// <summary>BuscarCliente del pseudocódigo: por identificación exacta. Devuelve null si no existe.</summary>
        public Cliente? BuscarCliente(string identificacion)
        {
            Sesion.Exigir(Permiso.VerClientes);
            return LeerClientes().FirstOrDefault(c => c.Identificacion == identificacion.Trim());
        }

        /// <summary>Busca por identificación o por parte del nombre (para el botón Buscar).</summary>
        public List<Cliente> Buscar(string texto)
        {
            Sesion.Exigir(Permiso.VerClientes);
            texto = (texto ?? string.Empty).Trim();
            if (texto.Length == 0)
                return ObtenerTodos();

            return LeerClientes()
                .Where(c => c.Identificacion.Contains(texto) ||
                            c.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c.Nombre)
                .ToList();
        }

        public void Registrar(Cliente cliente)
        {
            Sesion.Exigir(Permiso.GestionarClientes);
            Validar(cliente);

            List<Cliente> clientes = LeerClientes();
            if (clientes.Any(c => c.Identificacion == cliente.Identificacion))
                throw new InvalidOperationException("El cliente ya está registrado.");

            cliente.Id = clientes.Count == 0 ? 1 : clientes.Max(c => c.Id) + 1;
            clientes.Add(cliente);
            Guardar(clientes);
        }

        /// <summary>Modifica los datos de un cliente. La identificación no se puede cambiar.</summary>
        public void Modificar(Cliente datos)
        {
            Sesion.Exigir(Permiso.GestionarClientes);
            Validar(datos);

            List<Cliente> clientes = LeerClientes();
            Cliente cliente = clientes.FirstOrDefault(c => c.Identificacion == datos.Identificacion)
                ?? throw new InvalidOperationException("Cliente no encontrado.");

            cliente.Nombre = datos.Nombre;
            cliente.Correo = datos.Correo;
            cliente.Telefono = datos.Telefono;
            cliente.Direccion = datos.Direccion;
            Guardar(clientes);
        }

        public void Eliminar(string identificacion)
        {
            Sesion.Exigir(Permiso.EliminarClientes);
            identificacion = (identificacion ?? string.Empty).Trim();

            List<Cliente> clientes = LeerClientes();
            Cliente cliente = clientes.FirstOrDefault(c => c.Identificacion == identificacion)
                ?? throw new InvalidOperationException("Cliente no encontrado.");

            // No se borra un cliente que todavía tiene cuentas: quedarían cuentas sin dueño.
            if (repositorioCuentas.LeerJson(RutasArchivos.Cuentas).Any(c => c.IdentificacionCliente == identificacion))
                throw new InvalidOperationException("No se puede eliminar: el cliente tiene cuentas registradas.");

            clientes.Remove(cliente);
            Guardar(clientes);
        }

        private static void Validar(Cliente cliente)
        {
            if (!cliente.ValidarDatos() || !Validador.ValidarCorreo(cliente.Correo))
                throw new ArgumentException("Datos incompletos o con formato inválido.");

            if (!Validador.ValidarIdentificacion(cliente.Identificacion))
                throw new ArgumentException("Identificación inválida.");
        }

        private List<Cliente> LeerClientes() => repositorioClientes.LeerJson(RutasArchivos.Clientes);

        private void Guardar(List<Cliente> clientes)
        {
            if (!repositorioClientes.GuardarJson(RutasArchivos.Clientes, clientes))
                throw new IOException("No se pudo guardar la información.");
        }
    }
}
