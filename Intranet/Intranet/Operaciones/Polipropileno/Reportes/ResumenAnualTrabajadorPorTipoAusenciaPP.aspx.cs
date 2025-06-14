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

public partial class Operaciones_Polipropileno_Reportes_ResumenAnualTrabajadorPorTipoAusenciaPP : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte anual de ausencias por trabajador PP" });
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

        if (!IsPostBack)
        {
            DateTime hoy = DateTime.Now;

            txtAno.Text = hoy.Year.ToString();
        }
        CargarLeyendaTiposAusencia();
        CrearPlantilla();
        CargarDatos(new DateTime(int.Parse(txtAno.Text), 1, 1));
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

    private void CrearPlantilla()
    {
        List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla)
            .Where(tra => tra.IdPlanta == 4)
            .Where(tra => tra.Activo || (tra.FechaDesactivacion.HasValue && tra.FechaDesactivacion.Value.Year >= new DateTime(int.Parse(txtAno.Text), 12, 31).Year))
            .OrderBy(tra => tra.Nombre).ToList();
        foreach (rrhhTrabajador _trabajador in _trabajadores)
        {
            TableRow trTrabajador = new TableRow { };
            trTrabajador.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = _trabajador.Nombre, ToolTip = _trabajador.id.ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false }
                /*,
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }*/
            });
            tblResumen.Rows.Add(trTrabajador);
        }
    }

    private void CargarDatos(DateTime pFecha)
    {
        tblResumen.Rows[0].Cells[1].Text = "Año " + pFecha.Year.ToString();
        int[,] _ausenciasPorTrabajador = new int[tblResumen.Rows.Count, 14];
        //pFecha = pFecha.AddMonths(-1);
        List<rrhhAusencia> _ausencias = MetodosAusencia.BuscarPorAnoPlanta(pFecha.Year, 4, conZupla);
        
        for (int i = 3; i < tblResumen.Rows.Count; i++)
        {
            for (int j = 1; j <= 12; j++)
            {
                _ausenciasPorTrabajador[i, j] = _ausencias.Where(aus => aus.IdTrabajador.ToString() == tblResumen.Rows[i].Cells[0].ToolTip &&
                                                                               aus.Fecha.Month.ToString() == tblResumen.Rows[1].Cells[j].ToolTip).Count();
                int _reposoMedico = _ausencias.Count(aus => aus.IdTrabajador.ToString() == tblResumen.Rows[i].Cells[0].ToolTip &&
                                                            aus.Fecha.Month.ToString() == tblResumen.Rows[1].Cells[j].ToolTip &&
                                                            aus.IdTipoAusencia == 2);
                int _consultaMedica = _ausencias.Count(aus => aus.IdTrabajador.ToString() == tblResumen.Rows[i].Cells[0].ToolTip &&
                                                             aus.Fecha.Month.ToString() == tblResumen.Rows[1].Cells[j].ToolTip &&
                                                             aus.IdTipoAusencia == 7);
                int _permiso = _ausencias.Count(aus => aus.IdTrabajador.ToString() == tblResumen.Rows[i].Cells[0].ToolTip &&
                                                       aus.Fecha.Month.ToString() == tblResumen.Rows[1].Cells[j].ToolTip &&
                                                       aus.IdTipoAusencia == 6);
                int _injustificada = _ausencias.Count(aus => aus.IdTrabajador.ToString() == tblResumen.Rows[i].Cells[0].ToolTip &&
                                                             aus.Fecha.Month.ToString() == tblResumen.Rows[1].Cells[j].ToolTip &&
                                                             aus.IdTipoAusencia == 5);
                //tblResumen.Rows[i].Cells[j].Text = _ausenciasPorTrabajador[i, j] > 0 ? string.Format("{0:n0}", _ausenciasPorTrabajador[i, j]) : "";
                tblResumen.Rows[i].Cells.Add(new TableCell { Text = _reposoMedico > 0 ? _reposoMedico.ToString() : "",
                                                             BackColor = _reposoMedico > 0 ? AsignarColorCeldaPorTipoAusencia(2) : Color.Transparent,
                                                             BorderWidth = new Unit(1),
                                                             HorizontalAlign = HorizontalAlign.Center });
                tblResumen.Rows[i].Cells.Add(new TableCell { Text = _consultaMedica > 0 ? _consultaMedica.ToString() : "",
                                                             BackColor = _consultaMedica > 0 ? AsignarColorCeldaPorTipoAusencia(7) : Color.Transparent,
                                                             BorderWidth = new Unit(1),
                                                             HorizontalAlign = HorizontalAlign.Center });
                tblResumen.Rows[i].Cells.Add(new TableCell { Text = _permiso > 0 ? _permiso.ToString() : "",
                                                             BackColor = _permiso > 0 ? AsignarColorCeldaPorTipoAusencia(6) : Color.Transparent,
                                                             BorderWidth = new Unit(1),
                                                             HorizontalAlign = HorizontalAlign.Center });
                tblResumen.Rows[i].Cells.Add(new TableCell { Text = _injustificada > 0 ? _injustificada.ToString() : "",
                                                             BackColor = _injustificada > 0 ? AsignarColorCeldaPorTipoAusencia(5) : Color.Transparent,
                                                             BorderWidth = new Unit(1),
                                                             HorizontalAlign = HorizontalAlign.Center });
            }
            tblResumen.Rows[i].Cells.Add(new TableCell
            {
                Text = "",
                BorderWidth = new Unit(1),
                HorizontalAlign = HorizontalAlign.Center
            });
        }

        int[] _ausenciasPorMes = new int[13];
        int _ausenciasAno = 0;
        for (int i = 2; i < tblResumen.Rows.Count; i++)
        {
            for (int j = 1; j <= 12; j++)
            {
                _ausenciasPorTrabajador[i, 13] += _ausenciasPorTrabajador[i, j];
                _ausenciasPorMes[j] += _ausenciasPorTrabajador[i, j];
                _ausenciasAno += _ausenciasPorTrabajador[i, j];
            }

            //tblResumen.Rows[i].Cells[13].Text = _ausenciasPorTrabajador[i, 13] > 0 ? string.Format("{0:n0}", _ausenciasPorTrabajador[i, 13]) : "";
        }

        TableRow trTotalPorMes = new TableRow { BackColor = Color.FromName("#00b0f0") };
        trTotalPorMes.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Total horas", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _ausenciasPorMes[1] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[1]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
            new TableCell { Text = _ausenciasPorMes[2] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[2]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
            new TableCell { Text = _ausenciasPorMes[3] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[3]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
            new TableCell { Text = _ausenciasPorMes[4] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[4]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
            new TableCell { Text = _ausenciasPorMes[5] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[5]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
            new TableCell { Text = _ausenciasPorMes[6] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[6]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
            new TableCell { Text = _ausenciasPorMes[7] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[7]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
            new TableCell { Text = _ausenciasPorMes[8] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[8]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
            new TableCell { Text = _ausenciasPorMes[9] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[9]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
            new TableCell { Text = _ausenciasPorMes[10] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[10]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
            new TableCell { Text = _ausenciasPorMes[11] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[11]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
            new TableCell { Text = _ausenciasPorMes[12] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[12]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, ColumnSpan = 4 },
            new TableCell { Text = _ausenciasAno > 0 ? string.Format("{0:n0}", _ausenciasAno) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
        });
        tblResumen.Rows.Add(trTotalPorMes);
    }
}