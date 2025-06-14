using AjaxControlToolkit;
using Datos;
using Datos.Compras;
using Datos.General;
using Dominio.Compras;
using Dominio.General;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_Proveedores_Proveedores : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de tipos de proveedor" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComProveedor.Substring(0, 1) == "1")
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

        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla).OrderBy(pro => pro.NombreProveedor).ToList();
        grvProveedores.DataSource = _proveedores;
        grvProveedores.DataBind();

        if (!Page.IsPostBack)
        {
            //// carga requisitos
            DataTable dtRequisitos = new DataTable();
            dtRequisitos.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("id"),
                new DataColumn("nombreRequisito"),
                new DataColumn("entregado")
            });
            List<comRequisito> _requisitos = MetodosRequisito.ObtenerTodos(conZupla);
            foreach (comRequisito _requisito in _requisitos)
            {
                dtRequisitos.Rows.Add(_requisito.Id,
                    _requisito.NombreRequisito,
                    false);
            }
            grvRequisitos.DataSource = dtRequisitos;
            grvRequisitos.DataBind();
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        comProveedor _proveedor = MetodosProveedor.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtNombreProveedor.Text = _proveedor.NombreProveedor;
        txtRazonSocial.Text = _proveedor.RazonSocial;
        txtDirección.Text = _proveedor.Direccion;
        txtRif.Text = _proveedor.Rif;
        txtNit.Text = _proveedor.Nit;
        txtTelefs.Text = _proveedor.Telefonos;
        txtFaxs.Text = _proveedor.Faxs;
        txtSitioWeb.Text = _proveedor.SitioWeb;
        txtFechaIngreso.Text = _proveedor.FechaIngreso.HasValue ? _proveedor.FechaIngreso.Value.ToString("dd/MM/yyyy") : "";
        chkActivo.Checked = _proveedor.Activo;
        chkCritico.Checked = _proveedor.Critico;
        
        //// carga los tipos de proveedor asociados al proveedor
        grvTipoProveedor.DataSource = MetodosProveedorTipoProveedor.BuscarPorIdProveedor(_proveedor.Id, conZupla);
        grvTipoProveedor.DataBind();

        //// carga contactos asociados al Proveedor
        grvContactos.DataSource = MetodosContacto.ObtenerTodos(conZupla)
                                  .Where(con => con.IdProveedor.ToString() == lblId.Text).ToList();
        grvContactos.DataBind();

        //// carga requisitos del proveedor
        List<comProveedorRequisito> _proveedorRequisitos = MetodosProveedorRequisito.BuscarPorIdProveedor(_proveedor.Id, conZupla);
        foreach (GridViewRow _requisito in grvRequisitos.Rows)
        {
            if (_proveedorRequisitos.Any(pro => pro.IdRequisito.ToString() == _requisito.Cells[0].Text))
                ((CheckBox)_requisito.Cells[2].Controls[1]).Checked = _proveedorRequisitos.Where(pro => pro.IdRequisito.ToString() == _requisito.Cells[0].Text)
                    .Select(provReq => provReq.Entregado).Single();
        }

        lblInfo.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvProveedores.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
            {
                grvProveedores.SelectedIndex = fila.RowIndex;
                grvProveedores.SelectedRow.Focus();
            }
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
        if (_usuario != null && _usuario.ComProveedor.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtNombreProveedor.Text != "")
        {
            try
            {
                comProveedor _proveedor = new comProveedor
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    NombreProveedor = txtNombreProveedor.Text,
                    RazonSocial = txtRazonSocial.Text,
                    Direccion = txtDirección.Text,
                    Rif = txtRif.Text,
                    Nit = txtNit.Text,
                    Telefonos = txtTelefs.Text,
                    FechaIngreso = txtFechaIngreso.Text != "" ? DateTime.Parse(txtFechaIngreso.Text) : (DateTime?)null,
                    Activo = chkActivo.Checked,
                    Critico = chkCritico.Checked,
                    Faxs = txtFaxs.Text,
                    SitioWeb = txtSitioWeb.Text,
                    Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                };
                DateTime temp;
                _proveedor.FechaIngreso = DateTime.TryParse(txtFechaIngreso.Text, out temp) ? DateTime.Parse(txtFechaIngreso.Text) : (DateTime?)null;
                
                if (_proveedor.Id == 0)
                {
                    if (MetodosProveedor.Insertar(_proveedor, conZupla))
                    {
                        int idProveedor = MetodosProveedor.BuscarPorNombre(_proveedor.NombreProveedor, conZupla).Id;

                        //// guarda los tipos de proveedor
                        MetodosProveedorTipoProveedor.BorrarPorProveedor(idProveedor, conZupla);
                        foreach (GridViewRow _tipo in grvTipoProveedor.Rows)
                        {
                            comProveedorTipoProveedor _proveedorTipoRequisito = new comProveedorTipoProveedor
                            {
                                IdProveedor = idProveedor,
                                IdGrupoProveedor = int.Parse(((DropDownList)_tipo.Cells[1].Controls[1]).SelectedValue)
                            };
                            MetodosProveedorTipoProveedor.Insertar(_proveedorTipoRequisito, conZupla);
                        }

                        //// guarda los contactos
                        foreach (GridViewRow _contacto in grvContactos.Rows)
                        {
                            comContacto _cont = new comContacto
                            {
                                NombreContacto = ((TextBox)_contacto.Cells[1].Controls[1]).Text,
                                Cargo = ((TextBox)_contacto.Cells[3].Controls[1]).Text,
                                CorreoElectronico = ((TextBox)_contacto.Cells[4].Controls[1]).Text,
                                Telefonos = ((TextBox)_contacto.Cells[5].Controls[1]).Text,
                                Ext = ((TextBox)_contacto.Cells[6].Controls[1]).Text,
                                Cedula = ((TextBox)_contacto.Cells[2].Controls[1]).Text,
                                IdProveedor = idProveedor
                            };
                            MetodosContacto.Insertar(_cont, conZupla);
                        }

                        //// guarda los requisitos
                        foreach (GridViewRow _requisito in grvRequisitos.Rows)
                        {
                            comProveedorRequisito _proveedorRequisito = new comProveedorRequisito
                            {
                                IdProveedor = idProveedor,
                                IdRequisito = int.Parse(_requisito.Cells[0].Text),
                                Entregado = ((CheckBox)_requisito.Cells[2].Controls[1]).Checked
                            };
                            MetodosProveedorRequisito.Insertar(_proveedorRequisito, conZupla);
                        }

                        lblInfo.Text = "Registro ingresado con éxito.";
                        lblInfo.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosProveedor.Actualizar(_proveedor, conZupla))
                    {
                        //// guarda los tipos de proveedor
                        MetodosProveedorTipoProveedor.BorrarPorProveedor(_proveedor.Id, conZupla);
                        foreach (GridViewRow _tipo in grvTipoProveedor.Rows)
                        {
                            comProveedorTipoProveedor _proveedorTipoRequisito = new comProveedorTipoProveedor
                            {
                                IdProveedor = _proveedor.Id,
                                IdGrupoProveedor = int.Parse(((DropDownList)_tipo.Cells[1].Controls[1]).SelectedValue)
                            };
                            MetodosProveedorTipoProveedor.Insertar(_proveedorTipoRequisito, conZupla);
                        }

                        //// guarda los contactos
                        foreach (GridViewRow _contacto in grvContactos.Rows)
                        {
                            comContacto _cont = new comContacto
                            {
                                NombreContacto = ((TextBox)_contacto.Cells[1].Controls[1]).Text,
                                Cargo = ((TextBox)_contacto.Cells[3].Controls[1]).Text,
                                CorreoElectronico = ((TextBox)_contacto.Cells[4].Controls[1]).Text,
                                Telefonos = ((TextBox)_contacto.Cells[5].Controls[1]).Text,
                                Ext = ((TextBox)_contacto.Cells[6].Controls[1]).Text,
                                Cedula = ((TextBox)_contacto.Cells[2].Controls[1]).Text,
                                IdProveedor = _proveedor.Id
                            };
                            if (((LinkButton)_contacto.Cells[0].Controls[1]).Text != "")
                            {
                                _cont.Id = int.Parse(((LinkButton)_contacto.Cells[0].Controls[1]).Text);
                                MetodosContacto.Actualizar(_cont, conZupla);
                            }
                            else
                                MetodosContacto.Insertar(_cont, conZupla);
                        }

                        //// guarda los requisitos
                        foreach (GridViewRow _requisito in grvRequisitos.Rows)
                        {
                            comProveedorRequisito _proveedorRequisito = new comProveedorRequisito
                            {
                                IdProveedor = _proveedor.Id,
                                IdRequisito = int.Parse(_requisito.Cells[0].Text),
                                Entregado = ((CheckBox)_requisito.Cells[2].Controls[1]).Checked
                            };
                            MetodosProveedorRequisito.Actualizar(_proveedorRequisito, conZupla);
                        }

                        lblInfo.Text = "Registro actualizado con éxito.";
                        lblInfo.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<comProveedor> _proveedors = MetodosProveedor.ObtenerTodos(conZupla).OrderBy(pro => pro.NombreProveedor).ToList(); ;
                grvProveedores.DataSource = _proveedors;
                grvProveedores.DataBind();

                if (grvProveedores.SelectedIndex > 0)
                    grvProveedores.SelectedRow.Focus();
            }
            catch (Exception ex)
            {
                lblInfo.Text = ex.Message;
                lblInfo.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {

        //// hay que desarrollar la desactivación del proveedor para mantener histórico
        ////// verifica si tiene permisos para eliminar
        //genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        //if (_usuario != null && _usuario.ComProveedor.Substring(2, 1) != "1")
        //{
        //    lblInfo.Text = "No tiene permisos para realizar esta acción.";
        //    lblInfo.ForeColor = System.Drawing.Color.Red;
        //    return;
        //}

        //if (lblId.Text == "")
        //{
        //    lblInfo.Text = "Seleccione un registro para eliminar.";
        //    lblInfo.ForeColor = System.Drawing.Color.Red;
        //}
        //else
        //{
        //    try
        //    {
        //        if (MetodosProveedor.BuscarPorTipoProveedor(int.Parse(lblId.Text), conZupla) == null)
        //        {
        //            if (MetodosTipoProveedor.Borrar(int.Parse(lblId.Text), conZupla))
        //            {
        //                lblError.Text = "Registro eliminado con éxito.";
        //                lblError.ForeColor = System.Drawing.Color.Green;
        //            }

        //            List<comTipoProveedor> _tiposProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla);
        //            grvTiposProveedor.DataSource = _tiposProveedor;
        //            grvTiposProveedor.DataBind();
        //        }
        //        else
        //        {
        //            lblError.Text = Recursos.ImposibleEliminar;
        //            lblError.ForeColor = System.Drawing.Color.Red;
        //        }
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
        txtNombreProveedor.Text = "";
        txtRazonSocial.Text = "";
        txtDirección.Text = "";
        txtRif.Text = "";
        txtNit.Text = "";
        txtTelefs.Text = "";
        txtFaxs.Text = "";
        txtSitioWeb.Text = "";
        txtFechaIngreso.Text = "";
        chkActivo.Checked = false;
        chkCritico.Checked = false;

        grvTipoProveedor.DataSource = null;
        grvTipoProveedor.DataBind();

        grvContactos.DataSource = null;
        grvContactos.DataBind();
        foreach (GridViewRow _requisito in grvRequisitos.Rows)
        {
            ((CheckBox)_requisito.Cells[2].Controls[1]).Checked = false;
        }

        lblInfo.Text = "";
    }

    protected void btnAgregarContacto_Click(object sender, EventArgs e)
    {
        DataTable dtContactos = new DataTable();
        dtContactos.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("nombreContacto"),
            new DataColumn("cargo"),
            new DataColumn("correoElectronico"),
            new DataColumn("telefonos"),
            new DataColumn("ext"),
            new DataColumn("cedula")
        });

        foreach (GridViewRow _contacto in grvContactos.Rows)
        {
            dtContactos.Rows.Add(
                ((LinkButton)_contacto.Cells[0].Controls[1]).Text,
                ((TextBox)_contacto.Cells[1].Controls[1]).Text,
                ((TextBox)_contacto.Cells[2].Controls[1]).Text,
                ((TextBox)_contacto.Cells[3].Controls[1]).Text,
                ((TextBox)_contacto.Cells[4].Controls[1]).Text,
                ((TextBox)_contacto.Cells[5].Controls[1]).Text,
                ((TextBox)_contacto.Cells[6].Controls[1]).Text);
        }
        dtContactos.Rows.Add("", "", "", "", "", "", "");

        grvContactos.DataSource = dtContactos;
        grvContactos.DataBind();
    }

    //protected void btnAbrirArchivo_Click(object sender, EventArgs e)
    //{

    //}

    //protected void btnAgregarArchivo_Click(object sender, EventArgs e)
    //{
    //    DataTable dtComunicaciones = new DataTable();
    //    dtComunicaciones.Columns.AddRange(new DataColumn[]
    //    {
    //        new DataColumn("id"),
    //        new DataColumn("fecha"),
    //        new DataColumn("observacion")
    //    });
    //    foreach (GridViewRow _comunicacion in grvComunicaciones.Rows)
    //    {
    //        dtComunicaciones.Rows.Add(
    //            ((AjaxFileUpload)_comunicacion.Cells[2].Controls[3]).ToolTip,
    //            _comunicacion.Cells[0].Text,
    //            TraducirHTML(_comunicacion.Cells[1].Text));
    //    }
    //    dtComunicaciones.Rows.Add("1", "19/05/2014", "Se notificó la falta de rif");
    //    grvComunicaciones.DataSource = dtComunicaciones;
    //    grvComunicaciones.DataBind();        
    //}

    //protected void grvComunicaciones_RowCreated(object sender, GridViewRowEventArgs e)
    //{
    //    if (e.Row.RowType != DataControlRowType.DataRow)
    //        return;

    //    if (((LinkButton)e.Row.Cells[2].Controls[1]).ToolTip != "")
    //        ((AjaxFileUpload)e.Row.Cells[2].Controls[3]).Visible = false;
    //    else
    //        ((LinkButton)e.Row.Cells[2].Controls[1]).Visible = false;
    //}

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

    protected void btnQuitarTipoProveedor_Click(object sender, EventArgs e)
    {
        TableRow _linea = (TableRow)((TableCell)((LinkButton)sender).Parent).Parent;
        DataTable dtTiposProveedor = new DataTable();
        dtTiposProveedor.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idGrupoProveedor"),
        });
        foreach (GridViewRow _tipoProveedor in grvTipoProveedor.Rows)
        {
            if (_linea != _tipoProveedor)
                dtTiposProveedor.Rows.Add(((DropDownList)_tipoProveedor.Cells[1].Controls[1]).SelectedValue);
        }
        grvTipoProveedor.DataSource = dtTiposProveedor;
        grvTipoProveedor.DataBind();
    }

    //protected void drpGrupoProveedor_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    TableRow _linea = (TableRow)((TableCell)((DropDownList)sender).Parent).Parent;
    //    if (((DropDownList)sender).SelectedIndex > 0)
    //    {
    //        List<comTipoProveedor> _tipos = MetodosTipoProveedor.ObtenerTodos(conZupla)
    //            .Where(tip => tip.IdGrupoProveedor.ToString() == ((DropDownList)sender).SelectedValue).ToList();
            
    //        ((DropDownList)_linea.Cells[2].Controls[1]).DataSource = _tipos;
    //        ((DropDownList)_linea.Cells[2].Controls[1]).DataTextField = "codigoTipoProveedor";
    //        ((DropDownList)_linea.Cells[2].Controls[1]).DataValueField = "id";
    //        ((DropDownList)_linea.Cells[2].Controls[1]).DataBind();
    //        ((DropDownList)_linea.Cells[2].Controls[1]).Items.Insert(0, "");
    //    }
    //    else
    //        ((DropDownList)_linea.Cells[2].Controls[1]).Items.Clear();
    //}

    protected void btnAgregarTipoProveedor_Click(object sender, EventArgs e)
    {
        DataTable dtTiposProveedor = new DataTable();
        dtTiposProveedor.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idGrupoProveedor"),
        });
        foreach (GridViewRow _tipoProveedor in grvTipoProveedor.Rows)
        {
            dtTiposProveedor.Rows.Add(((DropDownList)_tipoProveedor.Cells[1].Controls[1]).SelectedValue);
        }
        dtTiposProveedor.Rows.Add("");
        grvTipoProveedor.DataSource = dtTiposProveedor;
        grvTipoProveedor.DataBind();
    }

    protected void grvTipoProveedor_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        ((DropDownList)e.Row.Cells[1].Controls[1]).DataSource = MetodosGrupoProveedor.ObtenerTodos(conZupla);
        ((DropDownList)e.Row.Cells[1].Controls[1]).DataTextField = "codigoGrupoProveedor";
        ((DropDownList)e.Row.Cells[1].Controls[1]).DataValueField = "id";
        ((DropDownList)e.Row.Cells[1].Controls[1]).DataBind();
        ((DropDownList)e.Row.Cells[1].Controls[1]).Items.Insert(0, "");

        if(((Label)e.Row.Cells[1].Controls[3]).ToolTip != "")
        {
            ((DropDownList)e.Row.Cells[1].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[1].Controls[1]).Items.IndexOf(((DropDownList)e.Row.Cells[1].Controls[1]).Items.FindByValue(((Label)e.Row.Cells[1].Controls[3]).ToolTip));
        }
    }

    protected void btnOrdenarGrvProveedores_Click(object sender, EventArgs e)
    {
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla);
        switch (((LinkButton)sender).Text)
        {
            case "Nombre":
                if (lblOrdenadoPor.ToolTip != "Nombre")
                {
                    _proveedores = _proveedores.OrderBy(pro => pro.NombreProveedor).ToList();
                    lblOrdenadoPor.ToolTip = "Nombre";
                }
                else if (lblOrdenadoPor.ToolTip == "Nombre")
                {
                    _proveedores = _proveedores.OrderByDescending(pro => pro.NombreProveedor).ToList();
                    lblOrdenadoPor.ToolTip = "";
                }
                break;
            case "Razón social":
                if (lblOrdenadoPor.ToolTip != "Razón social")
                {
                    _proveedores = _proveedores.OrderBy(pro => pro.RazonSocial).ToList();
                    lblOrdenadoPor.ToolTip = "Razón social";
                }
                else if (lblOrdenadoPor.ToolTip == "Razón social")
                {
                    _proveedores = _proveedores.OrderByDescending(pro => pro.RazonSocial).ToList();
                    lblOrdenadoPor.ToolTip = "";
                }
                break;
            case "Rif":
                if (lblOrdenadoPor.ToolTip != "Rif")
                {
                    _proveedores = _proveedores.OrderBy(pro => pro.Rif).ToList();
                    lblOrdenadoPor.ToolTip = "Rif";
                }
                else if (lblOrdenadoPor.ToolTip == "Rif")
                {
                    _proveedores = _proveedores.OrderByDescending(pro => pro.Rif).ToList();
                    lblOrdenadoPor.ToolTip = "";
                }
                break;
        }
            
        grvProveedores.DataSource = _proveedores;
        grvProveedores.DataBind();
    }
}