using Datos;
using Datos.Inventario;
using Datos.Produccion;
using Datos.ProduccionTemporal;
using Datos.RRHH;
using Dominio.Inventario;
using Dominio.Produccion;
using Dominio.ProduccionTemporal;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using Transversal.DTOs.Operaciones;
using Transversal.DTOs.Operaciones.Polipropileno2.Termoformado;
using Transversal.Enums;
using Transversal.Utilidades;

namespace Servicios.Operaciones.Polipropileno2
{
    [ServiceContract]
    public partial class Termoformado
    {
        private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        [OperationContract]
        public bool ActualizarHoraDeArranqueDeOperadorDeLineaDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeOperador, string pNombreDeEmpacador1, string pNombreDeEmpacador2, string pNombreDeEmpacador3,
            string pHoraDeArranque, string pObservacion, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                int? _idEmpacador1 = pNombreDeEmpacador1 != "..." && pNombreDeEmpacador1 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador1).First().id : (int?)null;
                int? _idEmpacador2 = pNombreDeEmpacador2 != "..." && pNombreDeEmpacador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador2).First().id : (int?)null;
                int? _idEmpacador3 = pNombreDeEmpacador3 != "..." && pNombreDeEmpacador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador3).First().id : (int?)null;
                TimeSpan _horaDeArranque = TimeSpan.Parse(pHoraDeArranque);

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 5, _idMaquina, _idTurno, conZupla);
                if (_produccion == null)
                {
                    _produccion = new proProduccionTemporal
                    {
                        IdPlanta = 5,
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdOperador = _idOperador,
                        IdEmpacador1 = _idEmpacador1,
                        IdEmpacador2 = _idEmpacador2,
                        IdEmpacador3 = _idEmpacador3,
                        HoraArranque = _horaDeArranque,
                        Observacion = pObservacion,
                        Funparm = false,
                        Usuario = pUsuario
                    };
                    MetodosProduccionTemporal.Insertar(_produccion, conZupla);
                }
                else
                {
                    _produccion.IdOperador = _idOperador;
                    _produccion.HoraArranque = TimeSpan.Parse(pHoraDeArranque);
                    _produccion.Observacion = pObservacion;
                    _produccion.Usuario = pUsuario;

                    MetodosProduccionTemporal.Actualizar(_produccion, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarParametrosDeTermoformadoDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeOperador, string pNombreDeEmpacador1, string pNombreDeEmpacador2, string pNombreDeEmpacador3,
            string pCiclosDeProduccion, string pTiempoDeProduccion, string pCantidadDeVasos, string pVelocidadCiclosPorMinuto,
            string pPresionRedDeAire, string pPresionAireDeMoldeo, string pPresionPisadorPrincipal, string pPresionPisadorInicial,
            string pPresionCilindroFuelle, string pPresionRedDeAgua, string pPresionVacioRetencion, string pTemperaturaRedAgua,
            string pTemperaturaEntradaMolde, string pTemperaturaMoldeSuperiorSalida, string pTemperaturaMoldeInferiorSalida,
            string pTemperaturaFondo, string pTemperaturaRieles, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                int? _idEmpacador1 = pNombreDeEmpacador1 != "..." && pNombreDeEmpacador1 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador1).First().id : (int?)null;
                int? _idEmpacador2 = pNombreDeEmpacador2 != "..." && pNombreDeEmpacador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador2).First().id : (int?)null;
                int? _idEmpacador3 = pNombreDeEmpacador3 != "..." && pNombreDeEmpacador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador3).First().id : (int?)null;


                proParametroMaquina _parametros = MetodosParametroMaquina.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);

                if (_parametros == null)
                {
                    MetodosParametroMaquina.Insertar(new proParametroMaquina
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        CiclosPorMinuto = pVelocidadCiclosPorMinuto != "" ? decimal.Parse(pVelocidadCiclosPorMinuto.Replace('.', ',')) : (decimal?)null,
                        TiempoDeProduccion = pTiempoDeProduccion != "" ? decimal.Parse(pTiempoDeProduccion.Replace('.', ',')) : (decimal?)null,
                        CiclosDeProduccion = pCiclosDeProduccion != "" ? decimal.Parse(pCiclosDeProduccion.Replace('.', ',')) : (decimal?)null,
                        CantidadDeVasos = pCantidadDeVasos != "" ? decimal.Parse(pCantidadDeVasos.Replace('.', ',')) : (decimal?)null,
                        PresionRedDeAire = pPresionRedDeAire != "" ? decimal.Parse(pPresionRedDeAire.Replace('.', ',')) : (decimal?)null,
                        PresionAireDeMoldeo = pPresionAireDeMoldeo != "" ? decimal.Parse(pPresionAireDeMoldeo.Replace('.', ',')) : (decimal?)null,
                        PresionPisadorPrincipal = pPresionPisadorPrincipal != "" ? decimal.Parse(pPresionPisadorPrincipal.Replace('.', ',')) : (decimal?)null,
                        PresionPisadorInicial = pPresionPisadorInicial != "" ? decimal.Parse(pPresionPisadorInicial.Replace('.', ',')) : (decimal?)null,
                        PresionCilindroFuelle = pPresionCilindroFuelle != "" ? decimal.Parse(pPresionCilindroFuelle.Replace('.', ',')) : (decimal?)null,
                        PresionRedDeAgua = pPresionRedDeAgua != "" ? decimal.Parse(pPresionRedDeAgua.Replace('.', ',')) : (decimal?)null,
                        PresionDeVacio = pPresionVacioRetencion != "" ? decimal.Parse(pPresionVacioRetencion.Replace('.', ',')) : (decimal?)null,
                        TemperaturaRedAgua = pTemperaturaRedAgua != "" ? decimal.Parse(pTemperaturaRedAgua.Replace('.', ',')) : (decimal?)null,
                        TemperaturaEntradaMolde = pTemperaturaEntradaMolde != "" ? decimal.Parse(pTemperaturaEntradaMolde.Replace('.', ',')) : (decimal?)null,
                        TemperaturaMoldeSuperiorSalida = pTemperaturaMoldeSuperiorSalida != "" ? decimal.Parse(pTemperaturaMoldeSuperiorSalida.Replace('.', ',')) : (decimal?)null,
                        TemperaturaMoldeInferiorSalida = pTemperaturaMoldeInferiorSalida != "" ? decimal.Parse(pTemperaturaMoldeInferiorSalida.Replace('.', ',')) : (decimal?)null,
                        TemperaturaFondo = pTemperaturaFondo != "" ? decimal.Parse(pTemperaturaFondo.Replace('.', ',')) : (decimal?)null,
                        TemperaturaRieles = pTemperaturaRieles != "" ? decimal.Parse(pTemperaturaRieles.Replace('.', ',')) : (decimal?)null,
                        Usuario = pUsuario
                    }, conZupla);
                }
                else
                {
                    _parametros.CiclosPorMinuto = pVelocidadCiclosPorMinuto != "" ? decimal.Parse(pVelocidadCiclosPorMinuto.IndexOf('.') > 0 ? pVelocidadCiclosPorMinuto.Replace('.', ',') : pVelocidadCiclosPorMinuto) : (decimal?)null;
                    _parametros.TiempoDeProduccion = pTiempoDeProduccion != "" ? decimal.Parse(pTiempoDeProduccion.Replace('.', ',')) : (decimal?)null;
                    _parametros.CiclosDeProduccion = pCiclosDeProduccion != "" ? decimal.Parse(pCiclosDeProduccion.Replace('.', ',')) : (decimal?)null;
                    _parametros.CantidadDeVasos = pCantidadDeVasos != "" ? decimal.Parse(pCantidadDeVasos.Replace('.', ',')) : (decimal?)null;
                    _parametros.PresionRedDeAire = pPresionRedDeAire != "" ? decimal.Parse(pPresionRedDeAire.Replace('.', ',')) : (decimal?)null;
                    _parametros.PresionAireDeMoldeo = pPresionAireDeMoldeo != "" ? decimal.Parse(pPresionAireDeMoldeo.Replace('.', ',')) : (decimal?)null;
                    _parametros.PresionPisadorPrincipal = pPresionPisadorPrincipal != "" ? decimal.Parse(pPresionPisadorPrincipal.Replace('.', ',')) : (decimal?)null;
                    _parametros.PresionPisadorInicial = pPresionPisadorInicial != "" ? decimal.Parse(pPresionPisadorInicial.Replace('.', ',')) : (decimal?)null;
                    _parametros.PresionCilindroFuelle = pPresionCilindroFuelle != "" ? decimal.Parse(pPresionCilindroFuelle.Replace('.', ',')) : (decimal?)null;
                    _parametros.PresionRedDeAgua = pPresionRedDeAgua != "" ? decimal.Parse(pPresionRedDeAgua.Replace('.', ',')) : (decimal?)null;
                    _parametros.PresionDeVacio = pPresionVacioRetencion != "" ? decimal.Parse(pPresionVacioRetencion.Replace('.', ',')) : (decimal?)null;
                    _parametros.TemperaturaRedAgua = pTemperaturaRedAgua != "" ? decimal.Parse(pTemperaturaRedAgua.Replace('.', ',')) : (decimal?)null;
                    _parametros.TemperaturaEntradaMolde = pTemperaturaEntradaMolde != "" ? decimal.Parse(pTemperaturaEntradaMolde.Replace('.', ',')) : (decimal?)null;
                    _parametros.TemperaturaMoldeSuperiorSalida = pTemperaturaMoldeSuperiorSalida != "" ? decimal.Parse(pTemperaturaMoldeSuperiorSalida.Replace('.', ',')) : (decimal?)null;
                    _parametros.TemperaturaMoldeInferiorSalida = pTemperaturaMoldeInferiorSalida != "" ? decimal.Parse(pTemperaturaMoldeInferiorSalida.Replace('.', ',')) : (decimal?)null;
                    _parametros.TemperaturaFondo = pTemperaturaFondo != "" ? decimal.Parse(pTemperaturaFondo.Replace('.', ',')) : (decimal?)null;
                    _parametros.TemperaturaRieles = pTemperaturaRieles != "" ? decimal.Parse(pTemperaturaRieles.Replace('.', ',')) : (decimal?)null;
                    _parametros.Usuario = pUsuario;

                    MetodosParametroMaquina.Actualizar(_parametros, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarMateriaPrimaDeOperadorDeLineaDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador,
            string pNombreDeEmpacador1, string pNombreDeEmpacador2, string pNombreDeEmpacador3,
            string pCodigoDeTipoDeMateriaPrima, string pLoteDeTipoDeMateriaPrima, string pId,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                int? _idEmpacador1 = pNombreDeEmpacador1 != "..." && pNombreDeEmpacador1 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador1).First().id : (int?)null;
                int? _idEmpacador2 = pNombreDeEmpacador2 != "..." && pNombreDeEmpacador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador2).First().id : (int?)null;
                int? _idEmpacador3 = pNombreDeEmpacador3 != "..." && pNombreDeEmpacador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador3).First().id : (int?)null;
                int _idTipoMateriaPrima = MetodosTipoMateriaPrima.BuscarPorCodigo(pCodigoDeTipoDeMateriaPrima, conZupla).Id;
                invLote _lote = MetodosLote.BuscarPorNumero(pLoteDeTipoDeMateriaPrima, conZupla);

                List<proLoteMateriaPrima> _lotesMP = MetodosLoteMateriaPrima.BuscarPorFechaTurnoMaquinaOperador(_fecha, _idTurno, _idMaquina, _idOperador, conZupla);
                //if (_lotesMP.Count == 0 || !_lotesMP.Any(lot => lot.IdTipoMateriaPrima == _idTipoMateriaPrima))
                //{

                if (_lote == null)
                {
                    MetodosLote.Insertar(new invLote
                    {
                        NumeroLote = pLoteDeTipoDeMateriaPrima,
                        Usuario = "planta"
                    }, conZupla);

                    _lote = MetodosLote.BuscarPorNumero(pLoteDeTipoDeMateriaPrima, conZupla);
                }

                if (pId == "")
                {
                    proLoteMateriaPrima _loteMP = new proLoteMateriaPrima
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdOperador = _idOperador,
                        IdTipoMateriaPrima = _idTipoMateriaPrima,
                        IdMaquina = _idMaquina,
                        IdLote = _lote.Id
                    };
                    MetodosLoteMateriaPrima.Insertar(_loteMP, conZupla);
                }
                else
                {
                    proLoteMateriaPrima _loteMP = _lotesMP.Where(lot => lot.IdTipoMateriaPrima == _idTipoMateriaPrima).First();
                    _loteMP.IdLote = _lote.Id;

                    MetodosLoteMateriaPrima.Actualizar(_loteMP, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarParadasDeOperadorDeLineaDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeOperador, string pNombreDeEmpacador1, string pNombreDeEmpacador2, string pNombreDeEmpacador3,
            string pHoraDeParada, string pTiempoDeParada, string pGrupoDeCausa, string pCausa, string pId,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                int? _idEmpacador1 = pNombreDeEmpacador1 != "..." && pNombreDeEmpacador1 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador1).First().id : (int?)null;
                int? _idEmpacador2 = pNombreDeEmpacador2 != "..." && pNombreDeEmpacador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador2).First().id : (int?)null;
                int? _idEmpacador3 = pNombreDeEmpacador3 != "..." && pNombreDeEmpacador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador3).First().id : (int?)null;
                int _idCausaDeParada = MetodosCausaParada.BuscarPorCodigo(pCausa, conZupla).Id;
                int _tiempoDeParada = int.Parse(pTiempoDeParada);
                TimeSpan _horaDeParada = TimeSpan.Parse(pHoraDeParada);
                TimeSpan _horaDeArranque = _horaDeParada.Add(new TimeSpan(
                    int.Parse(Math.Truncate((decimal)_tiempoDeParada / (decimal)60).ToString()),
                    int.Parse(Math.Round((((decimal)_tiempoDeParada / (decimal)60) - Math.Truncate((decimal)_tiempoDeParada / (decimal)60)) * (decimal)60, 0).ToString()),
                    0));

                List<proProduccionParadaTemporal> _paradas = MetodosProduccionParadaTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 5, _idMaquina, _idTurno, conZupla);

                if (_paradas.Count == 0 || !_paradas.Any(par => par.HoraParada == _horaDeParada))
                {
                    MetodosProduccionParadaTemporal.Insertar(new proProduccionParadaTemporal
                    {
                        IdPlanta = 5,
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdCausaParada = _idCausaDeParada,
                        IdOperador = _idOperador,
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
                    _parada.IdOperador = _idOperador;
                    _parada.TiempoParada = _tiempoDeParada;
                    _parada.HoraArranque = _horaDeArranque;
                    _parada.Usuario = pUsuario;

                    MetodosProduccionParadaTemporal.Actualizar(_parada, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarProduccionDeIngenieroDeOperacionesDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeSupervisor,
            string pCodigoDeProducto, string pCantidadDeCajas, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeSupervisor).First().id;
                int _idProducto = MetodosProducto.BuscarPorCodigo(pCodigoDeProducto, conZupla).Id;

                proProduccionPorLineaPP2 _produccion = MetodosProduccionPorLineaPP2.BuscarPorFechaTurnoMaquinaProducto(
                    _fecha, _idTurno, _idMaquina, _idProducto, conZupla);

                if (_produccion == null)
                {
                    _produccion = new proProduccionPorLineaPP2
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdProducto = _idProducto,
                        IdSupervisor = _idOperador,
                        CantidadDeCajas = int.Parse(pCantidadDeCajas)
                    };
                    MetodosProduccionPorLineaPP2.Insertar(_produccion, conZupla);
                }
                else
                {
                    _produccion.IdSupervisor = _idOperador;
                    _produccion.CantidadDeCajas = int.Parse(pCantidadDeCajas);

                    MetodosProduccionPorLineaPP2.Actualizar(_produccion, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarAusenciaDeIngenieroDeOperacionesDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeSupervisor,
            string pNombreDeEmpleado, string pTipoDeAusencia, string pId, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idSupervisor = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeSupervisor).First().id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodos(conZupla).First(tra => tra.Nombre == pNombreDeEmpleado).id;
                int _idTipoDeAusencia = MetodosTipoAusencia.ObtenerTodos(conZupla).First(tip => tip.CodigoTipoAusencia == pTipoDeAusencia).Id;

                List<rrhhAusencia> _ausencias = MetodosAusencia.BuscarPorFechaPlanta(
                    _fecha, 5, conZupla);

                if (pId != "" && pId != "0")
                {
                    rrhhAusencia _ausencia = MetodosAusencia.Buscar(int.Parse(pId), conZupla);
                    _ausencia.IdTrabajador = _idTrabajador;
                    _ausencia.IdTipoAusencia = _idTipoDeAusencia;
                    _ausencia.Usuario = "usuarioPP2";

                    MetodosAusencia.Actualizar(_ausencia, conZupla);
                }
                else
                {
                    rrhhAusencia _ausencia = new rrhhAusencia
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdTrabajador = _idTrabajador,
                        IdTipoAusencia = _idTipoDeAusencia,
                        IdPlanta = 5,
                        Usuario = "usuarioPP2"
                    };
                    MetodosAusencia.Insertar(_ausencia, conZupla);
                }
                //if (!_ausencias.Any(aus => aus.IdTurno == _idTurno && aus.IdTrabajador == _idTrabajador))
                //{
                //    rrhhAusencia _ausencia = new rrhhAusencia
                //    {
                //        Fecha = _fecha,
                //        IdTurno = _idTurno,
                //        IdTrabajador = _idTrabajador,
                //        IdTipoAusencia = _idTipoDeAusencia,
                //        IdPlanta = 5,
                //        Usuario = "usuarioPP2"
                //    };
                //    MetodosAusencia.Insertar(_ausencia, conZupla);
                //}
                //else
                //{

                //}

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarControlDePesoDeIngenieroDeOperacionesDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeSupervisor,
            string pPesaje, string pCodigoDeProducto, string pHoraDeMuestra, string pVasosPorEstuche, string pPesoDeEstuche, string pPesoDeCaja, string pId,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idProducto = MetodosProducto.BuscarPorCodigo(pCodigoDeProducto, conZupla).Id;
                int _idSupervisor = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeSupervisor).First().id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;

                List<proPesoPromEstucheTemporal> _pesos = MetodosPesoPromEstucheTemporal.BuscarPorFechaTurnoMaquina(
                    _fecha, _idTurno, _idMaquina, conZupla);

                if (!_pesos.Any(pes => pes.Id.ToString() == pId))
                {
                    MetodosPesoPromEstucheTemporal.Insertar(new proPesoPromEstucheTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,

                        IdMaquina = _idMaquina,
                        CodigoDeProducto = pCodigoDeProducto,
                        Peso1 = int.Parse(pPesaje) == 1 ? decimal.Parse(pPesoDeCaja.Replace('.', ',')) : (decimal?)null,
                        Peso2 = int.Parse(pPesaje) == 2 ? decimal.Parse(pPesoDeCaja.Replace('.', ',')) : (decimal?)null,
                        Peso3 = int.Parse(pPesaje) == 3 ? decimal.Parse(pPesoDeCaja.Replace('.', ',')) : (decimal?)null,
                        Peso4 = int.Parse(pPesaje) == 4 ? decimal.Parse(pPesoDeCaja.Replace('.', ',')) : (decimal?)null,
                        HoraDeMuestra1 = int.Parse(pPesaje) == 1 ? TimeSpan.Parse(pHoraDeMuestra) : (TimeSpan?)null,
                        HoraDeMuestra2 = int.Parse(pPesaje) == 2 ? TimeSpan.Parse(pHoraDeMuestra) : (TimeSpan?)null,
                        HoraDeMuestra3 = int.Parse(pPesaje) == 3 ? TimeSpan.Parse(pHoraDeMuestra) : (TimeSpan?)null,
                        HoraDeMuestra4 = int.Parse(pPesaje) == 4 ? TimeSpan.Parse(pHoraDeMuestra) : (TimeSpan?)null,
                        PesoEstuche1 = int.Parse(pPesaje) == 1 ? decimal.Parse(pPesoDeEstuche.Replace('.', ',')) : (decimal?)null,
                        PesoEstuche2 = int.Parse(pPesaje) == 2 ? decimal.Parse(pPesoDeEstuche.Replace('.', ',')) : (decimal?)null,
                        PesoEstuche3 = int.Parse(pPesaje) == 3 ? decimal.Parse(pPesoDeEstuche.Replace('.', ',')) : (decimal?)null,
                        PesoEstuche4 = int.Parse(pPesaje) == 4 ? decimal.Parse(pPesoDeEstuche.Replace('.', ',')) : (decimal?)null,
                        VasosPorEstuche = int.Parse(pVasosPorEstuche),
                        IdSupervisor = _idSupervisor,
                        Usuario = pUsuario
                    }, conZupla);
                }
                else
                {
                    proPesoPromEstucheTemporal _pesoPromTemporal = _pesos.First(pes => pes.Id.ToString() == pId);

                    _pesoPromTemporal.CodigoDeProducto = pCodigoDeProducto;
                    switch (int.Parse(pPesaje))
                    {
                        case 1:
                            _pesoPromTemporal.Peso1 = decimal.Parse(pPesoDeCaja.Replace('.', ','));
                            _pesoPromTemporal.HoraDeMuestra1 = TimeSpan.Parse(pHoraDeMuestra);
                            _pesoPromTemporal.PesoEstuche1 = decimal.Parse(pPesoDeEstuche.Replace('.', ','));
                            break;
                        case 2:
                            _pesoPromTemporal.Peso2 = decimal.Parse(pPesoDeCaja.Replace('.', ','));
                            _pesoPromTemporal.HoraDeMuestra2 = TimeSpan.Parse(pHoraDeMuestra);
                            _pesoPromTemporal.PesoEstuche2 = decimal.Parse(pPesoDeEstuche.Replace('.', ','));
                            break;
                        case 3:
                            _pesoPromTemporal.Peso3 = decimal.Parse(pPesoDeCaja.Replace('.', ','));
                            _pesoPromTemporal.HoraDeMuestra3 = TimeSpan.Parse(pHoraDeMuestra);
                            _pesoPromTemporal.PesoEstuche3 = decimal.Parse(pPesoDeEstuche.Replace('.', ','));
                            break;
                        case 4:
                            _pesoPromTemporal.Peso4 = decimal.Parse(pPesoDeCaja.Replace('.', ','));
                            _pesoPromTemporal.HoraDeMuestra4 = TimeSpan.Parse(pHoraDeMuestra);
                            _pesoPromTemporal.PesoEstuche4 = decimal.Parse(pPesoDeEstuche.Replace('.', ','));
                            break;
                    }

                    _pesoPromTemporal.VasosPorEstuche = int.Parse(pVasosPorEstuche);
                    _pesoPromTemporal.IdSupervisor = _idSupervisor;
                    _pesoPromTemporal.Usuario = pUsuario;

                    MetodosPesoPromEstucheTemporal.Actualizar(_pesoPromTemporal, conZupla);
                }
                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarMateriaPrimaDeIngenieroDeOperacionesDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeSupervisor,
            string pCodigoDeTipoDeMateriaPrima, string pNumeroDeEstibas, string pCubigBag, string pSacos, string pCantidad, string pLoteDeMateriaPrima, string pId,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeSupervisor).First().id;
                int _idTipoMateriaPrima = MetodosTipoMateriaPrima.BuscarPorCodigo(pCodigoDeTipoDeMateriaPrima, conZupla).Id;
                invLote _lote = MetodosLote.BuscarPorNumero(pLoteDeMateriaPrima, conZupla);

                List<invRequisicionMateriaPrimaDetalleTemporal> _requisicionDetalles = MetodosRequisicionMateriaPrimaDetalleTemporal.BuscarPorFechaTurnoMaquina(
                    _fecha, _idTurno, _idMaquina, conZupla);
                if (_requisicionDetalles.Any(req => req.Id.ToString() == pId))
                {
                    invRequisicionMateriaPrimaDetalleTemporal _detalle = _requisicionDetalles.First(req => req.Id.ToString() == pId);
                    _detalle.IdSupervisor = _idOperador; ;
                    _detalle.CodigoDeMateriaPrima = pCodigoDeTipoDeMateriaPrima;
                    _detalle.NumeroDeEstibas = pNumeroDeEstibas != "" ? decimal.Parse(pNumeroDeEstibas) : (decimal?)null;
                    _detalle.Cubigbag = pCubigBag != "" ? decimal.Parse(pCubigBag) : (decimal?)null;
                    _detalle.Sacos = pSacos != "" ? decimal.Parse(pSacos) : (decimal?)null;
                    _detalle.Cantidad = decimal.Parse(pCantidad);
                    _detalle.NumeroDeLote = pLoteDeMateriaPrima;
                    _detalle.Usuario = pUsuario;

                    MetodosRequisicionMateriaPrimaDetalleTemporal.Actualizar(_detalle, conZupla, false);
                }
                else
                {
                    invRequisicionMateriaPrimaDetalleTemporal _detalle = new invRequisicionMateriaPrimaDetalleTemporal();
                    _detalle.Fecha = _fecha;
                    _detalle.IdTurno = _idTurno;
                    _detalle.IdMaquina = _idMaquina;
                    _detalle.IdOperador = _idOperador;
                    _detalle.IdSupervisor = _idOperador;
                    _detalle.CodigoDeMateriaPrima = pCodigoDeTipoDeMateriaPrima;
                    _detalle.NumeroDeEstibas = pNumeroDeEstibas != "" ? decimal.Parse(pNumeroDeEstibas) : (decimal?)null;
                    _detalle.Cubigbag = pCubigBag != "" ? decimal.Parse(pCubigBag) : (decimal?)null;
                    _detalle.Sacos = pSacos != "" ? decimal.Parse(pSacos) : (decimal?)null;
                    _detalle.Cantidad = decimal.Parse(pCantidad);
                    _detalle.NumeroDeLote = pLoteDeMateriaPrima;
                    _detalle.Usuario = pUsuario;

                    MetodosRequisicionMateriaPrimaDetalleTemporal.Insertar(_detalle, conZupla, false);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarProductoDeOperadorDeLineaDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeOperador, string pNombreDeEmpacador1, string pNombreDeEmpacador2, string pNombreDeEmpacador3,
            string pProducto, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                int? _idEmpacador1 = pNombreDeEmpacador1 != "..." && pNombreDeEmpacador1 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador1).First().id : (int?)null;
                int? _idEmpacador2 = pNombreDeEmpacador2 != "..." && pNombreDeEmpacador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador2).First().id : (int?)null;
                int? _idEmpacador3 = pNombreDeEmpacador3 != "..." && pNombreDeEmpacador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador3).First().id : (int?)null;
                proProducto _producto = MetodosProducto.BuscarPorCodigo(pProducto, conZupla);

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 5, _idMaquina, _idTurno, conZupla);
                if (_produccion == null)
                {
                    _produccion = new proProduccionTemporal
                    {
                        IdPlanta = 5,
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdOperador = _idOperador,
                        IdEmpacador1 = _idEmpacador1,
                        IdEmpacador2 = _idEmpacador2,
                        IdEmpacador3 = _idEmpacador3,
                        IdProducto = _producto.Id,
                        Funparm = false,
                        Usuario = pUsuario
                    };
                    MetodosProduccionTemporal.Insertar(_produccion, conZupla);
                }
                else
                {
                    _produccion.IdProducto = _producto.Id;
                    _produccion.Usuario = pUsuario;

                    MetodosProduccionTemporal.Actualizar(_produccion, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarAyudanteDeLineaDeOperadorDeLineaDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeOperador, string pNombreDeEmpacador1, string pNombreDeEmpacador2, string pNombreDeEmpacador3,
            string pNombre, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                int? _idEmpacador1 = pNombreDeEmpacador1 != "..." && pNombreDeEmpacador1 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador1).First().id : (int?)null;
                int? _idEmpacador2 = pNombreDeEmpacador2 != "..." && pNombreDeEmpacador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador2).First().id : (int?)null;
                int? _idEmpacador3 = pNombreDeEmpacador3 != "..." && pNombreDeEmpacador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador3).First().id : (int?)null;

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 5, _idMaquina, _idTurno, conZupla);
                if (_produccion != null)
                {
                    proAyudanteDeLinea _ayudante = new proAyudanteDeLinea
                    {
                        IdProduciconTemporal = _produccion.Id,
                        Empacador = pNombre
                    };
                    MetodosAyudanteDeLinea.Insertar(_ayudante, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarTotalKgProcesadosDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeOperador, string pNombreDeEmpacador1, string pNombreDeEmpacador2, string pNombreDeEmpacador3,
            string pTotalKgMolidos, string pTotalKgVirgenF409, string pTotalKgVirgenF407, string pTotalKgColorante, string pTotalKgProcesados,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                int? _idEmpacador1 = pNombreDeEmpacador1 != "..." && pNombreDeEmpacador1 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador1).First().id : (int?)null;
                int? _idEmpacador2 = pNombreDeEmpacador2 != "..." && pNombreDeEmpacador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador2).First().id : (int?)null;
                int? _idEmpacador3 = pNombreDeEmpacador3 != "..." && pNombreDeEmpacador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpacador3).First().id : (int?)null;

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 5, _idMaquina, _idTurno, conZupla);
                if (_produccion != null)
                {
                    _produccion.TotalKgMolidos = pTotalKgMolidos != "" ? decimal.Parse(pTotalKgMolidos.Replace('.', ',')) : (decimal?)null;
                    _produccion.TotalKgVirgenF409 = pTotalKgVirgenF409 != "" ? decimal.Parse(pTotalKgVirgenF409.Replace('.', ',')) : (decimal?)null;
                    _produccion.TotalKgVirgenF407 = pTotalKgVirgenF407 != "" ? decimal.Parse(pTotalKgVirgenF407.Replace('.', ',')) : (decimal?)null;
                    _produccion.TotalKgColorante = pTotalKgColorante != "" ? decimal.Parse(pTotalKgColorante.Replace('.', ',')) : (decimal?)null;
                    _produccion.TotalKgProcesados = pTotalKgProcesados != "" ? decimal.Parse(pTotalKgProcesados.Replace('.', ',')) : (decimal?)null;

                    MetodosProduccionTemporal.Actualizar(_produccion, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarDesperdicioDeIngenieroDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina,
            string pNombreDeSupervisor,
            string pDesperdicioKgDeMateriaPrimaLamina, string pDesperdicioKgDeMateriaPrimaVasos, string pDesperdicioKgDeMateriaPrimaTorta, string pDesperdicioKgDeEmpaqueBobina,
            string pDesperdicioKgDeEmpaqueMalo, string pDesperdicioCartonesManejoInterno, string pInsumosNoConformeCartonesDespegado, string pInsumosNoConformeCartonesDecolorado,
            string pInsumosNoConformeCartonesNumeroDeLote, string pInsumosNoConformeBobinaCantidad, string pInsumosNoConformeBobinaPeso, string pInsumosNoConformeBobinaNumeroDeLote,
            string pInsumosNoConformeBobinaOtraBobina,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idSupervisor = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeSupervisor).First().id;

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 5, _idMaquina, _idTurno, conZupla);
                if (_produccion != null)
                {
                    _produccion.DesperdicioKgDeMateriaPrimaLamina = pDesperdicioKgDeMateriaPrimaLamina != "" ? decimal.Parse(pDesperdicioKgDeMateriaPrimaLamina.Replace('.', ',')) : (decimal?)null;
                    _produccion.DesperdicioKgDeMateriaPrimaVasos = pDesperdicioKgDeMateriaPrimaVasos != "" ? decimal.Parse(pDesperdicioKgDeMateriaPrimaVasos.Replace('.', ',')) : (decimal?)null;
                    _produccion.DesperdicioKgDeMateriaPrimaTorta = pDesperdicioKgDeMateriaPrimaTorta != "" ? decimal.Parse(pDesperdicioKgDeMateriaPrimaTorta.Replace('.', ',')) : (decimal?)null;
                    _produccion.DesperdicioKgDeEmpaqueBobina = pDesperdicioKgDeEmpaqueBobina != "" ? decimal.Parse(pDesperdicioKgDeEmpaqueBobina.Replace('.', ',')) : (decimal?)null;
                    _produccion.DesperdicioKgDeEmpaqueMalo = pDesperdicioKgDeEmpaqueMalo != "" ? decimal.Parse(pDesperdicioKgDeEmpaqueMalo.Replace('.', ',')) : (decimal?)null;
                    _produccion.DesperdicioCartonesManejoInterno = pDesperdicioCartonesManejoInterno != "" ? decimal.Parse(pDesperdicioCartonesManejoInterno.Replace('.', ',')) : (decimal?)null;
                    _produccion.InsumosNoConformeCartonesDespegado = pInsumosNoConformeCartonesDespegado != "" ? decimal.Parse(pInsumosNoConformeCartonesDespegado.Replace('.', ',')) : (decimal?)null;
                    _produccion.InsumosNoConformeCartonesDecolorado = pInsumosNoConformeCartonesDecolorado != "" ? decimal.Parse(pInsumosNoConformeCartonesDecolorado.Replace('.', ',')) : (decimal?)null;
                    _produccion.InsumosNoConformeCartonesNumeroDeLote = pInsumosNoConformeCartonesNumeroDeLote != "" ? decimal.Parse(pInsumosNoConformeCartonesNumeroDeLote.Replace('.', ',')) : (decimal?)null;
                    _produccion.InsumosNoConformeBobinaCantidad = pInsumosNoConformeBobinaCantidad != "" ? decimal.Parse(pInsumosNoConformeBobinaCantidad.Replace('.', ',')) : (decimal?)null;
                    _produccion.InsumosNoConformeBobinaPeso = pInsumosNoConformeBobinaPeso != "" ? decimal.Parse(pInsumosNoConformeBobinaPeso.Replace('.', ',')) : (decimal?)null;
                    _produccion.InsumosNoConformeBobinaNumeroDeLote = pInsumosNoConformeBobinaNumeroDeLote != "" ? decimal.Parse(pInsumosNoConformeBobinaNumeroDeLote.Replace('.', ',')) : (decimal?)null;
                    _produccion.InsumosNoConformeBobinaOtraBobina = pInsumosNoConformeBobinaOtraBobina == "1";

                    MetodosProduccionTemporal.Actualizar(_produccion, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarMateriaPrimaDeOperadorDeLineaDePP2(string pId)
        {
            bool result;
            try
            {
                MetodosLoteMateriaPrima.Borrar(int.Parse(pId), conZupla);
                result = true;
            }
            catch (Exception ex)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2", "Termoformado.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                result = false;
            }
            return result;
        }

        [OperationContract]
        public bool BorrarMateriaPrimaDeIngenieroDeOperacionesDePP2(string pId)
        {
            bool result;
            try
            {
                MetodosRequisicionMateriaPrimaDetalleTemporal.Borrar(int.Parse(pId), conZupla);
                result = true;
            }
            catch (Exception ex)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2", "Termoformado.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                result = false;
            }
            return result;
        }

        [OperationContract]
        public bool BorrarParadaDeOperadorDeLineaDePP2(string pId)
        {
            try
            {
                MetodosProduccionParadaTemporal.Borrar(int.Parse(pId), conZupla);
                return true;
            }
            catch (Exception ex)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2", "Termoformado.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                return false;
            }
        }

        [OperationContract]
        public bool BorrarPesoDeIngenieroDeOperacionesDePP2(string pId)
        {
            bool result;
            try
            {
                int pId2 = int.Parse(pId.Split(new char[]
                {
                    '-'
                }).ElementAt(0));
                int pPesaje = int.Parse(pId.Split(new char[]
                {
                    '-'
                }).ElementAt(1));
                MetodosPesoPromTemporal.BorrarPesaje(pId2, pPesaje, conZupla);
                result = true;
            }
            catch (Exception ex)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2", "Termoformado.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                result = false;
            }
            return result;
        }

        [OperationContract]
        public bool BorrarProduccionDeIngenieroDeOperacionesDePP2(string pId)
        {
            try
            {
                return MetodosProduccionPorLineaPP2.Borrar(int.Parse(pId), conZupla);
            }
            catch (Exception ex)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2", "Termoformado.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                return false;
            }
        }

        [OperationContract]
        public bool BorrarAyudanteDeLineaDeOperadorDeLineaDePP2(string pId)
        {
            try
            {
                MetodosAyudanteDeLinea.Borrar(int.Parse(pId), conZupla);
                return true;
            }
            catch (Exception ex)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2", "Termoformado.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                return false;
            }
        }

        [OperationContract]
        public DTOHoraDeArranqueParametrosDeOperadorDeLineaDePP2 ObtenerHoraDeArranqueParametrosDeOperadorDeLineaDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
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
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 5, _idMaquina, _idTurno, conZupla);
                if (_produccion != null)
                {
                    DTOHoraDeArranqueParametrosDeOperadorDeLineaDePP2 _dto = new DTOHoraDeArranqueParametrosDeOperadorDeLineaDePP2();
                    _dto.HoraDeArranque = _produccion.HoraArranque.HasValue ? _produccion.HoraArranque.Value.ToString("hh") + ":" + _produccion.HoraArranque.Value.ToString("mm") : "";
                    _dto.Observacion = _produccion.Observacion;
                    _dto.Producto = _produccion.IdProducto.HasValue ? _productos.First(pro => pro.Id == _produccion.IdProducto.Value).CodigoProducto : "";
                    _dto.Operador = _trabajdores.First(tra => tra.id == _produccion.IdOperador.Value).Nombre;

                    proParametroMaquina _parametros = MetodosParametroMaquina.BuscarPorFechaMaquinaTurno(
                        _fecha, _idMaquina, _idTurno, conZupla);
                    if (_parametros != null)
                    {
                        _dto.Proporción = _parametros.Proporcion;
                        _dto.VelocidadDeMotorPrincipal = _parametros.VelocidadDeMotorPrincipal;
                        _dto.VelicidadDeBombaDeEngranaje = _parametros.VelicidadDeBombaDeEngranaje;
                        _dto.Entrada01 = _parametros.Entrada01;
                        _dto.Tornillo1x = _parametros.Tornillo1x;
                        _dto.Filtro2x = _parametros.Filtro2x;
                        _dto.Bomba3x = _parametros.Bomba3x;
                        _dto.Cabezal4x = _parametros.Cabezal4x;
                        _dto.Rodillo1Temperatura = _parametros.Rodillo1Temperatura;
                        _dto.Rodillo2Temperatura = _parametros.Rodillo2Temperatura;
                        _dto.Rodillo3Temperatura = _parametros.Rodillo3Temperatura;
                        _dto.Rodillo1Velocidad = _parametros.Rodillo1Velocidad;
                        _dto.Rodillo2Velocidad = _parametros.Rodillo2Velocidad;
                        _dto.Rodillo3Velocidad = _parametros.Rodillo3Velocidad;
                        _dto.RodilloDeArrastre = _parametros.RodilloDeArrastre;
                        _dto.IzqRodillo12Der = _parametros.IzqRodillo12Der;
                        _dto.IzqRodillo23Der = _parametros.IzqRodillo23Der;
                        _dto.CiclosDeProduccion = _parametros.CiclosDeProduccion.ToString();
                        _dto.TiempoDeProduccion = _parametros.TiempoDeProduccion.ToString();
                        _dto.CantidadDeVasos = _parametros.CantidadDeVasos.ToString();
                        _dto.VelocidadCiclosPorMinuto = _parametros.CiclosPorMinuto.ToString();
                        _dto.PresionRedDeAire = _parametros.PresionRedDeAire.ToString();
                        _dto.PresionAireDeMoldeo = _parametros.PresionAireDeMoldeo.ToString();
                        _dto.PresionPisadorPrincipal = _parametros.PresionPisadorPrincipal.ToString();
                        _dto.PresionPisadorInicial = _parametros.PresionPisadorInicial.ToString();
                        _dto.PresionCilindroFuelle = _parametros.PresionCilindroFuelle.ToString();
                        _dto.PresionRedDeAgua = _parametros.PresionRedDeAgua.ToString();
                        _dto.PresionVacioRetencion = _parametros.PresionDeVacio.ToString();
                        _dto.TemperaturaRedAgua = _parametros.TemperaturaRedAgua.ToString();
                        _dto.TemperaturaEntradaMolde = _parametros.TemperaturaEntradaMolde.ToString();
                        _dto.TemperaturaMoldeSuperiorSalida = _parametros.TemperaturaMoldeSuperiorSalida.ToString();
                        _dto.TemperaturaMoldeInferiorSalida = _parametros.TemperaturaMoldeInferiorSalida.ToString();
                        _dto.TemperaturaFondo = _parametros.TemperaturaFondo.ToString();
                        _dto.TemperaturaRieles = _parametros.TemperaturaRieles.ToString();
                    }
                    return _dto;
                }
                return new DTOHoraDeArranqueParametrosDeOperadorDeLineaDePP2();
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new DTOHoraDeArranqueParametrosDeOperadorDeLineaDePP2();
            }
        }

        [OperationContract]
        public List<DTOAyudanteDeLineaDeOperadorDeLineaDePP2> ObtenerAyudanteDeLineaDeOperadorDeLineaDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                List<rrhhTrabajador> _trabajdores = MetodosTrabajador.ObtenerTodos(conZupla);

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 5, _idMaquina, _idTurno, conZupla);

                List<DTOAyudanteDeLineaDeOperadorDeLineaDePP2> _dtos = new List<DTOAyudanteDeLineaDeOperadorDeLineaDePP2>();

                if (_produccion != null)
                {
                    List<proAyudanteDeLinea> _ayudantes = MetodosAyudanteDeLinea.BuscarPorIdProduccionTemporal(_produccion.Id, conZupla);

                    foreach (proAyudanteDeLinea _ayudante in _ayudantes)
                    {
                        DTOAyudanteDeLineaDeOperadorDeLineaDePP2 _dto = new DTOAyudanteDeLineaDeOperadorDeLineaDePP2
                        {
                            Id = _ayudante.Id,
                            Empacador = _trabajdores.First(tra => tra.Nombre == _ayudante.Empacador).Nombre
                        };
                        _dtos.Add(_dto);
                    }
                }
                return _dtos;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOAyudanteDeLineaDeOperadorDeLineaDePP2>();
            }
        }

        [OperationContract]
        public List<DTOAusencia> ObtenerAusenciasDeIngenieroDeOperacionesDePP2(string pFecha, string pIdPlanta, string pCodigoDeTurno)
        {
            List<DTOAusencia> result = new List<DTOAusencia>();
            //List<DTOAusencia> result;
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = (from tur in MetodosTurno.ObtenerTodos(conZupla)
                                where tur.CodigoTurno == pCodigoDeTurno
                                select tur).First().Id;
                int _idPlanta = int.Parse(pIdPlanta);
                List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Activo).ToList();
                List<proTipoAusencia> _tipoDeAusencias = MetodosTipoAusencia.ObtenerTodos(conZupla);
                List<DTOAusencia> _ausencias = new List<DTOAusencia>();
                foreach (rrhhAusencia _ausencia in MetodosAusencias.BuscarPorFechaPlanta(_fecha, _idPlanta, conZupla).Where(aus => aus.IdTurno == _idTurno))
                {
                    string _nombre = _trabajadores.First(tra => tra.id == _ausencia.IdTrabajador).Nombre;
                    string _tipo = _tipoDeAusencias.First(tip => tip.Id == _ausencia.IdTipoAusencia).CodigoTipoAusencia;

                    result.Add(
                        new DTOAusencia
                        {
                            Id = _ausencia.Id,
                            NombreDeEmpleado = _nombre,
                            TipoDeAusencia = _tipo
                        });
                }

                return result;

                //DateTime arg_62_0 = DateTime.Parse(pFecha);
                //int arg_39_0 = (from tur in MetodosTurno.ObtenerTodos(conZupla)
                //                where tur.CodigoTurno == pCodigoDeTurno
                //                select tur).First<proTurno>().Id;
                //int pIdPlanta2 = int.Parse(pIdPlanta);
                //List<rrhhTrabajador> source = MetodosTrabajador.ObtenerTodosPorPlanta(pIdPlanta2);
                //List<proTipoAusencia> source2 = MetodosTipoAusencia.ObtenerTodos(conZupla);
                //List<DTOAusencia> list = new List<DTOAusencia>();
                //using (List<rrhhAusencia>.Enumerator enumerator = MetodosAusencia.BuscarPorFechaPlanta(arg_62_0, pIdPlanta2, conZupla).GetEnumerator())
                //{
                //    while (enumerator.MoveNext())
                //    {
                //        rrhhAusencia _ausencia = enumerator.Current;
                //        list.Add(new DTOAusencia
                //        {
                //            NombreDeEmpleado = source.First((rrhhTrabajador tra) => tra.id == _ausencia.IdTrabajador).Nombre,
                //            TipoDeAusencia = source2.First((proTipoAusencia tip) => tip.Id == _ausencia.IdTipoAusencia).CodigoTipoAusencia
                //        });
                //    }
                //}
                //result = list;
            }
            catch (Exception ex)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                result = new List<DTOAusencia>();
            }
            return result;
        }

        [OperationContract]
        public List<DTOMateriaPrimaDeOperadorDeLineaDePP2> ObtenerMateriaPrimaDeOperadorDeLineaDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                List<invLote> _lotes = MetodosLote.ObtenerTodos(conZupla);
                List<invTipoMateriaPrima> _tiposMateriaPrima = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);

                List<DTOMateriaPrimaDeOperadorDeLineaDePP2> _mps = new List<DTOMateriaPrimaDeOperadorDeLineaDePP2>();

                List<proLoteMateriaPrima> _lotesMP = MetodosLoteMateriaPrima.BuscarPorFechaTurnoMaquina(
                    _fecha, _idTurno, _idMaquina, conZupla);

                foreach (proLoteMateriaPrima _loteMP in _lotesMP)
                {
                    _mps.Add(new DTOMateriaPrimaDeOperadorDeLineaDePP2
                    {
                        Id = _loteMP.Id,
                        IdLote = _loteMP.IdLote,
                        NumeroDeLote = _lotes.First(lot => lot.Id == _loteMP.IdLote).NumeroLote,
                        Fecha = _loteMP.Fecha,
                        IdTipoDeMateriaPrima = _loteMP.IdTipoMateriaPrima,
                        CodigoDeMateriaPrima = _tiposMateriaPrima.First(tip => tip.Id == _loteMP.IdTipoMateriaPrima).CodigoTipoMateriaPrima,
                        IdMaquina = _loteMP.IdMaquina,
                        IdOperador = _loteMP.IdOperador,
                        IdTurno = _loteMP.IdTurno
                    });
                }
                return _mps;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOMateriaPrimaDeOperadorDeLineaDePP2>();
            }
        }

        [OperationContract]
        public DTOKgProcesadosDeOperadorDeLineaDePP2 ObtenerKgProcesadosDeOperadorDeLineaDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;

                proProduccionTemporal _produccionTemporal = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 5, _idMaquina, _idTurno, conZupla
                    );

                if (_produccionTemporal != null)
                    return new DTOKgProcesadosDeOperadorDeLineaDePP2
                    {
                        TotalKgMolidos = _produccionTemporal.TotalKgMolidos,
                        TotalKgVirgenF409 = _produccionTemporal.TotalKgVirgenF409,
                        TotalKgVirgenF407 = _produccionTemporal.TotalKgVirgenF407,
                        TotalKgColorante = _produccionTemporal.TotalKgColorante,
                        TotalKgProcesados = _produccionTemporal.TotalKgProcesados
                    };
                else
                    return new DTOKgProcesadosDeOperadorDeLineaDePP2();
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new DTOKgProcesadosDeOperadorDeLineaDePP2();
            }
        }

        [OperationContract]
        public DTODesperdicioDeIngenieroDeOperacionesDePP2 ObtenerDesperdicioDeIngenieroDeOperacionesDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;

                proProduccionTemporal _produccionTemporal = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 5, _idMaquina, _idTurno, conZupla
                    );

                if (_produccionTemporal != null)
                    return new DTODesperdicioDeIngenieroDeOperacionesDePP2
                    {
                        DesperdicioKgDeMateriaPrimaLamina = _produccionTemporal.DesperdicioKgDeMateriaPrimaLamina,
                        DesperdicioKgDeMateriaPrimaVasos = _produccionTemporal.DesperdicioKgDeMateriaPrimaVasos,
                        DesperdicioKgDeMateriaPrimaTorta = _produccionTemporal.DesperdicioKgDeMateriaPrimaTorta,
                        DesperdicioKgDeEmpaqueBobina = _produccionTemporal.DesperdicioKgDeEmpaqueBobina,
                        DesperdicioKgDeEmpaqueMalo = _produccionTemporal.DesperdicioKgDeEmpaqueMalo,
                        DesperdicioCartonesManejoInterno = _produccionTemporal.DesperdicioCartonesManejoInterno,
                        InsumosNoConformeCartonesDespegado = _produccionTemporal.InsumosNoConformeCartonesDespegado,
                        InsumosNoConformeCartonesDecolorado = _produccionTemporal.InsumosNoConformeCartonesDecolorado,
                        InsumosNoConformeCartonesNumeroDeLote = _produccionTemporal.InsumosNoConformeCartonesNumeroDeLote,
                        InsumosNoConformeBobinaCantidad = _produccionTemporal.InsumosNoConformeBobinaCantidad,
                        InsumosNoConformeBobinaPeso = _produccionTemporal.InsumosNoConformeBobinaPeso,
                        InsumosNoConformeBobinaNumeroDeLote = _produccionTemporal.InsumosNoConformeBobinaNumeroDeLote,
                        InsumosNoConformeBobinaOtraBobina = _produccionTemporal.InsumosNoConformeBobinaOtraBobina
                    };
                else
                    return new DTODesperdicioDeIngenieroDeOperacionesDePP2();
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new DTODesperdicioDeIngenieroDeOperacionesDePP2();
            }
        }

        [OperationContract]
        public List<DTOParadaDeOperadorDeLineaDePP2> ObtenerParadasDeOperadorDeLineaDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                List<proGrupoCausaParada> _gruposDeCausaDeParada = MetodosGrupoCausaParada.ObtenerTodos(conZupla);
                List<proCausaParada> _causasDeParada = MetodosCausaParada.ObtenerTodos(conZupla);

                List<DTOParadaDeOperadorDeLineaDePP2> _dtoParadas = new List<DTOParadaDeOperadorDeLineaDePP2>();

                List<proProduccionParadaTemporal> _paradas = MetodosProduccionParadaTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 5, _idMaquina, _idTurno, conZupla);

                foreach (proProduccionParadaTemporal _parada in _paradas)
                {
                    _dtoParadas.Add(new DTOParadaDeOperadorDeLineaDePP2
                    {
                        Id = _parada.Id,
                        IdGrupoDeCausaDeParada = _gruposDeCausaDeParada.First(gru => gru.Id == _causasDeParada.First(cau => cau.Id == _parada.IdCausaParada).IdGrupo).Id,
                        CodigoDeGrupoDeCausaDeParada = _gruposDeCausaDeParada.First(gru => gru.Id == _causasDeParada.First(cau => cau.Id == _parada.IdCausaParada).IdGrupo).CodigoGrupoCausaParada,
                        IdCausaDeParada = _causasDeParada.First(cau => cau.Id == _parada.IdCausaParada).Id,
                        CodigoDeCausaDeParada = _causasDeParada.First(cau => cau.Id == _parada.IdCausaParada).CodigoCausaParada,
                        Fecha = _parada.Fecha,
                        HoraDeParada = _parada.HoraParada.ToString("hh") + ":" + _parada.HoraParada.ToString("mm"),
                        TiempoDeParada = _parada.TiempoParada.Value,
                        IdMaquina = _parada.IdMaquina,
                        IdTurno = _parada.IdTurno
                    });
                }
                return _dtoParadas;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOParadaDeOperadorDeLineaDePP2>();
            }
        }

        [OperationContract]
        public List<DTOProduccionDeIngenieroDeOperacionesDePP2> ObtenerProduccionDeIngenieroDeLineaDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
                //List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
                //List<proTurno> _turnos = MetodosTurno.ObtenerTodos(conZupla);
                List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);

                List<DTOProduccionDeIngenieroDeOperacionesDePP2> _dto = new List<DTOProduccionDeIngenieroDeOperacionesDePP2>();

                List<proProduccionPorLineaPP2> _producciones = MetodosProduccionPorLineaPP2.BuscarPorFechaTurnoMaquina(
                    _fecha, _idTurno, _idMaquina, conZupla);
                foreach (proProduccionPorLineaPP2 _produccion in _producciones)
                {
                    _dto.Add(new DTOProduccionDeIngenieroDeOperacionesDePP2
                    {
                        Id = _produccion.Id,
                        CodigoDeProducto = _productos.First(pro => pro.Id == _produccion.IdProducto).CodigoProducto,
                        CantidadDeCajas = _produccion.CantidadDeCajas,
                        NombreDeSupervisor = _produccion.IdSupervisor.HasValue ? _trabajadores.First(tra => tra.id == _produccion.IdSupervisor.Value).Nombre : ""
                    });
                }
                return _dto;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOProduccionDeIngenieroDeOperacionesDePP2>();
            }
        }

        [OperationContract]
        public List<DTOMateriaPrimaDeIngenieroDeOperacionesDePP2> ObtenerMateriaPrimaDeIngenieroDeLineaDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                List<invLote> _lotes = MetodosLote.ObtenerTodos(conZupla);
                List<invTipoMateriaPrima> _mps = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);

                List<DTOMateriaPrimaDeIngenieroDeOperacionesDePP2> _dto = new List<DTOMateriaPrimaDeIngenieroDeOperacionesDePP2>();

                List<invRequisicionMateriaPrimaDetalleTemporal> _requisiciones = MetodosRequisicionMateriaPrimaDetalleTemporal.BuscarPorFechaTurnoMaquina(
                    _fecha, _idTurno, _idMaquina, conZupla);

                foreach (invRequisicionMateriaPrimaDetalleTemporal _requisicion in _requisiciones)
                {
                    DTOMateriaPrimaDeIngenieroDeOperacionesDePP2 _do = new DTOMateriaPrimaDeIngenieroDeOperacionesDePP2();
                    _do.Id = _requisicion.Id;
                    _do.IdLote = _lotes.First(lot => lot.NumeroLote == _requisicion.NumeroDeLote).Id;
                    _do.NumeroDeLote = _requisicion.NumeroDeLote;
                    _do.IdTipoDeMateriaPrima = _mps.First(mps => mps.CodigoTipoMateriaPrima == _requisicion.CodigoDeMateriaPrima).Id;
                    _do.CodigoDeMateriaPrima = _requisicion.CodigoDeMateriaPrima;
                    _do.NumeroDeEstibas = _requisicion.NumeroDeEstibas;
                    _do.Cubigbag = _requisicion.Cubigbag;
                    _do.Sacos = _requisicion.Sacos;
                    _do.Cantidad = _requisicion.Cantidad;

                    _dto.Add(_do);
                }

                return _dto;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOMateriaPrimaDeIngenieroDeOperacionesDePP2>();
            }
        }

        [OperationContract]
        public List<DTOPesoPromedioIngenieroDeOperacionesDePP2> ObtenerPesoPromedioDeIngenieroDeLineaDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

                List<DTOPesoPromedioIngenieroDeOperacionesDePP2> _dto = new List<DTOPesoPromedioIngenieroDeOperacionesDePP2>();

                List<proPesoPromEstucheTemporal> _pesos = MetodosPesoPromEstucheTemporal.BuscarPorFechaTurnoMaquina(
                    _fecha, _idTurno, _idMaquina, conZupla);

                foreach (proPesoPromEstucheTemporal _peso in _pesos)
                {
                    DTOPesoPromedioIngenieroDeOperacionesDePP2 dto = new DTOPesoPromedioIngenieroDeOperacionesDePP2();
                    dto.Id = _peso.Id;
                    dto.IdProducto = _productos.First(pro => pro.CodigoProducto == _peso.CodigoDeProducto).Id;
                    dto.CodigoDeProducto = _peso.CodigoDeProducto;
                    dto.VasosPorEstuche = _peso.VasosPorEstuche;

                    if (_peso.HoraDeMuestra1.HasValue)
                    {
                        dto.Pesaje = 1;
                        dto.HoraDeMuestra = _peso.HoraDeMuestra1.Value.ToString("hh") + ":" + _peso.HoraDeMuestra1.Value.ToString("mm");
                        dto.PesoDeCaja = _peso.Peso1.Value;
                        dto.PesoDeEstuche = _peso.PesoEstuche1.Value;
                    }
                    else if (_peso.HoraDeMuestra2.HasValue)
                    {
                        dto.Pesaje = 2;
                        dto.HoraDeMuestra = _peso.HoraDeMuestra2.Value.ToString("hh") + ":" + _peso.HoraDeMuestra2.Value.ToString("mm");
                        dto.PesoDeCaja = _peso.Peso2.Value;
                        dto.PesoDeEstuche = _peso.PesoEstuche2.Value;
                    }
                    else if (_peso.HoraDeMuestra3.HasValue)
                    {
                        dto.Pesaje = 3;
                        dto.HoraDeMuestra = _peso.HoraDeMuestra3.Value.ToString("hh") + ":" + _peso.HoraDeMuestra3.Value.ToString("mm");
                        dto.PesoDeCaja = _peso.Peso3.Value;
                        dto.PesoDeEstuche = _peso.PesoEstuche3.Value;
                    }
                    else if (_peso.HoraDeMuestra4.HasValue)
                    {
                        dto.Pesaje = 4;
                        dto.HoraDeMuestra = _peso.HoraDeMuestra4.Value.ToString("hh") + ":" + _peso.HoraDeMuestra4.Value.ToString("mm");
                        dto.PesoDeCaja = _peso.Peso4.Value;
                        dto.PesoDeEstuche = _peso.PesoEstuche4.Value;
                    }
                    _dto.Add(dto);


                }
                return _dto;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno2/", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOPesoPromedioIngenieroDeOperacionesDePP2>();
            }
        }
    }
}