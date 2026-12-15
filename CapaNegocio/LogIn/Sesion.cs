using System;
using System.Collections.Generic;
using System.Text;
using Entidades;

namespace CapaNegocio
{
    //Guarda quién inició sesión. Solo AutenticacionServicio puede iniciarla (internal).

    public static class Sesion
    {
        public static Usuario? UsuarioActual { get; private set; }

        public static bool Activa => UsuarioActual != null;

        internal static void Iniciar(Usuario usuario) => UsuarioActual = usuario;

        public static void Cerrar() => UsuarioActual = null;

        public static bool Puede(Permiso permiso)
        {
            return UsuarioActual != null && ControlAcceso.TienePermiso(UsuarioActual.Rol, permiso);
        }

        // Llamar al inicio de cada método de servicio protegido.
        // Lanza excepción si el usuario actual no tiene el permiso.
        public static void Exigir(Permiso permiso)
        {
            if (!Puede(permiso))
                throw new UnauthorizedAccessException("No tiene permisos para realizar esta acción.");
        }
    }
}
