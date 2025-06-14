using Datos;
using Datos.Produccion;
using Datos.ProduccionTemporal;
using Datos.RRHH;
using Dominio.Produccion;
using Dominio.ProduccionTemporal;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using Transversal.DTOs.Operaciones.Polipropileno.Empacado;
using Transversal.DTOs.Operaciones.Polipropileno.Termoformado;
using Transversal.Enums;
using Transversal.Utilidades;

namespace Servicios.Operaciones.Polipropileno
{
    [ServiceContract]
    public partial class Empacado
    {
        private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        [OperationContract]
        public bool ActualizarCajasProducidasDeEmpacadorDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeEmpacador, string pCodigoDeProducto, string pCajasProducidas, string pId,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador).First().id;
                int _idProducto = MetodosProducto.BuscarPorCodigo(pCodigoDeProducto, conZupla).Id;

                List<proProduccionEmpacadorTemporal> _produccionEmpacadores = MetodosProduccionEmpacadorTemporal.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);
                proProduccionTemporal _produccionTemporal = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 4, _idMaquina, _idTurno, conZupla);

                if (_produccionEmpacadores.Count == 0 || !_produccionEmpacadores.Any(par => par.IdEmpacador == _idTrabajador) || pId == "")
                {
                    proProduccionEmpacadorTemporal _produccionEmpacador = new proProduccionEmpacadorTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdEmpacador = _idTrabajador,
                        IdProducto = _idProducto,
                        Cajas = int.Parse(pCajasProducidas),
                        Usuario = pUsuario
                    };

                    MetodosProduccionEmpacadorTemporal.Insertar(_produccionEmpacador, conZupla);

                    if (_produccionTemporal != null)
                    {
                        _produccionTemporal.IdProducto = _produccionEmpacador.IdProducto;
                        MetodosProduccionTemporal.Actualizar(_produccionTemporal, conZupla);
                    }
                }
                else
                {
                    proProduccionEmpacadorTemporal _produccionEmpacador = _produccionEmpacadores.Where(par => par.IdEmpacador == _idTrabajador).First();

                    _produccionEmpacador.IdProducto = _idProducto;
                    _produccionEmpacador.Cajas = int.Parse(pCajasProducidas);
                    _produccionEmpacador.Usuario = pUsuario;

                    MetodosProduccionEmpacadorTemporal.Actualizar(_produccionEmpacador, conZupla);

                    if (_produccionTemporal != null)
                    {
                        _produccionTemporal.IdProducto = _produccionEmpacador.IdProducto;
                        MetodosProduccionTemporal.Actualizar(_produccionTemporal, conZupla);
                    }
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Empacado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public List<DTOCajasProducidasDeEmpacadorDePP> ObtenerCajasProducidasDeEmpacadorDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            List<DTOCajasProducidasDeEmpacadorDePP> _dtoCajasProducidas = new List<DTOCajasProducidasDeEmpacadorDePP>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

                List<proProduccionEmpacadorTemporal> _produccion = MetodosProduccionEmpacadorTemporal.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);
                _produccion.ForEach(pro =>
                    _dtoCajasProducidas.Add(new DTOCajasProducidasDeEmpacadorDePP
                    {
                        Id = pro.Id,
                        NombreDeEmpacador = _trabajadores.Where(tra => tra.id == pro.IdEmpacador).First().Nombre,
                        CodigoDeProducto = _productos.Where(prod => prod.Id == pro.IdProducto).First().CodigoProducto,
                        CajasProducidas = pro.Cajas
                    }));

                return _dtoCajasProducidas;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Laminación", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOCajasProducidasDeEmpacadorDePP>();
            }
        }

        [OperationContract]
        public List<DTOCajasProducidasDeEmpacadorDePP> ObtenerCajasProducidasDeSupervisorDePP(string pFecha, string pCodigoDeTurno)
        {
            List<DTOCajasProducidasDeEmpacadorDePP> _dtoCajasProducidas = new List<DTOCajasProducidasDeEmpacadorDePP>();
            List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla)
                    .Where(maq => maq.IdPlanta.HasValue && maq.IdPlanta.Value == 4).ToList();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

                List<proProduccionEmpacadorTemporal> _produccion = MetodosProduccionEmpacadorTemporal.BuscarPorFechaTurno(
                    _fecha, _idTurno, conZupla).Where(pro => _maquinas.Select(maq => maq.Id).Contains(pro.IdMaquina)).ToList();
                List<proPesoPromTemporal> _pesos = MetodosPesoPromTemporal.BuscarPorFechaTurno(_fecha, _idTurno, conZupla);

                _produccion.ToList().ForEach(pro =>
                    _dtoCajasProducidas.Add(new DTOCajasProducidasDeEmpacadorDePP
                    {
                        NombreDeEmpacador = _trabajadores.Where(tra => tra.id == pro.IdEmpacador).First().Nombre,
                        CodigoDeMaquina = _maquinas.Where(maq => maq.Id == pro.IdMaquina).First().Nombre,
                        CodigoDeProducto = _productos.Where(prod => prod.Id == pro.IdProducto).First().CodigoProducto,
                        CajasProducidas = pro.Cajas,
                        TotalCajas = _produccion.Sum(prox => prox.IdMaquina == pro.IdMaquina ? pro.Cajas : 0),
                        TotalPorMaquina = _pesos.FirstOrDefault(pes => pes.IdMaquina == pro.IdMaquina && pes.IdProducto == pro.IdProducto).TotalCajas
                    }));

                return _dtoCajasProducidas;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Laminación", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOCajasProducidasDeEmpacadorDePP>();
            }
        }

        [OperationContract]
        public List<DTOCajasSelladasDePP> ObtenerCajasSelladasDeSupervisorDePP(string pFecha, string pCodigoDeTurno)
        {
            List<DTOCajasSelladasDePP> _dtoCajasProducidas = new List<DTOCajasSelladasDePP>();
            List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla)
                    .Where(maq => maq.IdPlanta.HasValue && maq.IdPlanta.Value == 4).ToList();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

                List<proPesoPromTemporal> _pesos = MetodosPesoPromTemporal.BuscarPorFechaTurno(_fecha, _idTurno, conZupla);

                _pesos.Where(pro => pro.TotalCajas.HasValue) .ToList().ForEach(pro =>
                    _dtoCajasProducidas.Add(new DTOCajasSelladasDePP
                    {
                        IdMaquina = _maquinas.Where(maq => maq.Id == pro.IdMaquina).First().Id,
                        CodigoDeMaquina = _maquinas.Where(maq => maq.Id == pro.IdMaquina).First().Nombre,
                        IdProducto = _productos.Where(prod => prod.Id == pro.IdProducto).First().Id,
                        CodigoDeProducto = _productos.Where(prod => prod.Id == pro.IdProducto).First().CodigoProducto,
                        CajasSelladas = pro.TotalCajas.Value,
                    }));

                return _dtoCajasProducidas;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Empacado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOCajasSelladasDePP>();
            }
        }

        [OperationContract]
        public bool BorrarCajasPorEmpacadorDeEmpacadorDePP(string pId)
        {
            try
            {
                MetodosProduccionEmpacadorTemporal.Borrar(Int16.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno/Empacado", "Empacado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }
    }
}