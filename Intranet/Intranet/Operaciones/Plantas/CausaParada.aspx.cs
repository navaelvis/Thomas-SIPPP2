using Datos;
using Datos.General;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Plantas_CausaParada : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de causas de parada" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProCausaParada.Substring(0, 1) == "1")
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
        else
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        DataTable dtCausas = new DataTable();
        dtCausas.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("codigoCausaParada"),
            new DataColumn("descripcion"),
            new DataColumn("grupo"),
            new DataColumn("subgrupo")
        });
        List<proGrupoCausaParada> _grupos = MetodosGrupoCausaParada.ObtenerTodos(conZupla);
        List<proSubGrupoCausaParada> _subGrupos = MetodosSubGrupoCausaParada.ObtenerTodos(conZupla);
        foreach (proCausaParada _causaParada in MetodosCausaParada.ObtenerTodos(conZupla).OrderBy(cau => cau.CodigoCausaParada))
        {
            dtCausas.Rows.Add(
                _causaParada.Id,
                _causaParada.CodigoCausaParada,
                _causaParada.Descripcion,
                _grupos.Where(gru => _causaParada.IdGrupo.HasValue && _causaParada.IdGrupo.Value == gru.Id).Select(gru => gru.CodigoGrupoCausaParada).SingleOrDefault(),
                _subGrupos.Where(sub => _causaParada.IdSubGrupoCausaParada.HasValue && _causaParada.IdSubGrupoCausaParada.Value == sub.Id)
                          .Select(sub => sub.CodigoSubGrupoCausaParada).SingleOrDefault());
        }
        grvCausaParadas.DataSource = dtCausas;
        grvCausaParadas.DataBind();

        if (!Page.IsPostBack)
        {
            drpPlanta.Items.Clear();
            drpPlanta.Items.Add(new ListItem("Seleccione...", "0"));
            List<proPlanta> _plantas = MetodosPlanta.ObtenerTodos(conZupla);
            foreach (proPlanta pla in _plantas)
            {
                drpPlanta.Items.Add(new ListItem(pla.Nombre, pla.Id.ToString()));
            }
            drpPlanta.SelectedIndex = -1;
            drpPlanta.DataBind();

            drpGrupo.Items.Clear();
            drpGrupo.Items.Add(new ListItem("Seleccione...", "0"));
            
            foreach (proGrupoCausaParada gru in _grupos)
            {
                drpGrupo.Items.Add(new ListItem(gru.CodigoGrupoCausaParada, gru.Id.ToString()));
            }
            drpGrupo.SelectedIndex = -1;
            drpGrupo.DataBind();
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
        MarcarLineaComoSeleccionada(((LinkButton)sender).Text);

        proCausaParada _causaParada = MetodosCausaParada.Buscar(Int16.Parse(((LinkButton)sender).Text), conZupla);
        txtCodigo.Text = _causaParada.CodigoCausaParada;
        txtDescripcion.Text = _causaParada.Descripcion;
        //drpPlanta.SelectedIndex = _causaParada.IdPlanta.HasValue ? drpPlanta.Items.IndexOf(drpPlanta.Items.FindByValue(_causaParada.IdPlanta.Value.ToString())) : -1;
        drpGrupo.SelectedIndex = _causaParada.IdGrupo.HasValue ? drpGrupo.Items.IndexOf(drpGrupo.Items.FindByValue(_causaParada.IdGrupo.Value.ToString())) : -1;
        drpSubGrupo.DataSource = MetodosSubGrupoCausaParada.ObtenerTodos(conZupla).Where(sub => sub.IdGrupoCausaParada.ToString() == drpGrupo.SelectedValue);
        drpSubGrupo.DataValueField = "id";
        drpSubGrupo.DataTextField = "codigoSubGrupoCausaParada";
        drpSubGrupo.DataBind();
        drpSubGrupo.Items.Insert(0, "");
        drpSubGrupo.SelectedIndex = _causaParada.IdSubGrupoCausaParada.HasValue ? drpSubGrupo.Items.IndexOf(drpSubGrupo.Items.FindByValue(_causaParada.IdSubGrupoCausaParada.Value.ToString())) : -1;
        chkActivo.Checked = _causaParada.Activa;
        lblError.Text = "";

        List<proCausaParadaPlanta> _causaPlantas = MetodosCausaParadaPlanta.BuscarPorCausaParada(_causaParada.Id, conZupla);
        List<proPlanta> _plantas = MetodosPlanta.ObtenerTodos(conZupla);
        foreach (proCausaParadaPlanta _planta in _causaPlantas.OrderBy(pla => pla.IdPlanta))
        {
            ListItem _item = new ListItem { Text = _plantas.Where(pla => pla.Id == _planta.IdPlanta).Select(pla => pla.Nombre).Single(), Value = _planta.IdPlanta.ToString() };
            lstPlantas.Items.Add(_item);
            //drpPlanta.Items.Remove(_item);
        }
    }

    private void MarcarLineaComoSeleccionada(string pId)
    {
        lblId.Text = pId;
        foreach (GridViewRow fila in grvCausaParadas.Rows)
        {
            if (((LinkButton)fila.Cells[0].Controls[1]).Text == pId)
                grvCausaParadas.SelectedIndex = fila.RowIndex;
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
        if (_usuario != null && _usuario.ProCausaParada.Substring(1, 1) != "1")
        {
            lblError.Text = "No tiene permisos para realizar esta acción.";
            lblError.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtCodigo.Text != "")
        {
            try
            {
                proCausaParada _causaParada = new proCausaParada
                {
                    Id = lblId.Text != "" ? Int32.Parse(lblId.Text) : 0,
                    CodigoCausaParada = txtCodigo.Text,
                    Descripcion = txtDescripcion.Text,
                    //IdPlanta = drpPlanta.SelectedIndex > 0 ? Int32.Parse(drpPlanta.SelectedValue) : (int?)null,
                    IdGrupo = drpGrupo.SelectedIndex > 0 ? Int32.Parse(drpGrupo.SelectedValue) : (int?)null,
                    IdSubGrupoCausaParada = drpSubGrupo.SelectedIndex > 0 ? int.Parse(drpSubGrupo.SelectedValue) : (int?)null,
                };
                if (_causaParada.Id == 0)
                {
                    if (MetodosCausaParada.Insertar(_causaParada, conZupla))
                    {
                        foreach (ListItem _item in lstPlantas.Items)
                        {
                            MetodosCausaParadaPlanta.Insertar(
                                new proCausaParadaPlanta { IdCausaParada = MetodosCausaParada.BuscarPorCodigo(_causaParada.CodigoCausaParada, conZupla).Id, IdPlanta = int.Parse(_item.Value) },
                                conZupla);
                        }

                        lblError.Text = "Registro ingresado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosCausaParada.Actualizar(_causaParada, conZupla))
                    {
                        MetodosCausaParadaPlanta.BorrarPorCausaParada(_causaParada.Id, conZupla);
                        foreach (ListItem _item in lstPlantas.Items)
                        {
                            MetodosCausaParadaPlanta.Insertar(
                                new proCausaParadaPlanta { IdCausaParada = MetodosCausaParada.BuscarPorCodigo(_causaParada.CodigoCausaParada, conZupla).Id, IdPlanta = int.Parse(_item.Value) },
                                conZupla);
                        }

                        lblError.Text = "Registro actualizado con éxito.";
                        lblError.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
            catch (Exception ex)
            {
                lblError.Text = ex.Message;
                lblError.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                DataTable dtCausas = new DataTable();
                dtCausas.Columns.AddRange(new DataColumn[]
                {
                    new DataColumn("id"),
                    new DataColumn("codigoCausaParada"),
                    new DataColumn("descripcion"),
                    new DataColumn("grupo"),
                    new DataColumn("subgrupo")
                });
                List<proGrupoCausaParada> _grupos = MetodosGrupoCausaParada.ObtenerTodos(conZupla);
                List<proSubGrupoCausaParada> _subGrupos = MetodosSubGrupoCausaParada.ObtenerTodos(conZupla);
                foreach (proCausaParada _causaParada in MetodosCausaParada.ObtenerTodos(conZupla).OrderBy(cau => cau.CodigoCausaParada))
                {
                    dtCausas.Rows.Add(
                        _causaParada.Id,
                        _causaParada.CodigoCausaParada,
                        _causaParada.Descripcion,
                        _grupos.Where(gru => _causaParada.IdGrupo.HasValue && _causaParada.IdGrupo.Value == gru.Id).Select(gru => gru.CodigoGrupoCausaParada).SingleOrDefault(),
                        _subGrupos.Where(sub => _causaParada.IdSubGrupoCausaParada.HasValue && _causaParada.IdSubGrupoCausaParada.Value == sub.Id)
                                  .Select(sub => sub.CodigoSubGrupoCausaParada).SingleOrDefault());
                }
                grvCausaParadas.DataSource = dtCausas;
                grvCausaParadas.DataBind();
            }
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProCausaParada.Substring(2, 1) != "1")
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
                if (MetodosCausaParada.Borrar(Int32.Parse(lblId.Text), conZupla))
                {
                    lblError.Text = "Registro eliminado con éxito.";
                    lblError.ForeColor = System.Drawing.Color.Green;
                }

                //List<proCausaParada> _causaParadas = MetodosCausaParada.ObtenerTodos(conZupla).OrderBy(cau => cau.CodigoCausaParada).ToList();
                //grvCausaParadas.DataSource = _causaParadas;
                //grvCausaParadas.DataBind();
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
        drpGrupo.SelectedIndex = -1;
        drpPlanta.SelectedIndex = -1;
        drpSubGrupo.SelectedIndex = -1;
        lstPlantas.Items.Clear();
        chkActivo.Checked = false;

        lblError.Text = "";
    }

    protected void drpGrupo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpGrupo.SelectedIndex > 0)
        {
            drpSubGrupo.Items.Clear();
            drpSubGrupo.DataSource = MetodosSubGrupoCausaParada.ObtenerTodos(conZupla).Where(sub => sub.IdGrupoCausaParada == int.Parse(drpGrupo.SelectedValue));
            drpSubGrupo.DataTextField = "codigoSubgrupoCausaParada";
            drpSubGrupo.DataValueField = "id";
            drpSubGrupo.DataBind();
            drpSubGrupo.Items.Insert(0, "Seleccione...");
        }
        else
        {
            drpSubGrupo.Items.Clear();
        }
    }

    protected void drpPlanta_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpPlanta.SelectedIndex > 0)
        {
            ListItem _item = drpPlanta.SelectedItem;
            lstPlantas.Items.Add(_item);
            lstPlantas.SelectedIndex = -1;
            //drpPlanta.Items.Remove(_item);
        }
    }

    protected void lstPlantas_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (lstPlantas.SelectedIndex > -1)
        {
            ListItem _item = lstPlantas.SelectedItem;
            //drpPlanta.Items.Add(_item);
            //drpPlanta.SelectedIndex = -1;
            lstPlantas.Items.Remove(_item);
        }
    }
}