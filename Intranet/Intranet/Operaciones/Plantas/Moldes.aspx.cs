using Datos;
using Datos.General;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Moldes_Moldes : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de moldes" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProMolde.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\matencio" }.Contains(User.Identity.Name))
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

        List<proMolde> _moldes = MetodosMolde.ObtenerTodos(conZupla);
        grvMoldes.DataSource = _moldes;
        grvMoldes.DataBind();

        if (!IsPostBack)
        {
            //List<int> _idsMaquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 4).Select(maq => maq.Id).ToList();
            //List<proMaquinaProducto> _maquinaProductos = MetodosMaquinaProducto.ObtenerTodos(conZupla).Where(maq => _idsMaquinasEnPlanta.Contains(maq.IdMaquina)).ToList();
            drpProductos.DataSource = MetodosProducto.ObtenerTodos(conZupla);//.Where(pro => _maquinaProductos.Any(maq => maq.IdProducto == pro.Id)).ToList();
            drpProductos.DataTextField = "codigoProducto";
            drpProductos.DataValueField = "id";
            drpProductos.DataBind();

            drpProductos.Items.Insert(0, new ListItem("Seleccione..."));
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        proMolde _molde = MetodosMolde.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtNombre.Text = _molde.Nombre;
        txtDescripcion.Text = _molde.Descripcion;
        txtCavidades.Text = _molde.Cavidades.ToString();
        drpProductos.SelectedIndex = drpProductos.Items.IndexOf(drpProductos.Items.FindByValue(_molde.IdProducto.ToString()));

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvMoldes.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvMoldes.SelectedIndex = fila.RowIndex;
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProMolde.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtNombre.Text != "")
        {
            try
            {
                proMolde _molde = new proMolde
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    Nombre = txtNombre.Text,
                    Descripcion = txtDescripcion.Text,
                    Cavidades = txtCavidades.Text != "" ? int.Parse(txtCavidades.Text) : 0,
                    IdProducto = int.Parse(drpProductos.SelectedValue)
                };
                if (_molde.Id == 0)
                {
                    if (MetodosMolde.Insertar(_molde, conZupla))
                    {
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosMolde.Actualizar(_molde, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<proMolde> _moldes = MetodosMolde.ObtenerTodos(conZupla);
                grvMoldes.DataSource = _moldes;
                grvMoldes.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                lblError.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProMolde.Substring(2, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (lblId.Text == "")
        {
            lblError.Text = "Seleccione un registro para eliminar.";
            lblError.ForeColor = System.Drawing.Color.Red;
        }
        else
        {
            try
            {
                if (MetodosMolde.Borrar(Int32.Parse(lblId.Text), conZupla))
                {
                    lblError.Text = "Registro eliminado con éxito.";
                    lblError.ForeColor = System.Drawing.Color.Green;
                }

                List<proMolde> _moldes = MetodosMolde.ObtenerTodos(conZupla);
                grvMoldes.DataSource = _moldes;
                grvMoldes.DataBind();
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                lblError.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    private void LimpiarFormulario()
    {
        lblId.Text = "";
        txtNombre.Text = "";
        txtDescripcion.Text = "";
        txtCavidades.Text = "";
        drpProductos.SelectedIndex = 0;

        lblError.Text = "";
    }
}