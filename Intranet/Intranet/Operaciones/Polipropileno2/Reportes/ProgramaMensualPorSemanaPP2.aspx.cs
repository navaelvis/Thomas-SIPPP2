using Aplicacion.Produccion;
using Datos;
using Datos.General;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Polipropileno2_Reportes_ProgramaMensualPorSemanaPP2 : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Programa de producción semanal de PP2" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ReportesPP2.Substring(0, 1) == "1")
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

            CargarPlantilla();
            CargarDatos();
        }
    }

    private void TotalizarTabla()
    {
        decimal[] _totalSemana = new decimal[7];

        for (int i = 1; i < tblResumen.Rows.Count - 1; i++)
        {
            decimal _totalProducto = 0;
            for (int j = 1; j <= 5; j++)
            {
                decimal _totalSemanaProducto = 0;
                decimal.TryParse(tblResumen.Rows[i].Cells[j].Text, out _totalSemanaProducto);

                _totalProducto += _totalSemanaProducto;
                _totalSemana[j] += _totalSemanaProducto;
                _totalSemana[6] += _totalSemanaProducto;
            }
            tblResumen.Rows[i].Cells[6].Text = _totalProducto > 0 ? string.Format("{0:n0}", _totalProducto) : "";
        }

        tblResumen.Rows[tblResumen.Rows.Count - 1].Cells[1].Text = _totalSemana[1] > 0 ? string.Format("{0:n0}", _totalSemana[1]) : "";
        tblResumen.Rows[tblResumen.Rows.Count - 1].Cells[2].Text = _totalSemana[2] > 0 ? string.Format("{0:n0}", _totalSemana[2]) : "";
        tblResumen.Rows[tblResumen.Rows.Count - 1].Cells[3].Text = _totalSemana[3] > 0 ? string.Format("{0:n0}", _totalSemana[3]) : "";
        tblResumen.Rows[tblResumen.Rows.Count - 1].Cells[4].Text = _totalSemana[4] > 0 ? string.Format("{0:n0}", _totalSemana[4]) : "";
        tblResumen.Rows[tblResumen.Rows.Count - 1].Cells[5].Text = _totalSemana[5] > 0 ? string.Format("{0:n0}", _totalSemana[5]) : "";
        tblResumen.Rows[tblResumen.Rows.Count - 1].Cells[6].Text = _totalSemana[6] > 0 ? string.Format("{0:n0}", _totalSemana[6]) : "";
    }

    private void CargarDatos()
    {
        List<proProgramaProduccionDiaria> _programaDiarioEnMes = MetodosProgramaProduccionDiaria.BuscarPorMesAnoPlanta(drpMes.SelectedIndex + 1, int.Parse(txtAno.Text), 5, conZupla);

        DateTime _inicioMes = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
        int _diasSemana1 = 0;
        int _diasSemana2 = 5;
        int _diasSemana3 = 5;
        int _diasSemana4 = 5;
        int _diasSemana5 = 0;
        ServicioProCalendario.CalcularDiasHabilesPorSemana(_inicioMes, ref _diasSemana1,
            ref _diasSemana2, ref _diasSemana3, ref _diasSemana4, ref _diasSemana5);

        tblResumen.Rows[0].Cells[1].Text = _diasSemana1 > 0 ? "Semana 1<br />" + "(" + _diasSemana1.ToString() + " dias)" : "Semana 1<br />(0 dias)";
        tblResumen.Rows[0].Cells[2].Text = _diasSemana2 > 0 ? "Semana 2<br />" + "(" + _diasSemana2.ToString() + " dias)" : "Semana 2<br />(0 dias)";
        tblResumen.Rows[0].Cells[3].Text = _diasSemana3 > 0 ? "Semana 3<br />" + "(" + _diasSemana3.ToString() + " dias)" : "Semana 3<br />(0 dias)";
        tblResumen.Rows[0].Cells[4].Text = _diasSemana4 > 0 ? "Semana 4<br />" + "(" + _diasSemana4.ToString() + " dias)" : "Semana 4<br />(0 dias)";
        tblResumen.Rows[0].Cells[5].Text = _diasSemana5 > 0 ? "Semana 5<br />" + "(" + _diasSemana5.ToString() + " dias)" : "Semana 5<br />(0 dias)";

        while (_inicioMes.DayOfWeek == DayOfWeek.Sunday || _inicioMes.DayOfWeek == DayOfWeek.Saturday)
            _inicioMes = _inicioMes.AddDays(1);

        DateTime _dia1Semana1 = _inicioMes;
        DateTime _dia1Semana2 = _dia1Semana1.AddDays(7 - (int)_inicioMes.DayOfWeek + 1);
        DateTime _dia1Semana3 = _dia1Semana2.AddDays(7);//.AddDays(-(int)_inicioMes.DayOfWeek);
        DateTime _dia1Semana4 = _dia1Semana3.AddDays(7);//.AddDays(-(int)_inicioMes.DayOfWeek);
        DateTime _dia1Semana5 = _dia1Semana4.AddDays(7);//.AddDays(-(int)_inicioMes.DayOfWeek);

        for (int linea = 1; linea < tblResumen.Rows.Count; linea++)
        {
            tblResumen.Rows[linea].Cells[1].Text = _programaDiarioEnMes.Count(pro => pro.IdProducto.ToString() == tblResumen.Rows[linea].Cells[0].ToolTip &&
                                                                                     pro.Fecha.Date >= _dia1Semana1.Date && pro.Fecha.Date < _dia1Semana2.Date) > 0 ?
                                                   string.Format("{0:n0}", _programaDiarioEnMes.Where(pro => pro.IdProducto.ToString() == tblResumen.Rows[linea].Cells[0].ToolTip &&
                                                                                     pro.Fecha.Date >= _dia1Semana1.Date && pro.Fecha.Date < _dia1Semana2.Date)
                                                                                     .Sum(pro => pro.Cajas)) : "";
            tblResumen.Rows[linea].Cells[2].Text = _programaDiarioEnMes.Count(pro => pro.IdProducto.ToString() == tblResumen.Rows[linea].Cells[0].ToolTip &&
                                                                                     pro.Fecha.Date >= _dia1Semana2.Date && pro.Fecha.Date < _dia1Semana3.Date) > 0 ?
                                                   string.Format("{0:n0}", _programaDiarioEnMes.Where(pro => pro.IdProducto.ToString() == tblResumen.Rows[linea].Cells[0].ToolTip &&
                                                                                     pro.Fecha.Date >= _dia1Semana2.Date && pro.Fecha.Date < _dia1Semana3.Date)
                                                                                     .Sum(pro => pro.Cajas)) : "";
            tblResumen.Rows[linea].Cells[3].Text = _programaDiarioEnMes.Count(pro => pro.IdProducto.ToString() == tblResumen.Rows[linea].Cells[0].ToolTip &&
                                                                                     pro.Fecha.Date >= _dia1Semana3.Date && pro.Fecha.Date < _dia1Semana4.Date) > 0 ?
                                                   string.Format("{0:n0}", _programaDiarioEnMes.Where(pro => pro.IdProducto.ToString() == tblResumen.Rows[linea].Cells[0].ToolTip &&
                                                                                     pro.Fecha.Date >= _dia1Semana3.Date && pro.Fecha.Date < _dia1Semana4.Date)
                                                                                     .Sum(pro => pro.Cajas)) : "";
            tblResumen.Rows[linea].Cells[4].Text = _programaDiarioEnMes.Count(pro => pro.IdProducto.ToString() == tblResumen.Rows[linea].Cells[0].ToolTip &&
                                                                                     pro.Fecha.Date >= _dia1Semana4.Date && pro.Fecha.Date < _dia1Semana5.Date) > 0 ?
                                                   string.Format("{0:n0}", _programaDiarioEnMes.Where(pro => pro.IdProducto.ToString() == tblResumen.Rows[linea].Cells[0].ToolTip &&
                                                                                     pro.Fecha.Date >= _dia1Semana4.Date && pro.Fecha.Date < _dia1Semana5.Date)
                                                                                     .Sum(pro => pro.Cajas)) : "";
            tblResumen.Rows[linea].Cells[5].Text = _programaDiarioEnMes.Count(pro => pro.IdProducto.ToString() == tblResumen.Rows[linea].Cells[0].ToolTip &&
                                                                                     pro.Fecha.Date >= _dia1Semana5.Date) > 0 ?
                                                   string.Format("{0:n0}", _programaDiarioEnMes.Where(pro => pro.IdProducto.ToString() == tblResumen.Rows[linea].Cells[0].ToolTip &&
                                                                                     pro.Fecha.Date >= _dia1Semana5.Date)
                                                                                     .Sum(pro => pro.Cajas)) : "";
        }

        TotalizarTabla();
    }

    private void CargarPlantilla()
    {
        //// encabezado de la tblResumen
        TableRow trEncabezado = new TableRow { BackColor = Color.FromArgb(23, 55, 93) };
        trEncabezado.ForeColor = Color.White;
        trEncabezado.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Producto", HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1), BorderColor = Color.Black },
            new TableCell { Text = "Semana 1", HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1), BorderColor = Color.Black },
            new TableCell { Text = "Semana 2", HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1), BorderColor = Color.Black },
            new TableCell { Text = "Semana 3", HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1), BorderColor = Color.Black },
            new TableCell { Text = "Semana 4", HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1), BorderColor = Color.Black },
            new TableCell { Text = "Semana 5", HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1), BorderColor = Color.Black },
            new TableCell { Text = "Total", HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1), BorderColor = Color.Black }
        });
        tblResumen.Rows.Add(trEncabezado);

        List<int> _idsMaquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 5).Select(maq => maq.Id).ToList();
        List<int> _idsProductosEnMaquinas = MetodosMaquinaProducto.BuscarPorIdsMaquina(_idsMaquinasEnPlanta, conZupla)
            .Select(maqPro => maqPro.IdProducto).Distinct().ToList();
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).Where(pro => _idsProductosEnMaquinas.Contains(pro.Id)).ToList();

        foreach (proProducto _producto in _productos)
        {
            TableRow trProducto = new TableRow { };
            trProducto.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = _producto.Descripcion, ToolTip = _producto.Id.ToString(), HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) }
            });
            tblResumen.Rows.Add(trProducto);
        }

        //// totales de la tblResumen
        TableRow trTotales = new TableRow { BackColor = Color.FromArgb(141, 180, 227) };
        trTotales.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Total", HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
            new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
            new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
            new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
            new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
            new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
            new TableCell { HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) }
        });
        tblResumen.Rows.Add(trTotales);
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {
        CargarPlantilla();
        CargarDatos();
    }
}