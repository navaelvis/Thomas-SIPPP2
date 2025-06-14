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
using Transversal.DTOs.Operaciones.Poliestireno.Laminacion;
using Transversal.DTOs.Operaciones.Polipropileno.Termoformado;
using Transversal.Enums;
using Transversal.Utilidades;

namespace Servicios.Operaciones.Poliestireno
{
    [ServiceContract]
    public partial class Laminacion
    {
        private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        #region Desperdicio
        [OperationContract]
        public bool ActualizarDesperdicioDeLaminacionDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pNombreDeOperador,
            string pNumero, string pPeso,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;

                List<proDesperdicio> _bobinas = MetodosDesperdicio.BuscarPorFechaLaminadoraTurno(
                    _fecha, _idLaminadora, _idTurno, conZupla);

                if (_bobinas.Count == 0 || !_bobinas.Any(bob => bob.NumeroDeTorta.ToString() == pNumero))
                {
                    MetodosDesperdicio.Insertar(new proDesperdicio
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdLaminadora = _idLaminadora,
                        IdOperador = _idOperador,
                        NumeroDeTorta = int.Parse(pNumero),
                        Peso = decimal.Parse(pPeso),
                        Usuario = pUsuario
                    }, conZupla);
                }
                else
                {
                    proDesperdicio _bobina = _bobinas.Where(par => par.NumeroDeTorta.ToString() == pPeso).First();

                    _bobina.Peso = decimal.Parse(pPeso);
                    _bobina.Usuario = pUsuario;

                    MetodosDesperdicio.Actualizar(_bobina, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public List<DTODesperdicioDeLaminacionDePP> ObtenerDesperdicioDeLaminacionDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora)
        {
            List<DTODesperdicioDeLaminacionDePP> _dtoDesperdicio = new List<DTODesperdicioDeLaminacionDePP>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).First(lam => lam.CodigoLaminadora == pCodigoDeLaminadora).Id;
                List<rrhhTrabajador> _trabajdores = MetodosTrabajador.ObtenerTodos(conZupla);

                List<proDesperdicio> _desperdicios = MetodosDesperdicio.BuscarPorFechaLaminadoraTurno(
                    _fecha, _idLaminadora, _idTurno, conZupla);
                _desperdicios.ForEach(bob =>
                    _dtoDesperdicio.Add(new DTODesperdicioDeLaminacionDePP
                    {
                        Id = bob.Id,
                        Numero = bob.NumeroDeTorta,
                        Peso = bob.Peso,
                        Operador1 = _trabajdores.Where(tra => tra.id == bob.IdOperador).First().Nombre,
                    }));

                return _dtoDesperdicio;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTODesperdicioDeLaminacionDePP>();
            }
        }

        [OperationContract]
        public bool BorrarDesperdicioDeLaminacionDePS(string pId)
        {
            try
            {
                MetodosDesperdicio.Borrar(int.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }
        #endregion

        [OperationContract]
        public bool ActualizarParametrosDeLaminadora(string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pNombreDeOperador, string pNumeroDeBobina, string pCodigoDeProducto,
            string pVelocidadDePulido, string pVelocidadDeGoma, string pVelocidadDeBomba, string pPresionDeBomba, string pPotenciaDeMotor, string pId, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                int _idProducto = MetodosProducto.BuscarPorCodigo(pCodigoDeProducto, conZupla).Id;
                int _numeroBobina = int.Parse(pNumeroDeBobina);
                int _id = int.Parse(pId);

                if (_numeroBobina == 0)
                {
                    MetodosParametroLaminadora.Borrar(_id, conZupla);
                    return true;
                }

                proParametroLaminadora _paramteroLaminadora = MetodosParametroLaminadora.BuscarPorFechaLaminadoraTurnoNumeroDeBobinaProducto(_fecha, _idLaminadora, _idTurno, _numeroBobina, _idProducto, conZupla);
                if (_paramteroLaminadora == null)
                {
                    _paramteroLaminadora = new proParametroLaminadora
                    {
                        IdTurno = _idTurno,
                        IdLaminadora = _idLaminadora,
                        Fecha = _fecha,
                        NumeroBobina = int.Parse(pNumeroDeBobina),
                        IdProducto = _idProducto,
                        VelocidadDePulido = decimal.Parse(pVelocidadDePulido.Replace('.', ',')),
                        VelocidadDeGoma = decimal.Parse(pVelocidadDeGoma.Replace('.', ',')),
                        VelocidadDeBomba = decimal.Parse(pVelocidadDeBomba.Replace('.', ',')),
                        PresionDeBomba = decimal.Parse(pPresionDeBomba.Replace('.', ',')),
                        PotenciaDeMotor = decimal.Parse(pPotenciaDeMotor.Replace('.', ',')),
                        Usuario = pUsuario
                    };
                    MetodosParametroLaminadora.Insertar(_paramteroLaminadora, conZupla);
                }
                else
                {
                    _paramteroLaminadora.NumeroBobina = int.Parse(pNumeroDeBobina);
                    _paramteroLaminadora.IdProducto = _idProducto;
                    _paramteroLaminadora.VelocidadDePulido = decimal.Parse(pVelocidadDePulido.Replace('.', ','));
                    _paramteroLaminadora.VelocidadDeGoma = decimal.Parse(pVelocidadDeGoma.Replace('.', ','));
                    _paramteroLaminadora.VelocidadDeBomba = decimal.Parse(pVelocidadDeBomba.Replace('.', ','));
                    _paramteroLaminadora.PresionDeBomba = decimal.Parse(pPresionDeBomba.Replace('.', ','));
                    _paramteroLaminadora.PotenciaDeMotor = decimal.Parse(pPotenciaDeMotor.Replace('.', ','));
                    _paramteroLaminadora.Usuario = pUsuario;

                    MetodosParametroLaminadora.Actualizar(_paramteroLaminadora, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarBobinaLaminacionDePS(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pNombreDeOperador, string pNumeroDeBobina, string pCodigoDeBobina, string pCodigoDeProducto,
            string pHoraInicio, string pHoraFin, string pAnchoDeLamina, string pPesoDeBobina,
            string pMuestra1ExtremoIzq, string pMuestra1Cen, string pMuestra1ExtremoDer,
            string pMuestra2ExtremoIzq, string pMuestra2Cen, string pMuestra2ExtremoDer,
            string pMuestra3ExtremoIzq, string pMuestra3Cen, string pMuestra3ExtremoDer,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;
                int _idProducto = MetodosProducto.BuscarPorCodigo(pCodigoDeProducto, conZupla).Id;
                int _numeroBobina = int.Parse(pNumeroDeBobina);
                string _codigoDeBobina = pCodigoDeBobina;
                TimeSpan _horaInicio = TimeSpan.Parse(pHoraInicio);
                TimeSpan _horaFin = TimeSpan.Parse(pHoraFin);
                decimal? _anchoDeLamina = pAnchoDeLamina != "" ? decimal.Parse(pAnchoDeLamina.Replace('.', ',')) : (decimal?)null;
                decimal? _pesoDeBobina = pPesoDeBobina != "" ? decimal.Parse(pPesoDeBobina.Replace('.', ',')) : (decimal?)null;
                decimal? _muestra1ExtremoIzq = pMuestra1ExtremoIzq != "" ? decimal.Parse(pMuestra1ExtremoIzq.Replace('.', ',')) : (decimal?)null;
                decimal? _muestra1Cen = pMuestra1Cen != "" ? decimal.Parse(pMuestra1Cen.Replace('.', ',')) : (decimal?)null;
                decimal? _muestra1ExtremoDer = pMuestra1ExtremoDer != "" ? decimal.Parse(pMuestra1ExtremoDer.Replace('.', ',')) : (decimal?)null;
                decimal? _muestra2ExtremoIzq = pMuestra2ExtremoIzq != "" ? decimal.Parse(pMuestra2ExtremoIzq.Replace('.', ',')) : (decimal?)null;
                decimal? _muestra2Cen = pMuestra2Cen != "" ? decimal.Parse(pMuestra2Cen.Replace('.', ',')) : (decimal?)null;
                decimal? _muestra2ExtremoDer = pMuestra2ExtremoDer != "" ? decimal.Parse(pMuestra2ExtremoDer.Replace('.', ',')) : (decimal?)null;
                decimal? _muestra3ExtremoIzq = pMuestra3ExtremoIzq != "" ? decimal.Parse(pMuestra3ExtremoIzq.Replace('.', ',')) : (decimal?)null;
                decimal? _muestra3Cen = pMuestra3Cen != "" ? decimal.Parse(pMuestra3Cen.Replace('.', ',')) : (decimal?)null;
                decimal? _muestra3ExtremoDer = pMuestra3ExtremoDer != "" ? decimal.Parse(pMuestra3ExtremoDer.Replace('.', ',')) : (decimal?)null;

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);

                if (_laminacion == null)
                {
                    _laminacion = new proProduccionBobinaTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdLaminadora = _idLaminadora,
                        IdOperador = _idOperador,
                    };

                    if (MetodosProduccionBobinaTemporal.Insertar(_laminacion, conZupla))
                    {
                        _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);

                        proProduccionBobinaDetalleTemporal _detalle = new proProduccionBobinaDetalleTemporal
                        {
                            IdProduccionBobinaTemporal = _laminacion.Id,
                            IdProducto = _idProducto,
                            Peso = decimal.Parse(pPesoDeBobina),
                            CodigoDeBobina = DateTime.Now.ToString("yyyyMMddHHmmssff"),
                            HoraInicio = _horaInicio,
                            HoraFin = _horaFin,
                            Conforme = true,
                            NumeroBobina = _numeroBobina,
                            Ancho = _anchoDeLamina,
                            EspesorLaminaExtremoIzq1 = _muestra1ExtremoIzq,
                            EspesorLaminaCentro1 = _muestra1Cen,
                            EspesorLaminaExtremoDer1 = _muestra1ExtremoDer,
                            EspesorLaminaExtremoIzq2 = _muestra2ExtremoIzq,
                            EspesorLaminaCentro2 = _muestra2Cen,
                            EspesorLaminaExtremoDer2 = _muestra2ExtremoDer,
                            EspesorLaminaExtremoIzq3 = _muestra3ExtremoIzq,
                            EspesorLaminaCentro3 = _muestra3Cen,
                            EspesorLaminaExtremoDer3 = _muestra3ExtremoDer,
                            Usuario = pUsuario
                        };

                        MetodosProduccionBobinaDetalleTemporal.Insertar(_detalle, conZupla);
                    }
                }
                else
                {
                    _laminacion.IdOperador = _idOperador;
                    MetodosProduccionBobinaTemporal.Actualizar(_laminacion, conZupla);

                    List<proProduccionBobinaDetalleTemporal> _detalles = MetodosProduccionBobinaDetalleTemporal.BuscarPorIdProduccionBobinaTemporal(_laminacion.Id, conZupla);

                    if (_detalles.Any(det => det.CodigoDeBobina == _codigoDeBobina))
                    {
                        proProduccionBobinaDetalleTemporal _detalle = _detalles.First(det => det.CodigoDeBobina == _codigoDeBobina);

                        if (_numeroBobina == 0)
                            MetodosProduccionBobinaDetalleTemporal.Borrar(_detalle.CodigoDeBobina, conZupla);
                        else
                        {
                            _detalle.IdProducto = _idProducto;
                            _detalle.Peso = _pesoDeBobina;
                            _detalle.HoraInicio = _horaInicio;
                            _detalle.HoraFin = _horaFin;
                            _detalle.Conforme = true;
                            _detalle.NumeroBobina = _numeroBobina;
                            _detalle.Ancho = _anchoDeLamina;
                            _detalle.EspesorLaminaExtremoIzq1 = _muestra1ExtremoIzq;
                            _detalle.EspesorLaminaCentro1 = _muestra1Cen;
                            _detalle.EspesorLaminaExtremoDer1 = _muestra1ExtremoDer;
                            _detalle.EspesorLaminaExtremoIzq2 = _muestra2ExtremoIzq;
                            _detalle.EspesorLaminaCentro2 = _muestra2Cen;
                            _detalle.EspesorLaminaExtremoDer2 = _muestra2ExtremoDer;
                            _detalle.EspesorLaminaExtremoIzq3 = _muestra3ExtremoIzq;
                            _detalle.EspesorLaminaCentro3 = _muestra3Cen;
                            _detalle.EspesorLaminaExtremoDer3 = _muestra3ExtremoDer;
                            _detalle.Usuario = pUsuario;
                            MetodosProduccionBobinaDetalleTemporal.Actualizar(_detalle, conZupla);
                        }
                    }
                    else
                    {
                        proProduccionBobinaDetalleTemporal _detalle = new proProduccionBobinaDetalleTemporal
                        {
                            IdProduccionBobinaTemporal = _laminacion.Id,
                            IdProducto = _idProducto,
                            Peso = _pesoDeBobina,
                            CodigoDeBobina = DateTime.Now.ToString("yyyyMMddHHmmssff"),
                            Cantidad = 0,
                            HoraInicio = _horaInicio,
                            HoraFin = _horaFin,
                            Conforme = true,
                            NumeroBobina = _numeroBobina,
                            Ancho = _anchoDeLamina,
                            EspesorLaminaExtremoIzq1 = _muestra1ExtremoIzq,
                            EspesorLaminaCentro1 = _muestra1Cen,
                            EspesorLaminaExtremoDer1 = _muestra1ExtremoDer,
                            EspesorLaminaExtremoIzq2 = _muestra2ExtremoIzq,
                            EspesorLaminaCentro2 = _muestra2Cen,
                            EspesorLaminaExtremoDer2 = _muestra2ExtremoDer,
                            EspesorLaminaExtremoIzq3 = _muestra3ExtremoIzq,
                            EspesorLaminaCentro3 = _muestra3Cen,
                            EspesorLaminaExtremoDer3 = _muestra3ExtremoDer,
                            Usuario = pUsuario
                        };
                        MetodosProduccionBobinaDetalleTemporal.Insertar(_detalle, conZupla);
                    }
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarTemperaturasLaminacionDePS(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pNombreDeOperador,
            string pTunelZona1, string pTunelZona2, string pTunelZona3, string pTunelZona4, string pTunelZona5,
            string pPlatoZona1, string pPlatoZona2, string pPlatoZona3, string pPlatoZona4, string pPlatoZona5,
            string pCabezalZona1, string pCabezalZona2, string pCabezalZona3, string pCabezalZona4, string pCabezalZona5,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                int _idOperador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador).First().id;

                decimal? _tunelZona1 = pTunelZona1 != "" ? decimal.Parse(pTunelZona1.Replace('.', ',')) : (decimal?)null;
                decimal? _tunelZona2 = pTunelZona2 != "" ? decimal.Parse(pTunelZona2.Replace('.', ',')) : (decimal?)null;
                decimal? _tunelZona3 = pTunelZona3 != "" ? decimal.Parse(pTunelZona3.Replace('.', ',')) : (decimal?)null;
                decimal? _tunelZona4 = pTunelZona4 != "" ? decimal.Parse(pTunelZona4.Replace('.', ',')) : (decimal?)null;
                decimal? _tunelZona5 = pTunelZona5 != "" ? decimal.Parse(pTunelZona5.Replace('.', ',')) : (decimal?)null;
                decimal? _platoZona1 = pPlatoZona1 != "" ? decimal.Parse(pPlatoZona1.Replace('.', ',')) : (decimal?)null;
                decimal? _platoZona2 = pPlatoZona2 != "" ? decimal.Parse(pPlatoZona2.Replace('.', ',')) : (decimal?)null;
                decimal? _platoZona3 = pPlatoZona3 != "" ? decimal.Parse(pPlatoZona3.Replace('.', ',')) : (decimal?)null;
                decimal? _platoZona4 = pPlatoZona4 != "" ? decimal.Parse(pPlatoZona4.Replace('.', ',')) : (decimal?)null;
                decimal? _platoZona5 = pPlatoZona5 != "" ? decimal.Parse(pPlatoZona5.Replace('.', ',')) : (decimal?)null;
                decimal? _cabezalZona1 = pCabezalZona1 != "" ? decimal.Parse(pCabezalZona1.Replace('.', ',')) : (decimal?)null;
                decimal? _cabezalZona2 = pCabezalZona2 != "" ? decimal.Parse(pCabezalZona2.Replace('.', ',')) : (decimal?)null;
                decimal? _cabezalZona3 = pCabezalZona3 != "" ? decimal.Parse(pCabezalZona3.Replace('.', ',')) : (decimal?)null;
                decimal? _cabezalZona4 = pCabezalZona4 != "" ? decimal.Parse(pCabezalZona4.Replace('.', ',')) : (decimal?)null;
                decimal? _cabezalZona5 = pCabezalZona5 != "" ? decimal.Parse(pCabezalZona5.Replace('.', ',')) : (decimal?)null;

                proTemperaturaLaminadora _temperaturas = MetodosTemperaturaLaminadora.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);

                if (_temperaturas == null)
                {
                    _temperaturas = new proTemperaturaLaminadora
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdLaminadora = _idLaminadora,
                        IdOperador = _idOperador,
                        TunelZona1 = _tunelZona1,
                        TunelZona2 = _tunelZona2,
                        TunelZona3 = _tunelZona3,
                        TunelZona4 = _tunelZona4,
                        TunelZona5 = _tunelZona5,
                        PlatoZona1 = _platoZona1,
                        PlatoZona2 = _platoZona2,
                        PlatoZona3 = _platoZona3,
                        PlatoZona4 = _platoZona4,
                        PlatoZona5 = _platoZona5,
                        CabezalZona1 = _cabezalZona1,
                        CabezalZona2 = _cabezalZona2,
                        CabezalZona3 = _cabezalZona3,
                        CabezalZona4 = _cabezalZona4,
                        CabezalZona5 = _cabezalZona5,
                        Usuario = pUsuario
                    };

                    return MetodosTemperaturaLaminadora.Insertar(_temperaturas, conZupla);
                }
                else
                {
                    _temperaturas.IdOperador = _idOperador;
                    _temperaturas.TunelZona1 = _tunelZona1;
                    _temperaturas.TunelZona2 = _tunelZona2;
                    _temperaturas.TunelZona3 = _tunelZona3;
                    _temperaturas.TunelZona4 = _tunelZona4;
                    _temperaturas.TunelZona5 = _tunelZona5;
                    _temperaturas.PlatoZona1 = _platoZona1;
                    _temperaturas.PlatoZona2 = _platoZona2;
                    _temperaturas.PlatoZona3 = _platoZona3;
                    _temperaturas.PlatoZona4 = _platoZona4;
                    _temperaturas.PlatoZona5 = _platoZona5;
                    _temperaturas.CabezalZona1 = _cabezalZona1;
                    _temperaturas.CabezalZona2 = _cabezalZona2;
                    _temperaturas.CabezalZona3 = _cabezalZona3;
                    _temperaturas.CabezalZona4 = _cabezalZona4;
                    _temperaturas.CabezalZona5 = _cabezalZona5;
                    _temperaturas.Usuario = pUsuario;

                    return MetodosTemperaturaLaminadora.Actualizar(_temperaturas, conZupla);
                }
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarSacosDeColoranteLaminacionDePS(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pSacosDeColorante,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;

                decimal _sacosDeColorante = decimal.Parse(pSacosDeColorante.Replace('.', ','));

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);

                if (_laminacion == null)
                {
                    _laminacion = new proProduccionBobinaTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdLaminadora = _idLaminadora,
                        SacosColorante = _sacosDeColorante,
                        Usuario = pUsuario
                    };

                    return MetodosProduccionBobinaTemporal.Insertar(_laminacion, conZupla);
                }
                else
                {
                    _laminacion.SacosColorante = _sacosDeColorante;

                    return MetodosProduccionBobinaTemporal.Actualizar(_laminacion, conZupla);
                }
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarLoteDeColoranteLaminacionDePS(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pLoteDeColorante,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;

                string _loteColorante = pLoteDeColorante.Replace('.', ',');

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);

                if (_laminacion == null)
                {
                    _laminacion = new proProduccionBobinaTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdLaminadora = _idLaminadora,
                        Usuario = pUsuario
                    };

                    MetodosProduccionBobinaTemporal.Insertar(_laminacion, conZupla);

                    _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);

                    List<proLoteColorante> _lotesColorante = MetodosLoteColorante.BuscarPorIdProduccionBobinaTemporal(_laminacion.Id, conZupla);

                    invLote _lote = MetodosLote.BuscarPorNumero(_loteColorante, conZupla);
                    if (_lote == null)
                    {
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _loteColorante,
                            Usuario = "planta"
                        }, conZupla);

                        _lote = MetodosLote.BuscarPorNumero(_loteColorante, conZupla);
                    }

                    return MetodosLoteColorante.Insertar(new proLoteColorante
                    {
                        IdLote = _lote.Id,
                        CodigoLote = _lote.NumeroLote,
                        IdProduccionBobinaTemporal = _laminacion.Id
                    }, conZupla);
                }
                else
                {
                    List<proLoteColorante> _lotesColorante = MetodosLoteColorante.BuscarPorIdProduccionBobinaTemporal(_laminacion.Id, conZupla);

                    if (!_lotesColorante.Any(lot => lot.CodigoLote == _loteColorante))
                    {
                        invLote _lote = MetodosLote.BuscarPorNumero(_loteColorante, conZupla);
                        if (_lote == null)
                        {
                            MetodosLote.Insertar(new invLote
                            {
                                NumeroLote = _loteColorante,
                                Usuario = "planta"
                            }, conZupla);

                            _lote = MetodosLote.BuscarPorNumero(_loteColorante, conZupla);
                        }

                        return MetodosLoteColorante.Insertar(new proLoteColorante
                        {
                            IdLote = _lote.Id,
                            CodigoLote = _lote.NumeroLote,
                            IdProduccionBobinaTemporal = _laminacion.Id
                        }, conZupla);
                    }
                    return false;
                }
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarLoteDeColoranteLaminacionDePS(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pId,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;

                if (pId != "" && pId != "0")
                    MetodosLoteColorante.Borrar(int.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarLoteDePSLaminacionDePS(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pId,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;

                if (pId != "" && pId != "0")
                    MetodosLotePS.Borrar(int.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarEstibasDePSLaminacionDePS(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pEstibasDePS,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;

                decimal _estibasDePS = decimal.Parse(pEstibasDePS.Replace('.', ','));

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);

                if (_laminacion == null)
                {
                    _laminacion = new proProduccionBobinaTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdLaminadora = _idLaminadora,
                        EstibasSacadas = _estibasDePS,
                        Usuario = pUsuario
                    };

                    return MetodosProduccionBobinaTemporal.Insertar(_laminacion, conZupla);
                }
                else
                {
                    _laminacion.EstibasSacadas = _estibasDePS;

                    return MetodosProduccionBobinaTemporal.Actualizar(_laminacion, conZupla);
                }
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarSacosDePSLaminacionDePS(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pSacosDePS,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;

                decimal _sacosDePS = decimal.Parse(pSacosDePS.Replace('.', ','));

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);

                if (_laminacion == null)
                {
                    _laminacion = new proProduccionBobinaTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdLaminadora = _idLaminadora,
                        SacosUtilizados = _sacosDePS,
                        Usuario = pUsuario
                    };

                    return MetodosProduccionBobinaTemporal.Insertar(_laminacion, conZupla);
                }
                else
                {
                    _laminacion.SacosUtilizados = _sacosDePS;

                    return MetodosProduccionBobinaTemporal.Actualizar(_laminacion, conZupla);
                }
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarEstibasDePSYNumeroDeLoteLaminacionDePS(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pNumeroDeEstibas, string pLoteDePS,
            string pUsuario)
        {
            //throw new Exception("Entró: " + "||" + pFecha + "||" + pCodigoDeTurno + "||" + pCodigoDeLaminadora + "||" + pLoteDePS + "||" + pNumeroDeEstibas);
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;

                string _lotePS = pLoteDePS.Replace('.', ',');
                int _numeroDeEstibas = int.Parse(pNumeroDeEstibas);

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);

                if (_laminacion == null)
                {

                    _laminacion = new proProduccionBobinaTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdLaminadora = _idLaminadora,
                        Usuario = pUsuario
                    };

                    MetodosProduccionBobinaTemporal.Insertar(_laminacion, conZupla);

                    _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);

                    List<proLotePS> _lotesPS = MetodosLotePS.BuscarPorIdProduccionBobinaTemporal(_laminacion.Id, conZupla);

                    invLote _lote = MetodosLote.BuscarPorNumero(_lotePS, conZupla);
                    if (_lote == null)
                    {
                        MetodosLote.Insertar(new invLote
                        {
                            NumeroLote = _lotePS,
                            Usuario = "planta"
                        }, conZupla);

                        _lote = MetodosLote.BuscarPorNumero(_lotePS, conZupla);
                    }

                    return MetodosLotePS.Insertar(new proLotePS
                    {
                        IdLote = _lote.Id,
                        CodigoLote = _lote.NumeroLote,
                        NumeroEstibas = _numeroDeEstibas,
                        IdProduccionBobinaTemporal = _laminacion.Id
                    }, conZupla);
                }
                else
                {

                    List<proLotePS> _lotesColorante = MetodosLotePS.BuscarPorIdProduccionBobinaTemporal(_laminacion.Id, conZupla);

                    if (!_lotesColorante.Any(lot => lot.CodigoLote == _lotePS))
                    {
                        invLote _lote = MetodosLote.BuscarPorNumero(_lotePS, conZupla);
                        if (_lote == null)
                        {
                            MetodosLote.Insertar(new invLote
                            {
                                NumeroLote = _lotePS,
                                Usuario = "planta"
                            }, conZupla);

                            _lote = MetodosLote.BuscarPorNumero(_lotePS, conZupla);
                        }

                        return MetodosLotePS.Insertar(new proLotePS
                        {
                            IdLote = _lote.Id,
                            CodigoLote = _lote.NumeroLote,
                            NumeroEstibas = _numeroDeEstibas,
                            IdProduccionBobinaTemporal = _laminacion.Id
                        }, conZupla);
                    }
                    return false;
                }
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarBobinaDeLaminacionDePS(string pCodigoDeBobina)
        {
            try
            {
                MetodosProduccionBobinaDetalleTemporal.Borrar(pCodigoDeBobina, conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public List<DTOParametroDeLaminadora> ObtenerParametrosDeLaminadora(string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pNombreDeOperador)
        {
            List<DTOParametroDeLaminadora> _parametros = new List<DTOParametroDeLaminadora>();
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                //DateTime _fecha = DateTime.Parse("14/06/2015");
                //int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == "T2").First().Id;
                //int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == "WELEX 01").First().Id;

                List<proParametroLaminadora> _paramterosLaminadora = MetodosParametroLaminadora.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla)
                    .OrderBy(par => par.FechaCreacion).ToList();
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

                _paramterosLaminadora.ForEach(par =>
                    _parametros.Add(new DTOParametroDeLaminadora
                    {
                        Id = par.Id,
                        NumeroDeBobina = par.NumeroBobina.Value,
                        CodigoDeProducto = _productos.Where(pro => pro.Id == par.IdProducto).First().CodigoProducto,
                        VelocidadDePulido = par.VelocidadDePulido.HasValue ? par.VelocidadDePulido.Value : 0,
                        VelocidadDeGoma = par.VelocidadDeGoma.HasValue ? par.VelocidadDeGoma.Value : 0,
                        VelocidadDeBomba = par.VelocidadDeBomba.HasValue ? par.VelocidadDeBomba.Value : 0,
                        PresionDeBomba = par.PresionDeBomba.HasValue ? par.PresionDeBomba.Value : 0,
                        PotenciaDeMotor = par.PotenciaDeMotor.HasValue ? par.PotenciaDeMotor.Value : 0
                    }));

                return _parametros;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return _parametros;
            }

        }

        [OperationContract]
        public List<DTOBobinaDeLaminacionDePS> ObtenerBobinasDeLaminacionDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pNombreDeOperador)
        {
            List<DTOBobinaDeLaminacionDePS> _bobinas = new List<DTOBobinaDeLaminacionDePS>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                //DateTime _fecha = DateTime.Parse("14/06/2015");
                //int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == "T2").First().Id;
                //int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == "WELEX 01").First().Id;

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(
                    _fecha, _idLaminadora, _idTurno, conZupla);
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
                if (_laminacion != null)
                {
                    foreach (proProduccionBobinaDetalleTemporal _detalle in MetodosProduccionBobinaDetalleTemporal.BuscarPorIdProduccionBobinaTemporal(_laminacion.Id, conZupla))
                    {
                        _bobinas.Add(new DTOBobinaDeLaminacionDePS
                        {
                            NumeroDeBobina = _detalle.NumeroBobina,
                            CodigoDeProducto = _productos.Where(pro => pro.Id == _detalle.IdProducto).First().CodigoProducto,
                            HoraInicio = _detalle.HoraInicio.ToString(@"hh\:mm"),
                            HoraFin = _detalle.HoraFin.ToString(@"hh\:mm"),
                            AnchoDeLamina = _detalle.Ancho.Value,
                            PesoDeBobina = _detalle.Peso,
                            Muestra1EspesorDeLaminaExtremoIzq = _detalle.EspesorLaminaExtremoIzq1,
                            Muestra1EspesorDeLaminaCentro = _detalle.EspesorLaminaCentro1,
                            Muestra1EspesorDeLaminaExtremoDer = _detalle.EspesorLaminaExtremoDer1,
                            Muestra2EspesorDeLaminaExtremoIzq = _detalle.EspesorLaminaExtremoIzq2,
                            Muestra2EspesorDeLaminaCentro = _detalle.EspesorLaminaCentro2,
                            Muestra2EspesorDeLaminaExtremoDer = _detalle.EspesorLaminaExtremoDer2,
                            Muestra3EspesorDeLaminaExtremoIzq = _detalle.EspesorLaminaExtremoIzq3,
                            Muestra3EspesorDeLaminaCentro = _detalle.EspesorLaminaCentro3,
                            Muestra3EspesorDeLaminaExtremoDer = _detalle.EspesorLaminaExtremoDer3,
                            CodigoDeBobina = _detalle.CodigoDeBobina
                        });
                    }
                }
                return _bobinas.OrderBy(bob => bob.HoraInicio).ThenBy(bob => bob.NumeroDeBobina).ToList();
                //return _bobinas.OrderBy(bob => bob.NumeroDeBobina).ToList();

            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return _bobinas;
            }

        }

        [OperationContract]
        public List<DTOBobinaDeLaminacionDePS> ObtenerBobinasDeSupervisorDePS(string pFecha, string pCodigoDeTurno)
        {
            List<DTOBobinaDeLaminacionDePS> _bobinas = new List<DTOBobinaDeLaminacionDePS>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;

                List<proProduccionBobinaTemporal> _laminacionDelTurno = new List<proProduccionBobinaTemporal>();
                _laminacionDelTurno.Add(MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, 3, _idTurno, conZupla));
                _laminacionDelTurno.Add(MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, 4, _idTurno, conZupla));
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
                if (_laminacionDelTurno.Count > 0)
                {
                    foreach (proProduccionBobinaTemporal _laminacion in _laminacionDelTurno)
                    {
                        if (_laminacion == null)
                            continue;

                        List<proProduccionBobinaDetalleTemporal> _detalles = MetodosProduccionBobinaDetalleTemporal.BuscarPorIdProduccionBobinaTemporal(_laminacion.Id, conZupla);
                        foreach (proProduccionBobinaDetalleTemporal _detalle in _detalles)
                        {
                            _bobinas.Add(new DTOBobinaDeLaminacionDePS
                            {
                                NumeroDeBobina = _detalle.NumeroBobina,
                                CodigoDeProducto = _productos.Where(pro => pro.Id == _detalle.IdProducto).First().CodigoProducto,
                                HoraInicio = _detalle.HoraInicio.ToString(@"hh\:mm"),
                                HoraFin = _detalle.HoraFin.ToString(@"hh\:mm"),
                                AnchoDeLamina = _detalle.Ancho.Value,
                                PesoDeBobina = _detalle.Peso,
                                Muestra1EspesorDeLaminaExtremoIzq = _detalle.EspesorLaminaExtremoIzq1,
                                Muestra1EspesorDeLaminaCentro = _detalle.EspesorLaminaCentro1,
                                Muestra1EspesorDeLaminaExtremoDer = _detalle.EspesorLaminaExtremoDer1,
                                Muestra2EspesorDeLaminaExtremoIzq = _detalle.EspesorLaminaExtremoIzq2,
                                Muestra2EspesorDeLaminaCentro = _detalle.EspesorLaminaCentro2,
                                Muestra2EspesorDeLaminaExtremoDer = _detalle.EspesorLaminaExtremoDer2,
                                Muestra3EspesorDeLaminaExtremoIzq = _detalle.EspesorLaminaExtremoIzq3,
                                Muestra3EspesorDeLaminaCentro = _detalle.EspesorLaminaCentro3,
                                Muestra3EspesorDeLaminaExtremoDer = _detalle.EspesorLaminaExtremoDer3,
                                CodigoDeBobina = _detalle.CodigoDeBobina
                            });
                        }
                    }
                }
                return _bobinas.OrderBy(bob => bob.HoraInicio).ThenBy(bob => bob.NumeroDeBobina).ToList();
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));
                //Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Split(new string[] { " en " }, StringSplitOptions.None).Last());

                return _bobinas;
            }

        }

        [OperationContract]
        public DTOBobinaDeLaminacionDePS ObtenerMuestrasDeBobinaDeLaminacionDePS(string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pNombreDeOperador,
            string pNumeroDeBobina)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                int _numeroDeBobina = int.Parse(pNumeroDeBobina);
                //DateTime _fecha = DateTime.Parse("14/06/2015");
                //int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == "T2").First().Id;
                //int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == "WELEX 01").First().Id;

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(
                    _fecha, _idLaminadora, _idTurno, conZupla);
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);

                proProduccionBobinaDetalleTemporal _detalle = MetodosProduccionBobinaDetalleTemporal.BuscarPorIdProduccionBobinaTemporal(_laminacion.Id, conZupla)
                    .Where(det => det.NumeroBobina == _numeroDeBobina).First();

                //throw new Exception("Entró: " + _detalle.NumeroBobina.ToString());

                return new DTOBobinaDeLaminacionDePS
                {
                    NumeroDeBobina = int.Parse(pNumeroDeBobina),
                    Muestra1EspesorDeLaminaExtremoIzq = _detalle.EspesorLaminaExtremoIzq1,
                    Muestra1EspesorDeLaminaCentro = _detalle.EspesorLaminaCentro1,
                    Muestra1EspesorDeLaminaExtremoDer = _detalle.EspesorLaminaExtremoDer1,
                    Muestra2EspesorDeLaminaExtremoIzq = _detalle.EspesorLaminaExtremoIzq2,
                    Muestra2EspesorDeLaminaCentro = _detalle.EspesorLaminaCentro2,
                    Muestra2EspesorDeLaminaExtremoDer = _detalle.EspesorLaminaExtremoDer2,
                    Muestra3EspesorDeLaminaExtremoIzq = _detalle.EspesorLaminaExtremoIzq3,
                    Muestra3EspesorDeLaminaCentro = _detalle.EspesorLaminaCentro3,
                    Muestra3EspesorDeLaminaExtremoDer = _detalle.EspesorLaminaExtremoDer3
                };
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new DTOBobinaDeLaminacionDePS();
            }

        }

        [OperationContract]
        public DTOTemperaturasDeLaminadora ObtenerTemperaturasDeLaminacionDePS(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pNombreDeOperador)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                //DateTime _fecha = DateTime.Parse("14/06/2015");
                //int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == "T2").First().Id;
                //int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == "WELEX 01").First().Id;

                proTemperaturaLaminadora _temperaturas = MetodosTemperaturaLaminadora.BuscarPorFechaLaminadoraTurno(
                    _fecha, _idLaminadora, _idTurno, conZupla);

                if (_temperaturas != null)
                {
                    return new DTOTemperaturasDeLaminadora
                    {
                        TunelZona1 = _temperaturas.TunelZona1,
                        TunelZona2 = _temperaturas.TunelZona2,
                        TunelZona3 = _temperaturas.TunelZona3,
                        TunelZona4 = _temperaturas.TunelZona4,
                        TunelZona5 = _temperaturas.TunelZona5,
                        PlatoZona1 = _temperaturas.PlatoZona1,
                        PlatoZona2 = _temperaturas.PlatoZona2,
                        PlatoZona3 = _temperaturas.PlatoZona3,
                        PlatoZona4 = _temperaturas.PlatoZona4,
                        PlatoZona5 = _temperaturas.PlatoZona5,
                        CabezalZona1 = _temperaturas.CabezalZona1,
                        CabezalZona2 = _temperaturas.CabezalZona2,
                        CabezalZona3 = _temperaturas.CabezalZona3,
                        CabezalZona4 = _temperaturas.CabezalZona4,
                        CabezalZona5 = _temperaturas.CabezalZona5,
                    };
                }
                else
                    return new DTOTemperaturasDeLaminadora();
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new DTOTemperaturasDeLaminadora();
            }

        }

        [OperationContract]
        public DTOSacosEstibasDeLaminacion ObtenerSacosEstibasDeLaminacionDePS(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pNombreDeOperador)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                //DateTime _fecha = DateTime.Parse("14/06/2015");
                //int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == "T2").First().Id;
                //int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == "WELEX 01").First().Id;

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(
                    _fecha, _idLaminadora, _idTurno, conZupla);

                if (_laminacion != null)
                {
                    return new DTOSacosEstibasDeLaminacion
                    {
                        SacosDeColorante = _laminacion.SacosColorante,
                        EstibasDePS = _laminacion.EstibasSacadas,
                        SacosDePS = _laminacion.SacosUtilizados
                    };
                }
                else
                    return new DTOSacosEstibasDeLaminacion();
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new DTOSacosEstibasDeLaminacion();
            }

        }

        [OperationContract]
        public List<DTOLotesColoranteYPSDeLaminacionDePS> ObtenerLotesColoranteYPSDeLaminacionDePS(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pNombreDeOperador)
        {
            List<DTOLotesColoranteYPSDeLaminacionDePS> _lotes = new List<DTOLotesColoranteYPSDeLaminacionDePS>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                //DateTime _fecha = DateTime.Parse("14/06/2015");
                //int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == "T2").First().Id;
                //int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == "WELEX 01").First().Id;

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(
                    _fecha, _idLaminadora, _idTurno, conZupla);

                if (_laminacion != null)
                {
                    List<proLoteColorante> _colorantes = MetodosLoteColorante.BuscarPorIdProduccionBobinaTemporal(_laminacion.Id, conZupla);
                    foreach (proLoteColorante _colorante in _colorantes)
                    {
                        _lotes.Add(new DTOLotesColoranteYPSDeLaminacionDePS
                        {
                            Id = _colorante.Id,
                            LoteDeColorante = _colorante.CodigoLote
                        });
                    }

                    List<proLotePS> _lotesPS = MetodosLotePS.BuscarPorIdProduccionBobinaTemporal(_laminacion.Id, conZupla);
                    foreach (proLotePS _ps in _lotesPS)
                    {
                        _lotes.Add(new DTOLotesColoranteYPSDeLaminacionDePS
                        {
                            Id = _ps.Id,
                            EstibasDePS = _ps.NumeroEstibas,
                            LoteDePS = _ps.CodigoLote
                        });
                    }
                }
                return _lotes;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return _lotes;
            }
        }
    }
}