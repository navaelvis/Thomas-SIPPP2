using Aplicacion.Inventario;
using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.DTOs.Inventario;
using Transversal.Enums;

public partial class Inventario_MateriaPrima_Requisicion_RequisicionPS : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Requisición de materia prima PS" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvMateriaPrimaRequisicion.Substring(0, 1) == "1")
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
            new DataColumn("estibas"),
            new DataColumn("sacos"),
            new DataColumn("idMovimientoMateriaPrima"),
            new DataColumn("cantidad"),
            new DataColumn("numeroDeLote"),
            new DataColumn("cubigBag")
        });

        if (!Page.IsPostBack)
        {
            txtFecha.Text = DateTime.Now.ToShortDateString();
            drpTurno.DataSource = MetodosTurno.ObtenerTodos(conZupla);
            drpTurno.DataTextField = "codigoTurno";
            drpTurno.DataValueField = "id";
            drpTurno.DataBind();
            drpTurno.Items.Insert(0, new ListItem { Text = "...", Value = "0" });
            drpTurno.BackColor = Color.Orange;

            drpOperador.DataSource = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.IdPlanta == 1 && (tra.IdRol == 2 || tra.IdRol == 4)).ToList();
            drpOperador.DataTextField = "nombre";
            drpOperador.DataValueField = "id";
            drpOperador.DataBind();
            drpOperador.Items.Insert(0, new ListItem("Seleccione..."));
            drpOperador.BackColor = Color.Orange;
        }

        lblInfo.Text = "";
    }

    protected void btnTipoMateriaPrima_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow _linea in grvRequisicionDetalle.Rows)
        {
            if (((LinkButton)_linea.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text ||
                (!((LinkButton)_linea.Cells[0].Controls[1]).Visible && ((DropDownList)_linea.Cells[0].Controls[3]).SelectedIndex <= 0))
                continue;

            dt.Rows.Add(
                ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip : ((DropDownList)grvRequisicionDetalle.Rows[grvRequisicionDetalle.Rows.Count - 1].Cells[0].Controls[3]).SelectedValue,
                ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).Text : ((DropDownList)grvRequisicionDetalle.Rows[grvRequisicionDetalle.Rows.Count - 1].Cells[0].Controls[3]).SelectedItem.Text,
                ((TextBox)_linea.Cells[1].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[1].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[2].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[2].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[3].Controls[1]).ToolTip != "" ? ((TextBox)_linea.Cells[3].Controls[1]).ToolTip : null,
                ((TextBox)_linea.Cells[3].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[3].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[4].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[4].Controls[1]).Text : null
            );
        }
        grvRequisicionDetalle.DataSource = dt;
        grvRequisicionDetalle.DataBind();
    }

    protected void drpTipoMateriaPrima_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void txtFecha_TextChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }

    protected void drpTurno_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpTurno.SelectedIndex > 0)
        {
            drpTurno.BackColor = Color.Transparent;
            if (drpOperador.SelectedIndex > 0)
                CargarDatos();
        }
        else
            drpTurno.BackColor = Color.Orange;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para enviar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.InvRequisicion.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        try
        {
            List<DTOMateriaPrimaRequisicionDetalle> _materiaPrimaRequisicionDetallesNuevos = new List<DTOMateriaPrimaRequisicionDetalle>();
            List<DTOMateriaPrimaRequisicionDetalle> _materiaPrimaRequisicionDetalles = new List<DTOMateriaPrimaRequisicionDetalle>();

            foreach (GridViewRow _linea in grvRequisicionDetalle.Rows)
            {
                if (((TextBox)_linea.Cells[3].Controls[1]).ToolTip == "")
                {
                    _materiaPrimaRequisicionDetallesNuevos.Add(new DTOMateriaPrimaRequisicionDetalle
                    {
                        IdTipoMateriaPrima = ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? int.Parse(((LinkButton)_linea.Cells[0].Controls[1]).ToolTip) : int.Parse(((DropDownList)_linea.Cells[0].Controls[3]).SelectedValue),
                        DescripcionTipoMateriaPrima = ((LinkButton)_linea.Cells[0].Controls[1]).Text,
                        Estibas = ((TextBox)_linea.Cells[1].Controls[1]).Text != "" ? decimal.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text) : 0,
                        Sacos = ((TextBox)_linea.Cells[2].Controls[1]).Text != "" ? decimal.Parse(((TextBox)_linea.Cells[2].Controls[1]).Text) : 0,
                        Cantidad = decimal.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text),
                        NumeroDeLote = ((TextBox)_linea.Cells[4].Controls[1]).Text
                    });
                }
                else
                {
                    _materiaPrimaRequisicionDetalles.Add(new DTOMateriaPrimaRequisicionDetalle
                    {
                        idMovimientoMateriaPrima = int.Parse(((TextBox)_linea.Cells[3].Controls[1]).ToolTip),
                        IdTipoMateriaPrima = ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? int.Parse(((LinkButton)_linea.Cells[0].Controls[1]).ToolTip) : int.Parse(((DropDownList)_linea.Cells[0].Controls[3]).SelectedValue),
                        DescripcionTipoMateriaPrima = ((LinkButton)_linea.Cells[0].Controls[1]).Text,
                        Estibas = ((TextBox)_linea.Cells[1].Controls[1]).Text != "" ? decimal.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text) : 0,
                        Sacos = ((TextBox)_linea.Cells[2].Controls[1]).Text != "" ? decimal.Parse(((TextBox)_linea.Cells[2].Controls[1]).Text) : 0,
                        Cantidad = decimal.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text),
                        NumeroDeLote = ((TextBox)_linea.Cells[4].Controls[1]).Text
                    });
                }

            }
            ServicioInvMateriaPrima.GenerarRequisicionMateriaPrima(DateTime.Parse(txtFecha.Text), int.Parse(drpTurno.SelectedValue), int.Parse(drpOperador.SelectedValue), 1, _materiaPrimaRequisicionDetallesNuevos, 6, User.Identity.Name.Split('\\').ElementAt(1), false);
            ServicioInvMateriaPrima.ActualizarRequisicionMateriaPrima(DateTime.Parse(txtFecha.Text), int.Parse(drpTurno.SelectedValue), int.Parse(drpOperador.SelectedValue), 1, _materiaPrimaRequisicionDetalles, 6, User.Identity.Name.Split('\\').ElementAt(1), false);

            lblInfo.Text = "Registro insertado con éxito.";
            lblInfo.ForeColor = Color.Green;
        }
        catch (Exception exp)
        {
            if (exp.Message.Contains("Duplicate"))
            {
                lblInfo.Text = exp.Message;
                lblInfo.ForeColor = Color.Red;
            }
            else
            {
                lblInfo.Text = exp.Message;
                lblInfo.ForeColor = Color.Red;
            }
        }
    }

    protected void btnAgregarProducto_Click(object sender, EventArgs e)
    {
        if (grvRequisicionDetalle.Rows.Count > 0 &&
            ((DropDownList)grvRequisicionDetalle.Rows[grvRequisicionDetalle.Rows.Count - 1].Cells[0].Controls[3]).Visible &&
            ((DropDownList)grvRequisicionDetalle.Rows[grvRequisicionDetalle.Rows.Count - 1].Cells[0].Controls[3]).SelectedIndex <= 0)
            return;

        foreach (GridViewRow _linea in grvRequisicionDetalle.Rows)
        {
            dt.Rows.Add(
                ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip : ((DropDownList)grvRequisicionDetalle.Rows[grvRequisicionDetalle.Rows.Count - 1].Cells[0].Controls[3]).SelectedValue,
                ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).Text : ((DropDownList)grvRequisicionDetalle.Rows[grvRequisicionDetalle.Rows.Count - 1].Cells[0].Controls[3]).SelectedItem.Text,
                ((TextBox)_linea.Cells[1].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[1].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[2].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[2].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[3].Controls[1]).ToolTip != "" ? ((TextBox)_linea.Cells[3].Controls[1]).ToolTip : null,
                ((TextBox)_linea.Cells[3].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[3].Controls[1]).Text : null,
                ((TextBox)_linea.Cells[4].Controls[1]).Text != "" ? ((TextBox)_linea.Cells[4].Controls[1]).Text : null
                );
        }
        dt.Rows.Add(null, null, null, null, null, null);

        grvRequisicionDetalle.DataSource = dt;
        grvRequisicionDetalle.DataBind();
    }

    protected void grvRequisicionDetalle_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        List<invTipoMateriaPrima> _tiposMateriaPrima = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
        List<invLote> _lotes = MetodosLote.ObtenerTodos(conZupla);

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (((LinkButton)e.Row.Cells[0].Controls[1]).ToolTip == "")
            {
                ((LinkButton)e.Row.Cells[0].Controls[1]).Visible = false;
                ((DropDownList)e.Row.Cells[0].Controls[3]).Visible = true;

                foreach (invTipoMateriaPrima _tipo in _tiposMateriaPrima)
                {
                    ((DropDownList)e.Row.Cells[0].Controls[3]).Items.Add(
                        new ListItem
                        {
                            Text = _tipo.Descripcion,
                            Value = _tipo.Id.ToString()
                        });
                }
                ((DropDownList)e.Row.Cells[0].Controls[3]).Items.Insert(0, "Seleccione...");
            }
            else
            {
                ((LinkButton)e.Row.Cells[0].Controls[1]).Visible = true;
                ((DropDownList)e.Row.Cells[0].Controls[3]).Visible = false;
            }
        }
    }

    protected void drpOperador_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpOperador.SelectedIndex > 0)
        {
            drpOperador.BackColor = Color.Transparent;
            if (drpOperador.SelectedIndex > 0)
                CargarDatos();
        }
        else
            drpOperador.BackColor = Color.Orange;
    }

    private void CargarDatos()
    {
        if (txtFecha.Text == "" || drpTurno.SelectedIndex <= 0)
            return;

        invRequisicionMateriaPrima _requisicionMateriaPrima = MetodosRequisicionMateriaPrima.BuscarRequisicionMateriaPrimaPorFechaTurnoPlanta(DateTime.Parse(txtFecha.Text), int.Parse(drpTurno.SelectedValue), 1, conZupla);
        List<invRequisicionMateriaPrimaDetalle> _requisicionMateriaPrimaDetalle = _requisicionMateriaPrima != null ?
            MetodosRequisicionMateriaPrimaDetalle.BuscarPorRequisicion(_requisicionMateriaPrima.Id, conZupla) :
            new List<invRequisicionMateriaPrimaDetalle>();
        List<invMovimientoMateriaPrima> _movimientos = MetodosMovimientoMateriaPrima.BuscarPorIdsMovimientoMateriaPrima(_requisicionMateriaPrimaDetalle.Select(reqDet => reqDet.IdMovimiento).ToList(), conZupla);
        List<invTipoMateriaPrima> _tiposMateriaPrima = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
        List<invLote> _lotes = MetodosLote.ObtenerTodos(conZupla);
        lblId.Text = _requisicionMateriaPrima != null ? _requisicionMateriaPrima.Id.ToString() : "";

        foreach (invMovimientoMateriaPrima _movimiento in _movimientos)
        {
            dt.Rows.Add(
                _movimiento.IdTipoMateriaPrima,
                _tiposMateriaPrima.Where(tip => tip.Id == _movimiento.IdTipoMateriaPrima).Single().Descripcion,
                _movimiento.Estibas,
                _movimiento.Sacos,
                _movimiento.Id,
                _movimiento.Cantidad,
                _lotes.Where(lot => lot.Id == _movimiento.IdLote).Single().NumeroLote
                );
        }
        grvRequisicionDetalle.DataSource = dt;
        grvRequisicionDetalle.DataBind();
    }

    protected void txtEstibas_TextChanged(object sender, EventArgs e)
    {
        decimal _estibas = 0;

        if (decimal.TryParse(((TextBox)sender).Text, out _estibas) && _estibas != 0)
        {
            GridViewRow _linea = (GridViewRow)((TextBox)sender).Parent.Parent;
            invTipoMateriaPrima _tipoMateriaPrima = new invTipoMateriaPrima();

            if (((LinkButton)_linea.Cells[0].Controls[1]).Visible == true)
                _tipoMateriaPrima = MetodosTipoMateriaPrima.Buscar(int.Parse(((LinkButton)_linea.Cells[0].Controls[1]).ToolTip), conZupla);
            else if (((DropDownList)_linea.Cells[0].Controls[3]).Visible == true)
                _tipoMateriaPrima = MetodosTipoMateriaPrima.Buscar(int.Parse(((DropDownList)_linea.Cells[0].Controls[3]).SelectedValue), conZupla);

            if (_tipoMateriaPrima.Id == 10)
            {
                
            }
            else
            {
                ((TextBox)_linea.Cells[2].Controls[1]).Text = (_tipoMateriaPrima.SacosPorEstiba * _estibas).ToString();
                ((TextBox)_linea.Cells[3].Controls[1]).Text = (_tipoMateriaPrima.PesoPorEstiba * _estibas).ToString();
            }
        }
    }

    protected void txtSacos_TextChanged(object sender, EventArgs e)
    {
        decimal _sacos = 0;

        if (decimal.TryParse(((TextBox)sender).Text, out _sacos) && _sacos != 0)
        {
            GridViewRow _linea = (GridViewRow)((TextBox)sender).Parent.Parent;
            invTipoMateriaPrima _tipoMateriaPrima = new invTipoMateriaPrima();

            if (((LinkButton)_linea.Cells[0].Controls[1]).Visible == true)
                _tipoMateriaPrima = MetodosTipoMateriaPrima.Buscar(int.Parse(((LinkButton)_linea.Cells[0].Controls[1]).ToolTip), conZupla);
            else if (((DropDownList)_linea.Cells[0].Controls[3]).Visible == true)
                _tipoMateriaPrima = MetodosTipoMateriaPrima.Buscar(int.Parse(((DropDownList)_linea.Cells[0].Controls[3]).SelectedValue), conZupla);

            if (_tipoMateriaPrima.Id == 10)
            {
                ((TextBox)_linea.Cells[1].Controls[1]).Text = "";
                ((TextBox)_linea.Cells[3].Controls[1]).Text = (_sacos * _tipoMateriaPrima.PesoPorSaco).ToString();
            }
            else
            {
                ((TextBox)_linea.Cells[1].Controls[1]).Text = (_sacos / _tipoMateriaPrima.SacosPorEstiba).ToString();
                ((TextBox)_linea.Cells[3].Controls[1]).Text = (_sacos / _tipoMateriaPrima.SacosPorEstiba * _tipoMateriaPrima.PesoPorEstiba).ToString();
            }
        }
    }
}