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

public partial class Inventario_BolsasCartones_PP2_Entrada : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Inventario";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Entrada por producto (Bobinas y Cartones)" });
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
        else if (Environment.MachineName == "ELVISNAVA")
        {
            //Response.Redirect("~/Login.aspx");
        }
        else if (Environment.MachineName != "ELVISNAVA" && Environment.MachineName != "INSPIRON7786")
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        if (!Page.IsPostBack)
        {
            List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
            List<proMaquina> _maquinasEnPlanta = _maquinas.Where(maq => maq.IdPlanta == 5).ToList();
            List<int> _idsProductosPlanta = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla).Select(maqPro => maqPro.IdProducto).Distinct().ToList();
            _idsProductosPlanta.AddRange(new int[] { 11, 14, 37, 39, 40, 41, 42, 43, 78, 79, 80 });

            drpAlmacen.Items.Insert(0, "A02");

            List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).Where(pro => _idsProductosPlanta.Contains(pro.Id)).ToList();
            List<invProductoCartonBolsa> _productosCartonBolsa = MetodosProductoCartonBolsa.BuscarPorIdsProductos(_productos.Select(pro => pro.Id).ToList(), conZupla);
            List<int> _idsArticulos = _productosCartonBolsa.Select(pro => pro.IdBolsa).ToList();
            _idsArticulos.AddRange(_productosCartonBolsa.Select(pro => pro.IdCarton).ToList());
            drpArticulo.DataSource = MetodosArticulo.ObtenerTodos(conZupla).Where(art => _idsArticulos.Contains(art.Id)).OrderBy(art => art.CodigoArticulo);
            drpArticulo.DataTextField = "codigoArticulo";
            drpArticulo.DataValueField = "id";
            drpArticulo.DataBind();
            drpArticulo.Items.Insert(0, "Seleccione...");

            CargarLocaciones();
        }

        btnGuardar.Enabled = FormularioEsValido();
    }

    private void CargarLocaciones()
    {
        List<invPasillo> _pasillos = MetodosPasillo.ObtenerTodos(conZupla).Where(pas => pas.Activo && pas.IdAlmacen.HasValue && pas.IdAlmacen.Value == 13).ToList();
        List<invNivel> _niveles = MetodosNivel.ObtenerTodos(conZupla);
        List<invPosicion> _posiciones = MetodosPosicion.ObtenerTodos(conZupla);

        foreach (invPasillo _pasillo in _pasillos.Where(pas => pas.CodigoDePasillo.StartsWith("A02")))
        {
            foreach (invNivel _nivel in _niveles)
            {
                foreach (invPosicion _posicion in _posiciones)
                {
                    drpLocacion.Items.Add(new ListItem
                    {
                        Text = _pasillo.CodigoDePasillo + "-" + _nivel.CodigoDeNivel + "-" + _posicion.CodigoDePosicion,
                        Value = _pasillo.CodigoDePasillo + "|" + _nivel.CodigoDeNivel + "|" + _posicion.CodigoDePosicion
                    });
                }
            }
        }
        drpLocacion.Items.Insert(0, "Seleccione...");

        drpLocacion.BackColor = Color.Orange;
        drpArticulo.BackColor = Color.Orange;
        txtCantidad.BackColor = Color.Orange;
        txtNumeroDeLote.BackColor = Color.Orange;

        btnGuardar.Enabled = FormularioEsValido();
    }

    protected void drpLocacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpLocacion.SelectedIndex > 0)
            drpLocacion.BackColor = Color.Transparent;
        else
            drpLocacion.BackColor = Color.Orange;

        btnGuardar.Enabled = FormularioEsValido();
    }

    protected void drpArticulo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpArticulo.SelectedIndex > 0)
            drpArticulo.BackColor = Color.Transparent;
        else
            drpArticulo.BackColor = Color.Orange;

        btnGuardar.Enabled = FormularioEsValido();
    }

    protected void txtNumeroDeLote_TextChanged(object sender, EventArgs e)
    {
        if (txtNumeroDeLote.Text != "")
            txtNumeroDeLote.BackColor = Color.Transparent;
        else
            txtNumeroDeLote.BackColor = Color.Orange;

        btnGuardar.Enabled = FormularioEsValido();
    }

    protected void txtCantidad_TextChanged(object sender, EventArgs e)
    {
        if (txtCantidad.Text != "")
        {
            txtCantidad.BackColor = Color.Transparent;
            txtCantidad.Text = txtCantidad.Text.Replace(".", ",");

            txtNumeroDeLote.Focus();
        }
        else
            txtCantidad.BackColor = Color.Orange;

        btnGuardar.Enabled = FormularioEsValido();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.InvMovimiento.Substring(1, 1) != "1")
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
            string[] _parametros = drpLocacion.SelectedValue.Split('|');
            if (ServicioInvMovimiento.GenerarMovimientoDeInventarioDeBolsaCartonAprobadoDeEntrada(
                drpLocacion.SelectedValue.Substring(0, 3),
                drpLocacion.SelectedValue.Substring(0, 6),
                drpLocacion.SelectedValue.Substring(7, 2),
                drpLocacion.SelectedValue.Substring(10, 3),
                int.Parse(drpArticulo.SelectedValue),
                decimal.Parse(txtCantidad.Text),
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
                lblInfo.ForeColor = System.Drawing.Color.Green;
            }
        }
        catch (Exception ex)
        {
            lblInfo.Text = ex.Message;
            lblInfo.ForeColor = System.Drawing.Color.Red;
        }
    }

    private bool FormularioEsValido()
    {
        lblInfo.Text = "";

        return drpAlmacen.SelectedIndex == 0 &&
            drpLocacion.SelectedIndex > 0 &&
            drpArticulo.SelectedIndex > 0 &&
            txtCantidad.Text != "" &&
            txtNumeroDeLote.Text != "";
    }
}