using Aplicacion.Inventario;
using Datos;
using Datos.General;
using Datos.Inventario;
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

public partial class Inventario_Transferencias_CrearTransferencia : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Transferencias entre almacenes" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvTransferencia.Substring(0, 1) == "1")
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

        if (drpAlmacenOrigen.SelectedIndex > 0)
            Session.Add("DTOArticuloExistencia", ServicioInvArticulo.ObtenerExistenciasEnAlmacen(int.Parse(drpAlmacenOrigen.SelectedValue)));
        else if(Session["DTOArticuloExistencia"] != null)
            Session.Remove("DTOArticuloExistencia");

        if (!Page.IsPostBack)
        {
            txtFecha.Text = DateTime.Now.ToShortDateString();
            List<invAlmacen> _almacenes = MetodosAlmacen.ObtenerTodos(conZupla);

            drpAlmacenOrigen.DataSource = _almacenes;
            drpAlmacenOrigen.DataTextField = "codigoAlmacen";
            drpAlmacenOrigen.DataValueField = "id";
            drpAlmacenOrigen.DataBind();
            drpAlmacenOrigen.Items.Insert(0, new ListItem { Text = "", Value = "0" });

            drpAlmacenDestino.DataSource = _almacenes;
            drpAlmacenDestino.DataTextField = "codigoAlmacen";
            drpAlmacenDestino.DataValueField = "id";
            drpAlmacenDestino.DataBind();
            drpAlmacenDestino.Items.Insert(0, new ListItem { Text = "", Value = "0" });
        }
    }
    
    protected void btnCodigoArticulo_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idArticulo"),
            new DataColumn("codigoArticulo"),
            new DataColumn("descripcion"),
            new DataColumn("disponible"),
            new DataColumn("cantidad"),
            new DataColumn("numeroDeLote")
        });
        foreach (GridViewRow _articulo in grvTransferenciaDetalle.Rows)
        {
            if (_articulo.Cells[0].Controls[1].Visible &&
                ((LinkButton)sender).Text != ((LinkButton)_articulo.Cells[0].Controls[1]).Text)
                dt.Rows.Add(
                    _articulo.Cells[0].Controls[1].Visible ? ((LinkButton)_articulo.Cells[0].Controls[1]).ToolTip : ((DropDownList)_articulo.Cells[0].Controls[3]).SelectedValue,
                    _articulo.Cells[0].Controls[1].Visible ? ((LinkButton)_articulo.Cells[0].Controls[1]).Text : ((DropDownList)_articulo.Cells[0].Controls[3]).SelectedItem.Text,
                    _articulo.Cells[1].Text != "&nbsp:" ? _articulo.Cells[1].Text : null,
                    _articulo.Cells[2].Text != "&nbsp;" ? _articulo.Cells[2].Text : null,
                    _articulo.Cells[3].Controls[1].Visible ? ((Label)_articulo.Cells[3].Controls[1]).Text : ((TextBox)_articulo.Cells[3].Controls[3]).Text,
                    _articulo.Cells[4].Controls[1].Visible ? ((Label)_articulo.Cells[4].Controls[1]).Text : ((TextBox)_articulo.Cells[4].Controls[3]).Text
                    );
        }
        grvTransferenciaDetalle.DataSource = dt;
        grvTransferenciaDetalle.DataBind();

        for (int i = 0; i < grvTransferenciaDetalle.Rows.Count - 1; i++)
        {
            ((DropDownList)grvTransferenciaDetalle.Rows[grvTransferenciaDetalle.Rows.Count - 1].Cells[0].Controls[3]).Items.Remove(
                ((DropDownList)grvTransferenciaDetalle.Rows[grvTransferenciaDetalle.Rows.Count - 1].Cells[0].Controls[3]).Items.FindByValue(
                    ((LinkButton)grvTransferenciaDetalle.Rows[i].Cells[0].Controls[1]).ToolTip));
        }
    }

    protected void drpArticulos_SelectedIndexChanged(object sender, EventArgs e)
    {
        List<DTOArticuloExistencia> _existencias = (List<DTOArticuloExistencia>)Session["DTOArticuloExistencia"];
        TableRow tr = (TableRow)((TableCell)((DropDownList)sender).Parent).Parent;

        if (((DropDownList)sender).SelectedIndex <= 0)
        {
            tr.Cells[1].Text = "";
            tr.Cells[2].Text = "";
        }
        else
        {
            tr.Cells[1].Text = _existencias.Where(art => art.IdArticulo.ToString() == ((DropDownList)sender).SelectedValue)
                                           .Select(art => art.Descripcion).Single().ToString();
            tr.Cells[2].Text = string.Format("{0:n2}", _existencias.Where(art => art.IdArticulo.ToString() == ((DropDownList)sender).SelectedValue)
                                           .Select(art => art.Existencia).Single());
        }
        ((TextBox)tr.Cells[3].Controls[3]).Text = "";
    }

    protected void btnAgregarArticulo_Click(object sender, EventArgs e)
    {
        if (grvTransferenciaDetalle.Rows.Count > 0 &&
            (((DropDownList)grvTransferenciaDetalle.Rows[grvTransferenciaDetalle.Rows.Count - 1].Cells[0].Controls[3]).Visible &&
                (((DropDownList)grvTransferenciaDetalle.Rows[grvTransferenciaDetalle.Rows.Count - 1].Cells[0].Controls[3]).SelectedIndex <= 0 ||
                ((TextBox)grvTransferenciaDetalle.Rows[grvTransferenciaDetalle.Rows.Count - 1].Cells[3].Controls[3]).Text == ""))
            )
            return;

        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idArticulo"),
            new DataColumn("codigoArticulo"),
            new DataColumn("descripcion"),
            new DataColumn("disponible"),
            new DataColumn("cantidad"),
            new DataColumn("numeroDeLote")
        });
        foreach (GridViewRow _articulo in grvTransferenciaDetalle.Rows)
        {
            dt.Rows.Add(
                _articulo.Cells[0].Controls[1].Visible ? ((LinkButton)_articulo.Cells[0].Controls[1]).ToolTip : ((DropDownList)_articulo.Cells[0].Controls[3]).SelectedValue,
                _articulo.Cells[0].Controls[1].Visible ? ((LinkButton)_articulo.Cells[0].Controls[1]).Text : ((DropDownList)_articulo.Cells[0].Controls[3]).SelectedItem.Text,
                _articulo.Cells[1].Text,
                _articulo.Cells[2].Text,
                _articulo.Cells[3].Controls[1].Visible ? ((Label)_articulo.Cells[3].Controls[1]).Text : ((TextBox)_articulo.Cells[3].Controls[3]).Text,
                _articulo.Cells[4].Controls[1].Visible ? ((Label)_articulo.Cells[4].Controls[1]).Text : ((TextBox)_articulo.Cells[4].Controls[3]).Text
                );
        }
        dt.Rows.Add(null, null, null, null, null);
        grvTransferenciaDetalle.DataSource = dt;
        grvTransferenciaDetalle.DataBind();

        for (int i = 0; i < grvTransferenciaDetalle.Rows.Count - 1; i++)
        {
            ((DropDownList)grvTransferenciaDetalle.Rows[grvTransferenciaDetalle.Rows.Count - 1].Cells[0].Controls[3]).Items.Remove(
                ((DropDownList)grvTransferenciaDetalle.Rows[grvTransferenciaDetalle.Rows.Count - 1].Cells[0].Controls[3]).Items.FindByValue(
                    ((LinkButton)grvTransferenciaDetalle.Rows[i].Cells[0].Controls[1]).ToolTip));
        }
    }

    protected void grvTransferenciaDetalle_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header ||
            e.Row.RowType == DataControlRowType.Footer)
            return;

        if (((LinkButton)e.Row.Cells[0].Controls[1]).Text == "")
        {
            ((LinkButton)e.Row.Cells[0].Controls[1]).Visible = false;
            ((Label)e.Row.Cells[3].Controls[1]).Visible = false;
            ((DropDownList)e.Row.Cells[0].Controls[3]).DataSource = ((List<DTOArticuloExistencia>)Session["DTOArticuloExistencia"]).Where(dto => dto.Existencia > 0).ToList();
            ((DropDownList)e.Row.Cells[0].Controls[3]).DataTextField = "CodigoArticulo";
            ((DropDownList)e.Row.Cells[0].Controls[3]).DataValueField = "IdArticulo";
            ((DropDownList)e.Row.Cells[0].Controls[3]).DataBind();
            ((DropDownList)e.Row.Cells[0].Controls[3]).Items.Insert(0, new ListItem { Text = "", Value = "0" });
        }
        else
        {
            ((DropDownList)e.Row.Cells[0].Controls[3]).Visible = false;
            ((TextBox)e.Row.Cells[3].Controls[3]).Visible = false;
            ((TextBox)e.Row.Cells[4].Controls[3]).Visible = false;
        }
    }

    protected void btnEnviar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para enviar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.InvTransferencia.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        //// valida los movimientos, al primero inválido muesra el msg y aborta la operación
        foreach (GridViewRow _articulo in grvTransferenciaDetalle.Rows)
        {
            if (_articulo.Cells[0].Controls[1].Visible &&
                decimal.Parse(_articulo.Cells[2].Text) < decimal.Parse(_articulo.Cells[3].Controls[1].Visible ? ((Label)_articulo.Cells[3].Controls[1]).Text : ((TextBox)_articulo.Cells[3].Controls[3]).Text))
            {
                lblInfo.Text = "Existe al menos un movimiento inválido, por favor revise y vuelva a intentar.";
                lblInfo.ForeColor = System.Drawing.Color.Red;
                return;
            }
        }

        try
        {
            //conZupla.IniciarTransaccionZupla();
            //// si la etiqueta lblId tiene un número es una actualización
            List<DTOArticuloCantidad> _detalles = new List<DTOArticuloCantidad>();
            foreach (GridViewRow _articulo in grvTransferenciaDetalle.Rows)
            {
                if (((LinkButton)_articulo.Cells[0].Controls[1]).ToolTip != "" ||
                    ((DropDownList)_articulo.Cells[0].Controls[3]).SelectedIndex > 0)
                {
                    _detalles.Add(new DTOArticuloCantidad
                    {
                        IdArticulo = int.Parse(((LinkButton)_articulo.Cells[0].Controls[1]).ToolTip),
                        Cantidad = decimal.Parse(_articulo.Cells[3].Controls[1].Visible ? ((Label)_articulo.Cells[3].Controls[1]).Text : ((TextBox)_articulo.Cells[3].Controls[3]).Text)
                    });
                }
            }

            if (lblId.Text != "")
            {
                ServicioInvTransferencia.ActualizarTransferencia(
                    int.Parse(lblId.Text),
                    int.Parse(drpAlmacenOrigen.SelectedValue),
                    int.Parse(drpAlmacenDestino.SelectedValue),
                    DateTime.Parse(txtFecha.Text),
                    txtObservacion.Text,
                    _detalles,
                    User.Identity.Name.Split('\\').ElementAt(1),
                    false,
                    conZupla);

                lblInfo.Text = "Registro actualzado con éxito.";
                lblInfo.ForeColor = Color.Green;
            }
            else
            {
                ServicioInvTransferencia.GenerarTransferencia(
                    int.Parse(drpAlmacenOrigen.SelectedValue),
                    int.Parse(drpAlmacenDestino.SelectedValue),
                    DateTime.Parse(txtFecha.Text),
                    txtObservacion.Text,
                    _detalles,
                    User.Identity.Name.Split('\\').ElementAt(1),
                    false,
                    conZupla);

                lblInfo.Text = "Registro insertado con éxito.";
                lblInfo.ForeColor = Color.Green;
            }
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

        CargarTransferenciasSinAprobar();
    }

    private void CargarTransferenciasSinAprobar()
    {
        List<invAlmacen> _almacenes = MetodosAlmacen.ObtenerTodos(conZupla);
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("fecha"),
            new DataColumn("observacion"),
            new DataColumn("aprobado")
        });
        foreach (invTransferencia _ajuste in MetodosTransferencia.BuscarSinAprobar(conZupla))
        {
            dt.Rows.Add(
                _ajuste.Id,
                _ajuste.Fecha.ToShortDateString(),
                _ajuste.Observacion,
                _ajuste.Aprobado);
        }
        grvTransferencias.DataSource = dt;
        grvTransferencias.DataBind();
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    private void LimpiarFormulario()
    {
        txtFecha.Text = DateTime.Now.ToShortDateString();
        drpAlmacenOrigen.SelectedIndex = -1;
        drpAlmacenDestino.SelectedIndex = -1;
        txtObservacion.Text = "";
        grvTransferenciaDetalle.DataSource = null;
        grvTransferenciaDetalle.DataBind();
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        invTransferencia _transferencia = MetodosTransferencia.Buscar(int.Parse(((LinkButton)sender).Text), conZupla);
        List<invTransferenciaDetalle> _transferenciaDetalle = MetodosTransferenciaDetalle.BuscarPorTransferencia(_transferencia.Id, conZupla);
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        List<invMovimiento> _movimientosDelTransferencia = MetodosMovimiento.BuscarPorIdsMovimiento(_transferenciaDetalle.Select(ajuDet => ajuDet.IdMovimiento).ToList(), conZupla);
        List<invLote> _lotes = MetodosLote.ObtenerTodos(conZupla);

        lblId.Text = _transferencia.Id.ToString();
        txtFecha.Text = _transferencia.Fecha.ToShortDateString();
        drpAlmacenOrigen.SelectedIndex = drpAlmacenOrigen.Items.IndexOf(drpAlmacenOrigen.Items.FindByValue(_transferencia.IdAlmacenOrigen.ToString()));
        drpAlmacenDestino.SelectedIndex = drpAlmacenDestino.Items.IndexOf(drpAlmacenDestino.Items.FindByValue(_transferencia.IdAlmacenDestino.ToString()));
        txtObservacion.Text = _transferencia.Observacion;

        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idArticulo"),
            new DataColumn("codigoArticulo"),
            new DataColumn("descripcion"),
            new DataColumn("cantidad"),
            new DataColumn("numeroDeLote")
        });
        foreach (invMovimiento _movimiento in _movimientosDelTransferencia)
        {
            dt.Rows.Add(
                _movimiento.IdArticulo,
                _articulos.Where(art => art.Id == _movimiento.IdArticulo).Select(art => art.CodigoArticulo).Single(),
                _articulos.Where(art => art.Id == _movimiento.IdArticulo).Select(art => art.Descripcion).Single(),
                _movimiento.Cantidad,
                _movimiento.IdLote.HasValue ? _lotes.Where(lot => lot.Id == _movimiento.IdLote.Value).Single().NumeroLote : null
                );
        }
        grvTransferenciaDetalle.DataSource = dt;
        grvTransferenciaDetalle.DataBind();

        TotalizarCantidad();

        btnAgregarArticulo.Enabled = true;
    }

    private void TotalizarCantidad()
    {
        decimal _totalCantidad = 0;
        foreach (GridViewRow _detalle in grvTransferenciaDetalle.Rows)
        {
            decimal _cantidad = 0;
            if (decimal.TryParse(((Label)_detalle.Cells[2].Controls[1]).Text, out _cantidad))
                _totalCantidad += decimal.Parse(((Label)_detalle.Cells[2].Controls[1]).Text);
        }

        lblTotalCantidad.Text = _totalCantidad > 0 ? string.Format("{0:n2}", _totalCantidad) : "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        foreach (GridViewRow fila in grvTransferencias.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
            {
                grvTransferencias.SelectedIndex = fila.RowIndex;
                break;
            }
        }

    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }
}