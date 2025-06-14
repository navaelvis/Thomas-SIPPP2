using Datos;
using Datos.General;
using Datos.Ventas;
using Dominio.General;
using Dominio.Ventas;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Ventas_EvaluacionClienteTrasnportista_Transporte : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Mercadeo y Ventas";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Transportes a evaluar" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.VenTrasnporte.Substring(0, 1) == "1")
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

        _dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("codigoDeTransporte")
        });

        if (!IsPostBack)
        {
            LimpiarControles();
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarControles();

        if (((LinkButton)sender).Text != "")
        {
            int _id = int.Parse(((LinkButton)sender).Text);

            venTransporte _factor = MetodosTransporte.Buscar(_id, conZupla);

            txtCodigoDeTransporte.Text = _factor.CodigoDeTransporte;
            txtCodigoDeTransporte.ToolTip = _factor.Id.ToString();
            chkActivo.Checked = _factor.Activo;
            txtDescripcion.Text = _factor.Descripcion;

            foreach (venTransporteDespachador _transporteDespachador in MetodosTransporteDespachador.ObtenerTodos(conZupla).Where(trans => trans.IdTransporte == _factor.Id))
            {
                ListItem _itemParaAsociar = new ListItem();
                foreach (ListItem _item in lstDespachadores.Items)
                {
                    if(_item.Value == _transporteDespachador.CodiDesp)
                    {
                        _itemParaAsociar.Text = _item.Text;
                        _itemParaAsociar.Value = _item.Value;
                        lstDespachadores.Items.Remove(_item);
                        break;
                    }
                }

                lstDespachadoresTransporte.Items.Add(_itemParaAsociar);
            }
        }

        foreach (GridViewRow _factor in grvTransportes.Rows)
        {
            if (((LinkButton)_factor.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvTransportes.SelectedIndex = _factor.RowIndex;
                break;
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarControles();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.VenTrasnporte.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigoDeTransporte.Text != "")
        {
            venTransporte _factor = new venTransporte
            {
                CodigoDeTransporte = txtCodigoDeTransporte.Text,
                Descripcion = txtDescripcion.Text,
                Activo = chkActivo.Checked,
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtCodigoDeTransporte.ToolTip != "")
                {
                    _factor.Id = int.Parse(txtCodigoDeTransporte.ToolTip);

                    MetodosTransporte.Actualizar(_factor, conZupla);

                    MetodosTransporteDespachador.BorrarPorTransporte(_factor.Id, conZupla);

                    foreach (ListItem _item in lstDespachadoresTransporte.Items)
                    {
                        MetodosTransporteDespachador.Insertar(new venTransporteDespachador
                        {
                            IdTransporte = MetodosTransporte.ObtenerTodos(conZupla).First(tra => tra.CodigoDeTransporte == _factor.CodigoDeTransporte).Id,
                            CodiDesp = _item.Value
                        }, conZupla);
                    }
                }
                else
                {
                    MetodosTransporte.Insertar(_factor, conZupla);

                    foreach (ListItem _item in lstDespachadoresTransporte.Items)
                    {
                        MetodosTransporteDespachador.Insertar(new venTransporteDespachador
                        {
                            IdTransporte = MetodosTransporte.ObtenerTodos(conZupla).First(tra => tra.CodigoDeTransporte == _factor.CodigoDeTransporte).Id,
                            CodiDesp = _item.Value
                        }, conZupla);
                    }
                }

                lblInfo.Text = "Registro actualizado con éxito.";
                lblInfo.ForeColor = System.Drawing.Color.Green;
            }
            catch (Exception ex)
            {
                lblInfo.Text = ex.Message;
                lblInfo.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                CargarTransportes();
            }
        }
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {

    }

    private void LimpiarControles()
    {
        txtCodigoDeTransporte.Text = "";
        txtCodigoDeTransporte.ToolTip = "";
        chkActivo.Checked = false;
        txtDescripcion.Text = "";
        lblInfo.Text = "";
        lstDespachadores.Items.Clear();
        lstDespachadoresTransporte.Items.Clear();

        CargarTransportes();
    }

    private void CargarTransportes()
    {
        foreach (venTransporte _factor in MetodosTransporte.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_factor.Id, _factor.CodigoDeTransporte);
        }
        grvTransportes.DataSource = _dt;
        grvTransportes.DataBind();

        lstDespachadores.DataSource = MetodosDespachador.ObtenerTodos(conZupla).OrderBy(desp => desp.NombDesp);
        lstDespachadores.DataTextField = "nombDesp";
        lstDespachadores.DataValueField = "codiDesp";
        lstDespachadores.DataBind();
    }

    protected void lstDespachadores_SelectedIndexChanged(object sender, EventArgs e)
    {
        lstDespachadoresTransporte.SelectedIndex = -1;

        if (lstDespachadores.SelectedIndex >= 0)
        {
            ListItem _itemSeleccionado = lstDespachadores.SelectedItem;
            lstDespachadoresTransporte.Items.Add(_itemSeleccionado);
            lstDespachadores.Items.Remove(_itemSeleccionado);
        }
    }

    protected void lstDespachadoresTransporte_SelectedIndexChanged(object sender, EventArgs e)
    {
        lstDespachadores.SelectedIndex = -1;

        if (lstDespachadoresTransporte.SelectedIndex >= 0)
        {
            ListItem _itemSeleccionado = lstDespachadoresTransporte.SelectedItem;
            lstDespachadores.Items.Add(_itemSeleccionado);
            lstDespachadoresTransporte.Items.Remove(_itemSeleccionado);
        }
    }
}