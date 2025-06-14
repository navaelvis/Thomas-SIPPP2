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
using System.Web.UI.DataVisualization.Charting;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Reportes_ComportamientoProduccionDiaria : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte comportamiento de producción diaria de PS" });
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

        CargarPlantillaDias();
        if(!IsPostBack)
            CargarDatos(hoy);
    }

    private void CargarDatos(DateTime pFecha)
    {
        //graComportamientoProduccionDiaria.Series.Add("producido");
        //graComportamientoProduccionDiaria.Series["producido"].ChartType = SeriesChartType.Line;
        //graComportamientoProduccionDiaria.Series.Add("programado");
        //graComportamientoProduccionDiaria.Series["programado"].ChartType = SeriesChartType.Line;
        
        List<proProduccion> _produccionDelMes = MetodosProduccion.BuscarPorMesPlanta((Mes)pFecha.Month, pFecha.Year, 1, conZupla);
        List<proProgramaProduccionMensual> _programaDelMes = MetodosProgramaProduccionMensual.BuscarPorMesAnoPlanta(pFecha.Month, pFecha.Year, 1, conZupla);

        for (int j = 1; j < tblProduccionDiaria.Rows[0].Cells.Count; j++)
        {
            decimal _programado = _programaDelMes.Sum(pro => (pro.CajasSemana1.HasValue ? pro.CajasSemana1.Value : 0) +
                                                             (pro.CajasSemana2.HasValue ? pro.CajasSemana2.Value : 0) +
                                                             (pro.CajasSemana3.HasValue ? pro.CajasSemana3.Value : 0) +
                                                             (pro.CajasSemana4.HasValue ? pro.CajasSemana4.Value : 0) +
                                                             (pro.CajasSemana5.HasValue ? pro.CajasSemana5.Value : 0)) /
                                  (tblProduccionDiaria.Rows[0].Cells.Count - 1);
            tblProduccionDiaria.Rows[1].Cells[j].Text = string.Format("{0:n0}", _programado);

            if (_produccionDelMes.Any(pro => pro.Fecha.ToString("dd-MMM") == tblProduccionDiaria.Rows[0].Cells[j].Text))
            {
                decimal _producido = _produccionDelMes.Where(pro => pro.Fecha.ToString("dd-MMM") == tblProduccionDiaria.Rows[0].Cells[j].Text)
                                                      .Sum(pro => pro.CajasBulto);
                tblProduccionDiaria.Rows[2].Cells[j].Text = string.Format("{0:n0}", _producido);
                tblProduccionDiaria.Rows[3].Cells[j].Text = string.Format("{0:n0}", _producido - _programado);

                ////// alimenta la gráfica
                //graComportamientoProduccionDiaria.Series["producido"].Points.AddXY(tblProduccionDiaria.Rows[0].Cells[j].Text, _producido);
                //graComportamientoProduccionDiaria.Series["programado"].Points.AddXY(tblProduccionDiaria.Rows[0].Cells[j].Text, _programado);
            }
            else
            {
                tblProduccionDiaria.Rows[2].Cells[j].Text = "";
                tblProduccionDiaria.Rows[3].Cells[j].Text = "";

                ////// alimenta la gráfica
                //graComportamientoProduccionDiaria.Series["programado"].Points.AddXY(tblProduccionDiaria.Rows[0].Cells[j].Text, _programado);
            }
        }
    }

    private void CargarPlantillaDias()
    {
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

        TableRow tr = new TableRow { };
        tr.Cells.Add(new TableCell { });
        TableRow trProgramadas = new TableRow { };
        trProgramadas.Cells.Add(new TableCell { Text = "Cajas programadas", BorderWidth = new Unit(1) });
        TableRow trFabricadas = new TableRow { };
        trFabricadas.Cells.Add(new TableCell { Text = "Cajas fabricadas", BorderWidth = new Unit(1) });
        TableRow trDiferencia = new TableRow { BackColor = Color.FromArgb(221, 217, 195) };
        trDiferencia.Cells.Add(new TableCell { Text = "Diferenca", BorderWidth = new Unit(1) });
        for (int _dia = 0; _dia < DateTime.DaysInMonth(_periodoSeleccionado.Year, _periodoSeleccionado.Month); _dia++)
        {
            DateTime _diaPorEvaluar = _periodoSeleccionado.AddDays(_dia);
            if (!_calendario.Any(cal => cal.Fecha.Date == _diaPorEvaluar) || _calendario.Any(cal => cal.Fecha.Date == _diaPorEvaluar && cal.Laborable))
                if (_diaPorEvaluar.DayOfWeek > DayOfWeek.Sunday && _diaPorEvaluar.DayOfWeek < DayOfWeek.Saturday)
                {
                    TableCell tcDia = new TableCell { Text = _diaPorEvaluar.ToString("dd-MMM"), BackColor = Color.FromName("#00b0f0"), BorderWidth = new Unit(1), Wrap = false, HorizontalAlign = HorizontalAlign.Center };
                    tr.Cells.Add(tcDia);
                    trProgramadas.Cells.Add(new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center });
                    trFabricadas.Cells.Add(new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center });
                    trDiferencia.Cells.Add(new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center });
                }
        }

        tblProduccionDiaria.Rows.Add(tr);
        tblProduccionDiaria.Rows.Add(trProgramadas);
        tblProduccionDiaria.Rows.Add(trFabricadas);
        tblProduccionDiaria.Rows.Add(trDiferencia);
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {
        CargarDatos(new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1));
    }
}