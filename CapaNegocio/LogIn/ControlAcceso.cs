using Entidades;
using System;
using System.Text;

namespace CapaNegocio
{

    // Matriz de permisos: qué puede hacer cada rol.
    // Para cambiar los accesos se debe modificar esta clase. No se permite cambiar los permisos desde la aplicación.

    public static class ControlAcceso
    {
        private static readonly Dictionary<Rol, HashSet<Permiso>> matriz = new()
        {
            [Rol.Administrador] = new HashSet<Permiso>((Permiso[])System.Enum.GetValues(typeof(Permiso))),

            [Rol.Cajero] = new HashSet<Permiso>
            {
                Permiso.VerClientes, Permiso.GestionarClientes,
                Permiso.VerCuentas, Permiso.OperarCuentas,
                Permiso.VerTransacciones, Permiso.EjecutarTransacciones,
                Permiso.VerCreditos, Permiso.SolicitarCreditos
            },

            [Rol.Cliente] = new HashSet<Permiso>
            {
                Permiso.VerCuentas,
                Permiso.VerTransacciones,
                Permiso.VerCreditos
            }
        };

        public static bool TienePermiso(Rol rol, Permiso permiso)
        {
            return matriz.TryGetValue(rol, out var permisos) && permisos.Contains(permiso);
        }
    }
}
