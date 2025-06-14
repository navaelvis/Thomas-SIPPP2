using Aplicacion.Inventario;
using Datos;
using Datos.General;
using Datos.Inventario;
using Datos.Produccion;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_ProductosTerminados_InventarioFisico_RegistroDeConteo : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Registro de conteo" });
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
            EstadoInicialPorEstiba();
            EstadoInicialPorNivel();
        }

        List<invTeorico> _teoricos = MetodosTeorico.ObtenerTodos(conZupla);
        List<invExistencia> _existencias = MetodosExistencia.ObtenerTodos(conZupla);
    }

    private void EstadoInicialPorNivel()
    {
        drpAlmacenPorNivel.BackColor = Color.Orange;
        drpLocacionPorNivel.BackColor = Color.Transparent;
        drpProductoPorNivel.BackColor = Color.Transparent;
        txtCantidadPorNivel.Text = "";
        txtLotePorNivel.Text = "";

        drpLocacionPorNivel.Items.Clear();
        drpProductoPorNivel.Items.Clear();

        drpAlmacenPorNivel.DataSource = MetodosAlmacen.BuscarPorTipoAlmacen(4, conZupla);
        drpAlmacenPorNivel.DataTextField = "codigoAlmacen";
        drpAlmacenPorNivel.DataValueField = "id";
        drpAlmacenPorNivel.DataBind();
        drpAlmacenPorNivel.Items.Insert(0, "Seleccione...");

        drpLocacionPorNivel.Items.Add("Seleccione almacén");
        drpProductoPorNivel.Items.Add("Seleccione almacén");

        for (int _estiba = 1; _estiba <= 10; _estiba++)
        {
            drpEstibaDesdePorNivel.Items.Add("E" + _estiba.ToString().PadLeft(2, '0'));
            drpEstibaHastaPorNivel.Items.Add("E" + _estiba.ToString().PadLeft(2, '0'));
        }
    }

    private void EstadoInicialPorEstiba()
    {
        drpAlmacen.BackColor = Color.Orange;
        drpLocacion.BackColor = Color.Transparent;
        drpProducto.BackColor = Color.Transparent;
        txtCantidad.Text = "";
        txtLote.Text = "";

        drpLocacion.Items.Clear();
        drpProducto.Items.Clear();

        drpAlmacen.DataSource = MetodosAlmacen.BuscarPorTipoAlmacen(4, conZupla);
        drpAlmacen.DataTextField = "codigoAlmacen";
        drpAlmacen.DataValueField = "id";
        drpAlmacen.DataBind();
        drpAlmacen.Items.Insert(0, "Seleccione...");

        drpLocacion.Items.Add("Seleccione almacén");
        drpProducto.Items.Add("Seleccione almacén");
    }

    protected void drpAlmacen_SelectedIndexChanged(object sender, EventArgs e)
    {
        EstadoInicialPorNivel();
        if (drpAlmacen.SelectedIndex > 0)
        {
            drpLocacion.Items.Clear();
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

            drpLocacion.Items.Add("Seleccione almacén");
            drpProducto.Items.Add("Seleccione almacén");

            drpLocacion.SelectedIndex = 0;
            drpProducto.SelectedIndex = 0;

            drpAlmacen.BackColor = Color.Orange;
            drpLocacion.BackColor = Color.Transparent;
            drpProducto.BackColor = Color.Transparent;
        }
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

        try
        {
            if (ServicioInvProductoTerminado.GenerarRegistroDeConteo(
                drpLocacion.Text.Replace("-", "").Replace("|", ""),
                int.Parse(drpProducto.SelectedValue),
                int.Parse(txtCantidad.Text),
                txtLote.Text,
                User.Identity.Name.Split('\\').ElementAt(1)))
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
        catch (Exception ex)
        {
            lblInfo.Text = ex.Message;
            lblInfo.ForeColor = System.Drawing.Color.Green;
        }
    }

    private bool FormularioEsValido()
    {
        lblInfo.Text = "";

        return (drpAlmacen.SelectedIndex > 0 && drpLocacion.SelectedIndex > 0 && drpProducto.SelectedIndex > 0 && txtCantidad.Text != "") ||
               (drpAlmacenPorNivel.SelectedIndex > 0 && drpLocacionPorNivel.SelectedIndex > 0 && drpProductoPorNivel.SelectedIndex > 0 && txtCantidadPorNivel.Text != "");
    }

    protected void drpAlmacenPorNivel_SelectedIndexChanged(object sender, EventArgs e)
    {
        EstadoInicialPorEstiba();
        if (drpAlmacenPorNivel.SelectedIndex > 0)
        {
            drpLocacionPorNivel.Items.Clear();
            drpLocacionPorNivel.DataSource = ServicioInvProductoTerminado.ObtenerPasillosParaRegistrarMovimimientosPorNivel(int.Parse(drpAlmacenPorNivel.SelectedValue));
            drpLocacionPorNivel.DataTextField = "CodigoDePasillo";
            drpLocacionPorNivel.DataValueField = "IdPasillo";
            drpLocacionPorNivel.DataBind();
            drpLocacionPorNivel.Items.Insert(0, "Seleccione...");

            drpProductoPorNivel.DataSource = MetodosProducto.ObtenerTodos(conZupla);
            drpProductoPorNivel.DataTextField = "codigoProducto";
            drpProductoPorNivel.DataValueField = "id";
            drpProductoPorNivel.DataBind();
            drpProductoPorNivel.Items.Insert(0, "Seleccione...");

            drpAlmacenPorNivel.BackColor = Color.Transparent;
            drpLocacionPorNivel.BackColor = Color.Orange;
            drpProductoPorNivel.BackColor = Color.Orange;
        }
        else
        {
            drpLocacionPorNivel.Items.Clear();
            drpProductoPorNivel.Items.Clear();

            drpLocacionPorNivel.Items.Add("Seleccione almacén");
            drpProductoPorNivel.Items.Add("Seleccione almacén");

            drpLocacionPorNivel.SelectedIndex = 0;
            drpProductoPorNivel.SelectedIndex = 0;

            drpAlmacenPorNivel.BackColor = Color.Orange;
            drpLocacionPorNivel.BackColor = Color.Transparent;
            drpProductoPorNivel.BackColor = Color.Transparent;
        }
    }

    protected void drpLocacionPorNivel_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpLocacionPorNivel.SelectedIndex > 0)
            drpLocacionPorNivel.BackColor = Color.Transparent;
        else
            drpLocacionPorNivel.BackColor = Color.Orange;
    }

    protected void btnGuardarPorNivel_Click(object sender, EventArgs e)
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

        try
        {
            int _desdePosicion = int.Parse(drpEstibaDesdePorNivel.SelectedItem.Text.Substring(1));
            int _hastaPosicion = int.Parse(drpEstibaHastaPorNivel.SelectedItem.Text.Substring(1));
            for (int _estiba = _desdePosicion; _estiba <= _hastaPosicion; _estiba++)
            {
                if (ServicioInvProductoTerminado.GenerarRegistroDeConteo(
                (drpLocacionPorNivel.Text + "E" + _estiba.ToString().PadLeft(2, '0')).Replace("-", "").Replace("|", ""),
                int.Parse(drpProductoPorNivel.SelectedValue),
                int.Parse(txtCantidadPorNivel.Text),
                txtLotePorNivel.Text,
                User.Identity.Name.Split('\\').ElementAt(1)))
                {
                    lblInfo.Text = "Registro actualizado con éxito.";
                    lblInfo.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblInfo.Text = "Error en el registro de la información. Cosulte al administrador del sistema.";
                    lblInfo.ForeColor = System.Drawing.Color.Green;

                    break;
                }
            }
        }
        catch (Exception ex)
        {
            lblInfo.Text = ex.Message;
            lblInfo.ForeColor = System.Drawing.Color.Green;
        }
    }
}