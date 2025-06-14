using Datos;
using Datos.RRHH;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using Transversal.DTOs.RRHH;
using Transversal.Enums;
using Transversal.Utilidades;

namespace Servicios.RRHH
{
    [ServiceContract]
    public partial class Trabajador
    {
        private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        [OperationContract]
        public List<DTOTrabajador> ObtenerOperadoresPorPlanta(int pIdPlanta)
        {
            List<DTOTrabajador> _trabajadores = new List<DTOTrabajador>();
            foreach (rrhhTrabajador _trabajador in MetodosTrabajador.ObtenerTodosPorPlanta(pIdPlanta).Where(tra => tra.Activo && tra.IdRol == 2).OrderBy(tra => tra.Nombre))
            {
                _trabajadores.Add(new DTOTrabajador
                {
                    Id = _trabajador.id,
                    Nombre = _trabajador.Nombre,
                    IdPlanta = _trabajador.IdPlanta,
                    IdRol = _trabajador.IdRol
                });
            }
            return _trabajadores;
        }

        [OperationContract]
        public List<DTOTrabajador> ObtenerOperadores()
        {
            List<DTOTrabajador> _trabajadores = new List<DTOTrabajador>();
            foreach (rrhhTrabajador _trabajador in MetodosTrabajador.ObtenerTodos(conZupla)
                .Where(tra => tra.IdRol == 2 || tra.IdRol == 4).OrderBy(tra => tra.Nombre))
            {
                _trabajadores.Add(new DTOTrabajador
                {
                    Id = _trabajador.id,
                    Nombre = _trabajador.Nombre,
                    IdPlanta = _trabajador.IdPlanta,
                    IdRol = _trabajador.IdRol,
                    Activo = _trabajador.Activo,
                    FechaDesactivacion = _trabajador.FechaDesactivacion
                });
            }
            return _trabajadores;
        }

        [OperationContract]
        public List<DTOTrabajador> ObtenerOperadoresLaminacionPorPlanta(int pIdPlanta)
        {
            List<DTOTrabajador> _trabajadores = new List<DTOTrabajador>();
            foreach (rrhhTrabajador _trabajador in MetodosTrabajador.ObtenerTodosPorPlanta(pIdPlanta).Where(tra => (pIdPlanta == 1 && tra.Activo && tra.IdRol == 2) || (tra.Activo && tra.IdRol == 2 && tra.Laminacion)).OrderBy(tra => tra.Nombre))
            {
                _trabajadores.Add(new DTOTrabajador
                {
                    Id = _trabajador.id,
                    Nombre = _trabajador.Nombre,
                    IdPlanta = _trabajador.IdPlanta,
                    IdRol = _trabajador.IdRol
                });
            }
            return _trabajadores;
        }

        [OperationContract]
        public List<DTOTrabajador> ObtenerEmpacadoresPorPlanta(int pIdPlanta)
        {
            //List<DTOTrabajador> _trabajadores = new List<DTOTrabajador>();
            //foreach (rrhhTrabajador _trabajador in MetodosTrabajador.ObtenerTodosPorPlanta(pIdPlanta).Where(tra => tra.Activo && tra.IdRol == 1).OrderBy(tra => tra.Nombre))
            //{
            //    _trabajadores.Add(new DTOTrabajador
            //    {
            //        Id = _trabajador.id,
            //        Nombre = _trabajador.Nombre,
            //        IdPlanta = _trabajador.IdPlanta,
            //        IdRol = _trabajador.IdRol
            //    });
            //}
            //return _trabajadores;

            return ObtenerEmpacadores();
        }

        [OperationContract]
        public List<DTOTrabajador> ObtenerEmpacadores()
        {
            List<DTOTrabajador> _trabajadores = new List<DTOTrabajador>();
            foreach (rrhhTrabajador _trabajador in MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Activo && tra.IdRol == 1).OrderBy(tra => tra.Nombre))
            {
                _trabajadores.Add(new DTOTrabajador
                {
                    Id = _trabajador.id,
                    Nombre = _trabajador.Nombre,
                    IdPlanta = _trabajador.IdPlanta,
                    IdRol = _trabajador.IdRol
                });
            }
            return _trabajadores;
        }

        [OperationContract]
        public List<DTOTrabajador> ObtenerEmpleadosPorPlanta(int pIdPlanta)
        {
            List<DTOTrabajador> _trabajadores = new List<DTOTrabajador>();
            foreach (rrhhTrabajador _trabajador in MetodosTrabajador.ObtenerTodosPorPlanta(pIdPlanta).OrderBy(tra => tra.Nombre))
            {
                _trabajadores.Add(new DTOTrabajador
                {
                    Id = _trabajador.id,
                    Nombre = _trabajador.Nombre,
                    IdPlanta = _trabajador.IdPlanta,
                    IdRol = _trabajador.IdRol
                });
            }
            return _trabajadores;
        }

        [OperationContract]
        public List<DTOTrabajador> ObtenerEmpacadoresActivosPorFecha(string pFecha)
        {
            List<int> _roles = new List<int>();
            _roles.AddRange(new int[] { 1, 2, 4 });
            List<DTOTrabajador> _trabajadores = new List<DTOTrabajador>();
            foreach (rrhhTrabajador _trabajador in MetodosTrabajador.ObtenerTodos(conZupla)
                .Where(tra => (tra.Activo || tra.FechaDesactivacion >= DateTime.Parse(pFecha)) && (tra.IdRol.HasValue && _roles.Contains(tra.IdRol.Value)))
                .OrderBy(tra => tra.Nombre))
            {
                _trabajadores.Add(new DTOTrabajador
                {
                    Id = _trabajador.id,
                    Nombre = _trabajador.Nombre,
                    IdPlanta = _trabajador.IdPlanta,
                    IdRol = _trabajador.IdRol
                });
            }
            return _trabajadores;
        }

        [OperationContract]
        public List<DTOTrabajador> ObtenerEmpleadosActivosPorPlanta(int pIdPlanta)
        {
            List<DTOTrabajador> _trabajadores = new List<DTOTrabajador>();
            foreach (rrhhTrabajador _trabajador in MetodosTrabajador.ObtenerTodosPorPlanta(pIdPlanta).Where(tra => tra.Activo).OrderBy(tra => tra.Nombre))
            {
                _trabajadores.Add(new DTOTrabajador
                {
                    Id = _trabajador.id,
                    Nombre = _trabajador.Nombre,
                    IdPlanta = _trabajador.IdPlanta,
                    IdRol = _trabajador.IdRol
                });
            }
            return _trabajadores;
        }

        [OperationContract]
        public List<DTOTrabajador> ObtenerSupervisoresPorPlanta(int pIdPlanta)
        {
            List<DTOTrabajador> _trabajadores = new List<DTOTrabajador>();
            foreach (rrhhTrabajador _trabajador in MetodosTrabajador.ObtenerTodosPorPlanta(pIdPlanta).Where(tra => tra.Activo && tra.Activo && (tra.Supervisor || tra.IdRol == 4)).OrderBy(tra => tra.Nombre))
            {
                _trabajadores.Add(new DTOTrabajador
                {
                    Id = _trabajador.id,
                    Nombre = _trabajador.Nombre,
                    IdPlanta = _trabajador.IdPlanta,
                    IdRol = _trabajador.IdRol
                });
            }
            return _trabajadores;
        }

        [OperationContract]
        public bool BorrarAusencia(string pId)
        {
            try
            {
                MetodosAusencia.Borrar(int.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/RRHH/", "Trabajador.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }
    }
}