using Datos;
using Datos.General;
using Datos.Mantenimiento;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.General;
using Dominio.Mantenimiento;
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

public partial class Mantenimiento_Ausencias_ResumenAusenciasMtto : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Resumen mensual de ausencias de Mantenimiento" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ManAusencias.Substring(0, 1) == "1")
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

            CargarTrabajadores();
            CargarLeyendaTiposAusencia();
        }
    }

    private void CargarLeyendaTiposAusencia()
    {
        TableRow tr = new TableRow { };
        List<proTipoAusencia> _tiposAusencia = MetodosTipoAusencia.ObtenerTodos(conZupla);
        foreach (proTipoAusencia _tipo in _tiposAusencia)
        {
            TableCell tcTipoCodigo = new TableCell { Text = _tipo.CodigoTipoAusencia };
            TableCell tcTipoColor = new TableCell { Text = "&nbsp;&nbsp;&nbsp;" };
            AsignarColorCeldaPorTipoAusencia(tcTipoColor, _tipo.Id);
            tr.Cells.Add(tcTipoCodigo);
            tr.Cells.Add(tcTipoColor);
            tr.Cells.Add(new TableCell { Width = new Unit(50) });
        }
        tblTiposAusencia.Rows.Add(tr);
    }

    private void MostrarAusencias(List<rrhhTrabajador> pTrabajadores)
    {
        List<manAusencia> _ausencias = MetodosAusenciaMantenimiento.BuscarPorMes(drpMes.SelectedIndex + 1, int.Parse(txtAno.Text), conZupla);
        List<proTipoAusencia> _tipoAusencia = MetodosTipoAusencia.ObtenerTodos(conZupla);

        int _totalAusenciasMesEmpacadores = 0;
        int[] _totalAusenciasDia = new int[tblTrabajadores.Rows[0].Cells.Count];
        foreach (TableRow _trabajador in tblTrabajadores.Rows)
        {
            int _totalAusenciasMesTrabajador = 0;
            //if (pTrabajadores.Any(tra => tra.id.ToString() == _trabajador.Cells[0].ToolTip))
            if (_ausencias.Any(aus => aus.IdTrabajador.ToString() == _trabajador.Cells[0].ToolTip))
            {
                for (int _dia = 1; _dia < tblTrabajadores.Rows[0].Cells.Count; _dia++)
                {
                    if (_ausencias.Any(aus => aus.Fecha.ToString("dd") == tblTrabajadores.Rows[0].Cells[_dia].Text.Substring(0, 2) &&
                                              aus.IdTrabajador.ToString() == _trabajador.Cells[0].ToolTip))
                    {
                        _trabajador.Cells[_dia].Text = "1";
                        if (_ausencias.Any(aus => aus.Fecha.ToString("dd") == tblTrabajadores.Rows[0].Cells[_dia].Text.Substring(0, 2) &&
                                                 aus.IdTrabajador.ToString() == _trabajador.Cells[0].ToolTip &&
                                                 aus.IdTipoAusencia.HasValue))
                        {
                            AsignarColorCeldaPorTipoAusencia(_trabajador.Cells[_dia], _ausencias.Where(aus => aus.Fecha.ToString("dd") == tblTrabajadores.Rows[0].Cells[_dia].Text.Substring(0, 2) &&
                                                                                                       aus.IdTrabajador.ToString() == _trabajador.Cells[0].ToolTip &&
                                                                                                       aus.IdTipoAusencia.HasValue)
                                                                                                .Select(aus => aus.IdTipoAusencia.Value)
                                                                                                .Single());
                        }
                        _totalAusenciasDia[_dia] += 1;
                        _totalAusenciasMesTrabajador += 1;
                        _totalAusenciasMesEmpacadores += 1;
                    }
                    tblTrabajadores.Rows[tblTrabajadores.Rows.Count - 1].Cells[_dia].Text = _totalAusenciasDia[_dia] > 0 ? _totalAusenciasDia[_dia].ToString() : "";
                }
                _trabajador.Cells[_trabajador.Cells.Count - 1].Text = _totalAusenciasMesTrabajador > 0 ? _totalAusenciasMesTrabajador.ToString() : "";
            }
        }
        tblTrabajadores.Rows[tblTrabajadores.Rows.Count - 1].Cells[tblTrabajadores.Rows[0].Cells.Count - 1].Text = _totalAusenciasMesEmpacadores > 0 ? _totalAusenciasMesEmpacadores.ToString() : "";
    }

    private void AsignarColorCeldaPorTipoAusencia(TableCell pCelda, int pIdTipoAusencia)
    {
        switch (pIdTipoAusencia)
        {
            case 2:
                pCelda.BackColor = Color.Orange;
                break;
            case 3:
                pCelda.BackColor = Color.FromName("#8db4e2");
                break;
            case 4:
                pCelda.BackColor = Color.LightCyan;
                break;
            case 5:
                pCelda.BackColor = Color.FromName("#c5be97");
                break;
            case 6:
                pCelda.BackColor = Color.LightGreen;
                break;
            case 7:
                pCelda.BackColor = Color.Pink;
                break;
            default:
                pCelda.BackColor = Color.Transparent;
                break;
        }
    }

    private void CargarTrabajadores()
    {
        DateTime _inicioMes = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
        int _diasSemana1 = 0; int _diasSemana2 = 5; int _diasSemana3 = 5; int _diasSemana4 = 5; int _diasSemana5 = 0;
        CalcularDiasHabilesPorSemana(_inicioMes, ref _diasSemana1, ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);
        List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Fecha.Year == _inicioMes.Year && cal.Fecha.Month == _inicioMes.Month).ToList();
        List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla)
            .Where(tra => tra.Departamento.ToLower() == "mantenimiento")
            .Where(tra => tra.Activo || (tra.FechaDesactivacion >= new DateTime(_inicioMes.Year, _inicioMes.Month, DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month))))
            .ToList();
        ///// ecabezados
        TableRow trTrabajadores = new TableRow { BackColor = Color.FromName("#0f253f"), BorderWidth = new Unit(1) };
        TableCell tcEmpacadores = new TableCell { Text = "Trabajadores", ForeColor = Color.White, BorderWidth = new Unit(1) };
        trTrabajadores.Cells.Add(tcEmpacadores);
        for (int _dia = 0; _dia < DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1); _dia++)
        {
            DateTime _diaPorEvaluar = _inicioMes.AddDays(_dia);
            if (!_calendario.Any(cal => cal.Fecha.Date == _diaPorEvaluar) || _calendario.Any(cal => cal.Fecha.Date == _diaPorEvaluar && cal.Laborable))
                if (_diaPorEvaluar.DayOfWeek > DayOfWeek.Sunday && _diaPorEvaluar.DayOfWeek < DayOfWeek.Saturday)
                {
                    TableCell tcDiaTrabajadores = new TableCell { Text = _diaPorEvaluar.ToString("dd-MMM"), ForeColor = Color.White, BorderWidth = new Unit(1), Wrap = false, HorizontalAlign = HorizontalAlign.Center };
                    tcDiaTrabajadores.Font.Size = new FontUnit(7);
                    trTrabajadores.Cells.Add(tcDiaTrabajadores);
                }
        }
        trTrabajadores.Cells.Add(new TableCell { Text = "Total mes", ForeColor = Color.White, BorderWidth = new Unit(1), Wrap = false });
        tblTrabajadores.Rows.Add(trTrabajadores);

        foreach (rrhhTrabajador _trabajador in _trabajadores)
        {
            TableRow trTrabajador = new TableRow { };
            TableCell tcTrabajador = new TableCell { Text = _trabajador.Nombre, ToolTip = _trabajador.id.ToString(), BorderWidth = new Unit(1), Wrap = false };
            tcTrabajador.Font.Size = new FontUnit(7);
            trTrabajador.Cells.Add(tcTrabajador);
            for (int _dia = 0; _dia < DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1); _dia++)
            {
                DateTime _diaPorEvaluar = _inicioMes.AddDays(_dia);
                if (!_calendario.Any(cal => cal.Fecha.Date == _diaPorEvaluar) || _calendario.Any(cal => cal.Fecha.Date == _diaPorEvaluar && cal.Laborable))
                    if (_diaPorEvaluar.DayOfWeek > DayOfWeek.Sunday && _diaPorEvaluar.DayOfWeek < DayOfWeek.Saturday)
                    {
                        TableCell tcDia = new TableCell { Text = "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, EnableViewState = false };
                        trTrabajador.Cells.Add(tcDia);
                    }
            }
            trTrabajador.Cells.Add(new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, EnableViewState = false });
            tblTrabajadores.Rows.Add(trTrabajador);
        }

        TableRow trTotalesTrabajadores = new TableRow { BackColor = Color.FromName("#0f253f"), BorderWidth = new Unit(1) };
        trTotalesTrabajadores.Cells.Add(new TableCell { Text = "Total Dia", ForeColor = Color.White, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false });
        for (int _columna = 1; _columna < tblTrabajadores.Rows[0].Cells.Count; _columna++)
        {
            trTotalesTrabajadores.Cells.Add(new TableCell { ForeColor = Color.White, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, EnableViewState = false });
        }
        tblTrabajadores.Rows.Add(trTotalesTrabajadores);

        MostrarAusencias(_trabajadores);
    }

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
        CargarTrabajadores();
        CargarLeyendaTiposAusencia();
    }
}