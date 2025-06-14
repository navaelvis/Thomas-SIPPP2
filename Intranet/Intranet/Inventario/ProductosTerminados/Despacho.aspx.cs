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
using Transversal.Enums;

public partial class Inventario_ProductosTerminados_Despacho : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Salida por despacho" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvProductoTerminadoMovimiento.Substring(0, 1) == "1")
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
            drpAlmacen.BackColor = Color.Orange;

            drpAlmacen.DataSource = MetodosAlmacen.BuscarPorTipoAlmacen(4, conZupla);
            drpAlmacen.DataTextField = "codigoAlmacen";
            drpAlmacen.DataValueField = "id";
            drpAlmacen.DataBind();
            drpAlmacen.Items.Insert(0, "Seleccione...");

            drpLocacion.Items.Add("Seleccione almacén");
            drpProducto.Items.Add("Seleccione almacén");
            drpEstibado.Items.Add("Seleccione producto");
        }

        btnGuardar.Enabled = FormularioEsValido();
    }

    protected void drpAlmacen_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpAlmacen.SelectedIndex > 0)
        {
            drpLocacion.Items.Clear();
            //List<invPasillo> _pasillos = MetodosPasillo.ObtenerTodos(conZupla).Where(pas => pas.Activo && pas.IdAlmacen.ToString() == drpAlmacen.SelectedValue).ToList();
            //List<invNivel> _niveles = MetodosNivel.ObtenerTodos(conZupla);
            //List<invPosicion> _posiciones = MetodosPosicion.ObtenerTodos(conZupla);

            //foreach (invPasillo _pasillo in _pasillos)
            //{
            //    foreach (invNivel _nivel in _niveles)
            //    {
            //        foreach (invPosicion _posicion in _posiciones)
            //        {
            //            drpLocacion.Items.Add(new ListItem {
            //                //Text = drpAlmacen.SelectedItem.Text + "-" + _pasillo.CodigoDePasillo + "-" + _nivel.CodigoDeNivel + "-" + _posicion.CodigoDePosicion,
            //                //Value = drpAlmacen.SelectedItem.Text + "|" + _pasillo.CodigoDePasillo + "|" + _nivel.CodigoDeNivel + "|" + _posicion.CodigoDePosicion
            //                Text = _pasillo.CodigoDePasillo + "-" + _nivel.CodigoDeNivel + "-" + _posicion.CodigoDePosicion,
            //                Value = _pasillo.CodigoDePasillo + "|" + _nivel.CodigoDeNivel + "|" + _posicion.CodigoDePosicion
            //            });
            //        }
            //    }
            //}

            drpLocacion.DataSource = ServicioInvProductoTerminado.ObtenerPasillosParaRegistrarMovimimientos(int.Parse(drpAlmacen.SelectedValue));
            drpLocacion.DataTextField = "CodigoDePasillo";
            drpLocacion.DataValueField = "IdPasillo";
            drpLocacion.DataBind();
            drpLocacion.Items.Insert(0, "Seleccione...");
            
            drpProducto.DataSource = MetodosProducto.ObtenerTodos(conZupla);
            drpProducto.DataTextField = "codigoProducto";
            drpProducto.DataValueField = "id";
            drpProducto.DataBind();
            drpProducto.Items.Insert(0, "Seleccione...");

            drpAlmacen.BackColor = Color.Transparent;
            drpLocacion.BackColor = Color.Orange;
            drpProducto.BackColor = Color.Orange;
        }
        else
        {
            drpLocacion.Items.Clear();
            drpProducto.Items.Clear();
            drpEstibado.Items.Clear();

            drpLocacion.Items.Add("Seleccione almacén");
            drpProducto.Items.Add("Seleccione almacén");
            drpEstibado.Items.Add("Seleccione producto");
            
            drpLocacion.SelectedIndex = 0;
            drpProducto.SelectedIndex = 0;
            drpEstibado.SelectedIndex = 0;

            drpAlmacen.BackColor = Color.Orange;
            drpLocacion.BackColor = Color.Transparent;
            drpProducto.BackColor = Color.Transparent;
        }

        btnGuardar.Enabled = FormularioEsValido();
    }

    protected void drpProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpProducto.SelectedIndex > 0)
        {
            drpProducto.BackColor = Color.Transparent;
            List<invEstibado> _presentaciones = MetodosEstibado.ObtenerTodos(conZupla).Where(pre => pre.IdProducto.ToString() == drpProducto.SelectedValue).ToList();

            if (_presentaciones.Count > 0)
            {
                drpEstibado.DataSource = _presentaciones;
                drpEstibado.DataTextField = "codigoDeEstibado";
                drpEstibado.DataValueField = "id";
                drpEstibado.DataBind();
                drpEstibado.Items.Insert(0, "Seleccione...");
                drpEstibado.SelectedIndex = drpEstibado.Items.Count == 2 ? 1 : 0;
                drpEstibado.Enabled = drpEstibado.Items.Count > 2;
            }
            else
            {
                drpEstibado.Items.Clear();
                drpEstibado.Enabled = false;
            }
        }
        else
        {
            drpProducto.BackColor = Color.Orange;

            drpEstibado.Items.Clear();
            drpEstibado.Enabled = false;
        }

        btnGuardar.Enabled = FormularioEsValido();
    }

    protected void drpLocacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpLocacion.SelectedIndex > 0)
        {
            drpLocacion.BackColor = Color.Transparent;
        }
        else
        {
            drpLocacion.BackColor = Color.Orange;
        }

        btnGuardar.Enabled = FormularioEsValido();
    }

    protected void drpEstibado_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpEstibado.SelectedIndex > 0)
        {
            drpEstibado.BackColor = Color.Transparent;
        }
        else
        {
            drpEstibado.BackColor = Color.Orange;
        }

        btnGuardar.Enabled = FormularioEsValido();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.InvProductoTerminadoMovimiento.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (!FormularioEsValido())
        {
            lblInfo.Text = "Revise la información, vuleva a intentar";
            lblInfo.ForeColor = Color.Red;

            return;
        }

        string[] _parametros = drpLocacion.SelectedValue.Split('|');
        if (ServicioInvProductoTerminado.GenerarMovimientoProductoTerminadoAprobadoDeDespacho(
            _parametros.ElementAt(0),
            _parametros.ElementAt(1),
            _parametros.ElementAt(2),
            //_parametros.ElementAt(3),
            int.Parse(drpProducto.SelectedValue),
            int.Parse(drpEstibado.SelectedValue),
            chkCompleta.Checked,
            !chkCompleta.Checked ? int.Parse(txtCantidad.Text) : 0,
            txtNumeroDeLote.Text,
            User.Identity.Name.Split('\\').ElementAt(1))
            )
        {
            lblInfo.Text = "Registro actualizado con éxito.";
            lblInfo.ForeColor = System.Drawing.Color.Green;
        }
        else
        {
            lblInfo.Text = "Error en el registro de la información. Cosulte al administrador del sistema.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
        }
    }

    private bool FormularioEsValido()
    {
        lblInfo.Text = "";

        return drpAlmacen.SelectedIndex > 0 &&
            drpLocacion.SelectedIndex > 0 &&
            drpProducto.SelectedIndex > 0 &&
            (drpEstibado.Items.Count > 0 ? drpEstibado.SelectedIndex > 0 : true) &&
            txtNumeroDeLote.Text != "";
    }

    protected void chkCompleta_CheckedChanged(object sender, EventArgs e)
    {
        txtCantidad.Enabled = !chkCompleta.Checked;

        btnGuardar.Enabled = FormularioEsValido();
    }

    protected void txtNumeroDeLote_TextChanged(object sender, EventArgs e)
    {

    }
}