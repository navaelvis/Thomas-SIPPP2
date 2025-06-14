using Datos;
using Datos.General;
using Datos.Mantenimiento;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.General;
using Dominio.Mantenimiento;
using Dominio.Produccion;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Mantenimiento_Ausencias_AusenciasMtto : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Registro de ausencias de Mtto." });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ManAusencias.Substring(0, 1) == "1")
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

        if (!IsPostBack)
        {
            txtFecha.Text = DateTime.Now.ToShortDateString();

            CargarTrabajadores();

            //drpTurno.Items.Add("Seleccione...");
            //List<proTurno> _turnos = MetodosTurno.ObtenerTodos(conZupla);
            //foreach (proTurno _turno in _turnos)
            //{
            //    drpTurno.Items.Add(new ListItem(_turno.CodigoTurno, _turno.Id.ToString()));
            //}
        }
        lblInfo.Text = "";
    }

    protected void txtFecha_TextChanged(object sender, EventArgs e)
    {
        DateTime _fecha;
        if (DateTime.TryParse(txtFecha.Text, out _fecha))// && drpTurno.SelectedIndex > 0)
        {
            CargarTrabajadores();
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
            CargarTrabajadores();
            CargarAusenciasParaElDia();
        }
        popCalFecha.Cancel();
    }

    protected void lstTrabajadores_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[] { new DataColumn { ColumnName = "id" },
                                               new DataColumn { ColumnName = "idTrabajador" },
                                               new DataColumn { ColumnName = "nombre" },
                                               new DataColumn { ColumnName = "idTipoAusencia" }});
        foreach (GridViewRow _linea in grvAusentes.Rows)
        {
            dt.Rows.Add(((LinkButton)_linea.Cells[0].Controls[1]).ToolTip, ((LinkButton)_linea.Cells[0].Controls[1]).Text, TraducirHTML(_linea.Cells[1].Text), ((DropDownList)_linea.Cells[2].Controls[1]).SelectedIndex > 0 ? ((DropDownList)_linea.Cells[2].Controls[1]).SelectedValue : "");
        }
        dt.Rows.Add("", lstTrabajadores.SelectedValue, lstTrabajadores.SelectedItem.Text, "");
        lstTrabajadores.Items.Remove(lstTrabajadores.SelectedItem);

        grvAusentes.DataSource = dt;
        grvAusentes.DataBind();
    }

    protected void grvAusentes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (((LinkButton)e.CommandSource).ToolTip != "")
        {
            if (MetodosAusenciaMantenimiento.Borrar(int.Parse(((LinkButton)e.CommandSource).ToolTip), conZupla))
            {
                CargarAusenciasParaElDia();

                lblInfo.Text = "Registro eliminado con éxito.";
                lblInfo.ForeColor = System.Drawing.Color.Green;
            }
        }
        else
        {
            DataTable dt = new DataTable();
            dt.Columns.AddRange(new DataColumn[] { new DataColumn { ColumnName = "id" },
                                               new DataColumn { ColumnName = "idTrabajador" },
                                               new DataColumn { ColumnName = "nombre" },
                                               new DataColumn { ColumnName = "idTipoAusencia" }});
            foreach (GridViewRow _linea in grvAusentes.Rows)
            {
                if (((LinkButton)_linea.Cells[0].Controls[1]).Text != e.CommandArgument.ToString())
                    dt.Rows.Add(((LinkButton)_linea.Cells[0].Controls[1]).ToolTip, ((LinkButton)_linea.Cells[0].Controls[1]).Text, TraducirHTML(_linea.Cells[1].Text), ((DropDownList)_linea.Cells[2].Controls[1]).SelectedValue);
            }

            foreach (ListItem _item in lstTrabajadores.Items)
            {
                if (_item.Text.CompareTo(((TableRow)((TableCell)((LinkButton)e.CommandSource).Parent).Parent).Cells[1].Text) > 0)
                {
                    lstTrabajadores.Items.Insert(lstTrabajadores.Items.IndexOf(_item), new ListItem(((TableRow)((TableCell)((LinkButton)e.CommandSource).Parent).Parent).Cells[1].Text, ((LinkButton)e.CommandSource).Text));
                    break;
                }
            }

            grvAusentes.DataSource = dt;
            grvAusentes.DataBind();
        }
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

    protected void btnGuardarAusencias_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ManAusencias.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        DateTime _fecha;
        if (DateTime.TryParse(txtFecha.Text, out _fecha))// && drpTurno.SelectedIndex > 0)
        {
            MetodosAusenciaMantenimiento.BorrarPorFecha(_fecha, conZupla);
            foreach (GridViewRow _linea in grvAusentes.Rows)
            {
                manAusencia _ausencia = new manAusencia
                {
                    IdTrabajador = int.Parse(((LinkButton)_linea.Cells[0].Controls[1]).Text),
                    Fecha = _fecha,
                    IdTipoAusencia = ((DropDownList)_linea.Cells[2].Controls[1]).SelectedIndex > 0 ? int.Parse(((DropDownList)_linea.Cells[2].Controls[1]).SelectedValue) : (int?)null,
                    Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                };

                if (_ausencia.Id == 0)
                {
                    if (MetodosAusenciaMantenimiento.Insertar(_ausencia, conZupla))
                    {
                        lblInfo.Text = "Registro ingresado con éxito.";
                        lblInfo.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosAusenciaMantenimiento.Actualizar(_ausencia, conZupla))
                    {
                        lblInfo.Text = "Registro actualizado con éxito.";
                        lblInfo.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
        }
    }

    protected void grvAusentes_DataBound(object sender, EventArgs e)
    {
        foreach (GridViewRow _linea in grvAusentes.Rows)
        {
            if (_linea.RowType != DataControlRowType.Header && _linea.RowType != DataControlRowType.Footer)
            {
                ((DropDownList)_linea.Cells[2].Controls[1]).Items.Add("Seleccione...");
                List<proTipoAusencia> _tiposAusencia = MetodosTipoAusencia.ObtenerTodos(conZupla);
                foreach (proTipoAusencia _tipo in _tiposAusencia)
                {
                    ((DropDownList)_linea.Cells[2].Controls[1]).Items.Add(new ListItem(_tipo.CodigoTipoAusencia, _tipo.Id.ToString()));
                }

                if (((Label)_linea.Cells[2].Controls[3]).ToolTip != "" && ((Label)_linea.Cells[2].Controls[3]).ToolTip != "Selecccione...")
                {
                    int idTipoAusencia = int.Parse(((Label)_linea.Cells[2].Controls[3]).ToolTip);
                    ((DropDownList)_linea.Cells[2].Controls[1]).SelectedIndex = ((DropDownList)_linea.Cells[2].Controls[1]).Items.IndexOf(((DropDownList)_linea.Cells[2].Controls[1]).Items.FindByValue(((Label)_linea.Cells[2].Controls[3]).ToolTip));
                }
            }
        }
    }

    private void CargarAusenciasParaElDia()
    {
        List<manAusencia> _ausencias = MetodosAusenciaMantenimiento.BuscarPorFecha(DateTime.Parse(txtFecha.Text), conZupla);//.Where(aus => aus.IdTurno.ToString() == drpTurno.SelectedValue).ToList();
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[] { new DataColumn { ColumnName = "id" },
                                               new DataColumn { ColumnName = "idTrabajador" },
                                               new DataColumn { ColumnName = "nombre" },
                                               new DataColumn { ColumnName = "idTipoAusencia" }});
        foreach (manAusencia _ausencia in _ausencias)
        {
            dt.Rows.Add(_ausencia.Id, _ausencia.IdTrabajador, lstTrabajadores.Items.FindByValue(_ausencia.IdTrabajador.ToString()).Text, _ausencia.IdTipoAusencia.HasValue ? _ausencia.IdTipoAusencia.Value.ToString() : "");
            lstTrabajadores.Items.Remove(lstTrabajadores.Items.FindByValue(_ausencia.IdTrabajador.ToString()));
        }

        grvAusentes.DataSource = dt;
        grvAusentes.DataBind();
    }

    protected void drpTurno_SelectedIndexChanged(object sender, EventArgs e)
    {
        DateTime _fecha;
        if (DateTime.TryParse(txtFecha.Text, out _fecha))// && drpTurno.SelectedIndex > 0)
        {
            CargarTrabajadores();
            CargarAusenciasParaElDia();
        }
        popCalFecha.Cancel();
    }

    private void CargarTrabajadores()
    {
        lstTrabajadores.Items.Clear();
        /*DataTable dtTrabajadores = conZupla.ObtenerTrabajadores();
        foreach (DataRow dr in dtTrabajadores.Rows)
        {
            DateTime _fechaDesactivacion;
            DateTime.TryParse(dr["fechaDesactivacion"].ToString(), out _fechaDesactivacion);
            if (dr["departamento"].ToString() == "MANTENIMIENTO" || _fechaDesactivacion >= DateTime.Parse(txtFecha.Text))
                lstTrabajadores.Items.Add(new ListItem(dr["nombre"].ToString(), dr["id"].ToString()));
        }*/

        foreach(rrhhTrabajador _trabajador in MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Activo))
        {
            if (_trabajador.Departamento.ToLower() == "mantenimiento" || _trabajador.FechaDesactivacion >= DateTime.Parse(txtFecha.Text))
                lstTrabajadores.Items.Add(new ListItem(_trabajador.Nombre, _trabajador.id.ToString()));
        }
    }

    protected void calFecha_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
    {
        var sel = calFecha.VisibleDate;
        txtFecha.Focus();
    }
}