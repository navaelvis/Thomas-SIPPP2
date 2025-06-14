using Datos;
using Datos.General;
using Datos.Ventas;
using Dominio.General;
using Dominio.Ventas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Ventas_MttoCuotas : System.Web.UI.Page
{
    private Conexion conVentor = new Conexion(TipoBaseDatos.MySql);
    
    private int linea = -1;
    private long sumCuotaVolumen = 0;
    private long sumCuotaActivacion = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de cuotas" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conVentor);

            if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\enava", "ZUPLA\\rtorrealba", "ZUPLA\\avilchez", "ZUPLA\\mbracho", "ZUPLA\\kgutierrez", "ZUPLA\\kpaz" }.Contains(User.Identity.Name))
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else if (_usuario != null && _usuario.VenCuotas.Substring(0, 1) == "1")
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
            List<venRuta> _rutas = MetodosRuta.ObtenerTodos(conVentor);
            drpRutas.DataSource = _rutas;
            drpRutas.DataTextField = "codigoruta";
            drpRutas.DataValueField = "codigoruta";
            drpRutas.DataBind();

            drpRutasDesc.DataSource = _rutas;
            drpRutasDesc.DataTextField = "nombreVendedor";
            drpRutasDesc.DataValueField = "nombreVendedor";
            drpRutasDesc.DataBind();

            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;
        }
    }

    protected void drpRutas_SelectedIndexChanged(object sender, EventArgs e)
    {
        drpRutasDesc.SelectedIndex = drpRutas.SelectedIndex;
    }

    protected void drpRutasDesc_SelectedIndexChanged(object sender, EventArgs e)
    {
        drpRutas.SelectedIndex = drpRutasDesc.SelectedIndex;
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        linea = -1;
        sumCuotaVolumen = 0;
        sumCuotaActivacion = 0;
        lblInfo.Text = "";
        
        DataTable tblProductos = conVentor.ObtenerProductos();
        DataTable tblCuotas = conVentor.ObtenerCuotasPorRutaPorMes(drpRutas.SelectedValue.ToString(), txtAno.Text, (drpMes.SelectedIndex + 1).ToString());

        //foreach (DataRow producto in dsVentor.Tables["Productos"].Rows)
        foreach (DataRow producto in tblProductos.Rows)
        {
            //DataView dvCuotasPorProducto = new DataView(dsVentor.Tables["Cuotas"]);
            DataView dvCuotasPorProducto = new DataView(tblCuotas);
            dvCuotasPorProducto.RowFilter = "codiprod = '" + producto[0] + "'";

            producto[2] = dvCuotasPorProducto.Count > 0 && dvCuotasPorProducto[0][3].ToString() != "" ? dvCuotasPorProducto[0][3] : "S/I";
            producto[3] = dvCuotasPorProducto.Count > 0 && dvCuotasPorProducto[0][4] .ToString() != "" ? dvCuotasPorProducto[0][4] : "S/I";
        }

        //grvCuotas.DataSource = dsVentor.Tables["Productos"];
        grvCuotas.DataSource = tblProductos;
        grvCuotas.DataBind();

        foreach (GridViewRow fila in grvCuotas.Rows)
        {
            sumCuotaVolumen += ((TextBox)fila.Cells[3].Controls[1]).Text != "S/I" ? Int32.Parse(((TextBox)fila.Cells[3].Controls[1]).Text) : 0;
            sumCuotaActivacion += ((TextBox)fila.Cells[4].Controls[1]).Text != "S/I" ? Int32.Parse(((TextBox)fila.Cells[4].Controls[1]).Text) : 0;
        }

        lblSumVolumen.Text = sumCuotaVolumen.ToString();
        lblSumActivacion.Text = sumCuotaActivacion.ToString();

        /* para pasar de access a MySql */
        //indicadoresCon.Open();
        //OleDbDataReader reader = new OleDbCommand("select * from cuotas", indicadoresCon).ExecuteReader();
        
        //int cuenta = 0;
        //while (reader.Read())
        //{
        //    MySqlCommand com = new MySqlCommand("", ventorCon);
        //    com.CommandText = "INSERT INTO `zupla`.`cuotas` (`codiRuta`, `codiProd`, `mes`, `cuotaProducto`, `cuotaActivacion`) " +
        //                      "VALUES ( '" + reader[0] + "', " +
        //                               "'" + reader[1] + "', " +
        //                               "'" + reader[2].ToString().Substring(6, 4) + "/" + reader[2].ToString().Substring(3, 2) + "/" + reader[2].ToString().Substring(0, 2) + "', " +
        //                               reader[3] + ", " +
        //                               reader[4] + ");";
        //    com.Connection.Open();
        //    com.ExecuteNonQuery();
        //    com.Connection.Close();

        //    cuenta += 1;
        //}
        //indicadoresCon.Close();
    }

    protected void grvCuotas_RowCreated(object sender, GridViewRowEventArgs e)
    {
        linea += 1;
        e.Row.Cells[0].Text = linea.ToString();
    }

    protected void btnCargar_Click(object sender, EventArgs e)
    {
        try
        {
            foreach (GridViewRow linea in grvCuotas.Rows)
            {
                conVentor.CargarCuotas(((TextBox)linea.Cells[3].Controls[1]).Text != "" && ((TextBox)linea.Cells[3].Controls[1]).Text != "S/I" ? ((TextBox)linea.Cells[3].Controls[1]).Text : "0",
                                       ((TextBox)linea.Cells[4].Controls[1]).Text != "" && ((TextBox)linea.Cells[4].Controls[1]).Text != "S/I" ? ((TextBox)linea.Cells[4].Controls[1]).Text : "0",
                                       linea.Cells[1].Text,
                                       drpRutas.SelectedValue,
                                       txtAno.Text,
                                       (drpMes.SelectedIndex + 1).ToString());
            }
            lblInfo.ForeColor = System.Drawing.Color.Green;
            lblInfo.Text = "Carga de cuotas exitosa.";
        }
        catch (Exception ex)
        {
            lblInfo.ForeColor = System.Drawing.Color.Red;
            lblInfo.Text = "Carga fallida. {" + ex.Message + "}.";
        }
        finally
        {
        }
    }
}