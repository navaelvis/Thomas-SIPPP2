using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.General;
using Dominio.Inventario;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_MateriaPrima_AsociarMateriaPrima : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Asociar Materia prima a produicción" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvArticuloTipoMateriaPrima.Substring(0, 1) == "1")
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

        dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idTipoMateriaPrima"),
            new DataColumn("codigoTipoMateriaPrima"),
            new DataColumn("idMateriaPrima"),
            new DataColumn("codigoMateriaPrima")
        });

        if (!IsPostBack)
        {
            List<proMateriaPrima> _materias = MetodosMateriaPrima.ObtenerTodos(conZupla);
            List<invTipoMateriaPrima> _tiposMateria = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
            foreach (invMateriaPrimaTipoMateriaPrima _tipo in MetodosMateriaPrimaTipoMateriaPrima.ObtenerTodos(conZupla))
                dt.Rows.Add(
                    _tipo.IdTipoMateriaPrima,
                    _tiposMateria.Where(tip => tip.Id == _tipo.IdTipoMateriaPrima).Single().CodigoTipoMateriaPrima,
                    _tipo.IdMateriaPrima,
                    _materias.Where(mat => mat.Id == _tipo.IdMateriaPrima).Single().CodigoMateriaPrima
                    );
            grvTipoMateriaPrima.DataSource = dt;
            grvTipoMateriaPrima.DataBind();
        }
    }

    protected void grvTipoMateriaPrima_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header ||
            e.Row.RowType == DataControlRowType.Footer)
            return;

        foreach (invTipoMateriaPrima _tipo in MetodosTipoMateriaPrima.ObtenerTodos(conZupla))
            ((DropDownList)e.Row.Cells[0].Controls[1]).Items.Add(new ListItem { Text = _tipo.CodigoTipoMateriaPrima, Value = _tipo.Id.ToString() });
        ((DropDownList)e.Row.Cells[0].Controls[1]).Items.Insert(0, "Seleccione...");
        ((DropDownList)e.Row.Cells[0].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[0].Controls[1]).Items.IndexOf(
            ((DropDownList)e.Row.Cells[0].Controls[1]).Items.FindByValue(((Label)e.Row.Cells[0].Controls[3]).Text));

        foreach (proMateriaPrima _materiaPrima in MetodosMateriaPrima.ObtenerTodos(conZupla))
            ((DropDownList)e.Row.Cells[1].Controls[1]).Items.Add(new ListItem { Text = _materiaPrima.CodigoMateriaPrima, Value = _materiaPrima.Id.ToString() });
        ((DropDownList)e.Row.Cells[1].Controls[1]).Items.Insert(0, "Seleccione...");
        ((DropDownList)e.Row.Cells[1].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[1].Controls[1]).Items.IndexOf(
            ((DropDownList)e.Row.Cells[1].Controls[1]).Items.FindByValue(((Label)e.Row.Cells[1].Controls[3]).Text));
    }

    protected void btnAgregarTipoProducto_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow _linea in grvTipoMateriaPrima.Rows)
            dt.Rows.Add(
                ((DropDownList)_linea.Cells[0].Controls[1]).SelectedValue,
                ((DropDownList)_linea.Cells[0].Controls[1]).SelectedItem.Text,
                ((DropDownList)_linea.Cells[1].Controls[1]).SelectedValue,
                ((DropDownList)_linea.Cells[1].Controls[1]).SelectedItem.Text
                );
        dt.Rows.Add(null, null);
        grvTipoMateriaPrima.DataSource = dt;
        grvTipoMateriaPrima.DataBind();
    }

    protected void drpTipoMateriaPrima_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridViewRow _linea = (GridViewRow)((Control)((DropDownList)sender).Parent).Parent;
        if (((DropDownList)_linea.Cells[0].Controls[1]).SelectedIndex <= 0 ||
            ((DropDownList)_linea.Cells[1].Controls[1]).SelectedIndex <= 0)
            return;

        invMateriaPrimaTipoMateriaPrima _asociado = MetodosMateriaPrimaTipoMateriaPrima.BuscarPorIdTipoMateriaPrima(int.Parse(((DropDownList)_linea.Cells[0].Controls[1]).SelectedValue), conZupla);
        if (_asociado == null)
        {
            _asociado = new invMateriaPrimaTipoMateriaPrima
            {
                IdTipoMateriaPrima = int.Parse(((DropDownList)_linea.Cells[0].Controls[1]).SelectedValue),
                IdMateriaPrima = int.Parse(((DropDownList)_linea.Cells[1].Controls[1]).SelectedValue)
            };

            if(MetodosMateriaPrimaTipoMateriaPrima.Insertar(_asociado, conZupla))
            {
                lblError.Text = "Registro ingresado con éxito.";
                lblError.ForeColor = System.Drawing.Color.Green;
            }
        }
        else
        {
            _asociado.IdMateriaPrima = int.Parse(((DropDownList)_linea.Cells[1].Controls[1]).SelectedValue);
            if (MetodosMateriaPrimaTipoMateriaPrima.Actualizar(_asociado, conZupla))
            {
                lblError.Text = "Registro actualizado con éxito.";
                lblError.ForeColor = System.Drawing.Color.Green;
            }
        }
    }
}