using Datos.Compras;
using Datos.Inventario;
using Datos.Produccion;
using Datos.ProduccionTemporal;
using Datos.RRHH;
using Dominio.Compras;
using Dominio.Inventario;
using Dominio.Produccion;
using Dominio.ProduccionTemporal;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Linq;
using Transversal.DTOs.Operaciones;

namespace Aplicacion.Operaciones
{
    public partial class ServicioProTrazabilidad
    {
        public static DTOTraza Trazar(string planta, string color, string selloDeTrazabilidad)
        {
            List<proMaquina> maquinas = MetodosMaquina.ObtenerTodos();
            List<proTurno> turnos = MetodosTurno.ObtenerTodos();
            List<rrhhTrabajador> trabajadores = MetodosTrabajador.ObtenerTodos();
            List<proProducto> productos = MetodosProducto.ObtenerTodos();

            proMaquina maquina = new proMaquina();
            proTurno turno = new proTurno();
            proProduccion produccion = new proProduccion();

            Func<int, List<invLote>, List<invArticulo>, List<invProductoCartonBolsa>, List<invMovimiento>,
                List<invRequisicion>, List<invRequisicionDetalle>, List<comRecepcion>,
                List<comOrdenCompra>, List<comOrdenCompraDetalle>, List<DTOBobinaDeEmpaqueCarton>> BuscarLoteDeBolsaCarton = (pIdBolsaCarton, pLotes, pArticulos, pProductosCartonBolsa,
                    pMovimientos, pRequisiciones, pRequisicionesDetalles, pRecepciones, pOcs, pDetallesDeOcs) =>
            {
                List<DTOBobinaDeEmpaqueCarton> dTOBobinaDeEmpaqueCartones = new List<DTOBobinaDeEmpaqueCarton>();

                try
                {

                    List<int> _idsMovimientosDeArticulo =
                pMovimientos.Where(mov => pIdBolsaCarton == mov.IdArticulo).Select(mov => mov.Id).ToList();

                    List<invRequisicionDetalle> _detallesDeRequisicionDeArticulo = pRequisicionesDetalles.Where(reqDet => _idsMovimientosDeArticulo.Contains(reqDet.IdMovimiento)).ToList();
                    foreach (invRequisicion _requisicion in pRequisiciones)
                    {
                        if (_detallesDeRequisicionDeArticulo.Any(det => det.IdRequisicion == _requisicion.Id))
                        {
                            List<invRequisicionDetalle> _detallesDeRequisicion = _detallesDeRequisicionDeArticulo.Where(req => req.IdRequisicion == _requisicion.Id).ToList();
                            invMovimiento _movimientoDeArticuloRequisicion = pMovimientos.FirstOrDefault(mov => _detallesDeRequisicion.Any(det => det.IdMovimiento == mov.Id) &&
                                                                            pIdBolsaCarton == mov.IdArticulo);
                            if (_movimientoDeArticuloRequisicion == null)
                                continue;

                            string _numeroDeLote = pLotes.First(lot => lot.Id == _movimientoDeArticuloRequisicion.IdLote).NumeroLote;
                            string _ocReferencia = "";
                            DateTime? _fechaDeCompra = (DateTime?)null;
                            DateTime? _fechaDeRecepcion = (DateTime?)null;

                            List<int> _idsOcsConLote = pRecepciones.Where(rec => rec.NumeroDeLote == _numeroDeLote).Select(rec => rec.IdOrdenCompra).ToList();
                            List<comOrdenCompra> _ocsConLote = pOcs.Where(oc => _idsOcsConLote.Contains(oc.Id)).ToList();
                            foreach (comOrdenCompra _oc in _ocsConLote)
                            {
                                int _numeroDeItem = pRecepciones.First(rec => rec.NumeroDeLote == _numeroDeLote).NumeroItem;
                                List<comOrdenCompraDetalle> _detallesDeOcsConLote = pDetallesDeOcs.Where(detOc => _oc.Id == detOc.IdOrdenCompra).ToList();
                                if (_detallesDeOcsConLote.Any(det => det.IdArticulo == pIdBolsaCarton))
                                {
                                    _ocReferencia = _oc.NumeroOrdenCompra;
                                    _fechaDeCompra = _oc.Fecha;
                                    _fechaDeRecepcion = pRecepciones.Any(rec => rec.IdOrdenCompra == _oc.Id && rec.NumeroDeLote == _numeroDeLote) ? pRecepciones.First(rec => rec.IdOrdenCompra == _oc.Id && rec.NumeroDeLote == _numeroDeLote).Fecha : (DateTime?)null;

                                    break;
                                }
                            }

                            dTOBobinaDeEmpaqueCartones.Add(new DTOBobinaDeEmpaqueCarton
                            {
                                Lote = _numeroDeLote,
                                Referencia = _ocReferencia,
                                FechaDeCompra = _fechaDeCompra.HasValue ? _fechaDeCompra.Value : (DateTime?)null,
                                FechaDeRecepcion = _fechaDeRecepcion.HasValue ? _fechaDeRecepcion.Value : (DateTime?)null
                            }
                                );

                            return dTOBobinaDeEmpaqueCartones;
                        }
                    }

                    return dTOBobinaDeEmpaqueCartones;
                }
                catch (Exception ex)
                {

                }

                return dTOBobinaDeEmpaqueCartones;
            };

            DTOTraza dTOTraza = new DTOTraza();

            try
            {
                DateTime fecha = new DateTime(2000 + int.Parse(selloDeTrazabilidad.Substring(4, 2)), int.Parse(selloDeTrazabilidad.Substring(2, 2)), int.Parse(selloDeTrazabilidad.Substring(0, 2)));

                switch (planta)
                {
                    case "PS":
                        maquina = maquinas.First(maq => maq.Nombre.EndsWith("TF-1" + selloDeTrazabilidad.Substring(6, 2)));
                        turno = turnos.First(tur => tur.CodigoTurno.EndsWith(color == "Azul-Negro" ? "T1" : "T2"));

                        produccion = MetodosProduccion.BuscarPorFechaPlantaMaquinaTurno(fecha, 1, maquina.Id, turno.Id);
                        break;
                    case "PP":
                        int _numeroDeMaquina = int.Parse(selloDeTrazabilidad.Substring(6, 1));
                        maquina = maquinas.First(maq => maq.Nombre.EndsWith("TF-1" + (_numeroDeMaquina >= 4 ? "2" : "5") + _numeroDeMaquina.ToString()));
                        turno = turnos.First(tur => tur.CodigoTurno.EndsWith(selloDeTrazabilidad.Substring(7, 1)));

                        produccion = MetodosProduccion.BuscarPorFechaPlantaMaquinaTurno(fecha, 4, maquina.Id, turno.Id);
                        break;
                    case "PP2":
                        maquina = maquinas.First(maq => maq.Nombre.EndsWith("L-0" + selloDeTrazabilidad.Substring(7, 1)));
                        turno = turnos.First(tur => tur.CodigoTurno.EndsWith(selloDeTrazabilidad.Substring(6, 1)));

                        produccion = MetodosProduccion.BuscarPorFechaPlantaMaquinaTurno(fecha, 5, maquina.Id, turno.Id);
                        break;
                    default:
                        break;
                }

                if (produccion == null)
                    return dTOTraza;

                dTOTraza.Fecha = produccion.Fecha.ToShortDateString();
                dTOTraza.Maquina = maquina.Nombre;
                dTOTraza.Turno = turno.CodigoTurno;
                dTOTraza.Producto = productos.First(pro => pro.Id == produccion.IdProducto.Value).CodigoProducto;
                dTOTraza.TotalDeCajas = produccion.CajasBulto;

                if (produccion.IdOperador.HasValue)
                    dTOTraza.Operadores.Add(trabajadores.First(tra => tra.id == produccion.IdOperador.Value).Nombre);
                if (produccion.IdOperador2.HasValue)
                    dTOTraza.Operadores.Add(trabajadores.First(tra => tra.id == produccion.IdOperador2.Value).Nombre);
                if (produccion.IdOperador3.HasValue)
                    dTOTraza.Operadores.Add(trabajadores.First(tra => tra.id == produccion.IdOperador3.Value).Nombre);

                if (produccion.IdPlanta == 1 || produccion.IdPlanta == 4)
                {
                    List<proProduccionEmpacador> produccionEmpacadores = MetodosProduccionEmpacador.BuscarPorIdsProduccion(new List<int> { produccion.Id });
                    produccionEmpacadores.ForEach(proEmp => { dTOTraza.Empacadores.Add(trabajadores.First(tra => tra.id == proEmp.IdTrabajador).Nombre); });
                }
                else
                {
                    foreach (proAyudanteDeLinea ayudanteDeLinea in MetodosAyudanteDeLinea.BuscarPorIdProduccionTemporal(
                        MetodosProduccionTemporal.BuscarPorFechaPlantaMaquinaTurno(produccion.Fecha, produccion.IdPlanta, produccion.IdMaquina, produccion.IdTurno).Id)
                        )
                        dTOTraza.Empacadores.Add(ayudanteDeLinea.Empacador);
                }

                List<invLote> lotes = MetodosLote.ObtenerTodos();
                List<proPlanta> plantas = MetodosPlanta.ObtenerTodos();
                List<invArticulo> articulos = MetodosArticulo.ObtenerTodos();
                List<invProductoCartonBolsa> productosCartonBolsa = MetodosProductoCartonBolsa.ObtenerTodos();
                List<invMovimiento> movimientos = MetodosMovimiento.ObtenerTodos().Where(mov => mov.IdTipoMovimiento == 7).ToList();
                List<invRequisicion> requisiciones = MetodosRequisicion.ObtenerTodos()
                    .Where(req => req.Fecha <= fecha)
                    .Where(req => req.RequisicionDevolucion).OrderByDescending(req => req.Fecha).ThenByDescending(req => req.IdTurno)
                    .Where(req => req.IdPlanta == plantas.First(p => p.Nombre == planta).Id).ToList();
                List<invRequisicionDetalle> requisicionesDetalles = MetodosRequisicionDetalle.ObtenerTodos();
                List<comRecepcion> recepciones = MetodosRecepcion.ObtenerTodos()
                    .Where(rec => rec.Fecha <= fecha).OrderByDescending(rec => rec.Fecha).ToList();
                List<comOrdenCompra> ocs = MetodosOrdenCompra.ObtenerTodos();
                List<comOrdenCompraDetalle> detallesDeOcs = MetodosOrdenCompraDetalle.ObtenerTodos();

                #region buscar bobina utilizada
                List<proBobinaUtilizada> bobinasUtilizadas = MetodosBobinaUtilizada.BuscarPorFechaMaquinaTurno(
                    produccion.Fecha,
                    produccion.IdMaquina,
                    produccion.IdTurno);

                foreach (proBobinaUtilizada bobinaUtilizada in bobinasUtilizadas)
                    dTOTraza.BobinasUtilizadas.Add(new DTOBobinaUtilizada
                    {
                        FechaDeFabricacion = bobinaUtilizada.FechaDeBobina,
                        NumeroDeBobina = int.Parse(bobinaUtilizada.NumeroBobina),
                        TurnoDeFabricacion = turnos.First(t => t.Id == bobinaUtilizada.IdTurnoDeBobina).CodigoTurno,
                        Operador = trabajadores.First(t => t.id == bobinaUtilizada.IdOperadorDeBobina).Nombre,
                        PesoDeCaja = bobinaUtilizada.PesoCaja.HasValue ? bobinaUtilizada.PesoCaja.Value : (decimal?)null
                    }
                    );
                #endregion

                #region busca lote de bolsa
                int idBolsa = productosCartonBolsa.First(carBol => carBol.IdProducto == produccion.IdProducto.Value).IdBolsa;
                dTOTraza.Insumos.BobinasDeEmpaque = BuscarLoteDeBolsaCarton(idBolsa,
                    lotes, articulos, productosCartonBolsa, movimientos,
                    requisiciones, requisicionesDetalles, recepciones,
                    ocs, detallesDeOcs);
                #endregion

                #region busca lote de carton
                int idCarton = productosCartonBolsa.First(carBol => carBol.IdProducto == produccion.IdProducto.Value).IdCarton;
                dTOTraza.Insumos.Cartones = BuscarLoteDeBolsaCarton(idCarton,
                    lotes, articulos, productosCartonBolsa, movimientos,
                    requisiciones, requisicionesDetalles, recepciones,
                    ocs, detallesDeOcs);
                #endregion

                #region busca lote de MP
                List<invArticuloTipoMateriaPrima> articulosMP = MetodosArticuloTipoMateriaPrima.ObtenerTodos();
                List<invMateriaPrimaTipoMateriaPrima> mpTipoMP = MetodosMateriaPrimaTipoMateriaPrima.ObtenerTodos();
                List<invMovimientoMateriaPrima> movimientosMP = MetodosMovimientoMateriaPrima.ObtenerTodos().Where(mov => mov.IdTipoMovimiento == 9).ToList();
                List<invRequisicionMateriaPrima> requisicionesMP = MetodosRequisicionMateriaPrima.ObtenerTodos()
                    .Where(req => req.Fecha <= fecha)
                    .Where(req => req.RequisicionMateriaPrimaDevolucion).OrderByDescending(req => req.Fecha).ThenByDescending(req => req.IdTurno)
                    .Where(req => req.IdPlanta == plantas.First(p => p.Nombre == planta).Id).ToList();
                List<invRequisicionMateriaPrimaDetalle> requisicionesDetallesMP = MetodosRequisicionMateriaPrimaDetalle.ObtenerTodos();
                List<invTipoMateriaPrima> tiposMP = MetodosTipoMateriaPrima.ObtenerTodos();

                invRequisicionMateriaPrima requisicion = requisicionesMP.First();

                List<invRequisicionMateriaPrimaDetalle> detallesDeRequisicionDeMP = requisicionesDetallesMP.Where(req => req.IdRequisicionMateriaPrima == requisicion.Id).ToList();
                List<invMovimientoMateriaPrima> movimientosDeMPRequisicion = movimientosMP.Where(mov => detallesDeRequisicionDeMP.Any(det => det.IdMovimiento == mov.Id)).ToList();

                foreach (invMovimientoMateriaPrima movimientoDeMP in movimientosDeMPRequisicion)
                {
                    int idArticulo = articulosMP.First(art => art.IdTipoMateriaPrima == movimientoDeMP.IdTipoMateriaPrima).IdArticulo;
                    string numeroDeLote = lotes.First(lot => lot.Id == movimientoDeMP.IdLote).NumeroLote;
                    int numeroDeItem = recepciones.First(rec => rec.NumeroDeLote == numeroDeLote).NumeroItem;
                    string ocReferencia = "";
                    DateTime? fechaDeCompra = (DateTime?)null;
                    DateTime? fechaDeRecepcion = (DateTime?)null;

                    List<int> idsOcsConLote = recepciones.Where(rec => rec.NumeroDeLote == numeroDeLote).Select(rec => rec.IdOrdenCompra).ToList();
                    List<comOrdenCompra> ocsConLote = ocs.Where(oc => idsOcsConLote.Contains(oc.Id)).ToList();
                    foreach (comOrdenCompra oc in ocsConLote)
                    {
                        List<comOrdenCompraDetalle> detallesDeOcsConLote = detallesDeOcs.Where(detOc => oc.Id == detOc.IdOrdenCompra).ToList();

                        if (detallesDeOcsConLote.Any(det => det.IdArticulo == idArticulo))
                        {
                            ocReferencia = oc.NumeroOrdenCompra;
                            fechaDeCompra = oc.Fecha;
                            fechaDeRecepcion = recepciones.First(rec => rec.NumeroDeLote == numeroDeLote).Fecha;

                            break;
                        }
                    }

                    dTOTraza.MateriaPrima.Add(new DTOMateriaPrima
                    {
                        Lote = numeroDeLote,
                        Referencia = ocReferencia,
                        FechaDeCompra = fechaDeCompra.HasValue ? fechaDeCompra.Value : (DateTime?)null,
                        FechaDeRecepcion = fechaDeRecepcion.HasValue ? fechaDeRecepcion.Value : (DateTime?)null
                    });
                    
                }
                #endregion
            }
            catch (Exception ex)
            {

            }

            return dTOTraza;
        }
    }
}
