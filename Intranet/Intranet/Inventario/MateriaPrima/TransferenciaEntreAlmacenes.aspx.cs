using Aplicacion.Inventario;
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
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Transversal.DTOs.Inventario;
using Transversal.Enums;

public partial class Inventario_MateriaPrima_TransferenciaEntreAlmacenes : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Traslado de materia prima entre almacenes" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvMateriaPrimaTraslados.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else
            {
                Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else if (Environment.MachineName != "ELVISNAVA" && Environment.MachineName != "INSPIRON7786")
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        if (!Page.IsPostBack)
        {
            List<invAlmacen> _almacenes = MetodosAlmacen.ObtenerTodos(conZupla);

            foreach (invAlmacen _almacen in _almacenes)
            {
                drpAlmacenOrigen.Items.Add(new ListItem { Text = _almacen.CodigoAlmacen, Value = _almacen.Id.ToString() });
                drpAlmacenDestino.Items.Add(new ListItem { Text = _almacen.CodigoAlmacen, Value = _almacen.Id.ToString() });
            }
            drpAlmacenOrigen.Items.Insert(0, "Seleccione...");
            drpAlmacenDestino.Items.Insert(0, "Seleccione...");
        }

        dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idTipoMateriaPrima"),
            new DataColumn("codigoTipoMateriaPrima"),
            new DataColumn("numeroDeEstibas"),
            new DataColumn("cubigBag"),
            new DataColumn("sacos"),
            new DataColumn("peso"),
            new DataColumn("marca"),
            new DataColumn("numeroDeLote"),
            new DataColumn("numeroDeItem")
        });

        foreach (invTipoMateriaPrima _tipo in MetodosTipoMateriaPrima.ObtenerTodos(conZupla))
        {
            HtmlTableRow tr = new HtmlTableRow();
            HtmlTableCell tc1 = new HtmlTableCell { InnerText = _tipo.Descripcion };
            tc1.Style.Add("text-align", "left");
            tc1.Style.Add("border", "groove");
            tc1.Style.Add("border-width", "1px");
            tc1.Style.Add("border-color", "black");
            HtmlTableCell tc2 = new HtmlTableCell { InnerText = _tipo.CaracteristicasDelEmpaque };
            tc2.Style.Add("text-align", "center");
            tc2.Style.Add("border", "groove");
            tc2.Style.Add("border-width", "1px");
            tc2.Style.Add("border-color", "black");
            HtmlTableCell tc3 = new HtmlTableCell { InnerText = _tipo.PesoPorSaco.ToString() };
            tc3.Style.Add("text-align", "center");
            tc3.Style.Add("border", "groove");
            tc3.Style.Add("border-width", "1px");
            tc3.Style.Add("border-color", "black");
            HtmlTableCell tc4 = new HtmlTableCell { InnerText = _tipo.PesoPorEstiba.ToString() };
            tc4.Style.Add("text-align", "center");
            tc4.Style.Add("border", "groove");
            tc4.Style.Add("border-width", "1px");
            tc4.Style.Add("border-color", "black");

            tr.Cells.Add(tc1);
            tr.Cells.Add(tc2);
            tr.Cells.Add(tc3);
            tr.Cells.Add(tc4);

            tblReferencia.Rows.Add(tr);
        }

        if (!IsPostBack)
        {
            txtFecha.Text = DateTime.Now.ToShortDateString();
            foreach (proTurno _turno in MetodosTurno.ObtenerTodos(conZupla))
                drpTurno.Items.Add(new ListItem { Text = _turno.CodigoTurno, Value = _turno.Id.ToString() });
            drpTurno.Items.Insert(0, "Seleccione...");

            foreach (proPlanta _planta in MetodosPlanta.ObtenerTodos(conZupla))
                radLstPlantas.Items.Add(new ListItem { Text = _planta.Nombre, Value = _planta.Id.ToString() });

            grvCantidadesTrasladadas.DataSource = dt;
            grvCantidadesTrasladadas.DataBind();
        }
        else
        {
            
        }
    }

    protected void txtFecha_TextChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }

    private void CargarDatos()
    {
        if ((txtFecha.Text != "" &&
            radLstPlantas.SelectedIndex >= 0 &&
            drpTurno.SelectedIndex > 0 &&
            drpAlmacenOrigen.SelectedIndex > 0 &&
            drpAlmacenDestino.SelectedIndex > 0)
            ||
            txtNumeroDeControl.Text != "")
        {
            int _id = 0;
            invTrasladoMateriaPrima _traslado = new invTrasladoMateriaPrima();
            if (txtFecha.Text != "" &&
                radLstPlantas.SelectedIndex >= 0 &&
                drpTurno.SelectedIndex > 0 &&
                drpAlmacenOrigen.SelectedIndex > 0 &&
                drpAlmacenDestino.SelectedIndex > 0)
                _traslado =
                       MetodosTrasladoMateriaPrima.BuscarTrasladoMateriaPrimaPorFechaTurnoPlanta(
                       DateTime.Parse(txtFecha.Text),
                       int.Parse(drpTurno.SelectedValue),
                       int.Parse(radLstPlantas.SelectedValue),
                       conZupla);
            else if (txtNumeroDeControl.Text != "")
                _traslado = txtNumeroDeControl.Text != "" && int.TryParse(txtNumeroDeControl.Text, out _id) ?
                    MetodosTrasladoMateriaPrima.Buscar(_id, conZupla) : new invTrasladoMateriaPrima();

            if (_id > 0
                ||
                _traslado != null && _traslado.IdAlmacenOrigen == int.Parse(drpAlmacenOrigen.SelectedValue) && _traslado.IdAlmacenDestino == int.Parse(drpAlmacenDestino.SelectedValue)
                )
            {
                txtNumeroDeControl.Text = _traslado.Id.ToString();
                drpTurno.SelectedIndex = drpTurno.Items.IndexOf(drpTurno.Items.FindByValue(_traslado.IdTurno.ToString()));
                radLstPlantas.SelectedIndex = radLstPlantas.Items.IndexOf(radLstPlantas.Items.FindByValue(_traslado.IdPlanta.ToString()));
                drpAlmacenOrigen.SelectedIndex = drpAlmacenOrigen.Items.IndexOf(drpAlmacenOrigen.Items.FindByValue(_traslado.IdAlmacenOrigen.ToString()));
                drpAlmacenDestino.SelectedIndex = drpAlmacenDestino.Items.IndexOf(drpAlmacenDestino.Items.FindByValue(_traslado.IdAlmacenDestino.ToString()));

                List<invLote> _lotes = MetodosLote.ObtenerTodos(conZupla);
                List<invTipoMateriaPrima> _tiposMateriaPrima = MetodosTipoMateriaPrima.ObtenerTodos(conZupla);
                List<invTrasladoMateriaPrimaDetalle> _detalles = MetodosTrasladoMateriaPrimaDetalle.BuscarPorTrasladoMateriaPrima(_traslado.Id, conZupla);

                foreach (invTrasladoMateriaPrimaDetalle _detalle in _detalles)
                {
                    dt.Rows.Add(
                        _detalle.IdTipoMateriaPrima,
                        _tiposMateriaPrima.Where(tip => tip.Id == _detalle.IdTipoMateriaPrima).First().CodigoTipoMateriaPrima,
                        _detalle.Estibas,
                        _detalle.Cubigbag,
                        _detalle.Sacos,
                        _detalle.Cantidad,
                        null,
                        _lotes.Where(lot => lot.Id == _detalle.IdLote).First().NumeroLote,
                        _detalle.NumeroItem);
                }

                grvCantidadesTrasladadas.DataSource = dt;
                grvCantidadesTrasladadas.DataBind();
            }
            else
            {
                grvCantidadesTrasladadas.DataSource = null;
                grvCantidadesTrasladadas.DataBind();
            }

        }
    }

    protected void drpTurno_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpTurno.SelectedIndex <= 0)
        {
            drpTurno.BackColor = Color.Orange;
            return;
        }
        else
            drpTurno.BackColor = Color.White;
        CargarDatos();
    }

    protected void btnAgregarTipoMateriaPrima_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow _linea in grvCantidadesTrasladadas.Rows)
        {
            dt.Rows.Add(
                ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip : ((DropDownList)_linea.Cells[0].Controls[3]).SelectedValue,
                ((LinkButton)_linea.Cells[0].Controls[1]).Visible ? ((LinkButton)_linea.Cells[0].Controls[1]).Text : ((DropDownList)_linea.Cells[0].Controls[3]).SelectedItem.Text,
                ((TextBox)_linea.Cells[1].Controls[1]).Text,
                ((TextBox)_linea.Cells[2].Controls[1]).Text,
                ((TextBox)_linea.Cells[3].Controls[1]).Text,
                ((TextBox)_linea.Cells[4].Controls[1]).Text,
                ((TextBox)_linea.Cells[5].Controls[1]).Text,
                ((TextBox)_linea.Cells[6].Controls[1]).Text
                );
        }
        dt.Rows.Add(null, null);

        grvCantidadesTrasladadas.DataSource = dt;
        grvCantidadesTrasladadas.DataBind();
    }

    protected void grvCantidadesTrasladadas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header ||
            e.Row.RowType == DataControlRowType.Footer)
            return;

        foreach (invTipoMateriaPrima _tipo in MetodosTipoMateriaPrima.ObtenerTodos(conZupla))
            ((DropDownList)e.Row.Cells[0].Controls[3]).Items.Add(new ListItem { Text = _tipo.CodigoTipoMateriaPrima, Value = _tipo.Id.ToString() });
        ((DropDownList)e.Row.Cells[0].Controls[3]).Items.Insert(0, "Seleccione...");
        ((DropDownList)e.Row.Cells[0].Controls[3]).SelectedIndex = ((DropDownList)e.Row.Cells[0].Controls[3]).Items.IndexOf(
            ((DropDownList)e.Row.Cells[0].Controls[3]).Items.FindByValue(((LinkButton)e.Row.Cells[0].Controls[1]).ToolTip));
        
    }

    protected void radLstPlantas_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (radLstPlantas.SelectedIndex < 0)
        {
            radLstPlantas.BackColor = Color.Orange;
            return;
        }
        else
            radLstPlantas.BackColor = Color.White;
        CargarDatos();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para enviar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.InvMateriaPrimaTraslados.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        try
        {
            List<DTOTrasladoMateriaPrimaDetalle> _detalles = new List<DTOTrasladoMateriaPrimaDetalle>();
            List<DTOTrasladoMateriaPrimaDetalle> _detallesNuevos = new List<DTOTrasladoMateriaPrimaDetalle>();

            foreach (GridViewRow _linea in grvCantidadesTrasladadas.Rows)
            {
                if (((DropDownList)_linea.Cells[0].Controls[3]).SelectedIndex <= 0)
                    continue;

                if (((TextBox)_linea.Cells[4].Controls[1]).ToolTip != "")
                    _detalles.Add(new DTOTrasladoMateriaPrimaDetalle
                    {
                        IdTipoMateriaPrima = int.Parse(((DropDownList)_linea.Cells[0].Controls[3]).SelectedValue),
                        IdMovimientoMateriaPrima = int.Parse(((DropDownList)_linea.Cells[4].Controls[1]).SelectedValue),
                        Cantidad = decimal.Parse(((TextBox)_linea.Cells[4].Controls[1]).Text),
                        Estibas = ((TextBox)_linea.Cells[1].Controls[1]).Text != "" ? decimal.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text) : 0,
                        Cubigbag = ((TextBox)_linea.Cells[2].Controls[1]).Text != "" ? decimal.Parse(((TextBox)_linea.Cells[2].Controls[1]).Text) : 0,
                        Sacos = ((TextBox)_linea.Cells[3].Controls[1]).Text != "" ? decimal.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text) : 0,
                        NumeroLote = ((TextBox)_linea.Cells[6].Controls[1]).Text
                    });
                else
                    _detallesNuevos.Add(new DTOTrasladoMateriaPrimaDetalle
                    {
                        IdTipoMateriaPrima = int.Parse(((DropDownList)_linea.Cells[0].Controls[3]).SelectedValue),
                        Cantidad = decimal.Parse(((TextBox)_linea.Cells[4].Controls[1]).Text),
                        Estibas = ((TextBox)_linea.Cells[1].Controls[1]).Text != "" ? decimal.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text) : 0,
                        Cubigbag = ((TextBox)_linea.Cells[2].Controls[1]).Text != "" ? decimal.Parse(((TextBox)_linea.Cells[2].Controls[1]).Text) : 0,
                        Sacos = ((TextBox)_linea.Cells[3].Controls[1]).Text != "" ? decimal.Parse(((TextBox)_linea.Cells[3].Controls[1]).Text) : 0,
                        NumeroLote = ((TextBox)_linea.Cells[6].Controls[1]).Text
                    });
            
            }
            txtNumeroDeControl.Text = ServicioInvMateriaPrima.GenerarTrasladoEntreAlmacenesConRetornoDeIdTraslado(
                DateTime.Parse(txtFecha.Text),
                int.Parse(radLstPlantas.SelectedValue),
                int.Parse(drpAlmacenOrigen.SelectedValue),
                int.Parse(drpAlmacenDestino.SelectedValue),
                int.Parse(drpTurno.SelectedValue), _detallesNuevos, User.Identity.Name.Split('\\').ElementAt(1), false).ToString();
            /*ServicioInvMateriaPrima.ActualizarTrasladoEntreAlmacenes(
                DateTime.Parse(txtFecha.Text),
                int.Parse(radLstPlantas.SelectedValue),
                int.Parse(drpAlmacenOrigen.SelectedValue),
                int.Parse(drpAlmacenDestino.SelectedValue),
                int.Parse(drpTurno.SelectedValue), _detalles, User.Identity.Name.Split('\\').ElementAt(1), false);*/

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

    protected void drpAlmacenOrigen_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpAlmacenOrigen.SelectedIndex < 0)
        {
            drpAlmacenOrigen.BackColor = Color.Orange;
            return;
        }
        else
            drpAlmacenOrigen.BackColor = Color.White;
        CargarDatos();
    }

    protected void drpAlmacenDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpAlmacenDestino.SelectedIndex < 0)
        {
            drpAlmacenDestino.BackColor = Color.Orange;
            return;
        }
        else
            drpAlmacenDestino.BackColor = Color.White;
        CargarDatos();
    }

    protected void txtNumeroDeControl_TextChanged(object sender, EventArgs e)
    {
        LimpiarControles();
        CargarDatos();
    }

    private void LimpiarControles()
    {
        txtFecha.Text = DateTime.Now.ToShortDateString();
        drpTurno.SelectedIndex = 0;
        radLstPlantas.SelectedIndex = -1;
        drpAlmacenOrigen.SelectedIndex = 0;
        drpAlmacenDestino.SelectedIndex = 0;
    }
}