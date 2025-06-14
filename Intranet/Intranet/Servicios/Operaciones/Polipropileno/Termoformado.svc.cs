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
using Transversal.DTOs.Operaciones.Polipropileno.Termoformado;
using Transversal.Enums;
using Transversal.Utilidades;

namespace Servicios.Operaciones.Polipropileno
{
    [ServiceContract]
    public partial class Termoformado
    {
        private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        #region ControlDePeso
        [OperationContract]
        public bool ActualizarControlDePesoDeMaquinaDePP(string pFecha, string pCodigoDeTurno, 
            string pPesaje, string pCodigoDeMaquina, string pCodigoDeProducto, string pHoraDeMuestra, string pVasosPorEstuche, string pPesoDeCaja,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idProducto = MetodosProducto.BuscarPorCodigo(pCodigoDeProducto, conZupla).Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;

                List<proPesoPromTemporal> _pesos = MetodosPesoPromTemporal.BuscarPorFechaTurno(
                    _fecha, _idTurno, conZupla);

                if (_pesos.Count == 0 || !_pesos.Any(par => par.IdMaquina == _idMaquina && par.IdProducto == _idProducto))/* &&
                    (
                        (int.Parse(pPesaje) == 1 && par.Peso1.HasValue) ||
                        (int.Parse(pPesaje) == 2 && par.Peso2.HasValue) ||
                        (int.Parse(pPesaje) == 3 && par.Peso3.HasValue) ||
                        (int.Parse(pPesaje) == 4 && par.Peso4.HasValue)
                    )*/
                {
                    MetodosPesoPromTemporal.Insertar(new proPesoPromTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdProducto = _idProducto,
                        Peso1 = int.Parse(pPesaje) == 1 ? decimal.Parse(pPesoDeCaja.Replace('.', ',')) : (decimal?)null,
                        Peso2 = int.Parse(pPesaje) == 2 ? decimal.Parse(pPesoDeCaja.Replace('.', ',')) : (decimal?)null,
                        Peso3 = int.Parse(pPesaje) == 3 ? decimal.Parse(pPesoDeCaja.Replace('.', ',')) : (decimal?)null,
                        Peso4 = int.Parse(pPesaje) == 4 ? decimal.Parse(pPesoDeCaja.Replace('.', ',')) : (decimal?)null,
                        HoraDeMuestra1 = int.Parse(pPesaje) == 1 ? TimeSpan.Parse(pHoraDeMuestra) : (TimeSpan?)null,
                        HoraDeMuestra2 = int.Parse(pPesaje) == 2 ? TimeSpan.Parse(pHoraDeMuestra) : (TimeSpan?)null,
                        HoraDeMuestra3 = int.Parse(pPesaje) == 3 ? TimeSpan.Parse(pHoraDeMuestra) : (TimeSpan?)null,
                        HoraDeMuestra4 = int.Parse(pPesaje) == 4 ? TimeSpan.Parse(pHoraDeMuestra) : (TimeSpan?)null,
                        Usuario = pUsuario
                    }, conZupla);
                }
                else
                {
                    proPesoPromTemporal _pesoPromTemporal = _pesos.First(par => par.IdMaquina == _idMaquina && par.IdProducto == _idProducto);

                    _pesoPromTemporal.IdProducto = _idProducto;
                    switch (int.Parse(pPesaje))
                    {
                        case 1:
                            _pesoPromTemporal.Peso1 = decimal.Parse(pPesoDeCaja.Replace('.', ','));
                            _pesoPromTemporal.HoraDeMuestra1 = TimeSpan.Parse(pHoraDeMuestra);
                            break;
                        case 2:
                            _pesoPromTemporal.Peso2 = decimal.Parse(pPesoDeCaja.Replace('.', ','));
                            _pesoPromTemporal.HoraDeMuestra2 = TimeSpan.Parse(pHoraDeMuestra);
                            break;
                        case 3:
                            _pesoPromTemporal.Peso3 = decimal.Parse(pPesoDeCaja.Replace('.', ','));
                            _pesoPromTemporal.HoraDeMuestra3 = TimeSpan.Parse(pHoraDeMuestra);
                            break;
                        case 4:
                            _pesoPromTemporal.Peso4 = decimal.Parse(pPesoDeCaja.Replace('.', ','));
                            _pesoPromTemporal.HoraDeMuestra4 = TimeSpan.Parse(pHoraDeMuestra);
                            break;
                    }

                    //_pesoPromTemporal.Observacion = pObservacion;
                    _pesoPromTemporal.Usuario = pUsuario;

                    MetodosPesoPromTemporal.Actualizar(_pesoPromTemporal, conZupla);
                }

                List<proConteoEstuche> _conteos = MetodosConteoEstuche.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);

                if (_conteos.Count == 0 || !_conteos.Any(par => par.NumeroDeConteo.HasValue &&
                    par.NumeroDeConteo == int.Parse(pPesaje) && par.IdProducto == _idProducto)
                    )
                {
                    MetodosConteoEstuche.Insertar(new proConteoEstuche
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdProducto = _idProducto,
                        NumeroDeConteo = int.Parse(pPesaje),
                        VasosPorEstuche = int.Parse(pVasosPorEstuche),
                        Usuario = pUsuario
                    }, conZupla);
                }
                else
                {
                    proConteoEstuche _conteo = _conteos.Where(par => par.NumeroDeConteo.HasValue &&
                        par.NumeroDeConteo == int.Parse(pPesaje) && par.IdProducto == _idProducto)
                        .First();

                    _conteo.NumeroDeConteo = int.Parse(pPesaje);
                    _conteo.VasosPorEstuche = int.Parse(pVasosPorEstuche);
                    _conteo.Usuario = pUsuario;

                    MetodosConteoEstuche.Actualizar(_conteo, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public List<DTOControlDePesoDeMaquinaDePP> ObtenerControlDePesoDeMaquinaDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            List<DTOControlDePesoDeMaquinaDePP> _controles = new List<DTOControlDePesoDeMaquinaDePP>();
            List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                /*int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;*/

                List<proPesoPromTemporal> _pesos = MetodosPesoPromTemporal.BuscarPorFechaMaquina(_fecha, _idMaquina, conZupla)
                    .Where(pes => pes.IdTurno == _idTurno).ToList();
                List<proConteoEstuche> _conteos = MetodosConteoEstuche.BuscarPorFechaMaquinaTurno(_fecha, _idMaquina, _idTurno, conZupla);

                foreach (proPesoPromTemporal _peso in _pesos)
                {
                    for (int _pesaje = 1; _pesaje < 5; _pesaje++)
                    {
                        if (_pesaje == 1 && _peso.Peso1.HasValue)
                        {
                            DTOControlDePesoDeMaquinaDePP _control = new DTOControlDePesoDeMaquinaDePP();

                            _control.IdPesoProm = _peso.Id;
                            _control.Pesaje = _pesaje;
                            _control.CodigoDeProducto = _productos.Where(pro => pro.Id == _peso.IdProducto).First().CodigoProducto;
                            if (_peso.HoraDeMuestra1.HasValue) _control.HoraDeMuestra = _peso.HoraDeMuestra1.Value.ToString();
                            if (_conteos.Any(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto))
                            {
                                _control.VasosPorEstuche = _conteos.Where(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                          .First().VasosPorEstuche;
                                _control.IdConteoDeVasos = _conteos.First(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                          .Id;
                            }
                            _control.PesoDeCaja = _peso.Peso1.Value;

                            _controles.Add(_control);
                        }
                        else if (_pesaje == 2 && _peso.Peso2.HasValue)
                        {
                            DTOControlDePesoDeMaquinaDePP _control = new DTOControlDePesoDeMaquinaDePP();
                            _control.IdPesoProm = _peso.Id;
                            _control.Pesaje = _pesaje;
                            _control.CodigoDeProducto = _productos.Where(pro => pro.Id == _peso.IdProducto).First().CodigoProducto;
                            if (_peso.HoraDeMuestra2.HasValue) _control.HoraDeMuestra = _peso.HoraDeMuestra2.Value.ToString();
                            if (_conteos.Any(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto))
                            {
                                _control.VasosPorEstuche = _conteos.Where(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                          .First().VasosPorEstuche;
                                _control.IdConteoDeVasos = _conteos.First(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                          .Id;
                            }
                            _control.PesoDeCaja = _peso.Peso2.Value;

                            _controles.Add(_control);
                        }
                        else if (_pesaje == 3 && _peso.Peso3.HasValue)
                        {
                            DTOControlDePesoDeMaquinaDePP _control = new DTOControlDePesoDeMaquinaDePP();
                            _control.IdPesoProm = _peso.Id;
                            _control.Pesaje = _pesaje;
                            _control.CodigoDeProducto = _productos.Where(pro => pro.Id == _peso.IdProducto).First().CodigoProducto;
                            if (_peso.HoraDeMuestra3.HasValue) _control.HoraDeMuestra = _peso.HoraDeMuestra3.Value.ToString();
                            if (_conteos.Any(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto))
                            {
                                _control.VasosPorEstuche = _conteos.Where(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                          .First().VasosPorEstuche;
                                _control.IdConteoDeVasos = _conteos.First(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                          .Id;
                            }
                            _control.PesoDeCaja = _peso.Peso3.Value;

                            _controles.Add(_control);
                        }
                        else if (_pesaje == 4 && _peso.Peso4.HasValue)
                        {
                            DTOControlDePesoDeMaquinaDePP _control = new DTOControlDePesoDeMaquinaDePP();
                            _control.IdPesoProm = _peso.Id;
                            _control.Pesaje = _pesaje;
                            _control.CodigoDeProducto = _productos.Where(pro => pro.Id == _peso.IdProducto).First().CodigoProducto;
                            if (_peso.HoraDeMuestra4.HasValue) _control.HoraDeMuestra = _peso.HoraDeMuestra4.Value.ToString();
                            if (_conteos.Any(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto))
                            {
                                _control.VasosPorEstuche = _conteos.Where(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                          .First().VasosPorEstuche;

                                _control.IdConteoDeVasos = _conteos.First(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                          .Id;
                            }
                            _control.PesoDeCaja = _peso.Peso4.Value;

                            _controles.Add(_control);
                        }
                    }
                }

                return _controles;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOControlDePesoDeMaquinaDePP>();
            }
        }

        [OperationContract]
        public List<DTOControlDePesoDeMaquinaDePP> ObtenerControlDePesoDeSupervisorDePP(string pFecha, string pCodigoDeTurno)
        {
            List<DTOControlDePesoDeMaquinaDePP> _controles = new List<DTOControlDePesoDeMaquinaDePP>();
            List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla)
                            .Where(maq => maq.IdPlanta.HasValue && maq.IdPlanta.Value == 4).ToList();

                foreach (proMaquina _maquina in _maquinas)
                {
                    List<proPesoPromTemporal> _pesos = MetodosPesoPromTemporal.BuscarPorFechaMaquina(_fecha, _maquina.Id, conZupla)
                    .Where(pes => pes.IdTurno == _idTurno).ToList();
                    List<proConteoEstuche> _conteos = MetodosConteoEstuche.BuscarPorFechaMaquinaTurno(_fecha, _maquina.Id, _idTurno, conZupla);

                    foreach (proPesoPromTemporal _peso in _pesos)
                    {
                        for (int _pesaje = 1; _pesaje < 5; _pesaje++)
                        {
                            if (_pesaje == 1 && _peso.Peso1.HasValue)
                            {
                                DTOControlDePesoDeMaquinaDePP _control = new DTOControlDePesoDeMaquinaDePP();

                                _control.IdPesoProm = _peso.Id;
                                _control.Pesaje = _pesaje;
                                _control.CodigoDeProducto = _productos.Where(pro => pro.Id == _peso.IdProducto).First().CodigoProducto;
                                _control.CodigoDeMaquina = _maquina.Nombre;
                                if (_peso.HoraDeMuestra1.HasValue) _control.HoraDeMuestra = _peso.HoraDeMuestra1.Value.ToString();
                                if (_conteos.Any(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto))
                                {
                                    _control.VasosPorEstuche = _conteos.Where(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                              .First().VasosPorEstuche;
                                    _control.IdConteoDeVasos = _conteos.First(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                              .Id;
                                }
                                _control.PesoDeCaja = _peso.Peso1.Value;

                                _controles.Add(_control);
                            }
                            else if (_pesaje == 2 && _peso.Peso2.HasValue)
                            {
                                DTOControlDePesoDeMaquinaDePP _control = new DTOControlDePesoDeMaquinaDePP();
                                _control.IdPesoProm = _peso.Id;
                                _control.Pesaje = _pesaje;
                                _control.CodigoDeProducto = _productos.Where(pro => pro.Id == _peso.IdProducto).First().CodigoProducto;
                                _control.CodigoDeMaquina = _maquina.Nombre;
                                if (_peso.HoraDeMuestra2.HasValue) _control.HoraDeMuestra = _peso.HoraDeMuestra2.Value.ToString();
                                if (_conteos.Any(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto))
                                {
                                    _control.VasosPorEstuche = _conteos.Where(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                              .First().VasosPorEstuche;
                                    _control.IdConteoDeVasos = _conteos.First(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                              .Id;
                                }
                                _control.PesoDeCaja = _peso.Peso2.Value;

                                _controles.Add(_control);
                            }
                            else if (_pesaje == 3 && _peso.Peso3.HasValue)
                            {
                                DTOControlDePesoDeMaquinaDePP _control = new DTOControlDePesoDeMaquinaDePP();
                                _control.IdPesoProm = _peso.Id;
                                _control.Pesaje = _pesaje;
                                _control.CodigoDeProducto = _productos.Where(pro => pro.Id == _peso.IdProducto).First().CodigoProducto;
                                _control.CodigoDeMaquina = _maquina.Nombre;
                                if (_peso.HoraDeMuestra3.HasValue) _control.HoraDeMuestra = _peso.HoraDeMuestra3.Value.ToString();
                                if (_conteos.Any(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto))
                                {
                                    _control.VasosPorEstuche = _conteos.Where(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                              .First().VasosPorEstuche;
                                    _control.IdConteoDeVasos = _conteos.First(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                              .Id;
                                }
                                _control.PesoDeCaja = _peso.Peso3.Value;

                                _controles.Add(_control);
                            }
                            else if (_pesaje == 4 && _peso.Peso4.HasValue)
                            {
                                DTOControlDePesoDeMaquinaDePP _control = new DTOControlDePesoDeMaquinaDePP();
                                _control.IdPesoProm = _peso.Id;
                                _control.Pesaje = _pesaje;
                                _control.CodigoDeProducto = _productos.Where(pro => pro.Id == _peso.IdProducto).First().CodigoProducto;
                                _control.CodigoDeMaquina = _maquina.Nombre;
                                if (_peso.HoraDeMuestra4.HasValue) _control.HoraDeMuestra = _peso.HoraDeMuestra4.Value.ToString();
                                if (_conteos.Any(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto))
                                {
                                    _control.VasosPorEstuche = _conteos.Where(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                              .First().VasosPorEstuche;

                                    _control.IdConteoDeVasos = _conteos.First(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value == _pesaje && con.IdProducto == _peso.IdProducto)
                                                              .Id;
                                }
                                _control.PesoDeCaja = _peso.Peso4.Value;

                                _controles.Add(_control);
                            }
                        }
                    }
                }

                return _controles;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOControlDePesoDeMaquinaDePP>();
            }
        }

        [OperationContract]
        public bool BorrarControlDePesoDeMaquinaDePP(string pId, string pPesaje)
        {
            try
            {
                string _idPesoProm = pId.Split('-').ElementAt(0);
                string _idConteoDeVasos = pId.Split('-').ElementAt(1);

                if (int.Parse(pPesaje) > 1)
                {
                    proPesoPromTemporal _pesoProm = MetodosPesoPromTemporal.Buscar(int.Parse(_idPesoProm), conZupla);
                    //List<proConteoEstuche> _conteos = MetodosConteoEstuche.BuscarPorFechaMaquinaTurno(_pesoProm.Fecha, _pesoProm.IdMaquina, _pesoProm.IdTurno, conZupla);
                    //proConteoEstuche _conteo = _conteos.FirstOrDefault(con => con.NumeroDeConteo.HasValue && con.NumeroDeConteo.Value.ToString() == _idConteoDeVasos);

                    switch (pPesaje)
                    {
                        case "2":
                            _pesoProm.Peso2 = (int?)null;
                            _pesoProm.HoraDeMuestra2 = (TimeSpan?)null;
                            break;
                        case "3":
                            _pesoProm.Peso3 = (int?)null;
                            _pesoProm.HoraDeMuestra3 = (TimeSpan?)null;
                            break;
                        case "4":
                            _pesoProm.Peso4 = (int?)null;
                            _pesoProm.HoraDeMuestra4 = (TimeSpan?)null;
                            break;
                    }

                    MetodosPesoPromTemporal.Actualizar(_pesoProm, conZupla);
                    MetodosConteoEstuche.Borrar(int.Parse(_idConteoDeVasos), conZupla);
                }
                else
                {
                    MetodosPesoPromTemporal.Borrar(int.Parse(_idPesoProm), conZupla);
                    MetodosConteoEstuche.Borrar(int.Parse(_idConteoDeVasos), conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }
        #endregion

        #region HoraDeArranque
        [OperationContract]
        public bool ActualizarHoraDeArranqueMaquinaDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeOperador1, string pNombreDeOperador2, string pNombreDeOperador3,
            string pHoraDeArranque, string pSupervisor, string pUsuario)
        {
            try
            {
                List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);

                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idOperador1 = _trabajadores.Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? _trabajadores.Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? _trabajadores.Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;
                int? _idSupervisor = pSupervisor != "..." && pSupervisor != "" ? _trabajadores.Where(tra => tra.Nombre == pSupervisor).First().id : (int?)null;
                TimeSpan _horaDeArranque = TimeSpan.Parse(pHoraDeArranque);

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 4, _idMaquina, _idTurno, conZupla);
                if (_produccion == null)
                {
                    _produccion = new proProduccionTemporal
                    {
                        IdPlanta = 4,
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdOperador = _idOperador1,
                        IdOperador2 = _idOperador2,
                        IdOperador3 = _idOperador3,
                        HoraArranque = _horaDeArranque,
                        IdSupervisor = _idSupervisor,
                        Funparm = false,
                        Usuario = pUsuario
                    };
                    MetodosProduccionTemporal.Insertar(_produccion, conZupla);
                }
                else
                {
                    _produccion.IdOperador = _idOperador1;
                    _produccion.HoraArranque = TimeSpan.Parse(pHoraDeArranque);
                    _produccion.IdSupervisor = _idSupervisor;
                    _produccion.Usuario = pUsuario;

                    MetodosProduccionTemporal.Actualizar(_produccion, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public DTOHoraDeArranqueParametrosDeMaquinaDePP ObtenerHoraDeArranqueParametrosObservacionDeMaquinaDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                List<rrhhTrabajador> _trabajdores = MetodosTrabajador.ObtenerTodos(conZupla);
                /*int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;*/

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 4, _idMaquina, _idTurno, conZupla);
                if (_produccion != null)
                {

                    proParametroMaquina _parametros = MetodosParametroMaquina.BuscarPorFechaMaquinaTurno(
                        _fecha, _idMaquina, _idTurno, conZupla);

                    DTOHoraDeArranqueParametrosDeMaquinaDePP _dto = new DTOHoraDeArranqueParametrosDeMaquinaDePP();
                    _dto.HoraDeArranque = _produccion.HoraArranque.HasValue ? _produccion.HoraArranque.Value.ToString() : "";
                    _dto.CiclosPorMinuto = _parametros != null ? _parametros.CiclosPorMinuto : (decimal?)null;
                    _dto.TiempoDeProduccion = _parametros != null ? _parametros.TiempoDeProduccion : (decimal?)null;
                    _dto.CiclosDeProduccion = _parametros != null ? _parametros.CiclosDeProduccion : (decimal?)null;
                    _dto.Supervisor = _produccion.IdSupervisor.HasValue ? _trabajdores.Where(tra => tra.id == _produccion.IdSupervisor.Value).First().Nombre : "";
                    _dto.Operador1 = _produccion.IdOperador.HasValue ? _trabajdores.Where(tra => tra.id == _produccion.IdOperador.Value).First().Nombre : "";
                    _dto.Operador2 = _produccion.IdOperador2.HasValue ? _trabajdores.Where(tra => tra.id == _produccion.IdOperador2.Value).First().Nombre : "";
                    _dto.Operador3 = _produccion.IdOperador3.HasValue ? _trabajdores.Where(tra => tra.id == _produccion.IdOperador3.Value).First().Nombre : "";
                    _dto.Observacion = _produccion.Observacion;
                    if (_parametros != null)
                    {
                        _dto.PistonSuperiorCon = _parametros.PistonSuperiorCon;
                        _dto.AireDeMoldeoCon = _parametros.AireDeMoldeoCon;
                        _dto.PisadorCon = _parametros.PisadorCon;
                        _dto.ExpulsorSopladoCon = _parametros.ExpulsorSopladoCon;
                        _dto.VacioCon = _parametros.VacioCon;
                        _dto.ExpulsorAdelanteCon = _parametros.ExpulsorAdelanteCon;
                        _dto.ExpulsorAtrasCon = _parametros.ExpulsorAtrasCon;
                        _dto.PresionDeMoldeoCon = _parametros.PresionDeMoldeoCon;
                        _dto.PresionDePisadorCon = _parametros.PresionDePisadorCon;
                        _dto.PistonSuperiorDesc = _parametros.PistonSuperiorDesc;
                        _dto.AireDeMoldeoDesc = _parametros.AireDeMoldeoDesc;
                        _dto.PisadorDesc = _parametros.PisadorDesc;
                        _dto.ExpulsorSopladoDesc = _parametros.ExpulsorSopladoDesc;
                        _dto.VacioDesc = _parametros.VacioDesc;
                        _dto.AireDeMoldeoDespues = _parametros.AireDeMoldeoDespues;
                        _dto.AlturaDelPiston = _parametros.AlturaDelPiston;
                        _dto.VelocidadHaciaArriba = _parametros.VelocidadHaciaArriba;
                        _dto.VelocidadHaciaAbajo = _parametros.VelocidadHaciaAbajo;
                        _dto.UnoSuperiorCalefaccion = _parametros.UnoSuperiorCalefaccion;
                        _dto.DosSuperiorCalefaccion = _parametros.DosSuperiorCalefaccion;
                        _dto.TresSuperiorCalefaccion = _parametros.TresSuperiorCalefaccion;
                        _dto.CuatroSuperiorCalefaccion = _parametros.CuatroSuperiorCalefaccion;
                        _dto.CincoSuperiorCalefaccion = _parametros.CincoSuperiorCalefaccion;
                        _dto.SeisSuperiorCalefaccion = _parametros.SeisSuperiorCalefaccion;
                        _dto.SieteSuperiorCalefaccion = _parametros.SieteSuperiorCalefaccion;
                        _dto.OchoSuperiorCalefaccion = _parametros.OchoSuperiorCalefaccion;
                        _dto.NueveSuperiorCalefaccion = _parametros.NueveSuperiorCalefaccion;
                        _dto.UnoInferiorCalefaccion = _parametros.UnoInferiorCalefaccion;
                        _dto.DosInferiorCalefaccion = _parametros.DosInferiorCalefaccion;
                        _dto.TresInferiorCalefaccion = _parametros.TresInferiorCalefaccion;
                        _dto.CuatroInferiorCalefaccion = _parametros.CuatroInferiorCalefaccion;
                        _dto.CincoInferiorCalefaccion = _parametros.CincoInferiorCalefaccion;
                        _dto.SeisInferiorCalefaccion = _parametros.SeisInferiorCalefaccion;
                        _dto.SieteInferiorCalefaccion = _parametros.SieteInferiorCalefaccion;
                        _dto.OchoInferiorCalefaccion = _parametros.OchoInferiorCalefaccion;
                        _dto.NueveInferiorCalefaccion = _parametros.NueveInferiorCalefaccion;
                        _dto.TemperaturaDeAguaCalefaccion = _parametros.TemperaturaDeAguaCalefaccion;
                        _dto.PresionDeAguaCalefaccion = _parametros.PresionDeAguaCalefaccion;
                        _dto.CargaMM = _parametros.CargaMM;
                        _dto.EsperaMM = _parametros.EsperaMM;
                        _dto.VelocidadPorcentaje = _parametros.VelocidadPorcentaje;
                        _dto.DescargaMM = _parametros.DescargaMM;
                        _dto.Rodillo1 = _parametros.Rodillo1;
                        _dto.Rodillo2 = _parametros.Rodillo2;
                        _dto.Refaccion = _parametros.Refaccion;
                        _dto.CiclosDeArranque = _parametros.CiclosDeArranque;
                        _dto.LongitudDeAvance = _parametros.LongitudDeAvance;
                        _dto.VelocidadDeAvance = _parametros.VelocidadDeAvance;
                        _dto.RegulacionDeMesaDespues = _parametros.RegulacionDeMesaDespues;
                        _dto.SectorDeMoldeoAngulo = _parametros.SectorDeMoldeoAngulo;
                        _dto.HaciaAbajoAngulo = _parametros.HaciaAbajoAngulo;
                        _dto.BascularAngulo = _parametros.BascularAngulo;
                        _dto.HaciaArribaAngulo = _parametros.HaciaArribaAngulo;
                        _dto.CerrarAngulo = _parametros.CerrarAngulo;
                        _dto.FinAngulo = _parametros.FinAngulo;
                        _dto.SectorDeMoldeoVelocidad = _parametros.SectorDeMoldeoVelocidad;
                        _dto.HaciaAbajoVelocidad = _parametros.HaciaAbajoVelocidad;
                        _dto.BascularVelocidad = _parametros.BascularVelocidad;
                        _dto.HaciaArribaVelocidad = _parametros.HaciaArribaVelocidad;
                        _dto.CerrarVelocidad = _parametros.CerrarVelocidad;
                        _dto.FinVelocidad = _parametros.FinVelocidad;
                    }

                    return _dto;
                }

                return new DTOHoraDeArranqueParametrosDeMaquinaDePP();
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new DTOHoraDeArranqueParametrosDeMaquinaDePP();
            }
        }
        #endregion

        #region BobinaNoConforme
        [OperationContract]
        public bool ActualizarBobinasUtilizadasDeMaquinaDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeOperador1, string pNombreDeOperador2, string pNombreDeOperador3,
            string pBobinaUtilizada, string pFechaDeBobina, string pHoraDeRollo, string pProduccionDeRollo,
            string pHoraDeParada, string pTiempoDeParada, bool pContinuacionDeBobina, bool pFinDeLamina, bool pCambioPorDefecto, bool pConcesion, string pId,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;
                DateTime _fechaDeBobina = DateTime.Parse(pFechaDeBobina);

                List<proBobinaUtilizada> _bobinas = MetodosBobinaUtilizada.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);

                if ((_bobinas.Count == 0 ||
                    !_bobinas.Any(bob => bob.NumeroBobina == pBobinaUtilizada)) &&
                    //!_bobinas.Any(bob => bob.NumeroBobina == pBobinaUtilizada && bob.FechaDeBobina == _fechaDeBobina)) &&
                    pId == "")
                {
                    proBobinaUtilizada _bobinaUtilizada = new proBobinaUtilizada();
                    _bobinaUtilizada.Fecha = _fecha;
                    _bobinaUtilizada.IdTurno = _idTurno;
                    _bobinaUtilizada.IdMaquina = _idMaquina;
                    _bobinaUtilizada.IdOperador = _idOperador1;
                    _bobinaUtilizada.IdOperador2 = _idOperador2;
                    _bobinaUtilizada.IdOperador3 = _idOperador3;
                    _bobinaUtilizada.NumeroBobina = pBobinaUtilizada;
                    _bobinaUtilizada.FechaDeBobina = _fechaDeBobina;
                    _bobinaUtilizada.HoraDeRollo = pHoraDeRollo != "" ? TimeSpan.Parse(pHoraDeRollo) : (TimeSpan?)null;
                    _bobinaUtilizada.ProduccionDeRollo = pProduccionDeRollo != "" ? int.Parse(pProduccionDeRollo) : (int?)null;
                    _bobinaUtilizada.HoraDeParada = pHoraDeParada != "" ? TimeSpan.Parse(pHoraDeParada) : (TimeSpan?)null;
                    _bobinaUtilizada.TiempoDeParada = pTiempoDeParada != "" ? int.Parse(pTiempoDeParada) : (int?)null;
                    _bobinaUtilizada.ContinuidadDeBobina = pContinuacionDeBobina;
                    _bobinaUtilizada.FinDeLamina = pFinDeLamina;
                    _bobinaUtilizada.CambioPorDefecto = pCambioPorDefecto;
                    _bobinaUtilizada.Concesion = pConcesion;
                    _bobinaUtilizada.Usuario = pUsuario;

                    MetodosBobinaUtilizada.Insertar(_bobinaUtilizada, conZupla);
                }
                else
                {
                    proBobinaUtilizada _bobina = _bobinas.First(bob => bob.Id == int.Parse(pId));

                    _bobina.NumeroBobina = pBobinaUtilizada;
                    _bobina.FechaDeBobina = _fechaDeBobina;
                    _bobina.HoraDeRollo = pHoraDeRollo != "" ? TimeSpan.Parse(pHoraDeRollo) : (TimeSpan?)null;
                    _bobina.ProduccionDeRollo = pProduccionDeRollo != "" ? int.Parse(pProduccionDeRollo) : (int?)null;
                    _bobina.HoraDeParada = pHoraDeParada != "" ? TimeSpan.Parse(pHoraDeParada) : (TimeSpan?)null;
                    _bobina.TiempoDeParada = pTiempoDeParada != "" ? int.Parse(pTiempoDeParada) : (int?)null;
                    _bobina.ContinuidadDeBobina = pContinuacionDeBobina;
                    _bobina.FinDeLamina = pFinDeLamina;
                    _bobina.CambioPorDefecto = pCambioPorDefecto;
                    _bobina.Concesion = pConcesion;
                    _bobina.Usuario = pUsuario;

                    MetodosBobinaUtilizada.Actualizar(_bobina, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarBobinasNoConformeDeMaquinaDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeOperador1, string pNombreDeOperador2, string pNombreDeOperador3,
            string pBobina, string pFechaDeBobina, string pCaracteristica,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;

                List<proBobinaNoConforme> _bobinas = MetodosBobinaNoConforme.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);

                if (_bobinas.Count == 0 || !_bobinas.Any(bob => bob.NumeroDeBobina == pBobina))
                {
                    MetodosBobinaNoConforme.Insertar(new proBobinaNoConforme
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdOperador = _idOperador1,
                        IdOperador2 = _idOperador2,
                        IdOperador3 = _idOperador3,
                        NumeroDeBobina = pBobina,
                        FechaDeBobina = DateTime.Parse(pFechaDeBobina),
                        Caracteristica = pCaracteristica,
                        Aprobado = true,
                        Usuario = pUsuario
                    }, conZupla);
                }
                else
                {
                    proBobinaNoConforme _bobina = _bobinas.Where(par => par.NumeroDeBobina == pBobina).First();

                    _bobina.Caracteristica = pCaracteristica;
                    _bobina.Aprobado = true;
                    _bobina.Usuario = pUsuario;

                    MetodosBobinaNoConforme.Actualizar(_bobina, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public List<DTOBobinaNoConformeDeMaquinaDePP> ObtenerBobinasNoConformeDeMaquinaDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            List<DTOBobinaNoConformeDeMaquinaDePP> _dtoBobinasNC = new List<DTOBobinaNoConformeDeMaquinaDePP>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                List<rrhhTrabajador> _trabajdores = MetodosTrabajador.ObtenerTodos(conZupla);
                /*int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;*/

                List<proBobinaNoConforme> _bobinasNC = MetodosBobinaNoConforme.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);
                _bobinasNC.ForEach(bob =>
                    _dtoBobinasNC.Add(new DTOBobinaNoConformeDeMaquinaDePP
                    {
                        Id = bob.Id,
                        Bobina = bob.NumeroDeBobina,
                        FechaDeBobina = bob.FechaDeBobina.ToShortDateString(),
                        Caracteristica = bob.Caracteristica,
                        Operador1 = _trabajdores.Where(tra => tra.id == bob.IdOperador).First().Nombre,
                        Operador2 = bob.IdOperador2.HasValue ? _trabajdores.Where(tra => tra.id == bob.IdOperador2.Value).First().Nombre : "",
                        Operador3 = bob.IdOperador3.HasValue ? _trabajdores.Where(tra => tra.id == bob.IdOperador3.Value).First().Nombre : ""
                    }));

                return _dtoBobinasNC;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOBobinaNoConformeDeMaquinaDePP>();
            }
        }

        [OperationContract]
        public bool BorrarBobinaNoConformeDeMaquinaDePP(string pId)
        {
            try
            {
                MetodosBobinaNoConforme.Borrar(int.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }
        #endregion

        [OperationContract]
        public bool ActualizarParametrosDeMaquinaDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeOperador1, string pNombreDeOperador2, string pNombreDeOperador3,
            string pPistonSuperiorCon, string pAireDeMoldeoCon, string pPisadorCon, string pExpulsorSopladoCon,
            string pVacioCon, string pExpulsorAdelanteCon, string pExpulsorAtrasCon, string pPresionDeMoldeoCon,
            string pPresionDePisadorCon, string pPistonSuperiorDesc, string pAireDeMoldeoDesc,
            string pPisadorDesc, string pExpulsorSopladoDesc, string pVacioDesc, string pAireDeMoldeoDespues,
            string pAlturaDelPiston, string pVelocidadHaciaArriba, string pVelocidadHaciaAbajo, string pUnoSuperiorCalefaccion,
            string pDosSuperiorCalefaccion, string pTresSuperiorCalefaccion, string pCuatroSuperiorCalefaccion,
            string pCincoSuperiorCalefaccion, string pSeisSuperiorCalefaccion, string pSieteSuperiorCalefaccion,
            string pOchoSuperiorCalefaccion, string pNueveSuperiorCalefaccion, string pUnoInferiorCalefaccion,
            string pDosInferiorCalefaccion, string pTresInferiorCalefaccion, string pCuatroInferiorCalefaccion,
            string pCincoInferiorCalefaccion, string pSeisInferiorCalefaccion, string pSieteInferiorCalefaccion,
            string pOchoInferiorCalefaccion, string pNueveInferiorCalefaccion, string pTemperaturaDeAguaCalefaccion,
            string pPresionDeAguaCalefaccion, string pCargaMM, string pEsperaMM,
            string pVelocidadPorcentaje, string pDescargaMM, string pRodillo1,
            string pRodillo2, string pRefaccion, string pCiclosDeArranque,
            string pLongitudDeAvance, string pVelocidadDeAvance, string pRegulacionDeMesaDespues,
            string pSectorDeMoldeoAngulo, string pHaciaAbajoAngulo, string pBascularAngulo,
            string pHaciaArribaAngulo, string pCerrarAngulo, string pFinAngulo,
            string pSectorDeMoldeoVelocidad, string pHaciaAbajoVelocidad, string pBascularVelocidad,
            string pHaciaArribaVelocidad, string pCerrarVelocidad, string pFinVelocidad,
            string pCiclosPorMinutos, string pTiempoDeProduccion, string pCiclosDeProduccion,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                //int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ?? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                //int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ?? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;

                proParametroMaquina _parametros = MetodosParametroMaquina.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);

                if (_parametros == null)
                {
                    MetodosParametroMaquina.Insertar(new proParametroMaquina
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        PistonSuperiorCon = pPistonSuperiorCon,
                        AireDeMoldeoCon = pAireDeMoldeoCon,
                        PisadorCon = pPisadorCon,
                        ExpulsorSopladoCon = pExpulsorSopladoCon,
                        VacioCon = pVacioCon,
                        ExpulsorAdelanteCon = pExpulsorAdelanteCon,
                        ExpulsorAtrasCon = pExpulsorAtrasCon,
                        PresionDeMoldeoCon = pPresionDeMoldeoCon,
                        PresionDePisadorCon = pPresionDePisadorCon,
                        PistonSuperiorDesc = pPistonSuperiorDesc,
                        AireDeMoldeoDesc = pAireDeMoldeoDesc,
                        PisadorDesc = pPisadorDesc,
                        ExpulsorSopladoDesc = pExpulsorSopladoDesc,
                        VacioDesc = pVacioDesc,
                        AireDeMoldeoDespues = pAireDeMoldeoDespues,
                        AlturaDelPiston = pAlturaDelPiston,
                        VelocidadHaciaArriba = pVelocidadHaciaArriba,
                        VelocidadHaciaAbajo = pVelocidadHaciaAbajo,
                        UnoSuperiorCalefaccion = pUnoSuperiorCalefaccion,
                        DosSuperiorCalefaccion = pDosSuperiorCalefaccion,
                        TresSuperiorCalefaccion = pTresSuperiorCalefaccion,
                        CuatroSuperiorCalefaccion = pCuatroSuperiorCalefaccion,
                        CincoSuperiorCalefaccion = pCincoSuperiorCalefaccion,
                        SeisSuperiorCalefaccion = pSeisSuperiorCalefaccion,
                        SieteSuperiorCalefaccion = pSieteSuperiorCalefaccion,
                        OchoSuperiorCalefaccion = pOchoSuperiorCalefaccion,
                        NueveSuperiorCalefaccion = pNueveSuperiorCalefaccion,
                        UnoInferiorCalefaccion = pUnoInferiorCalefaccion,
                        DosInferiorCalefaccion = pDosInferiorCalefaccion,
                        TresInferiorCalefaccion = pTresInferiorCalefaccion,
                        CuatroInferiorCalefaccion = pCuatroInferiorCalefaccion,
                        CincoInferiorCalefaccion = pCincoInferiorCalefaccion,
                        SeisInferiorCalefaccion = pSeisInferiorCalefaccion,
                        SieteInferiorCalefaccion = pSieteInferiorCalefaccion,
                        OchoInferiorCalefaccion = pOchoInferiorCalefaccion,
                        NueveInferiorCalefaccion = pNueveInferiorCalefaccion,
                        TemperaturaDeAguaCalefaccion = pTemperaturaDeAguaCalefaccion,
                        PresionDeAguaCalefaccion = pPresionDeAguaCalefaccion,
                        CargaMM = pCargaMM,
                        EsperaMM = pEsperaMM,
                        VelocidadPorcentaje = pVelocidadPorcentaje,
                        DescargaMM = pDescargaMM,
                        Rodillo1 = pRodillo1,
                        Rodillo2 = pRodillo2,
                        Refaccion = pRefaccion,
                        CiclosDeArranque = pCiclosDeArranque,
                        LongitudDeAvance = pLongitudDeAvance,
                        VelocidadDeAvance = pVelocidadDeAvance,
                        RegulacionDeMesaDespues = pRegulacionDeMesaDespues,
                        SectorDeMoldeoAngulo = pSectorDeMoldeoAngulo,
                        HaciaAbajoAngulo = pHaciaAbajoAngulo,
                        BascularAngulo = pBascularAngulo,
                        HaciaArribaAngulo = pHaciaArribaAngulo,
                        CerrarAngulo = pCerrarAngulo,
                        FinAngulo = pFinAngulo,
                        SectorDeMoldeoVelocidad = pSectorDeMoldeoVelocidad,
                        HaciaAbajoVelocidad = pHaciaAbajoVelocidad,
                        BascularVelocidad = pBascularVelocidad,
                        HaciaArribaVelocidad = pHaciaArribaVelocidad,
                        CerrarVelocidad = pCerrarVelocidad,
                        FinVelocidad = pFinVelocidad,
                        CiclosPorMinuto = pCiclosPorMinutos != "" ? decimal.Parse(pCiclosPorMinutos.Replace('.', ',')) : (decimal?)null,
                        TiempoDeProduccion = pTiempoDeProduccion != "" ? decimal.Parse(pTiempoDeProduccion.Replace('.', ',')) : (decimal?)null,
                        CiclosDeProduccion = pCiclosDeProduccion != "" ? decimal.Parse(pCiclosDeProduccion.Replace('.', ',')) : (decimal?)null,
                        Usuario = pUsuario
                    }, conZupla);
                }
                else
                {
                    _parametros.PistonSuperiorCon = pPistonSuperiorCon;
                    _parametros.AireDeMoldeoCon = pAireDeMoldeoCon;
                    _parametros.PisadorCon = pPisadorCon;
                    _parametros.ExpulsorSopladoCon = pExpulsorSopladoCon;
                    _parametros.VacioCon = pVacioCon;
                    _parametros.ExpulsorAdelanteCon = pExpulsorAdelanteCon;
                    _parametros.ExpulsorAtrasCon = pExpulsorAtrasCon;
                    _parametros.PresionDeMoldeoCon = pPresionDeMoldeoCon;
                    _parametros.PresionDePisadorCon = pPresionDePisadorCon;
                    _parametros.PistonSuperiorDesc = pPistonSuperiorDesc;
                    _parametros.AireDeMoldeoDesc = pAireDeMoldeoDesc;
                    _parametros.PisadorDesc = pPisadorDesc;
                    _parametros.ExpulsorSopladoDesc = pExpulsorSopladoDesc;
                    _parametros.VacioDesc = pVacioDesc;
                    _parametros.AireDeMoldeoDespues = pAireDeMoldeoDespues;
                    _parametros.AlturaDelPiston = pAlturaDelPiston;
                    _parametros.VelocidadHaciaArriba = pVelocidadHaciaArriba;
                    _parametros.VelocidadHaciaAbajo = pVelocidadHaciaAbajo;
                    _parametros.UnoSuperiorCalefaccion = pUnoSuperiorCalefaccion;
                    _parametros.DosSuperiorCalefaccion = pDosSuperiorCalefaccion;
                    _parametros.TresSuperiorCalefaccion = pTresSuperiorCalefaccion;
                    _parametros.CuatroSuperiorCalefaccion = pCuatroSuperiorCalefaccion;
                    _parametros.CincoSuperiorCalefaccion = pCincoSuperiorCalefaccion;
                    _parametros.SeisSuperiorCalefaccion = pSeisSuperiorCalefaccion;
                    _parametros.SieteSuperiorCalefaccion = pSieteSuperiorCalefaccion;
                    _parametros.OchoSuperiorCalefaccion = pOchoSuperiorCalefaccion;
                    _parametros.NueveSuperiorCalefaccion = pNueveSuperiorCalefaccion;
                    _parametros.UnoInferiorCalefaccion = pUnoInferiorCalefaccion;
                    _parametros.DosInferiorCalefaccion = pDosInferiorCalefaccion;
                    _parametros.TresInferiorCalefaccion = pTresInferiorCalefaccion;
                    _parametros.CuatroInferiorCalefaccion = pCuatroInferiorCalefaccion;
                    _parametros.CincoInferiorCalefaccion = pCincoInferiorCalefaccion;
                    _parametros.SeisInferiorCalefaccion = pSeisInferiorCalefaccion;
                    _parametros.SieteInferiorCalefaccion = pSieteInferiorCalefaccion;
                    _parametros.OchoInferiorCalefaccion = pOchoInferiorCalefaccion;
                    _parametros.NueveInferiorCalefaccion = pNueveInferiorCalefaccion;
                    _parametros.TemperaturaDeAguaCalefaccion = pTemperaturaDeAguaCalefaccion;
                    _parametros.PresionDeAguaCalefaccion = pPresionDeAguaCalefaccion;
                    _parametros.CargaMM = pCargaMM;
                    _parametros.EsperaMM = pEsperaMM;
                    _parametros.VelocidadPorcentaje = pVelocidadPorcentaje;
                    _parametros.DescargaMM = pDescargaMM;
                    _parametros.Rodillo1 = pRodillo1;
                    _parametros.Rodillo2 = pRodillo2;
                    _parametros.Refaccion = pRefaccion;
                    _parametros.CiclosDeArranque = pCiclosDeArranque;
                    _parametros.LongitudDeAvance = pLongitudDeAvance;
                    _parametros.VelocidadDeAvance = pVelocidadDeAvance;
                    _parametros.RegulacionDeMesaDespues = pRegulacionDeMesaDespues;
                    _parametros.SectorDeMoldeoAngulo = pSectorDeMoldeoAngulo;
                    _parametros.HaciaAbajoAngulo = pHaciaAbajoAngulo;
                    _parametros.BascularAngulo = pBascularAngulo;
                    _parametros.HaciaArribaAngulo = pHaciaArribaAngulo;
                    _parametros.CerrarAngulo = pCerrarAngulo;
                    _parametros.FinAngulo = pFinAngulo;
                    _parametros.SectorDeMoldeoVelocidad = pSectorDeMoldeoVelocidad;
                    _parametros.HaciaAbajoVelocidad = pHaciaAbajoVelocidad;
                    _parametros.BascularVelocidad = pBascularVelocidad;
                    _parametros.HaciaArribaVelocidad = pHaciaArribaVelocidad;
                    _parametros.CerrarVelocidad = pCerrarVelocidad;
                    _parametros.FinVelocidad = pFinVelocidad;
                    _parametros.CiclosPorMinuto = pCiclosPorMinutos != "" ? decimal.Parse(pCiclosPorMinutos.Replace('.', ',')) : (decimal?)null;
                    _parametros.TiempoDeProduccion = pTiempoDeProduccion != "" ? decimal.Parse(pTiempoDeProduccion.Replace('.', ',')) : (decimal?)null;
                    _parametros.CiclosDeProduccion = pCiclosDeProduccion != "" ? decimal.Parse(pCiclosDeProduccion.Replace('.', ',')) : (decimal?)null;
                    _parametros.Usuario = pUsuario;

                    MetodosParametroMaquina.Actualizar(_parametros, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarParadasDeMaquinaDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeOperador1, string pNombreDeOperador2, string pNombreDeOperador3,
            string pHoraDeParada, string pTiempoDeParada, string pGrupoDeCausa, string pCausa,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idCausaDeParada = MetodosCausaParada.BuscarPorCodigo(pCausa, conZupla).Id;
                int _tiempoDeParada = int.Parse(pTiempoDeParada);
                TimeSpan _horaDeParada = TimeSpan.Parse(pHoraDeParada);
                TimeSpan _horaDeArranque = _horaDeParada.Add(new TimeSpan(
                    int.Parse(Math.Truncate((decimal)_tiempoDeParada / (decimal)60).ToString()),
                    int.Parse(Math.Round((((decimal)_tiempoDeParada / (decimal)60) - Math.Truncate((decimal)_tiempoDeParada / (decimal)60)) * (decimal)60, 0).ToString()),
                    0));
                if (_horaDeParada.Add(new TimeSpan(0, 0, _tiempoDeParada, 0)).Days > 0)
                    _horaDeArranque = _horaDeArranque.Subtract(new TimeSpan(1, 0, 0, 0));

                List<proProduccionParadaTemporal> _paradas = MetodosProduccionParadaTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 1, _idMaquina, _idTurno, conZupla);

                if (_paradas.Count == 0 || !_paradas.Any(par => par.HoraParada == _horaDeParada))
                {
                    MetodosProduccionParadaTemporal.Insertar(new proProduccionParadaTemporal
                    {
                        IdPlanta = 4,
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdCausaParada = _idCausaDeParada,
                        HoraParada = _horaDeParada,
                        TiempoParada = int.Parse(pTiempoDeParada),
                        HoraArranque = _horaDeArranque,
                        Usuario = pUsuario
                    }, conZupla);
                }
                else
                {
                    proProduccionParadaTemporal _parada = _paradas.Where(par => par.HoraParada == _horaDeParada).First();

                    _parada.IdCausaParada = _idCausaDeParada;
                    _parada.TiempoParada = _tiempoDeParada;
                    _parada.HoraArranque = _horaDeArranque;
                    _parada.Usuario = pUsuario;

                    MetodosProduccionParadaTemporal.Actualizar(_parada, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarCajasProducidasDeMaquinaDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeOperador1, string pNombreDeOperador2, string pNombreDeOperador3,
            string pCodigoDeProducto, string pCantidad, string pId,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idProducto = MetodosProducto.BuscarPorCodigo(pCodigoDeProducto, conZupla).Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;

                List<proPesoPromTemporal> _pesos = MetodosPesoPromTemporal.BuscarPorFechaTurnoMaquina(
                    _fecha, _idTurno, _idMaquina, conZupla);

                if (pId == "" && _pesos.Count == 0)
                {
                    proPesoPromTemporal _peso = new proPesoPromTemporal();
                    _peso.Fecha = _fecha;
                    _peso.IdTurno = _idTurno;
                    _peso.IdMaquina = _idMaquina;
                    _peso.IdOperador = _idOperador;
                    _peso.IdOperador2 = _idOperador2;
                    _peso.IdOperador3 = _idOperador3;
                    _peso.IdProducto = _idProducto;
                    _peso.TotalCajas = int.Parse(pCantidad);

                    MetodosPesoPromTemporal.Insertar(_peso, conZupla);
                }
                else
                {
                    proPesoPromTemporal _peso = pId != "" ? MetodosPesoPromTemporal.Buscar(int.Parse(pId), conZupla) : _pesos.First();
                    _peso.IdTurno = _idTurno;
                    _peso.IdMaquina = _idMaquina;
                    _peso.IdOperador = _idOperador;
                    _peso.IdOperador2 = _idOperador2;
                    _peso.IdOperador3 = _idOperador3;
                    _peso.TotalCajas = int.Parse(pCantidad);
                    _peso.IdProducto = _idProducto;

                    MetodosPesoPromTemporal.Actualizar(_peso, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarObservacionDeMaquinaDePP(
            string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador1, string pNombreDeOperador2, string pNombreDeOperador3,
            string pObservacion, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.ObtenerTodos(conZupla).Where(tur => tur.Nombre == pCodigoDeMaquina).First().Id;
                int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(_fecha, 4, _idMaquina, _idTurno, conZupla);
                if (_produccion == null)
                {
                    _produccion = new proProduccionTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdOperador = _idOperador1,
                        IdOperador2 = _idOperador2,
                        IdOperador3 = _idOperador3,
                        Observacion = pObservacion,
                        Usuario = pUsuario
                    };
                    MetodosProduccionTemporal.Insertar(_produccion, conZupla);
                }
                else
                {
                    _produccion.Fecha = _fecha;
                    _produccion.IdTurno = _idTurno;
                    _produccion.IdMaquina = _idMaquina;
                    _produccion.IdOperador = _idOperador1;
                    _produccion.IdOperador2 = _idOperador2;
                    _produccion.IdOperador3 = _idOperador3;
                    _produccion.Observacion = pObservacion;
                    _produccion.Usuario = pUsuario;

                    MetodosProduccionTemporal.Actualizar(_produccion, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno/Laminación", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public List<DTOBobinaUtilizadaDeMaquinaDePP> ObtenerBobinasUtilizadasDeMaquinaDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            List<DTOBobinaUtilizadaDeMaquinaDePP> _dtoBobinas = new List<DTOBobinaUtilizadaDeMaquinaDePP>();
            List<proTurno> _turnos = MetodosTurno.ObtenerTodos(conZupla);
            List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodosPorPlanta(4);

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = _turnos.Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                List<rrhhTrabajador> _trabajdores = MetodosTrabajador.ObtenerTodos(conZupla);
                /*int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;*/

                List<proBobinaUtilizada> _bobinas = MetodosBobinaUtilizada.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);
                _bobinas.OrderBy(bob => bob.FechaDeBobina).ToList().ForEach(bob =>
                    _dtoBobinas.Add(new DTOBobinaUtilizadaDeMaquinaDePP
                    {
                        Id = bob.Id,
                        NumeroDeBobina = bob.NumeroBobina,
                        FechaDeBobina = bob.FechaDeBobina.ToShortDateString(),
                        HoraDeRollo = bob.HoraDeRollo.HasValue ? bob.HoraDeRollo.Value.ToString("hh") + ":" + bob.HoraDeRollo.Value.ToString("mm") : "",
                        ProduccionDeRollo = bob.ProduccionDeRollo.HasValue ? bob.ProduccionDeRollo.Value.ToString() : "",
                        HoraDeParada = bob.HoraDeParada.HasValue ? bob.HoraDeParada.Value.ToString("hh") + ":" + bob.HoraDeParada.Value.ToString("mm") : "",
                        TiempoDeParada = bob.TiempoDeParada.HasValue ? bob.TiempoDeParada.Value.ToString() : "",
                        ContinuacionDeBobina = bob.ContinuidadDeBobina,
                        FinDeLamina = bob.FinDeLamina,
                        CambioPorDefecto = bob.CambioPorDefecto,
                        Concesion = bob.Concesion,
                        Operador1 = _trabajdores.Where(tra => tra.id == bob.IdOperador).First().Nombre,
                        Operador2 = bob.IdOperador2.HasValue ? _trabajdores.Where(tra => tra.id == bob.IdOperador2.Value).First().Nombre : "",
                        Operador3 = bob.IdOperador3.HasValue ? _trabajdores.Where(tra => tra.id == bob.IdOperador3.Value).First().Nombre : ""
                    }));

                if (_idTurno < 4)
                    return _dtoBobinas.OrderBy(bob => bob.HoraDeRollo).ToList();
                else
                {
                    List<DTOBobinaUtilizadaDeMaquinaDePP> _bobinasUtilizadasT3 = new List<DTOBobinaUtilizadaDeMaquinaDePP>();
                    _bobinasUtilizadasT3.AddRange(_dtoBobinas.Where(bob => bob.HoraDeRollo.Contains("23:")).OrderBy(bob => bob.HoraDeRollo).ToList());
                    _bobinasUtilizadasT3.AddRange(_dtoBobinas.Where(bob => !bob.HoraDeRollo.Contains("23:")).OrderBy(bob => bob.HoraDeRollo).ToList());

                    return _bobinasUtilizadasT3;
                }
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOBobinaUtilizadaDeMaquinaDePP>();
            }
        }

        [OperationContract]
        public List<DTOParadaDeMaquinaDePP> ObtenerParadasDeMaquinaDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            List<DTOParadaDeMaquinaDePP> _dtoParadas = new List<DTOParadaDeMaquinaDePP>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                /*int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;*/
                List<proGrupoCausaParada> _grupos = MetodosGrupoCausaParada.ObtenerTodos(conZupla);
                List<proCausaParada> _causas = MetodosCausaParada.ObtenerTodos(conZupla);

                List<proProduccionParadaTemporal> _paradas = MetodosProduccionParadaTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 4, _idMaquina, _idTurno, conZupla);
                _paradas.ForEach(par =>
                    _dtoParadas.Add(new DTOParadaDeMaquinaDePP
                    {
                        Id = par.Id,
                        HoraDeParada = par.HoraParada.ToString(),
                        TiempoDeParada = par.TiempoParada.ToString(),
                        GrupoDeCausa = _grupos.Where(gru => gru.Id == _causas.Where(cau => cau.Id == par.IdCausaParada).First().IdGrupo).First().CodigoGrupoCausaParada,
                        Causa = _causas.Where(cau => cau.Id == par.IdCausaParada).First().CodigoCausaParada
                    }));

                return _dtoParadas.OrderBy(par => par.HoraDeParada).ToList();
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOParadaDeMaquinaDePP>();
            }
        }

        [OperationContract]
        public List<DTOParadaDeMaquinaDePP> ObtenerParadasDeMaquinaDeSupervisorDePP(string pFecha, string pCodigoDeTurno)
        {
            List<DTOParadaDeMaquinaDePP> _dtoParadas = new List<DTOParadaDeMaquinaDePP>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                List<proGrupoCausaParada> _grupos = MetodosGrupoCausaParada.ObtenerTodos(conZupla);
                List<proCausaParada> _causas = MetodosCausaParada.ObtenerTodos(conZupla);
                List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla)
                    .Where(maq => maq.IdPlanta == 4).ToList();

                List<proProduccionParadaTemporal> _paradas = MetodosProduccionParadaTemporal.BuscarPorFechaPlantaTurno(
                    _fecha, 4, _idTurno, conZupla);
                _paradas.ForEach(par =>
                    _dtoParadas.Add(new DTOParadaDeMaquinaDePP
                    {
                        CodigoDeMaquina = _maquinas.Where(maq => maq.Id == par.IdMaquina).First().Nombre,
                        HoraDeParada = par.HoraParada.ToString(),
                        TiempoDeParada = par.TiempoParada.ToString(),
                        GrupoDeCausa = _grupos.Where(gru => gru.Id == _causas.Where(cau => cau.Id == par.IdCausaParada).First().IdGrupo).First().CodigoGrupoCausaParada,
                        Causa = _causas.Where(cau => cau.Id == par.IdCausaParada).First().CodigoCausaParada
                    }));

                return _dtoParadas.OrderBy(par => par.CodigoDeMaquina).ThenBy(par => par.HoraDeParada).ToList();
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOParadaDeMaquinaDePP>();
            }
        }
        
        [OperationContract]
        public List<DTOControlDePesoDeSupervisorDePP> ObtenerCajasProducidasDeMaquinaDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            List<DTOControlDePesoDeSupervisorDePP> _controles = new List<DTOControlDePesoDeSupervisorDePP>();
            List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
            int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;

                List<proPesoPromTemporal> _pesos = MetodosPesoPromTemporal.BuscarPorFechaTurno(_fecha, _idTurno, conZupla);
                List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla)
                    .Where(maq => maq.IdPlanta.HasValue && maq.IdPlanta.Value == 4).ToList();

                //foreach (proPesoPromTemporal _peso in _pesos.Where(pes => _maquinas.Select(maq => maq.Id).Contains(pes.IdMaquina)))
                foreach (proPesoPromTemporal _peso in _pesos.Where(pes => pes.IdMaquina == _idMaquina))
                //foreach (proPesoPromTemporal _peso in _pesos)
                {
                    DTOControlDePesoDeSupervisorDePP _control = new DTOControlDePesoDeSupervisorDePP
                    {
                        Id = _peso.Id,
                        CodigoDeProducto = _productos.Where(pro => pro.Id == _peso.IdProducto).First().CodigoProducto,
                        TotalDeCajas = _peso.TotalCajas
                    };
                    _controles.Add(_control);
                    //break;
                }

                return _controles;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOControlDePesoDeSupervisorDePP>();
            }
        }

        [OperationContract]
        public bool BorrarCajasProducidasDeMaquinaDePP(string pId)
        {
            try
            {
                //string _idPesoProm = pId.Split('-').ElementAt(0);
                //string _idConteoDeVasos = pId.Split('-').ElementAt(1);
                proPesoPromTemporal _peso = MetodosPesoPromTemporal.Buscar(int.Parse(pId), conZupla);

                _peso.TotalCajas = (int?)null;
                return MetodosPesoPromTemporal.Actualizar(_peso, conZupla);
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarBobinaUtilizadaDeMaquinaDePP(string pId)
        {
            try
            {
                MetodosBobinaUtilizada.Borrar(int.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarParadaDeMaquinaDePP(string pId)
        {
            try
            {
                MetodosProduccionParadaTemporal.Borrar(int.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }
    }
}