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

public partial class Operaciones_Polipropileno2_Reportes_ResumenAnualTrabajadorPP2 : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte anual de ausencuias por trabajador de PP2" });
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

        if (!IsPostBack)
        {
            DateTime hoy = DateTime.Now;

            txtAno.Text = hoy.Year.ToString();
        }
        CrearPlantilla();
        CargarDatos(new DateTime(int.Parse(txtAno.Text), 1, 1));
    }

    private void CrearPlantilla()
    {
        List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla)
            .Where(tra => tra.IdPlanta == 5)
            .Where(tra => tra.Activo || (tra.FechaDesactivacion.HasValue && tra.FechaDesactivacion.Value.Year >= new DateTime(int.Parse(txtAno.Text), 12, 31).Year))
            .OrderBy(tra => tra.Nombre).ToList();
        foreach (rrhhTrabajador _trabajador in _trabajadores)
        {
            TableRow trTrabajador = new TableRow { };
            trTrabajador.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = _trabajador.Nombre, ToolTip = _trabajador.id.ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center, Wrap = false },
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
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
            });
            tblResumen.Rows.Add(trTrabajador);
        }
    }

    private void CargarDatos(DateTime pFecha)
    {
        tblResumen.Rows[0].Cells[1].Text = "Año " + pFecha.Year.ToString();
        int[,] _ausenciasPorTrabajador = new int[tblResumen.Rows.Count, 14];
        //pFecha = pFecha.AddMonths(-1);
        List<rrhhAusencia> _ausencias = MetodosAusencia.BuscarPorAnoPlanta(pFecha.Year, 5, conZupla);
        
        for (int i = 2; i < tblResumen.Rows.Count; i++)
        {
            for (int j = 1; j <= 12; j++)
            {
                //if (_ausencias.Any(aus => aus.IdTipoAusencia.ToString() == tblResumen.Rows[i].Cells[0].ToolTip && aus.Fecha.Month.ToString() == tblResumen.Rows[1].Cells[j].ToolTip))
                //{
                _ausenciasPorTrabajador[i, j] = _ausencias.Where(aus => aus.IdTrabajador.ToString() == tblResumen.Rows[i].Cells[0].ToolTip &&
                                                                               aus.Fecha.Month.ToString() == tblResumen.Rows[1].Cells[j].ToolTip).Count();
                tblResumen.Rows[i].Cells[j].Text = _ausenciasPorTrabajador[i, j] > 0 ? string.Format("{0:n0}", _ausenciasPorTrabajador[i, j]) : "";
                //}
            }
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

            tblResumen.Rows[i].Cells[13].Text = _ausenciasPorTrabajador[i, 13] > 0 ? string.Format("{0:n0}", _ausenciasPorTrabajador[i, 13]) : "";
        }

        TableRow trTotalPorMes = new TableRow { BackColor = Color.FromName("#00b0f0") };
        trTotalPorMes.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Total horas", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _ausenciasPorMes[1] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[1]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _ausenciasPorMes[2] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[2]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _ausenciasPorMes[3] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[3]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _ausenciasPorMes[4] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[4]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _ausenciasPorMes[5] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[5]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _ausenciasPorMes[6] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[6]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _ausenciasPorMes[7] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[7]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _ausenciasPorMes[8] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[8]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _ausenciasPorMes[9] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[9]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _ausenciasPorMes[10] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[10]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _ausenciasPorMes[11] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[11]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _ausenciasPorMes[12] > 0 ? string.Format("{0:n0}", _ausenciasPorMes[12]) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { Text = _ausenciasAno > 0 ? string.Format("{0:n0}", _ausenciasAno) : "", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
        });
        tblResumen.Rows.Add(trTotalPorMes);
    }
}