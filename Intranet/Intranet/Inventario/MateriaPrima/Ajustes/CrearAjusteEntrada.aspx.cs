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

public partial class Inventario_MateriaPrima_Ajustes_CrearAjusteEntrada : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Ajuste de entrada de materia prima" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvAjuste.Substring(0, 1) == "1")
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

        if (drpAlmacen.SelectedIndex > 0)
        {
            Session.Add("DTOTipoMateriaPrimaExistencia", ServicioInvMateriaPrima.ObtenerExistenciasEnAlmacen(int.Parse(drpAlmacen.SelectedValue)));
            btnAgregarArticulo.Enabled = true;
        }
        else if (Session["DTOTipoMateriaPrimaExistencia"] != null)
            Session.Remove("DTOTipoMateriaPrimaExistencia");
        if (drpAlmacen.SelectedIndex <= 0)
        {
            CargarAjustesSinAprobar();

            grvAjusteDetalle.DataSource = null;
            grvAjusteDetalle.DataBind();

            btnAgregarArticulo.Enabled = false;
        }


        if (!Page.IsPostBack)
        {
            txtFecha.Text = DateTime.Now.ToShortDateString();
            List<invAlmacen> _almacenes = MetodosAlmacen.ObtenerTodos(conZupla).Where(alm => alm.IdTipoAlmacen == 1 || alm.IdTipoAlmacen == 2).ToList();

            drpAlmacen.DataSource = _almacenes;
            drpAlmacen.DataTextField = "codigoAlmacen";
            drpAlmacen.DataValueField = "id";
            drpAlmacen.DataBind();
            drpAlmacen.Items.Insert(0, new ListItem { Text = "", Value = "0" });
        }
    }

    private string TraducirHTML(string pCadena)
    {
        string res = "";
        if (pCadena.IndexOf("&#225;") > 0)
            res = pCadena.Replace("&#225;", "á");
        else if (pCadena.IndexOf("&#233;") > 0)
            res = pCadena.Replace("&#233;", "é");
        else if (pCadena.IndexOf("&#237;") > 0)
            res = pCadena.Replace("&#237;", "í");
        else if (pCadena.IndexOf("&#243;") > 0)
            res = pCadena.Replace("&#243;", "ó");
        else if (pCadena.IndexOf("&#250;") > 0)
            res = pCadena.Replace("&#250;", "ú");
        else if (pCadena.IndexOf("&#209;") > 0)
            res = pCadena.Replace("&#209;", "Ñ");
        else if (pCadena.IndexOf("&#241;") > 0)
            res = pCadena.Replace("&#241;", "ñ");
        else
            res = pCadena;

        if (res.IndexOf("&#") > 0)
            res = TraducirHTML(res);

        return res;
    }

    protected void btnCodigoArticulo_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idArticulo"),
            new DataColumn("codigoArticulo"),
            new DataColumn("descripcion"),
            //new DataColumn("disponible"),
            new DataColumn("cantidad"),
            new DataColumn("numeroDeLote"),
            new DataColumn("estibas"),
            new DataColumn("sacos"),
            new DataColumn("cubigbag")
        });
        foreach (GridViewRow _articulo in grvAjusteDetalle.Rows)
        {
            if (_articulo.Cells[0].Controls[1].Visible &&
                ((LinkButton)sender).Text != ((LinkButton)_articulo.Cells[0].Controls[1]).Text)
                dt.Rows.Add(
                    _articulo.Cells[0].Controls[1].Visible ? ((LinkButton)_articulo.Cells[0].Controls[1]).ToolTip : ((DropDownList)_articulo.Cells[0].Controls[3]).SelectedValue,
                    _articulo.Cells[0].Controls[1].Visible ? ((LinkButton)_articulo.Cells[0].Controls[1]).Text : ((DropDownList)_articulo.Cells[0].Controls[3]).SelectedItem.Text,
                    _articulo.Cells[1].Text != "&nbsp:" ? TraducirHTML(_articulo.Cells[1].Text) : null,
                    //_articulo.Cells[2].Text != "&nbsp;" ? _articulo.Cells[2].Text : null,
                    _articulo.Cells[2].Controls[1].Visible ? ((Label)_articulo.Cells[2].Controls[1]).Text : ((TextBox)_articulo.Cells[2].Controls[3]).Text,
                    _articulo.Cells[3].Controls[1].Visible ? ((Label)_articulo.Cells[3].Controls[1]).Text : ((TextBox)_articulo.Cells[3].Controls[3]).Text);
        }
        grvAjusteDetalle.DataSource = dt;
        grvAjusteDetalle.DataBind();

        TotalizarCantidad();

        for (int i = 0; i < grvAjusteDetalle.Rows.Count - 1; i++)
        {
            ((DropDownList)grvAjusteDetalle.Rows[grvAjusteDetalle.Rows.Count - 1].Cells[0].Controls[3]).Items.Remove(
                ((DropDownList)grvAjusteDetalle.Rows[grvAjusteDetalle.Rows.Count - 1].Cells[0].Controls[3]).Items.FindByValue(
                    ((LinkButton)grvAjusteDetalle.Rows[i].Cells[0].Controls[1]).ToolTip));
        }
    }

    private void TotalizarCantidad()
    {
        decimal _totalCantidad = 0;
        foreach (GridViewRow _detalle in grvAjusteDetalle.Rows)
        {
            decimal _cantidad = 0;
            if(decimal.TryParse(((Label)_detalle.Cells[2].Controls[1]).Text, out _cantidad))
                _totalCantidad += decimal.Parse(((Label)_detalle.Cells[2].Controls[1]).Text);
        }

        lblTotalCantidad.Text = _totalCantidad > 0 ? string.Format("{0:n2}", _totalCantidad) : "";
    }

    protected void drpArticulos_SelectedIndexChanged(object sender, EventArgs e)
    {
        List<DTOTipoMateriaPrimaExistencia> _existencias = (List<DTOTipoMateriaPrimaExistencia>)Session["DTOTipoMateriaPrimaExistencia"];
        TableRow tr = (TableRow)((TableCell)((DropDownList)sender).Parent).Parent;

        if (((DropDownList)sender).SelectedIndex <= 0)
        {
            tr.Cells[1].Text = "";
            tr.Cells[2].Text = "";
        }
        else
        {
            tr.Cells[1].Text = _existencias.Any(art => art.IdTipoMateriaPrima.ToString() == ((DropDownList)sender).SelectedValue) ?
                               _existencias.Where(art => art.IdTipoMateriaPrima.ToString() == ((DropDownList)sender).SelectedValue)
                               .Select(art => art.CodigoTipoMateriaPrima).Single().ToString() :
                               "";
            //tr.Cells[2].Text = string.Format("{0:n2}", _existencias.Where(art => art.IdArticulo.ToString() == ((DropDownList)sender).SelectedValue)
            //                               .Select(art => art.Existencia).Single());
        }
        ((TextBox)tr.Cells[2].Controls[3]).Text = "";
        ((TextBox)tr.Cells[3].Controls[3]).Text = "";
    }

    protected void btnAgregarArticulo_Click(object sender, EventArgs e)
    {
        if (grvAjusteDetalle.Rows.Count > 0 &&
            (((DropDownList)grvAjusteDetalle.Rows[grvAjusteDetalle.Rows.Count - 1].Cells[0].Controls[3]).Visible &&
                (((DropDownList)grvAjusteDetalle.Rows[grvAjusteDetalle.Rows.Count - 1].Cells[0].Controls[3]).SelectedIndex <= 0 ||
                ((TextBox)grvAjusteDetalle.Rows[grvAjusteDetalle.Rows.Count - 1].Cells[2].Controls[3]).Text == ""))
            )
            return;

        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idArticulo"),
            new DataColumn("codigoArticulo"),
            new DataColumn("descripcion"),
            //new DataColumn("disponible"),
            new DataColumn("cantidad"),
            new DataColumn("numeroDeLote"),
            new DataColumn("estibas"),
            new DataColumn("sacos"),
            new DataColumn("cubigbag")
        });
        foreach (GridViewRow _articulo in grvAjusteDetalle.Rows)
        {
            dt.Rows.Add(
                _articulo.Cells[0].Controls[1].Visible ? ((LinkButton)_articulo.Cells[0].Controls[1]).ToolTip : ((DropDownList)_articulo.Cells[0].Controls[3]).SelectedValue,
                _articulo.Cells[0].Controls[1].Visible ? ((LinkButton)_articulo.Cells[0].Controls[1]).Text : ((DropDownList)_articulo.Cells[0].Controls[3]).SelectedItem.Text,
                TraducirHTML(_articulo.Cells[1].Text),
                //_articulo.Cells[2].Text,
                _articulo.Cells[2].Controls[1].Visible ? ((Label)_articulo.Cells[2].Controls[1]).Text : ((TextBox)_articulo.Cells[2].Controls[3]).Text,
                _articulo.Cells[3].Controls[1].Visible ? ((Label)_articulo.Cells[3].Controls[1]).Text : ((TextBox)_articulo.Cells[3].Controls[3]).Text);
        }
        dt.Rows.Add(null, null, null, null);
        grvAjusteDetalle.DataSource = dt;
        grvAjusteDetalle.DataBind();

        TotalizarCantidad();

        for (int i = 0; i < grvAjusteDetalle.Rows.Count - 1; i++)
        {
            ((DropDownList)grvAjusteDetalle.Rows[grvAjusteDetalle.Rows.Count - 1].Cells[0].Controls[3]).Items.Remove(
                ((DropDownList)grvAjusteDetalle.Rows[grvAjusteDetalle.Rows.Count - 1].Cells[0].Controls[3]).Items.FindByValue(
                    ((LinkButton)grvAjusteDetalle.Rows[i].Cells[0].Controls[1]).ToolTip));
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
            ((Label)e.Row.Cells[2].Controls[1]).Visible = false;
            ((Label)e.Row.Cells[3].Controls[1]).Visible = false;
            //((DropDownList)e.Row.Cells[0].Controls[3]).DataSource = MetodosArticulo.ObtenerTodos(conZupla).Where(art => art.IdTipoProveedor == 1).OrderBy(art => art.CodigoArticulo);
            ((DropDownList)e.Row.Cells[0].Controls[3]).DataSource = MetodosTipoMateriaPrima.ObtenerTodos(conZupla).OrderBy(art => art.CodigoTipoMateriaPrima);
            ((DropDownList)e.Row.Cells[0].Controls[3]).DataTextField = "CodigoTipoMateriaPrima";
            ((DropDownList)e.Row.Cells[0].Controls[3]).DataValueField = "id";
            ((DropDownList)e.Row.Cells[0].Controls[3]).DataBind();
            ((DropDownList)e.Row.Cells[0].Controls[3]).Items.Insert(0, new ListItem { Text = "", Value = "0" });
        }
        else
        {
            ((DropDownList)e.Row.Cells[0].Controls[3]).Visible = false;
            ((TextBox)e.Row.Cells[2].Controls[3]).Visible = false;
            ((TextBox)e.Row.Cells[3].Controls[3]).Visible = false;
        }
    }

    protected void btnEnviar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para enviar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.InvAjuste.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        //// valida los movimientos, al primero inválido muesra el msg y aborta la operación
        foreach (GridViewRow _articulo in grvAjusteDetalle.Rows)
        {
            if (_articulo.Cells[0].Controls[1].Visible &&
                decimal.Parse(_articulo.Cells[2].Controls[1].Visible ? ((Label)_articulo.Cells[2].Controls[1]).Text : ((TextBox)_articulo.Cells[2].Controls[3]).Text) <= 0)
            {
                lblInfo.Text = "Existe al menos un movimiento inválido, por favor revise y vuelva a intentar.";
                lblInfo.ForeColor = System.Drawing.Color.Red;
                return;
            }
        }

        try
        {
            //// si la etiqueta lblId tiene un número es una actualización
            List<DTOArticuloCantidad> _detalles = new List<DTOArticuloCantidad>();
            foreach (GridViewRow _articulo in grvAjusteDetalle.Rows)
            {
                if (((LinkButton)_articulo.Cells[0].Controls[1]).ToolTip != "" ||
                    ((DropDownList)_articulo.Cells[0].Controls[3]).SelectedIndex > 0)
                {
                    _detalles.Add(new DTOArticuloCantidad
                    {
                        IdArticulo = int.Parse(((LinkButton)_articulo.Cells[0].Controls[1]).ToolTip),
                        Cantidad = decimal.Parse(_articulo.Cells[2].Controls[1].Visible ? ((Label)_articulo.Cells[2].Controls[1]).Text : ((TextBox)_articulo.Cells[2].Controls[3]).Text),
                        NumeroDeLote = _articulo.Cells[3].Controls[1].Visible ? ((Label)_articulo.Cells[3].Controls[1]).Text : ((TextBox)_articulo.Cells[3].Controls[3]).Text
                    });
                }
            }

            if (lblId.Text != "")
            {
                ServicioInvAjusteMateriaPrima.ActualizarAjusteMateriaPrimaDeEntrada(
                    int.Parse(lblId.Text),
                    int.Parse(drpAlmacen.SelectedValue),
                    DateTime.Parse(txtFecha.Text),
                    txtObservacion.Text,
                    _detalles,
                    User.Identity.Name.Split('\\').ElementAt(1),
                    false,
                    conZupla);

                CargarAjustesSinAprobar();
                lblInfo.Text = "Registro actualzado con éxito.";
                lblInfo.ForeColor = Color.Green;
            }
            else
            {
                ServicioInvAjusteMateriaPrima.GenerarAjusteMateriaPrimaDeEntrada(
                    int.Parse(drpAlmacen.SelectedValue),
                    DateTime.Parse(txtFecha.Text),
                    txtObservacion.Text,
                    _detalles,
                    User.Identity.Name.Split('\\').ElementAt(1),
                    false,
                    conZupla);

                CargarAjustesSinAprobar();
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
    }

    private void CargarAjustesSinAprobar()
    {
        List<invAlmacen> _almacenes = MetodosAlmacen.ObtenerTodos(conZupla);
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("fecha"),
            new DataColumn("observacion"),
            new DataColumn("almacen")
        });
        foreach (invAjusteMateriaPrima _ajuste in MetodosAjusteMateriaPrima.BuscarSinAprobar(conZupla).Where(aju => aju.IdTipoMovimiento == 2))
        {
            dt.Rows.Add(_ajuste.Id, _ajuste.Fecha.ToShortDateString(), _ajuste.Observacion, _almacenes.Where(alm => alm.Id == _ajuste.IdAlmacen).Select(alm => alm.CodigoAlmacen).Single());
        }
        grvAjustes.DataSource = dt;
        grvAjustes.DataBind();
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    private void LimpiarFormulario()
    {
        lblId.Text = "";
        txtFecha.Text = DateTime.Now.ToShortDateString();
        drpAlmacen.SelectedIndex = -1;
        drpAlmacen.SelectedIndex = -1;
        txtObservacion.Text = "";
        grvAjusteDetalle.DataSource = null;
        grvAjusteDetalle.DataBind();
        lblTotalCantidad.Text = "";
        btnAgregarArticulo.Enabled = false;
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        invAjusteMateriaPrima _ajusteMateriaPrima = MetodosAjusteMateriaPrima.Buscar(int.Parse(((LinkButton)sender).Text), conZupla);
        List<invAjusteMateriaPrimaDetalle> _ajusteMateriaPrimaDetalle = MetodosAjusteMateriaPrimaDetalle.BuscarPorAjusteMateriaPrima(_ajusteMateriaPrima.Id, conZupla);
        //List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla).Where(art => art.IdTipoProveedor == 1).ToList();
        List<invTipoMateriaPrima> _tiposMateriaPrima = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
        List<invMovimientoMateriaPrima> _movimientosDelAjusteMateriaPrima = MetodosMovimientoMateriaPrima.BuscarPorIdsMovimientoMateriaPrima(_ajusteMateriaPrimaDetalle.Select(ajuDet => ajuDet.IdMovimientoMateriaPrima).ToList(), conZupla);

        lblId.Text = _ajusteMateriaPrima.Id.ToString();
        txtFecha.Text = _ajusteMateriaPrima.Fecha.ToShortDateString();
        drpAlmacen.SelectedIndex = drpAlmacen.Items.IndexOf(drpAlmacen.Items.FindByValue(_ajusteMateriaPrima.IdAlmacen.ToString()));
        txtObservacion.Text = _ajusteMateriaPrima.Observacion;

        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idArticulo"),
            new DataColumn("codigoArticulo"),
            new DataColumn("descripcion"),
            new DataColumn("cantidad"),
            new DataColumn("numeroDeLote"),
            new DataColumn("estibas"),
            new DataColumn("sacos"),
            new DataColumn("cubigbag")
        });
        foreach (invMovimientoMateriaPrima _movimientoMateriaPrima in _movimientosDelAjusteMateriaPrima)
        {
            dt.Rows.Add(
                _movimientoMateriaPrima.IdTipoMateriaPrima,
                _tiposMateriaPrima.Where(art => art.Id == _movimientoMateriaPrima.IdTipoMateriaPrima).Select(art => art.CodigoTipoMateriaPrima).Single(),
                _tiposMateriaPrima.Where(art => art.Id == _movimientoMateriaPrima.IdTipoMateriaPrima).Select(art => art.Descripcion).Single(),
                _movimientoMateriaPrima.Cantidad,
                _movimientoMateriaPrima.IdLote.HasValue ? MetodosLote.Buscar(_movimientoMateriaPrima.IdLote.Value, conZupla).NumeroLote : ""
                );
        }
        grvAjusteDetalle.DataSource = dt;
        grvAjusteDetalle.DataBind();

        TotalizarCantidad();

        btnAgregarArticulo.Enabled = true;
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        foreach (GridViewRow fila in grvAjustes.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
            {
                grvAjustes.SelectedIndex = fila.RowIndex;
                break;
            }
        }

    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    protected void drpAlmacen_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}