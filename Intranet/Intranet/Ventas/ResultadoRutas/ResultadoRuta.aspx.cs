using Datos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Ventas_ResultadoRutas_ResultadoRuta : System.Web.UI.Page
{
    //private MySqlConnection ventorCon = new MySqlConnection("Server=172.16.5.243;Database=ventoradm001;Uid=ESTACIONES;Pwd=123;");
    //private MySqlConnection zuplaCon = new MySqlConnection("Server=172.16.5.243;Database=zupla;Uid=ESTACIONES;Pwd=123;");
    //private DataSet dsVentor = new DataSet();
    private Conexion conVentor = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Resultado de ruta" });
        //if (User.Identity.IsAuthenticated)
        //{
        //    ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
        //    ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
        //}
        //else
        //{
        //    //((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = "";
        //    //((LinkButton)this.Master.FindControl("btnSesion")).Text = "";
        //}

        DateTime hoy = DateTime.Now;

        if (!Page.IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;
        }

        string idRuta = HttpContext.Current.User.Identity.Name.Substring(4);
        string strSQLCuotas = "";
        string strSQLActivacionPorProducto = "";
        DataTable dtProductos = conVentor.ObtenerProductos();
        DataTable dtCuotas = new DataTable();
        DataTable dtActivacionPorProducto = new DataTable();
        if (HttpContext.Current.User.Identity.Name == "supe02")
        {
            if (!Page.IsPostBack)
            {
                drpRutas.Items.Add(new ListItem("Ruta03", "Ruta03"));
                drpRutas.Items.Add(new ListItem("Ruta04", "Ruta04"));
                drpRutas.Items.Add(new ListItem("Ruta05", "Ruta05"));
                //drpRutas.Items.Add(new ListItem("Ruta06", "Ruta06"));
                drpRutas.Items.Add(new ListItem("Ruta07", "Ruta07"));
                drpRutas.Items.Add(new ListItem("Ruta09", "Ruta09"));
                drpRutas.Items.Add(new ListItem("Ruta15", "Ruta15"));
                drpRutas.Items.Add(new ListItem("Ruta16", "Ruta16"));
                drpRutas.Items.Add(new ListItem("Ruta17", "Ruta17"));
                drpRutas.Items.Add(new ListItem("Total supervisor", "Total"));
                drpRutas.SelectedIndex = 0;
            }

            if (drpRutas.SelectedValue == "Total")
            {
                foreach (ListItem item in drpRutas.Items)
                {
                    if (item.Value != "Total")
                    {
                        DataTable dt1 = conVentor.ObtenerCuotasPorRutaPorMes(item.Value.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
                        DataTable dt2 = conVentor.ObtenerActivacionPorRutaPorMes(item.Value.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
                        foreach (DataColumn _columna in dt1.Columns)
                        {
                            var x = dtCuotas.Columns.IndexOf(_columna.ColumnName);
                            if (x < 0)
                                dtCuotas.Columns.Add(_columna.ColumnName);
                        }
                        foreach (DataColumn _columna in dt2.Columns)
                        {
                            var x = dtActivacionPorProducto.Columns.IndexOf(_columna.ColumnName);
                            if (x < 0)
                                dtActivacionPorProducto.Columns.Add(_columna.ColumnName);
                        }

                        for (int i = dt1.Rows.Count - 1; i >= 0; i--)
                        {
                            DataRow dr1 = dt1.Rows[i];
                            dtCuotas.ImportRow(dr1);
                        }
                        for (int i = dt2.Rows.Count - 1; i >= 0; i--)
                        {
                            DataRow dr2 = dt2.Rows[i];
                            dtActivacionPorProducto.ImportRow(dr2);
                        }
                    }
                }
            }
            else
            {
                dtCuotas = conVentor.ObtenerCuotasPorRutaPorMes(drpRutas.SelectedValue.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
                dtActivacionPorProducto = conVentor.ObtenerActivacionPorRutaPorMes(drpRutas.SelectedValue.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
            }
        }
        else
        {
            dtCuotas = conVentor.ObtenerCuotasPorRutaPorMes(idRuta, txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
            //strSQLCuotas = "select * from cuotas " +
            //                                             "where codiRuta = '" + idRuta + "' and " +
            //                                                   "year(mes) = " + txtAno.Text + " and " +
            //                                                   "month(mes) = " + (drpMes.SelectedIndex + 1);
            dtActivacionPorProducto = conVentor.ObtenerActivacionPorRutaPorMes(idRuta, txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
            //strSQLActivacionPorProducto = "SELECT codiProd, COUNT(codiClie) FROM (SELECT codiProd, codiClie, SUM(CASE WHEN tipodocu = 'DV' THEN (-1) ELSE 1 END) AS Valor FROM tfachisb " +
            //                                       "WHERE YEAR(fecha) = '" + txtAno.Text + "' AND " +
            //                                             "MONTH(fecha) = '" + (drpMes.SelectedIndex + 1) + "' AND " +
            //                                             "codiRuta = '" + idRuta + "' " +
            //                                       "GROUP BY codiProd, codiClie HAVING Valor > 0) AS Activacion " +
            //"GROUP BY codiProd";

            drpRutas.Visible = false;
        }

        //dsVentor.Tables.Add("Productos");
        //dsVentor.Tables.Add("Cuotas");
        //dsVentor.Tables.Add("Activacion");

        //MySqlDataAdapter daProductos = new MySqlDataAdapter("select codiProd, descProd, '0' as cuotaProducto, '0' as cuotaActivacion, codisubg from tinva where not codiprod in ('0T-123', 'DESECH', 'T-16 B')", ventorCon);
        //daProductos.Fill(dsVentor.Tables["Productos"]);
        //MySqlDataAdapter daCuotas = new MySqlDataAdapter(strSQLCuotas, zuplaCon);
        //MySqlDataAdapter daActivacionPorProducto = new MySqlDataAdapter(strSQLActivacionPorProducto, ventorCon);

        DataTable tblVentas = new DataTable();
        if (HttpContext.Current.User.Identity.Name == "supe02")
        {
            if (drpRutas.SelectedValue == "Total")
            {
                foreach (ListItem item in drpRutas.Items)
	            {
                    if (item.Value != "Total")
                    {
                        DataTable dt = conVentor.ObtenerVentasPorRutaPorMes(item.Value.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
                        foreach (DataColumn _columna in dt.Columns)
                        {
                            var x = tblVentas.Columns.IndexOf(_columna.ColumnName);
                            if (x < 0)
                                tblVentas.Columns.Add(_columna.ColumnName);
                        }

                        for (int i = dt.Rows.Count - 1; i >= 0; i--)
                        {
                            DataRow dr = dt.Rows[i];
                            tblVentas.ImportRow(dr);
                        }
                    }
	            }
            }
            else
                tblVentas = conVentor.ObtenerVentasPorRutaPorMes(drpRutas.SelectedValue.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
        }
        else
        {
            tblVentas = conVentor.ObtenerVentasPorRutaPorMes(idRuta, txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
        }

        //dsVentor.Tables["Cuotas"].Clear();
        //dsVentor.Tables["Activacion"].Clear();

        //daCuotas.Fill(dsVentor.Tables["Cuotas"]);
        //daActivacionPorProducto.Fill(dsVentor.Tables["Activacion"]);

        //DataView dvCuotasPorProducto = new DataView(dsVentor.Tables["Cuotas"]);
        DataView dvCuotasPorProducto = new DataView(dtCuotas);
        DataView dvVentasPorProducto = new DataView(tblVentas);
        //DataView dvActivacionPorProducto = new DataView(dsVentor.Tables["Activacion"]);
        DataView dvActivacionPorProducto = new DataView(dtActivacionPorProducto);

        //foreach (DataRow producto in dsVentor.Tables["Productos"].Rows)
        foreach (DataRow producto in dtProductos.Rows)
        {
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
                                            new TableCell { HorizontalAlign = System.Web.UI.WebControls.HorizontalAlign.Center, BorderStyle = System.Web.UI.WebControls.BorderStyle.Groove, BorderWidth = new Unit(1) }
                                        });
            tblRuta.Rows.Add(row);
        }

        int sumaCuotaVolumen = 0;
        int sumaResultadoVolumen = 0;
        int sumaFaltanteVolumen = 0;
        int sumaCuotaActivacion = 0;
        int sumaResultadoActivacion = 0;
        int sumaFaltanteActivacion = 0;

        foreach (TableRow fila in tblRuta.Rows)
        {
            if (drpRutas.SelectedValue == "Total")
            {
                if (fila.Cells[0].Text != "" && fila.Cells[0].Text != "Código")
                {
                    int _totalCuotaVolumenProducto = 0;
                    int _totalResultadoVolumenProducto = 0;
                    int _totalCuotaActivacionProducto = 0;
                    int _totalResultadoActivacionProducto = 0;

                    dvCuotasPorProducto.RowFilter = "codiprod = '" + fila.Cells[0].Text + "'";
                    dvVentasPorProducto.RowFilter = "prod = '" + fila.Cells[0].Text + "'";
                    dvActivacionPorProducto.RowFilter = "codiprod = '" + fila.Cells[0].Text + "'";

                    foreach (DataRowView item in dvCuotasPorProducto)
                    {
                        _totalCuotaVolumenProducto += dvCuotasPorProducto.Count > 0 && item[3].ToString() != "" ? int.Parse(item[3].ToString()) : 0;
                        _totalCuotaActivacionProducto += dvCuotasPorProducto.Count > 0 && item[4].ToString() != "" ? int.Parse(item[4].ToString()) : 0;

                        sumaCuotaVolumen += dvCuotasPorProducto.Count > 0 && item[3].ToString() != "" ? int.Parse(item[3].ToString()) : 0;
                        sumaCuotaActivacion += dvCuotasPorProducto.Count > 0 && item[4].ToString() != "" ? int.Parse(item[4].ToString()) : 0;
                    }

                    foreach (DataRowView item in dvVentasPorProducto)
                    {
                        _totalResultadoVolumenProducto += dvVentasPorProducto.Count > 0 && item[5].ToString() != "" ? int.Parse(item[5].ToString()) : 0;

                        sumaResultadoVolumen += dvVentasPorProducto.Count > 0 && item[5].ToString() != "" ? int.Parse(item[5].ToString()) : 0;
                    }

                    foreach (DataRowView item in dvActivacionPorProducto)
                    {
                        _totalResultadoActivacionProducto += dvActivacionPorProducto.Count > 0 && item[1].ToString() != "" ? int.Parse(item[1].ToString()) : 0;

                        sumaResultadoActivacion += dvActivacionPorProducto.Count > 0 && item[1].ToString() != "" ? int.Parse(item[1].ToString()) : 0;
                    }

                    // contenido de la celda
                    fila.Cells[2].Text = string.Format("{0:n0}", _totalCuotaVolumenProducto);
                    fila.Cells[3].Text = string.Format("{0:n0}", _totalResultadoVolumenProducto);
                    fila.Cells[4].Text = string.Format("{0:n0}", _totalCuotaVolumenProducto - _totalResultadoVolumenProducto);
                    fila.Cells[5].Text = fila.Cells[3].Text != "S/I" && fila.Cells[2].Text != "S/I" && fila.Cells[2].Text != "0" ? (Math.Round(Double.Parse(fila.Cells[3].Text) / Double.Parse(fila.Cells[2].Text), 2) * 100).ToString("F1") + "%" : "S/I";
                    fila.Cells[6].Text = string.Format("{0:n0}", _totalCuotaActivacionProducto);
                    fila.Cells[7].Text = string.Format("{0:n0}", _totalResultadoActivacionProducto);
                    fila.Cells[8].Text = string.Format("{0:n0}", _totalCuotaActivacionProducto - _totalResultadoActivacionProducto);
                    fila.Cells[9].Text = fila.Cells[7].Text != "S/I" && fila.Cells[6].Text != "S/I" && fila.Cells[6].Text != "0" ? (Math.Round(Double.Parse(fila.Cells[7].Text) / Double.Parse(fila.Cells[6].Text), 2) * 100).ToString("F1") + "%" : "S/I";
                }
            }
            else
            {
                if (fila.Cells[0].Text != "" && fila.Cells[0].Text != "Código")
                {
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
                    fila.Cells[6].Text = cuotaActivacion;
                    fila.Cells[7].Text = resultadoActivacion;
                    fila.Cells[8].Text = faltanteActivacion;
                    fila.Cells[9].Text = resultadoActivacion != "S/I" && cuotaActivacion != "S/I" && cuotaActivacion != "0" ? (Math.Round(Double.Parse(fila.Cells[7].Text) / Double.Parse(fila.Cells[6].Text), 2) * 100).ToString("F1") + "%" : "S/I";

                    // formato de la celda
                    if (fila.Cells[5].Text != "S/I" && Double.Parse(fila.Cells[5].Text.Replace("%", "")) >= 100)
                        fila.Cells[5].BackColor = System.Drawing.Color.FromArgb(0, 176, 80);
                    else if (fila.Cells[5].Text != "S/I" && Double.Parse(fila.Cells[5].Text.Replace("%", "")) >= 70 && Double.Parse(fila.Cells[5].Text.Replace("%", "")) < 100)
                        fila.Cells[5].BackColor = System.Drawing.Color.FromArgb(255, 255, 0);
                    else if (fila.Cells[5].Text != "S/I" && Double.Parse(fila.Cells[5].Text.Replace("%", "")) < 70)
                        fila.Cells[5].BackColor = System.Drawing.Color.FromArgb(255, 0, 0);
                    else
                        fila.Cells[5].BackColor = System.Drawing.Color.Empty;
                    if (fila.Cells[9].Text != "S/I" && Double.Parse(fila.Cells[9].Text.Replace("%", "")) >= 100)
                        fila.Cells[9].BackColor = System.Drawing.Color.FromArgb(0, 176, 80);
                    else if (fila.Cells[9].Text != "S/I" && Double.Parse(fila.Cells[9].Text.Replace("%", "")) >= 70 && Double.Parse(fila.Cells[9].Text.Replace("%", "")) < 100)
                        fila.Cells[9].BackColor = System.Drawing.Color.FromArgb(255, 255, 0);
                    else if (fila.Cells[9].Text != "S/I" && Double.Parse(fila.Cells[9].Text.Replace("%", "")) < 70)
                        fila.Cells[9].BackColor = System.Drawing.Color.FromArgb(255, 0, 0);
                    else
                        fila.Cells[9].BackColor = System.Drawing.Color.Empty;

                    sumaCuotaVolumen = cuotaVolumen != "S/I" ? Int32.Parse(cuotaVolumen) + sumaCuotaVolumen : sumaCuotaVolumen;
                    sumaResultadoVolumen = resultadoVolumen != "S/I" ? Int32.Parse(resultadoVolumen) + sumaResultadoVolumen : sumaResultadoVolumen;
                    sumaFaltanteVolumen = faltanteVolumen != "S/I" ? Int32.Parse(faltanteVolumen) + sumaFaltanteVolumen : sumaFaltanteVolumen;
                    sumaCuotaActivacion = cuotaActivacion != "S/I" ? Int32.Parse(cuotaActivacion) + sumaCuotaActivacion : sumaCuotaActivacion;
                    sumaResultadoActivacion = resultadoActivacion != "S/I" ? Int32.Parse(resultadoActivacion) + sumaResultadoActivacion : sumaResultadoActivacion;
                    sumaFaltanteActivacion = faltanteActivacion != "S/I" ? Int32.Parse(faltanteActivacion) + sumaFaltanteActivacion : sumaFaltanteActivacion;
                }

                // Totales
                tblRuta.Rows[1].Cells[2].Text = sumaCuotaVolumen > 0 ? sumaCuotaVolumen.ToString() : ".";
                tblRuta.Rows[1].Cells[3].Text = sumaResultadoVolumen > 0 ? sumaResultadoVolumen.ToString() : ".";
                tblRuta.Rows[1].Cells[4].Text = sumaFaltanteVolumen > 0 ? (sumaCuotaVolumen - sumaResultadoVolumen).ToString() : ".";
                tblRuta.Rows[1].Cells[5].Text = sumaCuotaVolumen > 0 || sumaResultadoVolumen > 0 ? Math.Round(Double.Parse(sumaResultadoVolumen.ToString()) / Double.Parse(sumaCuotaVolumen.ToString()) * 100, 2).ToString() + "%" : ".";
                tblRuta.Rows[1].Cells[6].Text = sumaCuotaActivacion > 0 ? sumaCuotaActivacion.ToString() : ".";
                tblRuta.Rows[1].Cells[7].Text = sumaResultadoActivacion > 0 ? sumaResultadoActivacion.ToString() : ".";
                tblRuta.Rows[1].Cells[8].Text = sumaFaltanteActivacion > 0 ? sumaFaltanteActivacion.ToString() : ".";
                tblRuta.Rows[1].Cells[9].Text = sumaCuotaActivacion > 0 || sumaResultadoActivacion > 0 ? Math.Round(Double.Parse(sumaResultadoActivacion.ToString()) / Double.Parse(sumaCuotaActivacion.ToString()) * 100, 2).ToString() + "%" : ".";
            }
        }

        // Totales
        tblRuta.Rows[1].Cells[2].Text = sumaCuotaVolumen > 0 ? sumaCuotaVolumen.ToString() : ".";
        tblRuta.Rows[1].Cells[3].Text = sumaResultadoVolumen > 0 ? sumaResultadoVolumen.ToString() : ".";
        tblRuta.Rows[1].Cells[4].Text = sumaCuotaVolumen > 0 ? (sumaCuotaVolumen - sumaResultadoVolumen).ToString() : ".";
        tblRuta.Rows[1].Cells[5].Text = sumaCuotaVolumen > 0 || sumaResultadoVolumen > 0 ? Math.Round(Double.Parse(sumaResultadoVolumen.ToString()) / Double.Parse(sumaCuotaVolumen.ToString()) * 100, 2).ToString() + "%" : ".";
        tblRuta.Rows[1].Cells[6].Text = sumaCuotaActivacion > 0 ? sumaCuotaActivacion.ToString() : ".";
        tblRuta.Rows[1].Cells[7].Text = sumaResultadoActivacion > 0 ? sumaResultadoActivacion.ToString() : ".";
        tblRuta.Rows[1].Cells[8].Text = sumaCuotaActivacion > 0 ? (sumaCuotaActivacion - sumaResultadoActivacion).ToString() : ".";
        tblRuta.Rows[1].Cells[9].Text = sumaCuotaActivacion > 0 || sumaResultadoActivacion > 0 ? Math.Round(Double.Parse(sumaResultadoActivacion.ToString()) / Double.Parse(sumaCuotaActivacion.ToString()) * 100, 2).ToString() + "%" : ".";

        #region Supe02
        if (HttpContext.Current.User.Identity.Name == "supe02")
        {
            Table tblSupe02 = new Table { CellPadding = 0, CellSpacing = 0, HorizontalAlign = HorizontalAlign.Center };
            tblSupe02.Font.Size = new FontUnit(10);
            TableRow trCabecera = new TableRow { BackColor = Color.FromName("#00b0f0") };
            trCabecera.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = "Ruta", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Cuota", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Facturado", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Faltante", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
            });
            tblSupe02.Rows.Add(trCabecera);

            int _totalResultadoParaRuta = 0;
            int _totalCuotaParaRuta = 0;
            for (int i = 0; i < drpRutas.Items.Count; i++)
            {
                if (drpRutas.Items[i].Value == "Total")
                    continue;

                int _sumaResultadoParaRuta = 0;
                int _sumaCuotaParaRuta = 0;
                DataTable temp = conVentor.ObtenerVentasPorRutaPorMes(drpRutas.Items[i].Value.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
                foreach (DataRow _linea in conVentor.ObtenerVentasPorRutaPorMes(drpRutas.Items[i].Value.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString()).Rows)
                {
                    _sumaResultadoParaRuta += int.Parse(_linea[5].ToString());
                    _totalResultadoParaRuta += int.Parse(_linea[5].ToString());
                }

                temp = conVentor.ObtenerCuotasPorRutaPorMes(drpRutas.SelectedValue.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString());
                foreach (DataRow _liena in conVentor.ObtenerCuotasPorRutaPorMes(drpRutas.Items[i].Value.Substring(4), txtAno.Text, (drpMes.SelectedIndex + 1).ToString()).Rows)
                {
                    _sumaCuotaParaRuta += int.Parse(_liena[3].ToString());
                    _totalCuotaParaRuta += int.Parse(_liena[3].ToString());
                }


                TableRow trRuta = new TableRow { };
                trRuta.Cells.AddRange(new TableCell[]
                    {
                        new TableCell { Text = drpRutas.Items[i].Value.Substring(4), HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                        new TableCell { Text = _sumaCuotaParaRuta.ToString(), HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                        new TableCell { Text = _sumaResultadoParaRuta.ToString(), HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                        new TableCell { Text = (_sumaCuotaParaRuta - _sumaResultadoParaRuta).ToString(), HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) }
                    });

                tblSupe02.Rows.Add(trRuta);
            }
            TableRow trTotal = new TableRow { BackColor = Color.FromName("#00b0f0") };
            trTotal.Cells.AddRange(new TableCell[]
                    {
                        new TableCell { Text = "Total", HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                        new TableCell { Text = _totalCuotaParaRuta.ToString(), HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                        new TableCell { Text = _totalResultadoParaRuta.ToString(), HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                        new TableCell { Text = (_totalCuotaParaRuta - _totalResultadoParaRuta).ToString(), HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) }
                    });
            tblSupe02.Rows.Add(trTotal);

            Form.Controls.Add(new Literal { Text = "<br />" });
            Form.Controls.Add(tblSupe02);
        }
        #endregion
    }
}