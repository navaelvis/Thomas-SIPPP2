using Datos;
using Datos.General;
using Datos.Ventas;
using Dominio.General;
using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Ventas_ResultadoPorFactura : System.Web.UI.Page
{
    //private MySqlConnection ventorCon = new MySqlConnection("Server=172.16.5.243;Database=ventoradm001;Uid=ESTACIONES;Pwd=123;");
    private DataSet dsVentor = new DataSet();
    DataTable dtRutas;
    DataTable dtProductos;
    DataTable dtSubGrupos;
    DataTable dtSupervisores;
    private Conexion conVentor = new Conexion(TipoBaseDatos.MySql);
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Resultado por factura" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conVentor);

            if (_usuario != null && _usuario.VenCobranza.Substring(0, 1) == "1")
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

        //dsVentor.Tables.Add("Cuotas");
        //dsVentor.Tables.Add("Ventas");
        //dsVentor.Tables.Add("Activacion");
        //dsVentor.Tables.Add("truta");
        //dsVentor.Tables.Add("SubGrupo");
        //dsVentor.Tables.Add("Supervisores");
        DateTime hoy = DateTime.Now;

        if (!Page.IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;
        }

        //if (Request.QueryString["ano"] != null)
        //{
        //    txtAno.Text = Request.QueryString["ano"];
        //}
        //else
        //    txtAno.Text = hoy.Year.ToString();
        //if (Request.QueryString["mes"] != null)
        //{
        //    switch (Request.QueryString["mes"])
        //    {
        //        case "Enero":
        //            drpMes.SelectedIndex = 0;
        //            break;
        //        case "Febrero":
        //            drpMes.SelectedIndex = 1;
        //            break;
        //        case "Marzo":
        //            drpMes.SelectedIndex = 2;
        //            break;
        //        case "Abril":
        //            drpMes.SelectedIndex = 3;
        //            break;
        //        case "Mayo":
        //            drpMes.SelectedIndex = 4;
        //            break;
        //        case "Junio":
        //            drpMes.SelectedIndex = 5;
        //            break;
        //        case "Julio":
        //            drpMes.SelectedIndex = 6;
        //            break;
        //        case "Agosto":
        //            drpMes.SelectedIndex = 7;
        //            break;
        //        case "Septiembre":
        //            drpMes.SelectedIndex = 8;
        //            break;
        //        case "Octubre":
        //            drpMes.SelectedIndex = 9;
        //            break;
        //        case "Noviembre":
        //            drpMes.SelectedIndex = 10;
        //            break;
        //        case "Diciembre":
        //            drpMes.SelectedIndex = 11;
        //            break;
        //    }
        //}
        //else
        //    drpMes.SelectedIndex = hoy.Month - 1;

        //MySqlDataAdapter daProductos = new MySqlDataAdapter("select codiProd, descProd, '0' as cuotaProducto, '0' as cuotaActivacion, codisubg from tinva where not codiprod in ('0T-123', 'DESECH', 'T-16 B')", ventorCon);
        //daProductos.Fill(dsVentor.Tables["Productos"]);
        dtProductos = conVentor.ObtenerProductos();

        //MySqlDataAdapter daRuta = new MySqlDataAdapter("select codiruta, codisupe, nombvend from truta", ventorCon);
        //daRuta.Fill(dsVentor.Tables["truta"]);
        dtRutas = conVentor.ObtenerTabla("truta", new string[] { "codiruta", "codisupe", "nombvend" });

        List<venUsuarioRuta> _usuarioRutas = MetodosUsuarioRuta.BuscarPorUsuario(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        
        //foreach (DataRow fila in dsVentor.Tables["truta"].Rows)
        foreach (DataRow fila in dtRutas.Rows)
        {
            /*//// esconde la ruta 19 Donaciones
            if (fila[0].ToString() == "19")
                continue;*/

            if (!_usuarioRutas.Any(usu => usu.CodigoRuta.Contains(fila[0].ToString())))
                continue;

            AjaxControlToolkit.TabPanel tabRuta = new AjaxControlToolkit.TabPanel { ID = "Ruta" + fila[0].ToString(), HeaderText = "Ruta" + fila[0].ToString() };
            string ruta = "Ruta" + fila[0].ToString();
            Button btnConsultar = new Button { ID = "btnConsultar" + ruta, Text = "Consultar" };
            btnConsultar.Click += btnConsultar_Click;
            Button btnCopiar = new Button { ID = "btnCopiar" + ruta, Text = "Copiar" };

            // construir tabla
            Table tblRuta = new Table { ID = "tbl" + ruta, CellSpacing = 0, HorizontalAlign = HorizontalAlign.Center };
            tblRuta.Font.Size = new FontUnit(8);

            //TableRow tr1 = new TableRow { HorizontalAlign = HorizontalAlign.Center };
            //TableCell tc1 = new TableCell();
            //TableCell tc2 = new TableCell();
            //TableCell tc3 = new TableCell { Text = "Volumen", ColumnSpan = 5, BackColor = System.Drawing.Color.FromArgb(146, 208, 80), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //TableCell tc4 = new TableCell { Text = "Activación", ColumnSpan = 5, BackColor = System.Drawing.Color.FromArgb(255, 192, 0), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //tr1.Cells.Add(tc1);
            //tr1.Cells.Add(tc2);
            //tr1.Cells.Add(tc3);
            //tr1.Cells.Add(tc4);

            //TableRow tr2 = new TableRow { HorizontalAlign = HorizontalAlign.Center };
            //TableCell tc5 = new TableCell();
            //TableCell tc6 = new TableCell();
            //TableCell tcTotalCuotaVolumen = new TableCell { ID = "tcTotalCuotaVolumen" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(146, 208, 80), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //TableCell tcTotalResultadoVolumen = new TableCell { ID = "tcTotalResultadoVolumen" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(146, 208, 80), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //TableCell tcTotalFaltanteVolumen = new TableCell { ID = "tcTotalFaltanteVolumen" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(146, 208, 80), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //TableCell tcCumplimientoVolumen = new TableCell { ID = "tcCumplimientoVolumen" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(146, 208, 80), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //TableCell tcVolumenSugeridaMes = new TableCell { Text = "Cuota sugerida ", RowSpan = 2, BackColor = System.Drawing.Color.FromArgb(141, 180, 227), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //TableCell tcTotalCuotaActivacion = new TableCell { ID = "tcTotalCuotaActivacion" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(255, 192, 0), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //TableCell tcTotalResultadoActivacion = new TableCell { ID = "tcTotalResultadoActivacion" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(255, 192, 0), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //TableCell tcTotalFaltanteActivacion = new TableCell { ID = "tcTotalFaltanteActivacion" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(255, 192, 0), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //TableCell tcCumplimientoActivacion = new TableCell { ID = "tcCumplimientoActivacion" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(255, 192, 0), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //TableCell tcActivacionSugeridaMes = new TableCell { Text = "Cuota sugerida ", RowSpan = 2, BackColor = System.Drawing.Color.FromArgb(141, 180, 227), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //tr2.Cells.Add(tc5);
            //tr2.Cells.Add(tc6);
            //tr2.Cells.Add(tcTotalCuotaVolumen);
            //tr2.Cells.Add(tcTotalResultadoVolumen);
            //tr2.Cells.Add(tcTotalFaltanteVolumen);
            //tr2.Cells.Add(tcCumplimientoVolumen);
            //tr2.Cells.Add(tcVolumenSugeridaMes);
            //tr2.Cells.Add(tcTotalCuotaActivacion);
            //tr2.Cells.Add(tcTotalResultadoActivacion);
            //tr2.Cells.Add(tcTotalFaltanteActivacion);
            //tr2.Cells.Add(tcCumplimientoActivacion);
            //tr2.Cells.Add(tcActivacionSugeridaMes);

            TableRow tr3 = new TableRow { BackColor = System.Drawing.Color.FromArgb(141, 180, 227), HorizontalAlign = HorizontalAlign.Center };
            TableCell tc7 = new TableCell { Text = "Factura", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tc8 = new TableCell { Text = "Fecha", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tc9 = new TableCell { Text = "Cliente", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tc10 = new TableCell { Text = "Código", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tc11 = new TableCell { Text = "Cajas", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //TableCell tc12 = new TableCell { Text = "% cumplimiento", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //TableCell tc13 = new TableCell { Text = "Cuota act.", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //TableCell tc14 = new TableCell { Text = "Resultado", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //TableCell tc15 = new TableCell { Text = "Faltante", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            //TableCell tc16 = new TableCell { Text = "% cumplimiento", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            tr3.Cells.Add(tc7);
            tr3.Cells.Add(tc8);
            tr3.Cells.Add(tc9);
            tr3.Cells.Add(tc10);
            tr3.Cells.Add(tc11);
            //tr3.Cells.Add(tc12);
            //tr3.Cells.Add(tc13);
            //tr3.Cells.Add(tc14);
            //tr3.Cells.Add(tc15);
            //tr3.Cells.Add(tc16);

            //tblRuta.Rows.Add(tr1);
            //tblRuta.Rows.Add(tr2);
            tblRuta.Rows.Add(tr3);

            // agrega el botón y la tabla al tab
            tabRuta.Controls.Add(btnConsultar);
            tabRuta.Controls.Add(btnCopiar);
            tabRuta.Controls.Add(new LiteralControl { Text = "<br />" });
            tabRuta.Controls.Add(new LiteralControl { Text = "<br />" });

            UpdatePanel updRuta = new UpdatePanel { ID = "upd" + ruta };
            updRuta.ContentTemplateContainer.Controls.Add(tblRuta);
            AsyncPostBackTrigger updTrigger = new AsyncPostBackTrigger { ControlID = btnConsultar.ID, EventName = "Click" };
            updRuta.Triggers.Add(updTrigger);

            UpdateProgress updPro = new UpdateProgress();
            updPro.ProgressTemplate = new plantilla();

            if (ruta == "Ruta04")
                updPro.AssociatedUpdatePanelID = updRuta.ID;

            tabRuta.Controls.Add(updPro);
            tabRuta.Controls.Add(updRuta);

            // agrega el tab a tabContainer
            tabRutas.Tabs.Add(tabRuta);

            //foreach (DataRow producto in dsVentor.Tables["Productos"].Rows)
            //foreach (DataRow producto in dtProductos.Rows)
            //{
            //    TableCell tc = new TableCell();
            //    tc.Controls.Add(new Label { Text = "N/A" });
            //    TableRow row = new TableRow();
            //    row.Cells.AddRange(new TableCell[]
            //                            {
            //                                new TableCell { Text = producto[0].ToString(), BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
            //                                new TableCell { Text = producto[1].ToString(), BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
            //                                new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
            //                                new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
            //                                new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
            //                                //new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
            //                                //new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
            //                                //new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
            //                                //new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
            //                                //new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
            //                                //new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
            //                                //new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) }
            //                            });
            //    tblRuta.Rows.Add(row);
            //}
        }

        if(Request.QueryString["resumen"] == "1")
            btnResumen_Click(sender, e);
    }

    protected void btnResumen_Click(object sender, EventArgs e)
    {
        tcResumenTotalCumplimientoActivacion.Text = "0";
        tcResumenTotalCumplimientoVolumen.Text = "0";
        tcResumenTotalCuotaActivacion.Text = "0";
        tcResumenTotalCuotaVolumen.Text = "0";
        tcResumenTotalResultadoActivacion.Text = "0";
        tcResumenTotalResultadoVolumen.Text = "0";

        //MySqlDataAdapter daSubGrupo = new MySqlDataAdapter("select codisubg, descsubg from tprof", ventorCon);
        //daSubGrupo.Fill(dsVentor.Tables["SubGrupo"]);
        dtSubGrupos = conVentor.ObtenerSubGrupos();

        //MySqlDataAdapter daSupervisor = new MySqlDataAdapter("select codisupe, nombsupe from tsupa", ventorCon);
        //daSupervisor.Fill(dsVentor.Tables["Supervisores"]);
        dtSupervisores = conVentor.ObtenerSupervisores();

        foreach (AjaxControlToolkit.TabPanel tab in tabRutas.Tabs)
        {
            if (tab.ID != "tabResumen")
            {
                btnConsultar_Click(tab.Controls[0], e);

                Table tbl = (Table)tab.Controls[3].Controls[0].Controls[0];
                foreach (TableRow fila in tbl.Rows)
                {
                    if (fila.Cells[0].Text != "" && fila.Cells[0].Text != "Código")
                    {
                        //DataView dvProducto = new DataView(dsVentor.Tables["Productos"]);
                        //DataView dvSubGrupo = new DataView(dsVentor.Tables["SubGrupo"]);
                        //DataView dvRuta = new DataView(dsVentor.Tables["truta"]);
                        //DataView dvSupervisor = new DataView(dsVentor.Tables["Supervisores"]);
                        DataView dvProducto = new DataView(dtProductos);
                        dvProducto.RowFilter = "codiprod = '" + fila.Cells[0].Text + "'";
                        DataView dvSubGrupo = new DataView(dtSubGrupos);
                        dvSubGrupo.RowFilter = "codisubg = '" + dvProducto[0][4].ToString() + "'";
                        DataView dvRuta = new DataView(dtRutas);
                        dvRuta.RowFilter = "codiruta = '" + tab.HeaderText.Substring(4) + "'";
                        DataView dvSupervisor = new DataView(dtSupervisores);
                        dvSupervisor.RowFilter = "codisupe = '" + dvRuta[0][1].ToString() + "'";
                        
                        TableRow tr = new TableRow();
                        tr.Cells.AddRange(new TableCell[] {
                        new TableCell { Text = fila.Cells[0].Text, HorizontalAlign = fila.Cells[0].HorizontalAlign, BorderStyle = fila.Cells[0].BorderStyle, BorderWidth = fila.Cells[0].BorderWidth },
                        new TableCell { Text = fila.Cells[1].Text, HorizontalAlign = fila.Cells[1].HorizontalAlign, BorderStyle = fila.Cells[1].BorderStyle, BorderWidth = fila.Cells[1].BorderWidth },
                        new TableCell { Text = dvSubGrupo[0][1].ToString(), HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
                        new TableCell { Text = tab.HeaderText.Substring(4), HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), Width = new Unit(30) },
                        //new TableCell { Text = dvSupervisor[0][0].ToString(), HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), Width = new Unit(50) },
                        new TableCell { Text = "", HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1), Width = new Unit(50) },
                        new TableCell { Text = fila.Cells[2].Text, HorizontalAlign = HorizontalAlign.Center, BorderStyle = fila.Cells[2].BorderStyle, BorderWidth = fila.Cells[2].BorderWidth, Width = new Unit(120) },
                        new TableCell { Text = fila.Cells[3].Text, HorizontalAlign = HorizontalAlign.Center, BorderStyle = fila.Cells[3].BorderStyle, BorderWidth = fila.Cells[3].BorderWidth, Width = new Unit(120) },
                        new TableCell { Text = fila.Cells[5].Text, HorizontalAlign = HorizontalAlign.Center, BorderStyle = fila.Cells[5].BorderStyle, BorderWidth = fila.Cells[5].BorderWidth, Width = new Unit(120) },
                        new TableCell { Text = fila.Cells[7].Text, HorizontalAlign = HorizontalAlign.Center, BorderStyle = fila.Cells[7].BorderStyle, BorderWidth = fila.Cells[7].BorderWidth, Width = new Unit(120) },
                        new TableCell { Text = fila.Cells[8].Text, HorizontalAlign = HorizontalAlign.Center, BorderStyle = fila.Cells[8].BorderStyle, BorderWidth = fila.Cells[8].BorderWidth, Width = new Unit(120) },
                        new TableCell { Text = fila.Cells[10].Text, HorizontalAlign = HorizontalAlign.Center, BorderStyle = fila.Cells[10].BorderStyle, BorderWidth = fila.Cells[10].BorderWidth, Width = new Unit(120) },
                        new TableCell { Text = txtAno.Text + "." + (drpMes.SelectedIndex + 1).ToString("D2"), HorizontalAlign = HorizontalAlign.Center, BorderStyle = fila.Cells[10].BorderStyle, BorderWidth = fila.Cells[10].BorderWidth, Width = new Unit(50) }});

                        // formato de la celda
                        if (tr.Cells[7].Text != "S/I" && tr.Cells[7].Text != "" && Double.Parse(tr.Cells[7].Text.Replace("%", "")) >= 100)
                            tr.Cells[7].BackColor = System.Drawing.Color.FromArgb(0, 176, 80);
                        else if (tr.Cells[7].Text != "S/I" && tr.Cells[7].Text != "" && Double.Parse(tr.Cells[7].Text.Replace("%", "")) >= 70 && Double.Parse(tr.Cells[7].Text.Replace("%", "")) < 100)
                            tr.Cells[7].BackColor = System.Drawing.Color.FromArgb(255, 255, 0);
                        else if (tr.Cells[7].Text != "S/I" && tr.Cells[7].Text != "" && Double.Parse(tr.Cells[7].Text.Replace("%", "")) < 70)
                            tr.Cells[7].BackColor = System.Drawing.Color.FromArgb(255, 0, 0);
                        if (tr.Cells[10].Text != "S/I" && tr.Cells[7].Text != "" && Double.Parse(tr.Cells[10].Text.Replace("%", "")) >= 100)
                            tr.Cells[10].BackColor = System.Drawing.Color.FromArgb(0, 176, 80);
                        else if (tr.Cells[10].Text != "S/I" && tr.Cells[7].Text != "" && Double.Parse(tr.Cells[10].Text.Replace("%", "")) >= 70 && Double.Parse(tr.Cells[10].Text.Replace("%", "")) < 100)
                            tr.Cells[10].BackColor = System.Drawing.Color.FromArgb(255, 255, 0);
                        else if (tr.Cells[10].Text != "S/I" && tr.Cells[7].Text != "" && Double.Parse(tr.Cells[10].Text.Replace("%", "")) < 70)
                            tr.Cells[10].BackColor = System.Drawing.Color.FromArgb(255, 0, 0);

                        tblResumen.Rows.Add(tr);

                        // totales
                        int suma = 0;
                        tcResumenTotalCuotaVolumen.Text = Int32.TryParse(tr.Cells[5].Text, out suma) ? (Int32.Parse(tcResumenTotalCuotaVolumen.Text) + suma).ToString() : tcResumenTotalCuotaVolumen.Text;
                        tcResumenTotalResultadoVolumen.Text = Int32.TryParse(tr.Cells[6].Text, out suma) ? (Int32.Parse(tcResumenTotalResultadoVolumen.Text) + suma).ToString() : tcResumenTotalResultadoVolumen.Text;
                        tcResumenTotalCumplimientoVolumen.Text = Int32.TryParse(tcResumenTotalCuotaVolumen.Text, out suma) && suma > 0 &&
                                                                 Int32.TryParse(tcResumenTotalResultadoVolumen.Text, out suma) && suma > 0 ?
                                                                 (Math.Round(Double.Parse((Decimal.Parse(tcResumenTotalResultadoVolumen.Text) / Decimal.Parse(tcResumenTotalCuotaVolumen.Text) * 100).ToString()), 2)).ToString() :
                                                                 tcResumenTotalCumplimientoVolumen.Text;
                        tcResumenTotalCuotaActivacion.Text = Int32.TryParse(tr.Cells[8].Text, out suma) ? (Int32.Parse(tcResumenTotalCuotaActivacion.Text) + suma).ToString() : tcResumenTotalCuotaActivacion.Text;
                        tcResumenTotalResultadoActivacion.Text = Int32.TryParse(tr.Cells[9].Text, out suma) ? (Int32.Parse(tcResumenTotalResultadoActivacion.Text) + suma).ToString() : tcResumenTotalResultadoActivacion.Text;
                        tcResumenTotalCumplimientoActivacion.Text = Int32.TryParse(tcResumenTotalCuotaActivacion.Text, out suma) && suma > 0 &&
                                                                    Int32.TryParse(tcResumenTotalResultadoActivacion.Text, out suma) && suma > 0 ?
                                                                    (Math.Round(Double.Parse((Decimal.Parse(tcResumenTotalResultadoActivacion.Text) / Decimal.Parse(tcResumenTotalCuotaActivacion.Text) * 100).ToString()), 2)).ToString() :
                                                                 tcResumenTotalCumplimientoActivacion.Text;
                    }
                }
            }
        }
        tcResumenTotalCumplimientoVolumen.Text += "%";
        tcResumenTotalCumplimientoActivacion.Text += "%";

        // prepara la tabla como string para pegarla en en el portapapeles
        System.IO.StringWriter sw = new System.IO.StringWriter();
        HtmlTextWriter htmlTextWriter = new HtmlTextWriter(sw);
        string tabla = "";
        string tabChar = "\t";
        foreach (TableRow fila in tblResumen.Rows)
        {
            if (fila.Cells[0].Text != "" && fila.Cells[0].Text != "Código")
            {
                //foreach (TableCell celda in fila.Cells)
                //{
                //    tabla += celda.Text + tabChar;
                //}
                for (int i = 0; i < fila.Cells.Count; i++)
                {
                    tabla += fila.Cells[i].Text + tabChar;
                }
                tabla += "[r]";
            }
        }
        btnCopy.OnClientClick = "show('" + tabla + "');";
    }

    //protected void text_OnPreRender(object sender, EventArgs e)
    //{
    //    var a = "";
    //}

    //protected void drpRutas_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    drpRutasDesc.SelectedIndex = drpRutas.SelectedIndex;
    //}

    //protected void drpRutasDesc_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    drpRutas.SelectedIndex = drpRutasDesc.SelectedIndex;
    //}

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        int _indiceDeTab = tabRutas.Tabs.IndexOf(((Button)sender).Parent);

        Table tbl = new Table();
        string idRuta = ((Button)sender).ID.Substring(12);
        int sumaCuotaVolumen = 0;
        int sumaResultadoVolumen = 0;
        int sumaFaltanteVolumen = 0;
        int sumaCuotaActivacion = 0;
        int sumaResultadoActivacion = 0;
        int sumaFaltanteActivacion = 0;

        /*if(Int16.Parse(idRuta.Substring(4)) < 12)
            tbl = (Table)tabRutas.Tabs[Int16.Parse(idRuta.Substring(4))].Controls[3].Controls[0].Controls[0];
        //else if(idRuta.Substring(4) == "18")
        //    tbl = (Table)tabRutas.Tabs[Int16.Parse(idRuta.Substring(4)) - 2].Controls[3].Controls[0].Controls[0];
        else if (Int16.Parse(idRuta.Substring(4)) < 20)
            tbl = (Table)tabRutas.Tabs[Int16.Parse(idRuta.Substring(4)) - 1].Controls[3].Controls[0].Controls[0];
        else if (Int16.Parse(idRuta.Substring(4)) >= 20)
            tbl = (Table)tabRutas.Tabs[19 + Int16.Parse(idRuta.Substring(4)) - 20].Controls[3].Controls[0].Controls[0];*/
        tbl = (Table)tabRutas.Tabs[_indiceDeTab].Controls[5].Controls[0].Controls[0];
        //LimpiarDatosTabla(tbl);

        //MySqlDataAdapter daCuotas = new MySqlDataAdapter("select * from cuotas " +
        //                                              "where codiRuta = '" + idRuta.Substring(4) + "' and " +
        //                                                "year(mes) = " + txtAno.Text + " and " +
        //                                              "month(mes) = " + (drpMes.SelectedIndex + 1), zuplaCon);
        //MySqlDataAdapter daVentasPorProducto = new MySqlDataAdapter(
        //   "select prod, ventoradm001.tinva.descprod, codiruta, ano, mes, cajas " +
        //   "from (select ventoradm001.tfachisb.codiprod as prod, ventoradm001.tfachisb.codiruta as codiruta, year(ventoradm001.tfachisb.fecha) as ano, month(ventoradm001.tfachisb.fecha) as mes, sum(case when ventoradm001.tfachisb.tipodocu = 'DV' then ventoradm001.tfachisb.cajas * (-1) else ventoradm001.tfachisb.cajas end) as cajas " +
        //         "from ventoradm001.tfachisb group by ventoradm001.tfachisb.codiprod, ventoradm001.tfachisb.codiruta, year(ventoradm001.tfachisb.fecha), month(ventoradm001.tfachisb.fecha) having ano = '" + txtAno.Text + "' and mes = '" + (drpMes.SelectedIndex + 1) + "' and codiruta = '" + idRuta.Substring(4) + "') as ventas " +
        //   "inner join ventoradm001.tinva on ventas.prod = ventoradm001.tinva.codiprod", ventorCon);

        //MySqlDataAdapter daActivacionPorProducto = new MySqlDataAdapter(
        //    "SELECT codiProd, COUNT(codiClie) FROM (SELECT codiProd, codiClie, SUM(CASE WHEN tipodocu = 'DV' THEN (-1) ELSE 1 END) AS Valor FROM tfachisb " +
        //                                           "WHERE YEAR(fecha) = '" + txtAno.Text + "' AND " +
        //                                                 "MONTH(fecha) = '" + (drpMes.SelectedIndex + 1) + "' AND " +
        //                                                 "codiRuta = '" + idRuta.Substring(4) + "' " +
        //                                           "GROUP BY codiProd, codiClie HAVING Valor > 0) AS Activacion " +
        //    "GROUP BY codiProd", ventorCon);

        //dsVentor.Tables["Cuotas"].Clear();
        //dsVentor.Tables["Ventas"].Clear();
        //dsVentor.Tables["Activacion"].Clear();

        //daCuotas.Fill(dsVentor.Tables["Cuotas"]);
        //daVentasPorProducto.Fill(dsVentor.Tables["Ventas"]);
        //daActivacionPorProducto.Fill(dsVentor.Tables["Activacion"]);
        //DataTable tblCuotas = conVentor.ObtenerCuotasPorRutaPorMes(idRuta.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
        //DataTable tblVentas = conVentor.ObtenerVentasPorRutaPorMes(idRuta.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
        //DataTable tblActivacion = conVentor.ObtenerActivacionPorRutaPorMes(idRuta.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString());

        //DataView dvCuotasPorProducto = new DataView(dsVentor.Tables["Cuotas"]);
        //DataView dvVentasPorProducto = new DataView(dsVentor.Tables["Ventas"]);
        //DataView dvActivacionPorProducto = new DataView(dsVentor.Tables["Activacion"]);
        //DataView dvCuotasPorProducto = new DataView(tblCuotas);
        //DataView dvVentasPorProducto = new DataView(tblVentas);
        //DataView dvActivacionPorProducto = new DataView(tblActivacion);
        List<venCliente> _clientes = MetodosCliente.BuscarPorRuta(idRuta.Substring(4), conVentor);
        List<venFactura> _facturas = MetodosFactura.BuscarPorMesRuta(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, idRuta.Substring(4), conVentor).Where(fac => fac.TipoDocu == "FA").ToList();
        _facturas = txtAno.Text == "2016" && drpMes.SelectedIndex + 1 == 12 ? _facturas.Where(fac => fac.TipoDocu != "DV").ToList() : _facturas;
        List<venFacturaDetalle> _detallesDeFacturas = MetodosFacturaDetalle.BuscarPorNumesDocu(_facturas.Select(fac => fac.NumeDocu).ToList(), conVentor);

        foreach (venFactura _factura in _facturas)
        {
            bool _primeraLineaDeFactura = true;
            List<venFacturaDetalle> _detalles = MetodosFacturaDetalle.BuscarPorNumesDocu(new List<string> { _factura.NumeDocu }, conVentor);
            foreach (venFacturaDetalle _detalle in _detalles)
            {
                TableRow _fila = new TableRow { };

                if (_primeraLineaDeFactura)
                {
                    _fila.Cells.AddRange(new TableCell[]
                    {
                        new TableCell { Text = _detalle.NumeDocu, BorderWidth = new Unit(1), RowSpan = _detalles.Count },
                        new TableCell { Text =  _facturas.First(fac => fac.NumeDocu == _detalle.NumeDocu).Fecha.ToShortDateString(), BorderWidth = new Unit(1), RowSpan = _detalles.Count },
                        new TableCell { Text = _clientes.First(cli => cli.CodigoCliente == _facturas.First(fac => fac.NumeDocu == _detalle.NumeDocu).CodiClie).NombreCliente, BorderWidth = new Unit(1), RowSpan = _detalles.Count }
                    });
                    _primeraLineaDeFactura = false;
                }

                _fila.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = _detalle.CodiProd, BorderWidth = new Unit(1) },
                    new TableCell { Text = _detalle.Cajas.ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
                });

                tbl.Rows.Add(_fila);
            }
        }
    
        //foreach (venFacturaDetalle _detalle in _detallesDeFacturas.OrderBy(facDet => facDet.NumeDocu).ThenBy(facDet => facDet.LineNume))
        //{
        //    TableRow _fila = new TableRow { };

        //    _fila.Cells.AddRange(new TableCell[]
        //    {
        //        new TableCell { Text = _detalle.NumeDocu, BorderWidth = new Unit(1) },
        //        new TableCell { Text =  _facturas.First(fac => fac.NumeDocu == _detalle.NumeDocu).Fecha.ToShortDateString(), BorderWidth = new Unit(1) },
        //        new TableCell { Text = _clientes.First(cli => cli.CodigoCliente == _facturas.First(fac => fac.NumeDocu == _detalle.NumeDocu).CodiClie).NombreCliente, BorderWidth = new Unit(1) },
        //        new TableCell { Text = _detalle.CodiProd, BorderWidth = new Unit(1) },
        //        new TableCell { Text = _detalle.Cajas.ToString(), BorderWidth = new Unit(1) }
        //    });

        //    tbl.Rows.Add(_fila);
        //}

        /*foreach (TableRow fila in tbl.Rows)
        {
            if (fila.Cells[0].Text != "" && fila.Cells[0].Text != "Código")
            {
                double cumplimiento = 0;
                dvCuotasPorProducto.RowFilter = "codiprod = '" + fila.Cells[0].Text + "'";
                dvVentasPorProducto.RowFilter = "prod = '" + fila.Cells[0].Text + "'";
                dvActivacionPorProducto.RowFilter = "codiprod = '" + fila.Cells[0].Text + "'";
                string cuotaVolumen = dvCuotasPorProducto.Count > 0 ? dvCuotasPorProducto[0][3].ToString() : "S/I";
                string cuotaActivacion = dvCuotasPorProducto.Count > 0 ? dvCuotasPorProducto[0][4].ToString() : "S/I";
                string resultadoVolumen = dvVentasPorProducto.Count > 0 ? dvVentasPorProducto[0][5].ToString() : "0";
                string resultadoActivacion = dvActivacionPorProducto.Count > 0 ? dvActivacionPorProducto[0][1].ToString() : "0";
                string faltanteVolumen = resultadoVolumen != "S/I" && cuotaVolumen != "S/I" && cuotaVolumen != "0" && Int16.Parse(cuotaVolumen) - Int16.Parse(resultadoVolumen) > 0 ? (Int16.Parse(cuotaVolumen) - Int16.Parse(resultadoVolumen)).ToString() : "0";
                string faltanteActivacion = resultadoActivacion != "S/I" && cuotaActivacion != "S/I" && cuotaActivacion != "0" && Int16.Parse(cuotaActivacion) - Int16.Parse(resultadoActivacion) > 0 ? (Int16.Parse(cuotaActivacion) - Int16.Parse(resultadoActivacion)).ToString() : "0";

                // contenido de la celda
                fila.Cells[2].Text = cuotaVolumen;
                fila.Cells[3].Text = resultadoVolumen;
                fila.Cells[4].Text = faltanteVolumen;
                fila.Cells[5].Text = resultadoVolumen != "S/I" && cuotaVolumen != "S/I" && cuotaVolumen != "0" ? (Math.Round(Double.Parse(fila.Cells[3].Text) / Double.Parse(fila.Cells[2].Text), 2) * 100).ToString("F1") + "%" : "S/I";
                fila.Cells[6].Text = Double.TryParse(fila.Cells[5].Text.Replace("%", ""), out cumplimiento) && cumplimiento > 100 ?
                                     resultadoVolumen :
                                        (cumplimiento >= 81 ?
                                        Math.Truncate((Double.Parse(cuotaVolumen) + Double.Parse(resultadoVolumen)) / 2).ToString() :
                                            (cumplimiento >= 51 ?
                                            cuotaVolumen :
                                            "DEFINIR"));
                fila.Cells[7].Text = cuotaActivacion;
                fila.Cells[8].Text = resultadoActivacion;
                fila.Cells[9].Text = faltanteActivacion;
                fila.Cells[10].Text = resultadoActivacion != "S/I" && cuotaActivacion != "S/I" && cuotaActivacion != "0" ? (Math.Round(Double.Parse(fila.Cells[8].Text) / Double.Parse(fila.Cells[7].Text), 2) * 100).ToString("F1") + "%" : "S/I";
                fila.Cells[11].Text = Double.TryParse(fila.Cells[10].Text.Replace("%", ""), out cumplimiento) && cumplimiento >= 120 ?
                                      Math.Truncate((Double.Parse(cuotaActivacion) + Double.Parse(resultadoActivacion)) / 2).ToString() :
                                        (cumplimiento > 0 ?
                                        cuotaActivacion :
                                        "DEFINIR");

                // formato de la celda
                if (fila.Cells[5].Text != "S/I" && Double.Parse(fila.Cells[5].Text.Replace("%", "")) >= 100)
                    fila.Cells[5].BackColor = System.Drawing.Color.FromArgb(0, 176, 80);
                else if (fila.Cells[5].Text != "S/I" && Double.Parse(fila.Cells[5].Text.Replace("%", "")) >= 70 && Double.Parse(fila.Cells[5].Text.Replace("%", "")) < 100)
                    fila.Cells[5].BackColor = System.Drawing.Color.FromArgb(255, 255, 0);
                else if (fila.Cells[5].Text != "S/I" && Double.Parse(fila.Cells[5].Text.Replace("%", "")) < 70)
                    fila.Cells[5].BackColor = System.Drawing.Color.FromArgb(255, 0, 0);
                else
                    fila.Cells[5].BackColor = System.Drawing.Color.Empty;
                if (fila.Cells[10].Text != "S/I" && Double.Parse(fila.Cells[10].Text.Replace("%", "")) >= 100)
                    fila.Cells[10].BackColor = System.Drawing.Color.FromArgb(0, 176, 80);
                else if (fila.Cells[10].Text != "S/I" && Double.Parse(fila.Cells[10].Text.Replace("%", "")) >= 70 && Double.Parse(fila.Cells[10].Text.Replace("%", "")) < 100)
                    fila.Cells[10].BackColor = System.Drawing.Color.FromArgb(255, 255, 0);
                else if (fila.Cells[10].Text != "S/I" && Double.Parse(fila.Cells[10].Text.Replace("%", "")) < 70)
                    fila.Cells[10].BackColor = System.Drawing.Color.FromArgb(255, 0, 0);
                else
                    fila.Cells[10].BackColor = System.Drawing.Color.Empty;

                sumaCuotaVolumen = cuotaVolumen != "S/I" ? Int32.Parse(cuotaVolumen) + sumaCuotaVolumen : sumaCuotaVolumen;
                sumaResultadoVolumen = resultadoVolumen != "S/I" ? Int32.Parse(resultadoVolumen) + sumaResultadoVolumen : sumaResultadoVolumen;
                sumaFaltanteVolumen = faltanteVolumen != "S/I" ? Int32.Parse(faltanteVolumen) + sumaFaltanteVolumen : sumaFaltanteVolumen;
                sumaCuotaActivacion = cuotaActivacion != "S/I" ? Int32.Parse(cuotaActivacion) + sumaCuotaActivacion : sumaCuotaActivacion;
                sumaResultadoActivacion = resultadoActivacion != "S/I" ? Int32.Parse(resultadoActivacion) + sumaResultadoActivacion : sumaResultadoActivacion;
                sumaFaltanteActivacion = faltanteActivacion != "S/I" ? Int32.Parse(faltanteActivacion) + sumaFaltanteActivacion : sumaFaltanteActivacion;
            }

            // Totales
            tbl.Rows[1].Cells[2].Text = sumaCuotaVolumen > 0 ? sumaCuotaVolumen.ToString() : ".";
            tbl.Rows[1].Cells[3].Text = sumaResultadoVolumen > 0 ? sumaResultadoVolumen.ToString() : ".";
            tbl.Rows[1].Cells[4].Text = sumaFaltanteVolumen > 0 ? (sumaCuotaVolumen - sumaResultadoVolumen).ToString() : ".";
            tbl.Rows[1].Cells[5].Text = sumaCuotaVolumen > 0 || sumaResultadoVolumen > 0 ? Math.Round(Double.Parse(sumaResultadoVolumen.ToString()) / Double.Parse(sumaCuotaVolumen.ToString()) * 100, 2).ToString() + "%": ".";
            tbl.Rows[1].Cells[7].Text = sumaCuotaActivacion > 0 ? sumaCuotaActivacion.ToString() : ".";
            tbl.Rows[1].Cells[8].Text = sumaResultadoActivacion > 0 ? sumaResultadoActivacion.ToString() : ".";
            tbl.Rows[1].Cells[9].Text = sumaFaltanteActivacion > 0 ? sumaFaltanteActivacion.ToString() : ".";
            tbl.Rows[1].Cells[10].Text = sumaCuotaActivacion > 0 || sumaResultadoActivacion > 0 ? Math.Round(Double.Parse(sumaResultadoActivacion.ToString()) / Double.Parse(sumaCuotaActivacion.ToString()) * 100, 2).ToString() + "%" : ".";
        }*/

        // prepara la tabla como string para pegarla en en el portapapeles
        System.IO.StringWriter sw = new System.IO.StringWriter();
        HtmlTextWriter htmlTextWriter = new HtmlTextWriter(sw);
        AjaxControlToolkit.TabPanel tab = (AjaxControlToolkit.TabPanel)((Button)sender).Parent;
        Button btnCopiar = (Button)tab.FindControl("btnCopiar" + idRuta);
        tbl.RenderControl(htmlTextWriter);
        string sTabla = htmlTextWriter.InnerWriter.ToString().Replace("\r\n", "[r]");
        btnCopiar.OnClientClick = "copiarRuta('" + idRuta + "', '" + sTabla + "');";
    }

    private void LimpiarDatosTabla(Table tabla)
    {
        tabla.Rows[1].Cells[2].Text = ".";
        tabla.Rows[1].Cells[3].Text = ".";
        tabla.Rows[1].Cells[4].Text = ".";
        //tabla.Rows[1].Cells[5].Text = ".";

        //tabla.Rows[1].Cells[7].Text = ".";
        //tabla.Rows[1].Cells[8].Text = ".";
        //tabla.Rows[1].Cells[9].Text = ".";
        //tabla.Rows[1].Cells[10].Text = ".";

        for (int i = 3; i < tabla.Rows.Count; i++)
        {
            for (int j = 2; j < tabla.Rows[i].Cells.Count; j++)
            {
                tabla.Rows[i].Cells[j].Text = "";
            }
        }
    }
}

class plantilla : ITemplate
{
    public void InstantiateIn(Control container)
    {
        Label lblUpdPro = new Label { Text = "Actualizando...", ForeColor = System.Drawing.Color.AliceBlue };
    }
}