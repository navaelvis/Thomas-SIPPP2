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

public partial class Ventas_CuotasPorRuta : System.Web.UI.Page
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
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Cuotas y resultados por rutas" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conVentor);

            if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\enava", "ZUPLA\\rtorrealba", "ZUPLA\\cgarcia", "ZUPLA\\mbracho", "ZUPLA\\juzcategui", "ZUPLA\\kgutierrez", "ZUPLA\\kpaz" }.Contains(User.Identity.Name))
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else if (_usuario != null && _usuario.VenCuotas.Substring(0, 1) == "1")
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

        DateTime hoy = DateTime.Now;

        if (!Page.IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;
        }

        dtProductos = conVentor.ObtenerProductos();

        dtRutas = conVentor.ObtenerTabla("truta", new string[] { "codiruta", "codisupe", "nombvend" });

        List<venUsuarioRuta> _usuarioRutas = MetodosUsuarioRuta.BuscarPorUsuario(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        
        //foreach (DataRow fila in dsVentor.Tables["truta"].Rows)
        foreach (DataRow fila in dtRutas.Rows)
        {
            if (!_usuarioRutas.Any(usu => usu.CodigoRuta.Contains(fila[0].ToString())))
                continue;

            AjaxControlToolkit.TabPanel tabRuta = new AjaxControlToolkit.TabPanel { ID = "Ruta" + fila[0].ToString(), HeaderText = "Ruta" + fila[0].ToString() };
            string ruta = "Ruta" + fila[0].ToString();
            Button btnConsultar = new Button { ID = "btnConsultar" + ruta, Text = "Consultar" };
            btnConsultar.Click += btnConsultar_Click;
            Button btnCopiar = new Button { ID = "btnCopiar" + ruta, Text = "Copiar" };

            // construir tabla
            Table tblRuta = new Table { ID = "tbl" + ruta, CellSpacing = 0 };
            tblRuta.Font.Size = new FontUnit(8);

            TableRow tr1 = new TableRow { HorizontalAlign = HorizontalAlign.Center };
            TableCell tc1 = new TableCell();
            TableCell tc2 = new TableCell();
            TableCell tc3 = new TableCell { Text = "Volumen", ColumnSpan = 5, BackColor = System.Drawing.Color.FromArgb(146, 208, 80), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tc4 = new TableCell { Text = "Activación", ColumnSpan = 5, BackColor = System.Drawing.Color.FromArgb(255, 192, 0), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            tr1.Cells.Add(tc1);
            tr1.Cells.Add(tc2);
            tr1.Cells.Add(tc3);
            tr1.Cells.Add(tc4);

            TableRow tr2 = new TableRow { HorizontalAlign = HorizontalAlign.Center };
            TableCell tc5 = new TableCell();
            TableCell tc6 = new TableCell();
            TableCell tcTotalCuotaVolumen = new TableCell { ID = "tcTotalCuotaVolumen" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(146, 208, 80), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tcTotalResultadoVolumen = new TableCell { ID = "tcTotalResultadoVolumen" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(146, 208, 80), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tcTotalFaltanteVolumen = new TableCell { ID = "tcTotalFaltanteVolumen" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(146, 208, 80), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tcCumplimientoVolumen = new TableCell { ID = "tcCumplimientoVolumen" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(146, 208, 80), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tcVolumenSugeridaMes = new TableCell { Text = "Cuota sugerida ", RowSpan = 2, BackColor = System.Drawing.Color.FromArgb(141, 180, 227), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tcTotalCuotaActivacion = new TableCell { ID = "tcTotalCuotaActivacion" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(255, 192, 0), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tcTotalResultadoActivacion = new TableCell { ID = "tcTotalResultadoActivacion" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(255, 192, 0), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tcTotalFaltanteActivacion = new TableCell { ID = "tcTotalFaltanteActivacion" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(255, 192, 0), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tcCumplimientoActivacion = new TableCell { ID = "tcCumplimientoActivacion" + ruta, Text = ".", BackColor = System.Drawing.Color.FromArgb(255, 192, 0), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tcActivacionSugeridaMes = new TableCell { Text = "Cuota sugerida ", RowSpan = 2, BackColor = System.Drawing.Color.FromArgb(141, 180, 227), BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            tr2.Cells.Add(tc5);
            tr2.Cells.Add(tc6);
            tr2.Cells.Add(tcTotalCuotaVolumen);
            tr2.Cells.Add(tcTotalResultadoVolumen);
            tr2.Cells.Add(tcTotalFaltanteVolumen);
            tr2.Cells.Add(tcCumplimientoVolumen);
            tr2.Cells.Add(tcVolumenSugeridaMes);
            tr2.Cells.Add(tcTotalCuotaActivacion);
            tr2.Cells.Add(tcTotalResultadoActivacion);
            tr2.Cells.Add(tcTotalFaltanteActivacion);
            tr2.Cells.Add(tcCumplimientoActivacion);
            tr2.Cells.Add(tcActivacionSugeridaMes);

            TableRow tr3 = new TableRow { BackColor = System.Drawing.Color.FromArgb(141, 180, 227), HorizontalAlign = HorizontalAlign.Center };
            TableCell tc7 = new TableCell { Text = "Código", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tc8 = new TableCell { Text = "Producto", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tc9 = new TableCell { Text = "Cuota vol.", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tc10 = new TableCell { Text = "Resultado", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tc11 = new TableCell { Text = "Faltante", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tc12 = new TableCell { Text = "% cumplimiento", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tc13 = new TableCell { Text = "Cuota act.", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tc14 = new TableCell { Text = "Resultado", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tc15 = new TableCell { Text = "Faltante", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            TableCell tc16 = new TableCell { Text = "% cumplimiento", BorderStyle = BorderStyle.Groove, BorderWidth = 1 };
            tr3.Cells.Add(tc7);
            tr3.Cells.Add(tc8);
            tr3.Cells.Add(tc9);
            tr3.Cells.Add(tc10);
            tr3.Cells.Add(tc11);
            tr3.Cells.Add(tc12);
            tr3.Cells.Add(tc13);
            tr3.Cells.Add(tc14);
            tr3.Cells.Add(tc15);
            tr3.Cells.Add(tc16);

            tblRuta.Rows.Add(tr1);
            tblRuta.Rows.Add(tr2);
            tblRuta.Rows.Add(tr3);

            // agrega el botón y la tabla al tab
            tabRuta.Controls.Add(btnConsultar);
            tabRuta.Controls.Add(btnCopiar);

            UpdatePanel updRuta = new UpdatePanel { ID = "upd" + ruta };
            updRuta.ContentTemplateContainer.Controls.Add(tblRuta);
            AsyncPostBackTrigger updTrigger = new AsyncPostBackTrigger { ControlID = btnConsultar.ID, EventName = "Click" };
            updRuta.Triggers.Add(updTrigger);

            UpdateProgress updPro = new UpdateProgress();
            updPro.ProgressTemplate = new clsPlantilla();

            if (ruta == "Ruta04")
                updPro.AssociatedUpdatePanelID = updRuta.ID;

            tabRuta.Controls.Add(updPro);
            tabRuta.Controls.Add(updRuta);

            // agrega el tab a tabContainer
            tabRutas.Tabs.Add(tabRuta);

            //foreach (DataRow producto in dsVentor.Tables["Productos"].Rows)
            foreach (DataRow producto in dtProductos.Rows)
            {
                TableCell tc = new TableCell();
                tc.Controls.Add(new Label { Text = "N/A" });
                TableRow row = new TableRow();
                row.Cells.AddRange(new TableCell[]
                                        {
                                            new TableCell { Text = producto[0].ToString(), BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
                                            new TableCell { Text = producto[1].ToString(), BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
                                            new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
                                            new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
                                            new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
                                            new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
                                            new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
                                            new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
                                            new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
                                            new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
                                            new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) },
                                            new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) }
                                        });
                tblRuta.Rows.Add(row);
            }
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

        dtSubGrupos = conVentor.ObtenerSubGrupos();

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
                for (int i = 0; i < fila.Cells.Count; i++)
                {
                    tabla += fila.Cells[i].Text + tabChar;
                }
                tabla += "[r]";
            }
        }
        btnCopy.OnClientClick = "show('" + tabla + "');";
    }
    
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
        
        tbl = (Table)tabRutas.Tabs[_indiceDeTab].Controls[3].Controls[0].Controls[0];
        LimpiarDatosTabla(tbl);

        DataTable tblCuotas = conVentor.ObtenerCuotasPorRutaPorMes(idRuta.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
        DataTable tblVentas = txtAno.Text == "2016" && drpMes.SelectedIndex + 1 == 12 ? conVentor.ObtenerVentasPorRutaPorMesSinDV(idRuta.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString()) : conVentor.ObtenerVentasPorRutaPorMes(idRuta.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
        DataTable tblActivacion = txtAno.Text == "2016" && drpMes.SelectedIndex + 1 == 12 ? conVentor.ObtenerActivacionPorRutaPorMesSinDV(idRuta.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString()) : conVentor.ObtenerActivacionPorRutaPorMes(idRuta.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString());

        DataView dvCuotasPorProducto = new DataView(tblCuotas);
        DataView dvVentasPorProducto = new DataView(tblVentas);
        DataView dvActivacionPorProducto = new DataView(tblActivacion);
        foreach (TableRow fila in tbl.Rows)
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
        }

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
        tabla.Rows[1].Cells[5].Text = ".";

        tabla.Rows[1].Cells[7].Text = ".";
        tabla.Rows[1].Cells[8].Text = ".";
        tabla.Rows[1].Cells[9].Text = ".";
        tabla.Rows[1].Cells[10].Text = ".";

        for (int i = 3; i < tabla.Rows.Count; i++)
        {
            for (int j = 2; j < tabla.Rows[i].Cells.Count; j++)
            {
                tabla.Rows[i].Cells[j].Text = "";
            }
        }
    }
}

class clsPlantilla : ITemplate
{
    public void InstantiateIn(Control container)
    {
        Label lblUpdPro = new Label { Text = "Actualizando...", ForeColor = System.Drawing.Color.AliceBlue };
    }
}