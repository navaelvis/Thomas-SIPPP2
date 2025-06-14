using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Aplicacion.General;
using Dominio.General;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Transversal.DTOs.General;

namespace ServiciosWebAPI.Controllers.General
{
    [Route("General/[controller]/[action]")]
    [ApiController]
    public class genUsuarioController : ControllerBase
    {
        [HttpGet("{datos}")]
        public DTOAutorizacion ObtenerAutorizacion(string datos)
        {
            genUsuario usuario = ServicioGenUsuario.ObtenerUsuario(datos.Split('-').ElementAt(0));

            PropertyInfo[] propiedades = usuario.GetType().GetProperties();
            string autorizacion = (string)propiedades.First(pro => pro.Name.ToLower() == datos.Split('-').ElementAt(1).ToLower()).GetValue(usuario);
            return new DTOAutorizacion
            {
                Leer = autorizacion[0] == '1',
                Modificar = autorizacion[1] == '1',
                Eliminar = autorizacion[2] == '1'
            };
        }

        [HttpGet()]
        public List<DTOUsuario> ObtenerTodos(string datos)
        {
            List<DTOUsuario> usuarios = new List<DTOUsuario>();

            foreach (var usuario in ServicioGenUsuario.ObtenerTodos())
            {
                usuarios.Add(new DTOUsuario
                {
                    UserName = usuario.UserName,
                    Nombre = usuario.Nombre
                });
            }

            return usuarios;
        }

        [HttpGet()]
        public List<DTOUsuario> ObtenerActivos()
        {
            List<DTOUsuario> usuarios = new List<DTOUsuario>();

            foreach (var usuario in ServicioGenUsuario.ObtenerTodos()
                .Where(usu => usu.Activo))
            {
                usuarios.Add(new DTOUsuario
                {
                    UserName = usuario.UserName,
                    Nombre = usuario.Nombre
                });
            }

            return usuarios;
        }
    }
}