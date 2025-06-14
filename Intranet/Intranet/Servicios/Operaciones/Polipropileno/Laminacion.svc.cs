using Aplicacion.Produccion;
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
using Transversal.DTOs.Operaciones.Polipropileno.Laminacion;
using Transversal.DTOs.Operaciones.Polipropileno.Termoformado;
using Transversal.Enums;
using Transversal.Utilidades;

namespace Servicios.Operaciones.Polipropileno
{
    [ServiceContract]
    public partial class Laminacion
    {
        private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        #region Desperdicio
        [OperationContract]
        public bool ActualizarDesperdicioDeLaminacionDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora,
            string pNombreDeOperador1, string pNombreDeOperador2, string pNombreDeOperador3,
            string pNumero, string pPeso,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;

                List<proDesperdicio> _bobinas = MetodosDesperdicio.BuscarPorFechaLaminadoraTurno(
                    _fecha, _idLaminadora, _idTurno, conZupla);

                if (_bobinas.Count == 0 || !_bobinas.Any(bob => bob.NumeroDeTorta.ToString() == pNumero))
                {
                    MetodosDesperdicio.Insertar(new proDesperdicio
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdLaminadora = _idLaminadora,
                        IdOperador = _idOperador1,
                        IdOperador2 = _idOperador2,
                        IdOperador3 = _idOperador3,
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
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public List<DTODesperdicioDeLaminacionDePP> ObtenerDesperdicioDeLaminacionDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora)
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
                        Operador2 = bob.IdOperador2.HasValue ? _trabajdores.Where(tra => tra.id == bob.IdOperador2.Value).First().Nombre : "",
                        Operador3 = bob.IdOperador3.HasValue ? _trabajdores.Where(tra => tra.id == bob.IdOperador3.Value).First().Nombre : ""
                    }));

                return _dtoDesperdicio;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTODesperdicioDeLaminacionDePP>();
            }
        }

        [OperationContract]
        public bool BorrarDesperdicioDeLaminacionDePP(string pId)
        {
            try
            {
                MetodosDesperdicio.Borrar(int.Parse(pId), conZupla);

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
        public bool ActualizarProporcionDeMateriaPrima(string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora,
            string pNombreDeOperador1, string pNombreDeOperador2, string pNombreDeOperador3, string pMolido, string pVirgen, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);
                if (_laminacion == null)
                {
                    _laminacion = new proProduccionBobinaTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdLaminadora = _idLaminadora,
                        IdOperador = _idOperador1,
                        IdOperador2 = _idOperador2,
                        IdOperador3 = _idOperador3,
                        Molido = decimal.Parse(pMolido),
                        Virgen = decimal.Parse(pVirgen),
                        Usuario = pUsuario
                    };
                    MetodosProduccionBobinaTemporal.Insertar(_laminacion, conZupla);
                }
                else
                {
                    _laminacion.Fecha = _fecha;
                    _laminacion.IdTurno = _idTurno;
                    _laminacion.IdLaminadora = _idLaminadora;
                    _laminacion.IdOperador = _idOperador1;
                    _laminacion.IdOperador2 = _idOperador2;
                    _laminacion.IdOperador3 = _idOperador3;
                    _laminacion.Molido = decimal.Parse(pMolido);
                    _laminacion.Virgen = decimal.Parse(pVirgen);
                    _laminacion.Usuario = pUsuario;

                    MetodosProduccionBobinaTemporal.Actualizar(_laminacion, conZupla);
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
        public bool ActualizarTipoDeMateriaPrima(string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora,
            string pNombreDeOperador1, string pNombreDeOperador2, string pNombreDeOperador3, string pCodigoDeTipoDeMateriaPrima, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;
                int _idTipoMateriaPrima = MetodosTipoMateriaPrima.BuscarPorCodigo(pCodigoDeTipoDeMateriaPrima, conZupla).Id;

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);
                if (_laminacion == null)
                {
                    _laminacion = new proProduccionBobinaTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdLaminadora = _idLaminadora,
                        IdOperador = _idOperador1,
                        IdOperador2 = _idOperador2,
                        IdOperador3 = _idOperador3,
                        IdTipoMateriaPrima = _idTipoMateriaPrima,
                        Usuario = pUsuario
                    };
                    MetodosProduccionBobinaTemporal.Insertar(_laminacion, conZupla);
                }
                else
                {
                    _laminacion.Fecha = _fecha;
                    _laminacion.IdTurno = _idTurno;
                    _laminacion.IdLaminadora = _idLaminadora;
                    _laminacion.IdOperador = _idOperador1;
                    _laminacion.IdOperador2 = _idOperador2;
                    _laminacion.IdOperador3 = _idOperador3;
                    _laminacion.IdTipoMateriaPrima = _idTipoMateriaPrima;
                    _laminacion.Usuario = pUsuario;

                    MetodosProduccionBobinaTemporal.Actualizar(_laminacion, conZupla);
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
        public bool ActualizarMateriaPrimaLoteDeLaminacionDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora,
            string pNombreDeOperador1, string pNombreDeOperador2, string pNombreDeOperador3, string pLote, string pSacosPorcentaje, string pId, string pUsuario)
        {
            try
            {
                int _id = pId == "" ? 0 : int.Parse(pId);
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);

                invLote _lote = MetodosLote.BuscarPorNumero(pLote, conZupla);
                if (_lote == null)
                {
                    MetodosLote.Insertar(new invLote
                    {
                        NumeroLote = pLote,
                        Usuario = pUsuario
                    }, conZupla);

                    _lote = MetodosLote.BuscarPorNumero(pLote, conZupla);
                }

                if (_laminacion == null)
                {
                    _laminacion = new proProduccionBobinaTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdLaminadora = _idLaminadora,
                        IdOperador = _idOperador1,
                        IdOperador2 = _idOperador2,
                        IdOperador3 = _idOperador3,
                        IdTipoMateriaPrima = _laminacion.IdTipoMateriaPrima,
                        Usuario = pUsuario
                    };
                    MetodosProduccionBobinaTemporal.Insertar(_laminacion, conZupla);

                    _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);

                    proProduccionBobinasMateriaPrima _loteMateriaPrima = new proProduccionBobinasMateriaPrima();
                    _loteMateriaPrima.IdProduccionBobinaTemporal = _laminacion.Id;
                    _loteMateriaPrima.Sacos = decimal.Parse(pSacosPorcentaje);
                    _loteMateriaPrima.IdLote = _lote.Id;
                    _loteMateriaPrima.NumeroDeLote = _lote.NumeroLote;
                    _loteMateriaPrima.IdMateriaPrima = _laminacion.IdTipoMateriaPrima;

                    MetodosProduccionBobinasMateriaPrima.Insertar(_loteMateriaPrima, conZupla);
                }
                else
                {
                    _laminacion.IdOperador = _idOperador1;
                    _laminacion.IdOperador2 = _idOperador2;
                    _laminacion.IdOperador3 = _idOperador3;
                    _laminacion.IdTipoMateriaPrima = _laminacion.IdTipoMateriaPrima;
                    _laminacion.Usuario = pUsuario;

                    MetodosProduccionBobinaTemporal.Actualizar(_laminacion, conZupla);

                    proProduccionBobinasMateriaPrima _loteMateriaPrima = new proProduccionBobinasMateriaPrima();
                    _loteMateriaPrima.IdProduccionBobinaTemporal = _laminacion.Id;
                    _loteMateriaPrima.Sacos = decimal.Parse(pSacosPorcentaje);
                    _loteMateriaPrima.IdLote = _lote.Id;
                    _loteMateriaPrima.NumeroDeLote = _lote.NumeroLote;
                    _loteMateriaPrima.IdMateriaPrima = _laminacion.IdTipoMateriaPrima;

                    if (_id <= 0)
                        MetodosProduccionBobinasMateriaPrima.Insertar(_loteMateriaPrima, conZupla);
                    else
                    {
                        _loteMateriaPrima.Id = _id;
                        MetodosProduccionBobinasMateriaPrima.Actualizar(_loteMateriaPrima, conZupla);
                    }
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
        public bool ActualizarBobinaLaminacionDePP(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pNombreDeOperador1, string pNombreDeOperador2, string pNombreDeOperador3,
            string pNumeroDeBobina, string pCodigoDeProducto, string pHoraInicio, string pHoraFin,
            string pEspesor1, string pEspesor2, string pEspesor3, string pEspesor4,
            string pAnchoDeLamina, string pVelocidad, string pDiametro, string pTiempoDeFabricacion, string pPNC, string pCodigoDeBobina,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;
                int _idProducto = MetodosProducto.BuscarPorCodigo(pCodigoDeProducto, conZupla).Id;
                int _numeroBobina = int.Parse(pNumeroDeBobina);
                TimeSpan _horaInicio = TimeSpan.Parse(pHoraInicio);
                TimeSpan _horaFin = TimeSpan.Parse(pHoraFin);
                decimal _espesor1 = decimal.Parse(pEspesor1.Replace('.', ','));
                decimal _espesor2 = decimal.Parse(pEspesor2.Replace('.', ','));
                decimal? _espesor3 = pEspesor3 != "" ? decimal.Parse(pEspesor3.Replace('.', ',')) : (decimal?)null;
                decimal? _espesor4 = pEspesor4 != "" ? decimal.Parse(pEspesor4.Replace('.', ',')) : (decimal?)null;
                decimal _anchoDeLamina = decimal.Parse(pAnchoDeLamina.Replace('.', ','));
                decimal _velocidad = decimal.Parse(pVelocidad.Replace('.', ','));
                decimal _diametro = decimal.Parse(pDiametro.Replace('.', ','));
                decimal _tiempoDeFabricacion = (decimal)TimeSpan.Parse(pTiempoDeFabricacion).TotalMinutes;
                bool _pnc = pPNC.ToLower() == "true";
                
                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);

                if (_laminacion == null)
                {
                    _laminacion = new proProduccionBobinaTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdLaminadora = _idLaminadora,
                        IdOperador = _idOperador1,
                        IdOperador2 = _idOperador2,
                        IdOperador3 = _idOperador3,
                        Usuario = pUsuario
                    };

                    if (MetodosProduccionBobinaTemporal.Insertar(_laminacion, conZupla))
                    {
                        _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);

                        int _horaDeFinalizacion = _horaInicio.Hours + _horaFin.Hours;

                        proProduccionBobinaDetalleTemporal _detalle = new proProduccionBobinaDetalleTemporal
                        {
                            IdProduccionBobinaTemporal = _laminacion.Id,
                            CodigoDeBobina = DateTime.Now.ToString("yyyyMMddHHmmssff"),
                            NumeroBobina = _numeroBobina,
                            IdProducto = _idProducto,
                            HoraInicio = _horaInicio,
                            HoraFin = _horaFin,
                            EspesorLamina1 = _espesor1,
                            EspesorLamina2 = _espesor2,
                            EspesorLamina3 = _espesor3,
                            EspesorLamina4 = _espesor4,
                            Ancho = _anchoDeLamina,
                            VelocidadPromedio = _velocidad,
                            Diametro = _diametro,
                            TiempoFabricacion = _tiempoDeFabricacion,
                            PNC = _pnc,
                            Peso = ServicioProLaminacion.CalcularPesoBobinaPP(_diametro, _anchoDeLamina),
                            Usuario = pUsuario
                        };
                        MetodosProduccionBobinaDetalleTemporal.Insertar(_detalle, conZupla);
                    }
                }
                else
                {
                    _laminacion.IdOperador = _idOperador1;
                    _laminacion.IdOperador2 = _idOperador2;
                    _laminacion.IdOperador3 = _idOperador3;

                    MetodosProduccionBobinaTemporal.Actualizar(_laminacion, conZupla);

                    List<proProduccionBobinaDetalleTemporal> _detalles = MetodosProduccionBobinaDetalleTemporal.BuscarPorIdProduccionBobinaTemporal(_laminacion.Id, conZupla);
                    if (_detalles.Any(det => det.CodigoDeBobina == pCodigoDeBobina))
                    {
                        proProduccionBobinaDetalleTemporal _detalle = _detalles.First(det => det.CodigoDeBobina == pCodigoDeBobina);
                        _detalle.IdProduccionBobinaTemporal = _laminacion.Id;
                        _detalle.NumeroBobina = _numeroBobina;
                        _detalle.IdProducto = _idProducto;
                        _detalle.HoraInicio = _horaInicio;
                        _detalle.HoraFin = _horaFin;
                        _detalle.EspesorLamina1 = _espesor1;
                        _detalle.EspesorLamina2 = _espesor2;
                        _detalle.EspesorLamina3 = _espesor3;
                        _detalle.EspesorLamina4 = _espesor4;
                        _detalle.Ancho = _anchoDeLamina;
                        _detalle.VelocidadPromedio = _velocidad;
                        _detalle.Diametro = _diametro;
                        _detalle.TiempoFabricacion = _tiempoDeFabricacion;
                        _detalle.PNC = _pnc;
                        _detalle.Peso = ServicioProLaminacion.CalcularPesoBobinaPP(_diametro, _anchoDeLamina);
                        _detalle.Usuario = pUsuario;

                        MetodosProduccionBobinaDetalleTemporal.Actualizar(_detalle, conZupla);
                    }
                    else
                    {
                        proProduccionBobinaDetalleTemporal _detalle = new proProduccionBobinaDetalleTemporal
                        {
                            CodigoDeBobina = DateTime.Now.ToString("yyyyMMddHHmmssff"),
                            IdProduccionBobinaTemporal = _laminacion.Id,
                            NumeroBobina = _numeroBobina,
                            IdProducto = _idProducto,
                            HoraInicio = _horaInicio,
                            HoraFin = _horaFin,
                            EspesorLamina1 = _espesor1,
                            EspesorLamina2 = _espesor2,
                            EspesorLamina3 = _espesor3,
                            EspesorLamina4 = _espesor4,
                            Ancho = _anchoDeLamina,
                            VelocidadPromedio = _velocidad,
                            Diametro = _diametro,
                            TiempoFabricacion = _tiempoDeFabricacion,
                            PNC = _pnc,
                            Peso = ServicioProLaminacion.CalcularPesoBobinaPP(_diametro, _anchoDeLamina),
                            Usuario = pUsuario
                        };
                        MetodosProduccionBobinaDetalleTemporal.Insertar(_detalle, conZupla);
                    }
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno/", "Laminacion.svc", exp.Message, exp.StackTrace);
                //Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno/", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarControlDeTemperaturaDeLaminacionDePP(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pNombreDeOperador1, string pNombreDeOperador2, string pNombreDeOperador3,
            string pEntrada, string pCilindro, string pFiltro, string pBomba, string pCabezal, string pLabioTobera, string pCilindro1, string pCilindro2, string pCilindro3,
            string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;
                decimal? _cilindro1 = pCilindro1 != "" ? decimal.Parse(pCilindro1) : (decimal?)null;
                decimal? _cilindro2 = pCilindro2 != "" ? decimal.Parse(pCilindro2) : (decimal?)null;
                decimal? _cilindro3 = pCilindro3 != "" ? decimal.Parse(pCilindro3) : (decimal?)null;

                proParametroLaminadora _parametros = MetodosParametroLaminadora.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla).FirstOrDefault();

                if (_parametros == null)
                {
                    _parametros = new proParametroLaminadora();
                    _parametros.Fecha = _fecha;
                    _parametros.IdTurno = _idTurno;
                    _parametros.IdLaminadora = _idLaminadora;

                    _parametros.Entrada = pEntrada;
                    _parametros.Cilindro = pCilindro;
                    _parametros.Filtro = pFiltro;
                    _parametros.Bomba = pBomba;
                    _parametros.Cabezal = pCabezal;
                    _parametros.LabioTobera = pLabioTobera;
                    _parametros.Cilindro1 = _cilindro1;
                    _parametros.Cilindro2 = _cilindro2;
                    _parametros.Cilindro3 = _cilindro3;
                    _parametros.Usuario = pUsuario;


                    if (MetodosParametroLaminadora.Insertar(_parametros, conZupla))
                    {

                    }
                }
                else
                {
                    _parametros.Entrada = pEntrada;
                    _parametros.Cilindro = pCilindro;
                    _parametros.Filtro = pFiltro;
                    _parametros.Bomba = pBomba;
                    _parametros.Cabezal = pCabezal;
                    _parametros.LabioTobera = pLabioTobera;
                    _parametros.Cilindro1 = _cilindro1;
                    _parametros.Cilindro2 = _cilindro2;
                    _parametros.Cilindro3 = _cilindro3;
                    _parametros.Usuario = pUsuario;
                    _parametros.Usuario = pUsuario;

                    MetodosParametroLaminadora.Actualizar(_parametros, conZupla);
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
        public bool ActualizarObservacionDeLaminacionDePP(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora, string pNombreDeOperador1, string pNombreDeOperador2, string pNombreDeOperador3,
            string pObservacion, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(_fecha, _idLaminadora, _idTurno, conZupla);
                if (_laminacion == null)
                {
                    _laminacion = new proProduccionBobinaTemporal
                    {
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdLaminadora = _idLaminadora,
                        IdOperador = _idOperador1,
                        IdOperador2 = _idOperador2,
                        IdOperador3 = _idOperador3,
                        Observacion = pObservacion,
                        Usuario = pUsuario
                    };
                    MetodosProduccionBobinaTemporal.Insertar(_laminacion, conZupla);
                }
                else
                {
                    _laminacion.Fecha = _fecha;
                    _laminacion.IdTurno = _idTurno;
                    _laminacion.IdLaminadora = _idLaminadora;
                    _laminacion.IdOperador = _idOperador1;
                    _laminacion.IdOperador2 = _idOperador2;
                    _laminacion.IdOperador3 = _idOperador3;
                    _laminacion.Observacion = pObservacion;
                    _laminacion.Usuario = pUsuario;

                    MetodosProduccionBobinaTemporal.Actualizar(_laminacion, conZupla);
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
        public DTOMolidoVirgenYTipoDeMateriaPrimaDeLaminacionDePP ObtenerMolidoVirgenTipoDeMateriaPrimaYObservacionDeLaminacionDePP(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                /*int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;*/
                List<rrhhTrabajador> _trabajdores = MetodosTrabajador.ObtenerTodos(conZupla);
                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(
                    _fecha, _idLaminadora, _idTurno, conZupla);

                if (_laminacion != null)
                {
                    return new DTOMolidoVirgenYTipoDeMateriaPrimaDeLaminacionDePP
                    {
                        Molido = _laminacion.Molido.HasValue ? _laminacion.Molido.Value : 0,
                        Virgen = _laminacion.Virgen.HasValue ? _laminacion.Virgen.Value : 0,
                        CodigoTipoDeMateriaPrima = _laminacion.IdTipoMateriaPrima.HasValue ? MetodosTipoMateriaPrima.Buscar(_laminacion.IdTipoMateriaPrima.Value, conZupla).CodigoTipoMateriaPrima : "",
                        Observacion = _laminacion.Observacion,
                        Operador1 = _trabajdores.Where(tra => tra.id == _laminacion.IdOperador).First().Nombre,
                        Operador2 = _laminacion.IdOperador2.HasValue ? _trabajdores.Where(tra => tra.id == _laminacion.IdOperador2.Value).First().Nombre : "...",
                        Operador3 = _laminacion.IdOperador3.HasValue ? _trabajdores.Where(tra => tra.id == _laminacion.IdOperador3.Value).First().Nombre : "..."
                    };
                }
                return new DTOMolidoVirgenYTipoDeMateriaPrimaDeLaminacionDePP();
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno/Laminación", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new DTOMolidoVirgenYTipoDeMateriaPrimaDeLaminacionDePP();
            }
        }

        [OperationContract]
        public List<DTOLotesDeMateriaPrimaDeLaminacionDePP> ObtenerLotesMateriaPrimaDeLaminacionDePP(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora)
        {
            List<DTOLotesDeMateriaPrimaDeLaminacionDePP> _lotes = new List<DTOLotesDeMateriaPrimaDeLaminacionDePP>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
                /*int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;*/

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(
                    _fecha, _idLaminadora, _idTurno, conZupla);

                if (_laminacion != null)
                {
                    List<proProduccionBobinasMateriaPrima> _materiaPrima = MetodosProduccionBobinasMateriaPrima.BuscarPorIdProduccionBobinaTempral(_laminacion.Id, conZupla);

                    foreach (proProduccionBobinasMateriaPrima _lote in _materiaPrima)
                    {
                        _lotes.Add(new DTOLotesDeMateriaPrimaDeLaminacionDePP
                        {
                            NumeroDeLote = _lote.NumeroDeLote,
                            SacosPorcentaje = _lote.Sacos.Value,
                            Id = _lote.Id,
                            Operador1 = _trabajadores.First(tra => tra.id == _laminacion.IdOperador).Nombre,
                            Operador2 = _laminacion.IdOperador2.HasValue ? _trabajadores.First(tra => tra.id == _laminacion.IdOperador2.Value).Nombre : "",
                            Operador3 = _laminacion.IdOperador3.HasValue ? _trabajadores.First(tra => tra.id == _laminacion.IdOperador3.Value).Nombre : "",
                        });
                    }
                }
                return _lotes;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno/Laminación", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return null;
            }
        }

        [OperationContract]
        public List<DTOBobinaDeLaminacionDePP> ObtenerBobinasDeLaminacionDePP(string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora)
        {
            List<DTOBobinaDeLaminacionDePP> _bobinas = new List<DTOBobinaDeLaminacionDePP>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                /*int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;*/

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(
                    _fecha, _idLaminadora, _idTurno, conZupla);
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
                if (_laminacion != null)
                {
                    foreach (proProduccionBobinaDetalleTemporal _detalle in MetodosProduccionBobinaDetalleTemporal.BuscarPorIdProduccionBobinaTemporal(_laminacion.Id, conZupla))
                    {
                        DTOBobinaDeLaminacionDePP _bobina = new DTOBobinaDeLaminacionDePP();
                        _bobina.NumeroDeBobina = _detalle.NumeroBobina;
                        _bobina.CodigoDeProducto = _productos.Where(pro => pro.Id == _detalle.IdProducto).First().CodigoProducto;
                        _bobina.HoraInicio = _detalle.HoraInicio.ToString("hh") + ":" + _detalle.HoraInicio.ToString("mm");
                        _bobina.HoraFin = _detalle.HoraFin.ToString("hh") + ":" + _detalle.HoraFin.ToString("mm");
                        _bobina.Espesor1 = _detalle.EspesorLamina1;
                        _bobina.Espesor2 = _detalle.EspesorLamina2;
                        _bobina.Espesor3 = _detalle.EspesorLamina3;
                        _bobina.Espesor4 = _detalle.EspesorLamina4;
                        _bobina.AnchoDeLamina = _detalle.Ancho.Value;
                        _bobina.VelocidadPromedio = _detalle.VelocidadPromedio.Value;
                        _bobina.Diametro = _detalle.Diametro.Value;
                        _bobina.TiempoDeFabricacion = TimeSpan.FromMinutes((double)_detalle.TiempoFabricacion.Value).ToString().Substring(0, 5);
                        _bobina.PNC = _detalle.PNC;
                        _bobina.CodigoDeBobina = _detalle.CodigoDeBobina;

                        _bobinas.Add(_bobina);
                    }
                }
                return _bobinas.OrderBy(bob => bob.NumeroDeBobina).ToList();

            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno/Laminación", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                _bobinas.Clear();
                return _bobinas;
            }

        }

        [OperationContract]
        public List<DTOBobinaDeLaminacionDePP> ObtenerBobinasDeSupervisorDePP(string pFecha, string pCodigoDeTurno)
        {
            List<DTOBobinaDeLaminacionDePP> _bobinas = new List<DTOBobinaDeLaminacionDePP>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;

                proProduccionBobinaTemporal _laminacion = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(
                    _fecha, 5, _idTurno, conZupla);
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
                if (_laminacion != null)
                {
                    foreach (proProduccionBobinaDetalleTemporal _detalle in MetodosProduccionBobinaDetalleTemporal.BuscarPorIdProduccionBobinaTemporal(_laminacion.Id, conZupla))
                    {
                        DTOBobinaDeLaminacionDePP _bobina = new DTOBobinaDeLaminacionDePP();

                        _bobina.NumeroDeBobina = _detalle.NumeroBobina;
                        _bobina.CodigoDeProducto = _productos.Where(pro => pro.Id == _detalle.IdProducto).First().CodigoProducto;
                        _bobina.HoraInicio = _detalle.HoraInicio.Hours.ToString() + ":" + _detalle.HoraInicio.Minutes.ToString();
                        _bobina.HoraFin = _detalle.HoraFin.Hours.ToString() + ":" + _detalle.HoraFin.Minutes.ToString();
                        _bobina.Espesor1 = _detalle.EspesorLamina1;
                        _bobina.Espesor2 = _detalle.EspesorLamina2;
                        _bobina.Espesor3 = _detalle.EspesorLamina3;
                        _bobina.Espesor4 = _detalle.EspesorLamina4;
                        _bobina.AnchoDeLamina = _detalle.Ancho.Value;
                        _bobina.VelocidadPromedio = _detalle.VelocidadPromedio.Value;
                        _bobina.Diametro = _detalle.Diametro.Value;
                        _bobina.TiempoDeFabricacion = TimeSpan.FromMinutes((double)_detalle.TiempoFabricacion.Value).ToString("hh") + ":" + TimeSpan.FromMinutes((double)_detalle.TiempoFabricacion.Value).ToString("mm");
                        _bobina.PNC = _detalle.PNC;

                        _bobinas.Add(_bobina);
                    }
                }
                return _bobinas.OrderBy(bob => bob.NumeroDeBobina).ToList();

            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno/Laminación", "Laminacion.svc",
                    exp.Message,
                    exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return _bobinas;
            }

        }

        [OperationContract]
        public DTOParametrosDeLaminacionDePP ObtenerParametrosDeLaminacionDePP(
            string pFecha, string pCodigoDeTurno, string pCodigoDeLaminadora)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idLaminadora = MetodosLaminadora.ObtenerTodos(conZupla).Where(tur => tur.CodigoLaminadora == pCodigoDeLaminadora).First().Id;
                /*int _idOperador1 = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador1).First().id;
                int? _idOperador2 = pNombreDeOperador2 != "..." && pNombreDeOperador2 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador2).First().id : (int?)null;
                int? _idOperador3 = pNombreDeOperador3 != "..." && pNombreDeOperador3 != "" ? MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeOperador3).First().id : (int?)null;*/
                List<proParametroLaminadora> _parametros = MetodosParametroLaminadora.BuscarPorFechaLaminadoraTurno(
                    _fecha, _idLaminadora, _idTurno, conZupla);

                if (_parametros.Count > 0)
                {
                    var _parametro = _parametros.First();
                    return new DTOParametrosDeLaminacionDePP
                    {
                        Entrada = _parametro.Entrada,
                        Cilindro = _parametro.Cilindro,
                        Filtro = _parametro.Filtro,
                        Bomba = _parametro.Bomba,
                        Cabezal = _parametro.Cabezal,
                        LabioTobera = _parametro.LabioTobera,
                        Cilindro1 = _parametro.Cilindro1,
                        Cilindro2 = _parametro.Cilindro2,
                        Cilindro3 = _parametro.Cilindro3
                    };
                }
                return new DTOParametrosDeLaminacionDePP();
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno/Laminación", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new DTOParametrosDeLaminacionDePP();
            }
        }

        [OperationContract]
        public bool BorrarLoteDeMateriaPrimaDeLaminacionDePP(string pId)
        {
            try
            {
                MetodosProduccionBobinasMateriaPrima.Borrar(int.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarBobinaDeLaminacionDePP(string pCodigoDeBobina)
        {
            try
            {
                MetodosProduccionBobinaDetalleTemporal.Borrar(pCodigoDeBobina, conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Polipropileno/Laminacion", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }
    }
}