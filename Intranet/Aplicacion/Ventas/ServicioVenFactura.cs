using Datos.Inventario;
using Datos.SAP;
using Datos.Ventas;
using Dominio.Inventario;
using Dominio.Produccion;
using Dominio.SAP;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Linq;
using Transversal.DTOs.Ventas;

namespace Aplicacion.Ventas
{
    public partial class ServicioVenFactura
    {
        public static List<DTOResumenDeResultado> ObtenerResumenDeResultado(int ano, int mes)
        {
            List<DTOResumenDeResultado> resultado = new List<DTOResumenDeResultado>();

            List<venProducto> productosVentor = Datos.Ventas.MetodosProducto.ObtenerTodos();
            List<venCuota> cuotas = MetodosCuota.BuscarParaMes(ano, mes);
            List<venFactura> facturaParaMes = MetodosFactura.BuscarPorMes(ano, mes);
            List<venFacturaDetalle> detallesDeFacturas = MetodosFacturaDetalle.BuscarPorNumesDocu(facturaParaMes.Select(fac => fac.NumeDocu).ToList());
            #region Mariangela
            if (ano == 2017 && mes == 4 ||
                ano == 2017 && mes == 7)
                facturaParaMes = facturaParaMes.Where(fac => !new string[] { "000053946", "000054464" }.Contains(fac.NumeDocu)).ToList();
            facturaParaMes = facturaParaMes.Where(fac => !new string[] { "000017389", "000017390", "000017391", "000017392", "000017393" }.Contains(fac.NumeDocu)).ToList();
            #endregion

            foreach (var ruta in facturaParaMes.GroupBy(fac => fac.CodiRuta.Trim()))
            {
                var detallesDeFacturasParaRuta = detallesDeFacturas.Where(det => ruta.Where(fac => fac.TipoDocu.Trim() == "FA").Select(fac => fac.NumeDocu).Contains(det.NumeDocu)).ToList();
                var detallesDeDevolucionesParaRuta = detallesDeFacturas.Where(det => ruta.Where(fac => fac.TipoDocu.Trim() == "DV").Select(fac => fac.NumeDocu).Contains(det.NumeDocu)).ToList();
                var sumaDetallesDeFacturasFarmatodoParaRuta = 0;
                foreach (var producto in detallesDeFacturasParaRuta.GroupBy(det => det.CodiProd))
                {
                    if (producto.Key.StartsWith("F") || producto.Key.StartsWith("0F") || producto.Key.StartsWith("00F"))
                        sumaDetallesDeFacturasFarmatodoParaRuta += (int)Math.Ceiling(producto.Sum(det => det.Cajas) / (decimal)productosVentor.First(pro => pro.CodiProd == producto.Key).CajaPale);
                }
                var sumaDetallesDeFacturasSINFarmatodoParaRuta = detallesDeFacturasParaRuta.Where(det => !det.CodiProd.StartsWith("F") && !det.CodiProd.StartsWith("0F") && !det.CodiProd.StartsWith("00F")).Sum(det => det.Cajas);

                var sumaDetallesDeDevolucionesFarmatodoParaRuta = 0;
                foreach (var producto in detallesDeDevolucionesParaRuta.GroupBy(det => det.CodiProd))
                {
                    if (producto.Key.StartsWith("F") || producto.Key.StartsWith("0F") || producto.Key.StartsWith("00F"))
                        sumaDetallesDeDevolucionesFarmatodoParaRuta += (int)Math.Ceiling(producto.Sum(det => det.Cajas) / (decimal)productosVentor.First(pro => pro.CodiProd == producto.Key).CajaPale);
                }
                var sumaDetallesDeDevolucionesSINFarmatodoParaRuta = detallesDeDevolucionesParaRuta.Where(det => !det.CodiProd.StartsWith("F") && !det.CodiProd.StartsWith("0F") && !det.CodiProd.StartsWith("00F")).Sum(det => det.Cajas);

                resultado.Add(new DTOResumenDeResultado
                {
                    Ruta = ruta.Key.Trim(),
                    Cuota = cuotas.Where(cuo => cuo.CodiRuta.Trim() == ruta.Key.Trim()).Sum(cuo => cuo.CuotaProducto),
                    Cumplimiento = (sumaDetallesDeFacturasSINFarmatodoParaRuta + sumaDetallesDeFacturasFarmatodoParaRuta) - (sumaDetallesDeDevolucionesSINFarmatodoParaRuta + sumaDetallesDeDevolucionesFarmatodoParaRuta)
                });
            }

            return resultado;
        }

        public static List<DTOCajasPorCategoria> BuscarFacturasPorMes(int ano, int mes)
        {
            List<DTOCajasPorCategoria> resultado = new List<DTOCajasPorCategoria>();
            List<Categoria> categoriasRes = new List<Categoria>();
            List<Estado> estadosRes = new List<Estado>();

            List<venProducto> productosVentor = Datos.Ventas.MetodosProducto.ObtenerTodos();
            List<venCliente> clientes = MetodosCliente.ObtenerTodos();
            List<venTipoCliente> tiposCliente = MetodosTipoCliente.ObtenerTodos();
            List<venGrupoCliente> gruposCliente = MetodosGrupoCliente.ObtenerTodos();
            List<venEstado> estados = MetodosEstado.ObtenerTodos();
            List<venFactura> facturasEnMes = MetodosFactura.BuscarPorMes(ano, mes);
            #region Mariangela
            if (ano == 2017 && mes == 4 ||
                ano == 2017 && mes == 7)
                facturasEnMes = facturasEnMes.Where(fac => !new string[] { "000053946", "000054464" }.Contains(fac.NumeDocu)).ToList();
            facturasEnMes = facturasEnMes.Where(fac => !new string[] {
                "000017389", "000017390", "000017391", "000017392", "000017393"
            }.Contains(fac.NumeDocu)).ToList();
            #endregion
            List<venFacturaDetalle> detallesDeFacturasSINFarmatodo = MetodosFacturaDetalle.BuscarPorNumesDocu(facturasEnMes.Where(fac => !fac.CodiClie.Contains("2330")).Select(fac => fac.NumeDocu).ToList());
            List<venFacturaDetalle> detallesDeFacturasFarmatodo = MetodosFacturaDetalle.BuscarPorNumesDocu(facturasEnMes.Where(fac => fac.CodiClie.Contains("2330")).Select(fac => fac.NumeDocu).ToList());

            decimal sumaCajasVendidasSINFarmatodo = detallesDeFacturasSINFarmatodo.Sum(det => facturasEnMes.Where(fac => fac.TipoDocu.Trim() == "FA").Select(fac => fac.NumeDocu).Contains(det.NumeDocu) ? det.Cajas : 0)
                -
                detallesDeFacturasSINFarmatodo.Sum(det => facturasEnMes.Where(fac => fac.TipoDocu.Trim() == "DV").Select(fac => fac.NumeDocu).Contains(det.NumeDocu) ? det.Cajas : 0);
            decimal sumaCajasVendidasFarmatodo = detallesDeFacturasFarmatodo.Sum(det => (det.CodiProd.StartsWith("F") || det.CodiProd.StartsWith("0F") || det.CodiProd.StartsWith("00F")) && facturasEnMes.Where(fac => fac.TipoDocu.Trim() == "FA").Select(fac => fac.NumeDocu).Contains(det.NumeDocu) ? (int)Math.Ceiling(det.Cajas / (decimal)productosVentor.First(pro => pro.CodiProd == det.CodiProd).CajaPale) : det.Cajas)
                -
                detallesDeFacturasFarmatodo.Sum(det => (det.CodiProd.StartsWith("F") || det.CodiProd.StartsWith("0F") || det.CodiProd.StartsWith("00F")) && facturasEnMes.Where(fac => fac.TipoDocu.Trim() == "DV").Select(fac => fac.NumeDocu).Contains(det.NumeDocu) ? (int)Math.Ceiling(det.Cajas / (decimal)productosVentor.First(pro => pro.CodiProd == det.CodiProd).CajaPale) : det.Cajas);
            int sumaClientesActivados = facturasEnMes.Where(fac => fac.TipoDocu == "FA").Select(fac => fac.CodiClie).Distinct().Count();

            foreach (venGrupoCliente grupo in gruposCliente)
            {
                var clientesEnGrupo = clientes.Where(cli => cli.CodiGcli == grupo.CodiGcli).ToList();
                if (clientesEnGrupo.Count == 0)
                    continue;
                var codigosDeClientesEnGrupo = clientesEnGrupo.Select(cli => cli.CodigoCliente).Distinct().ToList();
                var numerosDeFacturasParaClientesEnGrupo = facturasEnMes.Where(fac => codigosDeClientesEnGrupo.Contains(fac.CodiClie) && fac.TipoDocu.Trim() == "FA").Select(fac => fac.NumeDocu).ToList();
                var numerosDeDevolucionesParaClientesEnGrupo = facturasEnMes.Where(fac => codigosDeClientesEnGrupo.Contains(fac.CodiClie) && fac.TipoDocu.Trim() == "DV").Select(fac => fac.NumeDocu).ToList();

                int cajasSINFarmatodo = 0;
                foreach (var producto in detallesDeFacturasSINFarmatodo.GroupBy(det => det.CodiProd))
                {
                    if (!producto.Key.StartsWith("F") && !producto.Key.StartsWith("0F") && !producto.Key.StartsWith("00F"))
                    {
                        cajasSINFarmatodo += producto.Where(detalle => numerosDeFacturasParaClientesEnGrupo.Contains(detalle.NumeDocu)).Sum(det => det.Cajas);
                        cajasSINFarmatodo -= producto.Where(detalle => numerosDeDevolucionesParaClientesEnGrupo.Contains(detalle.NumeDocu)).Sum(det => det.Cajas);
                    }
                }
                int cajasFarmatodo = 0;
                foreach (var producto in detallesDeFacturasFarmatodo.GroupBy(det => det.CodiProd))
                {
                    if (producto.Key.StartsWith("F") || producto.Key.StartsWith("0F") || producto.Key.StartsWith("00F"))
                    {
                        cajasFarmatodo += (int)Math.Ceiling(producto.Where(detalle => (detalle.CodiProd.StartsWith("F") || detalle.CodiProd.StartsWith("0F") || detalle.CodiProd.StartsWith("00F")) && numerosDeFacturasParaClientesEnGrupo.Contains(detalle.NumeDocu)).Sum(det => det.Cajas) / (decimal)productosVentor.First(pro => pro.CodiProd == producto.Key).CajaPale);
                        cajasFarmatodo -= (int)Math.Ceiling(producto.Where(detalle => (detalle.CodiProd.StartsWith("F") || detalle.CodiProd.StartsWith("0F") || detalle.CodiProd.StartsWith("00F")) && numerosDeDevolucionesParaClientesEnGrupo.Contains(detalle.NumeDocu)).Sum(det => det.Cajas) / (decimal)productosVentor.First(pro => pro.CodiProd == producto.Key).CajaPale);
                    }
                    else
                    {
                        cajasFarmatodo += producto.Where(detalle => numerosDeFacturasParaClientesEnGrupo.Contains(detalle.NumeDocu)).Sum(det => det.Cajas);
                        cajasFarmatodo -= producto.Where(detalle => numerosDeDevolucionesParaClientesEnGrupo.Contains(detalle.NumeDocu)).Sum(det => det.Cajas);
                    }
                }
                int activacionEnGrupo = facturasEnMes.Where(fac => codigosDeClientesEnGrupo.Contains(fac.CodiClie)).Select(fac => fac.CodiClie).Distinct().Count();

                categoriasRes.Add(new Categoria
                {
                    Canal = grupo.GrupClie.Trim(),
                    Cajas = cajasSINFarmatodo + cajasFarmatodo,
                    PorcentajeDeCajas = (sumaCajasVendidasSINFarmatodo + sumaCajasVendidasFarmatodo) > 0 ? (cajasSINFarmatodo + cajasFarmatodo) / (sumaCajasVendidasSINFarmatodo + sumaCajasVendidasFarmatodo) : 0,
                    Clientes = clientesEnGrupo.Count,
                    Activacion = activacionEnGrupo,
                    PorcentajeDeActivacion = activacionEnGrupo > 0 ? activacionEnGrupo / (decimal)clientesEnGrupo.Count : 0,
                });
            }

            foreach (venEstado estado in estados.Where(edo => clientes.Any(cli => cli.CodiEsta == edo.CodiEsta)))
            {
                var codigosDeClientesEnEstado = clientes.Where(cli => cli.CodiEsta == estado.CodiEsta).Select(cli => cli.CodigoCliente).ToList();
                var facturasParaClientesEnEstadoSINFarmatodo = facturasEnMes.Where(fac => !fac.CodiClie.Contains("2330") && codigosDeClientesEnEstado.Contains(fac.CodiClie)).Select(fac => fac.NumeDocu).ToList();
                var facturasParaClientesEnEstadoFarmatodo = facturasEnMes.Where(fac => fac.CodiClie.Contains("2330") && codigosDeClientesEnEstado.Contains(fac.CodiClie)).Select(fac => fac.NumeDocu).ToList();

                var cajasSINFarmatodo = detallesDeFacturasSINFarmatodo.Where(det => facturasParaClientesEnEstadoSINFarmatodo.Contains(det.NumeDocu)).Select(det => det.Cajas).Sum();
                var cajasFarmatodo = detallesDeFacturasFarmatodo.Where(det => facturasParaClientesEnEstadoFarmatodo.Contains(det.NumeDocu)).Select(det => det.CodiProd.StartsWith("F") && det.CodiProd.StartsWith("0F") && det.CodiProd.StartsWith("00F") ? (int)Math.Ceiling(det.Cajas / (decimal)productosVentor.First(pro => pro.CodiProd == det.CodiProd).CajaPale) : det.Cajas).Sum();
                estadosRes.Add(new Estado
                {
                    Canal = estado.NombEsta,
                    Cajas = cajasSINFarmatodo + cajasFarmatodo,
                    PorcentajeDeCajas = (sumaCajasVendidasSINFarmatodo + sumaCajasVendidasFarmatodo) > 0 ? (cajasSINFarmatodo + cajasFarmatodo) / (sumaCajasVendidasSINFarmatodo + sumaCajasVendidasFarmatodo) : 0
                });
            }

            resultado.Add(new DTOCajasPorCategoria
            {
                Categorias = categoriasRes,
                Estados = estadosRes
            });

            return resultado;
        }

        public static DTOCajasPorCategoria BuscarFacturasPorMesRuta(int ano, int mes, string ruta)
        {
            List<DTOCajasPorCategoria> resultado = new List<DTOCajasPorCategoria>();
            List<Categoria> categoriasRes = new List<Categoria>();
            List<Estado> estadosRes = new List<Estado>();

            List<venProducto> productosVentor = Datos.Ventas.MetodosProducto.ObtenerTodos();
            List<venCliente> clientes = new List<venCliente>();
            List<venTipoCliente> tiposCliente = MetodosTipoCliente.ObtenerTodos();
            List<venGrupoCliente> gruposCliente = MetodosGrupoCliente.ObtenerTodos();
            List<venEstado> estados = MetodosEstado.ObtenerTodos();
            List<venFactura> facturaParaRutaEnMes = new List<venFactura>();
            if (ruta.CompareTo("todas") == 0)
            {
                clientes = MetodosCliente.ObtenerTodos();
                facturaParaRutaEnMes = MetodosFactura.BuscarPorMes(ano, mes);
            }
            else
            {
                clientes = MetodosCliente.BuscarClientesPorRuta(ruta);
                facturaParaRutaEnMes = MetodosFactura.BuscarPorMesRuta(ano, mes, ruta);
            }

            #region Mariangela
            if (ano == 2017 && mes == 4 ||
                ano == 2017 && mes == 7)
                facturaParaRutaEnMes = facturaParaRutaEnMes.Where(fac => !new string[] { "000053946", "000054464" }.Contains(fac.NumeDocu)).ToList();
            facturaParaRutaEnMes = facturaParaRutaEnMes.Where(fac => !new string[] {
                "000017389", "000017390", "000017391", "000017392", "000017393"
            }.Contains(fac.NumeDocu)).ToList();
            #endregion

            List<venFacturaDetalle> detallesDeFacturasSINFarmatodo = MetodosFacturaDetalle.BuscarPorNumesDocu(facturaParaRutaEnMes.Where(fac => fac.TipoDocu.Trim() == "FA" && !fac.CodiClie.Contains("2330")).Select(fac =>  fac.NumeDocu).ToList());
            List<venFacturaDetalle> detallesDeFacturasFarmatodo = MetodosFacturaDetalle.BuscarPorNumesDocu(facturaParaRutaEnMes.Where(fac => fac.TipoDocu.Trim() == "FA" && fac.CodiClie.Contains("2330")).Select(fac => fac.NumeDocu).ToList());
            List<venFacturaDetalle> detallesDeDevolucionesSINFarmatodo = MetodosFacturaDetalle.BuscarPorNumesDocu(facturaParaRutaEnMes.Where(fac => fac.TipoDocu.Trim() == "DV" && !fac.CodiClie.Contains("2330")).Select(fac => fac.NumeDocu).ToList());
            List<venFacturaDetalle> detallesDeDevolucionesFarmatodo = MetodosFacturaDetalle.BuscarPorNumesDocu(facturaParaRutaEnMes.Where(fac => fac.TipoDocu.Trim() == "DV" && fac.CodiClie.Contains("2330")).Select(fac => fac.NumeDocu).ToList());

            decimal sumaCajasVendidasFarmatodo = 0;
            foreach (var producto in detallesDeFacturasFarmatodo.GroupBy(fac => fac.CodiProd))
            {
                if (producto.Key.StartsWith("F") || producto.Key.StartsWith("0F") || producto.Key.StartsWith("00F"))
                {
                    var cajas = producto.Sum(pro => pro.Cajas);

                    sumaCajasVendidasFarmatodo += (int)Math.Ceiling(cajas / (decimal)productosVentor.First(pro => pro.CodiProd == producto.Key).CajaPale);
                }
                else
                    sumaCajasVendidasFarmatodo += producto.Sum(pro => pro.Cajas);

            }

            decimal sumaDevolucionesFarmatodo = 0;
            foreach (var producto in detallesDeDevolucionesFarmatodo.GroupBy(fac => fac.CodiProd))
            {
                if (producto.Key.StartsWith("F") || producto.Key.StartsWith("0F") || producto.Key.StartsWith("00F"))
                    sumaDevolucionesFarmatodo -= (int)Math.Ceiling(producto.Sum(pro => pro.Cajas) / (decimal)productosVentor.First(pro => pro.CodiProd == producto.Key).CajaPale);
                else
                    sumaDevolucionesFarmatodo -= producto.Sum(pro => pro.Cajas);
            }

            decimal sumaCajasVendidasSINFarmatodo = detallesDeFacturasSINFarmatodo.Sum(det => facturaParaRutaEnMes.Where(fac => fac.TipoDocu.Trim() == "FA").Select(fac => fac.NumeDocu).Contains(det.NumeDocu) ? det.Cajas : 0)
                -
                detallesDeDevolucionesSINFarmatodo.Sum(det => facturaParaRutaEnMes.Where(fac => fac.TipoDocu.Trim() == "DV").Select(fac => fac.NumeDocu).Contains(det.NumeDocu) ? det.Cajas : 0);


            int sumaClientesActivados = facturaParaRutaEnMes.Where(fac => fac.TipoDocu == "FA").Select(fac => fac.CodiClie).Distinct().Count();

            foreach (venGrupoCliente grupo in gruposCliente)
            {
                var clientesEnGrupo = clientes.Where(cli => cli.CodiGcli == grupo.CodiGcli).ToList();
                if (clientesEnGrupo.Count == 0)
                    continue;
                var codigosDeClientesEnGrupo = clientesEnGrupo.Select(cli => cli.CodigoCliente).Distinct().ToList();
                var numerosDeFacturasParaClientesEnGrupo = facturaParaRutaEnMes.Where(fac => codigosDeClientesEnGrupo.Contains(fac.CodiClie) && fac.TipoDocu.Trim() == "FA").Select(fac => fac.NumeDocu).ToList();
                var numerosDeDevolucionesParaClientesEnGrupo = facturaParaRutaEnMes.Where(fac => codigosDeClientesEnGrupo.Contains(fac.CodiClie) && fac.TipoDocu.Trim() == "DV").Select(fac => fac.NumeDocu).ToList();

                int cajasFarmatodo = 0;
                int cajasSINFarmatodo = 0;
                int activacionEnGrupo = facturaParaRutaEnMes.Where(fac => codigosDeClientesEnGrupo.Contains(fac.CodiClie)).Select(fac => fac.CodiClie).Distinct().Count();
                
                foreach (var producto in detallesDeFacturasFarmatodo.GroupBy(fac => fac.CodiProd))
                {
                    if (producto.Key.StartsWith("F") || producto.Key.StartsWith("0F") || producto.Key.StartsWith("00F"))
                    {
                        var cajas = producto.Where(pro => numerosDeFacturasParaClientesEnGrupo.Contains(pro.NumeDocu)).Sum(pro => pro.Cajas);

                        cajasFarmatodo += (int)Math.Ceiling(cajas / (decimal)productosVentor.First(pro => pro.CodiProd == producto.Key).CajaPale);
                    }
                    else
                        cajasFarmatodo += producto.Where(pro => numerosDeFacturasParaClientesEnGrupo.Contains(pro.NumeDocu)).Sum(pro => pro.Cajas);

                }
                foreach (var producto in detallesDeDevolucionesFarmatodo.GroupBy(fac => fac.CodiProd))
                {
                    if (producto.Key.StartsWith("F") || producto.Key.StartsWith("0F") || producto.Key.StartsWith("00F"))
                        cajasFarmatodo -= (int)Math.Ceiling(producto.Where(pro => numerosDeDevolucionesParaClientesEnGrupo.Contains(pro.NumeDocu)).Sum(pro => pro.Cajas) / (decimal)productosVentor.First(pro => pro.CodiProd == producto.Key).CajaPale);
                    else
                        cajasFarmatodo -= producto.Where(pro => numerosDeDevolucionesParaClientesEnGrupo.Contains(pro.NumeDocu)).Sum(pro => pro.Cajas);
                }

                foreach (var producto in detallesDeFacturasSINFarmatodo.GroupBy(fac => fac.CodiProd))
                {
                    if (producto.Key.StartsWith("F") || producto.Key.StartsWith("0F") || producto.Key.StartsWith("00F"))
                    {
                        var cajas = producto.Where(pro => numerosDeFacturasParaClientesEnGrupo.Contains(pro.NumeDocu)).Sum(pro => pro.Cajas);

                        cajasSINFarmatodo += (int)Math.Ceiling(cajas / (decimal)productosVentor.First(pro => pro.CodiProd == producto.Key).CajaPale);
                    }
                    else
                        cajasSINFarmatodo += producto.Where(pro => numerosDeFacturasParaClientesEnGrupo.Contains(pro.NumeDocu)).Sum(pro => pro.Cajas);

                }
                foreach (var producto in detallesDeDevolucionesSINFarmatodo.GroupBy(fac => fac.CodiProd))
                {
                    if (producto.Key.StartsWith("F") || producto.Key.StartsWith("0F") || producto.Key.StartsWith("00F"))
                        cajasSINFarmatodo -= (int)Math.Ceiling(producto.Where(pro => numerosDeDevolucionesParaClientesEnGrupo.Contains(pro.NumeDocu)).Sum(pro => pro.Cajas) / (decimal)productosVentor.First(pro => pro.CodiProd == producto.Key).CajaPale);
                    else
                        cajasSINFarmatodo -= producto.Where(pro => numerosDeDevolucionesParaClientesEnGrupo.Contains(pro.NumeDocu)).Sum(pro => pro.Cajas);
                }

                categoriasRes.Add(new Categoria
                {
                    Canal = grupo.GrupClie.Trim(),
                    Cajas = cajasFarmatodo + cajasSINFarmatodo,
                    PorcentajeDeCajas = (sumaCajasVendidasFarmatodo + sumaCajasVendidasSINFarmatodo) > 0 ? (cajasFarmatodo + cajasSINFarmatodo) / (sumaCajasVendidasFarmatodo + sumaCajasVendidasSINFarmatodo) : 0,
                    Clientes = clientesEnGrupo.Count,
                    Activacion = activacionEnGrupo,
                    PorcentajeDeActivacion = activacionEnGrupo > 0 ? activacionEnGrupo / (decimal)clientesEnGrupo.Count : 0,
                });
            }

            foreach (venEstado estado in estados.Where(edo => clientes.Any(cli => cli.CodiEsta == edo.CodiEsta)))
            {
                var codigosDeClientesEnEstado = clientes.Where(cli => cli.CodiEsta == estado.CodiEsta).Select(cli => cli.CodigoCliente).ToList();
                var facturasParaClientesEnEstado = facturaParaRutaEnMes.Where(fac => codigosDeClientesEnEstado.Contains(fac.CodiClie)).Select(fac => fac.NumeDocu).ToList();

                int cajasFarmatodo = 0;
                int cajasSINFarmatodo = 0;
                foreach (var producto in detallesDeFacturasFarmatodo.GroupBy(fac => fac.CodiProd))
                {
                    if (producto.Key.StartsWith("F") || producto.Key.StartsWith("0F") || producto.Key.StartsWith("00F"))
                    {
                        var cajas = producto.Sum(pro => pro.Cajas);

                        cajasFarmatodo += (int)Math.Ceiling(cajas / (decimal)productosVentor.First(pro => pro.CodiProd == producto.Key).CajaPale);
                    }
                    else
                        cajasFarmatodo += producto.Sum(pro => pro.Cajas);

                }
                foreach (var producto in detallesDeDevolucionesFarmatodo.GroupBy(fac => fac.CodiProd))
                {
                    if (producto.Key.StartsWith("F") || producto.Key.StartsWith("0F") || producto.Key.StartsWith("00F"))
                        cajasSINFarmatodo -= (int)Math.Ceiling(producto.Sum(pro => pro.Cajas) / (decimal)productosVentor.First(pro => pro.CodiProd == producto.Key).CajaPale);
                    else
                        cajasSINFarmatodo -= producto.Sum(pro => pro.Cajas);
                }

                estadosRes.Add(new Estado
                {
                    Canal = estado.NombEsta,
                    Cajas = cajasFarmatodo + cajasSINFarmatodo,
                    PorcentajeDeCajas = (sumaCajasVendidasFarmatodo + sumaCajasVendidasSINFarmatodo) > 0 ? (cajasFarmatodo + cajasSINFarmatodo) / (sumaCajasVendidasFarmatodo + sumaCajasVendidasSINFarmatodo) : 0
                });
            }

            return new DTOCajasPorCategoria
            {
                Categorias = categoriasRes,
                Estados = estadosRes
            };

        }

        public static List<DTOResultadoCuotasPorRuta> ObtenerResultadoCuotasParaRutasConCotizaciones(int ano, int mes, string ruta)
        {
            List<DTOResultadoCuotasPorRuta> resultadoCuotas = new List<DTOResultadoCuotasPorRuta>();

            if (new DateTime(ano, mes, 1) < new DateTime(2021, 7, 1))
            {
                List<venProducto> productosEnVentor = Datos.Ventas.MetodosProducto.ObtenerTodos();
                List<proProducto> productos = Datos.Produccion.MetodosProducto.ObtenerTodos();
                List<venCuota> tblCuotas = new List<venCuota>();
                List<venFactura> tblVentas = new List<venFactura>();
                if (ruta.CompareTo("todas") == 0)
                {
                    tblCuotas = MetodosCuota.BuscarParaMes(ano, mes);
                    tblVentas = MetodosFactura.BuscarPorMes(ano, mes);
                }
                else
                {
                    tblCuotas = MetodosCuota.BuscarParaMesRuta(ano, mes, ruta);
                    tblVentas = MetodosFactura.BuscarPorMesRuta(ano, mes, ruta);
                }
                #region Mariangela
                if (ano == 2017 && mes == 4 ||
                    ano == 2017 && mes == 7)
                    tblVentas = tblVentas.Where(fac => !new string[] { "000053946", "000054464" }.Contains(fac.NumeDocu)).ToList();
                tblVentas = tblVentas.Where(fac => !new string[] {
                "000017389", "000017390", "000017391", "000017392", "000017393"
            }.Contains(fac.NumeDocu)).ToList();
                #endregion
                List<venFacturaDetalle> detallesDeVentas = MetodosFacturaDetalle.BuscarPorNumesDocu(tblVentas.Select(fac => fac.NumeDocu).ToList());
                if (ano == 2016 && mes == 12)
                    tblVentas = tblVentas.Where(fac => fac.TipoDocu != "DV").ToList();

                foreach (venProducto producto in productosEnVentor.OrderBy(pro => pro.CodiProd))
                {
                    int? cuotaVolumen = tblCuotas.Where(cuo => cuo.CodiProd.Trim() == producto.CodiProd.Trim())?.Sum(cuo => cuo.CuotaProducto);
                    int resultadoVolumen = 0;

                    if (producto.CajaPale > 0)
                    {
                        int cajasFA = detallesDeVentas.Sum(det => det.CodiProd == producto.CodiProd ? det.Cajas * (tblVentas.First(fac => fac.NumeDocu == det.NumeDocu).TipoDocu == "FA" ? 1 : 0) : 0);
                        int cajasDV = detallesDeVentas.Sum(det => det.CodiProd == producto.CodiProd ? det.Cajas * (tblVentas.First(fac => fac.NumeDocu == det.NumeDocu).TipoDocu == "DV" ? 1 : 0) : 0);
                        decimal resultado = (cajasFA - cajasDV) / (decimal)producto.CajaPale;

                        resultadoVolumen += (int)Math.Ceiling(resultado);
                    }
                    else
                        resultadoVolumen += detallesDeVentas.Sum(det => det.CodiProd == producto.CodiProd ? det.Cajas * (tblVentas.First(fac => fac.NumeDocu == det.NumeDocu).TipoDocu == "DV" ? -1 : 1) : 0);

                    int? faltanteVolumen = cuotaVolumen - resultadoVolumen;
                    if (producto.CodiProd.Trim() == "000P-7") { }

                    decimal? cumplimiento = null;
                    if (cuotaVolumen > 0)
                        cumplimiento = resultadoVolumen / (decimal)cuotaVolumen;

                    resultadoCuotas.Add(new DTOResultadoCuotasPorRuta
                    {
                        Producto = productos.Any(pro => pro.CodigoVentor == producto.CodiProd.Trim()) ? productos.First(pro => pro.CodigoVentor == producto.CodiProd.Trim()).CodigoProducto : producto.CodiProd.Trim(),
                        CuotaVolumen = cuotaVolumen,
                        ResultadoVolumen = resultadoVolumen,
                        FaltanteVolumen = faltanteVolumen,
                        CumplimientoVolumen = cumplimiento,
                        Cotizacion = false
                    });

                    var x = tblCuotas.Where(y => y.CodiProd.Trim() == producto.CodiProd.Trim()).ToList();
                }

                //// Cotizaciones
                List<venCotizacionDetalle> cotizacionDetalles = new List<venCotizacionDetalle>();
                if (ruta.CompareTo("todas") == 0)
                    cotizacionDetalles = MetodosCotizacionDetalle.ObtenerCotizacionesDetallesParaMes(ano, mes);
                else
                    cotizacionDetalles = MetodosCotizacionDetalle.ObtenerCotizacionesDetallesParaMesRuta(ano, mes, ruta);

                foreach (var detalle in cotizacionDetalles.GroupBy(cotDet => cotDet.CodiProd.Trim()))
                {
                    resultadoCuotas.Add(new DTOResultadoCuotasPorRuta
                    {
                        Producto = productos.Any(pro => pro.CodigoVentor == detalle.Key) ? productos.First(pro => pro.CodigoVentor == detalle.Key).CodigoProducto : detalle.Key,
                        ResultadoVolumen = detalle.Sum(det => det.Cajas),
                        Cotizacion = true
                    });
                }
            }
            else
            {
                List<venCuota> tblCuotas = MetodosCuota.BuscarParaMes(ano, mes);
                List<proProducto> productos = Datos.Produccion.MetodosProducto.ObtenerTodos();
                List<OUGP> ugps = MetodosSAPArticulo.ObtenerGruposDeUnidadDeMedida();

                //// Facturas
                List<OINV> facturas = MetodosSAPFactura.ObtenerFacturasParaMes(ano, mes);
                List<INV1> detallesDeFacturas = MetodosSAPFactura.ObtenerDetallesDeFacturasParaDocEntrys(facturas.Select(fac => fac.DocEntry).ToList());
                List<ORIN> notasDeCredito = MetodosSAPFactura.ObtenerNotasDeCreditoParaMes(ano, mes);
                List<RIN1> detallesDeNotasDeCredito = MetodosSAPFactura.ObtenerDetallesDeNotasDeCreditoParaDocEntrys(notasDeCredito.Select(ncs => ncs.DocEntry).ToList());

                if(ruta.CompareTo("todas") != 0)
                {
                    tblCuotas = tblCuotas.Where(cuo => cuo.CodiRuta.Trim() == ruta).ToList();
                    facturas = facturas.Where(fac => fac.U_ORN_RUTAS_VENTAS.StartsWith("RUTA") && fac.U_ORN_RUTAS_VENTAS.Substring(5, 2) == ruta).ToList();
                    notasDeCredito = notasDeCredito.Where(ncs => ncs.U_ORN_RUTAS_VENTAS.StartsWith("RUTA") && ncs.U_ORN_RUTAS_VENTAS.Substring(5, 2) == ruta).ToList();
                }

                if (facturas.Count > 0)
                {
                    foreach (var articulo in MetodosSAPArticulo.ObtenerArticulos()
                        .Where(art => art.SellItem == "Y"))
                    {
                        int? cuotaVolumen = productos.Any(pro => pro.CodigoSAP == articulo.ItemCode) ?
                            tblCuotas.Where(cuo => cuo.CodiProd.Trim() == productos.First(pro => pro.CodigoSAP == articulo.ItemCode).CodigoVentor)?.Sum(cuo => cuo.CuotaProducto) : 0;
                        int resultadoVolumen = 0;

                        //// sin farmatodo
                        int cajasEnFacturas = (int)detallesDeFacturas.Where(det => facturas.Where(fac => fac.CardCode.CompareTo("J-000202001") != 0).Select(fac => fac.DocEntry).Contains(det.DocEntry) && det.ItemCode == articulo.ItemCode).Sum(det => det.Quantity);
                        int cajasEnNotasDeCredito = (int)detallesDeNotasDeCredito.Where(det => notasDeCredito.Where(fac => fac.CardCode.CompareTo("J-000202001") != 0).Select(fac => fac.DocEntry).Contains(det.DocEntry) && det.ItemCode == articulo.ItemCode).Sum(det => det.Quantity);
                        resultadoVolumen += cajasEnFacturas - cajasEnNotasDeCredito;

                        //// con farmatodo
                        decimal cajasEnFacturasFarmatodo = (decimal)detallesDeFacturas.Where(det => facturas.Where(fac => fac.CardCode.CompareTo("J-000202001") == 0).Select(fac => fac.DocEntry).Contains(det.DocEntry) && det.ItemCode != "" && det.ItemCode == articulo.ItemCode).Sum(det => det.Quantity);
                        decimal cajasEnNotasDeCreditoFarmatodo = (decimal)detallesDeNotasDeCredito.Where(det => notasDeCredito.Where(fac => fac.CardCode.CompareTo("J-000202001") == 0).Select(fac => fac.DocEntry).Contains(det.DocEntry) && det.ItemCode != "" && det.ItemCode == articulo.ItemCode).Sum(det => det.Quantity);
                        resultadoVolumen += cajasEnFacturasFarmatodo > 0 ? (int)Math.Ceiling((cajasEnFacturasFarmatodo - cajasEnNotasDeCreditoFarmatodo) / decimal.Parse(ugps.First(ugp => ugp.UgpEntry == articulo.UgpEntry).UgpName.Substring(0, 2))) : 0;

                        int? faltanteVolumen = cuotaVolumen - resultadoVolumen;

                        resultadoCuotas.Add(new DTOResultadoCuotasPorRuta
                        {
                            Producto = articulo.ItemCode,
                            CuotaVolumen = cuotaVolumen,
                            ResultadoVolumen = resultadoVolumen,
                            FaltanteVolumen = cuotaVolumen - resultadoVolumen,
                            CumplimientoVolumen = cuotaVolumen > 0 ? resultadoVolumen / cuotaVolumen : null,
                            Cotizacion = false
                        });
                    }
                }
                //// Cotizaciones
                List<OITM> articulos = MetodosSAPArticulo.ObtenerArticulos();
                List<OQUT> cotizaciones = MetodosSAPCotizacion.ObtenerCotizacionesParaMes(ano, mes);
                List<QUT1> detallesDeCotizaciones = cotizaciones.Count > 0 ? MetodosSAPCotizacion.ObtenerDetallesCotizacionesParaDocEntrys(cotizaciones.Select(cot => cot.DocEntry).ToList()) : new List<QUT1>();

                foreach (var detalle in detallesDeCotizaciones
                    .GroupBy(cot => cot.ItemCode))
                {
                    resultadoCuotas.Add(new DTOResultadoCuotasPorRuta
                    {
                        Producto = detalle.Key,
                        ResultadoVolumen = (int?)detalle.Sum(det => det.Quantity),
                        Cotizacion = true
                    });
                }
            }

            return resultadoCuotas;
        }

        public static List<DTOResultadoCuotasPorRuta> ObtenerResultadoCuotasTodasRutas(int ano, int mes)
        {
            List<DTOResultadoCuotasPorRuta> resultadoCuotas = new List<DTOResultadoCuotasPorRuta>();

            List<venProducto> productosEnVentor = Datos.Ventas.MetodosProducto.ObtenerTodos();
            List<proProducto> productos = Datos.Produccion.MetodosProducto.ObtenerTodos();
            List<venCuota> tblCuotas = MetodosCuota.BuscarParaMes(ano, mes);
            List<venFactura> tblVentas = MetodosFactura.BuscarPorMes(ano, mes);
            #region Mariangela
            if (ano == 2017 && mes == 4 ||
                ano == 2017 && mes == 7)
                tblVentas = tblVentas.Where(fac => !new string[] { "000053946", "000054464" }.Contains(fac.NumeDocu)).ToList();
            tblVentas = tblVentas.Where(fac => !new string[] {
                "000017389", "000017390", "000017391", "000017392", "000017393"
            }.Contains(fac.NumeDocu)).ToList();
            #endregion
            List<venFacturaDetalle> detallesDeVentas = MetodosFacturaDetalle.BuscarPorNumesDocu(tblVentas.Select(fac => fac.NumeDocu).ToList());
            if (ano == 2016 && mes == 12)
                tblVentas = tblVentas.Where(fac => fac.TipoDocu != "DV").ToList();
            
            foreach (venProducto producto in productosEnVentor.OrderBy(pro => pro.CodiProd))
            {
                int? cuotaVolumen = tblCuotas.Where(cuo => cuo.CodiProd.Trim() == producto.CodiProd.Trim())?.Sum(cuo => cuo.CuotaProducto);
                int? resultadoVolumen = detallesDeVentas.Sum(det => det.CodiProd == producto.CodiProd ? det.Cajas * (tblVentas.First(fac => fac.NumeDocu == det.NumeDocu).TipoDocu == "DV" ? -1 : 1) : 0);
                int? faltanteVolumen = cuotaVolumen - resultadoVolumen;
                if (producto.CodiProd.Trim() == "000P-7") { }
                resultadoCuotas.Add(new DTOResultadoCuotasPorRuta
                {
                    Producto = productos.Any(pro => pro.CodigoVentor == producto.CodiProd.Trim()) ? productos.First(pro => pro.CodigoVentor == producto.CodiProd.Trim()).CodigoProducto : producto.CodiProd.Trim(),
                    CuotaVolumen = cuotaVolumen,
                    ResultadoVolumen = resultadoVolumen,
                    FaltanteVolumen = faltanteVolumen,
                    CumplimientoVolumen = cuotaVolumen > 0 ? resultadoVolumen / (decimal)cuotaVolumen : (int?)null,
                    Cotizacion = false
                });

                var x = tblCuotas.Where(y => y.CodiProd.Trim() == producto.CodiProd.Trim()).ToList();
            }

            return resultadoCuotas;
        }

        public static List<DTOResultadoCuotasPorRuta> ObtenerResultadoCuotasPorRuta(int ano, int mes, string ruta)
        {
            List<DTOResultadoCuotasPorRuta> resultadoCuotasPorRutas = new List<DTOResultadoCuotasPorRuta>();

            if (new DateTime(ano, mes, 1) < new DateTime(2021, 7, 1))
            {
                List<venProducto> productosEnVentor = Datos.Ventas.MetodosProducto.ObtenerTodos();
                List<proProducto> productos = Datos.Produccion.MetodosProducto.ObtenerTodos();
                List<venCuota> tblCuotas = new List<venCuota>();
                List<venFactura> tblVentas = new List<venFactura>();
                if (ruta.CompareTo("todas") == 0)
                {
                    tblCuotas = MetodosCuota.BuscarParaMes(ano, mes);
                    tblVentas = MetodosFactura.BuscarPorMes(ano, mes);
                }
                else
                {
                    tblCuotas = MetodosCuota.BuscarParaMesRuta(ano, mes, ruta);
                    tblVentas = MetodosFactura.BuscarPorMesRuta(ano, mes, ruta);
                }

                #region Mariangela
                if (ano == 2017 && mes == 4 ||
                    ano == 2017 && mes == 7)
                    tblVentas = tblVentas.Where(fac => !new string[] { "000053946", "000054464" }.Contains(fac.NumeDocu)).ToList();
                tblVentas = tblVentas.Where(fac => !new string[] {
                "000017389", "000017390", "000017391", "000017392", "000017393"
            }.Contains(fac.NumeDocu)).ToList();
                #endregion

                List<venFacturaDetalle> detallesDeVentas = MetodosFacturaDetalle.BuscarPorNumesDocu(tblVentas.Select(fac => fac.NumeDocu).ToList());
                if (ano == 2016 && mes == 12)
                    tblVentas = tblVentas.Where(fac => fac.TipoDocu != "DV").ToList();

                if (ruta.Contains("20"))
                {
                    var facturasFarmatodo = tblVentas.Where(fac => fac.CodiClie.Contains("2330"))
                        .ToList();

                    foreach (venProducto producto in productosEnVentor.OrderBy(pro => pro.CodiProd))
                    {
                        var detallesFarmatodo = detallesDeVentas.Where(det => facturasFarmatodo.Select(fac => fac.NumeDocu).Contains(det.NumeDocu)).ToList();

                        int? cuotaVolumen = tblCuotas.Where(cuo => cuo.CodiProd.Trim() == producto.CodiProd.Trim()).Sum(cuo => cuo.CuotaProducto);
                        int resultadoVolumen = 0;

                        if (producto.CajaPale > 0)
                        {
                            int cajasFA = detallesFarmatodo.Sum(det => det.CodiProd == producto.CodiProd ? det.Cajas * (facturasFarmatodo.First(fac => fac.NumeDocu == det.NumeDocu).TipoDocu == "FA" ? 1 : 0) : 0);
                            int cajasDV = detallesFarmatodo.Sum(det => det.CodiProd == producto.CodiProd ? det.Cajas * (facturasFarmatodo.First(fac => fac.NumeDocu == det.NumeDocu).TipoDocu == "DV" ? 1 : 0) : 0);
                            decimal resultado = (cajasFA - cajasDV) / (decimal)producto.CajaPale;

                            resultadoVolumen += (int)Math.Ceiling(resultado);
                        }
                        else
                            resultadoVolumen += detallesFarmatodo.Sum(det => det.CodiProd == producto.CodiProd ? det.Cajas * (facturasFarmatodo.First(fac => fac.NumeDocu == det.NumeDocu).TipoDocu == "DV" ? -1 : 1) : 0);

                        int? faltanteVolumen = cuotaVolumen - resultadoVolumen;
                        if (producto.CodiProd.Trim() == "000P-7") { }

                        decimal? cumplimiento = null;
                        if (cuotaVolumen > 0)
                            cumplimiento = resultadoVolumen / (decimal)cuotaVolumen;

                        resultadoCuotasPorRutas.Add(new DTOResultadoCuotasPorRuta
                        {
                            Producto = productos.Any(pro => pro.CodigoVentor == producto.CodiProd.Trim()) ? productos.First(pro => pro.CodigoVentor == producto.CodiProd.Trim()).CodigoProducto : producto.CodiProd.Trim(),
                            CuotaVolumen = cuotaVolumen,
                            ResultadoVolumen = resultadoVolumen,
                            FaltanteVolumen = faltanteVolumen,
                            CumplimientoVolumen = cumplimiento
                        });
                    }
                }
                else
                {
                    foreach (venProducto producto in productosEnVentor.OrderBy(pro => pro.CodiProd))
                    {
                        int? cuotaVolumen = tblCuotas.Where(cuo => cuo.CodiProd.Trim() == producto.CodiProd.Trim()).Sum(cuo => cuo.CuotaProducto);
                        int resultadoVolumen = 0;
                        if (producto.CajaPale > 0)
                        {
                            int cajasFA = detallesDeVentas.Sum(det => det.CodiProd == producto.CodiProd ? det.Cajas * (tblVentas.First(fac => fac.NumeDocu == det.NumeDocu).TipoDocu == "FA" ? 1 : 0) : 0);
                            int cajasDV = detallesDeVentas.Sum(det => det.CodiProd == producto.CodiProd ? det.Cajas * (tblVentas.First(fac => fac.NumeDocu == det.NumeDocu).TipoDocu == "DV" ? 1 : 0) : 0);
                            decimal resultado = (cajasFA - cajasDV) / (decimal)producto.CajaPale;

                            resultadoVolumen += (int)Math.Ceiling(resultado);
                        }
                        else
                            resultadoVolumen += detallesDeVentas.Sum(det => det.CodiProd == producto.CodiProd ? det.Cajas * (tblVentas.First(fac => fac.NumeDocu == det.NumeDocu).TipoDocu == "DV" ? -1 : 1) : 0);

                        detallesDeVentas.Sum(det => det.CodiProd == producto.CodiProd ? det.Cajas * (tblVentas.First(fac => fac.NumeDocu == det.NumeDocu).TipoDocu == "DV" ? -1 : 1) : 0);


                        int? faltanteVolumen = cuotaVolumen - resultadoVolumen;
                        if (producto.CodiProd.Trim() == "000P-7") { }

                        decimal? cumplimiento = null;
                        if (cuotaVolumen > 0)
                            cumplimiento = resultadoVolumen / (decimal)cuotaVolumen;

                        resultadoCuotasPorRutas.Add(new DTOResultadoCuotasPorRuta
                        {
                            Producto = productos.Any(pro => pro.CodigoVentor == producto.CodiProd.Trim()) ? productos.First(pro => pro.CodigoVentor == producto.CodiProd.Trim()).CodigoProducto : producto.CodiProd.Trim(),
                            CuotaVolumen = cuotaVolumen,
                            ResultadoVolumen = resultadoVolumen,
                            FaltanteVolumen = faltanteVolumen,
                            CumplimientoVolumen = cumplimiento
                        });
                    }
                }
            }
            else
            {
                List<venCuota> tblCuotas = MetodosCuota.BuscarParaMes(ano, mes);
                List<proProducto> productos = Datos.Produccion.MetodosProducto.ObtenerTodos();
                List<OUGP> ugps = MetodosSAPArticulo.ObtenerGruposDeUnidadDeMedida();

                //// Facturas
                List<OINV> facturas = MetodosSAPFactura.ObtenerFacturasParaMes(ano, mes);
                List<INV1> detallesDeFacturas = MetodosSAPFactura.ObtenerDetallesDeFacturasParaDocEntrys(facturas.Select(fac => fac.DocEntry).ToList());
                List<ORIN> notasDeCredito = MetodosSAPFactura.ObtenerNotasDeCreditoParaMes(ano, mes);
                List<RIN1> detallesDeNotasDeCredito = MetodosSAPFactura.ObtenerDetallesDeNotasDeCreditoParaDocEntrys(notasDeCredito.Select(ncs => ncs.DocEntry).ToList());

                if (ruta.CompareTo("todas") != 0)
                {
                    tblCuotas = tblCuotas.Where(cuo => cuo.CodiRuta.Trim() == ruta).ToList();
                    facturas = facturas.Where(fac => fac.U_ORN_RUTAS_VENTAS.StartsWith("RUTA") && fac.U_ORN_RUTAS_VENTAS.Substring(5, 2) == ruta).ToList();
                    notasDeCredito = notasDeCredito.Where(ncs => ncs.U_ORN_RUTAS_VENTAS.StartsWith("RUTA") && ncs.U_ORN_RUTAS_VENTAS.Substring(5, 2) == ruta).ToList();
                }

                if (facturas.Count > 0 || tblCuotas.Count > 0)
                {
                    foreach (var articulo in MetodosSAPArticulo.ObtenerArticulos()
                        .Where(art => art.SellItem == "Y"))
                    {
                        int? cuotaVolumen = productos.Any(pro => pro.CodigoSAP == articulo.ItemCode) && tblCuotas.Any(cuo => cuo.CodiProd.Trim() == productos.First(pro => pro.CodigoSAP == articulo.ItemCode).CodigoSAP) ?
                            tblCuotas.Where(cuo => cuo.CodiProd.Trim() == productos.First(pro => pro.CodigoSAP == articulo.ItemCode).CodigoSAP)?.Sum(cuo => cuo.CuotaProducto) : 0;
                        int resultadoVolumen = 0;

                        //// sin farmatodo
                        int cajasEnFacturas = (int)detallesDeFacturas.Where(det => facturas.Where(fac => fac.CardCode.CompareTo("J-000202001") != 0).Select(fac => fac.DocEntry).Contains(det.DocEntry) && det.ItemCode == articulo.ItemCode).Sum(det => det.Quantity);
                        int cajasEnNotasDeCredito = (int)detallesDeNotasDeCredito.Where(det => notasDeCredito.Where(fac => fac.CardCode.CompareTo("J-000202001") != 0).Select(fac => fac.DocEntry).Contains(det.DocEntry) && det.ItemCode == articulo.ItemCode).Sum(det => det.Quantity);
                        resultadoVolumen += cajasEnFacturas - cajasEnNotasDeCredito;

                        //// con farmatodo
                        decimal cajasEnFacturasFarmatodo = (decimal)detallesDeFacturas.Where(det => facturas.Where(fac => fac.CardCode.CompareTo("J-000202001") == 0).Select(fac => fac.DocEntry).Contains(det.DocEntry) && det.ItemCode != "" && det.ItemCode == articulo.ItemCode).Sum(det => det.Quantity);
                        decimal cajasEnNotasDeCreditoFarmatodo = (decimal)detallesDeNotasDeCredito.Where(det => notasDeCredito.Where(fac => fac.CardCode.CompareTo("J-000202001") == 0).Select(fac => fac.DocEntry).Contains(det.DocEntry) && det.ItemCode != "" && det.ItemCode == articulo.ItemCode).Sum(det => det.Quantity);
                        resultadoVolumen += cajasEnFacturasFarmatodo > 0 ? (int)Math.Ceiling((cajasEnFacturasFarmatodo - cajasEnNotasDeCreditoFarmatodo) / decimal.Parse(ugps.First(ugp => ugp.UgpEntry == articulo.UgpEntry).UgpName.Substring(0, 2))) : 0;

                        int? faltanteVolumen = cuotaVolumen - resultadoVolumen;

                        resultadoCuotasPorRutas.Add(new DTOResultadoCuotasPorRuta
                        {
                            Producto = articulo.ItemCode,
                            CuotaVolumen = cuotaVolumen,
                            ResultadoVolumen = resultadoVolumen,
                            FaltanteVolumen = cuotaVolumen - resultadoVolumen,
                            CumplimientoVolumen = cuotaVolumen > 0 ? resultadoVolumen / cuotaVolumen : null,
                            Cotizacion = false
                        });
                    }
                }
            }

            return resultadoCuotasPorRutas;
        }
    }
}
