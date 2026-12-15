using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades
{
    /// <summary>
    /// Acciones que el sistema puede permitir o negar según el rol.
    /// </summary>
    public enum Permiso
    {
        // Clientes
        VerClientes,
        GestionarClientes,      // registrar y modificar
        EliminarClientes,

        // Cuentas
        VerCuentas,
        OperarCuentas,          // crear, depositar, retirar
        BloquearCuentas,

        // Transacciones
        VerTransacciones,
        EjecutarTransacciones,

        // Créditos
        VerCreditos,
        SolicitarCreditos,
        AprobarCreditos,

        // Reportes
        VerReportes
    }
}
