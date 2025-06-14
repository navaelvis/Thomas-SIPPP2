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

public partial class Inventario_BolsasCartones_Traslado : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Traslado de ubicación de insumos" });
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
            drpAlmacenOrigen.BackColor = Color.Orange;

            drpAlmacenOrigen.DataSource = MetodosAlmacen.BuscarPorTipoAlmacen(4, conZupla);
            drpAlmacenOrigen.DataTextField = "codigoAlmacen";
            drpAlmacenOrigen.DataValueField = "id";
            drpAlmacenOrigen.DataBind();
            drpAlmacenOrigen.Items.Insert(0, "Seleccione...");

            drpLocacionOrigen.Items.Add("Seleccione almacén");
            drpProductoOrigen.Items.Add("Seleccione almacén");
            //drpEstibadoOrigen.Items.Add("Seleccione producto");

            drpAlmacenDestino.BackColor = Color.Orange;

            drpAlmacenDestino.DataSource = MetodosAlmacen.BuscarPorTipoAlmacen(4, conZupla);
            drpAlmacenDestino.DataTextField = "codigoAlmacen";
            drpAlmacenDestino.DataValueField = "id";
            drpAlmacenDestino.DataBind();
            drpAlmacenDestino.Items.Insert(0, "Seleccione...");

            drpLocacionDestino.Items.Add("Seleccione almacén");
        }

        btnGuardar.Enabled = FormularioEsValido();
        btnGuardar.BackColor = btnGuardar.Enabled ? Color.Green : Color.Orange;
    }

    protected void drpAlmacenOrigen_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpAlmacenOrigen.SelectedIndex > 0)
        {
            drpLocacionOrigen.Items.Clear();
            List<invPasillo> _pasillos = MetodosPasillo.ObtenerTodos(conZupla).Where(pas => pas.Activo && pas.IdAlmacen.ToString() == drpAlmacenOrigen.SelectedValue).ToList();
            List<invNivel> _niveles = MetodosNivel.ObtenerTodos(conZupla);
            List<invPosicion> _posiciones = MetodosPosicion.ObtenerTodos(conZupla);

            foreach (invPasillo _pasillo in _pasillos)
            {
                foreach (invNivel _nivel in _niveles)
                {
                    foreach (invPosicion _posicion in _posiciones)
                    {
                        drpLocacionOrigen.Items.Add(new ListItem {
                            Text = drpAlmacenOrigen.SelectedItem.Text + "-" + _pasillo.CodigoDePasillo + "-" + _nivel.CodigoDeNivel + "-" + _posicion.CodigoDePosicion,
                            Value = drpAlmacenOrigen.SelectedItem.Text + "|" + _pasillo.CodigoDePasillo + "|" + _nivel.CodigoDeNivel + "|" + _posicion.CodigoDePosicion
                        });
                    }
                }
            }
            drpLocacionOrigen.Items.Insert(0, "Seleccione...");

            drpProductoOrigen.DataSource = MetodosProducto.ObtenerTodos(conZupla);
            drpProductoOrigen.DataTextField = "codigoProducto";
            drpProductoOrigen.DataValueField = "id";
            drpProductoOrigen.DataBind();
            drpProductoOrigen.Items.Insert(0, "Seleccione...");

            drpAlmacenOrigen.BackColor = Color.Transparent;
            drpLocacionOrigen.BackColor = Color.Orange;
            drpProductoOrigen.BackColor = Color.Orange;
        }
        else
        {
            drpLocacionOrigen.Items.Clear();
            drpProductoOrigen.Items.Clear();
            //drpEstibadoOrigen.Items.Clear();

            drpLocacionOrigen.Items.Add("Seleccione almacén");
            drpProductoOrigen.Items.Add("Seleccione almacén");
            //drpEstibadoOrigen.Items.Add("Seleccione producto");

            drpLocacionOrigen.SelectedIndex = 0;
            drpProductoOrigen.SelectedIndex = 0;
            //drpEstibadoOrigen.SelectedIndex = 0;

            drpAlmacenOrigen.BackColor = Color.Orange;
            drpLocacionOrigen.BackColor = Color.Transparent;
            drpProductoOrigen.BackColor = Color.Transparent;
        }

        btnGuardar.Enabled = FormularioEsValido();
        btnGuardar.BackColor = btnGuardar.Enabled ? Color.Green : Color.Orange;
    }

    protected void drpProductoOrigen_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpProductoOrigen.SelectedIndex > 0)
        {
            drpProductoOrigen.BackColor = Color.Transparent;
            List<invEstibado> _presentaciones = MetodosEstibado.ObtenerTodos(conZupla).Where(pre => pre.IdProducto.ToString() == drpProductoOrigen.SelectedValue).ToList();

            if (_presentaciones.Count > 0)
            {
                //drpEstibadoOrigen.DataSource = _presentaciones;
                //drpEstibadoOrigen.DataTextField = "codigoDeEstibado";
                //drpEstibadoOrigen.DataValueField = "id";
                //drpEstibadoOrigen.DataBind();
                //drpEstibadoOrigen.Items.Insert(0, "Seleccione...");
                //drpEstibadoOrigen.SelectedIndex = drpEstibadoOrigen.Items.Count == 2 ? 1 : 0;
                //drpEstibadoOrigen.Enabled = drpEstibadoOrigen.Items.Count > 2;
            }
            else
            {
                //drpEstibadoOrigen.Items.Clear();
                //drpEstibadoOrigen.Enabled = false;
            }
        }
        else
        {
            drpProductoOrigen.BackColor = Color.Orange;

            //drpEstibadoOrigen.Items.Clear();
            //drpEstibadoOrigen.Enabled = false;
        }

        btnGuardar.Enabled = FormularioEsValido();
        btnGuardar.BackColor = btnGuardar.Enabled ? Color.Green : Color.Orange;
    }

    protected void drpLocacionOrigen_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpLocacionOrigen.SelectedIndex > 0)
        {
            drpLocacionOrigen.BackColor = Color.Transparent;
        }
        else
        {
            drpLocacionOrigen.BackColor = Color.Orange;
        }

        btnGuardar.Enabled = FormularioEsValido();
        btnGuardar.BackColor = btnGuardar.Enabled ? Color.Green : Color.Orange;
    }

    //protected void drpEstibadoOrigen_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (drpEstibadoOrigen.SelectedIndex > 0)
    //    {
    //        drpEstibadoOrigen.BackColor = Color.Transparent;
    //    }
    //    else
    //    {
    //        drpEstibadoOrigen.BackColor = Color.Orange;
    //    }

    //    btnGuardar.Enabled = FormularioEsValido();
    //    btnGuardar.BackColor = btnGuardar.Enabled ? Color.Green : Color.Orange;
    //}

    //protected void chkCompletaOrigen_CheckedChanged(object sender, EventArgs e)
    //{
    //    //txtCantidadOrigen.Enabled = !chkCompletaOrigen.Checked;

    //    btnGuardar.Enabled = FormularioEsValido();
    //    btnGuardar.BackColor = btnGuardar.Enabled ? Color.Green : Color.Orange;
    //}

    protected void drpAlmacenDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpAlmacenDestino.SelectedIndex > 0)
        {
            drpLocacionDestino.Items.Clear();
            List<invPasillo> _pasillos = MetodosPasillo.ObtenerTodos(conZupla).Where(pas => pas.Activo && pas.IdAlmacen.ToString() == drpAlmacenDestino.SelectedValue).ToList();
            List<invNivel> _niveles = MetodosNivel.ObtenerTodos(conZupla);
            List<invPosicion> _posiciones = MetodosPosicion.ObtenerTodos(conZupla);

            foreach (invPasillo _pasillo in _pasillos)
            {
                foreach (invNivel _nivel in _niveles)
                {
                    foreach (invPosicion _posicion in _posiciones)
                    {
                        drpLocacionDestino.Items.Add(new ListItem
                        {
                            Text = drpAlmacenDestino.SelectedItem.Text + "-" + _pasillo.CodigoDePasillo + "-" + _nivel.CodigoDeNivel + "-" + _posicion.CodigoDePosicion,
                            Value = drpAlmacenDestino.SelectedItem.Text + "|" + _pasillo.CodigoDePasillo + "|" + _nivel.CodigoDeNivel + "|" + _posicion.CodigoDePosicion
                        });
                    }
                }
            }
            drpLocacionDestino.Items.Insert(0, "Seleccione...");

            drpAlmacenDestino.BackColor = Color.Transparent;
            drpLocacionDestino.BackColor = Color.Orange;
        }
        else
        {
            drpLocacionDestino.Items.Clear();
            drpLocacionDestino.Items.Add("Seleccione almacén");
            drpLocacionDestino.SelectedIndex = 0;

            drpAlmacenDestino.BackColor = Color.Orange;
            drpLocacionDestino.BackColor = Color.Transparent;
        }

        btnGuardar.Enabled = FormularioEsValido();
        btnGuardar.BackColor = btnGuardar.Enabled ? Color.Green : Color.Orange;
    }

    protected void drpLocacionDestino_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpLocacionDestino.SelectedIndex > 0)
        {
            drpLocacionDestino.BackColor = Color.Transparent;
        }
        else
        {
            drpLocacionDestino.BackColor = Color.Orange;
        }

        btnGuardar.Enabled = FormularioEsValido();
        btnGuardar.BackColor = btnGuardar.Enabled ? Color.Green : Color.Orange;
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

        string[] _parametrosOrigen = drpLocacionOrigen.SelectedValue.Split('|');
        string[] _parametrosDestino = drpLocacionDestino.SelectedValue.Split('|');
        if (ServicioInvMovimiento.GenerarMovimientoDeTrasladoDeBolsaCartonAprobado(
            _parametrosOrigen.ElementAt(0),
            _parametrosOrigen.ElementAt(1),
            _parametrosOrigen.ElementAt(2),
            _parametrosOrigen.ElementAt(3),
            int.Parse(drpProductoOrigen.SelectedValue),
            int.Parse(txtCantidadOrigen.Text), 
            _parametrosDestino.ElementAt(0),
            _parametrosDestino.ElementAt(1),
            _parametrosDestino.ElementAt(2),
            _parametrosDestino.ElementAt(3),
            User.Identity.Name.Split('\\').ElementAt(1)
            )
            )
        {
            lblInfo.Text = "Registro actualizado con éxito.";
            lblInfo.ForeColor = System.Drawing.Color.Green;
        }
        else
        {
            lblInfo.Text = "Error en el registro de la información. Cosulte al administrador del sistema.";
            lblInfo.ForeColor = System.Drawing.Color.Green;
        }
    }

    private bool FormularioEsValido()
    {
        lblInfo.Text = "";

        return (drpAlmacenOrigen.SelectedIndex > 0 &&
            drpLocacionOrigen.SelectedIndex > 0 &&
            drpProductoOrigen.SelectedIndex > 0
            //(drpEstibadoOrigen.Items.Count > 0 ? drpEstibadoOrigen.SelectedIndex > 0 : true)
            ) &&
            (drpAlmacenDestino.SelectedIndex > 0 &&
            drpLocacionDestino.SelectedIndex > 0) &&
            drpLocacionOrigen.SelectedIndex != drpLocacionDestino.SelectedIndex;
    }
}