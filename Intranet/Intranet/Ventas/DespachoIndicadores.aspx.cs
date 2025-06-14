using Datos;
using Datos.General;
using Datos.Ventas;
using Dominio.General;
using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Ventas_DespachoIndicadores : System.Web.UI.Page
{
    private MySqlConnection ventorCon = new MySqlConnection("Server=172.16.5.243;Database=ventoradm001;Uid=ESTACIONES;Pwd=123;");
    private Conexion conVentor = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Efectividad en operaciones" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conVentor);

            if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\enava", "ZUPLA\\rtorrealba", "ZUPLA\\jferrer", "ZUPLA\\mbracho", "ZUPLA\\juzcategui", "ZUPLA\\kgutierrez", "ZUPLA\\kpaz" }.Contains(User.Identity.Name))
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else if (_usuario != null && _usuario.VenCobranza.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else
            {
                Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        if (!Page.IsPostBack)
        {
            txtAno.Text = DateTime.Now.Year.ToString();
            drpMes.SelectedIndex = DateTime.Now.Month - 1;
        }

        //DataSet dsVentor = new DataSet();
        //dsVentor.Tables.Add("datos");
        //dsVentor.Tables.Add("truta");
        //dsVentor.Tables.Add("tcpca");
        //dsVentor.Tables.Add("tfachisa");
        DataTable dtFacturas = conVentor.ObtenerFacturaParaMes(txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
        DataTable dtRutas = conVentor.ObtenerRutas();
        DataTable dtClientes = conVentor.ObtenerClientesDeVentor();
        dtRutas.TableName = "dtRutas";
        dtClientes.TableName = "dtClientes";
        List<venCliente> _clientes = MetodosCliente.ObtenerTodos(conVentor);

        //MySqlDataAdapter daFacturas = new MySqlDataAdapter("select numedocu, fecha, numeguia, numepedi, codiruta from tfachisa " +
        //                                                   "where year(fecha) = " + txtAno.Text + " and " +
        //                                                   "month(fecha) = " + (drpMes.SelectedIndex + 1) + " and " +
        //                                                   "tipodocu = 'FA' and " +
        //                                                   "nula = 0 and not numedocu = '0000058356'", ventorCon);
        //daFacturas.Fill(dsVentor.Tables["tfachisa"]);
        //MySqlDataAdapter daRutas = new MySqlDataAdapter("select codiruta, nombvend from truta", ventorCon);
        //daRutas.Fill(dsVentor.Tables["truta"]);
        //MySqlDataAdapter daClientes = new MySqlDataAdapter("select codiclie, nombclie, codizona from tcpca", ventorCon);
        //daClientes.Fill(dsVentor.Tables["tcpca"]);

        //DataTable tblDatos = dsVentor.Tables["datos"];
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
        //foreach (DataRow fila in dsVentor.Tables["tfachisa"].Rows)
        foreach (DataRow fila in dtFacturas.Rows)
        {
            if (fila["numedocu"].ToString() == "000062716" ||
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
                fila["numedocu"].ToString() == "000070674" ||
                fila["numedocu"].ToString() == "000070675" ||
                fila["numedocu"].ToString() == "000070880" ||
                fila["numedocu"].ToString() == "000071026" ||
                fila["numedocu"].ToString() == "000071572" ||
                fila["numedocu"].ToString() == "000071573" ||
                fila["numedocu"].ToString() == "000071574" ||
                fila["numedocu"].ToString() == "000071575" ||
                fila["numedocu"].ToString() == "000071576" ||
                fila["numedocu"].ToString() == "000071577" ||
                fila["numedocu"].ToString() == "000071578" ||
                fila["numedocu"].ToString() == "000071579" ||
                fila["numedocu"].ToString() == "000071580" ||
                fila["numedocu"].ToString() == "000071581" ||
                fila["numedocu"].ToString() == "000071582" ||
                fila["numedocu"].ToString() == "000071692" ||
                fila["numedocu"].ToString() == "000071693" ||
                fila["numedocu"].ToString() == "000071694" ||
                fila["numedocu"].ToString() == "000071695" ||
                fila["numedocu"].ToString() == "000071696" ||
                fila["numedocu"].ToString() == "000071697" ||
                fila["numedocu"].ToString() == "000071698" ||
                fila["numedocu"].ToString() == "000071699" ||
                fila["numedocu"].ToString() == "000071700" ||
                fila["numedocu"].ToString() == "000071701" ||
                fila["numedocu"].ToString() == "000071702" ||
                fila["numedocu"].ToString() == "000071703" ||
                fila["numedocu"].ToString() == "000071704" ||
                fila["numedocu"].ToString() == "000071705" ||
                fila["numedocu"].ToString() == "000071706" ||
                fila["numedocu"].ToString() == "000071707" ||
                fila["numedocu"].ToString() == "000071708" ||
                fila["numedocu"].ToString() == "000071709" ||
                fila["numedocu"].ToString() == "000072232" ||
                fila["numedocu"].ToString() == "000072233" ||
                fila["numedocu"].ToString() == "000072234" ||
                fila["numedocu"].ToString() == "000072235" ||
                fila["numedocu"].ToString() == "000072236" ||
                fila["numedocu"].ToString() == "000072237" ||
                fila["numedocu"].ToString() == "000072238" ||
                fila["numedocu"].ToString() == "000072239" ||
                fila["numedocu"].ToString() == "000072240" ||
                fila["numedocu"].ToString() == "000072241" ||
                fila["numedocu"].ToString() == "000071710" ||
                fila["numedocu"].ToString() == "000071711" ||
                fila["numedocu"].ToString() == "000071712" ||
                fila["numedocu"].ToString() == "000071713" ||
                fila["numedocu"].ToString() == "000073664" ||
                fila["numedocu"].ToString() == "000075153" ||
                fila["numedocu"].ToString() == "000075154" ||
                fila["numedocu"].ToString() == "000075345" ||
                fila["numedocu"].ToString() == "000075607" ||
                fila["numedocu"].ToString() == "000075609" ||
                fila["numedocu"].ToString() == "000075690" ||
                fila["numedocu"].ToString() == "000075694" ||
                fila["numedocu"].ToString() == "000075701" ||
                fila["numedocu"].ToString() == "000075714" ||
                fila["numedocu"].ToString() == "000075718" ||
                fila["numedocu"].ToString() == "000075869" ||
                fila["numedocu"].ToString() == "000075875" ||
                fila["numedocu"].ToString() == "000075890" ||
                fila["numedocu"].ToString() == "000075935" ||
                fila["numedocu"].ToString() == "000075943" ||
                fila["numedocu"].ToString() == "000075948" ||
                fila["numedocu"].ToString() == "000075956" ||
                fila["numedocu"].ToString() == "000075958" ||
                fila["numedocu"].ToString() == "000075959" ||
                fila["numedocu"].ToString() == "000075961" ||
                fila["numedocu"].ToString() == "000075968" ||
                fila["numedocu"].ToString() == "000075971" ||
                fila["numedocu"].ToString() == "000075972" ||
                fila["numedocu"].ToString() == "000075977" ||
                fila["numedocu"].ToString() == "000075981" ||
                fila["numedocu"].ToString() == "000076438" ||
                fila["numedocu"].ToString() == "000076446" ||
                fila["numedocu"].ToString() == "000076451" ||
                fila["numedocu"].ToString() == "000076465" ||
                fila["numedocu"].ToString() == "000077230" ||
                fila["numedocu"].ToString() == "000077231" ||
                fila["numedocu"].ToString() == "000077264" ||
                fila["numedocu"].ToString() == "000068788")
                continue;
            else if (new string[] { "01", "02" }.Contains(fila["codiruta"].ToString()))
                continue;
            else if (User.Identity.Name.Split('\\').ElementAt(1).Contains("ruta") && !User.Identity.Name.Split('\\').ElementAt(1).Contains(fila["codiruta"].ToString()))
                continue;

            if (fila[4].ToString() != "13")
            {
                string numeguia = fila[2].ToString();
                DateTime fechaFactura = DateTime.Parse(fila[1].ToString());
                DateTime? fechaPedido = null;
                string difPedFac = null;
                DateTime? fechaDespacho = null;
                string difFacDes = null;
                DateTime? fechaEntrega = null;
                string difDesEnt = null;
                string dias = null;

                string numePedi = "";
                string codiclie = "";


                if (fila[0].ToString() == "000075160")
                { continue; }
                //MySqlDataReader reader;
                DataTable dtPedidos = conVentor.ObtenerPedidosParaFactura(fila[3].ToString());
                //MySqlCommand cpmPedido = new MySqlCommand("select numepedi, codiclie, fecha from tfacpeda where numepedi = '" + fila[3].ToString() + "'", ventorCon);
                

                //reader = cpmPedido.ExecuteReader();
                if (dtPedidos.Rows.Count <= 0)
                {
                    if (fila["numedocu"].ToString() == "000068322")
                    {
                        numePedi = "000564706";
                        codiclie = "1384";
                        fechaPedido = DateTime.Parse(fila[1].ToString());
                    }
                    else if (fila["numedocu"].ToString() == "000068568")
                    {
                        fechaPedido = DateTime.Parse("04/08/2015");
                    }
                    else
                    {
                        numePedi = null;
                        codiclie = null;
                        fechaPedido = null;
                    }
                }
                else
                {
                    numePedi = dtPedidos.Rows[0][0].ToString();
                    codiclie = dtPedidos.Rows[0][1].ToString();
                    fechaPedido = DateTime.Parse(dtPedidos.Rows[0][2].ToString());
                }
                //reader.Close();

                // Calcula la diferencia de días entre el pedido y la factura
                difPedFac = fechaPedido.HasValue ? fechaFactura.Subtract(fechaPedido.Value).Days.ToString() : null;

                if (!string.IsNullOrEmpty(numeguia))
                {
                    //MySqlCommand comGuia = new MySqlCommand("select numeguia, fecha, fechaentr from tguia where numeguia = '" + numeguia + "'", ventorCon);
                    //reader = comGuia.ExecuteReader();
                    DataTable dtGuia = conVentor.ObtenerGuia(numeguia);
                    if (dtGuia.Rows.Count <= 0)
                    {
                        numeguia = null;
                        fechaDespacho = null;
                    }
                    else
                    {
                        numeguia = dtGuia.Rows[0][0].ToString();
                        fechaDespacho = DateTime.Parse(dtGuia.Rows[0][1].ToString());
                    }
                    //reader.Close();

                    //MySqlCommand comGarantiaServicio = new MySqlCommand("select numedocu, numeguia, fechacgs from tcpcc " +
                    //                                                  "where numedocu = '" + fila[0] + "' and numeguia = '" + numeguia + "'", ventorCon);
                    //reader = comGarantiaServicio.ExecuteReader();
                    DataTable dtGS = conVentor.ObtenerGSParaFacturaGuia(fila[0].ToString(), numeguia);
                    if (dtGS.Rows.Count <= 0)
                    {
                        fechaEntrega = null;
                    }
                    else
                    {
                        try
                        {
                            fechaEntrega = DateTime.Parse(dtGS.Rows[0][2].ToString());
                        }
                        catch
                        {
                        }
                    }
                    //reader.Close();
                }

                // Calcula la diferencia de días entre la factura y el despacho
                difFacDes = fechaDespacho.HasValue ? fechaDespacho.Value.Subtract(fechaFactura).Days.ToString() : null;
                // Calcula la diferencia de días entre el despacho y la recepción del cliente
                difDesEnt = fechaEntrega.HasValue && !string.IsNullOrEmpty(numeguia) ? fechaEntrega.Value.Subtract(fechaDespacho.Value).Days.ToString() : null;
                // Calcula la diferencia de días entre el pedido y la recepción del cliente
                try
                {
                    dias = fechaEntrega.HasValue ? fechaEntrega.Value.Subtract(fechaPedido.Value).Days.ToString() : null;
                }
                catch (Exception _ex)
                {

                }
                

                DataView dvCliente = new DataView();
                DataView dvRuta = new DataView();
                //DataView dvZona = new DataView();
                if (codiclie != null)
                {
                    dvCliente = new DataView { Table = dtClientes, RowFilter = "codiclie = '" + codiclie + "'" };
                    dvRuta = new DataView { Table = dtRutas, RowFilter = "codiruta = '" + fila[4].ToString() + "'" };
                    //dvZona = new DataView { Table = dsVentor.Tables["tzona"], RowFilter = "codizona = '" + dvCliente[0][2].ToString() + "'" };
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
        
        DateTime _periodoActual = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
        List<venPedido> _pedidos = MetodosPedido.BuscarPorRangoFecha(_periodoActual.AddMonths(-1), _periodoActual.AddDays(DateTime.DaysInMonth(_periodoActual.Year, _periodoActual.Month) - 1), conVentor);

        //_clientes = _clientes.Where(cli => !(new string[] { "01", "02" }.Contains(cli.CodigoRuta))).ToList();
        //if (User.Identity.Name.Split('\\').ElementAt(1).Contains("ruta"))
        //    _clientes = _clientes.Where(cli => User.Identity.Name.Split('\\').ElementAt(1).Contains(cli.CodigoRuta)).ToList();

        //for (int i = 1; i < tblDatos.Rows.Count; i++)
        //{
        //    while (_pedidos.Any(ped => ped.NumeroPedido == tblDatos.Rows[i][0].ToString()))
        //    {
        //        _pedidos.Remove(_pedidos.Where(ped => ped.NumeroPedido == tblDatos.Rows[i][0].ToString()).First());
        //    }
        //}

        //foreach (venPedido _pedido in _pedidos)
        //{
        //    tblDatos.Rows.Add(_pedido.NumeroPedido, null, null, null, _pedido.CodigoCliente, _pedido.FechaPedido,
        //                      null, null, null,
        //                      null, null, null,
        //                      null, null,
        //                      null
        //                      );
        //}


        grvDatos.DataSource = tblDatos;
        grvDatos.DataBind();

        // resumen
        List<Dominio.Ventas.RutaFactura> rutas = ResumirPorRutas();
        double promedioTotalPedFac = 0;
        double promedioTotalFacDes = 0;
        double promedioTotalDesEnt = 0;
        double promedioTotalPedEnt = 0;
        int rutasDividirDesEnt = 0;
        int rutasDividirPedEnt = 0;

        foreach (Dominio.Ventas.RutaFactura ruta in rutas)
        {
            if (new string[] { "01", "02" }.Contains(ruta.CodigoRuta))
                continue;
            else if (User.Identity.Name.Split('\\').ElementAt(1).Contains("ruta") && !User.Identity.Name.Split('\\').ElementAt(1).Contains(ruta.CodigoRuta))
                continue;

            //int salida = 0;
            TableRow tr = new TableRow();
            tr.Cells.AddRange(new TableCell[] {
                new TableCell { Text = ruta.CodigoRuta, BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) },
                new TableCell { Text = ruta.NombreRuta, BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Left },
                new TableCell { Text = ruta.PromedioPedFac.ToString("F2"), BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) },
                new TableCell { Text = ruta.PromedioFacDes.ToString("F2"), BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) },
                new TableCell { Text = ruta.PromedioDesEnt.ToString("F2") != "NeuN" ? ruta.PromedioDesEnt.ToString("F2") : "S/I", BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) },
                new TableCell { Text = ruta.PromedioPedEnt.ToString("F2") != "NeuN" ? ruta.PromedioPedEnt.ToString("F2") : "S/I", BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) }
            });
            tblResumen.Rows.Add(tr);

            //double prom = 0;
            promedioTotalPedFac += ruta.PromedioPedFac;
            promedioTotalFacDes += ruta.PromedioFacDes;
            promedioTotalDesEnt += !Double.IsNaN(ruta.PromedioDesEnt) ? ruta.PromedioDesEnt : 0;
            rutasDividirDesEnt += !Double.IsNaN(ruta.PromedioDesEnt) ? 1 : 0;
            promedioTotalPedEnt += !Double.IsNaN(ruta.PromedioPedEnt) ? ruta.PromedioPedEnt : 0;
            rutasDividirPedEnt += !Double.IsNaN(ruta.PromedioPedEnt) ? 1 : 0;
        }

        TableRow trTotales = new TableRow();
        trTotales.Cells.AddRange(new TableCell[] {
            new TableCell { BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), BackColor = System.Drawing.Color.FromArgb(141, 180, 227) },
            new TableCell { Text = "Totales", BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), BackColor = System.Drawing.Color.FromArgb(141, 180, 227) },
            new TableCell { Text = Math.Round(promedioTotalPedFac / rutas.Count, 2).ToString("F2"), BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), BackColor = System.Drawing.Color.FromArgb(141, 180, 227) },
            new TableCell { Text = Math.Round(promedioTotalFacDes / rutas.Count, 2).ToString("F2"), BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), BackColor = System.Drawing.Color.FromArgb(141, 180, 227) },
            new TableCell { Text = Math.Round(promedioTotalDesEnt / rutasDividirDesEnt, 2).ToString("F2"), BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), BackColor = System.Drawing.Color.FromArgb(141, 180, 227) },
            new TableCell { Text = Math.Round(promedioTotalPedEnt / rutasDividirPedEnt, 2).ToString("F2"), BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), BackColor = System.Drawing.Color.FromArgb(141, 180, 227) }
        });
        tblResumen.Rows.Add(trTotales);
    }

    protected void btnGraficas_Click(object sender, EventArgs e)
    {
        
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {

    }

    private List<Dominio.Ventas.RutaFactura> ResumirPorRutas()
    {
        List<Dominio.Ventas.RutaFactura> rutas = new List<Dominio.Ventas.RutaFactura>();

        foreach (GridViewRow fila in grvDatos.Rows)
        {
            if (fila.Cells[2].Text != "" && fila.Cells[2].Text != "&nbsp;")
            {
                Dominio.Ventas.RutaFactura ruta = rutas.FirstOrDefault(rut => rut.CodigoRuta == fila.Cells[2].Text);
                if (ruta == null)
                {
                    ruta = new Dominio.Ventas.RutaFactura { CodigoRuta = fila.Cells[2].Text, NombreRuta = fila.Cells[3].Text };
                    if (fila.Cells[8].Text != "" && fila.Cells[8].Text != "&nbsp;")
                        ruta.DifPedFac.Add(Int16.Parse(fila.Cells[8].Text));
                    if (fila.Cells[11].Text != "" && fila.Cells[11].Text != "&nbsp;")
                        ruta.DifFacDes.Add(Int16.Parse(fila.Cells[11].Text));
                    if (fila.Cells[13].Text != "" && fila.Cells[13].Text != "&nbsp;")
                        ruta.DifDesEnt.Add(Int16.Parse(fila.Cells[13].Text));
                    if (fila.Cells[14].Text != "" && fila.Cells[14].Text != "&nbsp;")
                        ruta.DifPedEnt.Add(Int16.Parse(fila.Cells[14].Text));

                    rutas.Add(ruta);
                }
                else
                {
                    if (fila.Cells[8].Text != "" && fila.Cells[8].Text != "&nbsp;")
                        ruta.DifPedFac.Add(Int16.Parse(fila.Cells[8].Text));
                    if (fila.Cells[11].Text != "" && fila.Cells[11].Text != "&nbsp;")
                        ruta.DifFacDes.Add(Int16.Parse(fila.Cells[11].Text));
                    if (fila.Cells[13].Text != "" && fila.Cells[13].Text != "&nbsp;")
                        ruta.DifDesEnt.Add(Int16.Parse(fila.Cells[13].Text));
                    if (fila.Cells[14].Text != "" && fila.Cells[14].Text != "&nbsp;")
                        ruta.DifPedEnt.Add(Int16.Parse(fila.Cells[14].Text));
                }
            }
        }

        return rutas.OrderBy(rut => rut.CodigoRuta).ToList();
    }
}