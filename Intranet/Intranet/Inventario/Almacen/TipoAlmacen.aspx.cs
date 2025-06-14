using Datos;
using Datos.General;
using Datos.Inventario;
using Dominio.General;
using Dominio.Inventario;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Inventario_Almacen_TipoAlmacen : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de tipos de almacen" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.InvTipoAlmacen.Substring(0, 1) == "1")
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

        List<invTipoAlmacen> _tipoAlmacens = MetodosTipoAlmacen.ObtenerTodos(conZupla);
        grvTipoAlmacens.DataSource = _tipoAlmacens;
        grvTipoAlmacens.DataBind();

        if (!Page.IsPostBack)
        {

        }

        DateTime _ahora = DateTime.Now;
        List<venMovimiento> _movimientos = new List<venMovimiento>();
        for (int _ano = 2012; _ano <= _ahora.Year; _ano++)
        {
            for (int _mes = 1; _mes <= 12; _mes++)
            {
                if (_ano == _ahora.Year && _mes > _ahora.Month)
                    break;

                try
                {
                    _movimientos.AddRange(Datos.Ventas.MetodosMovimiento.ObtenerTodosMes("00".Substring(0, "00".Length - _mes.ToString().Length) + _mes.ToString(),
                        _ano.ToString(), conZupla));
                }
                catch { }
            }
        }

        var x = _movimientos.Where(mov => mov.CodiProd == "0107SS").Sum(mov => mov.TipoMovi == "E" ? mov.Cantidad : mov.Cantidad * -1);
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        invTipoAlmacen _tipoAlmacen = MetodosTipoAlmacen.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigoTipoAlmacen.Text = _tipoAlmacen.CodigoTipoAlmacen;
        txtDescripcion.Text = _tipoAlmacen.Descripcion;

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvTipoAlmacens.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvTipoAlmacens.SelectedIndex = fila.RowIndex;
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
        if (_usuario != null && _usuario.InvTipoAlmacen.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigoTipoAlmacen.Text != "")
        {
            try
            {
                invTipoAlmacen _tipoAlmacen = new invTipoAlmacen
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    CodigoTipoAlmacen = txtCodigoTipoAlmacen.Text,
                    Descripcion = txtDescripcion.Text,
                    Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                };
                if (_tipoAlmacen.Id == 0)
                {
                    if (MetodosTipoAlmacen.Insertar(_tipoAlmacen, conZupla))
                    {
                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosTipoAlmacen.Actualizar(_tipoAlmacen, conZupla))
                    {
                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<invTipoAlmacen> _tipoAlmacens = MetodosTipoAlmacen.ObtenerTodos(conZupla);
                grvTipoAlmacens.DataSource = _tipoAlmacens;
                grvTipoAlmacens.DataBind();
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
        ////// verifica si tiene permisos para eliminar
        //genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        //if (_usuario != null && _usuario.InvTipoAlmacen.Substring(2, 1) != "1")
        //{
        //    lblError.Text = "No tiene permisos para realizar esta acción.";
        //    lblError.ForeColor = System.Drawing.Color.Red;
        //    return;
        //}

        //if (lblId.Text == "")
        //{
        //    lblError.Text = "Seleccione un registro para eliminar.";
        //    lblError.ForeColor = System.Drawing.Color.Red;
        //}
        //else
        //{
        //    try
        //    {
                
        //    }
        //    catch (Exception ex)
        //    {
        //        lblError.Text = ex.Message;
        //        lblError.ForeColor = System.Drawing.Color.Red;
        //    }
        //}
    }

    private void LimpiarFormulario()
    {
        lblId.Text = "";
        txtCodigoTipoAlmacen.Text = "";
        txtDescripcion.Text = "";

        lblError.Text = "";
    }
}