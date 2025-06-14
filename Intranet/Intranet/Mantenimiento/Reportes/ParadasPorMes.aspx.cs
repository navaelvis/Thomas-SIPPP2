using Aplicacion.Produccion;
using Datos;
using Datos.General;
using Dominio.General;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.DTOs.Operaciones;
using Transversal.Enums;

public partial class Mantenimiento_Reportes_ParadasPorMes : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mantenimiento";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Paradas por mes" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ManAusencias.Substring(0, 1) == "1")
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
            txtAno.Text = DateTime.Now.Year.ToString();
            drpMes.SelectedIndex = DateTime.Now.Month - 1;
        }
        else
        {
            CargarDatos();
        }
        lblInfo.Text = "";
    }

    private void CargarDatos()
    {
        DateTime _fechaDesde = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
        DateTime _fechaHasta = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1));

        List<DTOParadaParaMantenimiento> _paradasDelMes = ServicioProProduccionParada.ParadasPorMes(_fechaDesde, _fechaHasta);
        foreach (DTOParadaParaMantenimiento _parada in _paradasDelMes.OrderBy(par => par.Planta).ThenBy(par => par.Fecha).ThenBy(par => par.HoraParada))
        {
            TableRow _tr = new TableRow { };
            _tr.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = _parada.Planta, HorizontalAlign = HorizontalAlign.Center, BorderColor = Color.Black, BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) },
                new TableCell { Text = _parada.Fecha.ToShortDateString(), HorizontalAlign = HorizontalAlign.Center, BorderColor = Color.Black, BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) },
                new TableCell { Text = _parada.Maquina, HorizontalAlign = HorizontalAlign.Center, BorderColor = Color.Black, BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) },
                new TableCell { Text = _parada.CausaParada, HorizontalAlign = HorizontalAlign.Center, BorderColor = Color.Black, BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) },
                new TableCell { Text = _parada.HoraParada.HasValue ? _parada.HoraParada.Value.ToString("HH:mm").PadLeft(5, '0') : "", HorizontalAlign = HorizontalAlign.Center, BorderColor = Color.Black, BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) },
                new TableCell { Text = _parada.TiempoParada.ToString(), HorizontalAlign = HorizontalAlign.Center, BorderColor = Color.Black, BorderStyle = BorderStyle.Groove, BorderWidth = new Unit(1) }
            });

            tblReporte.Rows.Add(_tr);
        }
    }
}