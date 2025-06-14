using Excel = Microsoft.Office.Interop.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Dominio.General;
using Datos.General;
using Dominio.Produccion;
using Datos.Produccion;
using System.Drawing;
using System.Diagnostics;
using Transversal.Enums;
using Datos;

public partial class Operaciones_Poliestireno_Reportes_DiarioIndicadoresProduccionPS : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte diario de indicadores de producción de PS" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ReportesPS.Substring(0, 1) == "1")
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
        if (!IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;
        }

        Mes mes = (Mes)drpMes.SelectedIndex + 1;

        int diasDelMes = 0;
        DateTime _periodoSeleccionado = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
        switch (_periodoSeleccionado.Month)
        {
            case 1:
            case 3:
            case 5:
            case 7:
            case 8:
            case 10:
            case 12:
                diasDelMes = 31;
                break;
            case 4:
            case 6:
            case 9:
            case 11:
                diasDelMes = 30;
                break;
            case 2:
                if (_periodoSeleccionado.Year % 4 == 0 && _periodoSeleccionado.Year % 100 != 0 || _periodoSeleccionado.Year % 400 == 0)
                    diasDelMes = 29;
                else
                    diasDelMes = 28;
                break;
        }

        var _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Fecha.Year == int.Parse(txtAno.Text) && cal.Fecha.Month == drpMes.SelectedIndex + 1 && cal.Laborable == false);

        for (int col = diasDelMes; col >= 1; col--)
        {
            
            DayOfWeek diaDeSemana = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, col).DayOfWeek;
            if (diaDeSemana == DayOfWeek.Saturday || diaDeSemana == DayOfWeek.Sunday || _calendario.Any(cal => cal.Fecha == new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, col)))
            {
                //tblProduccion.Rows[0].Cells.RemoveAt(col);
                //for (int i = 1; i <= 28; i++)
                //{
                //    tblProduccion.Rows[i].Cells.RemoveAt(1);
                //    tblProduccion.Rows[i].Cells.RemoveAt(1);
                //}
                //tblProduccion.Rows[29].Cells.RemoveAt(col);
                //tblProduccion.Rows[30].Cells.RemoveAt(col);
                //tblProduccion.Rows[31].Cells.RemoveAt(col);
            }
        }

        //// busca la produccion del mes
        List<proProduccion> _producciones = MetodosProduccion.BuscarPorRangoFechaPlanta(new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1),
                                                                                        new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1).AddDays(DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1) + 1),
                                                                                        1,
                                                                                        conZupla);
        List<proProduccionFunparm> _produccionesFunparm = MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1),
                                                                                        new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1).AddDays(DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1) + 1),
                                                                                        1,
                                                                                        conZupla);
        //// tblProduccionDiaria
        TableRow thr = new TableRow { BackColor = Color.FromName("#00b0f0") };
        thr.Cells.Add(new TableCell { Text = "Producto", RowSpan = 2, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center });
        TableRow trDias = new TableRow { };
        for (int _dia = 1; _dia <= DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1); _dia++)
        {
            DayOfWeek diaDeSemana = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, _dia).DayOfWeek;
            if (diaDeSemana != DayOfWeek.Saturday && diaDeSemana != DayOfWeek.Sunday && !_calendario.Any(cal => cal.Fecha == new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, _dia)))
            {
                thr.Cells.Add(new TableCell { Text = _dia.ToString() + "-" + mes.ToString().ToLower(), BorderWidth = new Unit(1), ColumnSpan = 4, HorizontalAlign = HorizontalAlign.Center });

                TableCell tcT1 = new TableCell { Text = "T1", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = _dia % 2 == 0 ? Color.FromName("#f2f2f2") : Color.Transparent };
                TableCell tcT2 = new TableCell { Text = "T2", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = _dia % 2 == 0 ? Color.FromName("#f2f2f2") : Color.Transparent };
                TableCell tcT3 = new TableCell { Text = "T3", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = _dia % 2 == 0 ? Color.FromName("#f2f2f2") : Color.Transparent };
                TableCell tcF = new TableCell { Text = "FU", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, BackColor = _dia % 2 == 0 ? Color.FromName("#f2f2f2") : Color.Transparent };
                tcT1.Font.Size = new FontUnit(6);
                tcT2.Font.Size = new FontUnit(6);
                tcT3.Font.Size = new FontUnit(6);
                tcF.Font.Size = new FontUnit(6);

                trDias.Cells.Add(tcT1);
                trDias.Cells.Add(tcT2);
                trDias.Cells.Add(tcT3);
                trDias.Cells.Add(tcF);
            }
        }
        thr.Cells.Add(new TableCell { Text = "Total<br />producto", RowSpan = 2, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center });
        tblProduccionDiaria.Rows.Add(thr);
        tblProduccionDiaria.Rows.Add(trDias);

        List<int> _idsMaquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).Select(maq => maq.Id).ToList();
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla)
                                      .Where(pro => MetodosMaquinaProducto.BuscarPorIdsMaquina(_idsMaquinasEnPlanta, conZupla).Select(maqPro => maqPro.IdProducto).Contains(pro.Id))
                                      .ToList();
        int _id = 0;
        foreach (proProducto _producto in _productos)//.Where(pro => pro.CodigoProducto == "Z-57" || pro.CodigoProducto == "Z-9CITO"))
        {
            TableRow trProducto = new TableRow { BorderWidth = new Unit(1) };
            TableCell tcProducto = new TableCell { Text = _producto.CodigoProducto, BorderWidth = new Unit(1), Wrap = false, HorizontalAlign = HorizontalAlign.Center };
            trProducto.Cells.Add(tcProducto);
            for (int _dia = 1; _dia <= DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1); _dia++)
            //for (int _dia = 6; _dia <= 7; _dia++)
            {
                DayOfWeek diaDeSemana = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, _dia).DayOfWeek;
                if (diaDeSemana != DayOfWeek.Saturday && diaDeSemana != DayOfWeek.Sunday && !_calendario.Any(cal => cal.Fecha == new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, _dia)))
                {
                    TableCell tcT1 = new TableCell
                    {
                        ID = _producto.CodigoProducto + _dia.ToString() + "-" + _id.ToString(),
                        Text = _producciones.Where(pro => pro.IdProducto == _producto.Id && pro.IdTurno == 1 && pro.Fecha.Day == _dia).Count() > 0 ?
                                   _producciones.Where(pro => pro.IdProducto == _producto.Id && pro.IdTurno == 1 && pro.Fecha.Day == _dia)
                                                .Sum(pro => pro.CajasBulto).ToString() :
                                   "&nbsp;&nbsp;&nbsp;",
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Center,
                        BackColor = _dia % 2 == 0 ? Color.FromName("#f2f2f2") : Color.Transparent
                    };
                    tcT1.Font.Size = new FontUnit(7);
                    TableCell tcT2 = new TableCell
                    {
                        Text = _producciones.Where(pro => pro.IdProducto == _producto.Id && pro.IdTurno == 3 && pro.Fecha.Day == _dia).Count() > 0 ?
                                   _producciones.Where(pro => pro.IdProducto == _producto.Id && pro.IdTurno == 3 && pro.Fecha.Day == _dia)
                                                .Sum(pro => pro.CajasBulto).ToString() :
                                   "&nbsp;&nbsp;&nbsp;",
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Center,
                        BackColor = _dia % 2 == 0 ? Color.FromName("#f2f2f2") : Color.Transparent
                    };
                    tcT2.Font.Size = new FontUnit(7);
                    TableCell tcT3 = new TableCell
                    {
                        Text = _producciones.Where(pro => pro.IdProducto == _producto.Id && pro.IdTurno == 4 && pro.Fecha.Day == _dia).Count() > 0 ?
                                   _producciones.Where(pro => pro.IdProducto == _producto.Id && pro.IdTurno == 4 && pro.Fecha.Day == _dia)
                                                .Sum(pro => pro.CajasBulto).ToString() :
                                   "&nbsp;&nbsp;&nbsp;",
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Center,
                        BackColor = _dia % 2 == 0 ? Color.FromName("#f2f2f2") : Color.Transparent
                    };
                    tcT3.Font.Size = new FontUnit(7);
                    TableCell tcF = new TableCell
                    {
                        Text = _produccionesFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha.Day == _dia).Count() > 0 ?
                                   _produccionesFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha.Day == _dia)
                                                .Sum(pro => pro.CajasProducidas).ToString() :
                                   "&nbsp;&nbsp;&nbsp;",
                        BorderWidth = new Unit(1),
                        HorizontalAlign = HorizontalAlign.Center,
                        BackColor = _dia % 2 == 0 ? Color.FromName("#f2f2f2") : Color.Transparent
                    };
                    tcF.Font.Size = new FontUnit(7);
                    trProducto.Cells.Add(tcT1);
                    trProducto.Cells.Add(tcT2);
                    trProducto.Cells.Add(tcT3);
                    trProducto.Cells.Add(tcF);

                    _id++;
                }
            }
            trProducto.Cells.Add(new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center });
            tblProduccionDiaria.Rows.Add(trProducto);
        }

        for (int i = 0; i < 4; i++)
        {
            TableRow tr = new TableRow { BackColor = i == 1 ? Color.FromName("#00b0f0") : (i == 0 ? Color.FromName("#f2f2f2") : (i == 2 ? Color.FromName("#f2f2f2") : Color.Transparent)) };
            tr.Font.Bold = true;
            TableCell tcTotal = new TableCell
            {
                ID = i == 0 ? "TCTOTTURNO" : (i == 1 ? "TCTOTALDIA" : (i == 2 ? "TCACUMULADO" : (i == 3 ? "TCPROMEDIOACUMULADO" : ""))),
                Text = i == 0 ? "TOT. TURNO" : (i == 1 ? "TOTAL DIA" : (i == 2 ? "ACUMULADO" : (i == 3 ? "PROMEDIO<br />ACUMULADO" : ""))),
                BorderWidth = new Unit(1),
                HorizontalAlign = HorizontalAlign.Center,
                Wrap = false
            };
            tr.Cells.Add(tcTotal);
            for (int _dia = 1; _dia <= DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1); _dia++)
            {
                DayOfWeek diaDeSemana = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, _dia).DayOfWeek;
                if (diaDeSemana != DayOfWeek.Saturday && diaDeSemana != DayOfWeek.Sunday && !_calendario.Any(cal => cal.Fecha == new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, _dia)))
                {
                    if (i == 0)
                    {
                        tr.Cells.Add(new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center });
                        tr.Cells.Add(new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center });
                        tr.Cells.Add(new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center });
                        tr.Cells.Add(new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center });
                    }
                    else
                        tr.Cells.Add(new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 });
                }
            }
            tblProduccionDiaria.Rows.Add(tr);
        }
        TotalizarTabla(_productos.Count);
    }

    private void TotalizarTabla(int pCantidadProductos)
    {
        for (int i = 2; i <= tblProduccionDiaria.Rows.Count - 5; i++)
        {
            decimal _totalProducto = 0;
            for(int j = 1; j < tblProduccionDiaria.Rows[2].Cells.Count - 1; j += 4)
            {
                _totalProducto += tblProduccionDiaria.Rows[i].Cells[j].Text != "&nbsp;&nbsp;&nbsp;" &&
                                  tblProduccionDiaria.Rows[i].Cells[j].Text != "" ? int.Parse(tblProduccionDiaria.Rows[i].Cells[j].Text) : 0;
                _totalProducto += tblProduccionDiaria.Rows[i].Cells[j + 1].Text != "&nbsp;&nbsp;&nbsp;" &&
                                  tblProduccionDiaria.Rows[i].Cells[j + 1].Text != "" ? int.Parse(tblProduccionDiaria.Rows[i].Cells[j + 1].Text) : 0;
                _totalProducto += tblProduccionDiaria.Rows[i].Cells[j + 2].Text != "&nbsp;&nbsp;&nbsp;" &&
                                  tblProduccionDiaria.Rows[i].Cells[j + 2].Text != "" ? int.Parse(tblProduccionDiaria.Rows[i].Cells[j + 2].Text) : 0;
                _totalProducto += tblProduccionDiaria.Rows[i].Cells[j + 3].Text != "&nbsp;&nbsp;&nbsp;" &&
                                  tblProduccionDiaria.Rows[i].Cells[j + 3].Text != "" ? int.Parse(tblProduccionDiaria.Rows[i].Cells[j + 3].Text) : 0;
            }      
            tblProduccionDiaria.Rows[i].Cells[tblProduccionDiaria.Rows[2].Cells.Count - 1].Text = _totalProducto > 0 ? _totalProducto.ToString() : "";
        }
        
        decimal[] _totalT1 = new decimal[tblProduccionDiaria.Rows[0].Cells.Count];
        decimal[] _totalT2 = new decimal[tblProduccionDiaria.Rows[0].Cells.Count];
        decimal[] _totalT3 = new decimal[tblProduccionDiaria.Rows[0].Cells.Count];
        decimal[] _totalF = new decimal[tblProduccionDiaria.Rows[0].Cells.Count];
        decimal[] _totalDia = new decimal[tblProduccionDiaria.Rows[0].Cells.Count];
        decimal[] _totalAcumulado = new decimal[tblProduccionDiaria.Rows[0].Cells.Count];
        decimal[] _totalPromedioAcumulado = new decimal[tblProduccionDiaria.Rows[0].Cells.Count];

        for (int i = 2; i <= tblProduccionDiaria.Rows.Count - 5; i++)
        {
            int k = 1;
            for (int j = 1; j < tblProduccionDiaria.Rows[2].Cells.Count - 1; j += 4)
            {
                _totalT1[k] += tblProduccionDiaria.Rows[i].Cells[j].Text != "&nbsp;&nbsp;&nbsp;" &&
                tblProduccionDiaria.Rows[i].Cells[j].Text != "" ? decimal.Parse(tblProduccionDiaria.Rows[i].Cells[j].Text) : 0;
                _totalT2[k] += tblProduccionDiaria.Rows[i].Cells[j + 1].Text != "&nbsp;&nbsp;&nbsp;" &&
                    tblProduccionDiaria.Rows[i].Cells[j + 1].Text != "" ? decimal.Parse(tblProduccionDiaria.Rows[i].Cells[j + 1].Text) : 0;
                _totalT3[k] += tblProduccionDiaria.Rows[i].Cells[j + 2].Text != "&nbsp;&nbsp;&nbsp;" &&
                    tblProduccionDiaria.Rows[i].Cells[j + 2].Text != "" ? decimal.Parse(tblProduccionDiaria.Rows[i].Cells[j + 2].Text) : 0;
                _totalF[k] += tblProduccionDiaria.Rows[i].Cells[j + 3].Text != "&nbsp;&nbsp;&nbsp;" &&
                    tblProduccionDiaria.Rows[i].Cells[j + 3].Text != "" ? decimal.Parse(tblProduccionDiaria.Rows[i].Cells[j + 3].Text) : 0;

                _totalDia[k] = _totalT1[k] + _totalT2[k] + _totalT3[k] + _totalF[k];
                _totalAcumulado[k] = k == 1 ? _totalDia[k] : _totalAcumulado[k - 1] + _totalDia[k];
                _totalPromedioAcumulado[k] = _totalAcumulado[k] / k;

                tblProduccionDiaria.Rows[tblProduccionDiaria.Rows.Count - 4].Cells[j].Text = _totalT1[k] > 0 ? _totalT1[k].ToString() : "";
                tblProduccionDiaria.Rows[tblProduccionDiaria.Rows.Count - 4].Cells[j + 1].Text = _totalT2[k] > 0 ? _totalT2[k].ToString() : "";
                tblProduccionDiaria.Rows[tblProduccionDiaria.Rows.Count - 4].Cells[j + 2].Text = _totalT3[k] > 0 ? _totalT3[k].ToString() : "";
                tblProduccionDiaria.Rows[tblProduccionDiaria.Rows.Count - 4].Cells[j + 3].Text = _totalF[k] > 0 ? _totalF[k].ToString() : "";
                tblProduccionDiaria.Rows[tblProduccionDiaria.Rows.Count - 3].Cells[k].Text = _totalDia[k] > 0 ? _totalDia[k].ToString() : "";
                tblProduccionDiaria.Rows[tblProduccionDiaria.Rows.Count - 2].Cells[k].Text = _totalAcumulado[k] > 0 ? _totalAcumulado[k].ToString() : "";
                tblProduccionDiaria.Rows[tblProduccionDiaria.Rows.Count - 1].Cells[k].Text = _totalPromedioAcumulado[k] > 0 ? string.Format("{0:n2}", _totalPromedioAcumulado[k]) : "";

                k++;
            }
            //_totalT1[1] += tblProduccionDiaria.Rows[i].Cells[1].Text != "&nbsp;&nbsp;&nbsp;" &&
            //    tblProduccionDiaria.Rows[i].Cells[1].Text != "" ? decimal.Parse(tblProduccionDiaria.Rows[i].Cells[1].Text) : 0;
            //_totalT2[1] += tblProduccionDiaria.Rows[i].Cells[2].Text != "&nbsp;&nbsp;&nbsp;" &&
            //    tblProduccionDiaria.Rows[i].Cells[2].Text != "" ? decimal.Parse(tblProduccionDiaria.Rows[i].Cells[2].Text) : 0;
        }

        //_totalT1[k] += tblProduccionDiaria.Rows[i].Cells[j].Text != "&nbsp;&nbsp;&nbsp;" &&
        //                   tblProduccionDiaria.Rows[i].Cells[j].Text != "" ? int.Parse(tblProduccionDiaria.Rows[i].Cells[j].Text) : 0;
        //_totalT2[k] += tblProduccionDiaria.Rows[i].Cells[j + 1].Text != "&nbsp;&nbsp;&nbsp;" &&
        //                   tblProduccionDiaria.Rows[i].Cells[j + 1].Text != "" ? int.Parse(tblProduccionDiaria.Rows[i].Cells[j + 1].Text) : 0;
        //_totalT3[k] += tblProduccionDiaria.Rows[i].Cells[j + 2].Text != "&nbsp;&nbsp;&nbsp;" &&
        //                   tblProduccionDiaria.Rows[i].Cells[j + 2].Text != "" ? int.Parse(tblProduccionDiaria.Rows[i].Cells[j + 2].Text) : 0;
        //_totalF[k] += tblProduccionDiaria.Rows[i].Cells[j + 3].Text != "&nbsp;&nbsp;&nbsp;" &&
        //                  tblProduccionDiaria.Rows[i].Cells[j + 3].Text != "" ? int.Parse(tblProduccionDiaria.Rows[i].Cells[j + 3].Text) : 0;

        //_totalDia[k] += _totalT1[k] + _totalT2[k] + _totalT3[k] + _totalF[k];
        //k++;
        //k = 1;
        return;
        //int aux = 1;
        //for (int j = 1; j < tblProduccionDiaria.Rows[2].Cells.Count - 1; j += 4)
        //{
        //    tblProduccionDiaria.Rows[pCantidadProductos + 2].Cells[j].Text = _totalT1[j] > 0 ? _totalT1[j].ToString() : "";
        //    tblProduccionDiaria.Rows[pCantidadProductos + 2].Cells[j + 1].Text = _totalT2[j + 1] > 0 ? _totalT2[j + 1].ToString() : "";
        //    tblProduccionDiaria.Rows[pCantidadProductos + 2].Cells[j + 2].Text = _totalT3[j + 2] > 0 ? _totalT3[j + 2].ToString() : "";
        //    tblProduccionDiaria.Rows[pCantidadProductos + 2].Cells[j + 3].Text = _totalF[j + 3] > 0 ? _totalF[j + 3].ToString() : "";

        //    tblProduccionDiaria.Rows[pCantidadProductos + 3].Cells[aux].Text = _totalDia[aux] > 0 ? _totalDia[aux].ToString() : "";
        //    aux++;
        //}
    }
}