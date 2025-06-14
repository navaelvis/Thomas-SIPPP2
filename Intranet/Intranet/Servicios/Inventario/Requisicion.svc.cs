using Aplicacion.Inventario;
using Datos;
using Datos.Inventario;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.Inventario;
using Dominio.Produccion;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using Transversal.DTOs.Inventario;
using Transversal.Enums;

namespace Servicios.Inventario
{
    [ServiceContract]
    public class Requisicion
    {
        private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

        [OperationContract]
        public bool ActualizarMovimientoDeRequisicionDeIngenieroDeOperacionesDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeSupervisor, 
            string pUbicacion, string pCodigoDeTipoDeCartonBobina, string pCantidad, string pNumeroDeLote, string pId, string pUsuario)
        {
            try
            {
                DateTime pFecha1 = DateTime.Parse(pFecha);
                int id1 = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int id2 = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int id3 = MetodosTrabajador.ObtenerTodosPorPlanta(5).Where(tra => tra.Nombre == pNombreDeSupervisor).First().id;
                int id4 = MetodosArticulo.BuscarPorCodigo(pCodigoDeTipoDeCartonBobina, conZupla).Id;
                Decimal pCantidad1 = Decimal.Parse(pCantidad.Replace('.', ','));
                int id5 = MetodosLote.BuscarPorNumero(pNumeroDeLote, conZupla).Id;
                string _ubicacion = pUbicacion.Replace("-", "").Replace(" ", "");
                
                invRequisicion invRequisicion = MetodosRequisicion.BuscarRequisicionPorFechaTurnoPlanta(pFecha1, id1, 5, conZupla);
                if (pId == "0" || pId == "")
                {
                    if (invRequisicion != null)
                    {
                        ServicioInvMovimiento.AgregarDetalleDeRequisicion(invRequisicion.Id, 5, id4, _ubicacion, pCantidad1, pNumeroDeLote, pUsuario, false);
                    }
                    else
                    {
                        DateTime pFecha2 = pFecha1;
                        int pIdTurno = id1;
                        int pIdPlanta = 5;
                        List<DTOProductoCartonBolsa> pProductosCartonBolsa = new List<DTOProductoCartonBolsa>();
                        pProductosCartonBolsa.Add(new DTOProductoCartonBolsa()
                        {
                            IdCarton = id4,
                            Cajas = pCantidad1,
                            LoteCajas = pNumeroDeLote,
                            Ubicacion = _ubicacion
                        });
                        int pIdAlmacen = 5;
                        string pUsuario1 = pUsuario;
                        int num = 0;
                        ServicioInvMovimiento.GenerarRequisicionCartonesBolsas(pFecha2, pIdTurno, pIdPlanta, pProductosCartonBolsa, pIdAlmacen, pUsuario1, num != 0);
                    }
                }
                else
                    ServicioInvMovimiento.ActualizarDetalleDeRequisicion(invRequisicion.Id, 5, int.Parse(pId), id4, _ubicacion, pCantidad1, pNumeroDeLote, pUsuario, false);
                
                ServicioInvMovimiento.GenerarMovimientoDeInventarioDeBolsaCartonAprobadoDeSalida(_ubicacion.Substring(0, 3),
                    _ubicacion.Substring(0, 6), _ubicacion.Substring(6, 2), _ubicacion.Substring(8, 3), pCantidad1, pUsuario);

                return true;
            }
            catch (Exception ex)
            {
                Transversal.Utilidades.Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Inventario", "Requisicion.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                return false;
            }
        }

        [OperationContract]
        public bool ActualizarDevolucionDeRequisicionDeIngenieroDeOperacionesDePP2(string pFecha, string pCodigoDeTurno, string pCodigoDeMaquina, string pNombreDeSupervisor,
            string pUbicacion, string pCodigoDeTipoDeCartonBobina, string pCantidad, string pNumeroDeLote, string pId, string pUsuario)
        {
            try
            {
                DateTime pFecha1 = DateTime.Parse(pFecha);
                int id1 = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                int id2 = MetodosMaquina.BuscarPorNombre(pCodigoDeMaquina, conZupla).Id;
                int id3 = MetodosTrabajador.ObtenerTodosPorPlanta(5).Where(tra => tra.Nombre == pNombreDeSupervisor).First().id;
                int id4 = MetodosArticulo.BuscarPorCodigo(pCodigoDeTipoDeCartonBobina, conZupla).Id;
                Decimal pCantidad1 = Decimal.Parse(pCantidad.Replace('.', ','));
                int id5 = MetodosLote.BuscarPorNumero(pNumeroDeLote, conZupla).Id;
                string _ubicacion = pUbicacion.Replace("-", "").Replace(" ", "");

                invRequisicion invRequisicion = MetodosRequisicion.BuscarDevolucionPorFechaTurnoPlanta(pFecha1, id1, 5, conZupla);
                if (pId == "0" || pId == "")
                {
                    if (invRequisicion != null)
                    {
                        ServicioInvMovimiento.AgregarDetalleDeDevolucion(invRequisicion.Id, 5, id4, _ubicacion, pCantidad1, pNumeroDeLote, pUsuario, false);
                    }
                    else
                    {
                        DateTime pFecha2 = pFecha1;
                        int pIdTurno = id1;
                        int pIdPlanta = 5;
                        List<DTOProductoCartonBolsa> pProductosCartonBolsa = new List<DTOProductoCartonBolsa>();
                        pProductosCartonBolsa.Add(new DTOProductoCartonBolsa()
                        {
                            IdCarton = id4,
                            Cajas = pCantidad1,
                            LoteCajas = pNumeroDeLote,
                            Ubicacion = _ubicacion
                        });
                        int pIdAlmacen = 5;
                        string pUsuario1 = pUsuario;
                        int num = 0;
                        ServicioInvMovimiento.GenerarDevolucionCartonesBolsas(pFecha2, pIdTurno, pIdPlanta, pProductosCartonBolsa, pIdAlmacen, pUsuario1, num != 0);
                    }
                }
                else
                    ServicioInvMovimiento.ActualizarDetalleDeRequisicion(invRequisicion.Id, 5, int.Parse(pId), id4, _ubicacion, pCantidad1, pNumeroDeLote, pUsuario, false);

                ServicioInvMovimiento.GenerarMovimientoDeInventarioDeBolsaCartonAprobadoDeEntrada(_ubicacion.Substring(0, 3),
                    _ubicacion.Substring(0, 6), _ubicacion.Substring(6, 2), _ubicacion.Substring(8, 3), id4, pCantidad1, pNumeroDeLote, pUsuario);
                return true;
            }
            catch (Exception ex)
            {
                Transversal.Utilidades.Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Inventario", "Requisicion.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                return false;
            }
        }

        [OperationContract]
        public bool BorrarMovimientoDeRequisicionDeIngenieroDeOperacionesDePP2(string pId)
        {
            try
            {
                ServicioInvMovimiento.BorrarMovimientoDeRequisicion(int.Parse(pId), false);
                return true;
            }
            catch (Exception ex)
            {
                Transversal.Utilidades.Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Inventario", "Requisicion.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                return false;
            }
        }

        [OperationContract]
        public List<DTOCartonBobinaDeIngenieroDeOperacionesDePP2> ObtenerCartonBobinaDeIngenieroDeLineaDePP2(string pFecha, string pCodigoDeTurno)
        {
            try
            {
                DateTime pFecha1 = DateTime.Parse(pFecha);
                int id1 = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                List<DTOCartonBobinaDeIngenieroDeOperacionesDePP2> operacionesDePp2List = new List<DTOCartonBobinaDeIngenieroDeOperacionesDePP2>();
                List<invArticulo> source1 = MetodosArticulo.ObtenerTodos(conZupla);
                List<invLote> source2 = MetodosLote.ObtenerTodos(conZupla);
                int pIdTurno = id1;
                int pIdPlanta = 5;

                invRequisicion invRequisicion = MetodosRequisicion.BuscarRequisicionPorFechaTurnoPlanta(pFecha1, pIdTurno, pIdPlanta, conZupla);
                if (invRequisicion != null)
                {
                    List<invRequisicionDetalle> source3 = MetodosRequisicionDetalle.BuscarPorRequisicion(invRequisicion.Id, conZupla);
                    List<invMovimiento> _movimientos = MetodosMovimiento.BuscarPorIdsMovimiento(source3.Select(det => det.IdMovimiento).ToList(), conZupla);
                    //List<invMovimientoBolsaCarton> _movimientosBolsasCartones = MetodosMovimientoBolsaCarton.ObtenerTodos(conZupla);

                    foreach (invRequisicionDetalle requisicionDetalle in source3)
                    {
                        invRequisicionDetalle _detalle = requisicionDetalle;
                        invMovimiento _movimiento = _movimientos.First(mov => mov.Id == _detalle.IdMovimiento);

                        operacionesDePp2List.Add(new DTOCartonBobinaDeIngenieroDeOperacionesDePP2()
                        {
                            Id = _movimiento.Id,
                            IdTipoDeCartonBobina = _movimiento.IdArticulo,
                            CodigoDeCartonBobina = source1.First(art => art.Id == _movimiento.IdArticulo).CodigoArticulo,
                            Cantidad = _movimiento.Cantidad,
                            IdLote = _movimiento.IdLote.Value,
                            NumeroDeLote = source2.First(lot =>
                            {
                                int id = lot.Id;
                                int? idLote = _movimiento.IdLote;
                                int valueOrDefault = idLote.GetValueOrDefault();
                                if (id != valueOrDefault)
                                    return false;
                                return idLote.HasValue;
                            }).NumeroLote,
                            Ubicacion = _movimiento.Ubicacion
                        });
                    }
                }
                return operacionesDePp2List;
            }
            catch (Exception ex)
            {
                Transversal.Utilidades.Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Inventario", "Requisicion.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                return new List<DTOCartonBobinaDeIngenieroDeOperacionesDePP2>();
            }
        }
        
        [OperationContract]
        public List<DTOCartonBobinaDeIngenieroDeOperacionesDePP2> ObtenerDevolucionesCartonBobinaDeIngenieroDeLineaDePP2(string pFecha, string pCodigoDeTurno)
        {
            try
            {
                DateTime pFecha1 = DateTime.Parse(pFecha);
                int id1 = MetodosTurno.ObtenerTodos(conZupla).Where(tur => tur.CodigoTurno == pCodigoDeTurno).First().Id;
                List<DTOCartonBobinaDeIngenieroDeOperacionesDePP2> operacionesDePp2List = new List<DTOCartonBobinaDeIngenieroDeOperacionesDePP2>();
                List<invArticulo> source1 = MetodosArticulo.ObtenerTodos(conZupla);
                List<invLote> source2 = MetodosLote.ObtenerTodos(conZupla);
                int pIdTurno = id1;
                int pIdPlanta = 5;

                invRequisicion invRequisicion = MetodosRequisicion.BuscarDevolucionPorFechaTurnoPlanta(pFecha1, pIdTurno, pIdPlanta, conZupla);
                if (invRequisicion != null)
                {
                    List<invRequisicionDetalle> source3 = MetodosRequisicionDetalle.BuscarPorRequisicion(invRequisicion.Id, conZupla);
                    List<invMovimiento> _movimientos = MetodosMovimiento.BuscarPorIdsMovimiento(source3.Select(det => det.IdMovimiento).ToList(), conZupla);
                    foreach (invRequisicionDetalle requisicionDetalle in source3)
                    {
                        invRequisicionDetalle _detalle = requisicionDetalle;
                        invMovimiento _movimiento = _movimientos.First(mov => mov.Id == _detalle.IdMovimiento);

                        operacionesDePp2List.Add(new DTOCartonBobinaDeIngenieroDeOperacionesDePP2()
                        {
                            Id = _movimiento.Id,
                            IdTipoDeCartonBobina = _movimiento.IdArticulo,
                            CodigoDeCartonBobina = source1.First(art => art.Id == _movimiento.IdArticulo).CodigoArticulo,
                            Cantidad = _movimiento.Cantidad,
                            IdLote = _movimiento.IdLote.Value,
                            NumeroDeLote = source2.First(lot =>
                            {
                                int id = lot.Id;
                                int? idLote = _movimiento.IdLote;
                                int valueOrDefault = idLote.GetValueOrDefault();
                                if (id != valueOrDefault)
                                    return false;
                                return idLote.HasValue;
                            }).NumeroLote,
                            Ubicacion = _movimiento.Ubicacion
                        });
                    }
                }
                return operacionesDePp2List;
            }
            catch (Exception ex)
            {
                Transversal.Utilidades.Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "Servicios/Inventario", "Requisicion.svc", ex.Message, ex.StackTrace.Replace(" en ", "<br /><br /> * ").Replace(" at ", "<br /><br /> * "));
                return new List<DTOCartonBobinaDeIngenieroDeOperacionesDePP2>();
            }
        }
    }
}