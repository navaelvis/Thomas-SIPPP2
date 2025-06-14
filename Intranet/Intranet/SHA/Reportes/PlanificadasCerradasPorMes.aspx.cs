using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.SHA;
using Dominio.General;
using Dominio.Produccion;
using Dominio.SHA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class SHA_Reportes_PlanificadasCerradasPorMes : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SHA";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Acciones planificadas y/o cerradas por mes" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.SgcAccion.Substring(0, 1) == "1")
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

        if (!Page.IsPostBack)
        {
            DateTime _hoy = DateTime.Today;
            txtAno.Text = _hoy.Year.ToString();
            drpMes.SelectedIndex = _hoy.Month - 1;
        }
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Acciones planificadas y/o cerradas por mes" });
        divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >" + drpMes.SelectedItem.Text + " de " + txtAno.Text + "</p><br />" });

        Table tblReporte = new Table { CellSpacing = 0 };
        tblReporte.Font.Size = new FontUnit(10);
        TableRow _tr1 = new TableRow { };
        _tr1.Cells.AddRange(
            new TableCell[]
            {
                new TableCell { Text = "N° de acción", Width = new Unit(100) },
                new TableCell { Text = "Referencia", Width = new Unit(300) },
                new TableCell { Text = "Fecha de<br />detección", Width = new Unit(100), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Fecha en<br />desarrollo", Width = new Unit(100), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Fecha de<br />cierre", Width = new Unit(100), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "Tiempo de<br />atención", Width = new Unit(100), HorizontalAlign = HorizontalAlign.Center }
            });
        TableRow _tr2 = new TableRow { };
        _tr2.Cells.AddRange(
            new TableCell[]
            {
                new TableCell { Text = "<hr />", ColumnSpan = 6 }
            });
        tblReporte.Rows.Add(_tr1);
        tblReporte.Rows.Add(_tr2);
        divReporte.Controls.Add(tblReporte);

        DateTime _desde = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
        //DateTime _hasta = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1));
        DateTime _hasta = drpMes.SelectedIndex >= 11 ? new DateTime(int.Parse(txtAno.Text) + 1, 1, 1) : new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 2, 1);
        _hasta = _hasta.AddSeconds(-1);
        List<shaAccionSHA> _acciones = MetodosAccionSHA.ObtenerTodos(conZupla)
            .Where(acc => acc.IdEstadoAccion != 5 &&
                          ((acc.FechaEnDesarrollo >= _desde && acc.FechaEnDesarrollo <= _hasta)
                          ||
                          (acc.FechaCierre >= _desde && acc.FechaCierre <= _hasta))
            ).ToList();

        int _cantidadEnDesarrollo = 0;
        int _cantidadCerrada = 0;
        decimal _cantidadAtendida = 0;
        decimal _sumaDiasDeAtencion = 0;        

        foreach (shaAccionSHA _accion in _acciones)
        {
            int _diasDeAtencion = 0;
            if (_accion.FechaCierre.HasValue)
            {
                List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla)
                    .Where(cal => cal.Fecha <= _accion.FechaCierre && !cal.Laborable).ToList();
                DateTime _fecha = _accion.Fecha;

                while (_accion.FechaCierre.Value.Subtract(_fecha).Days != 0)
                {
                    _fecha = _fecha.AddDays(1);
                    if ((_fecha.DayOfWeek != DayOfWeek.Saturday && _fecha.DayOfWeek != DayOfWeek.Sunday) &&
                        !_calendario.Any(cal => cal.Fecha == _fecha))
                        _diasDeAtencion++;
                }
            }

            TableRow _trAccion = new TableRow { };
            _trAccion.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = _accion.NumeroReporte },
                new TableCell { Text = _accion.Referencia },
                new TableCell { Text = _accion.Fecha.ToShortDateString(), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = _accion.FechaEnDesarrollo.HasValue ? _accion.FechaEnDesarrollo.Value.ToShortDateString() : "", HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = _accion.FechaCierre.HasValue ? _accion.FechaCierre.Value.ToShortDateString() : "", HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = _accion.FechaCierre.HasValue ? _diasDeAtencion.ToString() : "", HorizontalAlign = HorizontalAlign.Center }
                //new TableCell { Text = _accion.FechaEnDesarrollo.HasValue && _accion.FechaCierre.HasValue ? _accion.FechaCierre.Value.Subtract(_accion.FechaEnDesarrollo.Value).Days.ToString() : "", HorizontalAlign = HorizontalAlign.Center }
            });

            tblReporte.Rows.Add(_trAccion);

            _cantidadEnDesarrollo += _accion.FechaEnDesarrollo.HasValue && (_accion.FechaEnDesarrollo.Value >= _desde && _accion.FechaEnDesarrollo.Value <= _hasta) ?
                1 : 0;
            _cantidadCerrada += _accion.FechaCierre.HasValue && (_accion.FechaCierre.Value >= _desde && _accion.FechaCierre.Value <= _hasta) ?
                1 : 0;
            _cantidadAtendida += _accion.FechaCierre.HasValue ? 1 : 0;

            
            _sumaDiasDeAtencion += _accion.FechaCierre.HasValue ? _diasDeAtencion : 0;
        }

        TableRow _tr = new TableRow { };
        _tr.Cells.Add(new TableCell { Text = "<hr />", ColumnSpan = 6 });
        tblReporte.Rows.Add(_tr);

        TableRow _trTotales = new TableRow { };
        _trTotales.Cells.AddRange(new TableCell[]
            {
                new TableCell { },
                new TableCell { },
                new TableCell { },
                new TableCell { Text = _cantidadEnDesarrollo.ToString(), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = _cantidadCerrada.ToString(), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = _cantidadAtendida > 0 ? string.Format("{0:n2}", _sumaDiasDeAtencion / _cantidadAtendida) : "", HorizontalAlign = HorizontalAlign.Center },
            }
            );
        tblReporte.Rows.Add(_trTotales);
    }
}