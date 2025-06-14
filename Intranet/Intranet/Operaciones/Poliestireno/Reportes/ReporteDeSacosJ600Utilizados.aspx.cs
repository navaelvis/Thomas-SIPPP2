using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Datos.ProduccionTemporal;
using Dominio.General;
using Dominio.Inventario;
using Dominio.Produccion;
using Dominio.ProduccionTemporal;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Reportes_ReporteDeSacosJ600Utilizados : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Producción de PS";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Sacos utilizadas" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProduccionPS.Substring(0, 1) == "1")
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
            txtHasta.Text = _hoy.ToShortDateString();
            txtDesde.Text = _hoy.ToShortDateString(); //_hoy.AddDays(-1 * ((int)_hoy.DayOfWeek - 1)).ToShortDateString();
        }
    }

    protected void btnGenerarReporte_Click(object sender, EventArgs e)
    {
        DateTime _desde = DateTime.Parse(txtDesde.Text);
        DateTime _hasta = DateTime.Parse(txtHasta.Text);

        List<proProduccionTemporal> _produccionesTemporal = MetodosProduccionTemporal.BuscarPorRangoDeFechasPlanta(
            _desde, _hasta, 1, conZupla);
        List<proTurno> _turnos = MetodosTurno.ObtenerTodos(conZupla);
        List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
        List<proLoteJ600> _lotesJ600 = MetodosLoteJ600.ObtenerTodos(conZupla);

        divReporte.Controls.Add(new LiteralControl { Text = "<b>Zuliana de Plásticos, C.A.</b><br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "Reporte de sacos de J600 utilizados<br />" });
        divReporte.Controls.Add(new LiteralControl { Text = "<p style=\"font-size: 13px;\" >Desde: " + txtDesde.Text + " - Hasta: " + txtHasta.Text + "</p><br />" });

        Table tblDetalles = new Table { CellSpacing = 0 };
        TableRow _trCabeceraDeDetalle = new TableRow { };
        _trCabeceraDeDetalle.Font.Bold = true;
        _trCabeceraDeDetalle.Font.Size = new FontUnit(10);
        _trCabeceraDeDetalle.Style.Add("border-bottom-style", "double");
        _trCabeceraDeDetalle.Style.Add("border-bottom-width", "1px");
        _trCabeceraDeDetalle.Cells.AddRange(new TableCell[]
        {
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(100) },
                new TableCell { Text = "Fecha", HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(100) },
                new TableCell { Text = "Turno", HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(100) },
                new TableCell { Text = "Máquina", HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(100) },
                new TableCell { Text = "Sacos", HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(100) },
                new TableCell { Text = "Lotes utilizados", HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(100) },
        });
        tblDetalles.Rows.Add(_trCabeceraDeDetalle);
        divReporte.Controls.Add(tblDetalles);

        decimal _sacosUtilizados = 0;
        bool _sombrearLinea = true;
        foreach (proProduccionTemporal _produccionTemporal in _produccionesTemporal
            .Where(pro => pro.SacosDeJ600.HasValue))
        {
            _sacosUtilizados += _produccionTemporal.SacosDeJ600.Value;

            TableRow _trDetalle = new TableRow { };
            _trDetalle.BackColor = _sombrearLinea ? Color.LightGray : Color.Transparent;
            _sombrearLinea = !_sombrearLinea;
            _trDetalle.Font.Size = new FontUnit(10);
            _trDetalle.Cells.Add(new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Center });
            _trDetalle.Cells.Add(new TableCell
            {
                Text = _produccionTemporal.Fecha.ToShortDateString(),
                HorizontalAlign = HorizontalAlign.Center
            });
            _trDetalle.Cells.Add(new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Center });
            _trDetalle.Cells.Add(new TableCell
            {
                Text = _turnos.First(tur => tur.Id == _produccionTemporal.IdTurno).CodigoTurno,
                HorizontalAlign = HorizontalAlign.Center
            });
            _trDetalle.Cells.Add(new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Center });
            _trDetalle.Cells.Add(new TableCell
            {
                Text = _maquinas.First(maq => maq.Id == _produccionTemporal.IdMaquina).Nombre,
                HorizontalAlign = HorizontalAlign.Center
            });
            _trDetalle.Cells.Add(new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Center });
            _trDetalle.Cells.Add(new TableCell
            {
                Text = _produccionTemporal.SacosDeJ600.Value.ToString(),
                HorizontalAlign = HorizontalAlign.Center
            });
            _trDetalle.Cells.Add(new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Center });
            TableCell _tcLotesJ600 = new TableCell { HorizontalAlign = HorizontalAlign.Center };
            foreach (proLoteJ600 _loteJ600 in _lotesJ600.Where(pro => pro.IdProduccionTemporal == _produccionTemporal.Id))
            {
                _tcLotesJ600.Text += (_tcLotesJ600.Text != "" ? ", " : "") + _loteJ600.CodigoLote;
            }
            _trDetalle.Cells.Add(_tcLotesJ600);
            tblDetalles.Rows.Add(_trDetalle);
        }

        TableRow _trPieDePaginaDeDetalle = new TableRow { };
        _trPieDePaginaDeDetalle.Font.Bold = true;
        _trPieDePaginaDeDetalle.Font.Size = new FontUnit(10);
        _trPieDePaginaDeDetalle.Style.Add("border-bottom-style", "double");
        _trPieDePaginaDeDetalle.Style.Add("border-bottom-width", "1px");
        _trPieDePaginaDeDetalle.Style.Add("border-top-style", "double");
        _trPieDePaginaDeDetalle.Style.Add("border-top-width", "1px");
        _trPieDePaginaDeDetalle.Cells.AddRange(new TableCell[]
        {
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(100) },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(100) },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(100) },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(100) },
                new TableCell { Text = _sacosUtilizados.ToString(), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(100) },
                new TableCell { Text = "", HorizontalAlign = HorizontalAlign.Left, Width = new Unit(100) },
        });
        tblDetalles.Rows.Add(_trPieDePaginaDeDetalle);
    }
}