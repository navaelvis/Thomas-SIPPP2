using Datos;
using Datos.General;
using Datos.Ventas;
using Dominio.General;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Ventas_CuotaPorProducto : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private Conexion conVentor = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Cuotas por producto" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.MttoCuotas.Substring(0, 1) == "1")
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

        if (!Page.IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;

            CargarDatos();
        }
    }

    private void CargarDatos()
    {
        DataTable _dt = new DataTable();
        _dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("codiProd"),
            new DataColumn("cuotaProducto"),
            new DataColumn("resultadoProducto"),
            new DataColumn("cuotaActivacion"),
            new DataColumn("resultadoActivacion")
        });

        List<venCuota> _cuotas = MetodosCuota.BuscarParaMes(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, conZupla);
        DataTable tblVentas = txtAno.Text == "2016" && drpMes.SelectedIndex + 1 == 12 ? conVentor.ObtenerVentasPorProductosPorMesSinDV((drpMes.SelectedIndex + 1).ToString(), txtAno.Text) : conVentor.ObtenerVentasPorProductosPorMes((drpMes.SelectedIndex + 1).ToString(), txtAno.Text);
        DataTable tblActivacion = txtAno.Text == "2016" && drpMes.SelectedIndex + 1 == 12 ? conVentor.ObtenerActivacionPorMesSinDV(txtAno.Text, (drpMes.SelectedIndex + 1).ToString()) : conVentor.ObtenerActivacionPorMes(txtAno.Text, (drpMes.SelectedIndex + 1).ToString());

        DataView dvVentasPorProducto = new DataView(tblVentas);
        DataView dvActivacionPorProducto = new DataView(tblActivacion);

        foreach (venCuota _cuota in _cuotas)
        {
            dvVentasPorProducto.RowFilter = "Prod = '" + _cuota.CodiProd + "'";
            dvActivacionPorProducto.RowFilter = "codiProd = '" + _cuota.CodiProd + "'";

            int _sumaVentas = 0;
            foreach (DataRowView _linea in dvVentasPorProducto)
            {
                _sumaVentas += int.Parse(_linea[5].ToString());
            }

            int _sumaActivacion = 0;
            foreach (DataRowView _linea in dvActivacionPorProducto)
            {
                _sumaActivacion += int.Parse(_linea[1].ToString());
            }

            if (_cuota.CuotaProducto > 0 || _cuota.CuotaActivacion > 0 || _sumaVentas > 0 || _sumaActivacion > 0)
                _dt.Rows.Add(
                    _cuota.CodiProd,
                    _cuota.CuotaProducto.ToString().PadLeft(6, ' '),
                    _sumaVentas.ToString().PadLeft(6, ' '),
                    _cuota.CuotaActivacion.ToString().PadLeft(6, ' '),
                    _sumaActivacion.ToString().PadLeft(6, ' '));
        }

        grvCuotaPorProducto.DataSource = _dt;
        grvCuotaPorProducto.DataBind();
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }

    protected void txtAno_TextChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }
}