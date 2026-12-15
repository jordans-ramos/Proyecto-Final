using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades
{
    /// <summary>
    /// Usuario que inicia sesión en el sistema. Se guarda en usuarios.json.
    /// </summary>
    public class Usuario
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
        public Rol Rol { get; set; }

        /// <summary>Solo para el rol Cliente: cédula del cliente dueño de las cuentas que puede ver.</summary>
        public string? IdentificacionCliente { get; set; }
    }
}
