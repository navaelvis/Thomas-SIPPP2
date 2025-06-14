using Aplicacion.Inventario;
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
using Transversal.DTOs.Inventario;
using Transversal.DTOs.Operaciones;
using Transversal.Enums;
using Transversal.Utilidades;

namespace Servicios.Operaciones
{
    [ServiceContract]
    public partial class Produccion
    {
        private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        [OperationContract]
        public bool ValidarDatosDeSupervisorDePP2(string pFecha, string pCodigoDeTurno, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).First(tur => tur.CodigoTurno == pCodigoDeTurno).Id;

                //// obtener datos para analisis
                List<proProduccionPorLineaPP2> _produccionesPorLinea = MetodosProduccionPorLineaPP2.BuscarPorFechaTurno(_fecha, _idTurno, conZupla);
                List<proProduccionTemporal> _produccionesTemporal = MetodosProduccionTemporal.BuscarPorFechaPlantaTurno(_fecha, 5, _idTurno, conZupla);
                List<invRequisicionMateriaPrimaDetalleTemporal> _requisicionDeMateriaPrimaDetallesTemporal = MetodosRequisicionMateriaPrimaDetalleTemporal.BuscarPorFechaTurno(_fecha, _idTurno, conZupla);
                invRequisicionMateriaPrima _requisicionDeMateriaPrima = MetodosRequisicionMateriaPrima.BuscarRequisicionMateriaPrimaPorFechaTurnoPlanta(_fecha, _idTurno, 5, conZupla);
                List<invRequisicionMateriaPrimaDetalle> _requisicionesDeMateriaPrimaDetalle = _requisicionDeMateriaPrima != null ? MetodosRequisicionMateriaPrimaDetalle.BuscarPorRequisicion(_requisicionDeMateriaPrima.Id, conZupla) : new List<invRequisicionMateriaPrimaDetalle>();
                List<invMovimientoMateriaPrima> _movimientosMateriaPrima = MetodosMovimientoMateriaPrima.ObtenerTodos(conZupla).Where(mov => _requisicionesDeMateriaPrimaDetalle.Select(req => req.IdMovimiento).Contains(mov.Id)).ToList();
                List<proPesoPromEstucheTemporal> _pesosPromedioDeEstucheTemporal = MetodosPesoPromEstucheTemporal.BuscarPorFechaTurno(_fecha, _idTurno, conZupla);
                List<proParametroMaquina> _parametrosMaquina = MetodosParametroMaquina.BuscarPorFechaTurno(_fecha, _idTurno, conZupla);
                List<proProduccion> _producciones = MetodosProduccion.BuscarPorFechaPlantaTurno(_fecha, 5, _idTurno, conZupla);
                List<proPesoPromEstuche> _pesosPromedioDeEstuche = MetodosPesoPromEstuche.BuscarPorIdsProduccion(_producciones.Select(pro => pro.Id).ToList(), conZupla);
                List<invTipoMateriaPrima> _tiposMateriaPrima = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
                List<proProduccionParada> _paradas = MetodosProduccionParada.BuscarCausasParadaPorIdsProduccion(_producciones.Select(pro => pro.Id).ToList(), conZupla);
                List<proProduccionParadaTemporal> _paradasTemporal = MetodosProduccionParadaTemporal.BuscarPorFechaPlantaTurno(_fecha, 5, _idTurno, conZupla);
                List<proMaquinaProducto> _maquinasProductos = MetodosMaquinaProducto.ObtenerTodos(conZupla);

                //conZupla.IniciarTransaccionZupla();

                foreach (proPesoPromEstuche _pesoPromEstuche in _pesosPromedioDeEstuche)
                    MetodosPesoPromEstuche.Borrar(_pesoPromEstuche.Id, conZupla, false);
                foreach (invMovimientoMateriaPrima _movimeintoMateriaPrima in _movimientosMateriaPrima)
                    MetodosMovimientoMateriaPrima.Borrar(_movimeintoMateriaPrima.Id, conZupla, false);
                foreach (invRequisicionMateriaPrimaDetalle _detalles in _requisicionesDeMateriaPrimaDetalle)
                    MetodosRequisicionMateriaPrimaDetalle.Borrar(_detalles.IdRequisicionMateriaPrima, conZupla, false);
                if (_requisicionDeMateriaPrima != null) MetodosRequisicionMateriaPrima.Borrar(_requisicionDeMateriaPrima.Id, conZupla, false);
                foreach (proProduccionParada _parada in _paradas)
                    MetodosProduccionParada.Borrar(_parada.Id, conZupla);
                foreach (proProduccion _produccion in _producciones)
                    MetodosProduccion.Borrar(_produccion.Id, conZupla, false);


                #region Control de Materia Prima
                if (_requisicionDeMateriaPrimaDetallesTemporal.Count > 0)
                    ServicioInvMateriaPrima.GenerarRequisicionMateriaPrima(
                        _fecha,
                        _idTurno,
                        _requisicionDeMateriaPrimaDetallesTemporal.First().IdOperador.Value,
                        5,
                        _requisicionDeMateriaPrimaDetallesTemporal.Select(req =>
                            new DTOMateriaPrimaRequisicionDetalle
                            {
                                IdTipoMateriaPrima = _tiposMateriaPrima.First(tip => tip.CodigoTipoMateriaPrima == req.CodigoDeMateriaPrima).Id,
                                DescripcionTipoMateriaPrima = req.CodigoDeMateriaPrima,
                                Sacos = req.Sacos.HasValue ? req.Sacos.Value : 0,
                                Estibas = req.NumeroDeEstibas.HasValue ? req.NumeroDeEstibas.Value : 0,
                                Cantidad = req.Cantidad,
                                Cubigbag = req.Cubigbag.HasValue ? req.Cubigbag.Value : 0,
                                NumeroDeLote = req.NumeroDeLote,
                            }).ToList(),
                        8,
                        "usuarioPP2",
                        conZupla,
                        false);
                #endregion
                #region Bobinas y cartones

                #endregion
                #region Producción
                foreach (proProduccionPorLineaPP2 _produccionPorLinea in _produccionesPorLinea)
                {
                    proProduccionTemporal _produccionTemporal = _produccionesTemporal.FirstOrDefault(pro => pro.Fecha == _produccionPorLinea.Fecha && pro.IdTurno == _produccionPorLinea.IdTurno && pro.IdMaquina == _produccionPorLinea.IdMaquina);
                    proParametroMaquina _parametro = _parametrosMaquina.FirstOrDefault(par => par.Fecha == _produccionPorLinea.Fecha && par.IdTurno == _produccionPorLinea.IdTurno && par.IdMaquina == _produccionPorLinea.IdMaquina);

                    proProduccion _produccion = new proProduccion();
                    _produccion.Fecha = _produccionPorLinea.Fecha;
                    _produccion.IdTurno = _produccionPorLinea.IdTurno;
                    _produccion.IdSupervisor = _produccionPorLinea.IdSupervisor;
                    _produccion.IdOperador = _produccionTemporal.IdOperador.Value;
                    _produccion.CajasBulto = _produccionPorLinea.CantidadDeCajas;
                    _produccion.CiclosMin = _parametro != null ? _parametro.CiclosPorMinuto : (decimal?)null;
                    _produccion.HoraDeArranque = _produccionTemporal.HoraArranque;
                    _produccion.IdProducto = _produccionPorLinea.IdProducto;
                    _produccion.IdPlanta = 5;
                    _produccion.RealPlan = true;
                    _produccion.IdOperador2 = _produccionTemporal.IdOperador2;
                    _produccion.IdOperador3 = _produccionTemporal.IdOperador3;
                    _produccion.IdMaquina = _produccionTemporal.IdMaquina;
                    _produccion.Usuario = "usuarioPP2";

                    MetodosProduccion.Insertar(_produccion, conZupla, false);
                    _produccion = MetodosProduccion.BuscarPorFechaPlantaMaquinaTurnoProducto(_produccion.Fecha, _produccion.IdPlanta, _produccion.IdMaquina, _produccion.IdTurno, _produccion.IdProducto.Value, conZupla);

                    #region Control de peso
                    foreach (var _pesos in _pesosPromedioDeEstucheTemporal.Where(pro => pro.IdMaquina == _produccion.IdMaquina).GroupBy(pro => pro.CodigoDeProducto))
                    {
                        proPesoPromEstuche _peso = new proPesoPromEstuche();
                        _peso.IdProduccion = _produccion.Id;
                        _peso.Funparm = false;

                        _peso.Pesaje1 = _pesos.Any(pes => pes.PesoEstuche1.HasValue) ? _pesos.FirstOrDefault(pes => pes.PesoEstuche1.HasValue).PesoEstuche1 : (decimal?)null;
                        _peso.Pesaje2 = _pesos.Any(pes => pes.PesoEstuche2.HasValue) ? _pesos.FirstOrDefault(pes => pes.PesoEstuche2.HasValue).PesoEstuche2 : (decimal?)null;
                        _peso.Pesaje3 = _pesos.Any(pes => pes.PesoEstuche3.HasValue) ? _pesos.FirstOrDefault(pes => pes.PesoEstuche3.HasValue).PesoEstuche3 : (decimal?)null;
                        _peso.Pesaje4 = _pesos.Any(pes => pes.PesoEstuche4.HasValue) ? _pesos.FirstOrDefault(pes => pes.PesoEstuche4.HasValue).PesoEstuche4 : (decimal?)null;

                        MetodosPesoPromEstuche.Insertar(_peso, conZupla, false);
                    }
                    #endregion
                    #region Paradas
                    foreach (proProduccionParadaTemporal _paradaTemporal in
                        _paradasTemporal.Where(proPar => proPar.Fecha == _produccion.Fecha &&
                                                         proPar.IdPlanta == _produccion.IdPlanta &&
                                                         proPar.IdTurno == _produccion.IdTurno &&
                                                         proPar.IdMaquina == _produccion.IdMaquina))
                    {
                        proMaquinaProducto _maquinaProducto = _maquinasProductos
                            .First(maqPro => maqPro.IdMaquina == _produccion.IdMaquina &&
                                             maqPro.IdProducto == _produccion.IdProducto.Value);

                        proProduccionParada _parada = new proProduccionParada();
                        _parada.IdCausaParada = _paradaTemporal.IdCausaParada;
                        _parada.HoraParada = new DateTime(2000, 1, 1, _paradaTemporal.HoraParada.Hours, _paradaTemporal.HoraParada.Minutes, 0);
                        _parada.TiempoParada = _paradaTemporal.TiempoParada;
                        _parada.CajasAfectadas = int.Parse(Math.Round(ServicioProMaquina.CalcularCajasAfectadasSinTolerancia(_maquinaProducto.VelocidadTrabajo.Value, decimal.Parse(_paradaTemporal.TiempoParada.Value.ToString()), _produccion.IdProducto.Value), 0).ToString());
                        _parada.IdProduccion = _produccion.Id;

                        MetodosProduccionParada.Insertar(_parada, conZupla);
                    }
                    #endregion
                }
                #endregion

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/", "Produccion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ValidarDatosDeSupervisorDePS(string pFecha, string pCodigoDeTurno, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;

                #region Laminación
                List<proLaminadora> _laminadoras = MetodosLaminadora.ObtenerTodos(conZupla);
                foreach (proLaminadora _laminadora in _laminadoras.Where(lam => new int[] { 1, 3 }.Contains(lam.Id)))
                {
                    proProduccionBobinaTemporal _produccionBobinaTemporal = MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(
                        _fecha, _laminadora.Id, _idTurno, conZupla);

                    if (_produccionBobinaTemporal == null)
                        continue;

                    proProduccionBobinas _laminacion = MetodosProduccionBobinas.BuscarPorFechaLaminadoraTurno(
                        _fecha, _laminadora.Id, _idTurno, conZupla);

                    if (_laminacion == null)
                    {
                        _laminacion = new proProduccionBobinas();
                        _laminacion.IdLaminadora = _produccionBobinaTemporal.IdLaminadora;
                        _laminacion.IdOperador = _produccionBobinaTemporal.IdOperador;
                        _laminacion.IdOperador2 = _produccionBobinaTemporal.IdOperador2;
                        _laminacion.IdOperador3 = _produccionBobinaTemporal.IdOperador3;
                        _laminacion.Fecha = _produccionBobinaTemporal.Fecha;
                        _laminacion.IdTurno = _produccionBobinaTemporal.IdTurno;
                        _laminacion.IdTipoMateriaPrima = _produccionBobinaTemporal.IdTipoMateriaPrima;
                        _laminacion.EstibasSacadas = _produccionBobinaTemporal.EstibasSacadas;
                        _laminacion.Molido = _produccionBobinaTemporal.Molido;
                        _laminacion.SacosColorante = _produccionBobinaTemporal.SacosColorante;
                        _laminacion.SacosUtilizados = _produccionBobinaTemporal.SacosUtilizados;
                        _laminacion.Virgen = _produccionBobinaTemporal.Virgen;
                        _laminacion.Usuario = pUsuario;

                        MetodosProduccionBobinas.Insertar(_laminacion, conZupla);
                    }
                    else
                    {
                        _laminacion.IdLaminadora = _produccionBobinaTemporal.IdLaminadora;
                        _laminacion.IdOperador = _produccionBobinaTemporal.IdOperador;
                        _laminacion.IdOperador2 = _produccionBobinaTemporal.IdOperador2;
                        _laminacion.IdOperador3 = _produccionBobinaTemporal.IdOperador3;
                        _laminacion.Fecha = _produccionBobinaTemporal.Fecha;
                        _laminacion.IdTurno = _produccionBobinaTemporal.IdTurno;
                        _laminacion.IdTipoMateriaPrima = _produccionBobinaTemporal.IdTipoMateriaPrima;
                        _laminacion.EstibasSacadas = _produccionBobinaTemporal.EstibasSacadas;
                        _laminacion.Molido = _produccionBobinaTemporal.Molido;
                        _laminacion.SacosColorante = _produccionBobinaTemporal.SacosColorante;
                        _laminacion.SacosUtilizados = _produccionBobinaTemporal.SacosUtilizados;
                        _laminacion.Virgen = _produccionBobinaTemporal.Virgen;
                        _laminacion.Usuario = _produccionBobinaTemporal.Usuario;
                        MetodosProduccionBobinas.Actualizar(_laminacion, conZupla);

                        ServicioProProduccion.BorrarDetalleDeProduccionDeBobina(_laminacion.Id, false);
                    }

                    _laminacion = MetodosProduccionBobinas.BuscarPorFechaLaminadoraTurno(_fecha, _laminadora.Id, _idTurno, conZupla);
                    #region Bobinas
                    foreach (proProduccionBobinaDetalleTemporal _detalleTemporal in MetodosProduccionBobinaDetalleTemporal.BuscarPorIdProduccionBobinaTemporal(_produccionBobinaTemporal.Id, conZupla))
                    {
                        proProduccionBobinasDetalle _detalle = new proProduccionBobinasDetalle();
                        _detalle.IdProduccionBobina = _laminacion.Id;
                        _detalle.CodigoBobina = _detalleTemporal.CodigoDeBobina.Replace(',', '.');
                        _detalle.NumeroBobina = _detalleTemporal.NumeroBobina;
                        _detalle.IdProducto = _detalleTemporal.IdProducto;
                        _detalle.HoraInicio = new DateTime(2000, 1, 1, _detalleTemporal.HoraInicio.Hours, _detalleTemporal.HoraInicio.Minutes, _detalleTemporal.HoraInicio.Seconds);
                        _detalle.HoraFin = new DateTime(2000, 1, 1, _detalleTemporal.HoraFin.Hours, _detalleTemporal.HoraFin.Minutes, _detalleTemporal.HoraFin.Seconds);
                        _detalle.Ancho = _detalleTemporal.Ancho;
                        _detalle.Peso = _detalleTemporal.Peso;
                        _detalle.EspesorLaminaExtremoIzq1 = _detalleTemporal.EspesorLaminaExtremoIzq1;
                        _detalle.EspesorLaminaCentro1 = _detalleTemporal.EspesorLaminaCentro1;
                        _detalle.EspesorLaminaExtremoDer1 = _detalleTemporal.EspesorLaminaExtremoDer1;
                        _detalle.EspesorLaminaExtremoIzq2 = _detalleTemporal.EspesorLaminaExtremoIzq2;
                        _detalle.EspesorLaminaCentro2 = _detalleTemporal.EspesorLaminaCentro2;
                        _detalle.EspesorLaminaExtremoDer2 = _detalleTemporal.EspesorLaminaExtremoDer2;
                        _detalle.EspesorLaminaExtremoIzq3 = _detalleTemporal.EspesorLaminaExtremoIzq3;
                        _detalle.EspesorLaminaCentro3 = _detalleTemporal.EspesorLaminaCentro3;
                        _detalle.EspesorLaminaExtremoDer3 = _detalleTemporal.EspesorLaminaExtremoDer3;
                        _detalle.Utilizada = false;
                        MetodosProduccionBobinasDetalle.Insertar(_detalle, conZupla);

                        #region registra el movimiento de inventario de bobinas
                        invMovimientoBobina _movimientoDeBobina = new invMovimientoBobina();

                        _movimientoDeBobina.IdAlmacen = 10;
                        _movimientoDeBobina.IdTipoMovimiento = 15;
                        _movimientoDeBobina.IdProducto = _detalle.IdProducto.Value;
                        _movimientoDeBobina.CodigoDeBobina = _detalle.CodigoBobina.Replace(',', '.');
                        _movimientoDeBobina.IdTurno = _idTurno;
                        _movimientoDeBobina.IdPlanta = 1;
                        _movimientoDeBobina.Cantidad = _detalle.Peso.HasValue ? _detalle.Peso.Value : 0;
                        _movimientoDeBobina.Fecha = _laminacion.Fecha;
                        _movimientoDeBobina.Aprobado = true;
                        _movimientoDeBobina.Usuario = pUsuario;
                        _movimientoDeBobina.UsuarioQueAprueba = pUsuario;

                        MetodosMovimientoBobina.Insertar(_movimientoDeBobina, conZupla, false);
                        #endregion
                    }
                    #endregion
                    MetodosProduccionBobinasMateriaPrima.BorrarPorIdProduccionBobina(_laminacion.Id, conZupla);
                    #region MateriaPrima
                    foreach (proLotePS _lotePS in MetodosLotePS.BuscarPorIdProduccionBobinaTemporal(_produccionBobinaTemporal.Id, conZupla))
                    {
                        _lotePS.IdProduccionBobina = _laminacion.Id;
                        MetodosLotePS.Actualizar(_lotePS, conZupla);

                        proProduccionBobinasMateriaPrima _produccionBobinaMateriaPrima = new proProduccionBobinasMateriaPrima();
                        _produccionBobinaMateriaPrima.IdMateriaPrima = 1;
                        _produccionBobinaMateriaPrima.IdProduccionBobina = _laminacion.Id;
                        _produccionBobinaMateriaPrima.IdLote = _lotePS.IdLote;
                        _produccionBobinaMateriaPrima.NumeroDeLote = _lotePS.CodigoLote;
                        _produccionBobinaMateriaPrima.EstibasUtilizadas = _lotePS.NumeroEstibas;
                        MetodosProduccionBobinasMateriaPrima.Insertar(_produccionBobinaMateriaPrima, conZupla);
                    }
                    #endregion
                    #region Colorante
                    foreach (proLoteColorante _loteColorante in MetodosLoteColorante.BuscarPorIdProduccionBobinaTemporal(_produccionBobinaTemporal.Id, conZupla))
                    {
                        _loteColorante.IdProduccionBobina = _laminacion.Id;
                        MetodosLoteColorante.Actualizar(_loteColorante, conZupla);

                        proProduccionBobinasMateriaPrima _produccionBobinaMateriaPrima = new proProduccionBobinasMateriaPrima();
                        _produccionBobinaMateriaPrima.IdMateriaPrima = 2;
                        _produccionBobinaMateriaPrima.IdProduccionBobina = _laminacion.Id;
                        _produccionBobinaMateriaPrima.IdLote = _loteColorante.IdLote;
                        _produccionBobinaMateriaPrima.NumeroDeLote = _loteColorante.CodigoLote;
                        MetodosProduccionBobinasMateriaPrima.Insertar(_produccionBobinaMateriaPrima, conZupla);
                    }
                    #endregion
                }
                #endregion

                #region Producción
                List<proProduccion> _produccionesDeDia = MetodosProduccion.BuscarPorFechaPlantaTurno(_fecha, 1, _idTurno, conZupla);
                List<proProduccionTemporal> _produccionesTemporalDelDia = MetodosProduccionTemporal.BuscarPorFechaPlantaTurno(_fecha, 1, _idTurno, conZupla);
                List<proPesoPromTemporal> _pesoPromDelDia = MetodosPesoPromTemporal.BuscarPorFechaTurno(_fecha, _idTurno, conZupla);

                foreach (proProduccionTemporal _produccionTemporal in _produccionesTemporalDelDia)
                {
                    proProduccion _produccion = _produccionesDeDia.FirstOrDefault(pro => pro.IdMaquina == _produccionTemporal.IdMaquina &&
                                                                                         pro.IdProducto == _produccionTemporal.IdProducto);
                    if (_produccion != null)
                    {
                        _produccion.IdOperador = _produccionTemporal.IdOperador;
                        _produccion.CajasBulto = _produccionTemporal.Cajas;
                        _produccion.HoraDeArranque = _produccionTemporal.HoraArranque;
                        MetodosProduccion.Actualizar(_produccion, conZupla);
                    }
                    else
                    {
                        _produccion = new proProduccion
                        {
                            Fecha = _fecha,
                            IdPlanta = 1,
                            IdTurno = _idTurno,
                            IdMaquina = _produccionTemporal.IdMaquina,
                            IdProducto = _produccionTemporal.IdProducto,
                            IdSupervisor = _produccionTemporal.IdSupervisor,
                            IdOperador = _produccionTemporal.IdOperador,
                            CajasBulto = _produccionTemporal.Cajas
                        };
                        MetodosProduccion.Insertar(_produccion, conZupla);
                    }
                }
                #endregion
                _produccionesDeDia = MetodosProduccion.BuscarPorFechaPlantaTurno(_fecha, 1, _idTurno, conZupla);
                if (_produccionesDeDia.Count > 0)
                {
                    #region PesoProm
                    List<proPesoProm> _pesosProm = MetodosPesoProm.BuscarPorIdsProduccion(_produccionesDeDia.Select(pro => pro.Id).ToList(), conZupla);
                    List<proPesoPromTemporal> _pesosPromTemporal = MetodosPesoPromTemporal.BuscarPorFechaTurno(_fecha, _idTurno, conZupla);
                    foreach (proPesoPromTemporal _pesoPromTemporal in _pesosPromTemporal)
                    {
                        proProduccion _produccion = _produccionesDeDia.FirstOrDefault(pro => pro.Fecha == _pesoPromTemporal.Fecha &&
                                                                                    pro.IdTurno == _pesoPromTemporal.IdTurno &&
                                                                                    pro.IdMaquina == _pesoPromTemporal.IdMaquina &&
                                                                                    pro.IdProducto == _pesoPromTemporal.IdProducto);
                        if (_produccion != null)
                        {
                            proPesoProm _pesoProm = _pesosProm.FirstOrDefault(pro => pro.IdProduccion == _produccion.Id);
                            if (_pesoProm != null)
                            {
                                _pesoProm.Pesaje1 = _pesoPromTemporal.Peso1;
                                _pesoProm.Pesaje2 = _pesoPromTemporal.Peso2;
                                _pesoProm.Pesaje3 = _pesoPromTemporal.Peso3;
                                _pesoProm.Pesaje4 = _pesoPromTemporal.Peso4;
                                _pesoProm.Pesaje5 = _pesoPromTemporal.Peso5;
                                _pesoProm.Pesaje6 = _pesoPromTemporal.Peso6;
                                _pesoProm.Pesaje7 = _pesoPromTemporal.Peso7;
                                _pesoProm.Pesaje8 = _pesoPromTemporal.Peso8;
                                _pesoProm.Pesaje9 = _pesoPromTemporal.Peso9;
                                _pesoProm.Pesaje10 = _pesoPromTemporal.Peso10;

                                MetodosPesoProm.Actualizar(_pesoProm, conZupla);
                            }
                            else
                            {
                                _pesoProm = new proPesoProm
                                {
                                    IdProduccion = _produccion.Id,
                                    Pesaje1 = _pesoPromTemporal.Peso1,
                                    Pesaje2 = _pesoPromTemporal.Peso2,
                                    Pesaje3 = _pesoPromTemporal.Peso3,
                                    Pesaje4 = _pesoPromTemporal.Peso4,
                                    Pesaje5 = _pesoPromTemporal.Peso5,
                                    Pesaje6 = _pesoPromTemporal.Peso6,
                                    Pesaje7 = _pesoPromTemporal.Peso7,
                                    Pesaje8 = _pesoPromTemporal.Peso8,
                                    Pesaje9 = _pesoPromTemporal.Peso9,
                                    Pesaje10 = _pesoPromTemporal.Peso10,
                                    Funparm = false
                                };
                                MetodosPesoProm.Insertar(_pesoProm, conZupla);
                            }
                        }
                    }
                    #endregion
                    #region Producción parada
                    List<proProduccionParadaTemporal> _paradasTemporal = MetodosProduccionParadaTemporal.BuscarPorFechaPlantaTurno(_fecha, 1, _idTurno, conZupla);
                    foreach (proProduccion _produccion in _produccionesDeDia)
                    {
                        MetodosProduccionParada.BorrarPorIdProduccion(_produccion.Id, conZupla);
                        foreach (proProduccionParadaTemporal _parada in _paradasTemporal.Where(par => par.IdMaquina == _produccion.IdMaquina))
                        {
                            MetodosProduccionParada.Insertar(new proProduccionParada
                            {
                                IdProduccion = _produccion.Id,
                                HoraParada = new DateTime(2000, 1, 1, _parada.HoraParada.Hours, _parada.HoraParada.Minutes, _parada.HoraParada.Seconds),
                                TiempoParada = _parada.TiempoParada,
                                IdCausaParada = _parada.IdCausaParada,
                                CajasAfectadas = int.Parse(Math.Ceiling(ServicioProMaquina.CalcularCajasAfectadasPorTiempoPS(_parada.IdMaquina,
                                                                                                                 _parada.TiempoParada.Value,
                                                                                                                 _produccion.IdProducto.Value, _produccion.IdTurno)).ToString())
                            }, conZupla);
                        }
                    }
                    #endregion
                    #region Producción por empacador
                    List<proProduccionEmpacador> _produccionesEmpacadores = MetodosProduccionEmpacador.BuscarPorIdsProduccion(_produccionesDeDia.Select(pro => pro.Id).ToList(), conZupla);
                    foreach (proProduccion _produccion in _produccionesDeDia)
                    {
                        foreach (proProduccionEmpacador _proEmp in _produccionesEmpacadores.Where(proEmp => proEmp.IdProduccion == _produccion.Id))
                        {
                            MetodosProduccionEmpacador.Borrar(_produccion.Id, _proEmp.IdTrabajador, conZupla);
                        }

                        List<proProduccionEmpacadorTemporal> _produccionesEmpacadoresTemporal = MetodosProduccionEmpacadorTemporal.BuscarPorFechaMaquinaTurno(_produccion.Fecha, _produccion.IdMaquina, _produccion.IdTurno, conZupla);
                        foreach (proProduccionEmpacadorTemporal _proEmpTemporal in _produccionesEmpacadoresTemporal)
                        {
                            MetodosProduccionEmpacador.Insertar(new proProduccionEmpacador
                            {
                                IdProduccion = _produccion.Id,
                                IdTrabajador = _proEmpTemporal.IdEmpacador,
                                CajasProducidas = _proEmpTemporal.Cajas
                            }, conZupla);
                        }
                    }
                    #endregion
                }

                #region Insertar movimiento aprobado de bobina utilizadas/no conforme
                ServicioInvMovimiento.BorrarDetalleDeMovimientoDeBobinaPorFechaTurnoPlantaTipoDeMovimiento(_fecha, _idTurno, 1, 17, false);
                ServicioInvMovimiento.BorrarDetalleDeMovimientoDeBobinaPorFechaTurnoPlantaTipoDeMovimiento(_fecha, _idTurno, 1, 16, false);
                List<proBobinaUtilizada> _bobinasUtilizadas = new List<proBobinaUtilizada>();
                List<proBobinaNoConforme> _bobinasNoConforme = new List<proBobinaNoConforme>();
                foreach (proMaquina _maquina in MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1 && _produccionesDeDia.Select(pros => pros.IdMaquina).Contains(maq.Id)))
                {
                    _bobinasUtilizadas.AddRange(MetodosBobinaUtilizada.BuscarPorFechaMaquinaTurno(_fecha, _maquina.Id, _idTurno, conZupla));
                    _bobinasNoConforme.AddRange(MetodosBobinaNoConforme.BuscarPorFechaMaquinaTurno(_fecha, _maquina.Id, _idTurno, conZupla));
                }

                foreach (proBobinaUtilizada _bobinaUtilizada in _bobinasUtilizadas)
                {
                    if (_bobinaUtilizada.NumeroBobina == "0")
                        continue;

                    /*List<proProduccionBobinas> _laminacionDelTurno = MetodosProduccionBobinas.BuscarPorFechaTurno(_bobinaUtilizada.FechaDeBobina, _bobinaUtilizada.IdTurnoDeBobina, conZupla)
                        .Where(lam => lam.IdLaminadora == 3 || lam.IdLaminadora == 4).ToList();
                    List<proProduccionBobinasDetalle> _detallesEnProduccionDeBobinaDelTurno = MetodosProduccionBobinasDetalle.BuscarPorIdsProduccion(_laminacionDelTurno.Select(lam => lam.Id).ToList(), conZupla);
                    int _idProducto = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(_fecha, 1, _bobinaUtilizada.IdMaquina, _idTurno, conZupla).IdProducto.Value;

                    proProduccionBobinasDetalle _detalle = _detallesEnProduccionDeBobinaDelTurno.Where(det =>
                        _bobinaUtilizada.NumeroBobina == det.NumeroBobina.Value.ToString() &&
                        _idProducto == det.IdProducto.Value &&
                        !det.Utilizada
                        ).FirstOrDefault();*/

                    int _idProducto =
                        _produccionesDeDia.First(pro => pro.IdMaquina == _bobinaUtilizada.IdMaquina).IdProducto.HasValue ?
                        _produccionesDeDia.First(pro => pro.IdMaquina == _bobinaUtilizada.IdMaquina).IdProducto.Value :
                        _pesoPromDelDia.First(pes => pes.IdMaquina == _bobinaUtilizada.IdMaquina).IdProducto;

                    List<proProduccionBobinasDetalle> _detalles =
                        ServicioProLaminacion.BuscarDetalleDeProduccionDeBobinaPorFecha(_bobinaUtilizada.FechaDeBobina, 1);

                    //if (!_detalles.Any(det => det.NumeroBobina == int.Parse(_bobinaUtilizada.NumeroBobina) &&
                    //                          det.IdProducto.Value == _idProducto))
                    //    continue;

                    int[] plato5plato7 = { 22, 24, 31 };
                    int[] plato6plato9 = { 23, 90 };

                    if (_detalles.Any(det => det.NumeroBobina == int.Parse(_bobinaUtilizada.NumeroBobina) &&
                        (
                            det.IdProducto.Value == _idProducto ||
                            (plato5plato7.Contains(_idProducto) && plato5plato7.Contains(det.IdProducto.Value)) || // regla para el uso de bobinas p5 y p7
                            (plato6plato9.Contains(_idProducto) && plato6plato9.Contains(det.IdProducto.Value))    // regla para el uso de bobinas p6 y p9
                        )))
                    {
                        proProduccionBobinasDetalle _detalle = _detalles.First(det => det.NumeroBobina == int.Parse(_bobinaUtilizada.NumeroBobina));
                        invMovimientoBobina _movimientoDeBobina = new invMovimientoBobina
                        {
                            IdAlmacen = 10,
                            IdTipoMovimiento = 17,
                            IdProducto = _detalle.IdProducto.Value,
                            CodigoDeBobina = _detalle.CodigoBobina,
                            IdTurno = _idTurno,
                            IdPlanta = 1,
                            Cantidad = _detalle.Peso.HasValue ? _detalle.Peso.Value : 0,
                            Fecha = _fecha,
                            Aprobado = true,
                            Usuario = pUsuario,
                            UsuarioQueAprueba = pUsuario
                        };
                        MetodosMovimientoBobina.Insertar(_movimientoDeBobina, conZupla, false);

                        _detalle.Utilizada = true;
                        MetodosProduccionBobinasDetalle.Actualizar(_detalle, conZupla);
                    }
                }

                foreach (proBobinaNoConforme _bobinaNoConforme in _bobinasNoConforme)
                {
                    List<proProduccionBobinas> _laminacionDelTurno = MetodosProduccionBobinas.BuscarPorFechaTurno(_bobinaNoConforme.FechaDeBobina, _bobinaNoConforme.IdTurnoDeBobina, conZupla)
                        .Where(lam => lam.IdLaminadora == 3 || lam.IdLaminadora == 4).ToList();
                    List<proProduccionBobinasDetalle> _detallesEnProduccionDeBobinaDelTurno = MetodosProduccionBobinasDetalle.BuscarPorIdsProduccion(_laminacionDelTurno.Select(lam => lam.Id).ToList(), conZupla);
                    int _idProducto = MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(_fecha, 1, _bobinaNoConforme.IdMaquina, _idTurno, conZupla).IdProducto.Value;

                    proProduccionBobinasDetalle _detalle = _detallesEnProduccionDeBobinaDelTurno.Where(det =>
                        _bobinaNoConforme.NumeroDeBobina == det.NumeroBobina.Value.ToString() &&
                        _idProducto == det.IdProducto.Value &&
                        !det.Utilizada
                        ).First();
                    invMovimientoBobina _movimientoDeBobina = new invMovimientoBobina
                    {
                        IdAlmacen = 10,
                        IdTipoMovimiento = 16,
                        IdProducto = _detalle.IdProducto.Value,
                        CodigoDeBobina = _detalle.CodigoBobina,
                        IdTurno = -_idTurno,
                        IdPlanta = 1,
                        Cantidad = _detalle.Peso.HasValue ? _detalle.Peso.Value : 0,
                        Fecha = _fecha,
                        Aprobado = true,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario
                    };
                    MetodosMovimientoBobina.Insertar(_movimientoDeBobina, conZupla, false);

                    _detalle.Utilizada = true;
                    MetodosProduccionBobinasDetalle.Actualizar(_detalle, conZupla);
                }

                #endregion
                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/", "Produccion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ValidarDatosDeSupervisorDePP(string pFecha, string pCodigoDeTurno, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla)
                    .Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;

                #region Laminación
                List<proLaminadora> _laminadoras = MetodosLaminadora.ObtenerTodos(conZupla);
                foreach (proLaminadora _laminadora in _laminadoras.Where(lam => new int[] { 5 }.Contains(lam.Id)))
                {
                    proProduccionBobinaTemporal _produccionBobinaTemporal =
                        MetodosProduccionBobinaTemporal.BuscarPorFechaLaminadoraTurno(
                        _fecha, _laminadora.Id, _idTurno, conZupla);

                    if (_produccionBobinaTemporal == null)
                        continue;

                    proProduccionBobinas _laminacion = MetodosProduccionBobinas.BuscarPorFechaLaminadoraTurno(
                        _fecha, _laminadora.Id, _idTurno, conZupla);

                    if (_laminacion == null)
                    {
                        _laminacion = new proProduccionBobinas();
                        _laminacion.IdLaminadora = _produccionBobinaTemporal.IdLaminadora;
                        _laminacion.IdOperador = _produccionBobinaTemporal.IdOperador;
                        _laminacion.IdOperador2 = _produccionBobinaTemporal.IdOperador2;
                        _laminacion.IdOperador3 = _produccionBobinaTemporal.IdOperador3;
                        _laminacion.Fecha = _produccionBobinaTemporal.Fecha;
                        _laminacion.IdTurno = _produccionBobinaTemporal.IdTurno;
                        _laminacion.IdTipoMateriaPrima = _produccionBobinaTemporal.IdTipoMateriaPrima;
                        _laminacion.EstibasSacadas = _produccionBobinaTemporal.EstibasSacadas;
                        _laminacion.Molido = _produccionBobinaTemporal.Molido;
                        _laminacion.SacosColorante = _produccionBobinaTemporal.SacosColorante;
                        _laminacion.SacosUtilizados = _produccionBobinaTemporal.SacosUtilizados;
                        _laminacion.Virgen = _produccionBobinaTemporal.Virgen;
                        _laminacion.Usuario = pUsuario;

                        MetodosProduccionBobinas.Insertar(_laminacion, conZupla);
                    }
                    else
                    {
                        _laminacion.IdLaminadora = _produccionBobinaTemporal.IdLaminadora;
                        _laminacion.IdOperador = _produccionBobinaTemporal.IdOperador;
                        _laminacion.IdOperador2 = _produccionBobinaTemporal.IdOperador2;
                        _laminacion.IdOperador3 = _produccionBobinaTemporal.IdOperador3;
                        _laminacion.Fecha = _produccionBobinaTemporal.Fecha;
                        _laminacion.IdTurno = _produccionBobinaTemporal.IdTurno;
                        _laminacion.IdTipoMateriaPrima = _produccionBobinaTemporal.IdTipoMateriaPrima;
                        _laminacion.EstibasSacadas = _produccionBobinaTemporal.EstibasSacadas;
                        _laminacion.Molido = _produccionBobinaTemporal.Molido;
                        _laminacion.SacosColorante = _produccionBobinaTemporal.SacosColorante;
                        _laminacion.SacosUtilizados = _produccionBobinaTemporal.SacosUtilizados;
                        _laminacion.Virgen = _produccionBobinaTemporal.Virgen;
                        _laminacion.Usuario = _produccionBobinaTemporal.Usuario;
                        MetodosProduccionBobinas.Actualizar(_laminacion, conZupla);

                        ServicioProProduccion.BorrarDetalleDeProduccionDeBobina(_laminacion.Id, false);
                    }

                    _laminacion = MetodosProduccionBobinas.BuscarPorFechaLaminadoraTurno(_fecha, _laminadora.Id, _idTurno, conZupla);
                    #region Bobinas
                    foreach (proProduccionBobinaDetalleTemporal _detalleTemporal in
                        MetodosProduccionBobinaDetalleTemporal.BuscarPorIdProduccionBobinaTemporal(_produccionBobinaTemporal.Id, conZupla))
                    {
                        #region registra la producción de la bobina
                        proProduccionBobinasDetalle _detalle = new proProduccionBobinasDetalle();
                        _detalle.IdProduccionBobina = _laminacion.Id;
                        _detalle.CodigoBobina = _detalleTemporal.CodigoDeBobina.Replace(',', '.');
                        _detalle.NumeroBobina = _detalleTemporal.NumeroBobina;
                        _detalle.IdProducto = _detalleTemporal.IdProducto;
                        _detalle.HoraInicio = new DateTime(2000, 1, 1, _detalleTemporal.HoraInicio.Hours, _detalleTemporal.HoraInicio.Minutes, _detalleTemporal.HoraInicio.Seconds);
                        _detalle.HoraFin = new DateTime(2000, 1, 1, _detalleTemporal.HoraFin.Hours, _detalleTemporal.HoraFin.Minutes, _detalleTemporal.HoraFin.Seconds);
                        _detalle.EspesorLamina1 = _detalleTemporal.EspesorLamina1;
                        _detalle.EspesorLamina2 = _detalleTemporal.EspesorLamina2;
                        _detalle.EspesorLamina3 = _detalleTemporal.EspesorLamina3;
                        _detalle.EspesorLamina4 = _detalleTemporal.EspesorLamina4;
                        _detalle.Ancho = _detalleTemporal.Ancho;
                        _detalle.VelocidadPromedio = _detalleTemporal.VelocidadPromedio;
                        _detalle.Diametro = _detalleTemporal.Diametro;
                        _detalle.TiempoFabricacion = _detalleTemporal.TiempoFabricacion;
                        _detalle.Conforme = _detalleTemporal.PNC;
                        _detalle.Utilizada = false;
                        _detalle.Peso = _detalleTemporal.Peso.HasValue ? _detalleTemporal.Peso.Value :
                            ServicioProLaminacion.CalcularPesoBobinaPP(_detalle.Diametro.Value, _detalle.Ancho.Value);
                        MetodosProduccionBobinasDetalle.Insertar(_detalle, conZupla);
                        #endregion

                        #region registra el movimiento de inventario de bobinas
                        invMovimientoBobina _movimientoDeBobina = new invMovimientoBobina();

                        _movimientoDeBobina.IdAlmacen = 11;
                        _movimientoDeBobina.IdTipoMovimiento = 15;
                        _movimientoDeBobina.IdProducto = _detalle.IdProducto.Value;
                        _movimientoDeBobina.CodigoDeBobina = _detalle.CodigoBobina.Replace(',', '.');
                        _movimientoDeBobina.IdTurno = _idTurno;
                        _movimientoDeBobina.IdPlanta = 4;
                        _movimientoDeBobina.Cantidad = _detalle.Peso.HasValue ? _detalle.Peso.Value :
                            ServicioProLaminacion.CalcularPesoBobinaPP(_detalle.Diametro.Value, _detalle.Ancho.Value);
                        _movimientoDeBobina.Fecha = _laminacion.Fecha;
                        _movimientoDeBobina.Aprobado = true;
                        _movimientoDeBobina.Usuario = pUsuario;
                        _movimientoDeBobina.UsuarioQueAprueba = pUsuario;

                        MetodosMovimientoBobina.Insertar(_movimientoDeBobina, conZupla, false);
                        #endregion
                    }
                    #endregion
                    #region Materia prima
                    MetodosProduccionBobinasMateriaPrima.ActualizarIdProduccionBobina(_produccionBobinaTemporal.Id, _laminacion.Id, conZupla);
                    #endregion
                }
                #endregion
                #region Producción
                List<proProduccion> _produccionesDeDia = MetodosProduccion.BuscarPorFechaPlantaTurno(_fecha, 4, _idTurno, conZupla);
                List<proProduccionTemporal> _produccionesTemporalDelDia = MetodosProduccionTemporal.BuscarPorFechaPlantaTurno(_fecha, 4, _idTurno, conZupla);
                List<proPesoPromTemporal> _pesoPromDelDia = MetodosPesoPromTemporal.BuscarPorFechaTurno(_fecha, _idTurno, conZupla)
                    .Where(pes => _produccionesTemporalDelDia.Any(pro => pro.IdMaquina == pes.IdMaquina)).ToList();

                foreach (proPesoPromTemporal _peso in _pesoPromDelDia)
                {
                    proProduccion _produccion = _produccionesDeDia.FirstOrDefault(pro => pro.IdMaquina == _peso.IdMaquina &&
                                                                                         pro.IdProducto == _peso.IdProducto);

                    if (_produccion != null)
                    {
                        _produccion.IdOperador = _peso.IdOperador;
                        if (_pesoPromDelDia.Where(pes => pes.IdMaquina == _peso.IdMaquina && _peso.IdProducto == _produccion.IdProducto).Count() > 1)
                            _produccion.CajasBulto = _peso.TotalCajas.Value;
                        else
                            _produccion.CajasBulto = MetodosBobinaUtilizada.BuscarPorFechaMaquinaTurno(
                                _fecha, _peso.IdMaquina, _peso.IdTurno, conZupla)
                                .Sum(bob => bob.ProduccionDeRollo.HasValue ? bob.ProduccionDeRollo.Value : 0);
                        _produccion.HoraDeArranque = _produccionesTemporalDelDia.First(pro => pro.IdMaquina == _peso.IdMaquina && pro.IdTurno == _peso.IdTurno).HoraArranque;
                        MetodosProduccion.Actualizar(_produccion, conZupla);
                    }
                    else
                    {
                        _produccion = new proProduccion
                        {
                            Fecha = _fecha,
                            IdPlanta = 4,
                            IdTurno = _idTurno,
                            IdMaquina = _peso.IdMaquina,
                            IdProducto = _peso.IdProducto,
                            IdSupervisor = _produccionesTemporalDelDia.FirstOrDefault(pro => pro.IdMaquina == _peso.IdMaquina && pro.IdTurno == _peso.IdTurno).IdSupervisor,
                            IdOperador = _peso.IdOperador,
                            //CajasBulto = MetodosBobinaUtilizada.BuscarPorFechaMaquinaTurno(
                            //_fecha, _peso.IdMaquina, _peso.IdTurno, conZupla)
                            //.Sum(bob => bob.ProduccionDeRollo.HasValue ? bob.ProduccionDeRollo.Value : 0),
                            Usuario = "supervisorPP"
                        };

                        if (_pesoPromDelDia.Where(pes => pes.IdMaquina == _peso.IdMaquina && _peso.IdProducto == _produccion.IdProducto).Count() > 1)
                            _produccion.CajasBulto = _peso.TotalCajas.Value;
                        else
                            _produccion.CajasBulto = MetodosBobinaUtilizada.BuscarPorFechaMaquinaTurno(
                                _fecha, _peso.IdMaquina, _peso.IdTurno, conZupla)
                                .Sum(bob => bob.ProduccionDeRollo.HasValue ? bob.ProduccionDeRollo.Value : 0);

                        proPesoPromTemporal _pesoPromTemporal = _pesoPromDelDia
                                .FirstOrDefault(pes => pes.IdMaquina == _produccion.IdMaquina &&
                                                       pes.IdProducto == _peso.IdProducto);
                        if (_pesoPromTemporal != null)
                        {
                            if (_pesoPromTemporal != null)
                                _produccion.IdProducto = _pesoPromTemporal.IdProducto;
                            else
                                throw new Exception("Hay producción sin producto asociado");
                        }

                        MetodosProduccion.Insertar(_produccion, conZupla);
                    }
                }
                #endregion

                _produccionesDeDia = MetodosProduccion.BuscarPorFechaPlantaTurno(_fecha, 4, _idTurno, conZupla);
                if (_produccionesDeDia.Count > 0)
                {
                    #region PesoProm
                    List<proPesoProm> _pesosProm = MetodosPesoProm.BuscarPorIdsProduccion(_produccionesDeDia.Select(pro => pro.Id).ToList(), conZupla);
                    List<proPesoPromTemporal> _pesosPromTemporal = MetodosPesoPromTemporal.BuscarPorFechaTurno(_fecha, _idTurno, conZupla);
                    foreach (proPesoPromTemporal _pesoPromTemporal in _pesosPromTemporal)
                    {
                        proProduccion _produccion = _produccionesDeDia.FirstOrDefault(pro => pro.Fecha == _pesoPromTemporal.Fecha &&
                                                                                    pro.IdTurno == _pesoPromTemporal.IdTurno &&
                                                                                    pro.IdMaquina == _pesoPromTemporal.IdMaquina &&
                                                                                    pro.IdProducto == _pesoPromTemporal.IdProducto);
                        if (_produccion != null)
                        {
                            proPesoProm _pesoProm = _pesosProm.FirstOrDefault(pro => pro.IdProduccion == _produccion.Id);
                            if (_pesoProm != null)
                            {
                                _pesoProm.Pesaje1 = _pesoPromTemporal.Peso1;
                                _pesoProm.Pesaje2 = _pesoPromTemporal.Peso2;
                                _pesoProm.Pesaje3 = _pesoPromTemporal.Peso3;
                                _pesoProm.Pesaje4 = _pesoPromTemporal.Peso4;
                                _pesoProm.Pesaje5 = _pesoPromTemporal.Peso5;
                                _pesoProm.Pesaje6 = _pesoPromTemporal.Peso6;
                                _pesoProm.Pesaje7 = _pesoPromTemporal.Peso7;
                                _pesoProm.Pesaje8 = _pesoPromTemporal.Peso8;
                                _pesoProm.Pesaje9 = _pesoPromTemporal.Peso9;
                                _pesoProm.Pesaje10 = _pesoPromTemporal.Peso10;

                                MetodosPesoProm.Actualizar(_pesoProm, conZupla);
                            }
                            else
                            {
                                _pesoProm = new proPesoProm
                                {
                                    IdProduccion = _produccion.Id,
                                    Pesaje1 = _pesoPromTemporal.Peso1,
                                    Pesaje2 = _pesoPromTemporal.Peso2,
                                    Pesaje3 = _pesoPromTemporal.Peso3,
                                    Pesaje4 = _pesoPromTemporal.Peso4,
                                    Pesaje5 = _pesoPromTemporal.Peso5,
                                    Pesaje6 = _pesoPromTemporal.Peso6,
                                    Pesaje7 = _pesoPromTemporal.Peso7,
                                    Pesaje8 = _pesoPromTemporal.Peso8,
                                    Pesaje9 = _pesoPromTemporal.Peso9,
                                    Pesaje10 = _pesoPromTemporal.Peso10,
                                    Funparm = false
                                };
                                MetodosPesoProm.Insertar(_pesoProm, conZupla);
                            }
                        }
                    }
                    #endregion
                    #region Producción parada
                    List<proProduccionParadaTemporal> _paradasTemporal = MetodosProduccionParadaTemporal.BuscarPorFechaPlantaTurno(_fecha, 4, _idTurno, conZupla);
                    foreach (var produccionDelDia in _produccionesDeDia)
                        MetodosProduccionParada.BorrarPorIdProduccion(produccionDelDia.Id, conZupla);

                    foreach (var produccionDelDiaPorMaquina in _produccionesDeDia.GroupBy(pro => pro.IdMaquina))
                    {
                        //MetodosProduccionParada.BorrarPorIdProduccion(produccionDelDiaPorMaquina.First().Id, conZupla);
                        foreach (proProduccionParadaTemporal _parada in _paradasTemporal.Where(par => par.IdMaquina == produccionDelDiaPorMaquina.First().IdMaquina))
                        {
                            MetodosProduccionParada.Insertar(new proProduccionParada
                            {
                                IdProduccion = produccionDelDiaPorMaquina.First().Id,
                                HoraParada = new DateTime(2000, 1, 1, _parada.HoraParada.Hours, _parada.HoraParada.Minutes, _parada.HoraParada.Seconds),
                                TiempoParada = _parada.TiempoParada,
                                IdCausaParada = _parada.IdCausaParada,
                                CajasAfectadas = int.Parse(Math.Ceiling(ServicioProMaquina.CalcularCajasAfectadasPorTiempoPS(_parada.IdMaquina,
                                                                                                                 _parada.TiempoParada.Value,
                                                                                                                 produccionDelDiaPorMaquina.First().IdProducto.Value, produccionDelDiaPorMaquina.First().IdTurno)).ToString())
                            }, conZupla);
                        }
                    }
                    #endregion
                    #region Producción por empacador
                    List<proProduccionEmpacador> _produccionesEmpacadores = MetodosProduccionEmpacador.BuscarPorIdsProduccion(_produccionesDeDia.Select(pro => pro.Id).ToList(), conZupla);
                    foreach (proProduccion _produccion in _produccionesDeDia)
                    {
                        foreach (proProduccionEmpacador _proEmp in _produccionesEmpacadores.Where(proEmp => proEmp.IdProduccion == _produccion.Id))
                        {
                            MetodosProduccionEmpacador.Borrar(_produccion.Id, _proEmp.IdTrabajador, conZupla);
                        }

                        List<proProduccionEmpacadorTemporal> _produccionesEmpacadoresTemporal = MetodosProduccionEmpacadorTemporal.BuscarPorFechaMaquinaTurno(_produccion.Fecha, _produccion.IdMaquina, _produccion.IdTurno, conZupla);
                        foreach (proProduccionEmpacadorTemporal _proEmpTemporal in _produccionesEmpacadoresTemporal
                            .Where(pro => pro.IdProducto == _produccion.IdProducto))
                        {
                            MetodosProduccionEmpacador.Insertar(new proProduccionEmpacador
                            {
                                IdProduccion = _produccion.Id,
                                IdTrabajador = _proEmpTemporal.IdEmpacador,
                                CajasProducidas = _proEmpTemporal.Cajas
                            }, conZupla);
                        }
                    }
                    #endregion
                }

                #region Insertar movimiento aprobado de bobina utilizadas/no conforme
                ServicioInvMovimiento.BorrarDetalleDeMovimientoDeBobinaPorFechaTurnoPlantaTipoDeMovimiento(_fecha, _idTurno, 4, 17, false);
                ServicioInvMovimiento.BorrarDetalleDeMovimientoDeBobinaPorFechaTurnoPlantaTipoDeMovimiento(_fecha, _idTurno, 4, 16, false);
                List<proBobinaUtilizada> _bobinasUtilizadas = MetodosBobinaUtilizada.BuscarPorFecha(_fecha, conZupla)
                    .Where(bob => bob.IdTurno == _idTurno && _produccionesDeDia.Select(pro => pro.IdMaquina).Distinct().Contains(bob.IdMaquina)).ToList();
                List<proBobinaNoConforme> _bobinasNoConforme = MetodosBobinaNoConforme.BuscarPorFecha(_fecha, conZupla)
                    .Where(bob => _produccionesDeDia.Select(pro => pro.IdMaquina).Distinct().Contains(bob.IdMaquina)).ToList();

                foreach (var _bobinaUtilizada in _bobinasUtilizadas
                    .GroupBy(bob => bob.NumeroBobina + " - " + bob.FechaDeBobina))
                {
                    List<proProduccionBobinasDetalle> _detalles =
                        ServicioProLaminacion.BuscarDetalleDeProduccionDeBobinaPorFecha(_bobinaUtilizada.First().FechaDeBobina, 4);

                    if (!_detalles.Any(det => det.NumeroBobina == int.Parse(_bobinaUtilizada.First().NumeroBobina)))
                        continue;

                    proProduccionBobinasDetalle _detalle = _detalles.First(det => det.NumeroBobina == int.Parse(_bobinaUtilizada.First().NumeroBobina));

                    if (_bobinaUtilizada.First().NumeroBobina == "0" || ServicioInvMovimiento.ExisteMovimientoDeBobinaUtilizada(_detalle.CodigoBobina))
                        continue;

                    int _idProducto =
                        _produccionesDeDia.First(pro => pro.IdMaquina == _bobinaUtilizada.First().IdMaquina).IdProducto.HasValue ?
                        _produccionesDeDia.First(pro => pro.IdMaquina == _bobinaUtilizada.First().IdMaquina).IdProducto.Value :
                        _pesoPromDelDia.First(pes => pes.IdMaquina == _bobinaUtilizada.First().IdMaquina).IdProducto;

                    invMovimientoBobina _movimientoDeBobina = new invMovimientoBobina
                    {
                        IdAlmacen = 11,
                        IdTipoMovimiento = 17,
                        IdProducto = _detalle.IdProducto.Value,
                        CodigoDeBobina = _detalle.CodigoBobina,
                        IdTurno = _idTurno,
                        IdPlanta = 4,
                        Cantidad = _detalle.Peso.HasValue ? _detalle.Peso.Value : 0,
                        Fecha = _fecha,
                        Aprobado = true,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario
                    };
                    MetodosMovimientoBobina.Insertar(_movimientoDeBobina, conZupla, false);

                    _detalle.Utilizada = true;
                    MetodosProduccionBobinasDetalle.Actualizar(_detalle, conZupla);
                }
                foreach (var _bobinaNoConforme in _bobinasNoConforme
                    .GroupBy(bob => bob.NumeroDeBobina + " - " + bob.FechaDeBobina))
                {
                    List<proProduccionBobinasDetalle> _detalles =
                        ServicioProLaminacion.BuscarDetalleDeProduccionDeBobinaPorFecha(_bobinaNoConforme.First().FechaDeBobina, 4);

                    if (!_detalles.Any(det => det.NumeroBobina == int.Parse(_bobinaNoConforme.First().NumeroDeBobina)))
                        continue;

                    proProduccionBobinasDetalle _detalle = _detalles.First(det => det.NumeroBobina == int.Parse(_bobinaNoConforme.First().NumeroDeBobina));

                    if (_bobinaNoConforme.First().NumeroDeBobina == "0" || ServicioInvMovimiento.ExisteMovimientoDeBobinaUtilizada(_detalle.CodigoBobina))
                        continue;

                    invMovimientoBobina _movimientoDeBobina = new invMovimientoBobina
                    {
                        IdAlmacen = 11,
                        IdTipoMovimiento = 16,
                        IdProducto = _detalle.IdProducto.Value,
                        CodigoDeBobina = _detalle.CodigoBobina,
                        IdTurno = _idTurno,
                        IdPlanta = 4,
                        Cantidad = _detalle.Peso.HasValue ? _detalle.Peso.Value : 0,
                        Fecha = _fecha,
                        Aprobado = true,
                        Usuario = pUsuario,
                        UsuarioQueAprueba = pUsuario
                    };
                    MetodosMovimientoBobina.Insertar(_movimientoDeBobina, conZupla, false);

                    _detalle.Utilizada = true;
                    MetodosProduccionBobinasDetalle.Actualizar(_detalle, conZupla);
                }
                #endregion
                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/", "Produccion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarAusenciaDeSupervisorDePS(string pFecha, string pCodigoDeTurno, string pNombreDeEmpleado, string pTipoDeAusencia, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodosPorPlanta(1).Where(tra => tra.Nombre == pNombreDeEmpleado).First().id;
                int _idTipoDeAusencia = MetodosTipoAusencia.ObtenerTodos(conZupla).Where(tip => tip.CodigoTipoAusencia == pTipoDeAusencia).First().Id;

                rrhhAusencia _ausencia = MetodosAusencia.BuscarPorFechaPlanta(
                    _fecha, 1, conZupla).FirstOrDefault(aus => aus.IdTrabajador == _idTrabajador);
                if (_ausencia == null)
                {
                    _ausencia = new rrhhAusencia
                    {
                        IdPlanta = 1,
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdTrabajador = _idTrabajador,
                        IdTipoAusencia = _idTipoDeAusencia,
                        Usuario = pUsuario
                    };
                    MetodosAusencia.Insertar(_ausencia, conZupla);
                }
                else
                {
                    _ausencia.IdTipoAusencia = _idTipoDeAusencia;
                    _ausencia.Usuario = pUsuario;

                    MetodosAusencia.Actualizar(_ausencia, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Produccion", "Produccion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarAusenciaDeSupervisorDePP(string pFecha, string pCodigoDeTurno, string pNombreDeEmpleado, string pTipoDeAusencia, string pId, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Nombre == pNombreDeEmpleado).First().id;
                int _idTipoDeAusencia = MetodosTipoAusencia.ObtenerTodos(conZupla).Where(tip => tip.CodigoTipoAusencia == pTipoDeAusencia).First().Id;
                int _id = !string.IsNullOrEmpty(pId) ? short.Parse(pId) : 0;

                rrhhAusencia _ausencia = MetodosAusencia.Buscar(_id, conZupla);
                if (_ausencia == null)
                {
                    _ausencia = new rrhhAusencia
                    {
                        IdPlanta = 4,
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdTrabajador = _idTrabajador,
                        IdTipoAusencia = _idTipoDeAusencia,
                        Usuario = pUsuario
                    };
                    MetodosAusencia.Insertar(_ausencia, conZupla);
                }
                else
                {
                    _ausencia.IdTipoAusencia = _idTipoDeAusencia;
                    _ausencia.Usuario = pUsuario;

                    MetodosAusencia.Actualizar(_ausencia, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Produccion", "Produccion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool BorrarAusenciaDeSupervisorDePS(string pId)
        {
            try
            {
                MetodosAusencia.Borrar(short.Parse(pId), conZupla);

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Produccion", "Produccion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public bool ActualizarAusenciaDeIngenieroDeOperacionesPP2(string pFecha, string pCodigoDeTurno, string pNombreDeEmpleado, string pTipoDeAusencia, string pUsuario)
        {
            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int _idTrabajador = MetodosTrabajador.ObtenerTodosPorPlanta(5).Where(tra => tra.Nombre == pNombreDeEmpleado).First().id;
                int _idTipoDeAusencia = MetodosTipoAusencia.ObtenerTodos(conZupla).Where(tip => tip.CodigoTipoAusencia == pTipoDeAusencia).First().Id;

                rrhhAusencia _ausencia = MetodosAusencia.BuscarPorFechaPlanta(
                    _fecha, 5, conZupla).FirstOrDefault(aus => aus.IdTrabajador == _idTrabajador);
                if (_ausencia == null)
                {
                    _ausencia = new rrhhAusencia
                    {
                        IdPlanta = 5,
                        Fecha = _fecha,
                        IdTurno = _idTurno,
                        IdTrabajador = _idTrabajador,
                        IdTipoAusencia = _idTipoDeAusencia,
                        Usuario = pUsuario
                    };
                    MetodosAusencia.Insertar(_ausencia, conZupla);
                }
                else
                {
                    _ausencia.IdTipoAusencia = _idTipoDeAusencia;
                    _ausencia.Usuario = pUsuario;

                    MetodosAusencia.Actualizar(_ausencia, conZupla);
                }

                return true;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Produccion", "Produccion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return false;
            }
        }

        [OperationContract]
        public List<DTOAusencia> ObtenerAusenciasDeSupervisorDePS(string pFecha, string pIdPlanta, string pCodigoDeTurno)
        {
            List<DTOAusencia> _dtoAusencias = new List<DTOAusencia>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;

                List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
                List<proTipoAusencia> _tiposDeAusencia = MetodosTipoAusencia.ObtenerTodos(conZupla);

                MetodosAusencia.BuscarPorFechaPlanta(
                    _fecha, int.Parse(pIdPlanta), conZupla).Where(aus => aus.IdTurno == _idTurno).ToList()
                    .ForEach(aus => _dtoAusencias.Add(new DTOAusencia
                    {
                        Id = aus.Id,
                        NombreDeEmpleado = _trabajadores.Where(tra => tra.id == aus.IdTrabajador).First().Nombre,
                        TipoDeAusencia = _tiposDeAusencia.Where(tip => tip.Id == aus.IdTipoAusencia).First().CodigoTipoAusencia
                    }));

                return _dtoAusencias;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Laminación", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return null;
            }
        }

        [OperationContract]
        public List<DTOAusencia> ObtenerAusenciasDeSupervisorDePP(string pFecha, string pIdPlanta, string pCodigoDeTurno)
        {
            List<DTOAusencia> _dtoAusencias = new List<DTOAusencia>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;

                List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
                List<proTipoAusencia> _tiposDeAusencia = MetodosTipoAusencia.ObtenerTodos(conZupla);

                MetodosAusencia.BuscarPorFechaPlanta(
                    _fecha, int.Parse(pIdPlanta), conZupla).Where(aus => aus.IdTurno == _idTurno).ToList()
                    .ForEach(aus => _dtoAusencias.Add(new DTOAusencia
                    {
                        NombreDeEmpleado = _trabajadores.Where(tra => tra.id == aus.IdTrabajador).First().Nombre,
                        TipoDeAusencia = _tiposDeAusencia.Where(tip => tip.Id == aus.IdTipoAusencia).First().CodigoTipoAusencia
                    }));

                return _dtoAusencias;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Poliestireno2/Termoformado", "Termoformado.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return null;
            }
        }

        [OperationContract]
        public List<DTOAusencia> ObtenerAusenciasDeIngenieroDeOperacionesDePP2(string pFecha, string pIdPlanta, string pCodigoDeTurno)
        {
            List<DTOAusencia> _dtoAusencias = new List<DTOAusencia>();

            try
            {
                DateTime _fecha = DateTime.Parse(pFecha);
                int _idTurno = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;

                List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
                List<proTipoAusencia> _tiposDeAusencia = MetodosTipoAusencia.ObtenerTodos(conZupla);

                MetodosAusencia.BuscarPorFechaPlanta(
                    _fecha, int.Parse(pIdPlanta), conZupla).Where(aus => aus.IdTurno == _idTurno).ToList()
                    .ForEach(aus => _dtoAusencias.Add(new DTOAusencia
                    {
                        NombreDeEmpleado = _trabajadores.Where(tra => tra.id == aus.IdTrabajador).First().Nombre,
                        TipoDeAusencia = _tiposDeAusencia.Where(tip => tip.Id == aus.IdTipoAusencia).First().CodigoTipoAusencia,
                        Id = aus.Id
                    }));

                return _dtoAusencias;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/", "Produccion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return null;
            }
        }

        [OperationContract]
        public List<DTOMaquina> ObtenerMaquinasPorPlanta(int pIdPlanta)
        {
            List<DTOMaquina> _maquinas = new List<DTOMaquina>();
            foreach (proMaquina _maquina in MetodosMaquina.ObtenerTodos(conZupla)
                .Where(maq => maq.IdPlanta.HasValue && maq.IdPlanta.Value == pIdPlanta).ToList())
                _maquinas.Add(new DTOMaquina { Id = _maquina.Id, Nombre = _maquina.Nombre });

            return _maquinas;
        }

        [OperationContract]
        public List<DTOLaminadora> ObtenerLaminadorasPorPlanta(int pIdPlanta)
        {
            List<DTOLaminadora> _laminadoras = new List<DTOLaminadora>();
            foreach (proLaminadora _laminadora in MetodosLaminadora.ObtenerTodos(conZupla)
                .Where(maq => maq.IdPlanta.HasValue && maq.IdPlanta.Value == pIdPlanta).ToList())
                _laminadoras.Add(new DTOLaminadora { Id = _laminadora.Id, Nombre = _laminadora.CodigoLaminadora });

            return _laminadoras;
        }

        [OperationContract]
        public List<DTOTurno> ObtenerTurnos()
        {
            try
            {
                return MetodosTurno.ObtenerTodos(conZupla)
                    .Select(tur => new DTOTurno { Id = tur.Id, CodigoTurno = tur.CodigoTurno })
                    .ToList();
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Operaciones/Laminación", "Laminacion.svc", exp.Message, exp.StackTrace.Replace(" en ", "<br /> * ").Replace(" at ", "<br /> * "));

                return new List<DTOTurno>();
            }
        }

        [OperationContract]
        public List<DTOProducto> ObtenerProductosPorPlanta(int pIdPlanta)
        {
            List<DTOMaquina> _maquinas = ObtenerMaquinasPorPlanta(pIdPlanta);
            List<DTOProducto> _productos = MetodosProducto.ObtenerTodos(conZupla)
                .Select(pro => new DTOProducto { Id = pro.Id, Nombre = pro.CodigoProducto }).ToList();
            List<DTOMaquinaProducto> _maquinaProductos = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinas.Select(maq => maq.Id).ToList())
                .Select(maqPro => new DTOMaquinaProducto { IdMaquina = maqPro.IdMaquina, IdProducto = maqPro.IdProducto })
                .ToList();

            return _productos.Where(pro => _maquinaProductos.Select(maqPro => maqPro.IdProducto).Distinct().Contains(pro.Id))
                .ToList();
        }

        [OperationContract]
        public List<DTOTipoDeMateriaPrima> ObtenerTiposDeMateriaPrima()
        {
            return MetodosTipoMateriaPrima.ObtenerTodos(conZupla)
                .Select(tip => new DTOTipoDeMateriaPrima { CodigoDeTipoDeMateriaPrima = tip.CodigoTipoMateriaPrima })
                .ToList();
        }

        [OperationContract]
        public List<DTOCodigoDeCarton> ObtenerCartones()
        {
            List<int> _idsProducto = ObtenerProductosPorPlanta(5).Select(pro => pro.Id).ToList();
            _idsProducto.AddRange(new int[] { 78, 79, 80 });
            List<invProductoCartonBolsa> _cartones = MetodosProductoCartonBolsa.ObtenerTodos(conZupla)
                .Where(car => _idsProducto.Contains(car.IdProducto) && car.IdCarton != 0).ToList();
            return MetodosArticulo.ObtenerTodos(conZupla)
                .Where(art => _cartones.Select(car => car.IdCarton).Contains(art.Id))
                .Select(car => new DTOCodigoDeCarton { CodigoDeCarton = car.CodigoArticulo })
                .ToList();
        }

        [OperationContract]
        public List<DTOCodigoDeCarton> ObtenerCartonesParaPlanta(int idPlanta)
        {
            List<int> _idsProducto = ObtenerProductosPorPlanta(idPlanta).Select(pro => pro.Id).ToList();
            List<invProductoCartonBolsa> _cartones = MetodosProductoCartonBolsa.ObtenerTodos(conZupla)
                .Where(car => _idsProducto.Contains(car.IdProducto) && car.IdCarton != 0).ToList();
            return MetodosArticulo.ObtenerTodos(conZupla)
                .Where(art => _cartones.Select(car => car.IdCarton).Contains(art.Id))
                .Select(car => new DTOCodigoDeCarton { CodigoDeCarton = car.CodigoArticulo })
                .ToList();
        }

        [OperationContract]
        public List<DTOCodigoDeBolsa> ObtenerBolsas()
        {
            List<int> _idsProducto = ObtenerProductosPorPlanta(5).Select(pro => pro.Id).ToList();
            _idsProducto.AddRange(new int[] { 78, 79, 80 });
            List<invProductoCartonBolsa> _cartones = MetodosProductoCartonBolsa.ObtenerTodos(conZupla)
                .Where(car => _idsProducto.Contains(car.IdProducto) && car.IdBolsa != 0).ToList();
            return MetodosArticulo.ObtenerTodos(conZupla)
                .Where(art => _cartones.Select(car => car.IdBolsa).Contains(art.Id))
                .Select(car => new DTOCodigoDeBolsa { CodigoDeBolsa = car.CodigoArticulo })
                .ToList();
        }

        [OperationContract]
        public List<DTOCodigoDeBolsa> ObtenerBolsasParaPlanta(int idPlanta)
        {
            List<int> _idsProducto = ObtenerProductosPorPlanta(idPlanta).Select(pro => pro.Id).ToList();
            List<invProductoCartonBolsa> _cartones = MetodosProductoCartonBolsa.ObtenerTodos(conZupla)
                .Where(car => _idsProducto.Contains(car.IdProducto) && car.IdBolsa != 0).ToList();
            return MetodosArticulo.ObtenerTodos(conZupla)
                .Where(art => _cartones.Select(car => car.IdBolsa).Contains(art.Id))
                .Select(car => new DTOCodigoDeBolsa { CodigoDeBolsa = car.CodigoArticulo })
                .ToList();
        }

        [OperationContract]
        public List<DTOTiposDeAusencias> ObtenerTiposDeAusencias()
        {
            return MetodosTipoAusencia.ObtenerTodos(conZupla)
                .Select(tip => new DTOTiposDeAusencias { Id = tip.Id, CodigoTipoDeAusencia = tip.CodigoTipoAusencia })
                .OrderBy(aus => aus.CodigoTipoDeAusencia)
                .ToList();
        }

        #region Causas de parada
        [OperationContract]
        public List<DTOGrupoCausaParada> ObtenerGruposCausaParada()
        {
            return MetodosGrupoCausaParada.ObtenerTodos(conZupla)
                .Select(gru => new DTOGrupoCausaParada { Id = gru.Id, CodigoGrupoCausaParada = gru.CodigoGrupoCausaParada })
                .OrderBy(cau => cau.CodigoGrupoCausaParada)
                .ToList();
        }

        [OperationContract]
        public List<DTOSubGrupoCausaParada> ObtenerSubGruposCausaParada()
        {
            return MetodosSubGrupoCausaParada.ObtenerTodos(conZupla)
                .Select(gru => new DTOSubGrupoCausaParada { Id = gru.Id, CodigoSubGrupoCausaParada = gru.CodigoSubGrupoCausaParada, IdGrupoCausaParada = gru.IdGrupoCausaParada })
                .OrderBy(cau => cau.CodigoSubGrupoCausaParada)
                .ToList();
        }

        [OperationContract]
        public List<DTOCausaParada> ObtenerCausasParada()
        {
            List<proSubGrupoCausaParada> _subGruposDeCausaDeParada = MetodosSubGrupoCausaParada.ObtenerTodos(conZupla);
            List<proGrupoCausaParada> _gruposDeCausaDeParada = MetodosGrupoCausaParada.ObtenerTodos(conZupla);

            return MetodosCausaParada.ObtenerTodos(conZupla)
                .Select(gru => new DTOCausaParada
                {
                    Id = gru.Id,
                    CodigoCausaParada = gru.CodigoCausaParada,
                    IdGrupoCausaParada = gru.IdGrupo,
                    CodigoGrupoCausaParada = gru.IdGrupo.HasValue ? _gruposDeCausaDeParada.Where(g => g.Id == gru.IdGrupo.Value).Select(g => g.CodigoGrupoCausaParada).First() : null,
                    IdSubGrupoCausaParada = gru.IdSubGrupoCausaParada,
                    CodigoSubGrupoCausaParada = gru.IdSubGrupoCausaParada.HasValue ? _subGruposDeCausaDeParada.Where(s => s.Id == gru.IdSubGrupoCausaParada.Value).Select(g => g.CodigoSubGrupoCausaParada).First() : null
                })
                .OrderBy(cau => cau.CodigoCausaParada)
                .ToList();
        }

        [OperationContract]
        public List<DTOCausaParada> ObtenerCausasParadaPorGrupo(string pGrupo)
        {
            List<proSubGrupoCausaParada> _subGruposDeCausaDeParada = MetodosSubGrupoCausaParada.ObtenerTodos(conZupla);
            List<proGrupoCausaParada> _gruposDeCausaDeParada = MetodosGrupoCausaParada.ObtenerTodos(conZupla);

            int _idGrupoDeCausaDeParada = MetodosGrupoCausaParada.ObtenerTodos(conZupla).Where(gru => gru.CodigoGrupoCausaParada == pGrupo).First().Id;
            return MetodosCausaParada.ObtenerTodos(conZupla).Where(cau => cau.IdGrupo == _idGrupoDeCausaDeParada)
                .Select(gru => new DTOCausaParada
                {
                    Id = gru.Id,
                    CodigoCausaParada = gru.CodigoCausaParada,
                    IdGrupoCausaParada = gru.IdGrupo,
                    CodigoGrupoCausaParada = gru.IdGrupo.HasValue ? _gruposDeCausaDeParada.Where(g => g.Id == gru.IdGrupo.Value).Select(g => g.CodigoGrupoCausaParada).First() : null,
                    IdSubGrupoCausaParada = gru.IdSubGrupoCausaParada,
                    CodigoSubGrupoCausaParada = gru.IdSubGrupoCausaParada.HasValue ? _subGruposDeCausaDeParada.Where(s => s.Id == gru.IdSubGrupoCausaParada.Value).Select(g => g.CodigoSubGrupoCausaParada).First() : null
                })
                .OrderBy(cau => cau.CodigoCausaParada)
                .ToList();
        }
        #endregion
    }
}