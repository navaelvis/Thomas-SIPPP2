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
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_Evaluaciones_Aspectos : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de aspectos de evaluación" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComAspecto.Substring(0, 1) == "1")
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

        List<comAspecto> _aspectos = MetodosAspecto.ObtenerTodos(conZupla);
        grvAspectos.DataSource = _aspectos;
        grvAspectos.DataBind();

        if (!Page.IsPostBack)
        {
            drpTiposProveedor.DataSource = MetodosTipoProveedor.ObtenerTodos(conZupla);
            drpTiposProveedor.DataTextField = "codigoTipoProveedor";
            drpTiposProveedor.DataValueField = "id";
            drpTiposProveedor.DataBind();
            drpTiposProveedor.Items.Insert(0, "");
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        comAspecto _aspecto = MetodosAspecto.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        List<comAspectoTipoProveedor> _aspectoTiposProveedor = MetodosAspectoTipoProveedor.BuscarPorIdAspecto(_aspecto.Id, conZupla);
        List<comTipoProveedor> _tiposProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla);
        txtCodigoAspecto.Text = _aspecto.CodigoAspecto;
        txtDescripcion.Text = _aspecto.Descripcion;


        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("idTipoProveedor"),
                new DataColumn("codigoTipoProveedor"),
                new DataColumn("pesoEspecifico")
            });

        foreach (comAspectoTipoProveedor _tipo in _aspectoTiposProveedor)
        {
            dt.Rows.Add(
                _tipo.IdTipoProveedor,
                _tiposProveedor.Where(tips => tips.Id == _tipo.IdTipoProveedor).Select(tips => tips.CodigoTipoProveedor).FirstOrDefault(),
                _tipo.PesoEspecifico);
        }
        grvTiposProveedor.DataSource = dt;
        grvTiposProveedor.DataBind();

        lblError.Text = "";
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvAspectos.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvAspectos.SelectedIndex = fila.RowIndex;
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
        if (_usuario != null && _usuario.ComAspecto.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigoAspecto.Text != "")
        {
            try
            {
                comAspecto _aspecto = new comAspecto
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    CodigoAspecto = txtCodigoAspecto.Text,
                    Descripcion = txtDescripcion.Text,
                };
                if (_aspecto.Id == 0)
                {
                    if (MetodosAspecto.Insertar(_aspecto, conZupla))
                    {
                        int _idAspecto = MetodosAspecto.BuscarPorCodigo(_aspecto.CodigoAspecto, conZupla).Id;
                        //// guarda los tipos de proveedor que aplican
                        foreach (GridViewRow _tipo in grvTiposProveedor.Rows)
                        {
                            comAspectoTipoProveedor _aspectoTipoPtoveedor = new comAspectoTipoProveedor
                            {
                                IdAspecto = _idAspecto,
                                IdTipoProveedor = int.Parse(((Label)_tipo.Cells[0].Controls[1]).ToolTip),
                                PesoEspecifico = decimal.Parse(((TextBox)_tipo.Cells[1].Controls[1]).Text)
                            };
                            MetodosAspectoTipoProveedor.Insertar(_aspectoTipoPtoveedor, conZupla);
                        }

                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosAspecto.Actualizar(_aspecto, conZupla))
                    {
                        //// guarda los tipos de proveedor que aplican
                        MetodosAspectoTipoProveedor.BorrarPorAspecto(_aspecto.Id, conZupla);
                        foreach (GridViewRow _tipo in grvTiposProveedor.Rows)
                        {
                            comAspectoTipoProveedor _aspectoTipoPtoveedor = new comAspectoTipoProveedor
                            {
                                IdAspecto = _aspecto.Id,
                                IdTipoProveedor = int.Parse(((Label)_tipo.Cells[0].Controls[1]).ToolTip),
                                PesoEspecifico = decimal.Parse(((TextBox)_tipo.Cells[1].Controls[1]).Text)
                            };
                            MetodosAspectoTipoProveedor.Insertar(_aspectoTipoPtoveedor, conZupla);
                        }

                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }

                List<comAspecto> _aspectos = MetodosAspecto.ObtenerTodos(conZupla);
                grvAspectos.DataSource = _aspectos;
                grvAspectos.DataBind();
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
        if (_usuario != null && _usuario.ComAspecto.Substring(2, 1) != "1")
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
                //// revisar codigo para borrar aspecto
                //if (MetodosProveedor.BuscarPorAspecto(int.Parse(lblId.Text), conZupla) == null)
                //{
                //    if (MetodosAspecto.Borrar(int.Parse(lblId.Text), conZupla))
                //    {
                //        lblError.Text = "Registro eliminado con éxito.";
                //        lblError.ForeColor = System.Drawing.Color.Green;
                //    }

                //    List<comAspecto> _aspectos = MetodosAspecto.ObtenerTodos(conZupla);
                //    grvAspectos.DataSource = _aspectos;
                //    grvAspectos.DataBind();
                //}
                //else
                //{
                //    lblError.Text = Recursos.ImposibleEliminar;
                //    lblError.ForeColor = System.Drawing.Color.Red;
                //}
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
        txtCodigoAspecto.Text = "";
        txtDescripcion.Text = "";
        drpTiposProveedor.DataSource = MetodosTipoProveedor.ObtenerTodos(conZupla);
        drpTiposProveedor.DataTextField = "codigoTipoProveedor";
        drpTiposProveedor.DataValueField = "id";
        drpTiposProveedor.DataBind();
        drpTiposProveedor.Items.Insert(0, "");

        grvTiposProveedor.DataSource = null;
        grvTiposProveedor.DataBind();

        lblError.Text = "";
    }

    protected void drpTiposProveedor_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpTiposProveedor.SelectedIndex > 0)
        {
            DataTable dt = new DataTable();
            dt.Columns.AddRange(new DataColumn[]
            {
                new DataColumn("idTipoProveedor"),
                new DataColumn("codigoTipoProveedor"),
                new DataColumn("pesoEspecifico")
            });

            foreach (GridViewRow _tipo in grvTiposProveedor.Rows)
            {
                dt.Rows.Add(((Label)_tipo.Cells[0].Controls[1]).ToolTip, ((Label)_tipo.Cells[0].Controls[1]).Text, ((TextBox)_tipo.Cells[1].Controls[1]).Text);
            }
            dt.Rows.Add(drpTiposProveedor.SelectedValue, drpTiposProveedor.SelectedItem.Text, "");
            grvTiposProveedor.DataSource = dt;
            grvTiposProveedor.DataBind();

            drpTiposProveedor.Items.Remove(drpTiposProveedor.SelectedItem);
        }
    }

    protected void lstTiposProveedor_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}