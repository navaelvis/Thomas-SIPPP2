using Datos;
using Datos.General;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.App_GlobalResources;
using Transversal.Enums;

public partial class Operaciones_Productos_Productos : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de productos" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProProducto.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\enava" }.Contains(User.Identity.Name))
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
        

        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        grvProductos.DataSource = _productos;
        grvProductos.DataBind();

        if (!Page.IsPostBack)
        {
            drpCategoria.Items.Clear();
            drpCategoria.Items.Add(new ListItem("Seleccione...", "0"));
            List<proCategoria> _categorias = MetodosCategoria.ObtenerTodos(conZupla);
            foreach (proCategoria cat in _categorias)
            {
                drpCategoria.Items.Add(new ListItem(cat.CodigoCategoria, cat.Id.ToString()));
            }
            drpCategoria.SelectedIndex = -1;
            drpCategoria.DataBind();

            drpGrupoMateriaPrima.Items.Clear();
            drpGrupoMateriaPrima.Items.Add(new ListItem("Seleccione...", "0"));
            List<proGrupoMateriaPrima> _grupoMateriaPrima = MetodosGrupoMateriaPrima.ObtenerTodos(conZupla);
            foreach (proGrupoMateriaPrima _grupo in _grupoMateriaPrima)
            {
                drpGrupoMateriaPrima.Items.Add(new ListItem(_grupo.CodigoGrupoMateriaPrima, _grupo.Id.ToString()));
            }
            drpGrupoMateriaPrima.SelectedIndex = 0;
            drpGrupoMateriaPrima.DataBind();
        }

        txtPesoEspec.Attributes.Add("OnKeyPress", "txtPesoEspec_KeyPress()");
        txtKgCajaEspec.Attributes.Add("OnKeyPress", "txtKgCajaEspec_KeyPress()");
        txtKgCajaBolsaEspec.Attributes.Add("OnKeyPress", "txtKgCajaBolsaEspec_KeyPress()");
        txtGrEstucheEspec.Attributes.Add("OnKeyPress", "txtGrEstucheEspec_KeyPress()");
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();

        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        proProducto _producto = MetodosProducto.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigo.Text = _producto.CodigoProducto;
        txtDescripcion.Text = _producto.Descripcion;
        txtCodigoVentor.Text = _producto.CodigoVentor;
        txtCodigoSAP.Text = _producto.CodigoSAP;
        drpCategoria.SelectedIndex = _producto.IdCategoria.HasValue ? drpCategoria.Items.IndexOf(drpCategoria.Items.FindByValue(_producto.IdCategoria.Value.ToString())) : -1;
        drpGrupoMateriaPrima.SelectedIndex = _producto.IdGrupoMateriaPrima.HasValue ? drpGrupoMateriaPrima.Items.IndexOf(drpGrupoMateriaPrima.Items.FindByValue(_producto.IdGrupoMateriaPrima.Value.ToString())) : -1;

        CargarEspecificaciones(int.Parse(((LinkButton)sender).Text));

        lblError.Text = "";
    }

    private void CargarEspecificaciones(int pIdProducto)
    {
        List<proProductoEspecificacion> _especificaiones = MetodosProductoEspecificacion.BuscarPorIdProducto(pIdProducto, conZupla);

        grvEspecificaciones.DataSource = _especificaiones;
        grvEspecificaciones.DataBind();
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvProductos.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvProductos.SelectedIndex = fila.RowIndex;
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProProducto.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigo.Text != "")
        {
            try
            {
                proProducto _producto = new proProducto
                {
                    Id = lblId.Text != "" ? int.Parse(lblId.Text) : 0,
                    CodigoProducto = txtCodigo.Text,
                    Descripcion = txtDescripcion.Text,
                    CodigoVentor = txtCodigoVentor.Text,
                    CodigoSAP = txtCodigoSAP.Text,
                    IdCategoria = drpCategoria.SelectedIndex > 0 ? Int32.Parse(drpCategoria.SelectedValue) : (int?)null,
                    IdGrupoMateriaPrima = drpGrupoMateriaPrima.SelectedIndex > 0 ? int.Parse(drpGrupoMateriaPrima.SelectedValue) : (int?)null,
                };
                if (_producto.Id == 0)
                {
                    if(MetodosProducto.Insertar(_producto, conZupla))
                    {
                        int _id = MetodosProducto.BuscarPorCodigo(_producto.CodigoProducto, conZupla).Id;
                        List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.BuscarPorIdProducto(_id, conZupla);
                        foreach (GridViewRow _especificacion in grvEspecificaciones.Rows)
                        {
                            if(!_especificaciones.Any(esp => esp.IdProducto == _id && esp.FechaVigencia.ToShortDateString() == _especificacion.Cells[0].Text))
                            {
                                proProductoEspecificacion _espec = new proProductoEspecificacion
                                {
                                    IdProducto = _id,
                                    FechaVigencia = DateTime.Parse(_especificacion.Cells[0].Text),
                                    PesoRef = _especificacion.Cells[1].Text != "&nbsp;" ? double.Parse(_especificacion.Cells[1].Text) : (double?)null,
                                    KgCaja = _especificacion.Cells[2].Text != "&nbsp;" ? double.Parse(_especificacion.Cells[2].Text) : (double?)null,
                                    GrEstuche = _especificacion.Cells[3].Text != "&nbsp;" ? double.Parse(_especificacion.Cells[3].Text) : (double?)null,
                                    KgCajaBolsa = _especificacion.Cells[4].Text != "&nbsp;" ? double.Parse(_especificacion.Cells[4].Text) : (double?)null,
                                    ProductoEstuche = _especificacion.Cells[5].Text != "&nbsp;" ? int.Parse(_especificacion.Cells[5].Text) : (int?)null,
                                    EstucheCaja = _especificacion.Cells[6].Text != "&nbsp;" ? int.Parse(_especificacion.Cells[6].Text) : (int?)null,
                                    DiferenciaPorcentual = _especificacion.Cells[7].Text != "&nbsp;" ? decimal.Parse(_especificacion.Cells[7].Text.Replace(",", ".")) : 0,
                                    AprovechamientoDeBobina = _especificacion.Cells[8].Text != "&nbsp;" ? decimal.Parse(_especificacion.Cells[8].Text.Replace(",", ".")) : 0,

                                };
                                MetodosProductoEspecificacion.Insertar(_espec, conZupla);
                            }
                        }

                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosProducto.Actualizar(_producto, conZupla))
                    {
                        List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.BuscarPorIdProducto(_producto.Id, conZupla);
                        foreach (GridViewRow _especificacion in grvEspecificaciones.Rows)
                        {
                            if (!_especificaciones.Any(esp => esp.IdProducto == _producto.Id && esp.FechaVigencia.ToShortDateString() == _especificacion.Cells[0].Text))
                            {
                                proProductoEspecificacion _espec = new proProductoEspecificacion
                                {
                                    IdProducto = _producto.Id,
                                    FechaVigencia = DateTime.Parse(_especificacion.Cells[0].Text),
                                    PesoRef = _especificacion.Cells[1].Text != "&nbsp;" && _especificacion.Cells[1].Text != "" ? double.Parse(_especificacion.Cells[1].Text) : (double?)null,
                                    KgCaja = _especificacion.Cells[2].Text != "&nbsp;" ? double.Parse(_especificacion.Cells[2].Text) : (double?)null,
                                    GrEstuche = _especificacion.Cells[3].Text != "&nbsp;" ? double.Parse(_especificacion.Cells[3].Text) : (double?)null,
                                    KgCajaBolsa = _especificacion.Cells[4].Text != "&nbsp;" ? double.Parse(_especificacion.Cells[4].Text) : (double?)null,
                                    ProductoEstuche = _especificacion.Cells[5].Text != "&nbsp;" ? int.Parse(_especificacion.Cells[5].Text) : (int?)null,
                                    EstucheCaja = _especificacion.Cells[6].Text != "&nbsp;" ? int.Parse(_especificacion.Cells[6].Text) : (int?)null,
                                    DiferenciaPorcentual = _especificacion.Cells[7].Text != "&nbsp;" ? decimal.Parse(_especificacion.Cells[7].Text.Replace(",", ".")) : 0,
                                    AprovechamientoDeBobina = _especificacion.Cells[8].Text != "&nbsp;" ? decimal.Parse(_especificacion.Cells[8].Text.Replace(",", ".")) : 0,
                                };
                                MetodosProductoEspecificacion.Insertar(_espec, conZupla);
                            }
                        }

                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
                grvProductos.DataSource = _productos;
                grvProductos.DataBind();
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
        if (_usuario != null && _usuario.ProProducto.Substring(2, 1) != "1")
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
                //// aqui falta validar que no exista en otras relaciones como maquinaProducto, especificaciones
                if (MetodosProduccion.BuscarPorProducto(Int32.Parse(lblId.Text), conZupla) == null)
                {
                    if (MetodosProducto.Borrar(Int32.Parse(lblId.Text), conZupla))
                    {
                        lblError.Text = "Registro eliminado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }

                    List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
                    grvProductos.DataSource = _productos;
                    grvProductos.DataBind();
                }
                else
                {
                    lblError.Text = Recursos.ImposibleEliminar;
                    lblError.ForeColor = System.Drawing.Color.Red;
                }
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
        txtCodigo.Text = "";
        txtDescripcion.Text = "";
        txtCodigoVentor.Text = "";
        txtCodigoSAP.Text = "";
        drpCategoria.SelectedIndex = 0;
        drpGrupoMateriaPrima.SelectedIndex = 0;

        grvEspecificaciones.DataSource = null;
        grvEspecificaciones.DataBind();
        txtFechaDeVigencia.Text = "";
        txtPesoEspec.Text = "";
        txtKgCajaEspec.Text = "";
        txtKgCajaBolsaEspec.Text = "";
        txtGrEstucheEspec.Text = "";
        txtProductoEstucheEspec.Text = "";
        txtEstucheCajaEspec.Text = "";
        txtDiferenciaPorcentual.Text = "";
        txtAprovechamientoDeLaBobina.Text = "";

        lblError.Text = "";
    }

    protected void btnAgregarEspecificacion_Click(object sender, EventArgs e)
    {

    }

    protected void btnAceptarEspecificacion_Click(object sender, EventArgs e)
    {
        DataTable dtEspecificaciones = new DataTable();
        dtEspecificaciones.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("fechaVigencia"),
            new DataColumn("pesoRef"),
            new DataColumn("kgCaja"),
            new DataColumn("grEstuche"),
            new DataColumn("kgCajaBolsa"),
            new DataColumn("productoEstuche"),
            new DataColumn("estucheCaja"),
            new DataColumn("diferenciaPorcentual"),
            new DataColumn("aprovechamientoDeBobina")
        });
        foreach (GridViewRow _especificacion in grvEspecificaciones.Rows)
        {
            dtEspecificaciones.Rows.Add(
                _especificacion.Cells[0].Text,
                _especificacion.Cells[1].Text != "&nbsp;" ? _especificacion.Cells[1].Text : null,
                _especificacion.Cells[2].Text != "&nbsp;" ? _especificacion.Cells[2].Text : null,
                _especificacion.Cells[3].Text != "&nbsp;" ? _especificacion.Cells[3].Text : null,
                _especificacion.Cells[4].Text != "&nbsp;" ? _especificacion.Cells[4].Text : null,
                _especificacion.Cells[5].Text != "&nbsp;" ? _especificacion.Cells[5].Text : null,
                _especificacion.Cells[6].Text != "&nbsp;" ? _especificacion.Cells[6].Text : null,
                _especificacion.Cells[7].Text != "&nbsp;" ? _especificacion.Cells[7].Text : null,
                _especificacion.Cells[8].Text != "&nbsp;" ? _especificacion.Cells[7].Text : null
                );
        }
        dtEspecificaciones.Rows.Add(
            txtFechaDeVigencia.Text != "" ? txtFechaDeVigencia.Text : null,
            txtPesoEspec.Text != "" ? txtPesoEspec.Text : null,
            txtKgCajaEspec.Text != "" ? txtKgCajaEspec.Text : null,
            txtGrEstucheEspec.Text != "" ? txtGrEstucheEspec.Text : null,
            txtKgCajaBolsaEspec.Text != "" ? txtKgCajaBolsaEspec.Text : null,
            txtProductoEstucheEspec.Text != "" ? txtProductoEstucheEspec.Text : null,
            txtEstucheCajaEspec.Text != "" ? txtEstucheCajaEspec.Text : null,
            txtDiferenciaPorcentual.Text != "" ? txtDiferenciaPorcentual.Text : null,
            txtAprovechamientoDeLaBobina.Text != "" ? txtAprovechamientoDeLaBobina.Text : null
            );
        grvEspecificaciones.DataSource = dtEspecificaciones;
        grvEspecificaciones.DataBind();
    }
}