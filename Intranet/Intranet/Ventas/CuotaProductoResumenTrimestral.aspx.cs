using Datos;
using Datos.Ventas;
using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Ventas_CuotaProductoResumenTrimestral : System.Web.UI.Page
{
    private MySqlConnection ventorCon = new MySqlConnection("Server=172.16.5.243;Database=ventoradm001;Uid=ESTACIONES;Pwd=123;");
    private MySqlConnection zuplaCon = new MySqlConnection("Server=172.16.5.243;Database=zupla;Uid=ESTACIONES;Pwd=123;");
    private Conexion conVentor = new Conexion(TipoBaseDatos.MySql);
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    //private OleDbConnection indicadoresCon = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=C:\\inetpub\\wwwroot\\Intranet\\App_Data\\Indicadores.mdb");

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Resumen trimestral de cuotas por producto" });
        if (User.Identity.IsAuthenticated)
        {
            if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\eapedraja", "ZUPLA\\rtorrealba", "ZUPLA\\cgarcia", "ZUPLA\\mbracho", "ZUPLA\\enava", "ZUPLA\\kgutierrez" }.Contains(User.Identity.Name))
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

        if (!IsPostBack)
        {
            DateTime hoy = DateTime.Now;
            txtAno.Text = hoy.Year.ToString();

            switch (hoy.Month)
            {
                case 1:
                    drpTrimestre.SelectedIndex = 9;
                    break;
                case 2:
                case 3:
                    drpTrimestre.SelectedIndex = 0;
                    break;
                case 4:
                case 5:
                    drpTrimestre.SelectedIndex = 1;
                    break;
                case 6:
                    drpTrimestre.SelectedIndex = 2;
                    break;
                case 7:
                    drpTrimestre.SelectedIndex = 3;
                    break;
                case 8:
                    drpTrimestre.SelectedIndex = 4;
                    break;
                case 9:
                    drpTrimestre.SelectedIndex = 5;
                    break;
                case 10:
                    drpTrimestre.SelectedIndex = 6;
                    break;
                case 11:
                    drpTrimestre.SelectedIndex = 7;
                    break;
                case 12:
                    drpTrimestre.SelectedIndex = 8;
                    break;
            }
        }
    }

    protected void btnGenerarResumenTrimestral_Click(object sender, EventArgs e)
    {
        //DataSet dsVentor = new DataSet();
        //dsVentor.Tables.Add("ventasPorProducto");
        //dsVentor.Tables.Add("Cuotas");
        //dsVentor.Tables.Add("truta");
        //dsVentor.Tables.Add("tinva");
        //dsVentor.Tables.Add("tfachisb");

        int inicioTrimestre = 0;
        int finTrimestre = 0;
        string trimestre = "";

        switch (drpTrimestre.SelectedIndex)
        {
            case 0:
                inicioTrimestre = 1;
                finTrimestre = 3;
                trimestre = "'1', '2', '3'";
                break;
            case 1:
                inicioTrimestre = 2;
                finTrimestre = 4;
                trimestre = "'2', '3', '4'";
                break;
            case 2:
                inicioTrimestre = 3;
                finTrimestre = 5;
                trimestre = "'3', '4', '5'";
                break;
            case 3:
                inicioTrimestre = 4;
                finTrimestre = 6;
                trimestre = "'4', '5', '6'";
                break;
            case 4:
                inicioTrimestre = 5;
                finTrimestre = 7;
                trimestre = "'5', '6', '7'";
                break;
            case 5:
                inicioTrimestre = 6;
                finTrimestre = 8;
                trimestre = "'6', '7', '8'";
                break;
            case 6:
                inicioTrimestre = 7;
                finTrimestre = 9;
                trimestre = "'7', '8', '9'";
                break;
            case 7:
                inicioTrimestre = 8;
                finTrimestre = 10;
                trimestre = "'8', '9', '10'";
                break;
            case 8:
                inicioTrimestre = 9;
                finTrimestre = 11;
                trimestre = "'9', '10', '11'";
                break;
            case 9:
                inicioTrimestre = 10;
                finTrimestre = 12;
                trimestre = "'10', '11', '12'";
                break;
        }

        DataTable dtVentasPorProduto = new DataTable();
        if (inicioTrimestre <= 10)
            dtVentasPorProduto = conVentor.ObtenerVentasPorProductosPorTrimestre(trimestre, txtAno.Text);
        else if (inicioTrimestre > 10)
        {
            DataTable aux1 = txtAno.Text == "2016" ? conVentor.ObtenerVentasPorProductosPorMesSinDV(inicioTrimestre.ToString(), txtAno.Text) : conVentor.ObtenerVentasPorProductosPorMes(inicioTrimestre.ToString(), txtAno.Text);
            DataTable aux2 = txtAno.Text == "2016" ? conVentor.ObtenerVentasPorProductosPorTrimestreSinDV(inicioTrimestre == 11 ? "12" : "1", inicioTrimestre == 11 ? txtAno.Text : (int.Parse(txtAno.Text) + 1).ToString()) : conVentor.ObtenerVentasPorProductosPorTrimestre(inicioTrimestre == 11 ? "12" : "1", inicioTrimestre == 11 ? txtAno.Text : (int.Parse(txtAno.Text) + 1).ToString());
            DataTable aux3 = txtAno.Text == "2016" ? conVentor.ObtenerVentasPorProductosPorTrimestreSinDV(inicioTrimestre == 11 ? "12" : "1", inicioTrimestre == 11 ? txtAno.Text : (int.Parse(txtAno.Text) + 1).ToString()) : conVentor.ObtenerVentasPorProductosPorTrimestre(inicioTrimestre == 11 ? "1" : "2", (int.Parse(txtAno.Text) + 1).ToString());
            for (int j = 0; j > -1; j++)
            {
                if (dtVentasPorProduto.Columns.Count == 0)
                {
                    for (int _col = 0; _col < aux1.Columns.Count; _col++)
                    {
                        dtVentasPorProduto.Columns.Add(aux1.Columns[_col].ColumnName, aux1.Columns[_col].DataType);
                    }
                }
                if (j < aux1.Rows.Count)
                    dtVentasPorProduto.Rows.Add(aux1.Rows[j].ItemArray);
                if (j < aux2.Rows.Count)
                    dtVentasPorProduto.Rows.Add(aux2.Rows[j].ItemArray);
                if (j < aux3.Rows.Count)
                    dtVentasPorProduto.Rows.Add(aux3.Rows[j].ItemArray);

                if (j >= aux1.Rows.Count && j >= aux2.Rows.Count && j >= aux3.Rows.Count)
                {
                    j = -2;
                }
            }
        }
        DataTable dtCuotas = conVentor.ObtenerCuotasParaTriemestre(trimestre, txtAno.Text);
        DataTable dtProductos = conVentor.ObtenerProductosParaReporteTrimestral();

        // contrucción de de la tabla productos
        tblProductos.Rows.Clear();
        tblProductos.Font.Name = "Consolas";
        tblProductos.Font.Size = new FontUnit(9);
        tblProductos.BorderStyle = BorderStyle.Groove;
        tblProductos.BorderWidth = new Unit(1);
        tblProductos.CellSpacing = 0;

        TableRow tr1 = new TableRow(); tr1.BackColor = System.Drawing.Color.FromArgb(141, 180, 227);
        TableRow tr2 = new TableRow(); tr2.BackColor = System.Drawing.Color.FromArgb(165, 196, 233);
        TableRow tr3 = new TableRow(); tr3.BackColor = System.Drawing.Color.FromArgb(189, 212, 239);

        TableCell tcProductHeader = new TableCell();
        tcProductHeader.Text = "Producto";
        tcProductHeader.Height = new Unit(51);
        tcProductHeader.ColumnSpan = 2;
        tcProductHeader.VerticalAlign = VerticalAlign.Bottom;
        tcProductHeader.BorderWidth = new Unit(1);
        tcProductHeader.Font.Size = new FontUnit(10);
        tr1.Cells.Add(tcProductHeader);
        tblProductos.Rows.Add(tr1);

        // construcción de la tbala rutas
        tblRutas.Rows.Clear();
        tblRutas.Font.Name = "Consolas";
        tblRutas.Font.Size = new FontUnit(9);
        tblRutas.CellSpacing = 0;

        List<venUsuarioRuta> _usuarioRutas = MetodosUsuarioRuta.BuscarPorUsuario(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

        TableRow trRuta = new TableRow(); trRuta.BackColor = System.Drawing.Color.FromArgb(141, 180, 227);
        trRuta.BorderWidth = new Unit(1);
        trRuta.Font.Size = new FontUnit(10);
        for (int ruta = 1; ruta <= 16; ruta++)
        {
            if (!_usuarioRutas.Any(usu => usu.CodigoRuta.Contains(ruta.ToString())))
                continue;

            if (!(new int[] { 3, 4, 5, 7, 9, 15, 16 }.Contains(ruta)))
                continue;

            //if (ruta < 3)
            //    ruta = 3;
            //else if (ruta == 6)
            //    ruta = 7;
            //else if (ruta > 7 && ruta < 15)
            //    ruta = 15;

            TableCell tcRuta = new TableCell();
            tcRuta.Text = "Ruta" + "00".Substring(0, 2 - ruta.ToString().Length) + ruta.ToString();
            tcRuta.ColumnSpan = 9;
            tcRuta.HorizontalAlign = HorizontalAlign.Center;
            tcRuta.BorderWidth = new Unit(1);
            tcRuta.Font.Size = new FontUnit(10);
            trRuta.Cells.Add(tcRuta);
            for (int j = inicioTrimestre; j <= (inicioTrimestre == 11 ? 13 : inicioTrimestre == 12 ? 14 : finTrimestre); j++)
            {
                TableCell tcMes = new TableCell();
                tcMes.ColumnSpan = 3;
                tcMes.HorizontalAlign = HorizontalAlign.Center;
                tcMes.Text = j == 13 ? ((Mes)1).ToString() : j == 14 ? ((Mes)2).ToString() : ((Mes)j).ToString();
                tcMes.Font.Size = new FontUnit(10);
                tcMes.BorderWidth = new Unit(1);
                tr2.Cells.Add(tcMes);
                for (int k = 1; k <= 3; k++)
                {
                    TableCell tcColumna = new TableCell();
                    tcColumna.Text = ((Columna)k).ToString();
                    tcColumna.BorderWidth = new Unit(1);
                    tcColumna.Font.Size = new FontUnit(8);
                    tcColumna.HorizontalAlign = HorizontalAlign.Center;
                    tr3.Cells.Add(tcColumna);
                }
            }
            tblRutas.Rows.Add(trRuta);
        }
        tblRutas.Rows.Add(tr2);
        tblRutas.Rows.Add(tr3);
        // agrega los datos a la tabla
        foreach (DataRow producto in dtProductos.Rows)
        {
            TableRow tr = new TableRow();
            tr.ID = producto[0].ToString();

            // celdas de producto
            TableCell tcProdcutoCodigo = new TableCell(); tcProdcutoCodigo.BackColor = System.Drawing.Color.FromArgb(189, 212, 239);
            tcProdcutoCodigo.BorderWidth = new Unit(1);
            tcProdcutoCodigo.Text = producto[0].ToString();
            TableCell tcProducto = new TableCell(); tcProducto.BackColor = System.Drawing.Color.FromArgb(189, 212, 239);
            tcProducto.BorderWidth = new Unit(1);
            tcProducto.Text = producto[1].ToString();
            tr.Cells.Add(tcProdcutoCodigo);
            tr.Cells.Add(tcProducto);
            tblProductos.Rows.Add(tr);

            TableRow trDatos = new TableRow();
            for (int ruta = 1; ruta <= 16; ruta++)
            {
                if (!(new int[] { 3, 4, 5, 7, 9, 15, 16 }.Contains(ruta)))
                    continue;

                //if (ruta < 3)
                //    ruta = 3;
                //else if (ruta == 6)
                //    ruta = 7;
                //else if (ruta > 7 && ruta < 15)
                //    ruta = 15;

                for (int mes = inicioTrimestre; mes <= (inicioTrimestre == 11 ? 13 : inicioTrimestre == 12 ? 14 : finTrimestre); mes++)
                //for (int mes = inicioTrimestre; mes <= finTrimestre; mes++)
                {
                    //if (mes == 6)
                    //    System.Diagnostics.Debug.WriteLine(producto[0].ToString() + " - " + ruta.ToString() + " - " + mes.ToString());
                    //DataView dvVentasPorProductoPorRutaPorMes = new DataView(dsVentor.Tables["ventasPorProducto"]);
                    DataView dvVentasPorProductoPorRutaPorMes = new DataView(dtVentasPorProduto);
                    dvVentasPorProductoPorRutaPorMes.RowFilter = "prod = '" + producto[0] + "' and " +
                                                                 "codiruta = '" + "00".Substring(0, 2 - ruta.ToString().Length) + ruta.ToString() + " ' and " +
                                                                 "mes = '" + (mes == 13 ? "1" : mes == 14 ? "2" : mes.ToString()) + "'";
                    //DataView dvCuotasPorProductoPorRutaPorMes = new DataView(dsVentor.Tables["Cuotas"]);
                    DataView dvCuotasPorProductoPorRutaPorMes = new DataView(dtCuotas);
                    dvCuotasPorProductoPorRutaPorMes.RowFilter = string.Format("codiprod = '{0}' and codiruta = '{1}' and mes = {2} and ano = {3}",
                                                                               producto[0],
                                                                               "00".Substring(0, 2 - ruta.ToString().Length) + ruta.ToString(),
                                                                               (mes == 13 ? "1" : mes == 14 ? "2" : mes.ToString()),
                                                                               (mes > 12 ? (int.Parse(txtAno.Text) + 1).ToString() : txtAno.Text));

                    // celda de cuota
                    TableCell tcCuota = new TableCell();
                    tcCuota.Text = dvCuotasPorProductoPorRutaPorMes.Count > 0 ? dvCuotasPorProductoPorRutaPorMes[0][2].ToString() : "S/I";
                    tcCuota.BorderWidth = new Unit(1);
                    tcCuota.HorizontalAlign = HorizontalAlign.Center;
                    trDatos.Cells.Add(tcCuota);

                    // celda de resultado
                    TableCell tcResultado = new TableCell();
                    tcResultado.Text = dvVentasPorProductoPorRutaPorMes.Count > 0 ? dvVentasPorProductoPorRutaPorMes[0][5].ToString() : "S/I";
                    tcResultado.BorderWidth = new Unit(1);
                    tcResultado.HorizontalAlign = HorizontalAlign.Center;
                    trDatos.Cells.Add(tcResultado);

                    // celda de cumplimiento
                    TableCell tcCumplimiento = new TableCell();
                    tcCumplimiento.Text = dvVentasPorProductoPorRutaPorMes.Count > 0 &&
                                          dvCuotasPorProductoPorRutaPorMes.Count > 0 ?
                                          (dvCuotasPorProductoPorRutaPorMes[0][2].ToString() != "0" ?
                                          Math.Round(Decimal.Parse(dvVentasPorProductoPorRutaPorMes[0][5].ToString()) / Decimal.Parse(dvCuotasPorProductoPorRutaPorMes[0][2].ToString()) * 100, 1).ToString() + "%" :
                                          "0") : "S/I";
                    if (tcCumplimiento.Text != "S/I" && tcCumplimiento.Text != "0")
                    {
                        Decimal valorCelda;
                        bool conv = Decimal.TryParse(tcCumplimiento.Text.Substring(0, tcCumplimiento.Text.Length - 2), out valorCelda);
                        if (valorCelda < 70)
                        {
                            tcCumplimiento.BackColor = System.Drawing.Color.Red;
                        }
                        else if (valorCelda >= 70 && valorCelda < 100)
                        {
                            tcCumplimiento.BackColor = System.Drawing.Color.Yellow;
                        }
                        else
                            tcCumplimiento.BackColor = System.Drawing.Color.FromArgb(0, 176, 80);
                    }

                    tcCumplimiento.BorderWidth = new Unit(1);
                    tcCumplimiento.HorizontalAlign = HorizontalAlign.Center;
                    trDatos.Cells.Add(tcCumplimiento);
                }
            }

            tblRutas.Rows.Add(trDatos);
        }

        // Genera resumen por ozs
        DataTable dtResumenPorOzs = new DataTable();
        dtResumenPorOzs.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("Capacidad"),
            new DataColumn("Ruta"),
            new DataColumn(((Mes)inicioTrimestre).ToString()),
            new DataColumn(inicioTrimestre == 11 ? ((Mes)12).ToString() : inicioTrimestre == 12 ? ((Mes)1).ToString() : ((Mes)(inicioTrimestre + 1)).ToString()),
            new DataColumn(inicioTrimestre == 11 ? ((Mes)1).ToString() : inicioTrimestre == 12 ? ((Mes)2).ToString() : ((Mes)(inicioTrimestre + 2)).ToString())
        });

        // 10 oz
        dtResumenPorOzs.Rows.Add("10 oz", "Ruta03",
            Int32.Parse(tblRutas.Rows[3].Cells[1].Text != "S/I" ? tblRutas.Rows[3].Cells[1].Text : "0"),
            Int32.Parse(tblRutas.Rows[3].Cells[4].Text != "S/I" ? tblRutas.Rows[3].Cells[4].Text : "0"),
            Int32.Parse(tblRutas.Rows[3].Cells[7].Text != "S/I" ? tblRutas.Rows[3].Cells[7].Text : "0"));
        dtResumenPorOzs.Rows.Add("10 oz", "Ruta04", 
            Int32.Parse(tblRutas.Rows[3].Cells[10].Text != "S/I" ? tblRutas.Rows[3].Cells[10].Text : "0"),
            Int32.Parse(tblRutas.Rows[3].Cells[13].Text != "S/I" ? tblRutas.Rows[3].Cells[13].Text : "0"),
            Int32.Parse(tblRutas.Rows[3].Cells[16].Text != "S/I" ? tblRutas.Rows[3].Cells[16].Text : "0"));
        dtResumenPorOzs.Rows.Add("10 oz", "Ruta05", 
            Int32.Parse(tblRutas.Rows[3].Cells[19].Text != "S/I" ? tblRutas.Rows[3].Cells[19].Text : "0"),
            Int32.Parse(tblRutas.Rows[3].Cells[22].Text != "S/I" ? tblRutas.Rows[3].Cells[22].Text : "0"),
            Int32.Parse(tblRutas.Rows[3].Cells[25].Text != "S/I" ? tblRutas.Rows[3].Cells[25].Text : "0"));
        dtResumenPorOzs.Rows.Add("10 oz", "Ruta07", 
            Int32.Parse(tblRutas.Rows[3].Cells[28].Text != "S/I" ? tblRutas.Rows[3].Cells[28].Text : "0"),
            Int32.Parse(tblRutas.Rows[3].Cells[31].Text != "S/I" ? tblRutas.Rows[3].Cells[31].Text : "0"),
            Int32.Parse(tblRutas.Rows[3].Cells[34].Text != "S/I" ? tblRutas.Rows[3].Cells[34].Text : "0"));
        dtResumenPorOzs.Rows.Add("10 oz", "Ruta15",
            Int32.Parse(tblRutas.Rows[3].Cells[37].Text != "S/I" ? tblRutas.Rows[3].Cells[37].Text : "0"),
            Int32.Parse(tblRutas.Rows[3].Cells[40].Text != "S/I" ? tblRutas.Rows[3].Cells[40].Text : "0"),
            Int32.Parse(tblRutas.Rows[3].Cells[43].Text != "S/I" ? tblRutas.Rows[3].Cells[43].Text : "0"));
        dtResumenPorOzs.Rows.Add("10 oz", "Ruta16", 
            Int32.Parse(tblRutas.Rows[3].Cells[46].Text != "S/I" ? tblRutas.Rows[3].Cells[46].Text : "0"), 
            Int32.Parse(tblRutas.Rows[3].Cells[49].Text != "S/I" ? tblRutas.Rows[3].Cells[49].Text : "0"), 
            Int32.Parse(tblRutas.Rows[3].Cells[52].Text != "S/I" ? tblRutas.Rows[3].Cells[52].Text : "0"));
        // Z9CITO
        dtResumenPorOzs.Rows.Add("Z9CITO", "Ruta03",
            Int32.Parse(tblRutas.Rows[9].Cells[1].Text != "S/I" ? tblRutas.Rows[9].Cells[1].Text : "0"),
            Int32.Parse(tblRutas.Rows[9].Cells[4].Text != "S/I" ? tblRutas.Rows[9].Cells[4].Text : "0"),
            Int32.Parse(tblRutas.Rows[9].Cells[7].Text != "S/I" ? tblRutas.Rows[9].Cells[7].Text : "0"));
        dtResumenPorOzs.Rows.Add("Z9CITO", "Ruta04",
            Int32.Parse(tblRutas.Rows[9].Cells[10].Text != "S/I" ? tblRutas.Rows[9].Cells[10].Text : "0"),
            Int32.Parse(tblRutas.Rows[9].Cells[13].Text != "S/I" ? tblRutas.Rows[9].Cells[13].Text : "0"),
            Int32.Parse(tblRutas.Rows[9].Cells[16].Text != "S/I" ? tblRutas.Rows[9].Cells[16].Text : "0"));
        dtResumenPorOzs.Rows.Add("Z9CITO", "Ruta05",
            Int32.Parse(tblRutas.Rows[9].Cells[19].Text != "S/I" ? tblRutas.Rows[9].Cells[19].Text : "0"),
            Int32.Parse(tblRutas.Rows[9].Cells[22].Text != "S/I" ? tblRutas.Rows[9].Cells[22].Text : "0"),
            Int32.Parse(tblRutas.Rows[9].Cells[25].Text != "S/I" ? tblRutas.Rows[9].Cells[25].Text : "0"));
        dtResumenPorOzs.Rows.Add("Z9CITO", "Ruta07",
            Int32.Parse(tblRutas.Rows[9].Cells[28].Text != "S/I" ? tblRutas.Rows[9].Cells[28].Text : "0"),
            Int32.Parse(tblRutas.Rows[9].Cells[31].Text != "S/I" ? tblRutas.Rows[9].Cells[31].Text : "0"),
            Int32.Parse(tblRutas.Rows[9].Cells[34].Text != "S/I" ? tblRutas.Rows[9].Cells[34].Text : "0"));
        dtResumenPorOzs.Rows.Add("Z9CITO", "Ruta15",
            Int32.Parse(tblRutas.Rows[9].Cells[37].Text != "S/I" ? tblRutas.Rows[9].Cells[37].Text : "0"),
            Int32.Parse(tblRutas.Rows[9].Cells[40].Text != "S/I" ? tblRutas.Rows[9].Cells[40].Text : "0"),
            Int32.Parse(tblRutas.Rows[9].Cells[43].Text != "S/I" ? tblRutas.Rows[9].Cells[43].Text : "0"));
        dtResumenPorOzs.Rows.Add("Z9CITO", "Ruta16",
            Int32.Parse(tblRutas.Rows[9].Cells[46].Text != "S/I" ? tblRutas.Rows[9].Cells[46].Text : "0"),
            Int32.Parse(tblRutas.Rows[9].Cells[49].Text != "S/I" ? tblRutas.Rows[9].Cells[49].Text : "0"),
            Int32.Parse(tblRutas.Rows[9].Cells[52].Text != "S/I" ? tblRutas.Rows[9].Cells[52].Text : "0"));
        // 12 oz
        dtResumenPorOzs.Rows.Add("12 oz", "Ruta03",
            Int32.Parse(tblRutas.Rows[4].Cells[1].Text != "S/I" ? tblRutas.Rows[4].Cells[1].Text : "0"),
            Int32.Parse(tblRutas.Rows[4].Cells[4].Text != "S/I" ? tblRutas.Rows[4].Cells[4].Text : "0"),
            Int32.Parse(tblRutas.Rows[4].Cells[7].Text != "S/I" ? tblRutas.Rows[4].Cells[7].Text : "0"));
        dtResumenPorOzs.Rows.Add("12 oz", "Ruta04",
            Int32.Parse(tblRutas.Rows[4].Cells[10].Text != "S/I" ? tblRutas.Rows[4].Cells[10].Text : "0"),
            Int32.Parse(tblRutas.Rows[4].Cells[13].Text != "S/I" ? tblRutas.Rows[4].Cells[13].Text : "0"),
            Int32.Parse(tblRutas.Rows[4].Cells[16].Text != "S/I" ? tblRutas.Rows[4].Cells[16].Text : "0"));
        dtResumenPorOzs.Rows.Add("12 oz", "Ruta05",
            Int32.Parse(tblRutas.Rows[4].Cells[19].Text != "S/I" ? tblRutas.Rows[4].Cells[19].Text : "0"),
            Int32.Parse(tblRutas.Rows[4].Cells[22].Text != "S/I" ? tblRutas.Rows[4].Cells[22].Text : "0"),
            Int32.Parse(tblRutas.Rows[4].Cells[25].Text != "S/I" ? tblRutas.Rows[4].Cells[25].Text : "0"));
        dtResumenPorOzs.Rows.Add("12 oz", "Ruta07",
            Int32.Parse(tblRutas.Rows[4].Cells[28].Text != "S/I" ? tblRutas.Rows[4].Cells[28].Text : "0"),
            Int32.Parse(tblRutas.Rows[4].Cells[31].Text != "S/I" ? tblRutas.Rows[4].Cells[31].Text : "0"),
            Int32.Parse(tblRutas.Rows[4].Cells[34].Text != "S/I" ? tblRutas.Rows[4].Cells[34].Text : "0"));
        dtResumenPorOzs.Rows.Add("12 oz", "Ruta15",
            Int32.Parse(tblRutas.Rows[4].Cells[37].Text != "S/I" ? tblRutas.Rows[4].Cells[37].Text : "0"),
            Int32.Parse(tblRutas.Rows[4].Cells[40].Text != "S/I" ? tblRutas.Rows[4].Cells[40].Text : "0"),
            Int32.Parse(tblRutas.Rows[4].Cells[43].Text != "S/I" ? tblRutas.Rows[4].Cells[43].Text : "0"));
        dtResumenPorOzs.Rows.Add("12 oz", "Ruta16",
            Int32.Parse(tblRutas.Rows[4].Cells[46].Text != "S/I" ? tblRutas.Rows[4].Cells[46].Text : "0"),
            Int32.Parse(tblRutas.Rows[4].Cells[49].Text != "S/I" ? tblRutas.Rows[4].Cells[49].Text : "0"),
            Int32.Parse(tblRutas.Rows[4].Cells[52].Text != "S/I" ? tblRutas.Rows[4].Cells[52].Text : "0"));
        // Z-127
        dtResumenPorOzs.Rows.Add("Z-127", "Ruta03",
            Int32.Parse(tblRutas.Rows[8].Cells[1].Text != "S/I" ? tblRutas.Rows[8].Cells[1].Text : "0"),
            Int32.Parse(tblRutas.Rows[8].Cells[4].Text != "S/I" ? tblRutas.Rows[8].Cells[4].Text : "0"),
            Int32.Parse(tblRutas.Rows[8].Cells[7].Text != "S/I" ? tblRutas.Rows[8].Cells[7].Text : "0"));
        dtResumenPorOzs.Rows.Add("Z-127", "Ruta04",
            Int32.Parse(tblRutas.Rows[8].Cells[10].Text != "S/I" ? tblRutas.Rows[8].Cells[10].Text : "0"),
            Int32.Parse(tblRutas.Rows[8].Cells[13].Text != "S/I" ? tblRutas.Rows[8].Cells[13].Text : "0"),
            Int32.Parse(tblRutas.Rows[8].Cells[16].Text != "S/I" ? tblRutas.Rows[8].Cells[16].Text : "0"));
        dtResumenPorOzs.Rows.Add("Z-127", "Ruta05",
            Int32.Parse(tblRutas.Rows[8].Cells[19].Text != "S/I" ? tblRutas.Rows[8].Cells[19].Text : "0"),
            Int32.Parse(tblRutas.Rows[8].Cells[22].Text != "S/I" ? tblRutas.Rows[8].Cells[22].Text : "0"),
            Int32.Parse(tblRutas.Rows[8].Cells[25].Text != "S/I" ? tblRutas.Rows[8].Cells[25].Text : "0"));
        dtResumenPorOzs.Rows.Add("Z-127", "Ruta07",
            Int32.Parse(tblRutas.Rows[8].Cells[28].Text != "S/I" ? tblRutas.Rows[8].Cells[28].Text : "0"),
            Int32.Parse(tblRutas.Rows[8].Cells[31].Text != "S/I" ? tblRutas.Rows[8].Cells[31].Text : "0"),
            Int32.Parse(tblRutas.Rows[8].Cells[34].Text != "S/I" ? tblRutas.Rows[8].Cells[34].Text : "0"));
        dtResumenPorOzs.Rows.Add("Z-127", "Ruta15",
            Int32.Parse(tblRutas.Rows[8].Cells[37].Text != "S/I" ? tblRutas.Rows[8].Cells[37].Text : "0"),
            Int32.Parse(tblRutas.Rows[8].Cells[40].Text != "S/I" ? tblRutas.Rows[8].Cells[40].Text : "0"),
            Int32.Parse(tblRutas.Rows[8].Cells[43].Text != "S/I" ? tblRutas.Rows[8].Cells[43].Text : "0"));
        dtResumenPorOzs.Rows.Add("Z-127", "Ruta16",
            Int32.Parse(tblRutas.Rows[8].Cells[46].Text != "S/I" ? tblRutas.Rows[8].Cells[46].Text : "0"),
            Int32.Parse(tblRutas.Rows[8].Cells[49].Text != "S/I" ? tblRutas.Rows[8].Cells[49].Text : "0"),
            Int32.Parse(tblRutas.Rows[8].Cells[52].Text != "S/I" ? tblRutas.Rows[8].Cells[52].Text : "0"));
        // 14 oz
        dtResumenPorOzs.Rows.Add("14 oz", "Ruta03",
            Int32.Parse(tblRutas.Rows[5].Cells[1].Text != "S/I" ? tblRutas.Rows[5].Cells[1].Text : "0"),
            Int32.Parse(tblRutas.Rows[5].Cells[4].Text != "S/I" ? tblRutas.Rows[5].Cells[4].Text : "0"),
            Int32.Parse(tblRutas.Rows[5].Cells[7].Text != "S/I" ? tblRutas.Rows[5].Cells[7].Text : "0"));
        dtResumenPorOzs.Rows.Add("14 oz", "Ruta04",
            Int32.Parse(tblRutas.Rows[5].Cells[10].Text != "S/I" ? tblRutas.Rows[5].Cells[10].Text : "0"),
            Int32.Parse(tblRutas.Rows[5].Cells[13].Text != "S/I" ? tblRutas.Rows[5].Cells[13].Text : "0"),
            Int32.Parse(tblRutas.Rows[5].Cells[16].Text != "S/I" ? tblRutas.Rows[5].Cells[16].Text : "0"));
        dtResumenPorOzs.Rows.Add("14 oz", "Ruta05",
            Int32.Parse(tblRutas.Rows[5].Cells[19].Text != "S/I" ? tblRutas.Rows[5].Cells[19].Text : "0"),
            Int32.Parse(tblRutas.Rows[5].Cells[22].Text != "S/I" ? tblRutas.Rows[5].Cells[22].Text : "0"),
            Int32.Parse(tblRutas.Rows[5].Cells[25].Text != "S/I" ? tblRutas.Rows[5].Cells[25].Text : "0"));
        dtResumenPorOzs.Rows.Add("14 oz", "Ruta07",
            Int32.Parse(tblRutas.Rows[5].Cells[28].Text != "S/I" ? tblRutas.Rows[5].Cells[28].Text : "0"),
            Int32.Parse(tblRutas.Rows[5].Cells[31].Text != "S/I" ? tblRutas.Rows[5].Cells[31].Text : "0"),
            Int32.Parse(tblRutas.Rows[5].Cells[34].Text != "S/I" ? tblRutas.Rows[5].Cells[34].Text : "0"));
        dtResumenPorOzs.Rows.Add("14 oz", "Ruta15",
            Int32.Parse(tblRutas.Rows[5].Cells[37].Text != "S/I" ? tblRutas.Rows[5].Cells[37].Text : "0"),
            Int32.Parse(tblRutas.Rows[5].Cells[40].Text != "S/I" ? tblRutas.Rows[5].Cells[40].Text : "0"),
            Int32.Parse(tblRutas.Rows[5].Cells[43].Text != "S/I" ? tblRutas.Rows[5].Cells[43].Text : "0"));
        dtResumenPorOzs.Rows.Add("14 oz", "Ruta16",
            Int32.Parse(tblRutas.Rows[5].Cells[46].Text != "S/I" ? tblRutas.Rows[5].Cells[46].Text : "0"),
            Int32.Parse(tblRutas.Rows[5].Cells[49].Text != "S/I" ? tblRutas.Rows[5].Cells[49].Text : "0"),
            Int32.Parse(tblRutas.Rows[5].Cells[52].Text != "S/I" ? tblRutas.Rows[5].Cells[52].Text : "0"));
        // 16 oz
        dtResumenPorOzs.Rows.Add("16 oz", "Ruta03",
            Int32.Parse(tblRutas.Rows[6].Cells[1].Text != "S/I" ? tblRutas.Rows[6].Cells[1].Text : "0"),
            Int32.Parse(tblRutas.Rows[6].Cells[4].Text != "S/I" ? tblRutas.Rows[6].Cells[4].Text : "0"),
            Int32.Parse(tblRutas.Rows[6].Cells[7].Text != "S/I" ? tblRutas.Rows[6].Cells[7].Text : "0"));
        dtResumenPorOzs.Rows.Add("16 oz", "Ruta04",
            Int32.Parse(tblRutas.Rows[6].Cells[10].Text != "S/I" ? tblRutas.Rows[6].Cells[10].Text : "0"),
            Int32.Parse(tblRutas.Rows[6].Cells[13].Text != "S/I" ? tblRutas.Rows[6].Cells[13].Text : "0"),
            Int32.Parse(tblRutas.Rows[6].Cells[16].Text != "S/I" ? tblRutas.Rows[6].Cells[16].Text : "0"));
        dtResumenPorOzs.Rows.Add("16 oz", "Ruta05",
            Int32.Parse(tblRutas.Rows[6].Cells[19].Text != "S/I" ? tblRutas.Rows[6].Cells[19].Text : "0"),
            Int32.Parse(tblRutas.Rows[6].Cells[22].Text != "S/I" ? tblRutas.Rows[6].Cells[22].Text : "0"),
            Int32.Parse(tblRutas.Rows[6].Cells[25].Text != "S/I" ? tblRutas.Rows[6].Cells[25].Text : "0"));
        dtResumenPorOzs.Rows.Add("16 oz", "Ruta07",
            Int32.Parse(tblRutas.Rows[6].Cells[28].Text != "S/I" ? tblRutas.Rows[6].Cells[28].Text : "0"),
            Int32.Parse(tblRutas.Rows[6].Cells[31].Text != "S/I" ? tblRutas.Rows[6].Cells[31].Text : "0"),
            Int32.Parse(tblRutas.Rows[6].Cells[34].Text != "S/I" ? tblRutas.Rows[6].Cells[34].Text : "0"));
        dtResumenPorOzs.Rows.Add("16 oz", "Ruta15",
            Int32.Parse(tblRutas.Rows[6].Cells[37].Text != "S/I" ? tblRutas.Rows[6].Cells[37].Text : "0"),
            Int32.Parse(tblRutas.Rows[6].Cells[40].Text != "S/I" ? tblRutas.Rows[6].Cells[40].Text : "0"),
            Int32.Parse(tblRutas.Rows[6].Cells[43].Text != "S/I" ? tblRutas.Rows[6].Cells[43].Text : "0"));
        dtResumenPorOzs.Rows.Add("16 oz", "Ruta16",
            Int32.Parse(tblRutas.Rows[6].Cells[46].Text != "S/I" ? tblRutas.Rows[6].Cells[46].Text : "0"),
            Int32.Parse(tblRutas.Rows[6].Cells[49].Text != "S/I" ? tblRutas.Rows[6].Cells[49].Text : "0"),
            Int32.Parse(tblRutas.Rows[6].Cells[52].Text != "S/I" ? tblRutas.Rows[6].Cells[52].Text : "0"));
        // 22 oz
        dtResumenPorOzs.Rows.Add("22 oz", "Ruta03",
            Int32.Parse(tblRutas.Rows[7].Cells[1].Text != "S/I" ? tblRutas.Rows[7].Cells[1].Text : "0"),
            Int32.Parse(tblRutas.Rows[7].Cells[4].Text != "S/I" ? tblRutas.Rows[7].Cells[4].Text : "0"),
            Int32.Parse(tblRutas.Rows[7].Cells[7].Text != "S/I" ? tblRutas.Rows[7].Cells[7].Text : "0"));
        dtResumenPorOzs.Rows.Add("22 oz", "Ruta04",
            Int32.Parse(tblRutas.Rows[7].Cells[10].Text != "S/I" ? tblRutas.Rows[7].Cells[10].Text : "0"),
            Int32.Parse(tblRutas.Rows[7].Cells[13].Text != "S/I" ? tblRutas.Rows[7].Cells[13].Text : "0"),
            Int32.Parse(tblRutas.Rows[7].Cells[16].Text != "S/I" ? tblRutas.Rows[7].Cells[16].Text : "0"));
        dtResumenPorOzs.Rows.Add("22 oz", "Ruta05",
            Int32.Parse(tblRutas.Rows[7].Cells[19].Text != "S/I" ? tblRutas.Rows[7].Cells[19].Text : "0"),
            Int32.Parse(tblRutas.Rows[7].Cells[22].Text != "S/I" ? tblRutas.Rows[7].Cells[22].Text : "0"),
            Int32.Parse(tblRutas.Rows[7].Cells[25].Text != "S/I" ? tblRutas.Rows[7].Cells[25].Text : "0"));
        dtResumenPorOzs.Rows.Add("22 oz", "Ruta07",
            Int32.Parse(tblRutas.Rows[7].Cells[28].Text != "S/I" ? tblRutas.Rows[7].Cells[28].Text : "0"),
            Int32.Parse(tblRutas.Rows[7].Cells[31].Text != "S/I" ? tblRutas.Rows[7].Cells[31].Text : "0"),
            Int32.Parse(tblRutas.Rows[7].Cells[34].Text != "S/I" ? tblRutas.Rows[7].Cells[34].Text : "0"));
        dtResumenPorOzs.Rows.Add("22 oz", "Ruta15",
            Int32.Parse(tblRutas.Rows[7].Cells[37].Text != "S/I" ? tblRutas.Rows[7].Cells[37].Text : "0"),
            Int32.Parse(tblRutas.Rows[7].Cells[40].Text != "S/I" ? tblRutas.Rows[7].Cells[40].Text : "0"),
            Int32.Parse(tblRutas.Rows[7].Cells[43].Text != "S/I" ? tblRutas.Rows[7].Cells[43].Text : "0"));
        dtResumenPorOzs.Rows.Add("22 oz", "Ruta16",
            Int32.Parse(tblRutas.Rows[7].Cells[46].Text != "S/I" ? tblRutas.Rows[7].Cells[46].Text : "0"),
            Int32.Parse(tblRutas.Rows[7].Cells[49].Text != "S/I" ? tblRutas.Rows[7].Cells[49].Text : "0"),
            Int32.Parse(tblRutas.Rows[7].Cells[52].Text != "S/I" ? tblRutas.Rows[7].Cells[52].Text : "0"));

        //// 10 oz
        //dtResumenPorOzs.Rows.Add("10 oz", "Ruta03",
        //    Int32.Parse(tblRutas.Rows[3].Cells[1].Text != "S/I" ? tblRutas.Rows[3].Cells[1].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[1].Text != "S/I" ? tblRutas.Rows[9].Cells[1].Text : "0"),
        //    Int32.Parse(tblRutas.Rows[3].Cells[4].Text != "S/I" ? tblRutas.Rows[3].Cells[4].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[4].Text != "S/I" ? tblRutas.Rows[9].Cells[4].Text : "0"),
        //    Int32.Parse(tblRutas.Rows[3].Cells[7].Text != "S/I" ? tblRutas.Rows[3].Cells[7].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[7].Text != "S/I" ? tblRutas.Rows[9].Cells[7].Text : "0"));
        //dtResumenPorOzs.Rows.Add("10 oz", "Ruta04",
        //    Int32.Parse(tblRutas.Rows[3].Cells[10].Text != "S/I" ? tblRutas.Rows[3].Cells[10].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[10].Text != "S/I" ? tblRutas.Rows[9].Cells[10].Text : "0"),
        //    Int32.Parse(tblRutas.Rows[3].Cells[13].Text != "S/I" ? tblRutas.Rows[3].Cells[13].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[13].Text != "S/I" ? tblRutas.Rows[9].Cells[13].Text : "0"),
        //    Int32.Parse(tblRutas.Rows[3].Cells[16].Text != "S/I" ? tblRutas.Rows[3].Cells[16].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[16].Text != "S/I" ? tblRutas.Rows[9].Cells[16].Text : "0"));
        //dtResumenPorOzs.Rows.Add("10 oz", "Ruta05",
        //    Int32.Parse(tblRutas.Rows[3].Cells[19].Text != "S/I" ? tblRutas.Rows[3].Cells[19].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[19].Text != "S/I" ? tblRutas.Rows[9].Cells[19].Text : "0"),
        //    Int32.Parse(tblRutas.Rows[3].Cells[22].Text != "S/I" ? tblRutas.Rows[3].Cells[22].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[22].Text != "S/I" ? tblRutas.Rows[9].Cells[22].Text : "0"),
        //    Int32.Parse(tblRutas.Rows[3].Cells[25].Text != "S/I" ? tblRutas.Rows[3].Cells[25].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[25].Text != "S/I" ? tblRutas.Rows[9].Cells[25].Text : "0"));
        //dtResumenPorOzs.Rows.Add("10 oz", "Ruta07",
        //    Int32.Parse(tblRutas.Rows[3].Cells[28].Text != "S/I" ? tblRutas.Rows[3].Cells[28].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[28].Text != "S/I" ? tblRutas.Rows[9].Cells[28].Text : "0"),
        //    Int32.Parse(tblRutas.Rows[3].Cells[31].Text != "S/I" ? tblRutas.Rows[3].Cells[31].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[31].Text != "S/I" ? tblRutas.Rows[9].Cells[31].Text : "0"),
        //    Int32.Parse(tblRutas.Rows[3].Cells[34].Text != "S/I" ? tblRutas.Rows[3].Cells[34].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[34].Text != "S/I" ? tblRutas.Rows[9].Cells[34].Text : "0"));
        //dtResumenPorOzs.Rows.Add("10 oz", "Ruta15",
        //    Int32.Parse(tblRutas.Rows[3].Cells[37].Text != "S/I" ? tblRutas.Rows[3].Cells[37].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[37].Text != "S/I" ? tblRutas.Rows[9].Cells[37].Text : "0"),
        //    Int32.Parse(tblRutas.Rows[3].Cells[40].Text != "S/I" ? tblRutas.Rows[3].Cells[40].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[40].Text != "S/I" ? tblRutas.Rows[9].Cells[40].Text : "0"),
        //    Int32.Parse(tblRutas.Rows[3].Cells[43].Text != "S/I" ? tblRutas.Rows[3].Cells[43].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[43].Text != "S/I" ? tblRutas.Rows[9].Cells[43].Text : "0"));
        //dtResumenPorOzs.Rows.Add("10 oz", "Ruta16",
        //    Int32.Parse(tblRutas.Rows[3].Cells[46].Text != "S/I" ? tblRutas.Rows[3].Cells[46].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[46].Text != "S/I" ? tblRutas.Rows[9].Cells[46].Text : "0"),
        //    Int32.Parse(tblRutas.Rows[3].Cells[49].Text != "S/I" ? tblRutas.Rows[3].Cells[49].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[49].Text != "S/I" ? tblRutas.Rows[9].Cells[49].Text : "0"),
        //    Int32.Parse(tblRutas.Rows[3].Cells[52].Text != "S/I" ? tblRutas.Rows[3].Cells[52].Text : "0") + Int32.Parse(tblRutas.Rows[9].Cells[52].Text != "S/I" ? tblRutas.Rows[9].Cells[52].Text : "0"));
        //// 12 oz
        //dtResumenPorOzs.Rows.Add("12 oz", "Ruta03",
        //    Int32.Parse(tblRutas.Rows[4].Cells[1].Text) + Int32.Parse(tblRutas.Rows[8].Cells[1].Text),
        //    Int32.Parse(tblRutas.Rows[4].Cells[4].Text) + Int32.Parse(tblRutas.Rows[8].Cells[4].Text),
        //    Int32.Parse(tblRutas.Rows[4].Cells[7].Text) + Int32.Parse(tblRutas.Rows[8].Cells[7].Text));
        //dtResumenPorOzs.Rows.Add("12 oz", "Ruta04",
        //    Int32.Parse(tblRutas.Rows[4].Cells[10].Text) + Int32.Parse(tblRutas.Rows[8].Cells[10].Text),
        //    Int32.Parse(tblRutas.Rows[4].Cells[13].Text) + Int32.Parse(tblRutas.Rows[8].Cells[13].Text),
        //    Int32.Parse(tblRutas.Rows[4].Cells[16].Text) + Int32.Parse(tblRutas.Rows[8].Cells[16].Text));
        //dtResumenPorOzs.Rows.Add("12 oz", "Ruta05",
        //    Int32.Parse(tblRutas.Rows[4].Cells[19].Text) + Int32.Parse(tblRutas.Rows[8].Cells[19].Text),
        //    Int32.Parse(tblRutas.Rows[4].Cells[22].Text) + Int32.Parse(tblRutas.Rows[8].Cells[22].Text),
        //    Int32.Parse(tblRutas.Rows[4].Cells[25].Text) + Int32.Parse(tblRutas.Rows[8].Cells[25].Text));
        //dtResumenPorOzs.Rows.Add("12 oz", "Ruta07",
        //    Int32.Parse(tblRutas.Rows[4].Cells[28].Text) + Int32.Parse(tblRutas.Rows[8].Cells[28].Text),
        //    Int32.Parse(tblRutas.Rows[4].Cells[31].Text) + Int32.Parse(tblRutas.Rows[8].Cells[31].Text),
        //    Int32.Parse(tblRutas.Rows[4].Cells[34].Text) + Int32.Parse(tblRutas.Rows[8].Cells[34].Text));
        //dtResumenPorOzs.Rows.Add("12 oz", "Ruta15",
        //    Int32.Parse(tblRutas.Rows[4].Cells[37].Text) + Int32.Parse(tblRutas.Rows[8].Cells[37].Text),
        //    Int32.Parse(tblRutas.Rows[4].Cells[40].Text) + Int32.Parse(tblRutas.Rows[8].Cells[40].Text),
        //    Int32.Parse(tblRutas.Rows[4].Cells[43].Text) + Int32.Parse(tblRutas.Rows[8].Cells[43].Text));
        //dtResumenPorOzs.Rows.Add("12 oz", "Ruta16",
        //    Int32.Parse(tblRutas.Rows[4].Cells[46].Text) + Int32.Parse(tblRutas.Rows[8].Cells[46].Text),
        //    Int32.Parse(tblRutas.Rows[4].Cells[49].Text) + Int32.Parse(tblRutas.Rows[8].Cells[49].Text),
        //    Int32.Parse(tblRutas.Rows[4].Cells[52].Text) + Int32.Parse(tblRutas.Rows[8].Cells[52].Text));
        //// 14 oz
        //dtResumenPorOzs.Rows.Add("14 oz", "Ruta03",
        //    Int32.Parse(tblRutas.Rows[5].Cells[1].Text),
        //    Int32.Parse(tblRutas.Rows[5].Cells[4].Text),
        //    Int32.Parse(tblRutas.Rows[5].Cells[7].Text));
        //dtResumenPorOzs.Rows.Add("14 oz", "Ruta04",
        //    Int32.Parse(tblRutas.Rows[5].Cells[10].Text),
        //    Int32.Parse(tblRutas.Rows[5].Cells[13].Text),
        //    Int32.Parse(tblRutas.Rows[5].Cells[16].Text));
        //dtResumenPorOzs.Rows.Add("14 oz", "Ruta05",
        //    Int32.Parse(tblRutas.Rows[5].Cells[19].Text),
        //    Int32.Parse(tblRutas.Rows[5].Cells[22].Text),
        //    Int32.Parse(tblRutas.Rows[5].Cells[25].Text));
        //dtResumenPorOzs.Rows.Add("14 oz", "Ruta07",
        //    Int32.Parse(tblRutas.Rows[5].Cells[28].Text),
        //    Int32.Parse(tblRutas.Rows[5].Cells[31].Text),
        //    Int32.Parse(tblRutas.Rows[5].Cells[34].Text));
        //dtResumenPorOzs.Rows.Add("14 oz", "Ruta15",
        //    Int32.Parse(tblRutas.Rows[5].Cells[37].Text),
        //    Int32.Parse(tblRutas.Rows[5].Cells[40].Text),
        //    Int32.Parse(tblRutas.Rows[5].Cells[43].Text));
        //dtResumenPorOzs.Rows.Add("14 oz", "Ruta16",
        //    Int32.Parse(tblRutas.Rows[5].Cells[46].Text),
        //    Int32.Parse(tblRutas.Rows[5].Cells[49].Text),
        //    Int32.Parse(tblRutas.Rows[5].Cells[52].Text));
        //// 16 oz
        //dtResumenPorOzs.Rows.Add("16 oz", "Ruta03",
        //    Int32.Parse(tblRutas.Rows[6].Cells[1].Text),
        //    Int32.Parse(tblRutas.Rows[6].Cells[4].Text),
        //    Int32.Parse(tblRutas.Rows[6].Cells[7].Text));
        //dtResumenPorOzs.Rows.Add("16 oz", "Ruta04",
        //    Int32.Parse(tblRutas.Rows[6].Cells[10].Text),
        //    Int32.Parse(tblRutas.Rows[6].Cells[13].Text),
        //    Int32.Parse(tblRutas.Rows[6].Cells[16].Text));
        //dtResumenPorOzs.Rows.Add("16 oz", "Ruta05",
        //    Int32.Parse(tblRutas.Rows[6].Cells[19].Text),
        //    Int32.Parse(tblRutas.Rows[6].Cells[22].Text),
        //    Int32.Parse(tblRutas.Rows[6].Cells[25].Text));
        //dtResumenPorOzs.Rows.Add("16 oz", "Ruta07",
        //    Int32.Parse(tblRutas.Rows[6].Cells[28].Text),
        //    Int32.Parse(tblRutas.Rows[6].Cells[31].Text),
        //    Int32.Parse(tblRutas.Rows[6].Cells[34].Text));
        //dtResumenPorOzs.Rows.Add("16 oz", "Ruta15",
        //    Int32.Parse(tblRutas.Rows[6].Cells[37].Text),
        //    Int32.Parse(tblRutas.Rows[6].Cells[40].Text),
        //    Int32.Parse(tblRutas.Rows[6].Cells[43].Text));
        //dtResumenPorOzs.Rows.Add("16 oz", "Ruta16",
        //    Int32.Parse(tblRutas.Rows[6].Cells[46].Text),
        //    Int32.Parse(tblRutas.Rows[6].Cells[49].Text),
        //    Int32.Parse(tblRutas.Rows[6].Cells[52].Text));
        //// 22 oz
        //dtResumenPorOzs.Rows.Add("22 oz", "Ruta03",
        //    Int32.Parse(tblRutas.Rows[7].Cells[1].Text),
        //    Int32.Parse(tblRutas.Rows[7].Cells[4].Text),
        //    Int32.Parse(tblRutas.Rows[7].Cells[7].Text));
        //dtResumenPorOzs.Rows.Add("22 oz", "Ruta04",
        //    Int32.Parse(tblRutas.Rows[7].Cells[10].Text),
        //    Int32.Parse(tblRutas.Rows[7].Cells[13].Text),
        //    Int32.Parse(tblRutas.Rows[7].Cells[16].Text));
        //dtResumenPorOzs.Rows.Add("22 oz", "Ruta05",
        //    Int32.Parse(tblRutas.Rows[7].Cells[19].Text),
        //    Int32.Parse(tblRutas.Rows[7].Cells[22].Text),
        //    Int32.Parse(tblRutas.Rows[7].Cells[25].Text));
        //dtResumenPorOzs.Rows.Add("22 oz", "Ruta07",
        //    Int32.Parse(tblRutas.Rows[7].Cells[28].Text),
        //    Int32.Parse(tblRutas.Rows[7].Cells[31].Text),
        //    Int32.Parse(tblRutas.Rows[7].Cells[34].Text));
        //dtResumenPorOzs.Rows.Add("22 oz", "Ruta15",
        //    Int32.Parse(tblRutas.Rows[7].Cells[37].Text),
        //    Int32.Parse(tblRutas.Rows[7].Cells[40].Text),
        //    Int32.Parse(tblRutas.Rows[7].Cells[43].Text));
        //dtResumenPorOzs.Rows.Add("22 oz", "Ruta16",
        //    Int32.Parse(tblRutas.Rows[7].Cells[46].Text),
        //    Int32.Parse(tblRutas.Rows[7].Cells[49].Text),
        //    Int32.Parse(tblRutas.Rows[7].Cells[52].Text));


        grvResumenPorOzs.DataSource = dtResumenPorOzs;
        grvResumenPorOzs.DataBind();
    }

    protected void btnGenerarGraficas_Click(object sender, EventArgs e)
    {
        for (int ruta = 1; ruta <= 16; ruta++)
        {
            if (ruta < 3)
                ruta = 3;
            else if (ruta > 7 && ruta < 15)
                ruta = 15;            
        }


    }

    enum Columna
    {
        Cuota = 1,
        Resultado = 2,
        Cumplimiento = 3,
        
    }

    protected void btnGenerarResumenTrimestralPorOzs_Click(object sender, EventArgs e)
    {

    }
}