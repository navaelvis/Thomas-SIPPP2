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
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.DTOs.Inventario;
using Transversal.Enums;

public partial class Inventario_BolsasCartones_Requisicion_RequisicionPS : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Requisición de cartones y bolsas PS" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvRequisicion.Substring(0, 1) == "1")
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
            txtFecha.Text = DateTime.Now.ToShortDateString();
            drpTurno.DataSource = MetodosTurno.ObtenerTodos(conZupla);
            drpTurno.DataTextField = "codigoTurno";
            drpTurno.DataValueField = "id";
            drpTurno.DataBind();
            drpTurno.Items.Insert(0, new ListItem { Text = "", Value = "0" });
        }

        CrearFormulario();
        
        lblInfo.Text = "";
    }

    private void CargarDatos()
    {
        if (txtFecha.Text == "" || drpTurno.SelectedIndex <= 0)
            return;

        invRequisicion _requisicion = MetodosRequisicion.BuscarRequisicionPorFechaTurnoPlanta(DateTime.Parse(txtFecha.Text), int.Parse(drpTurno.SelectedValue), 1, conZupla);
        List<invRequisicionDetalle> _requisicionDetalles = _requisicion != null ?
            MetodosRequisicionDetalle.BuscarPorRequisicion(_requisicion.Id, conZupla) :
            new List<invRequisicionDetalle>();
        List<invMovimiento> _movimientos = MetodosMovimiento.BuscarPorIdsMovimiento(_requisicionDetalles.Select(reqDet => reqDet.IdMovimiento).ToList(), conZupla);

        lblId.Text = _requisicion != null ? _requisicion.Id.ToString() : "";
        for (int _linea = 1; _linea < tblRequisicion.Rows.Count; _linea++)
        {
            if (_movimientos.Any(mov => mov.IdArticulo.ToString() == tblRequisicion.Rows[_linea].Cells[1].ToolTip))
            {
                ((TextBox)tblRequisicion.Rows[_linea].Cells[1].Controls[0]).Text = string.Format("{0:n2}", _movimientos.Where(mov => mov.IdArticulo.ToString() == tblRequisicion.Rows[_linea].Cells[1].ToolTip).Select(mov => mov.Cantidad).Single());
                ((TextBox)tblRequisicion.Rows[_linea].Cells[1].Controls[0]).ToolTip = _movimientos.Where(mov => mov.IdArticulo.ToString() == tblRequisicion.Rows[_linea].Cells[1].ToolTip).Select(mov => mov.Id).Single().ToString();
            }
            else
            {
                ((TextBox)tblRequisicion.Rows[_linea].Cells[1].Controls[0]).Text = "";
                ((TextBox)tblRequisicion.Rows[_linea].Cells[1].Controls[0]).ToolTip = "";
            }

            if (_movimientos.Any(mov => mov.IdArticulo.ToString() == tblRequisicion.Rows[_linea].Cells[2].ToolTip))
            {
                ((TextBox)tblRequisicion.Rows[_linea].Cells[2].Controls[0]).Text = string.Format("{0:n2}", _movimientos.Where(mov => mov.IdArticulo.ToString() == tblRequisicion.Rows[_linea].Cells[2].ToolTip).Select(mov => mov.Cantidad).Single());
                ((TextBox)tblRequisicion.Rows[_linea].Cells[2].Controls[0]).ToolTip = _movimientos.Where(mov => mov.IdArticulo.ToString() == tblRequisicion.Rows[_linea].Cells[2].ToolTip).Select(mov => mov.Id).Single().ToString();
            }
            else
            {
                ((TextBox)tblRequisicion.Rows[_linea].Cells[2].Controls[0]).Text = "";
                ((TextBox)tblRequisicion.Rows[_linea].Cells[2].Controls[0]).ToolTip = "";
            }
        }
    }

    private void CrearFormulario()
    {
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).OrderBy(pro => pro.CodigoProducto).ToList();
        List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
        List<proMaquina> _maquinasEnPlanta = _maquinas.Where(maq => maq.IdPlanta == 1).ToList();
        List<int> _idsProductosPlanta = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla).Select(maqPro => maqPro.IdProducto).Distinct().ToList();

        bool _lineaSombreada = false;
        foreach (invProductoCartonBolsa _productoCartonBolsa in MetodosProductoCartonBolsa.ObtenerTodos(conZupla))
        {
            if (_idsProductosPlanta.Contains(_productoCartonBolsa.IdProducto) ||
                new int[] { 59, 60, 61 }.Contains(_productoCartonBolsa.IdProducto))
            {
                TableRow trProducto = new TableRow { };
                
                trProducto.Cells.AddRange(new TableCell[]
                {
                    new TableCell
                    {
                        Text = _productos.Where(pro => pro.Id == _productoCartonBolsa.IdProducto).Select(pro => pro.CodigoProducto).Single(),
                        ToolTip = _productos.Where(pro => pro.Id == _productoCartonBolsa.IdProducto).Select(pro => pro.Id.ToString()).Single(),
                        BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center                        
                    },
                    new TableCell { ToolTip = _productoCartonBolsa.IdCarton.ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                    new TableCell { ToolTip = _productoCartonBolsa.IdBolsa.ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
                });
                TextBox txtCajas = new TextBox { BorderStyle = BorderStyle.None, AutoPostBack = false };
                txtCajas.Attributes.Add("onkeydown", "enterToTab();");
                txtCajas.Font.Size = new FontUnit(8);
                txtCajas.Style.Add("text-align", "center");
                trProducto.Cells[1].Controls.Add(txtCajas);
                TextBox txtBolsas = new TextBox { BorderStyle = BorderStyle.None, AutoPostBack = false };
                txtBolsas.Attributes.Add("onkeydown", "enterToTab();");
                txtBolsas.Font.Size = new FontUnit(8);
                txtBolsas.Style.Add("text-align", "center");
                trProducto.Cells[2].Controls.Add(txtBolsas);

                if (_lineaSombreada)
                {
                    trProducto.BackColor = Color.FromName("#f1f1f1");
                    txtCajas.BackColor = Color.FromName("#f1f1f1");
                    txtBolsas.BackColor = Color.FromName("#f1f1f1");
                    _lineaSombreada = false;
                }
                else
                    _lineaSombreada = true;

                tblRequisicion.Rows.Add(trProducto);
            }
        }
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
            List<DTOProductoCartonBolsa> _productosCartonBolsaNuevos = new List<DTOProductoCartonBolsa>();
            List<DTOProductoCartonBolsa> _productosCartonBolsa = new List<DTOProductoCartonBolsa>();
            for (int _linea = 1; _linea < tblRequisicion.Rows.Count; _linea++)
            {
                if (((TextBox)tblRequisicion.Rows[_linea].Cells[1].Controls[0]).ToolTip != "" ||
                    ((TextBox)tblRequisicion.Rows[_linea].Cells[2].Controls[0]).ToolTip != "")
                {
                    _productosCartonBolsa.Add(new DTOProductoCartonBolsa
                    {
                        IdProducto = int.Parse(tblRequisicion.Rows[_linea].Cells[0].ToolTip),
                        IdCarton = ((TextBox)tblRequisicion.Rows[_linea].Cells[1].Controls[0]).ToolTip != "" ? int.Parse(tblRequisicion.Rows[_linea].Cells[1].ToolTip) : 0,
                        IdBolsa = ((TextBox)tblRequisicion.Rows[_linea].Cells[2].Controls[0]).ToolTip != "" ? int.Parse(tblRequisicion.Rows[_linea].Cells[2].ToolTip) : 0,
                        Cajas = ((TextBox)tblRequisicion.Rows[_linea].Cells[1].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblRequisicion.Rows[_linea].Cells[1].Controls[0]).Text) : 0,
                        Bolsas = ((TextBox)tblRequisicion.Rows[_linea].Cells[2].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblRequisicion.Rows[_linea].Cells[2].Controls[0]).Text) : 0
                    });
                }
                if (((TextBox)tblRequisicion.Rows[_linea].Cells[1].Controls[0]).ToolTip == "" ||
                    ((TextBox)tblRequisicion.Rows[_linea].Cells[2].Controls[0]).ToolTip == "")
                {
                    _productosCartonBolsaNuevos.Add(new DTOProductoCartonBolsa
                    {
                        IdProducto = int.Parse(tblRequisicion.Rows[_linea].Cells[0].ToolTip),
                        IdCarton = ((TextBox)tblRequisicion.Rows[_linea].Cells[1].Controls[0]).ToolTip == "" ? int.Parse(tblRequisicion.Rows[_linea].Cells[1].ToolTip) : 0,
                        IdBolsa = ((TextBox)tblRequisicion.Rows[_linea].Cells[2].Controls[0]).ToolTip == "" ? int.Parse(tblRequisicion.Rows[_linea].Cells[2].ToolTip) : 0,
                        Cajas = ((TextBox)tblRequisicion.Rows[_linea].Cells[1].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblRequisicion.Rows[_linea].Cells[1].Controls[0]).Text) : 0,
                        Bolsas = ((TextBox)tblRequisicion.Rows[_linea].Cells[2].Controls[0]).Text != "" ? decimal.Parse(((TextBox)tblRequisicion.Rows[_linea].Cells[2].Controls[0]).Text) : 0
                    });
                }
            }
            ServicioInvMovimiento.GenerarRequisicionCartonesBolsas(DateTime.Parse(txtFecha.Text), int.Parse(drpTurno.SelectedValue), 1, _productosCartonBolsaNuevos, 3, User.Identity.Name.Split('\\').ElementAt(1), false);
            ServicioInvMovimiento.ActualizarRequisicionCartonesBolsas(DateTime.Parse(txtFecha.Text), int.Parse(drpTurno.SelectedValue), 1, _productosCartonBolsa, 3, User.Identity.Name.Split('\\').ElementAt(1), false);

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

    protected void txtFecha_TextChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }

    protected void drpTurno_SelectedIndexChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }
}