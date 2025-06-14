using Datos.General;
using Datos.Produccion;
using Dominio.Compras;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Aplicacion.General
{
    /// <summary>
    /// Descripción breve de ServicioGenUsuario
    /// </summary>
    public partial class ServicioGenUsuario
    {
        //private static Conexion conZupla = new Conexion("Server=172.16.5.243;Database=zupla;Uid=ESTACIONES;Pwd=123;", TipoBaseDatos.MySql);
        public static genUsuario ObtenerUsuario(string username)
        {
            return MetodosUsuario.Buscar(username);
        }

        public static List<genUsuario> ObtenerTodos()
        {
            return MetodosUsuario.ObtenerTodos();
        }
    }
}