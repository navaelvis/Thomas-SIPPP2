using Datos;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.Produccion;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Transversal.Enums;

namespace Aplicacion.RRHH
{
    /// <summary>
    /// Descripción breve de ServicioFormacion
    /// </summary>
    public partial class ServicioRRHHFormacion
    {
        private static Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        public static bool CrearFormacion(DateTime pFechaInicio, DateTime pFechaFin, string pEmpresa, string pTutor, string pDescripcion, string pLugar,
                    string pDuracion, string pUsuario, List<rrhhFormacionTrabajador> pParticipantes)
        {
            rrhhFormacion _formacion = new rrhhFormacion();

            _formacion.FechaInicio = pFechaInicio;
            _formacion.FechaFin = pFechaFin;
            _formacion.Empresa = pEmpresa;
            _formacion.Tutor = pTutor;
            _formacion.Descripcion = pDescripcion;
            _formacion.Lugar = pLugar;
            _formacion.Duracion = pDuracion;
            _formacion.Usuario = pUsuario;

            MetodosFormacion.Insertar(_formacion, conZupla);
            int _idFormacion = MetodosFormacion.ObtenerTodos(conZupla).Last().Id;

            foreach (rrhhFormacionTrabajador _participante in pParticipantes)
            {
                _participante.IdFormacion = _idFormacion;
                _participante.Usuario = pUsuario;

                MetodosFormacionTrabajador.Insertar(_participante, conZupla);
            }

            return true;
        }

        public static bool ActualizarFormacion(int pIdFormacion, DateTime pFechaInicio, DateTime pFechaFin, string pEmpresa, string pTutor, string pDescripcion, string pLugar,
                    string pDuracion, string pUsuario, List<rrhhFormacionTrabajador> pParticipantes)
        {
            rrhhFormacion _formacion = MetodosFormacion.Buscar(pIdFormacion, conZupla);

            _formacion.FechaInicio = pFechaInicio;
            _formacion.FechaFin = pFechaFin;
            _formacion.Empresa = pEmpresa;
            _formacion.Tutor = pTutor;
            _formacion.Descripcion = pDescripcion;
            _formacion.Lugar = pLugar;
            _formacion.Duracion = pDuracion;
            _formacion.Usuario = pUsuario;

            MetodosFormacion.Actualizar(_formacion, conZupla);

            foreach (rrhhFormacionTrabajador _participante in pParticipantes.Where(par => !MetodosFormacionTrabajador.BuscarPorIdFormacion(_formacion.Id, conZupla).Select(x => x.IdTrabajador).Contains(par.IdTrabajador)))
            {
                _participante.IdFormacion = pIdFormacion;
                _participante.Usuario = pUsuario;

                MetodosFormacionTrabajador.Insertar(_participante, conZupla);
            }

            return true;
        }

        //public static bool EvaluarFormacion(int pIdFormacion, )
    }
}