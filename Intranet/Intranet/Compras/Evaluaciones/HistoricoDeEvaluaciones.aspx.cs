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

public partial class Compras_Evaluaciones_HistoricoDeEvaluaciones : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    List<string> _anos = new List<string>();
    DataTable _dt = new DataTable();
    List<comProveedor> _proveedores;
    List<comGrupoProveedor> _gruposDeProveedores;
    List<comProveedorTipoProveedor> _provedoresTipos;

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Histórico de evaluaciones" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComHistoricoDeEvaluacion.Substring(0, 1) == "1")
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

        _proveedores = MetodosProveedor.ObtenerActivos(conZupla).Where(pro => pro.Critico).OrderBy(prov => prov.NombreProveedor).ToList();
        _gruposDeProveedores = MetodosGrupoProveedor.ObtenerTodos(conZupla);
        _provedoresTipos = MetodosProveedorTipoProveedor.ObtenerTodos(conZupla);
        _dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idProveedor"),
            new DataColumn("codigoDeProveedor"),
            new DataColumn("idTipoDeProveedor"),
            new DataColumn("codigoTipoDeProveedor"),
            new DataColumn("ano"),
            new DataColumn("evaluacion"),
            new DataColumn("id")
        });
        int _ano = DateTime.Now.Year;
        while (_ano >= 2010)
        {
            _anos.Add(_ano.ToString());
            _ano--;
        }

        if (!IsPostBack)
        {
            List<comHistoricoDeEvaluacion> _evaluaciones = MetodosHistoricoDeEvaluacion.ObtenerTodos(conZupla);
            foreach (comProveedor _proveedor in _proveedores)
            {
                foreach (comGrupoProveedor _grupo in _gruposDeProveedores)
                {
                    foreach (var _anio in _evaluaciones.GroupBy(eva => eva.Ano))
                    {
                        if (!_anio.Any(x => x.IdProveedor == _proveedor.Id && x.IdTipoProveedor == _grupo.Id))
                            continue;

                        _dt.Rows.Add(
                        _proveedor.Id,
                        _proveedor.NombreProveedor,
                        _grupo.Id,
                        _grupo.CodigoGrupoProveedor,
                        _anio.Where(eva => eva.IdProveedor == _proveedor.Id && eva.IdTipoProveedor == _grupo.Id).First().Ano,
                        _anio.Where(eva => eva.IdProveedor == _proveedor.Id && eva.IdTipoProveedor == _grupo.Id).First().Evaluacion,
                        _anio.Where(eva => eva.IdProveedor == _proveedor.Id && eva.IdTipoProveedor == _grupo.Id).First().Id
                        );
                    }
                }
            }

            /*foreach (comHistoricoDeEvaluacion _historico in _evaluaciones)
            {
                if (!_proveedores.Any(pro => pro.Id == _historico.IdProveedor))
                    continue;

                _dt.Rows.Add(
                    _historico.IdProveedor,
                    _proveedores.Where(pro => pro.Id == _historico.IdProveedor).First().NombreProveedor,
                    _historico.IdTipoProveedor,
                    _gruposDeProveedores.Where(gru => gru.Id == _historico.IdTipoProveedor).First().CodigoGrupoProveedor,
                    _historico.Ano,
                    _historico.Evaluacion,
                    _historico.Id
                    );
            }
            _dt.Rows.Add(null, null, null, null, null, null);*/

            grvEvaluaciones.DataSource = _dt;
            grvEvaluaciones.DataBind();
            
        }
    }

    protected void grvEvaluaciones_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ((DropDownList)e.Row.Cells[0].Controls[1]).DataSource = _proveedores;
            ((DropDownList)e.Row.Cells[0].Controls[1]).DataTextField = "nombreProveedor";
            ((DropDownList)e.Row.Cells[0].Controls[1]).DataValueField = "id";
            ((DropDownList)e.Row.Cells[0].Controls[1]).DataBind();
            ((DropDownList)e.Row.Cells[0].Controls[1]).Items.Insert(0, "Seleccione...");

            ((DropDownList)e.Row.Cells[1].Controls[1]).DataSource = _gruposDeProveedores;
            ((DropDownList)e.Row.Cells[1].Controls[1]).DataTextField = "codigoGrupoProveedor";
            ((DropDownList)e.Row.Cells[1].Controls[1]).DataValueField = "id";
            ((DropDownList)e.Row.Cells[1].Controls[1]).DataBind();
            ((DropDownList)e.Row.Cells[1].Controls[1]).Items.Insert(0, "Seleccione...");

            ((DropDownList)e.Row.Cells[2].Controls[1]).DataSource = _anos;
            ((DropDownList)e.Row.Cells[2].Controls[1]).DataBind();

            if (((Label)e.Row.Cells[0].Controls[3]).Text != "")
            {
                ((DropDownList)e.Row.Cells[0].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[0].Controls[1]).Items.IndexOf(
                    ((DropDownList)e.Row.Cells[0].Controls[1]).Items.FindByText(((Label)e.Row.Cells[0].Controls[3]).Text));
            }
            if (((Label)e.Row.Cells[1].Controls[3]).Text != "")
            {
                ((DropDownList)e.Row.Cells[1].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[1].Controls[1]).Items.IndexOf(
                    ((DropDownList)e.Row.Cells[1].Controls[1]).Items.FindByText(((Label)e.Row.Cells[1].Controls[3]).Text));
            }
            if(((Label)e.Row.Cells[2].Controls[3]).Text != "")
            {
                ((DropDownList)e.Row.Cells[2].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[2].Controls[1]).Items.IndexOf(
                    ((DropDownList)e.Row.Cells[2].Controls[1]).Items.FindByText(((Label)e.Row.Cells[2].Controls[3]).Text));
            }
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ComHistoricoDeEvaluacion.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        List<comHistoricoDeEvaluacion> _evaluaciones = MetodosHistoricoDeEvaluacion.ObtenerTodos(conZupla);

        foreach (GridViewRow _linea in grvEvaluaciones.Rows)
        {
            if (((DropDownList)_linea.Cells[0].Controls[1]).SelectedIndex > 0 &&
            ((DropDownList)_linea.Cells[1].Controls[1]).SelectedIndex > 0 &&
            ((DropDownList)_linea.Cells[2].Controls[1]).SelectedIndex > 0)
            {
                decimal _evaluacion = 0;
                decimal.TryParse(((TextBox)_linea.Cells[3].Controls[1]).Text, out _evaluacion);

                if (_evaluaciones.Any(eva => eva.IdProveedor.ToString() == ((DropDownList)_linea.Cells[0].Controls[1]).SelectedValue &&
                                            eva.Ano.ToString() == ((DropDownList)_linea.Cells[2].Controls[1]).SelectedValue))
                {
                    comHistoricoDeEvaluacion _historicoDeEvaluacion = _evaluaciones.Where(eva =>
                        eva.IdProveedor.ToString() == ((DropDownList)_linea.Cells[0].Controls[1]).SelectedValue &&
                        eva.Ano.ToString() == ((DropDownList)_linea.Cells[2].Controls[1]).SelectedValue).First();

                    _historicoDeEvaluacion.IdTipoProveedor = int.Parse(((DropDownList)_linea.Cells[1].Controls[1]).SelectedValue);
                    _historicoDeEvaluacion.Evaluacion = _evaluacion;
                    _historicoDeEvaluacion.Usuario = User.Identity.Name.Split('\\').ElementAt(1);

                    MetodosHistoricoDeEvaluacion.Actualizar(_historicoDeEvaluacion, conZupla, false);
                }
                else
                {
                    comHistoricoDeEvaluacion _historicoDeEvaluacion = new comHistoricoDeEvaluacion
                    {
                        IdProveedor = int.Parse(((DropDownList)_linea.Cells[0].Controls[1]).SelectedValue),
                        Ano = int.Parse(((DropDownList)_linea.Cells[1].Controls[1]).SelectedValue),
                        Evaluacion = _evaluacion,
                        Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                    };

                    MetodosHistoricoDeEvaluacion.Insertar(_historicoDeEvaluacion, conZupla, false);
                }
            }
        }

        lblInfo.Text = "Registro actualizado con éxito.";
        lblInfo.ForeColor = System.Drawing.Color.Green;
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow _linea in grvEvaluaciones.Rows)
        {
            _dt.Rows.Add(
                ((Label)_linea.Cells[2].Controls[5]).Text != "" ? ((Label)_linea.Cells[2].Controls[5]).Text : null,
                ((DropDownList)_linea.Cells[0].Controls[1]).SelectedItem.Text,
                ((DropDownList)_linea.Cells[2].Controls[1]).SelectedItem.Text,
                ((TextBox)_linea.Cells[3].Controls[1]).Text,
                ((Label)_linea.Cells[0].Controls[5]).Text
                );
        }
        _dt.Rows.Add(null, null, null, null, null, null);

        grvEvaluaciones.DataSource = _dt;
        grvEvaluaciones.DataBind();

        grvEvaluaciones.SelectedIndex = grvEvaluaciones.Rows.Count - 1;
        grvEvaluaciones.SelectedRow.Focus();
    }

    protected void drpProveedor_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (((DropDownList)sender).SelectedIndex > 0)
        {
            TableRow _tr = (TableRow)((Control)((Control)sender).Parent).Parent;

            foreach (ListItem _item in ((DropDownList)_tr.Cells[1].Controls[1]).Items)
	        {
                if (((DropDownList)_tr.Cells[1].Controls[1]).Items.IndexOf(_item) == 0)
                    continue;

                if (!_provedoresTipos.Where(prov => prov.IdProveedor.ToString() == ((DropDownList)sender).SelectedValue).Select(prov => prov.IdGrupoProveedor).Contains(int.Parse(_item.Value)))
                    _item.Enabled = false;
                else
                    _item.Enabled = true;
	        }
        }

        grvEvaluaciones.SelectedIndex = ((GridViewRow)((Control)((Control)sender).Parent).Parent).RowIndex;
        grvEvaluaciones.SelectedRow.Focus();
    }

    protected void btnGuardarEvaluacion_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ComHistoricoDeEvaluacion.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        decimal _evaluacion = 0;
        GridViewRow _tr = (GridViewRow)((Control)((Control)sender).Parent).Parent;

        if (((DropDownList)_tr.Cells[0].Controls[1]).SelectedIndex > 0 &&
            ((DropDownList)_tr.Cells[1].Controls[1]).SelectedIndex > 0 &&
            ((DropDownList)_tr.Cells[2].Controls[1]).SelectedIndex > 0 &&
            decimal.TryParse(((TextBox)_tr.Cells[3].Controls[1]).Text, out _evaluacion))
        {
            comHistoricoDeEvaluacion _historicoDeEvaluacion = new comHistoricoDeEvaluacion
            {
                Id = ((Label)_tr.Cells[0].Controls[5]).Text != "" ? int.Parse(((Label)_tr.Cells[0].Controls[5]).Text) : 0,
                IdProveedor = int.Parse(((DropDownList)_tr.Cells[0].Controls[1]).SelectedValue),
                IdTipoProveedor = int.Parse(((DropDownList)_tr.Cells[1].Controls[1]).SelectedValue),
                Ano = int.Parse(((DropDownList)_tr.Cells[2].Controls[1]).SelectedItem.Text),
                Evaluacion = _evaluacion
            };

            if (_historicoDeEvaluacion.Id != 0)
            {
                MetodosHistoricoDeEvaluacion.Actualizar(_historicoDeEvaluacion, conZupla, false);
            }
            else
            {
                MetodosHistoricoDeEvaluacion.Insertar(_historicoDeEvaluacion, conZupla, false);
            }
        }

        lblInfo.Text = "Registro actualizado con éxito.";
        lblInfo.ForeColor = System.Drawing.Color.Green;
    }
}