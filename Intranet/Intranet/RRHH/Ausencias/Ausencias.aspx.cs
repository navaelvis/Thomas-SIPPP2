using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.General;
using Dominio.Produccion;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;
using Transversal.Utilidades;

public partial class RRHH_Ausencias_Ausencias : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private List<rrhhTrabajador> _trabajadores;
    private List<proTipoAusencia> _tiposDeAusencias;
    private List<proTurno> _turnos;
    private DataTable _dtAusencias = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Registro de ausencias" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHAusencia.Substring(0, 1) == "1")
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

        _dtAusencias.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("idTrabajador"),
            new DataColumn("nombre"),
            new DataColumn("idTipoAusencia"),
            new DataColumn("codigoTipoAusencia"),
            new DataColumn("idTurno"),
            new DataColumn("codigoTurno"),
            new DataColumn("nuevo")
        });
        _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);
        _tiposDeAusencias = MetodosTipoAusencia.ObtenerTodos(conZupla);
        _turnos = MetodosTurno.ObtenerTodos(conZupla);

        if (!IsPostBack)
        {
            txtFecha.Text = DateTime.Today.ToShortDateString();

            DateTime _fecha;
            if (DateTime.TryParse(txtFecha.Text, out _fecha))// && drpTurno.SelectedIndex > 0)
            {
                CargarAusenciasParaElDia();
            }
        }
    }

    protected void txtFecha_TextChanged(object sender, EventArgs e)
    {
        DateTime _fecha;
        if (DateTime.TryParse(txtFecha.Text, out _fecha))// && drpTurno.SelectedIndex > 0)
        {
            //CargarTrabajadores();
            CargarAusenciasParaElDia();
        }
        popCalFecha.Cancel();
    }

    protected void calFecha_SelectionChanged(object sender, EventArgs e)
    {
        txtFecha.Text = calFecha.SelectedDate.ToShortDateString();
        DateTime _fecha;
        if (DateTime.TryParse(txtFecha.Text, out _fecha))// && drpTurno.SelectedIndex > 0)
        {
            //CargarTrabajadores();
            CargarAusenciasParaElDia();
        }
        popCalFecha.Cancel();
    }

    private void CargarAusenciasParaElDia()
    {
        List<rrhhAusencia> _ausencias = MetodosAusencia.BuscarPorFecha(DateTime.Parse(txtFecha.Text), conZupla);

        foreach (rrhhAusencia _ausencia in _ausencias)
        {
            _dtAusencias.Rows.Add(
                _ausencia.Id,
                _ausencia.IdTrabajador,
                _trabajadores.Where(tra => tra.id == _ausencia.IdTrabajador).First().Nombre,
                _ausencia.IdTipoAusencia.HasValue ? _ausencia.IdTipoAusencia.Value.ToString() : null,
                _ausencia.IdTipoAusencia.HasValue ? _tiposDeAusencias.Where(tip => tip.Id == _ausencia.IdTipoAusencia.Value).First().CodigoTipoAusencia : null,
                _ausencia.IdTurno.HasValue ? _ausencia.IdTurno.Value.ToString() : null,
                _ausencia.IdTurno.HasValue ? _turnos.Where(tur => tur.Id == _ausencia.IdTurno.Value).First().CodigoTurno : null
                );
        }

        grvAusencias.DataSource = _dtAusencias;
        grvAusencias.DataBind();
    }

    protected void grvAusencias_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (((Label)e.Row.Cells[1].Controls[3]).Text != "")
            {
                ((DropDownList)e.Row.Cells[1].Controls[1]).Visible = false;
            }
            else
            {
                ((DropDownList)e.Row.Cells[1].Controls[1]).DataSource = _trabajadores;
                ((DropDownList)e.Row.Cells[1].Controls[1]).DataTextField = "nombre";
                ((DropDownList)e.Row.Cells[1].Controls[1]).DataValueField = "id";
                ((DropDownList)e.Row.Cells[1].Controls[1]).DataBind();
                ((DropDownList)e.Row.Cells[1].Controls[1]).Items.Insert(0, "Seleccione...");

                ((Label)e.Row.Cells[1].Controls[3]).Visible = false;
            }

            if (((Label)e.Row.Cells[2].Controls[3]).Text != "")
            {
                ((DropDownList)e.Row.Cells[2].Controls[1]).Visible = false;
            }
            else
            {
                ((DropDownList)e.Row.Cells[2].Controls[1]).DataSource = _tiposDeAusencias;
                ((DropDownList)e.Row.Cells[2].Controls[1]).DataTextField = "codigoTipoAusencia";
                ((DropDownList)e.Row.Cells[2].Controls[1]).DataValueField = "id";
                ((DropDownList)e.Row.Cells[2].Controls[1]).DataBind();
                ((DropDownList)e.Row.Cells[2].Controls[1]).Items.Insert(0, "Seleccione...");

                ((Label)e.Row.Cells[2].Controls[3]).Visible = false;
            }

            if (((Label)e.Row.Cells[3].Controls[3]).Text != "")
            {
                ((DropDownList)e.Row.Cells[3].Controls[1]).Visible = false;
            }
            else
            {
                ((DropDownList)e.Row.Cells[3].Controls[1]).DataSource = _turnos;
                ((DropDownList)e.Row.Cells[3].Controls[1]).DataTextField = "codigoTurno";
                ((DropDownList)e.Row.Cells[3].Controls[1]).DataValueField = "id";
                ((DropDownList)e.Row.Cells[3].Controls[1]).DataBind();
                ((DropDownList)e.Row.Cells[3].Controls[1]).Items.Insert(0, "Seleccione...");

                ((Label)e.Row.Cells[3].Controls[3]).Visible = false;
            }

            if (((Button)e.Row.Cells[4].Controls[3]).CommandArgument != "1")
            {
                ((Label)e.Row.Cells[4].Controls[1]).Visible = false;
                ((Button)e.Row.Cells[4].Controls[3]).Visible = false;
                e.Row.Cells[4].Visible = false;
            }
            else
                ((Button)e.Row.Cells[4].Controls[3]).Visible = true;
        }
    }

    protected void btnAgregarAusencia_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow _linea in grvAusencias.Rows)
        {
            if (((Label)_linea.Cells[1].Controls[3]).Text != "")
            {
                _dtAusencias.Rows.Add(
                    ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip,
                    ((Label)_linea.Cells[1].Controls[3]).ToolTip,
                    ((Label)_linea.Cells[1].Controls[3]).Text,
                    ((Label)_linea.Cells[2].Controls[3]).ToolTip,
                    ((Label)_linea.Cells[2].Controls[3]).Text,
                    ((Label)_linea.Cells[3].Controls[3]).ToolTip,
                    ((Label)_linea.Cells[3].Controls[3]).Text
                    );
            }
        }
        _dtAusencias.Rows.Add(null, null, null, null, null, null, null, 1);

        grvAusencias.DataSource = _dtAusencias;
        grvAusencias.DataBind();
    }

    protected void btnEliminarAusencia_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.RRHHAusencia.Substring(2, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (((LinkButton)sender).ToolTip != "")
        {
            MetodosAusencia.Borrar(int.Parse(((LinkButton)sender).ToolTip), conZupla);

            DateTime _fecha;
            if (DateTime.TryParse(txtFecha.Text, out _fecha))
            {
                CargarAusenciasParaElDia();
            }
        }
        else
        {
            foreach (GridViewRow _linea in grvAusencias.Rows)
            {
                if (((LinkButton)_linea.Cells[0].Controls[1]).ToolTip != "")
                {
                    _dtAusencias.Rows.Add(
                        ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip,
                        ((Label)_linea.Cells[1].Controls[3]).ToolTip,
                        ((Label)_linea.Cells[1].Controls[3]).Text,
                        ((Label)_linea.Cells[2].Controls[3]).ToolTip,
                        ((Label)_linea.Cells[2].Controls[3]).Text,
                        ((Label)_linea.Cells[3].Controls[3]).ToolTip,
                        ((Label)_linea.Cells[3].Controls[3]).Text
                        );
                }
            }
        }

        grvAusencias.DataSource = _dtAusencias;
        grvAusencias.DataBind();
    }

    protected void btnGuardarAusencia_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.RRHHAusencia.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        TableCell _celda = (TableCell)((Button)sender).Parent;
        GridViewRow _linea = (GridViewRow)_celda.Parent;
        if (((DropDownList)_linea.Cells[1].Controls[1]).SelectedIndex > 0)
        {
            rrhhAusencia _ausencia = new rrhhAusencia
            {
                Fecha = DateTime.Parse(txtFecha.Text),
                IdTrabajador = int.Parse(((DropDownList)_linea.Cells[1].Controls[1]).SelectedValue),
                IdTipoAusencia = ((DropDownList)_linea.Cells[2].Controls[1]).SelectedIndex > 0 ? int.Parse(((DropDownList)_linea.Cells[2].Controls[1]).SelectedValue) : (int?)null,
                IdTurno = ((DropDownList)_linea.Cells[3].Controls[1]).SelectedIndex > 0 ? int.Parse(((DropDownList)_linea.Cells[3].Controls[1]).SelectedValue) : (int?)null,
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };
            try
            {
                if (((LinkButton)_linea.Cells[0].Controls[1]).ToolTip == "")
                    MetodosAusencia.Insertar(_ausencia, conZupla);
                else
                {
                    _ausencia.Id = int.Parse(((LinkButton)_linea.Cells[0].Controls[1]).ToolTip);
                    MetodosAusencia.Actualizar(_ausencia, conZupla);
                }

                ((Button)_celda.Controls[3]).Visible = false;
                ((Label)_celda.Controls[1]).Visible = true;
                ((Label)_celda.Controls[1]).Text = "Registro guardado";
                ((Label)_celda.Controls[1]).ForeColor = Color.Green;
            }
            catch (Exception exp)
            {
                Utilidades.EnviarCorreoDeError("enava@zupla.com.ve", "RRHH", "Registro de ausencias", exp.Message, exp.StackTrace);

                ((Button)_celda.Controls[3]).Visible = false;
                ((Label)_celda.Controls[1]).Visible = true;
                ((Label)_celda.Controls[1]).Text = "Fallo en la opeación";
                ((Label)_celda.Controls[1]).ForeColor = Color.Red;
            }
        }
    }
}