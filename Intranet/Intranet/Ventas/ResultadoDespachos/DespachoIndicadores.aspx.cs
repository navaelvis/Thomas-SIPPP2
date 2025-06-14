using Datos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class DespachoIndicadores : System.Web.UI.Page
{
    private MySqlConnection ventorCon = new MySqlConnection("Server=172.16.5.243;Database=ventoradm001;Uid=ESTACIONES;Pwd=123;");
    private Conexion conVentor = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        //((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo";
        //((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Efectividad en operaciones" });
        //if (User.Identity.IsAuthenticated)
        //{
        //    if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\rtorrealba", "ZUPLA\\jferrer", "ZUPLA\\mbracho" }.Contains(User.Identity.Name))
        //    {
        //        ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
        //        ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
        //    }
        //    else
        //    {
        //        Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        //    }
        //}
        //else
        //{
        //    Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        //}

        if (!Page.IsPostBack)
        {
            txtAno.Text = DateTime.Now.Year.ToString();
            drpMes.SelectedIndex = DateTime.Now.Month - 1;
        }

        DataTable dtFacturas = conVentor.ObtenerFacturaParaMes(txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
        DataTable dtRutas = conVentor.ObtenerRutas();
        DataTable dtClientes = conVentor.ObtenerClientesDeVentor();
        dtRutas.TableName = "dtRutas";
        dtClientes.TableName = "dtClientes";

        DataTable tblDatos = new DataTable("datos");
        tblDatos.Columns.Add(new DataColumn { Caption = "N° de pedido", ColumnName = "numepedi" });
        tblDatos.Columns.Add(new DataColumn { Caption = "Código de cliente", ColumnName = "codiclie" });
        tblDatos.Columns.Add(new DataColumn { Caption = "Código de ruta", ColumnName = "codiruta" });
        tblDatos.Columns.Add(new DataColumn { Caption = "Ruta", ColumnName = "nombvend" });
        tblDatos.Columns.Add(new DataColumn { Caption = "Cliente", ColumnName = "nombclie" });
        tblDatos.Columns.Add(new DataColumn { Caption = "Fecha de pedido", ColumnName = "fechaPedido", DataType = System.Type.GetType("System.DateTime") });
        tblDatos.Columns.Add(new DataColumn { Caption = "Factura", ColumnName = "numedocu" });
        tblDatos.Columns.Add(new DataColumn { Caption = "Fecha de factura", ColumnName = "fechaFactura", DataType = System.Type.GetType("System.DateTime") });
        tblDatos.Columns.Add(new DataColumn { Caption = "Dif. Ped-Fac", ColumnName = "difPedFac" });
        tblDatos.Columns.Add(new DataColumn { Caption = "Guía de despacho", ColumnName = "numeguia" });
        tblDatos.Columns.Add(new DataColumn { Caption = "Fecha de despacho", ColumnName = "fechaDespacho", DataType = System.Type.GetType("System.DateTime") });
        tblDatos.Columns.Add(new DataColumn { Caption = "Dif. Fac-Des", ColumnName = "difFacDes" });
        tblDatos.Columns.Add(new DataColumn { Caption = "Fecha de entrega", ColumnName = "fechaEntrega", DataType = System.Type.GetType("System.DateTime") });
        tblDatos.Columns.Add(new DataColumn { Caption = "Dif. Des-Ent", ColumnName = "difDesEnt" });
        tblDatos.Columns.Add(new DataColumn { Caption = "Dias", ColumnName = "dias" });

        ventorCon.Open();
        foreach (DataRow fila in dtFacturas.Rows)
        {
            if (fila["numedocu"].ToString() == "000063205")
            {

            }

            if ("supe02" == HttpContext.Current.User.Identity.Name &&
                new string[] { "03", "04", "05", "07", "15", "16" }.Contains(fila["codiruta"].ToString()) &&
                fila["numedocu"].ToString() != "000062716" &&
                fila["numedocu"].ToString() != "000063801" &&
                fila["numedocu"].ToString() == "000064266")
            {

            }
            else if ("supe02" == HttpContext.Current.User.Identity.Name &&
                     fila["codiruta"].ToString() == "02")
                continue;
            else if ((fila["codiruta"].ToString().Trim() != HttpContext.Current.User.Identity.Name.Substring(4) || fila["numedocu"].ToString() == "000062716" || fila["numedocu"].ToString() == "000063801") ||
                (fila["numedocu"].ToString() == "000062716" ||
                fila["numedocu"].ToString() == "000063801" ||
                fila["numedocu"].ToString() == "000064266" ||
                fila["numedocu"].ToString() == "000068058" ||
                fila["numedocu"].ToString() == "000068071" ||
                fila["numedocu"].ToString() == "000068072" ||
                fila["numedocu"].ToString() == "000068073" ||
                fila["numedocu"].ToString() == "000068074" ||
                fila["numedocu"].ToString() == "000068137" ||
                fila["numedocu"].ToString() == "000067761" ||
                fila["numedocu"].ToString() == "000067746" ||
                fila["numedocu"].ToString() == "000067969" ||
                fila["numedocu"].ToString() == "000067988" ||
                fila["numedocu"].ToString() == "000067693" ||
                fila["numedocu"].ToString() == "000067692" ||
                fila["numedocu"].ToString() == "000068043" ||
                fila["numedocu"].ToString() == "000068044" ||
                fila["numedocu"].ToString() == "000068034" ||
                fila["numedocu"].ToString() == "000068402" ||
                fila["numedocu"].ToString() == "000068788"))
                continue;
            
            if (fila[4].ToString() != "13")
            {
                string numeguia = fila[2].ToString();
                DateTime fechaFactura = (DateTime)fila[1];
                DateTime? fechaPedido = null;
                string difPedFac = null;
                DateTime? fechaDespacho = null;
                string difFacDes = null;
                DateTime? fechaEntrega = null;
                string difDesEnt = null;
                string dias = null;

                string numePedi = "";
                string codiclie = "";


                DataTable dtPedidos = conVentor.ObtenerPedidosParaFactura(fila[3].ToString());
                if (dtPedidos.Rows.Count <= 0)
                {
                    numePedi = null;
                    codiclie = null;
                    fechaPedido = null;
                }
                else
                {
                    numePedi = dtPedidos.Rows[0][0].ToString();
                    codiclie = dtPedidos.Rows[0][1].ToString();
                    fechaPedido = (DateTime)dtPedidos.Rows[0][2];
                }

                // Calcula la diferencia de días entre el pedido y la factura
                difPedFac = fechaPedido.HasValue ? fechaFactura.Subtract(fechaPedido.Value).Days.ToString() : null;

                if (!string.IsNullOrEmpty(numeguia))
                {
                    DataTable dtGuia = conVentor.ObtenerGuia(numeguia);
                    if (dtGuia.Rows.Count <= 0)
                    {
                        numeguia = null;
                        fechaDespacho = null;
                    }
                    else
                    {
                        numeguia = dtGuia.Rows[0][0].ToString();
                        fechaDespacho = (DateTime)dtGuia.Rows[0][1];
                    }

                    DataTable dtGS = conVentor.ObtenerGSParaFacturaGuia(fila[0].ToString(), numeguia);
                    if (dtGS.Rows.Count <= 0)
                    {
                        fechaEntrega = null;
                    }
                    else
                    {
                        try
                        {
                            fechaEntrega = (DateTime)dtGS.Rows[0][2];
                        }
                        catch
                        {
                        }
                    }
                }

                // Calcula la diferencia de días entre la factura y el despacho
                difFacDes = fechaDespacho.HasValue ? fechaDespacho.Value.Subtract(fechaFactura).Days.ToString() : null;
                // Calcula la diferencia de días entre el despacho y la recepción del cliente
                difDesEnt = fechaEntrega.HasValue && !string.IsNullOrEmpty(numeguia) ? fechaEntrega.Value.Subtract(fechaDespacho.Value).Days.ToString() : null;
                // Calcula la diferencia de días entre el pedido y la recepción del cliente
                dias = fechaEntrega.HasValue ? fechaEntrega.Value.Subtract(fechaPedido.Value).Days.ToString() : null;

                DataView dvCliente = new DataView();
                DataView dvRuta = new DataView();
                if (codiclie != null)
                {
                    dvCliente = new DataView { Table = dtClientes, RowFilter = "codiclie = '" + codiclie + "'" };
                    dvRuta = new DataView { Table = dtRutas, RowFilter = "codiruta = '" + fila[4].ToString() + "'" };
                }

                if (!string.IsNullOrEmpty(numeguia))
                    tblDatos.Rows.Add(numePedi, dvCliente.Count > 0 ? dvCliente[0][0] : null, dvRuta.Count > 0 ? dvRuta[0][0] : null, dvRuta.Count > 0 ? dvRuta[0][2] : null, dvCliente.Count > 0 ? dvCliente[0][1] : null, fechaPedido,
                                      fila[0], fechaFactura, difPedFac,
                                      numeguia, fechaDespacho, difFacDes,
                                      fechaEntrega, difDesEnt,
                                      dias
                                      );
            }
        }
        ventorCon.Close();

        grvDatos.DataSource = tblDatos;
        grvDatos.DataBind();

        //// resumen
        //List<Dominio.Ventas.Ruta> rutas = ResumirPorRutas();
        //double promedioTotalPedFac = 0;
        //double promedioTotalFacDes = 0;
        //double promedioTotalDesEnt = 0;
        //double promedioTotalPedEnt = 0;
        //int rutasDividirDesEnt = 0;
        //int rutasDividirPedEnt = 0;

        //foreach (Dominio.Ventas.Ruta ruta in rutas)
        //{
        //    //int salida = 0;
        //    TableRow tr = new TableRow();
        //    tr.Cells.AddRange(new TableCell[] {
        //        new TableCell { Text = ruta.CodigoRuta, BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) },
        //        new TableCell { Text = ruta.NombreRuta, BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Left },
        //        new TableCell { Text = ruta.PromedioPedFac.ToString("F2"), BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) },
        //        new TableCell { Text = ruta.PromedioFacDes.ToString("F2"), BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) },
        //        new TableCell { Text = ruta.PromedioDesEnt.ToString("F2") != "NeuN" ? ruta.PromedioDesEnt.ToString("F2") : "S/I", BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) },
        //        new TableCell { Text = ruta.PromedioPedEnt.ToString("F2") != "NeuN" ? ruta.PromedioPedEnt.ToString("F2") : "S/I", BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) }
        //    });
        //    tblResumen.Rows.Add(tr);

        //    //double prom = 0;
        //    promedioTotalPedFac += ruta.PromedioPedFac;
        //    promedioTotalFacDes += ruta.PromedioFacDes;
        //    promedioTotalDesEnt += !Double.IsNaN(ruta.PromedioDesEnt) ? ruta.PromedioDesEnt : 0;
        //    rutasDividirDesEnt += !Double.IsNaN(ruta.PromedioDesEnt) ? 1 : 0;
        //    promedioTotalPedEnt += !Double.IsNaN(ruta.PromedioPedEnt) ? ruta.PromedioPedEnt : 0;
        //    rutasDividirPedEnt += !Double.IsNaN(ruta.PromedioPedEnt) ? 1 : 0;
        //}

        //TableRow trTotales = new TableRow();
        //trTotales.Cells.AddRange(new TableCell[] {
        //    new TableCell { BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), BackColor = System.Drawing.Color.FromArgb(141, 180, 227) },
        //    new TableCell { Text = "Totales", BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), BackColor = System.Drawing.Color.FromArgb(141, 180, 227) },
        //    new TableCell { Text = Math.Round(promedioTotalPedFac / rutas.Count, 2).ToString("F2"), BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), BackColor = System.Drawing.Color.FromArgb(141, 180, 227) },
        //    new TableCell { Text = Math.Round(promedioTotalFacDes / rutas.Count, 2).ToString("F2"), BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), BackColor = System.Drawing.Color.FromArgb(141, 180, 227) },
        //    new TableCell { Text = Math.Round(promedioTotalDesEnt / rutasDividirDesEnt, 2).ToString("F2"), BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), BackColor = System.Drawing.Color.FromArgb(141, 180, 227) },
        //    new TableCell { Text = Math.Round(promedioTotalPedEnt / rutasDividirPedEnt, 2).ToString("F2"), BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), BackColor = System.Drawing.Color.FromArgb(141, 180, 227) }
        //});
        //tblResumen.Rows.Add(trTotales);
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {

    }

    //private List<Dominio.Ventas.Ruta> ResumirPorRutas()
    //{
    //    List<Dominio.Ventas.Ruta> rutas = new List<Dominio.Ventas.Ruta>();

    //    foreach (GridViewRow fila in grvDatos.Rows)
    //    {
    //        if (fila.Cells[2].Text != "" && fila.Cells[2].Text != "&nbsp;")
    //        {
    //            Dominio.Ventas.Ruta ruta = rutas.Where(rut => rut.CodigoRuta == fila.Cells[2].Text).FirstOrDefault();
    //            if (ruta == null)
    //            {
    //                ruta = new Dominio.Ventas.Ruta { CodigoRuta = fila.Cells[2].Text, NombreRuta = fila.Cells[3].Text };
    //                if (fila.Cells[8].Text != "" && fila.Cells[8].Text != "&nbsp;")
    //                    ruta.DifPedFac.Add(Int16.Parse(fila.Cells[8].Text));
    //                if (fila.Cells[11].Text != "" && fila.Cells[11].Text != "&nbsp;")
    //                    ruta.DifFacDes.Add(Int16.Parse(fila.Cells[11].Text));
    //                if (fila.Cells[13].Text != "" && fila.Cells[13].Text != "&nbsp;")
    //                    ruta.DifDesEnt.Add(Int16.Parse(fila.Cells[13].Text));
    //                if (fila.Cells[14].Text != "" && fila.Cells[14].Text != "&nbsp;")
    //                    ruta.DifPedEnt.Add(Int16.Parse(fila.Cells[14].Text));

    //                rutas.Add(ruta);
    //            }
    //            else
    //            {
    //                if (fila.Cells[8].Text != "" && fila.Cells[8].Text != "&nbsp;")
    //                    ruta.DifPedFac.Add(Int16.Parse(fila.Cells[8].Text));
    //                if (fila.Cells[11].Text != "" && fila.Cells[11].Text != "&nbsp;")
    //                    ruta.DifFacDes.Add(Int16.Parse(fila.Cells[11].Text));
    //                if (fila.Cells[13].Text != "" && fila.Cells[13].Text != "&nbsp;")
    //                    ruta.DifDesEnt.Add(Int16.Parse(fila.Cells[13].Text));
    //                if (fila.Cells[14].Text != "" && fila.Cells[14].Text != "&nbsp;")
    //                    ruta.DifPedEnt.Add(Int16.Parse(fila.Cells[14].Text));
    //            }
    //        }
    //    }

    //    return rutas.OrderBy(rut => rut.CodigoRuta).ToList();
    //}
}