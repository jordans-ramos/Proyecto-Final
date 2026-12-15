using Entidades;
using System;
using System.Collections.Generic;
using System.Text;


namespace CapaDatos
{
    public interface IUsuarioRepositorio
    {
        List<Usuario> ObtenerTodos();
        Usuario? BuscarPorNombreUsuario(string nombreUsuario);
        void GuardarTodos(List<Usuario> usuarios);
    }
}
