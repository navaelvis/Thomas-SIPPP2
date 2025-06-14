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
using Transversal.DTOs.Operaciones.Poliestireno.Termoformado;
using Transversal.Enums;
using Transversal.Utilidades;

namespace Servicios.Operaciones.Poliestireno
{
    [ServiceContract]
    public partial class Termoformado
    {
        private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        [OperationContract]
        public bool ActualizarHoraDeArranqueMaquinaDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador, string pHoraDeArranque, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                TimeSpan _horaDeArranque = TimeSpan.Parse(pHoraDeArranque);

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 1, _idMaquina, _idTurno, conZupla);
                if (_produccion == null)
                {
                    _produccion = new proProduccionTemporal
                    {
                        IdPlanta = 1,
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdOperador = _idTrabajador,
                        HoraArranque = _horaDeArranque,
                        Funparm = false,
                        Usuario = pUsuario
                    };
                    MetodosProduccionTemporal.Insertar(_produccion, conZupla);
                }
                else
                {
                    _produccion.HoraArranque = TimeSpan.Parse(pHoraDeArranque);
                    _produccion.Usuario = pUsuario;

                    MetodosProduccionTemporal.Actualizar(_produccion, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarParadasDeMaquinaDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador,
            string pHoraDeParada, string pTiempoDeParada, string pGrupoDeCausa, string pCausa,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                int _idCausaDeParada = MetodosCausaParada.BuscarPorCodigo(pCausa, conZupla).Id;
                int _tiempoDeParada = int.Parse(pTiempoDeParada);
                TimeSpan _horaDeParada = TimeSpan.Parse(pHoraDeParada);
                TimeSpan _horaDeArranque = _horaDeParada.Add(new TimeSpan(
                    int.Parse(Math.Truncate((decimal)_tiempoDeParada / (decimal)60).ToString()),
                    int.Parse(Math.Round((((decimal)_tiempoDeParada / (decimal)60) - Math.Truncate((decimal)_tiempoDeParada / (decimal)60)) * (decimal)60, 0).ToString()),
                    0));

                List<proProduccionParadaTemporal> _paradas = MetodosProduccionParadaTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 1, _idMaquina, _idTurno, conZupla);

                if (_paradas.Count == 0 || !_paradas.Any(par => par.HoraParada == _horaDeParada))
                {
                    MetodosProduccionParadaTemporal.Insertar(new proProduccionParadaTemporal
                    {
                        IdPlanta = 1,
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
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarBobinasUtilizadasDeMaquinaDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador,
            string pBobinaUtilizada, string pFechaDeBobina, string pTurnoDeBobina, string pOperadorDeBobina, string pPeso,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                DateTime _fechaDeBobina = DateTime.Parse(pFechaDeBobina);
                proTurno _turnoDeBobina = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pTurnoDeBobina).First();
                int _idTrabajadorDeBobina = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pOperadorDeBobina).First().id;
                decimal _pesoDeCaja = decimal.Parse(pPeso.Replace('.', ','));

                List<proBobinaUtilizada> _bobinas = MetodosBobinaUtilizada.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);

                if (_bobinas.Count == 0 || !_bobinas.Any(bob => bob.NumeroBobina == pBobinaUtilizada &&
                                                                bob.FechaDeBobina.ToShortDateString() == pFechaDeBobina &&
                                                                bob.IdTurnoDeBobina == _turnoDeBobina.Id
                                                                ))
                {
                    MetodosBobinaUtilizada.Insertar(new proBobinaUtilizada
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdOperador = _idTrabajador,
                        NumeroBobina = pBobinaUtilizada,
                        FechaDeBobina = _fechaDeBobina,
                        IdTurnoDeBobina = _turnoDeBobina.Id,
                        IdOperadorDeBobina = _idTrabajadorDeBobina,
                        PesoCaja = _pesoDeCaja,
                        Aprobado = false,
                        Usuario = pUsuario
                    }, conZupla);
                }
                else
                {
                    proBobinaUtilizada _bobina = _bobinas.Where(par => par.NumeroBobina == pBobinaUtilizada &&
                                                                       par.FechaDeBobina.ToShortDateString() == pFechaDeBobina &&
                                                                       par.IdTurnoDeBobina == _turnoDeBobina.Id).First();

                    _bobina.FechaDeBobina = _fechaDeBobina;
                    _bobina.IdTurnoDeBobina = _turnoDeBobina.Id;
                    _bobina.IdOperadorDeBobina = _idTrabajadorDeBobina;
                    _bobina.PesoCaja = _pesoDeCaja;
                    _bobina.Aprobado = false;
                    _bobina.Usuario = pUsuario;

                    MetodosBobinaUtilizada.Actualizar(_bobina, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarBobinasNoConformeDeMaquinaDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador,
            string pBobina, string pFechaDeBobina, string pTurnoDeBobina, string pOperadorDeBobina, string pCaracteristica,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                DateTime _fechaDeBobina = DateTime.Parse(pFechaDeBobina);
                int _idTurnoDeBobina = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pTurnoDeBobina).First().Id;
                int _idTrabajadorDeBobina = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pOperadorDeBobina).First().id;

                List<proBobinaNoConforme> _bobinasNC = MetodosBobinaNoConforme.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);

                if (_bobinasNC.Count == 0 || !_bobinasNC.Any(bob => bob.NumeroDeBobina == pBobina))
                {
                    MetodosBobinaNoConforme.Insertar(new proBobinaNoConforme
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdOperador = _idTrabajador,
                        NumeroDeBobina = pBobina,
                        FechaDeBobina = _fechaDeBobina,
                        IdTurnoDeBobina = _idTurnoDeBobina,
                        IdOperadorDeBobina = _idTrabajadorDeBobina,
                        Caracteristica = pCaracteristica,
                        Aprobado = false,
                        Usuario = pUsuario
                    }, conZupla);
                }
                else
                {

                }
                {
                    proBobinaNoConforme _bobinaNC = _bobinasNC.Where(par => par.NumeroDeBobina == pBobina).First();

                    _bobinaNC.FechaDeBobina = _fechaDeBobina;
                    _bobinaNC.IdTurnoDeBobina = _idTurnoDeBobina;
                    _bobinaNC.IdOperadorDeBobina = _idTrabajadorDeBobina;
                    _bobinaNC.Caracteristica = pCaracteristica;
                    _bobinaNC.Aprobado = false;
                    _bobinaNC.Usuario = pUsuario;

                    MetodosBobinaNoConforme.Actualizar(_bobinaNC, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarParametrosDeMaquinaDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador,
            string pPresionDePreformado, string pPresionDeFormacion, string pPresionDeSoplado, string pVelocidad,
            string pPresionDeVacio, string pPotenciaDeTornillo, string pVelocidadDeArrastre, string pVelocidadDeCorte,
            string pZona1, string pZona2, string pZona3, string pZona4, string pZona5, string pZona6, string pZona7,
            string pZona8, string pZona9, string pZona10, string pZona11, string pZona12, string pZona13,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                //int _idTrabajador = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pNombreDeOperador).First().id;

                proParametroMaquina _parametros = MetodosParametroMaquina.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);

                if (_parametros == null)
                {
                    MetodosParametroMaquina.Insertar(new proParametroMaquina
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        PresionDePreformado = pPresionDePreformado != "" ? decimal.Parse(pPresionDePreformado.Replace('.', ',')) : (decimal?)null,
                        PresionDeFormacion = pPresionDeFormacion != "" ? decimal.Parse(pPresionDeFormacion.Replace('.', ',')) : (decimal?)null,
                        PresionDeSoplado = pPresionDeSoplado != "" ? decimal.Parse(pPresionDeSoplado.Replace('.', ',')) : (decimal?)null,
                        Velocidad = pVelocidad != "" ? decimal.Parse(pVelocidad.Replace('.', ',')) : (decimal?)null,
                        PresionDeVacio = pPresionDeVacio != "" ? decimal.Parse(pPresionDeVacio.Replace('.', ',')) : (decimal?)null,
                        PotenciaDeTornillo = pPotenciaDeTornillo != "" ? decimal.Parse(pPotenciaDeTornillo.Replace('.', ',')) : (decimal?)null,
                        VelocidadDeArrastre = pVelocidadDeArrastre != "" ? decimal.Parse(pVelocidadDeArrastre.Replace('.', ',')) : (decimal?)null,
                        VelocidadDeCorte = pVelocidadDeCorte != "" ? decimal.Parse(pVelocidadDeCorte.Replace('.', ',')) : (decimal?)null,
                        Zona1 = pZona1 != "" ? decimal.Parse(pZona1.Replace('.', ',')) : (decimal?)null,
                        Zona2 = pZona2 != "" ? decimal.Parse(pZona2.Replace('.', ',')) : (decimal?)null,
                        Zona3 = pZona3 != "" ? decimal.Parse(pZona3.Replace('.', ',')) : (decimal?)null,
                        Zona4 = pZona4 != "" ? decimal.Parse(pZona4.Replace('.', ',')) : (decimal?)null,
                        Zona5 = pZona5 != "" ? decimal.Parse(pZona5.Replace('.', ',')) : (decimal?)null,
                        Zona6 = pZona6 != "" ? decimal.Parse(pZona6.Replace('.', ',')) : (decimal?)null,
                        Zona7 = pZona7 != "" ? decimal.Parse(pZona7.Replace('.', ',')) : (decimal?)null,
                        Zona8 = pZona8 != "" ? decimal.Parse(pZona8.Replace('.', ',')) : (decimal?)null,
                        Zona9 = pZona9 != "" ? decimal.Parse(pZona9.Replace('.', ',')) : (decimal?)null,
                        Zona10 = pZona10 != "" ? decimal.Parse(pZona10.Replace('.', ',')) : (decimal?)null,
                        Zona11 = pZona11 != "" ? decimal.Parse(pZona11.Replace('.', ',')) : (decimal?)null,
                        Zona12 = pZona12 != "" ? decimal.Parse(pZona12.Replace('.', ',')) : (decimal?)null,
                        Zona13 = pZona13 != "" ? decimal.Parse(pZona13.Replace('.', ',')) : (decimal?)null,
                        Usuario = pUsuario
                    }, conZupla);
                }
                else
                {
                    _parametros.PresionDePreformado = pPresionDePreformado != "" ? decimal.Parse(pPresionDePreformado.Replace('.', ',')) : (decimal?)null;
                    _parametros.PresionDeFormacion = pPresionDeFormacion != "" ? decimal.Parse(pPresionDeFormacion.Replace('.', ',')) : (decimal?)null;
                    _parametros.PresionDeSoplado = pPresionDeSoplado != "" ? decimal.Parse(pPresionDeSoplado.Replace('.', ',')) : (decimal?)null;
                    _parametros.Velocidad = pVelocidad != "" ? decimal.Parse(pVelocidad.Replace('.', ',')) : (decimal?)null;
                    _parametros.PresionDeVacio = pPresionDeVacio != "" ? decimal.Parse(pPresionDeVacio.Replace('.', ',')) : (decimal?)null;
                    _parametros.PotenciaDeTornillo = pPotenciaDeTornillo != "" ? decimal.Parse(pPotenciaDeTornillo.Replace('.', ',')) : (decimal?)null;
                    _parametros.VelocidadDeArrastre = pVelocidadDeArrastre != "" ? decimal.Parse(pVelocidadDeArrastre.Replace('.', ',')) : (decimal?)null;
                    _parametros.VelocidadDeCorte = pVelocidadDeCorte != "" ? decimal.Parse(pVelocidadDeCorte.Replace('.', ',')) : (decimal?)null;
                    _parametros.Zona1 = pZona1 != "" ? decimal.Parse(pZona1.Replace('.', ',')) : (decimal?)null;
                    _parametros.Zona2 = pZona2 != "" ? decimal.Parse(pZona2.Replace('.', ',')) : (decimal?)null;
                    _parametros.Zona3 = pZona3 != "" ? decimal.Parse(pZona3.Replace('.', ',')) : (decimal?)null;
                    _parametros.Zona4 = pZona4 != "" ? decimal.Parse(pZona4.Replace('.', ',')) : (decimal?)null;
                    _parametros.Zona5 = pZona5 != "" ? decimal.Parse(pZona5.Replace('.', ',')) : (decimal?)null;
                    _parametros.Zona6 = pZona6 != "" ? decimal.Parse(pZona6.Replace('.', ',')) : (decimal?)null;
                    _parametros.Zona7 = pZona7 != "" ? decimal.Parse(pZona7.Replace('.', ',')) : (decimal?)null;
                    _parametros.Zona8 = pZona8 != "" ? decimal.Parse(pZona8.Replace('.', ',')) : (decimal?)null;
                    _parametros.Zona9 = pZona9 != "" ? decimal.Parse(pZona9.Replace('.', ',')) : (decimal?)null;
                    _parametros.Zona10 = pZona10 != "" ? decimal.Parse(pZona10.Replace('.', ',')) : (decimal?)null;
                    _parametros.Zona11 = pZona11 != "" ? decimal.Parse(pZona11.Replace('.', ',')) : (decimal?)null;
                    _parametros.Zona12 = pZona12 != "" ? decimal.Parse(pZona12.Replace('.', ',')) : (decimal?)null;
                    _parametros.Zona13 = pZona13 != "" ? decimal.Parse(pZona13.Replace('.', ',')) : (decimal?)null;

                    MetodosParametroMaquina.Actualizar(_parametros, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarEstibasDeJ600YNumeroDeLoteDeMaquinaDePS(
            string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNumeroDeEstibas, string pLoteDeJ600,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                //int _idTrabajador = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pNombreDeOperador).First().id;

                string _loteJ600 = pLoteDeJ600.Replace('.', ',');
                int _numeroDeEstibas = int.Parse(pNumeroDeEstibas);

                proProduccionTemporal _produccionTemporal = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 1, _idMaquina, _idTurno, conZupla);

                if (_produccionTemporal == null)
                {

                    _produccionTemporal = new proProduccionTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        Usuario = pUsuario
                    };

                    MetodosProduccionTemporal.Insertar(_produccionTemporal, conZupla);

                    _produccionTemporal = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                        _fecha, 1, _idMaquina, _idTurno, conZupla);

                    List<proLoteJ600> _lotesJ600 = MetodosLoteJ600.BuscarPorIdProduccionTemporal(_produccionTemporal.Id, conZupla);

                    invLote _lote = MetodosLote.BuscarPorNumero(_loteJ600, conZupla);
                    if (_lote == null)
                    {
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _loteJ600,
                            Usuario = "planta"
                        }, conZupla);

                        _lote = MetodosLote.BuscarPorNumero(_loteJ600, conZupla);
                    }

                    return MetodosLoteJ600.Insertar(new proLoteJ600
                    {
                        IdLote = _lote.Id,
                        CodigoLote = _lote.NumeroLote,
                        NumeroEstibas = _numeroDeEstibas,
                        IdProduccionTemporal = _produccionTemporal.Id
                    }, conZupla);
                }
                else
                {

                    List<proLotePS> _lotesColorante = MetodosLotePS.BuscarPorIdProduccionBobinaTemporal(_produccionTemporal.Id, conZupla);

                    if (!_lotesColorante.Any(lot => lot.CodigoLote == _loteJ600))
                    {
                        invLote _lote = MetodosLote.BuscarPorNumero(_loteJ600, conZupla);
                        if (_lote == null)
                        {
                            MetodosLote.Insertar(new invLote
                            {
                                NumeroLote = _loteJ600,
                                Usuario = "planta"
                            }, conZupla);

                            _lote = MetodosLote.BuscarPorNumero(_loteJ600, conZupla);
                        }

                        return MetodosLoteJ600.Insertar(new proLoteJ600
                        {
                            IdLote = _lote.Id,
                            CodigoLote = _lote.NumeroLote,
                            NumeroEstibas = _numeroDeEstibas,
                            IdProduccionTemporal = _produccionTemporal.Id
                        }, conZupla);
                    }
                    return false;
                }
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarSacosDeJ600DeMaquinaDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador, string pSacosDeJ600, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                int _sacosDeJ600 = int.Parse(pSacosDeJ600);

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 1, _idMaquina, _idTurno, conZupla);
                if (_produccion == null)
                {
                    _produccion = new proProduccionTemporal
                    {
                        IdPlanta = 1,
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdOperador = _idTrabajador,
                        SacosDeJ600 = _sacosDeJ600,
                        Funparm = false,
                        Usuario = pUsuario
                    };
                    MetodosProduccionTemporal.Insertar(_produccion, conZupla);
                }
                else
                {
                    _produccion.SacosDeJ600 = _sacosDeJ600;
                    _produccion.Usuario = pUsuario;

                    MetodosProduccionTemporal.Actualizar(_produccion, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarTotalDeCajasSupervisorDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pCodigoDeProducto, string pTotalCajas, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idProducto = MetodosProducto.ObtenerTodos(conZupla).Where(pro => pro.CodigoProducto == pCodigoDeProducto).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _totalCajas = int.Parse(pTotalCajas);

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurnoProducto(
                    _fecha, 1, _idMaquina, _idTurno, _idProducto, conZupla);

                if (_produccion == null)
                {
                    _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 1, _idMaquina, _idTurno, conZupla);
                }

                if (_produccion == null)
                {
                    _produccion = new proProduccionTemporal
                    {
                        IdPlanta = 1,
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdProducto = _idProducto,
                        Cajas = _totalCajas,
                        IdOperador = null,
                        Funparm = false,
                        Usuario = pUsuario
                    };
                    MetodosProduccionTemporal.Insertar(_produccion, conZupla);
                }
                else
                {
                    _produccion.IdProducto = _idProducto;
                    _produccion.Cajas = _totalCajas;
                    _produccion.Usuario = pUsuario;
                    MetodosProduccionTemporal.Actualizar(_produccion, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarControlDePesoEnPitilloDeMaquinaDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador,
            decimal pPesoDeBulto, string pId, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _id = int.Parse(pId != "" ? pId : "0");
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                decimal _pesoDeCaja = pPesoDeBulto;
                //throw new Exception(pPesoDeBulto.ToString()+ "||" + _pesoDeCaja.ToString() + "||"+ pId);
                List<proControlPesoPitillo> _pesosPitillo = MetodosControlPesoPitillo.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);

                if (_pesosPitillo.Count == 0 || !_pesosPitillo.Any(pes => pes.Id == _id))
                {
                    MetodosControlPesoPitillo.Insertar(new proControlPesoPitillo
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdMaquina = _idMaquina,
                        IdOperador = _idTrabajador,
                        PesoDeBulto = _pesoDeCaja,
                        Aprobado = false,
                        Usuario = pUsuario
                    }, conZupla);
                }
                else
                {
                    proControlPesoPitillo _peso = _pesosPitillo.Where(pes => pes.Id == _id).First();

                    _peso.PesoDeBulto = _pesoDeCaja;
                    _peso.Usuario = pUsuario;

                    MetodosControlPesoPitillo.Actualizar(_peso, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarBobinaUtilizadaDeMaquinaDePS(string pId)
        {
            try
            {
                MetodosBobinaUtilizada.Borrar(Int16.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarControlDeJ600DeMaquinaDePS(string pId)
        {
            try
            {
                MetodosLoteJ600.Borrar(Int16.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarParadaDeMaquinaDePS(string pId)
        {
            try
            {
                MetodosProduccionParadaTemporal.Borrar(Int16.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarControlDePesoEnPitilloDeMaquinaDePS(string pId)
        {
            try
            {
                MetodosControlPesoPitillo.Borrar(Int16.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public DTOHoraDeArranqueSacosDeJ600YParametrosDeMaquinaDePS ObtenerHoraDeArranqueSacosDeJ600YParametrosDeMaquinaDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pNombreDeOperador).First().id;

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 1, _idMaquina, _idTurno, conZupla);
                /*if (_produccion != null)
                {
                    */
                proParametroMaquina _parametros = MetodosParametroMaquina.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);

                DTOHoraDeArranqueSacosDeJ600YParametrosDeMaquinaDePS _dto = new DTOHoraDeArranqueSacosDeJ600YParametrosDeMaquinaDePS
                {
                    HoraDeArranque = _produccion != null && _produccion.HoraArranque.HasValue ? _produccion.HoraArranque.Value.ToString() : "",
                    PresionDePreformado = _parametros != null && _parametros.PresionDePreformado.HasValue ? _parametros.PresionDePreformado.Value.ToString().Replace(',', '.') : "",
                    PresionDeFormacion = _parametros != null && _parametros.PresionDeFormacion.HasValue ? _parametros.PresionDeFormacion.Value.ToString().Replace(',', '.') : "",
                    PresionDeSoplado = _parametros != null && _parametros.PresionDeSoplado.HasValue ? _parametros.PresionDeSoplado.Value.ToString().Replace(',', '.') : "",
                    Velocidad = _parametros != null && _parametros.Velocidad.HasValue ? _parametros.Velocidad.Value.ToString().Replace(',', '.') : "",
                    PresionDeVacio = _parametros != null && _parametros.PresionDeVacio.HasValue ? _parametros.PresionDeVacio.Value.ToString().Replace(',', '.') : "",
                    PotenciaDeTornillo = _parametros != null && _parametros.PotenciaDeTornillo.HasValue ? _parametros.PotenciaDeTornillo.Value.ToString().Replace(',', '.') : "",
                    VelocidadDeArrastre = _parametros != null && _parametros.VelocidadDeArrastre.HasValue ? _parametros.VelocidadDeArrastre.Value.ToString().Replace(',', '.') : "",
                    VelocidadDeCorte = _parametros != null && _parametros.VelocidadDeCorte.HasValue ? _parametros.VelocidadDeCorte.Value.ToString().Replace(',', '.') : "",
                    Zona1PlanchaTornillo = _parametros != null && _parametros.Zona1.HasValue ? _parametros.Zona1.Value.ToString().Replace(',', '.') : "",
                    Zona2PlanchaTornillo = _parametros != null && _parametros.Zona2.HasValue ? _parametros.Zona2.Value.ToString().Replace(',', '.') : "",
                    Zona3PlanchaTornillo = _parametros != null && _parametros.Zona3.HasValue ? _parametros.Zona3.Value.ToString().Replace(',', '.') : "",
                    Zona4PlanchaTornillo = _parametros != null && _parametros.Zona4.HasValue ? _parametros.Zona4.Value.ToString().Replace(',', '.') : "",
                    Zona5PlanchaTornillo = _parametros != null && _parametros.Zona5.HasValue ? _parametros.Zona5.Value.ToString().Replace(',', '.') : "",
                    Zona6PlanchaTornillo = _parametros != null && _parametros.Zona6.HasValue ? _parametros.Zona6.Value.ToString().Replace(',', '.') : "",
                    Zona7PlanchaTornillo = _parametros != null && _parametros.Zona7.HasValue ? _parametros.Zona7.Value.ToString().Replace(',', '.') : "",
                    Zona8PlanchaTornillo = _parametros != null && _parametros.Zona8.HasValue ? _parametros.Zona8.Value.ToString().Replace(',', '.') : "",
                    Zona9PlanchaTornillo = _parametros != null && _parametros.Zona9.HasValue ? _parametros.Zona9.Value.ToString().Replace(',', '.') : "",
                    Zona10PlanchaTornillo = _parametros != null && _parametros.Zona10.HasValue ? _parametros.Zona10.Value.ToString().Replace(',', '.') : "",
                    Zona11PlanchaTornillo = _parametros != null && _parametros.Zona11.HasValue ? _parametros.Zona11.Value.ToString().Replace(',', '.') : "",
                    Zona12PlanchaTornillo = _parametros != null && _parametros.Zona12.HasValue ? _parametros.Zona12.Value.ToString().Replace(',', '.') : "",
                    Zona13PlanchaTornillo = _parametros != null && _parametros.Zona13.HasValue ? _parametros.Zona13.Value.ToString().Replace(',', '.') : "",
                    SacosDeJ600 = _produccion != null && _produccion.SacosDeJ600.HasValue ? _produccion.SacosDeJ600.Value.ToString().Replace(',', '.') : ""
                };
                return _dto;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                throw exp;
            }
        }

        [OperationContract]
        public List<DTOParadaDeMaquinaDePS> ObtenerParadasDeMaquinaDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador,
            string pUsuario)
        {
            List<DTOParadaDeMaquinaDePS> _dtoParadas = new List<DTOParadaDeMaquinaDePS>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                List<proGrupoCausaParada> _grupos = MetodosGrupoCausaParada.ObtenerTodos(conZupla);
                List<proCausaParada> _causas = MetodosCausaParada.ObtenerTodos(conZupla);

                List<proProduccionParadaTemporal> _paradas = MetodosProduccionParadaTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 1, _idMaquina, _idTurno, conZupla);
                _paradas.ForEach(par =>
                    _dtoParadas.Add(new DTOParadaDeMaquinaDePS
                    {
                        Id = par.Id,
                        HoraDeParada = par.HoraParada.ToString(),
                        TiempoDeParada = par.TiempoParada.ToString(),
                        GrupoDeCausa = _grupos.Where(gru => gru.Id == _causas.Where(cau => cau.Id == par.IdCausaParada).First().IdGrupo).First().CodigoGrupoCausaParada,
                        Causa = _causas.Where(cau => cau.Id == par.IdCausaParada).First().CodigoCausaParada
                    }));

                return _dtoParadas;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                throw exp;
            }
        }

        [OperationContract]
        public List<DTOParadaDeMaquinaDePS> ObtenerParadasDeMaquinaDeSupervisorDePS(string pFecha, string pCodigoDeTurno)
        {
            List<DTOParadaDeMaquinaDePS> _dtoParadas = new List<DTOParadaDeMaquinaDePS>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;

                List<proGrupoCausaParada> _grupos = MetodosGrupoCausaParada.ObtenerTodos(conZupla);
                List<proCausaParada> _causas = MetodosCausaParada.ObtenerTodos(conZupla);
                List<proMaquina> _mauqinas = MetodosMaquina.ObtenerTodos(conZupla);

                List<proProduccionParadaTemporal> _paradas = MetodosProduccionParadaTemporal.BuscarPorFechaPlantaTurno(
                    _fecha, 1, _idTurno, conZupla);
                _paradas.ForEach(par =>
                    _dtoParadas.Add(new DTOParadaDeMaquinaDePS
                    {
                        Id = par.Id,
                        CodigoDeMaquina = _mauqinas.Where(maq => maq.Id == par.IdMaquina).First().Nombre,
                        HoraDeParada = par.HoraParada.ToString(),
                        TiempoDeParada = par.TiempoParada.ToString(),
                        GrupoDeCausa = _grupos.Where(gru => gru.Id == _causas.Where(cau => cau.Id == par.IdCausaParada).First().IdGrupo).First().CodigoGrupoCausaParada,
                        Causa = _causas.Where(cau => cau.Id == par.IdCausaParada).First().CodigoCausaParada
                    }));

                return _dtoParadas;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                throw exp;
            }
        }

        [OperationContract]
        public List<DTOBobinaUtilizadaDeMaquinaDePS> ObtenerBobinasUtilizadasDeMaquinaDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador,
            string pUsuario)
        {
            List<DTOBobinaUtilizadaDeMaquinaDePS> _dtoBobinas = new List<DTOBobinaUtilizadaDeMaquinaDePS>();
            List<proTurno> _turnos = MetodosTurno.ObtenerTodos(conZupla);
            List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodosPorPlanta(1);

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = _turnos.Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idTrabajador = _trabajadores.Where(tra => tra.Nombre == pNombreDeOperador).First().id;

                List<proBobinaUtilizada> _bobinas = MetodosBobinaUtilizada.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);
                _bobinas.ForEach(bob =>
                    _dtoBobinas.Add(new DTOBobinaUtilizadaDeMaquinaDePS
                    {
                        Id = bob.Id,
                        BobinaUtilizda = bob.NumeroBobina,
                        FechaDeBobina = bob.FechaDeBobina.ToShortDateString(),
                        TurnoDeBobina = _turnos.Where(tur => tur.Id == bob.IdTurnoDeBobina).First().CodigoTurno,
                        OperadorDeBobina = _trabajadores.Where(tra => tra.id == bob.IdOperadorDeBobina).First().Nombre,
                        Peso = bob.PesoCaja.Value
                    }));

                return _dtoBobinas;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                throw exp;
            }
        }

        [OperationContract]
        public List<DTOBobinaNoConformeDeMaquinaDePS> ObtenerBobinasNoConformeDeMaquinaDePS(
            string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador,
            string pUsuario)
        {
            List<DTOBobinaNoConformeDeMaquinaDePS> _dtoBobinasNC = new List<DTOBobinaNoConformeDeMaquinaDePS>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pNombreDeOperador).First().id;

                List<proBobinaNoConforme> _bobinasNC = MetodosBobinaNoConforme.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);
                _bobinasNC.ForEach(bob =>
                    _dtoBobinasNC.Add(new DTOBobinaNoConformeDeMaquinaDePS
                    {
                        Bobina = bob.NumeroDeBobina,
                        Caracteristica = bob.Caracteristica
                    }));

                return _dtoBobinasNC;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                throw exp;
            }
        }

        [OperationContract]
        public List<DTOControlDeJ600DeMaquinaDePS> ObtenerControlDeJ600DeMaquinaDePS(
            string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador,
            string pUsuario)
        {
            List<DTOControlDeJ600DeMaquinaDePS> _lotesDeJ600 = new List<DTOControlDeJ600DeMaquinaDePS>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pNombreDeOperador).First().id;

                proProduccionTemporal _produccion = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(
                    _fecha, 1, _idMaquina, _idTurno, conZupla);

                if (_produccion != null)
                {
                    List<proLoteJ600> _lotesJ600 = MetodosLoteJ600.BuscarPorIdProduccionTemporal(
                        _produccion.Id, conZupla);

                    foreach (proLoteJ600 _lote in _lotesJ600)
                    {
                        _lotesDeJ600.Add(new DTOControlDeJ600DeMaquinaDePS
                        {
                            Id = _lote.Id,
                            EstibasDeJ600 = _lote.NumeroEstibas,
                            LoteDeJ600 = _lote.CodigoLote
                        });
                    }
                }
                return _lotesDeJ600;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                throw exp;
            }
        }

        [OperationContract]
        public List<DTOBobinaUtilizadaDeMaquinaDePS> ObtenerControlDePesoDePitilloDeMaquinaDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeOperador)
        {
            List<DTOBobinaUtilizadaDeMaquinaDePS> _dtoBobinas = new List<DTOBobinaUtilizadaDeMaquinaDePS>();
            List<proTurno> _turnos = MetodosTurno.ObtenerTodos(conZupla);
            List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodosPorPlanta(1);

            try
            {

                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = _turnos.Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idMaquina = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int _idTrabajador = _trabajadores.Where(tra => tra.Nombre == pNombreDeOperador).First().id;

                List<proControlPesoPitillo> _bobinas = MetodosControlPesoPitillo.BuscarPorFechaMaquinaTurno(
                    _fecha, _idMaquina, _idTurno, conZupla);
                _bobinas.ForEach(bob =>
                    _dtoBobinas.Add(new DTOBobinaUtilizadaDeMaquinaDePS
                    {
                        Id = bob.Id,
                        Peso = bob.PesoDeBulto
                    }));

                return _dtoBobinas;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                throw exp;
            }
        }
    }
}