using AjaxControlToolkit;
using Aplicacion.Compras;
using Datos;
using Datos.Compras;
using Datos.General;
using Dominio.Compras;
using Dominio.General;
using PdfViewer;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_Proveedores_ComunicacionesProveedor : System.Web.UI.Page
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

        if (!Page.IsPostBack)
        {
            DataTable dtProveedores = new DataTable();
            dtProveedores.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("id"),
                new DataColumn("nombreProveedor"),
                new DataColumn("razonSocial"),
                new DataColumn("rif")
            });

            List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla).OrderBy(pro => pro.NombreProveedor).ToList();
            foreach (comProveedor _proveedor in _proveedores)
            {
                dtProveedores.Rows.Add(
                    _proveedor.Id,
                    _proveedor.NombreProveedor,
                    _proveedor.RazonSocial,
                    _proveedor.Rif);
            }
            grvProveedores.DataSource = dtProveedores;
            grvProveedores.DataBind();
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();

        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        List<comComunicacion> _comunicacionesParaElProveedorSeleccionado =
            MetodosComunicacion.BuscarPorIdProveedor(int.Parse(((LinkButton)sender).Text), conZupla);
        grvComunicaciones.DataSource = _comunicacionesParaElProveedorSeleccionado;
        grvComunicaciones.DataBind();
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        foreach (GridViewRow fila in grvProveedores.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
            {
                grvProveedores.SelectedIndex = fila.RowIndex;
                grvProveedores.SelectedRow.Focus();
                btnAgregarArchivo.Enabled = true;
                break;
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


        try
        {
            bool _algunaComunicacionGuardada = false;

            foreach (GridViewRow _comunicacion in grvComunicaciones.Rows)
            {
                if (((TextBox)_comunicacion.Cells[0].Controls[1]).ToolTip == "" &&
                    ((FileUpload)_comunicacion.Cells[2].Controls[3]).HasFile)
                {
                    string filename = MetodosProveedor.Buscar(int.Parse(((LinkButton)grvProveedores.Rows[grvProveedores.SelectedIndex].Cells[0].Controls[1]).Text), conZupla)
                                  .NombreProveedor + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(((FileUpload)_comunicacion.Cells[2].Controls[3]).FileName);
                    ((FileUpload)_comunicacion.Cells[2].Controls[3]).SaveAs(Server.MapPath("~/Compras/Proveedores/Comunicaciones/") + filename);

                    comComunicacion _comun = new comComunicacion
                    {
                        IdProveedor = int.Parse(((LinkButton)grvProveedores.Rows[grvProveedores.SelectedIndex].Cells[0].Controls[1]).Text),
                        Fecha = DateTime.Parse(((TextBox)_comunicacion.Cells[0].Controls[1]).Text),
                        Observacion = ((TextBox)_comunicacion.Cells[1].Controls[1]).Text,
                        Archivo = filename,
                        Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                    };

                    if (MetodosComunicacion.Insertar(_comun, conZupla))
                        _algunaComunicacionGuardada = true;
                }
            }

            if (_algunaComunicacionGuardada)
            {
                lblInfo.Text = "Registro ingresado con éxito.";
                lblInfo.ForeColor = System.Drawing.Color.Green;

                //List<comComunicacion> _comunicacionesParaElProveedorSeleccionado =
                //MetodosComunicacion.BuscarPorIdProveedor(int.Parse(((LinkButton)grvProveedores.Rows[grvProveedores.SelectedIndex].Cells[0].Controls[1]).Text), 
                //    conZupla);
                //grvComunicaciones.DataSource = _comunicacionesParaElProveedorSeleccionado;
                //grvComunicaciones.DataBind();
            }

            //List<comProveedor> _proveedors = MetodosProveedor.ObtenerTodos(conZupla);
            //grvProveedores.DataSource = _proveedors;
            //grvProveedores.DataBind();
        }
        catch (Exception ex)
        {
            lblInfo.Text = ex.Message;
            lblInfo.ForeColor = System.Drawing.Color.Red;
        }

        btnId_Click(((LinkButton)grvProveedores.SelectedRow.Cells[0].Controls[1]), new EventArgs());
    }

    private void LimpiarFormulario()
    {
        grvComunicaciones.DataSource = null;
        grvComunicaciones.DataBind();

        lblInfo.Text = "";
    }

    protected void btnAbrirArchivo_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("https://" + Request.Url.Host + (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") + "/Intranet/Compras/Proveedores/Comunicaciones/" + ((LinkButton)sender).ToolTip);
        }
        catch
        {
            
        }
    }

    protected void btnAgregarArchivo_Click(object sender, EventArgs e)
    {
        DataTable dtComunicaciones = new DataTable();
        dtComunicaciones.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("fecha"),
            new DataColumn("observacion"),
            new DataColumn("archivo")
        });
        foreach (GridViewRow _comunicacion in grvComunicaciones.Rows)
        {
            dtComunicaciones.Rows.Add(
                ((LinkButton)_comunicacion.Cells[2].Controls[1]).ToolTip,
                ((TextBox)_comunicacion.Cells[0].Controls[1]).Text,
                TraducirHTML(((TextBox)_comunicacion.Cells[1].Controls[1]).Text),
                ((LinkButton)_comunicacion.Cells[2].Controls[1]).ToolTip != "" ?
                ((LinkButton)_comunicacion.Cells[2].Controls[1]).ToolTip :
                ((FileUpload)_comunicacion.Cells[2].Controls[3]).PostedFile.FileName);
        }
        dtComunicaciones.Rows.Add("", DateTime.Now.ToShortDateString(), "", "");
        grvComunicaciones.DataSource = dtComunicaciones;
        grvComunicaciones.DataBind();
    }

    protected void grvComunicaciones_RowCreated(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;

        if (((LinkButton)e.Row.Cells[2].Controls[1]).ToolTip != "")
            ((FileUpload)e.Row.Cells[2].Controls[3]).Visible = false;
        else
            ((LinkButton)e.Row.Cells[2].Controls[1]).Visible = false;
    }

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

    protected void grvComunicaciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (grvProveedores.SelectedIndex > 0)
            btnAgregarArchivo.Enabled = true;
        else
            btnAgregarArchivo.Enabled = false;
    }

    protected void btnBuscarProveedor_Click(object sender, EventArgs e)
    {
        List<comProveedor> _proveedores = MetodosProveedor.ObtenerTodos(conZupla)
            .OrderBy(pro => pro.NombreProveedor).ToList();

        if (txtNombre.Text != "")
            _proveedores = _proveedores.Where(pro => pro.NombreProveedor.ToLower().Contains(txtNombre.Text.ToLower())).ToList();
        if (txtRazonSicial.Text != "")
            _proveedores = _proveedores.Where(pro => pro.RazonSocial.ToLower().Contains(txtRazonSicial.Text.ToLower())).ToList();
        if (txtRIF.Text != "")
            _proveedores = _proveedores.Where(pro => pro.Rif.ToLower().Contains(txtRIF.Text.ToLower())).ToList();

        grvProveedores.DataSource = _proveedores;
        grvProveedores.DataBind();
    }

    protected void grvComunicaciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int _idComunicacionv = int.Parse(((TextBox)((GridView)sender).Rows[int.Parse(e.CommandArgument.ToString())].Cells[0].Controls[1]).ToolTip);
        if (ServicioComProveedor.BorrarComunicacion(_idComunicacionv, false))
            btnId_Click(((LinkButton)grvProveedores.SelectedRow.Cells[0].Controls[1]), new EventArgs());
    }
}