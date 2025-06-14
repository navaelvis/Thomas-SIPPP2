using Aplicacion.Produccion;
using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.General;
using Dominio.Produccion;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Consultas_ResumenAusenciasPS : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Resumen mensual de ausencias de PS" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ConsultaPS.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else if (new string[] { "ZUPLA\\eapedraja" }.Contains(User.Identity.Name))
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

        CargarLeyendaTiposAusencia();
        CargarDatos(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1);
        TotalizarTablas();
    }

    private void CargarLeyendaTiposAusencia()
    {
        TableRow tr = new TableRow { };
        List<proTipoAusencia> _tiposAusencia = MetodosTipoAusencia.ObtenerTodos(conZupla);
        foreach (proTipoAusencia _tipo in _tiposAusencia)
        {
            TableCell tcTipoCodigo = new TableCell { Text = _tipo.CodigoTipoAusencia };
            TableCell tcTipoColor = new TableCell { Text = "&nbsp;&nbsp;&nbsp;" };
            tcTipoColor.BackColor = AsignarColorCeldaPorTipoAusencia(_tipo.Id);
            tr.Cells.Add(tcTipoCodigo);
            tr.Cells.Add(tcTipoColor);
            tr.Cells.Add(new TableCell { Width = new Unit(50) });
        }
        tblTiposAusencia.Rows.Add(tr);
    }

    //private void MostrarAusencias(List<rrhhTrabajador> pTrabajadores)
    //{
    //    List<rrhhAusencia> _ausencias = MetodosAusencia.BuscarPorMesPlanta(drpMes.SelectedIndex + 1, int.Parse(txtAno.Text), 1, conZupla);
    //    List<proTipoAusencia> _tipoAusencia = MetodosTipoAusencia.ObtenerTodos(conZupla);

    //    int _totalAusenciasMesEmpacadores = 0;
    //    int[] _totalAusenciasDia = new int[tblEmpacadores.Rows[0].Cells.Count];
    //    foreach (TableRow _trabajador in tblEmpacadores.Rows)
    //    {
    //        int _totalAusenciasMesTrabajador = 0;
    //        //if (pTrabajadores.Any(tra => tra.id.ToString() == _trabajador.Cells[0].ToolTip))
    //        if (_ausencias.Any(aus => aus.IdTrabajador.ToString() == _trabajador.Cells[0].ToolTip))
    //        {
    //            for (int _dia = 1; _dia < tblEmpacadores.Rows[0].Cells.Count; _dia++)
    //            {
    //                if (_ausencias.Any(aus => aus.Fecha.ToString("dd") == tblEmpacadores.Rows[0].Cells[_dia].Text.Substring(0, 2) &&
    //                                          aus.IdTrabajador.ToString() == _trabajador.Cells[0].ToolTip))
    //                {
    //                    _trabajador.Cells[_dia].Text = "1";
    //                    if (_ausencias.Any(aus => aus.Fecha.ToString("dd") == tblEmpacadores.Rows[0].Cells[_dia].Text.Substring(0, 2) &&
    //                                             aus.IdTrabajador.ToString() == _trabajador.Cells[0].ToolTip &&
    //                                             aus.IdTipoAusencia.HasValue))
    //                    {
    //                        AsignarColorCeldaPorTipoAusencia(_trabajador.Cells[_dia], _ausencias.Where(aus => aus.Fecha.ToString("dd") == tblEmpacadores.Rows[0].Cells[_dia].Text.Substring(0, 2) &&
    //                                                                                                   aus.IdTrabajador.ToString() == _trabajador.Cells[0].ToolTip &&
    //                                                                                                   aus.IdTipoAusencia.HasValue)
    //                                                                                            .Select(aus => aus.IdTipoAusencia.Value)
    //                                                                                            .Single());
    //                    }
    //                    _totalAusenciasDia[_dia] += 1;
    //                    _totalAusenciasMesTrabajador += 1;
    //                    _totalAusenciasMesEmpacadores += 1;
    //                }
    //                tblEmpacadores.Rows[tblEmpacadores.Rows.Count - 1].Cells[_dia].Text = _totalAusenciasDia[_dia] > 0 ? _totalAusenciasDia[_dia].ToString() : "";
    //            }
    //            _trabajador.Cells[_trabajador.Cells.Count - 1].Text = _totalAusenciasMesTrabajador > 0 ? _totalAusenciasMesTrabajador.ToString() : "";
    //        }
    //    }
    //    tblEmpacadores.Rows[tblEmpacadores.Rows.Count - 1].Cells[tblEmpacadores.Rows[0].Cells.Count - 1].Text = _totalAusenciasMesEmpacadores > 0 ? _totalAusenciasMesEmpacadores.ToString() : "";

    //    int _totalAusenciasMesOperadores = 0;
    //    _totalAusenciasDia = new int[tblEmpacadores.Rows[0].Cells.Count];
    //    foreach (TableRow _trabajador in tblOperadores.Rows)
    //    {
    //        int _totalAusenciasMesTrabajador = 0;
    //        //if (pTrabajadores.Any(tra => tra.id.ToString() == _trabajador.Cells[0].ToolTip))
    //        if (_ausencias.Any(aus => aus.IdTrabajador.ToString() == _trabajador.Cells[0].ToolTip))
    //        {
    //            for (int _dia = 1; _dia < tblOperadores.Rows[0].Cells.Count - 1; _dia++)
    //            {
    //                if (_ausencias.Any(aus => aus.Fecha.ToString("dd") == tblOperadores.Rows[0].Cells[_dia].Text.Substring(0, 2) &&
    //                                          aus.IdTrabajador.ToString() == _trabajador.Cells[0].ToolTip))
    //                {
    //                    _trabajador.Cells[_dia].Text = "1";
    //                    if (_ausencias.Any(aus => aus.Fecha.ToString("dd") == tblOperadores.Rows[0].Cells[_dia].Text.Substring(0, 2) &&
    //                                             aus.IdTrabajador.ToString() == _trabajador.Cells[0].ToolTip &&
    //                                             aus.IdTipoAusencia.HasValue))
    //                    {
    //                        AsignarColorCeldaPorTipoAusencia(_trabajador.Cells[_dia], _ausencias.Where(aus => aus.Fecha.ToString("dd") == tblOperadores.Rows[0].Cells[_dia].Text.Substring(0, 2) &&
    //                                                                                                   aus.IdTrabajador.ToString() == _trabajador.Cells[0].ToolTip &&
    //                                                                                                   aus.IdTipoAusencia.HasValue)
    //                                                                                            .Select(aus => aus.IdTipoAusencia.Value)
    //                                                                                            .Single());
    //                    }
    //                    _totalAusenciasDia[_dia] += 1;
    //                    _totalAusenciasMesTrabajador += 1;
    //                    _totalAusenciasMesOperadores += 1;
    //                }
    //                tblOperadores.Rows[tblOperadores.Rows.Count - 1].Cells[_dia].Text = _totalAusenciasDia[_dia] > 0 ? _totalAusenciasDia[_dia].ToString() : "";
    //            }
    //            _trabajador.Cells[_trabajador.Cells.Count - 1].Text = _totalAusenciasMesTrabajador > 0 ? _totalAusenciasMesTrabajador.ToString() : "";
    //        }
    //    }
    //    tblOperadores.Rows[tblOperadores.Rows.Count - 1].Cells[tblOperadores.Rows[0].Cells.Count - 1].Text = _totalAusenciasMesOperadores > 0 ? _totalAusenciasMesOperadores.ToString() : "";
    //}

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

    private void CargarDatos(int pAno, int pMes)
    {
        List<rrhhAusencia> _ausencias = MetodosAusencia.BuscarPorMesPlanta(drpMes.SelectedIndex + 1, int.Parse(txtAno.Text), 1, conZupla);
        List<proTipoAusencia> _tipoAusencia = MetodosTipoAusencia.ObtenerTodos(conZupla);

        DateTime _inicioMes = new DateTime(pAno, pMes, 1);
        int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 0;
        ServicioProCalendario.CalcularDiasHabilesPorSemana(_inicioMes, ref _diasSemana1, ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);
        List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Fecha.Year == _inicioMes.Year && cal.Fecha.Month == _inicioMes.Month).ToList();
        List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla)
            .Where(tra => tra.IdPlanta == 1 && tra.IdRol.HasValue && (tra.IdRol.Value == 1 || tra.IdRol.Value == 2))
            .Where(tra => tra.Activo || (tra.FechaDesactivacion >= new DateTime(_inicioMes.Year, _inicioMes.Month, DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month))))
            .ToList();
        ///// ecabezados
        TableRow trEmpacadores = new TableRow { BackColor = Color.FromName("#0f253f"), BorderWidth = new Unit(1) };
        TableRow trOperadores = new TableRow { BackColor = Color.FromName("#0f253f"), BorderWidth = new Unit(1) };
        TableCell tcEmpacadores = new TableCell { Text = "Empacadores", ForeColor = Color.White, BorderWidth = new Unit(1) };
        TableCell tcOperadores = new TableCell { Text = "Operadores", ForeColor = Color.White, BorderWidth = new Unit(1) };
        trEmpacadores.Cells.Add(tcEmpacadores);
        trOperadores.Cells.Add(tcOperadores);
        for (int _dia = 0; _dia < DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1); _dia++)
        {
            DateTime _diaPorEvaluar = _inicioMes.AddDays(_dia);
            if (!_calendario.Any(cal => cal.Fecha.Date == _diaPorEvaluar) || _calendario.Any(cal => cal.Fecha.Date == _diaPorEvaluar && cal.Laborable))
                if (_diaPorEvaluar.DayOfWeek > DayOfWeek.Sunday && _diaPorEvaluar.DayOfWeek < DayOfWeek.Saturday)
                {
                    TableCell tcDiaEmpacadores = new TableCell { Text = _diaPorEvaluar.ToString("dd-MMM"), ForeColor = Color.White, BorderWidth = new Unit(1), Wrap = false, HorizontalAlign = HorizontalAlign.Center };
                    tcDiaEmpacadores.Font.Size = new FontUnit(7);
                    trEmpacadores.Cells.Add(tcDiaEmpacadores);
                    TableCell tcDiaOperadores = new TableCell { Text = _diaPorEvaluar.ToString("dd-MMM"), ForeColor = Color.White, BorderWidth = new Unit(1), Wrap = false, HorizontalAlign = HorizontalAlign.Center };
                    tcDiaOperadores.Font.Size = new FontUnit(7);
                    trOperadores.Cells.Add(tcDiaOperadores);
                }
        }
        trEmpacadores.Cells.Add(new TableCell { Text = "Total mes", ForeColor = Color.White, BorderWidth = new Unit(1), Wrap = false });
        trOperadores.Cells.Add(new TableCell { Text = "Total mes", ForeColor = Color.White, BorderWidth = new Unit(1), Wrap = false });
        tblEmpacadores.Rows.Add(trEmpacadores);
        tblOperadores.Rows.Add(trOperadores);
        foreach (rrhhTrabajador _trabajador in _trabajadores.Where(tra => _ausencias.Any(aus => aus.IdTrabajador == tra.id)))
        {
            TableRow trTrabajador = new TableRow { };
            TableCell tcTrabajador = new TableCell { Text = _trabajador.Nombre, ToolTip = _trabajador.id.ToString(), BorderWidth = new Unit(1), Wrap = false };
            tcTrabajador.Font.Size = new FontUnit(7);
            trTrabajador.Cells.Add(tcTrabajador);
            for (int _dia = 0; _dia < DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1); _dia++)
            {
                DateTime _diaPorEvaluar = _inicioMes.AddDays(_dia);
                if (_diaPorEvaluar.Day == 13 && _ausencias.Any(aus => aus.IdTrabajador == _trabajador.id && aus.Fecha.Day == _diaPorEvaluar.Day))
                {
                    var x1 = _ausencias.Where(aus => aus.IdTrabajador == _trabajador.id && aus.Fecha.Day == _diaPorEvaluar.Day).ToList();
                }
                if (!_calendario.Any(cal => cal.Fecha.Date == _diaPorEvaluar) || _calendario.Any(cal => cal.Fecha.Date == _diaPorEvaluar && cal.Laborable))
                    if (_diaPorEvaluar.DayOfWeek > DayOfWeek.Sunday && _diaPorEvaluar.DayOfWeek < DayOfWeek.Saturday)
                    {
                        TableCell tcDia = new TableCell
                        {
                            Text = _ausencias.Any(aus => aus.IdTrabajador == _trabajador.id && aus.Fecha.Day == _diaPorEvaluar.Day) ?
                                   "1" : "",
                            BackColor = _ausencias.Any(aus => aus.IdTrabajador == _trabajador.id && aus.Fecha.Day == _diaPorEvaluar.Day) ?
                                        AsignarColorCeldaPorTipoAusencia(_ausencias.Where(aus => aus.IdTrabajador == _trabajador.id && aus.Fecha.Day == _diaPorEvaluar.Day).First().IdTipoAusencia.Value) :// .Select(aus => aus.IdTipoAusencia).Single()) :
                                        Color.Transparent,
                            BorderWidth = new Unit(1),
                            HorizontalAlign = HorizontalAlign.Center,
                            EnableViewState = false
                        };
                        trTrabajador.Cells.Add(tcDia);
                    }
            }
            trTrabajador.Cells.Add(new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, EnableViewState = false });
            if (_trabajador.IdRol.Value == 1)
                tblEmpacadores.Rows.Add(trTrabajador);
            else
                tblOperadores.Rows.Add(trTrabajador);
        }

        TableRow trTotalesEmpacadores = new TableRow { BackColor = Color.FromName("#0f253f"), BorderWidth = new Unit(1) };
        TableRow trTotalesOperadores = new TableRow { BackColor = Color.FromName("#0f253f"), BorderWidth = new Unit(1) };
        trTotalesEmpacadores.Cells.Add(new TableCell { Text = "Total Dia", ForeColor = Color.White, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false });
        trTotalesOperadores.Cells.Add(new TableCell { Text = "Total Dia", ForeColor = Color.White, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false });
        for (int _columna = 1; _columna < tblEmpacadores.Rows[0].Cells.Count; _columna++)
        {
            trTotalesEmpacadores.Cells.Add(new TableCell { ForeColor = Color.White, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, EnableViewState = false });
            trTotalesOperadores.Cells.Add(new TableCell { ForeColor = Color.White, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, EnableViewState = false });
        }
        tblEmpacadores.Rows.Add(trTotalesEmpacadores);
        tblOperadores.Rows.Add(trTotalesOperadores);
    }

    private void TotalizarTablas()
    {
        int _totalAusenciasMesEmpacadores = 0;
        int[] _totalAusenciasDiaEmpacadores = new int[tblEmpacadores.Rows[0].Cells.Count];
        foreach (TableRow _trabajador in tblEmpacadores.Rows)
        {
            if (tblEmpacadores.Rows.GetRowIndex(_trabajador) == tblEmpacadores.Rows.Count - 1 ||
                tblEmpacadores.Rows.GetRowIndex(_trabajador) == 0)
                continue;

            int _totalAusenciasMesTrabajador = 0;
            for (int _dia = 1; _dia < tblEmpacadores.Rows[0].Cells.Count; _dia++)
            {
                if (_trabajador.Cells[_dia].Text == "1")
                {
                    _totalAusenciasDiaEmpacadores[_dia] += 1;
                    _totalAusenciasMesTrabajador += 1;
                    _totalAusenciasMesEmpacadores += 1;
                }
                tblEmpacadores.Rows[tblEmpacadores.Rows.Count - 1].Cells[_dia].Text = _totalAusenciasDiaEmpacadores[_dia] > 0 ? _totalAusenciasDiaEmpacadores[_dia].ToString() : "";
            }
            _trabajador.Cells[_trabajador.Cells.Count - 1].Text = _totalAusenciasMesTrabajador > 0 ? _totalAusenciasMesTrabajador.ToString() : "";
        }
        tblEmpacadores.Rows[tblEmpacadores.Rows.Count - 1].Cells[tblEmpacadores.Rows[0].Cells.Count - 1].Text = _totalAusenciasMesEmpacadores > 0 ? _totalAusenciasMesEmpacadores.ToString() : "";

        int _totalAusenciasMesOperadores = 0;
        int[] _totalAusenciasDiaOperadores = new int[tblEmpacadores.Rows[0].Cells.Count];
        foreach (TableRow _trabajador in tblOperadores.Rows)
        {
            if (tblOperadores.Rows.GetRowIndex(_trabajador) == tblOperadores.Rows.Count - 1 ||
                tblOperadores.Rows.GetRowIndex(_trabajador) == 0)
                continue;

            int _totalAusenciasMesTrabajador = 0;
            for (int _dia = 1; _dia < tblOperadores.Rows[0].Cells.Count; _dia++)
            {
                if (_trabajador.Cells[_dia].Text == "1")
                {
                    _totalAusenciasDiaOperadores[_dia] += 1;
                    _totalAusenciasMesTrabajador += 1;
                    _totalAusenciasMesOperadores += 1;
                }
                tblOperadores.Rows[tblOperadores.Rows.Count - 1].Cells[_dia].Text = _totalAusenciasDiaOperadores[_dia] > 0 ? _totalAusenciasDiaOperadores[_dia].ToString() : "";
            }
            _trabajador.Cells[_trabajador.Cells.Count - 1].Text = _totalAusenciasMesTrabajador > 0 ? _totalAusenciasMesTrabajador.ToString() : "";
        }
        tblOperadores.Rows[tblOperadores.Rows.Count - 1].Cells[tblOperadores.Rows[0].Cells.Count - 1].Text = _totalAusenciasMesOperadores > 0 ? _totalAusenciasMesOperadores.ToString() : "";
    }

    //private void CargarEmpacadoresOperadores()
    //{
    //    DateTime _inicioMes = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
    //    int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 0;
    //    CalcularDiasHabilesPorSemana(_inicioMes, ref _diasSemana1, ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);
    //    List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Fecha.Year == _inicioMes.Year && cal.Fecha.Month == _inicioMes.Month).ToList();
    //    List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla)
    //        .Where(tra => tra.IdPlanta == 1 && tra.IdRol.HasValue && (tra.IdRol.Value == 1 || tra.IdRol.Value == 2 || tra.IdRol.Value == 5))
    //        .Where(tra => tra.Activo || (tra.FechaDesactivacion >= new DateTime(_inicioMes.Year, _inicioMes.Month, DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month))))
    //        .ToList();
    //    ///// ecabezados
    //    TableRow trEmpacadores = new TableRow { BackColor = Color.FromName("#0f253f"), BorderWidth = new Unit(1) };
    //    TableRow trOperadores = new TableRow { BackColor = Color.FromName("#0f253f"), BorderWidth = new Unit(1) };
    //    TableCell tcEmpacadores = new TableCell { Text = "Empacadores", ForeColor = Color.White, BorderWidth = new Unit(1) };
    //    TableCell tcOperadores = new TableCell { Text = "Operadores", ForeColor = Color.White, BorderWidth = new Unit(1) };
    //    trEmpacadores.Cells.Add(tcEmpacadores);
    //    trOperadores.Cells.Add(tcOperadores);
    //    for (int _dia = 0; _dia < DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1); _dia++)
    //    {
    //        DateTime _diaPorEvaluar = _inicioMes.AddDays(_dia);
    //        if (!_calendario.Any(cal => cal.Fecha.Date == _diaPorEvaluar) || _calendario.Any(cal => cal.Fecha.Date == _diaPorEvaluar && cal.Laborable))
    //            if (_diaPorEvaluar.DayOfWeek > DayOfWeek.Sunday && _diaPorEvaluar.DayOfWeek < DayOfWeek.Saturday)
    //            {
    //                TableCell tcDiaEmpacadores = new TableCell { Text = _diaPorEvaluar.ToString("dd-MMM"), ForeColor = Color.White, BorderWidth = new Unit(1), Wrap = false, HorizontalAlign = HorizontalAlign.Center };
    //                tcDiaEmpacadores.Font.Size = new FontUnit(7);
    //                trEmpacadores.Cells.Add(tcDiaEmpacadores);
    //                TableCell tcDiaOperadores = new TableCell { Text = _diaPorEvaluar.ToString("dd-MMM"), ForeColor = Color.White, BorderWidth = new Unit(1), Wrap = false, HorizontalAlign = HorizontalAlign.Center };
    //                tcDiaOperadores.Font.Size = new FontUnit(7);
    //                trOperadores.Cells.Add(tcDiaOperadores);
    //            }
    //    }
    //    trEmpacadores.Cells.Add(new TableCell { Text = "Total mes", ForeColor = Color.White, BorderWidth = new Unit(1), Wrap = false });
    //    trOperadores.Cells.Add(new TableCell { Text = "Total mes", ForeColor = Color.White, BorderWidth = new Unit(1), Wrap = false });
    //    tblEmpacadores.Rows.Add(trEmpacadores);
    //    tblOperadores.Rows.Add(trOperadores);

    //    foreach (rrhhTrabajador _trabajador in _trabajadores)
    //    {
    //        TableRow trTrabajador = new TableRow { };
    //        TableCell tcTrabajador = new TableCell { Text = _trabajador.Nombre, ToolTip = _trabajador.id.ToString(), BorderWidth = new Unit(1), Wrap = false };
    //        tcTrabajador.Font.Size = new FontUnit(7);
    //        trTrabajador.Cells.Add(tcTrabajador);
    //        for (int _dia = 0; _dia < DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1); _dia++)
    //        {
    //            DateTime _diaPorEvaluar = _inicioMes.AddDays(_dia);
    //            if (!_calendario.Any(cal => cal.Fecha.Date == _diaPorEvaluar) || _calendario.Any(cal => cal.Fecha.Date == _diaPorEvaluar && cal.Laborable))
    //                if (_diaPorEvaluar.DayOfWeek > DayOfWeek.Sunday && _diaPorEvaluar.DayOfWeek < DayOfWeek.Saturday)
    //                {
    //                    TableCell tcDia = new TableCell { Text = "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, EnableViewState = false };
    //                    trTrabajador.Cells.Add(tcDia);
    //                }
    //        }
    //        trTrabajador.Cells.Add(new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, EnableViewState = false });
    //        if(_trabajador.IdRol.Value == 1)
    //            tblEmpacadores.Rows.Add(trTrabajador);
    //        else
    //            tblOperadores.Rows.Add(trTrabajador);
    //    }

    //    TableRow trTotalesEmpacadores = new TableRow { BackColor = Color.FromName("#0f253f"), BorderWidth = new Unit(1) };
    //    TableRow trTotalesOperadores = new TableRow { BackColor = Color.FromName("#0f253f"), BorderWidth = new Unit(1) };
    //    trTotalesEmpacadores.Cells.Add(new TableCell { Text = "Total Dia", ForeColor = Color.White, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false });
    //    trTotalesOperadores.Cells.Add(new TableCell { Text = "Total Dia", ForeColor = Color.White, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false });
    //    for (int _columna = 1; _columna < tblEmpacadores.Rows[0].Cells.Count; _columna++)
    //    {
    //        trTotalesEmpacadores.Cells.Add(new TableCell { ForeColor = Color.White, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, EnableViewState = false });
    //        trTotalesOperadores.Cells.Add(new TableCell { ForeColor = Color.White, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, EnableViewState = false });
    //    }
    //    tblEmpacadores.Rows.Add(trTotalesEmpacadores);
    //    tblOperadores.Rows.Add(trTotalesOperadores);

    //    MostrarAusencias(_trabajadores);
    //}

    private void CalcularDiasHabilesPorSemana(DateTime pInicioMes, ref int _diasSemama1, ref int _diasSemama2, ref int _diasSemama3, ref int _diasSemama4, ref int _diasSemama5)
    {
        //DateTime _ultimoMes = DateTime.Now;
        DateTime _ultimoMes = pInicioMes.AddDays(DateTime.DaysInMonth(pInicioMes.Year, pInicioMes.Month) - 1);
        if (pInicioMes.DayOfWeek <= DayOfWeek.Monday || pInicioMes.DayOfWeek == DayOfWeek.Saturday)
            _diasSemama1 = 5;
        else
            _diasSemama1 = 6 - (int)pInicioMes.DayOfWeek;
        if (_ultimoMes.DayOfWeek < DayOfWeek.Monday)
            _diasSemama5 = 0;
        else if (_ultimoMes.DayOfWeek > DayOfWeek.Friday)
            _diasSemama5 = 5;
        else
            _diasSemama5 = 0 + (int)_ultimoMes.DayOfWeek;
        if (pInicioMes.DayOfWeek == DayOfWeek.Sunday || pInicioMes.DayOfWeek == DayOfWeek.Saturday)
        {
            if (_ultimoMes.Day >= 30)
            {
                _diasSemama5 = 0 + (int)_ultimoMes.DayOfWeek;
            }
            else
                _diasSemama5 = 0;
        }

        DateTime _ultSemana1 = pInicioMes.DayOfWeek == DayOfWeek.Saturday ? pInicioMes.AddDays(2 + _diasSemama1 - 1) : pInicioMes.AddDays(_diasSemama1 - 1);
        DateTime _ultSemana2 = _ultSemana1.AddDays(2 + _diasSemama2);
        DateTime _ultSemana3 = _ultSemana2.AddDays(2 + _diasSemama3);
        DateTime _ultSemana4 = _ultSemana3.AddDays(2 + _diasSemama4);
        DateTime _ultSemana5 = _ultSemana4.AddDays(2 + _diasSemama5);
        List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).OrderByDescending(cal => cal.Fecha).ToList();
        foreach (proCalendario _cal in _calendario)
        {
            if (pInicioMes.Month == _cal.Fecha.Month)
            {
                if (_ultSemana1.CompareTo(_cal.Fecha) >= 0)
                {
                    _diasSemama1 -= 1;
                }
                else if (_ultSemana2.CompareTo(_cal.Fecha) >= 0)
                {
                    _diasSemama2 -= 1;
                }
                else if (_ultSemana3.CompareTo(_cal.Fecha) >= 0)
                {
                    _diasSemama3 -= 1;
                }
                else if (_ultSemana4.CompareTo(_cal.Fecha) >= 0)
                {
                    _diasSemama4 -= 1;
                }
                else if (_ultSemana5.CompareTo(_cal.Fecha) >= 0)
                {
                    _diasSemama5 -= 1;
                }
            }
        }
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {        
        
    }
}