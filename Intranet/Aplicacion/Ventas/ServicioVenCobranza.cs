using Datos.Ventas;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Linq;
using Transversal.DTOs.Ventas;
using Transversal.Enums;

namespace Aplicacion.Ventas
{
    public partial class ServicioVenCobranza
    {
        public static DTOEstadoDeCobranza ObtenerEstadoDeCobranza(int ano, int mes)
        {
            DTOEstadoDeCobranza estadoDeCobranza = new DTOEstadoDeCobranza
            {
                Ano = ano,
                Mes = ((Mes)mes + 100).ToString()
            };

            DateTime inicioDePeriodo = new DateTime(ano, mes, 2);
            DateTime finDePeriodo = inicioDePeriodo.AddMonths(1).AddDays(-1);

            List<venRuta> rutas = MetodosRuta.ObtenerTodos();
            List<venCobro> cobro = MetodosCobro.ObtenerRutasDeCobranzaEntreFechas(inicioDePeriodo, finDePeriodo);
            List<venCliente> clientes = MetodosCliente.ObtenerTodos();
            List<venDetalleReciboCobro> detalleReciboCobro = MetodosDetalleReciboCobro.ObtenerTodos();

            foreach (venRuta ruta in rutas)
            {
                decimal totalCuota = 0;
                decimal totalAbono = 0;
                decimal totalDiasCalle = 0;
                decimal totalDiasCalleSinCadenas = 0;
                decimal totalDiasCalleSoloCadenas = 0;
                decimal cantidadFacturas = 0;
                decimal cantidadFacturasSinCadenas = 0;
                decimal cantidadFacturasSoloCadenas = 0;

                List<venCobro> cobranzaDeRuta = cobro.Where(cob => cob.CodiRuta.Trim() == ruta.CodigoRuta.Trim()).OrderByDescending(cob => cob.NumeDocu).ToList();
                List<venCobro> facturasParaRuta = cobranzaDeRuta.Where(cob => cob.TipoDocu == "FA").ToList();
                List<venDetalleReciboCobro> detalleReciboCobroParaRuta = detalleReciboCobro.Where(detRec => detRec.CodiRuta.Trim() == ruta.CodigoRuta.Trim()).ToList();

                List<string> idsMakro = clientes.Where(cli => cli.NombreCliente.Contains("MAKRO")).Select(cli => cli.CodigoCliente).ToList();
                foreach (venCobro factura in facturasParaRuta.OrderBy(fact => fact.NumeDocu))
                {
                    if (factura.Fecha > inicioDePeriodo)
                    {

                    }

                    if (
                        //// si pertenece a makro no la muestra en el reporte
                        idsMakro.Contains(factura.CodiClie) ||
                        //// si esta pagada y no tiene fecha de cancelacion, tampoco la muestra en el reporte
                        (factura.Monto - factura.Abonos == 0 && factura.FCancel.Value.Year == 1) ||
                        //// si la fecha de la factura es posterior al periodo solicitado, tampoco la muestra en el reporte
                        factura.Fecha > finDePeriodo

                        )
                        continue;

                    if (factura.NumeDocu.Contains("71849"))
                    {

                    }

                        List<venDetalleReciboCobro> _detalleReciboCobroParaRutaParaFactura =
                            detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == factura.NumeDocu && detRec.FCheque < inicioDePeriodo).ToList();

                        DTODetalleDeCobranza detalle = new DTODetalleDeCobranza
                        {
                            ColorDeFondo = _detalleReciboCobroParaRutaParaFactura.Count > 0 ? "lightGray" : "white",
                            ColorDeLetra = factura.Abonos > 0 && factura.Monto - factura.Abonos > 80 ? "red" : "black",
                            Ruta = ruta.CodigoRuta.Trim(),
                            CodigoDeCliente = factura.CodiClie.Trim(),
                            Cliente = clientes.First(cli => cli.CodigoCliente.Trim() == factura.CodiClie.Trim()).NombreCliente,
                            Factura = factura.NumeDocu,
                            Fecha = factura.Fecha,
                            Total = factura.Monto,
                            Cobrado = factura.Abonos,
                            FechaDeRecepcion = factura.FechaCGS.Year > 1 ? factura.FechaCGS.ToShortDateString() : "",
                            FechaDePago = detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == factura.NumeDocu) ? detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == factura.NumeDocu).Last().FCheque.Value.ToShortDateString() : "",
                            DiasCalle = detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == factura.NumeDocu) && factura.FechaCGS.Year > 1 ? detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == factura.NumeDocu).Last().FCheque.Value.Subtract(factura.FechaCGS).Days : (int?)null,
                            DiasCalleSinCadena = !(new string[] { "002", "003", "004", "005", "006", "007", "012", "013", "015", "018", "019", "020", "021", "022", "023", "024", "025", "026" }.Contains(clientes.Where(cli => cli.CodigoCliente == factura.CodiClie).Select(cli => cli.CodiGcli).Last())) && detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == factura.NumeDocu) && factura.FechaCGS.Year > 1 ? detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == factura.NumeDocu).Last().FCheque.Value.Subtract(factura.FechaCGS).Days : (int?)null,
                            DiasCalleSoloCadena = (new string[] { "002", "003", "004", "005", "006", "007", "012", "015", "018", "019", "020", "021", "022", "023", "024", "025", "026" }.Contains(clientes.Where(cli => cli.CodigoCliente == factura.CodiClie).Select(cli => cli.CodiGcli).Last())) && detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == factura.NumeDocu) && factura.FechaCGS.Year > 1 ? detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == factura.NumeDocu).Last().FCheque.Value.Subtract(factura.FechaCGS).Days : (int?)null
                        };

                        //TableRow trFactura = new TableRow
                        //{
                        //    BackColor = detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == factura.NumeDocu && detRec.FCheque < inicioDePeriodo) ?
                        //                Color.LightGray :
                        //                Color.Transparent
                        //};
                        //trFactura.ForeColor = factura.Abonos > 0 && factura.Monto - factura.Abonos > 80 ? Color.Red : Color.Black;

                        bool colorTransparente = !detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == factura.NumeDocu && detRec.FCheque < inicioDePeriodo);

                        totalCuota += factura.Fecha < inicioDePeriodo ? factura.Monto : 0;
                        totalAbono += factura.Fecha < finDePeriodo && colorTransparente ? factura.Abonos : 0;

                        if (detalleReciboCobroParaRuta.Any(detRec => detRec.NumeAfec == factura.NumeDocu) && factura.FechaCGS.Year > 1)
                        {
                            totalDiasCalle += colorTransparente ? decimal.Parse(detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == factura.NumeDocu).Last().FCheque.Value.Subtract(factura.FechaCGS).ToString("dd")) : 0;
                            if (!(new string[] { "002", "003", "004", "005", "006", "007", "012", "013", "015", "018", "019", "020", "021", "022", "023", "024", "025", "026" }.Contains(clientes.Where(cli => cli.CodigoCliente == factura.CodiClie).Select(cli => cli.CodiGcli).Last())))
                                totalDiasCalleSinCadenas += colorTransparente ? decimal.Parse(detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == factura.NumeDocu).Last().FCheque.Value.Subtract(factura.FechaCGS).ToString("dd")) : 0;
                            else
                                totalDiasCalleSoloCadenas += colorTransparente ? decimal.Parse(detalleReciboCobroParaRuta.Where(detRec => detRec.NumeAfec == factura.NumeDocu).Last().FCheque.Value.Subtract(factura.FechaCGS).ToString("dd")) : 0;
                        }

                        if (colorTransparente && detalle.DiasCalle.HasValue)
                        {
                            cantidadFacturas += 1;

                            string codiGCli = clientes.Where(cli => cli.CodigoCliente.Trim() == factura.CodiClie.Trim()).Select(cli => cli.CodiGcli.Trim()).FirstOrDefault();
                            if (codiGCli != null &&
                                !(new string[] { "002", "003", "004", "005", "006", "007", "012", "015", "018", "019", "020", "021", "022", "023", "024", "025", "026" }.Contains(codiGCli)))
                                cantidadFacturasSinCadenas += 1;
                            else
                                cantidadFacturasSoloCadenas += 1;
                        }

                        estadoDeCobranza.Detalle.Add(detalle);
                }

                //// agrega la info a la tabla resumen
                estadoDeCobranza.Resumen.Add(new DTOResumenDeCobranza
                {
                    Ruta = ruta.CodigoRuta.Trim(),
                    Cuota = Math.Round(totalCuota, 2),
                    Cobrado = Math.Round(totalAbono, 2),
                    Cumplimiento = totalCuota > 0 ? Math.Round(totalAbono / (decimal)totalCuota, 2) : 0,
                    DiasCalle = cantidadFacturas > 0 ? Math.Round(totalDiasCalle / (decimal)cantidadFacturas, 2) : 0,
                    DiasCalleSinCadena = cantidadFacturasSinCadenas > 0 ? Math.Round(totalDiasCalleSinCadenas / (decimal)cantidadFacturasSinCadenas, 2) : 0,
                    DiasCalleSoloCadena = cantidadFacturasSoloCadenas > 0 ? Math.Round(totalDiasCalleSoloCadenas / (decimal)cantidadFacturasSoloCadenas, 2) : 0
                });
            }
            return estadoDeCobranza;
        }
    }
}
