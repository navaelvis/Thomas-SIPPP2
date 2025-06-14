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
using Transversal.DTOs.Operaciones.Poliestireno.Empacado;
using Transversal.Enums;
using Transversal.Utilidades;

namespace Servicios.Operaciones.Poliestireno
{
    [ServiceContract]
    public partial class Empacado
    {
        private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        [OperationContract]
        public bool ActualizarCajasProducidasDeEmpacadorDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeEmpacador, string pCodigoDeProducto, string pCajasProducidas,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pNombreDeEmpacador).First().id;
                int _idProducto = MetodosProducto.BuscarPorCodigo(pCodigoDeProducto, conZupla).Id;

                List<proProduccionEmpacadorTemporal> _produccionEmpacadores = MetodosProduccionEmpacadorTemporal.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);

                if (_produccionEmpacadores.Count == 0 || !_produccionEmpacadores.Any(par => par.IdEmpacador == _idTrabajador))
                {
                    MetodosProduccionEmpacadorTemporal.Insertar(new proProduccionEmpacadorTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdEmpacador = _idTrabajador,
                        IdProducto = _idProducto,
                        Cajas = int.Parse(pCajasProducidas),
                        Usuario = pUsuario
                    }, conZupla);
                }
                else
                {
                    proProduccionEmpacadorTemporal _produccionEmpacador = _produccionEmpacadores.Where(par => par.IdEmpacador == _idTrabajador).First();

                    _produccionEmpacador.IdProducto = _idProducto;
                    _produccionEmpacador.Cajas = int.Parse(pCajasProducidas);
                    _produccionEmpacador.Usuario = pUsuario;

                    MetodosProduccionEmpacadorTemporal.Actualizar(_produccionEmpacador, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Empacado", "Empacado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarConteoDeVasosPorEstucheDeEmpacadorDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pCodigoDeProducto, string pVasosPorEstuche, string pId,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idProducto = MetodosProducto.BuscarPorCodigo(pCodigoDeProducto, conZupla).Id;
                int _id = pId != "" ? Int16.Parse(pId) : 0;

                if (_id == 0)
                {
                    MetodosConteoEstuche.Insertar(new proConteoEstuche
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdProducto = _idProducto,
                        VasosPorEstuche = int.Parse(pVasosPorEstuche),
                        Usuario = pUsuario
                    }, conZupla);
                }
                else
                {
                    proConteoEstuche _conteo = MetodosConteoEstuche.Buscar(_id, conZupla);

                    _conteo.IdProducto = _idProducto;
                    _conteo.VasosPorEstuche = int.Parse(pVasosPorEstuche);
                    _conteo.Usuario = pUsuario;

                    MetodosConteoEstuche.Actualizar(_conteo, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Empacado", "Empacado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarConteoDeVasosPorEstucheDeEmpacadorDePS(string pId)
        {
            try
            {
                MetodosConteoEstuche.Borrar(Int16.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Empacado", "Empacado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarCajasPorEmpacadorDeEmpacadorDePS(string pId)
        {
            try
            {
                MetodosProduccionEmpacadorTemporal.Borrar(Int16.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Empacado", "Empacado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarCajasSelladasDeSelladorDeCajasDePS(string pId)
        {
            try
            {
                MetodosPesoPromTemporal.Borrar(Int16.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Empacado", "Empacado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarConCajasSelladasDeSelladorDeCajasDePS(string pFecha, string pCodigoDeTurno, string pNombreDeOperador, string pCodigoDeMaquina, string pCodigoDeProducto,
            string pPeso1, string pPeso2, string pPeso3, string pPeso4, string pPeso5, string pPeso6, string pPeso7, string pPeso8, string pPeso9, string pPeso10,
            string pTotalCajas, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idProducto = MetodosProducto.BuscarPorCodigo(pCodigoDeProducto, conZupla).Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;

                List<proPesoPromTemporal> _pesos = MetodosPesoPromTemporal.BuscarPorFechaTurnoOperador(
                    _fecha, _idTurno, _idOperador, conZupla);

                if (_pesos.Count == 0 || !_pesos.Any(par => par.IdMaquina == _idMaquina && par.IdProducto == _idProducto))
                {
                    MetodosPesoPromTemporal.Insertar(new proPesoPromTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdOperador = _idOperador,
                        IdMaquina = _idMaquina,
                        IdProducto = _idProducto,
                        Peso1 = !String.IsNullOrEmpty(pPeso1) ? decimal.Parse(pPeso1.Replace('.', ',')) : (decimal?)null,
                        Peso2 = !String.IsNullOrEmpty(pPeso2) ? decimal.Parse(pPeso2.Replace('.', ',')) : (decimal?)null,
                        Peso3 = !String.IsNullOrEmpty(pPeso3) ? decimal.Parse(pPeso3.Replace('.', ',')) : (decimal?)null,
                        Peso4 = !String.IsNullOrEmpty(pPeso4) ? decimal.Parse(pPeso4.Replace('.', ',')) : (decimal?)null,
                        Peso5 = !String.IsNullOrEmpty(pPeso5) ? decimal.Parse(pPeso5.Replace('.', ',')) : (decimal?)null,
                        Peso6 = !String.IsNullOrEmpty(pPeso6) ? decimal.Parse(pPeso6.Replace('.', ',')) : (decimal?)null,
                        Peso7 = !String.IsNullOrEmpty(pPeso7) ? decimal.Parse(pPeso7.Replace('.', ',')) : (decimal?)null,
                        Peso8 = !String.IsNullOrEmpty(pPeso8) ? decimal.Parse(pPeso8.Replace('.', ',')) : (decimal?)null,
                        Peso9 = !String.IsNullOrEmpty(pPeso9) ? decimal.Parse(pPeso9.Replace('.', ',')) : (decimal?)null,
                        Peso10 = !String.IsNullOrEmpty(pPeso10) ? decimal.Parse(pPeso10.Replace('.', ',')) : (decimal?)null,
                        TotalCajas = pTotalCajas != "" ? int.Parse(pTotalCajas) : (int?)null,
                        Funparm = false,
                        Usuario = pUsuario
                    }, conZupla);


                }
                else
                {
                    proPesoPromTemporal _pesoPromTemporal = _pesos.Where(par => par.IdMaquina == _idMaquina && par.IdProducto == _idProducto).First();

                    _pesoPromTemporal.Peso1 = !String.IsNullOrEmpty(pPeso1) ? decimal.Parse(pPeso1.Replace('.', ',')) : (decimal?)null;
                    _pesoPromTemporal.Peso2 = !String.IsNullOrEmpty(pPeso2) ? decimal.Parse(pPeso2.Replace('.', ',')) : (decimal?)null;
                    _pesoPromTemporal.Peso3 = !String.IsNullOrEmpty(pPeso3) ? decimal.Parse(pPeso3.Replace('.', ',')) : (decimal?)null;
                    _pesoPromTemporal.Peso4 = !String.IsNullOrEmpty(pPeso4) ? decimal.Parse(pPeso4.Replace('.', ',')) : (decimal?)null;
                    _pesoPromTemporal.Peso5 = !String.IsNullOrEmpty(pPeso5) ? decimal.Parse(pPeso5.Replace('.', ',')) : (decimal?)null;
                    _pesoPromTemporal.Peso6 = !String.IsNullOrEmpty(pPeso6) ? decimal.Parse(pPeso6.Replace('.', ',')) : (decimal?)null;
                    _pesoPromTemporal.Peso7 = !String.IsNullOrEmpty(pPeso7) ? decimal.Parse(pPeso7.Replace('.', ',')) : (decimal?)null;
                    _pesoPromTemporal.Peso8 = !String.IsNullOrEmpty(pPeso8) ? decimal.Parse(pPeso8.Replace('.', ',')) : (decimal?)null;
                    _pesoPromTemporal.Peso9 = !String.IsNullOrEmpty(pPeso9) ? decimal.Parse(pPeso9.Replace('.', ',')) : (decimal?)null;
                    _pesoPromTemporal.Peso10 = !String.IsNullOrEmpty(pPeso10) ? decimal.Parse(pPeso10.Replace('.', ',')) : (decimal?)null;
                    _pesoPromTemporal.TotalCajas = pTotalCajas != "" ? int.Parse(pTotalCajas) : (int?)null;
                    _pesoPromTemporal.Funparm = false;
                    _pesoPromTemporal.Usuario = pUsuario;

                    MetodosPesoPromTemporal.Actualizar(_pesoPromTemporal, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Empacado", "Empacado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public List<DTOCajasProducidasDeEmpacadorDePS> ObtenerCajasProducidasDeEmpacadorDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            List<DTOCajasProducidasDeEmpacadorDePS> _dtoCajasProducidas = new List<DTOCajasProducidasDeEmpacadorDePS>();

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
                    _dtoCajasProducidas.Add(new DTOCajasProducidasDeEmpacadorDePS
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
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Empacado", "Empacado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                throw exp;
            }
        }

        [OperationContract]
        public List<DTOConteoDeVaososPorEstucheDeEmpacadorDePS> ObtenerConteoDeVasosPorEstucheDeEmpacadorDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            List<DTOConteoDeVaososPorEstucheDeEmpacadorDePS> _dtoConteos = new List<DTOConteoDeVaososPorEstucheDeEmpacadorDePS>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

                List<proConteoEstuche> _conteos = MetodosConteoEstuche.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);
                _conteos.ForEach(pro =>
                    _dtoConteos.Add(new DTOConteoDeVaososPorEstucheDeEmpacadorDePS
                    {
                        Id = pro.Id,
                        CodigoDeProducto = _productos.Where(prod => prod.Id == pro.IdProducto).First().CodigoProducto,
                        VasosPorEstuche = pro.VasosPorEstuche
                    }));

                return _dtoConteos;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Empacado", "Empacado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                throw exp;
            }
        }

        [OperationContract]
        public List<DTOCajasSelladasDePS> ObtenerCajasSelladasDeSelladorDeCajasDePS(string pFecha, string pCodigoDeTurno, string pNombreDeOperador)
        {
            List<DTOCajasSelladasDePS> _dtoCajasSelladas = new List<DTOCajasSelladasDePS>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;

                List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

                List<proPesoPromTemporal> _pesos = MetodosPesoPromTemporal.BuscarPorFechaTurnoOperador(
                    _fecha, _idTurno, _idOperador, conZupla);
                _pesos.ForEach(pro =>
                    _dtoCajasSelladas.Add(new DTOCajasSelladasDePS
                    {
                        IdDeCajasSelladas = pro.Id,
                        CodigoDeMaquina = _maquinas.Where(maq => maq.Id == pro.IdMaquina).First().Nombre,
                        CodigoDeProducto = _productos.Where(prod => prod.Id == pro.IdProducto).First().CodigoProducto,
                        Peso1 = pro.Peso1,
                        Peso2 = pro.Peso2,
                        Peso3 = pro.Peso3,
                        Peso4 = pro.Peso4,
                        Peso5 = pro.Peso5,
                        Peso6 = pro.Peso6,
                        Peso7 = pro.Peso7,
                        Peso8 = pro.Peso8,
                        Peso9 = pro.Peso9,
                        Peso10 = pro.Peso10,
                        TotalCajas = pro.TotalCajas,
                    }));

                return _dtoCajasSelladas;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Empacado", "Empacado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                throw exp;
            }
        }

        [OperationContract]
        public List<DTOCajasSelladasDePS> ObtenerCajasSelladasDeSupervisorDePS(string pFecha, string pCodigoDeTurno)
        {
            List<DTOCajasSelladasDePS> _dtoCajasSelladas = new List<DTOCajasSelladasDePS>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;

                List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).ToList();
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

                List<proPesoPromTemporal> _pesos = MetodosPesoPromTemporal.BuscarPorFechaTurno(
                    _fecha, _idTurno, conZupla).Where(pro => _maquinas.Select(maq => maq.Id).Contains(pro.IdMaquina)).ToList();

                foreach (proPesoPromTemporal _peso in _pesos)
                {
                    int _cajas = 0;
                    try
                    {
                        _cajas = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurnoProducto(_peso.Fecha, 1, _peso.IdMaquina, _peso.IdTurno, _peso.IdProducto, conZupla).Cajas;
                    }
                    catch { }

                    _dtoCajasSelladas.Add(new DTOCajasSelladasDePS
                    {
                        IdDeCajasSelladas = _peso.Id,
                        CodigoDeMaquina = _maquinas.Where(maq => maq.Id == _peso.IdMaquina).First().Nombre,
                        CodigoDeProducto = _productos.Where(prod => prod.Id == _peso.IdProducto).First().CodigoProducto,
                        Peso1 = _peso.Peso1,
                        Peso2 = _peso.Peso2,
                        Peso3 = _peso.Peso3,
                        Peso4 = _peso.Peso4,
                        Peso5 = _peso.Peso5,
                        Peso6 = _peso.Peso6,
                        Peso7 = _peso.Peso7,
                        Peso8 = _peso.Peso8,
                        Peso9 = _peso.Peso9,
                        Peso10 = _peso.Peso10,
                        TotalCajas = _cajas > 0 ? _cajas : (int?)null,
                    });
                }

                return _dtoCajasSelladas;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Empacado", "Empacado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                throw exp;
            }
        }

        [OperationContract]
        public List<DTOCajasProducidasDeEmpacadorDePS> ObtenerCajasPorEmpacadoreSupervisorDePS(string pFecha, string pCodigoDeTurno)
        {
            List<DTOCajasProducidasDeEmpacadorDePS> _dtoCajasPorEmpacadores = new List<DTOCajasProducidasDeEmpacadorDePS>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;

                List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
                List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);

                List<proProduccionEmpacadorTemporal> _pesos = MetodosProduccionEmpacadorTemporal.BuscarPorFechaTurno(
                    _fecha, _idTurno, conZupla);
                List<DTOCajasSelladasDePS> _cajasSelladas = ObtenerCajasSelladasDeSupervisorDePS(pFecha, pCodigoDeTurno);

                _pesos.OrderBy(pro => pro.IdMaquina).ThenBy(pro => pro.IdProducto).ToList()
                    .ForEach(pro =>
                    _dtoCajasPorEmpacadores.Add(new DTOCajasProducidasDeEmpacadorDePS
                    {
                        CodigoDeMaquina = _maquinas.Where(maq => maq.Id == pro.IdMaquina).First().Nombre,
                        CodigoDeProducto = _productos.Where(prod => prod.Id == pro.IdProducto).First().CodigoProducto,
                        NombreDeEmpacador = _trabajadores.Where(tra => tra.id == pro.IdEmpacador).First().Nombre,
                        CajasProducidas = pro.Cajas,
                        /*TotalCajas = _cajasSelladas.Any(caj => caj.CodigoDeMaquina == _maquinas.Where(maq => maq.Id == pro.IdMaquina).First().Nombre &&
                                                               caj.CodigoDeProducto == _productos.Where(prod => prod.Id == pro.IdProducto).First().CodigoProducto) ?
                                     _cajasSelladas.Where(caj => caj.CodigoDeMaquina == _maquinas.Where(maq => maq.Id == pro.IdMaquina).First().Nombre &&
                                                                 caj.CodigoDeProducto == _productos.Where(prod => prod.Id == pro.IdProducto).First().CodigoProducto).First().TotalCajas : (int?)null*/
                    }));

                return _dtoCajasPorEmpacadores;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Empacado", "Empacado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                throw exp;
            }
        }
    }
}