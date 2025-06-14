using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.General;
using Dominio.Produccion;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class RRHH_Reportes_ResumenAnualTrabajadorPorTipoAusencia : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    List<rrhhAusencia> _ausencias;
    List<proTipoAusencia> _tiposAusencia;
    List<rrhhTrabajador> _trabajadores;
    DataTable _dtTiposDeAusencia = new DataTable();
    DataTable _dtAusencias = new DataTable();
    List<Tuple<int, bool>> _chksChekeados = new List<Tuple<int,bool>>();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte anual de ausencias por trabajador" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHReporte.Substring(0, 1) == "1")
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

        _ausencias = MetodosAusencia.BuscarPorAno(hoy.Year, conZupla);
        _tiposAusencia = MetodosTipoAusencia.ObtenerTodos(conZupla);
        _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla)
            .Where(tra => tra.Activo || (tra.FechaDesactivacion.HasValue && tra.FechaDesactivacion.Value.Year >= DateTime.Today.Year))
            .ToList();

        if (drpDepartamentos.SelectedIndex > 0)
            _trabajadores = _trabajadores.Where(tra => tra.Departamento == drpDepartamentos.SelectedItem.Text).ToList();

        _dtTiposDeAusencia.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("codigoTipoAusencia"),
            new DataColumn("checkeado")
        });
        _dtAusencias.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("nombre")
        });

        _chksChekeados = Session["_chksChekeados"] != null ? (List<Tuple<int, bool>>)Session["_chksChekeados"] : _chksChekeados;
        foreach (proTipoAusencia _tipo in _tiposAusencia)
        {
            if(!_chksChekeados.Any(chk => chk.Item1 == _tipo.Id))
                _chksChekeados.Add(new Tuple<int,bool>(_tipo.Id, true));
        }
        Session.Add("_chksChekeados", _chksChekeados);

        /*if (Request.Form["__EVENTTARGET"] != null && Request.Form["__EVENTTARGET"].IndexOf("lstTiposDeAusencias") > 0)
        {
            int _indiceSeleccionado = int.Parse(Request.Form["__EVENTTARGET"].Substring(Request.Form["__EVENTTARGET"].IndexOf("lstTiposDeAusencias$ctrl") + 24, 1));

            Tuple<int, bool> _temp = new Tuple<int,bool>(99, false);
            foreach (Tuple<int, bool> item in _chksChekeados)
            {
                if (item.Item1.ToString() == ((CheckBox)lstTiposDeAusencias.Items[_indiceSeleccionado].Controls[1]).ToolTip)
                {
                    _temp = new Tuple<int, bool>(item.Item1, !item.Item2);
                    _chksChekeados.Remove(item);
                    break;
                }
            }
            _chksChekeados.Add(_temp);
            //CargarDatos(new DateTime(int.Parse(txtAno.Text), 1, 1));
        }*/

        
        //CrearPlantilla();
        if (!IsPostBack)
        {
            drpDepartamentos.Items.Add("Todos...");
            foreach (var _departamento in _trabajadores.Where(tra => tra.Departamento != "").GroupBy(tra => tra.Departamento).OrderBy(tra => tra.Key))
            {
                drpDepartamentos.Items.Add(_departamento.Key);
            }

            CargarLeyendaTiposAusencia();
            txtAno.Text = hoy.Year.ToString();
            CargarDatos(new DateTime(int.Parse(txtAno.Text), 1, 1));
        }
        
        
        //CargarDatos(new DateTime(int.Parse(txtAno.Text), 1, 1));
    }

    private void CargarLeyendaTiposAusencia()
    {
        //TableRow tr = new TableRow { };
        //List<proTipoAusencia> _tiposAusencia = MetodosTipoAusencia.ObtenerTodos(conZupla);
        foreach (proTipoAusencia _tipo in _tiposAusencia)
        {
            //TableCell tcTipoCodigo = new TableCell { Text = _tipo.CodigoTipoAusencia };
            //TableCell tcTipoColor = new TableCell { Text = "&nbsp;&nbsp;&nbsp;" };
            //tcTipoColor.BackColor = AsignarColorCeldaPorTipoAusencia(_tipo.Id);
            //tr.Cells.Add(tcTipoCodigo);
            //tr.Cells.Add(tcTipoColor);
            //tr.Cells.Add(new TableCell { Width = new Unit(50) });

            /*ListItem _item = new ListItem { Text = _tipo.CodigoTipoAusencia, Value = _tipo.Id.ToString() };
            chkTiposDeAusencia.Items.Add(_item);*/

            _dtTiposDeAusencia.Rows.Add(_tipo.Id.ToString(), _tipo.CodigoTipoAusencia, _chksChekeados.Any(chk => chk.Item1 == _tipo.Id && chk.Item2));
        }
        //tblTiposAusencia.Rows.Add(tr);

        /*//double _ancho = (decimal)1000 / (decimal)chkTiposDeAusencia.Items.Count + 1;
        decimal _anchoDeCadaItem = (decimal)1000 / (decimal)(chkTiposDeAusencia.Items.Count + 1);
        decimal _espacioEntreItem = _anchoDeCadaItem / ((decimal)chkTiposDeAusencia.Items.Count - 1);
        chkTiposDeAusencia.CellSpacing = (int)Math.Round(_espacioEntreItem, 0);*/

        lstTiposDeAusencias.DataSource = _dtTiposDeAusencia;
        lstTiposDeAusencias.DataBind();

        foreach (ListViewDataItem _item in lstTiposDeAusencias.Items)
        {
            ((CheckBox)_item.Controls[1]).BackColor = AsignarColorCeldaPorTipoAusencia(int.Parse(((Label)_item.Controls[2]).ToolTip));
        }
    }

    private Color AsignarColorCeldaPorTipoAusencia(int pIdTipoAusencia)
    {
        switch (pIdTipoAusencia)
        {
            case 2:
                return Color.Orange;
            case 3:
                return Color.FromName("#8db4e2");
            case 4:
                return Color.LightCyan;
            case 5:
                return Color.FromName("#c5be97");
            case 6:
                return Color.LightGreen;
            case 7:
                return Color.Pink;
            default:
                return Color.Transparent;
        }
    }

    //private void CrearPlantilla()
    //{
    //    ////List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla)
    //    ////    .Where(tra => tra.IdPlanta == 1)
    //    ////    .Where(tra => tra.Activo || (tra.FechaDesactivacion.HasValue && tra.FechaDesactivacion.Value.Year >= new DateTime(int.Parse(txtAno.Text), 12, 31).Year))
    //    ////    .OrderBy(tra => tra.Nombre).ToList();
    //    //foreach (rrhhTrabajador _trabajador in _trabajadores)
    //    //{
    //    //    TableRow trTrabajador = new TableRow { };
    //    //    trTrabajador.Font.Size = new FontUnit(7);
    //    //    trTrabajador.Cells.AddRange(new TableCell[]
    //    //    {
    //    //        new TableCell { Text = _trabajador.Nombre, ToolTip = _trabajador.id.ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false }
    //    //        /*,
    //    //        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
    //    //        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
    //    //        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
    //    //        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
    //    //        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
    //    //        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
    //    //        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
    //    //        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
    //    //        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
    //    //        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
    //    //        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
    //    //        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
    //    //        new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }*/
    //    //    });
    //    //    tblResumen.Rows.Add(trTrabajador);
    //    //}
    //}

    private void CargarDatos(DateTime pFecha)
    {
        //tblResumen.Rows[0].Cells[1].Text = "Año " + pFecha.Year.ToString();
        //int[,] _ausenciasPorTrabajador = new int[tblResumen.Rows.Count, 14];
        ////pFecha = pFecha.AddMonths(-1);
        ////List<rrhhAusencia> _ausencias = MetodosAusencia.BuscarPorAnoPlanta(pFecha.Year, 1, conZupla);
        
        //for (int i = 3; i < tblResumen.Rows.Count; i++)
        //{
        //    for (int j = 1; j <= 12; j++)
        //    {
        //        _ausenciasPorTrabajador[i, j] = _ausencias.Where(aus => aus.IdTrabajador.ToString() == tblResumen.Rows[i].Cells[0].ToolTip &&
        //                                                                       aus.Fecha.Month.ToString() == tblResumen.Rows[1].Cells[j].ToolTip).Count();
        //        int _reposoMedico = _ausencias.Count(aus => aus.IdTrabajador.ToString() == tblResumen.Rows[i].Cells[0].ToolTip &&
        //                                                    aus.Fecha.Month.ToString() == tblResumen.Rows[1].Cells[j].ToolTip &&
        //                                                    aus.IdTipoAusencia == 2);
        //        int _consultaMedica = _ausencias.Count(aus => aus.IdTrabajador.ToString() == tblResumen.Rows[i].Cells[0].ToolTip &&
        //                                                     aus.Fecha.Month.ToString() == tblResumen.Rows[1].Cells[j].ToolTip &&
        //                                                     aus.IdTipoAusencia == 7);
        //        int _permiso = _ausencias.Count(aus => aus.IdTrabajador.ToString() == tblResumen.Rows[i].Cells[0].ToolTip &&
        //                                               aus.Fecha.Month.ToString() == tblResumen.Rows[1].Cells[j].ToolTip &&
        //                                               aus.IdTipoAusencia == 6);
        //        int _injustificada = _ausencias.Count(aus => aus.IdTrabajador.ToString() == tblResumen.Rows[i].Cells[0].ToolTip &&
        //                                                     aus.Fecha.Month.ToString() == tblResumen.Rows[1].Cells[j].ToolTip &&
        //                                                     aus.IdTipoAusencia == 5);
        //        //tblResumen.Rows[i].Cells[j].Text = _ausenciasPorTrabajador[i, j] > 0 ? string.Format("{0:n0}", _ausenciasPorTrabajador[i, j]) : "";
        //        tblResumen.Rows[i].Cells.Add(new TableCell { Text = _reposoMedico > 0 ? _reposoMedico.ToString() : "",
        //                                                     BackColor = _reposoMedico > 0 ? AsignarColorCeldaPorTipoAusencia(2) : Color.Transparent,
        //                                                     BorderWidth = new Unit(1),
        //                                                     HorizontalAlign = HorizontalAlign.Center });
        //        tblResumen.Rows[i].Cells.Add(new TableCell { Text = _consultaMedica > 0 ? _consultaMedica.ToString() : "",
        //                                                     BackColor = _consultaMedica > 0 ? AsignarColorCeldaPorTipoAusencia(7) : Color.Transparent,
        //                                                     BorderWidth = new Unit(1),
        //                                                     HorizontalAlign = HorizontalAlign.Center });
        //        tblResumen.Rows[i].Cells.Add(new TableCell { Text = _permiso > 0 ? _permiso.ToString() : "",
        //                                                     BackColor = _permiso > 0 ? AsignarColorCeldaPorTipoAusencia(6) : Color.Transparent,
        //                                                     BorderWidth = new Unit(1),
        //                                                     HorizontalAlign = HorizontalAlign.Center });
        //        tblResumen.Rows[i].Cells.Add(new TableCell { Text = _injustificada > 0 ? _injustificada.ToString() : "",
        //                                                     BackColor = _injustificada > 0 ? AsignarColorCeldaPorTipoAusencia(5) : Color.Transparent,
        //                                                     BorderWidth = new Unit(1),
        //                                                     HorizontalAlign = HorizontalAlign.Center });

        //    }
        //    tblResumen.Rows[i].Cells.Add(new TableCell
        //    {
        //        Text = "",
        //        BorderWidth = new Unit(1),
        //        HorizontalAlign = HorizontalAlign.Center
        //    });
        //}

        //int[] _ausenciasPorMes = new int[13];
        //int _ausenciasAno = 0;
        //for (int i = 2; i < tblResumen.Rows.Count; i++)
        //{
        //    for (int j = 1; j <= 12; j++)
        //    {
        //        _ausenciasPorTrabajador[i, 13] += _ausenciasPorTrabajador[i, j];
        //        _ausenciasPorMes[j] += _ausenciasPorTrabajador[i, j];
        //        _ausenciasAno += _ausenciasPorTrabajador[i, j];
        //    }

        //    //tblResumen.Rows[i].Cells[13].Text = _ausenciasPorTrabajador[i, 13] > 0 ? string.Format("{0:n0}", _ausenciasPorTrabajador[i, 13]) : "";
        //}

        //TableRow trTotalPorMes = new TableRow { BackColor = Color.FromName("#00b0f0") };
        //trTotalPorMes.Cells.AddRange(new TableCell[]
        //{
        //    new TableCell { Text = "Total horas", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
        //    new TableCell { Text = _ausenciasPorMes[1] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[1]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
        //    new TableCell { Text = _ausenciasPorMes[2] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[2]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
        //    new TableCell { Text = _ausenciasPorMes[3] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[3]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
        //    new TableCell { Text = _ausenciasPorMes[4] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[4]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
        //    new TableCell { Text = _ausenciasPorMes[5] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[5]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
        //    new TableCell { Text = _ausenciasPorMes[6] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[6]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
        //    new TableCell { Text = _ausenciasPorMes[7] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[7]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
        //    new TableCell { Text = _ausenciasPorMes[8] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[8]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
        //    new TableCell { Text = _ausenciasPorMes[9] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[9]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
        //    new TableCell { Text = _ausenciasPorMes[10] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[10]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
        //    new TableCell { Text = _ausenciasPorMes[11] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[11]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
        //    new TableCell { Text = _ausenciasPorMes[12] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[12]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
        //    new TableCell { Text = _ausenciasAno > 0 ? string.Format("{0:n0}", _ausenciasAno) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
        //});
        //tblResumen.Rows.Add(trTotalPorMes);

        //////
        if (_ausencias.Any(aus => aus.Fecha.Year == pFecha.Year))
        {
            foreach (rrhhTrabajador _trabajador in _trabajadores)
            {
                _dtAusencias.Rows.Add(
                    _trabajador.id,
                    _trabajador.Nombre
                    );
            }

            grvAusencias.DataSource = _dtAusencias;
            grvAusencias.DataBind();
        }
        else
        {
            grvAusencias.DataSource = null;
            grvAusencias.DataBind();
        }

        
    }

    protected void grvAusencias_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            foreach (ListViewDataItem item in lstTiposDeAusencias.Items)
            {
                if (((CheckBox)item.Controls[1]).Checked)
                {
                    for (int _mes = 1; _mes < e.Row.Cells.Count; _mes++)
                    {
                        Label _lbl = new Label { Text = ((Label)item.Controls[2]).Text.Substring(0, 3) + ".", BackColor = AsignarColorCeldaPorTipoAusencia(int.Parse(((Label)item.Controls[2]).ToolTip)), Width = new Unit(18) };
                        ((Table)e.Row.Cells[_mes].Controls[1]).Rows[1].Cells.Add(new TableCell { Wrap = false });
                        ((Table)e.Row.Cells[_mes].Controls[1]).Rows[1].Cells[0].Controls.Add(_lbl);
                    }
                }
            }
        }
        else if (e.Row.RowType == DataControlRowType.DataRow)
        {
            foreach (ListViewDataItem item in lstTiposDeAusencias.Items)
            {
                if (((CheckBox)item.Controls[1]).Checked)
                {
                    for (int _mes = 1; _mes < grvAusencias.HeaderRow.Cells.Count; _mes++)
                    {
                        Label _lbl = new Label { Width = new Unit(18) };
                        _lbl.Style.Add("text-align", "center");
                        /*var x1 = _ausencias.Where(aus => aus.IdTrabajador.ToString() == ((Label)e.Row.Cells[0].Controls[1]).ToolTip &&
                                                  aus.Fecha.Month.ToString() == ((Table)grvAusencias.HeaderRow.Cells[_mes].Controls[1]).Rows[0].Cells[0].ToolTip).ToList();*/

                        if (_ausencias.Any(aus => aus.IdTrabajador.ToString() == ((Label)e.Row.Cells[0].Controls[1]).ToolTip &&
                                                  aus.Fecha.Month.ToString() == ((Table)grvAusencias.HeaderRow.Cells[_mes].Controls[1]).Rows[0].Cells[0].ToolTip &&
                                                  aus.IdTipoAusencia.ToString() == ((CheckBox)item.Controls[1]).ToolTip)
                            )
                        {
                            _lbl.BackColor = AsignarColorCeldaPorTipoAusencia(int.Parse(((Label)item.Controls[2]).ToolTip));
                            _lbl.Text = string.Format("{0}", _ausencias.Where(aus => aus.IdTrabajador.ToString() == ((Label)e.Row.Cells[0].Controls[1]).ToolTip &&
                                                 aus.Fecha.Month.ToString() == ((Table)grvAusencias.HeaderRow.Cells[_mes].Controls[1]).Rows[0].Cells[0].ToolTip).Count().ToString());
                        }


                        ((Table)e.Row.Cells[_mes].Controls[1]).Rows[0].Cells.Add(new TableCell());
                        ((Table)e.Row.Cells[_mes].Controls[1]).Rows[0].Cells[0].Controls.Add(_lbl);
                    }
                }
            }
        }
    }

    protected void chkTipoDeAusencia_CheckedChanged(object sender, EventArgs e)
    {
        //CargarDatos(new DateTime(int.Parse(txtAno.Text), 1, 1));
    }

    protected void btnReporte_Click(object sender, EventArgs e)
    {
        CargarDatos(new DateTime(int.Parse(txtAno.Text), 1, 1));
    }
}