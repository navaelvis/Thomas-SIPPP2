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
using System.Data.OleDb;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class RRHH_AsignarTurnoPorTrabajador : System.Web.UI.Page
{
    //OleDbConnection conRRHH = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=""\\dc\Control_de_asistencia$\standard\Att2003.mdb"";");
    OleDbConnection conRRHH = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""\\fs.zupla.com.ve\Corporacion\ControlDeAsistencia\standard\Att2003.mdb"";");
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable dtTrabajadores = new DataTable();
    DataTable dtTrabajadoresHorarios = new DataTable();
    DataTable dtDepartamentos = new DataTable();
    DataTable dtHorarios = new DataTable();
    OleDbDataAdapter daTrabajadores;
    OleDbDataAdapter daTrabajadoresHorarios;
    OleDbDataAdapter daDepartamentos;
    OleDbDataAdapter daHorarios;

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Asignar horarios" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHAsignarHorario.Substring(0, 1) == "1")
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

        daTrabajadores = new OleDbDataAdapter("select * from userinfo" + (drpDepartamento.SelectedIndex > 0 ? " where deptid = " + drpDepartamento.SelectedValue : "") + " order by name" , conRRHH);
        daDepartamentos = new OleDbDataAdapter("select * from dept", conRRHH);
        daHorarios = new OleDbDataAdapter("select * from timetable", conRRHH);

        daDepartamentos.Fill(dtDepartamentos);
        daHorarios.Fill(dtHorarios);
        
        if (!IsPostBack)
        {
            SetearFechaDesdeElMiercoles(System.DateTime.Today);

            daTrabajadores.Fill(dtTrabajadores);
            

            if (daTrabajadores.SelectCommand.Connection.State != ConnectionState.Closed)
                daTrabajadores.SelectCommand.Connection.Close();

            grvTrabajador.DataSource = dtTrabajadores;
            grvTrabajador.DataBind();

            DateTime _primeraFecha = DateTime.Parse(txtFechaDesde.Text);
            for (int _columna = 2; _columna < grvTrabajador.HeaderRow.Cells.Count - 1; _columna++)
            {
                if (_primeraFecha.AddDays(_columna - 2).DayOfWeek == DayOfWeek.Saturday || _primeraFecha.AddDays(_columna - 2).DayOfWeek == DayOfWeek.Sunday)
                    continue;
                //grvTrabajador.HeaderRow.Cells[_columna].Text = _primeraFecha.ToString("dd/MMM");
                //grvTrabajador.HeaderRow.Cells[_columna].ToolTip = _primeraFecha.ToShortDateString();

                grvTrabajador.HeaderRow.Cells[_columna].Text = _primeraFecha.AddDays(_columna - 2).ToString("ddd dd-MMM");
                grvTrabajador.HeaderRow.Cells[_columna].ToolTip = _primeraFecha.AddDays(_columna - 2).ToString("yyyy-MM-dd");
            }

            List<int> _idsDepartamentos = new List<int>();
            foreach (DataRow _trabajador in dtTrabajadores.Rows)
            {
                if (!_idsDepartamentos.Any(id => id.ToString() == _trabajador["Deptid"]))
                    _idsDepartamentos.Add(int.Parse(_trabajador["Deptid"].ToString()));
            }

            drpDepartamento.Items.Add("Todos...");
            foreach (DataRow _departamento in dtDepartamentos.Rows)
            {
                if (_idsDepartamentos.Any(id => id.ToString() == _departamento["Deptid"].ToString()))
                    drpDepartamento.Items.Add(new ListItem(_departamento["DeptName"].ToString(), _departamento["Deptid"].ToString()));
            }

            CargarHorariosParaSemanaSeleccionada();
        }
    }

    private void SetearFechaDesdeElMiercoles(DateTime pFechaSeleccionada)
    {
        int _diaDeSemanaDeHorario = (int)pFechaSeleccionada.DayOfWeek;
        if (pFechaSeleccionada.DayOfWeek >= DayOfWeek.Monday)
            txtFechaDesde.Text = pFechaSeleccionada.AddDays(1 - _diaDeSemanaDeHorario).ToShortDateString();
        else if (pFechaSeleccionada.DayOfWeek < DayOfWeek.Monday)
            txtFechaDesde.Text = pFechaSeleccionada.AddDays((-1) * (2 + _diaDeSemanaDeHorario)).ToShortDateString();
        txtFechaHasta.Text = DateTime.Parse(txtFechaDesde.Text).AddDays(4).ToShortDateString();
    }

    protected void grvTrabajador_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            ((DropDownList)e.Row.Cells[1].Controls[1]).DataSource = dtHorarios;
            ((DropDownList)e.Row.Cells[1].Controls[1]).DataValueField = "timeid";
            ((DropDownList)e.Row.Cells[1].Controls[1]).DataTextField = "timename";
            ((DropDownList)e.Row.Cells[1].Controls[1]).DataBind();
            ((DropDownList)e.Row.Cells[1].Controls[1]).Items.Insert(0, "...");
            //((DropDownList)e.Row.Cells[1].Controls[1]).SelectedIndex = 0;

            ((DropDownList)e.Row.Cells[2].Controls[1]).DataSource = dtHorarios;
            ((DropDownList)e.Row.Cells[2].Controls[1]).DataValueField = "timeid";
            ((DropDownList)e.Row.Cells[2].Controls[1]).DataTextField = "timename";
            ((DropDownList)e.Row.Cells[2].Controls[1]).DataBind();
            ((DropDownList)e.Row.Cells[2].Controls[1]).Items.Insert(0, "...");
            //((DropDownList)e.Row.Cells[2].Controls[1]).SelectedIndex = 0;

            ((DropDownList)e.Row.Cells[3].Controls[1]).DataSource = dtHorarios;
            ((DropDownList)e.Row.Cells[3].Controls[1]).DataValueField = "timeid";
            ((DropDownList)e.Row.Cells[3].Controls[1]).DataTextField = "timename";
            ((DropDownList)e.Row.Cells[3].Controls[1]).DataBind();
            ((DropDownList)e.Row.Cells[3].Controls[1]).Items.Insert(0, "...");
            //((DropDownList)e.Row.Cells[3].Controls[1]).SelectedIndex = 0;

            ((DropDownList)e.Row.Cells[4].Controls[1]).DataSource = dtHorarios;
            ((DropDownList)e.Row.Cells[4].Controls[1]).DataValueField = "timeid";
            ((DropDownList)e.Row.Cells[4].Controls[1]).DataTextField = "timename";
            ((DropDownList)e.Row.Cells[4].Controls[1]).DataBind();
            ((DropDownList)e.Row.Cells[4].Controls[1]).Items.Insert(0, "...");
            //((DropDownList)e.Row.Cells[4].Controls[1]).SelectedIndex = 0;

            ((DropDownList)e.Row.Cells[5].Controls[1]).DataSource = dtHorarios;
            ((DropDownList)e.Row.Cells[5].Controls[1]).DataValueField = "timeid";
            ((DropDownList)e.Row.Cells[5].Controls[1]).DataTextField = "timename";
            ((DropDownList)e.Row.Cells[5].Controls[1]).DataBind();
            ((DropDownList)e.Row.Cells[5].Controls[1]).Items.Insert(0, "...");
            //((DropDownList)e.Row.Cells[5].Controls[1]).SelectedIndex = 0;

            ((DropDownList)e.Row.Cells[6].Controls[1]).DataSource = dtHorarios;
            ((DropDownList)e.Row.Cells[6].Controls[1]).DataValueField = "timeid";
            ((DropDownList)e.Row.Cells[6].Controls[1]).DataTextField = "timename";
            ((DropDownList)e.Row.Cells[6].Controls[1]).DataBind();
            ((DropDownList)e.Row.Cells[6].Controls[1]).Items.Insert(0, "...");
            //((DropDownList)e.Row.Cells[6].Controls[1]).SelectedIndex = 0;

            ((DropDownList)e.Row.Cells[7].Controls[1]).DataSource = dtHorarios;
            ((DropDownList)e.Row.Cells[7].Controls[1]).DataValueField = "timeid";
            ((DropDownList)e.Row.Cells[7].Controls[1]).DataTextField = "timename";
            ((DropDownList)e.Row.Cells[7].Controls[1]).DataBind();
            ((DropDownList)e.Row.Cells[7].Controls[1]).Items.Insert(0, "...");
            //((DropDownList)e.Row.Cells[7].Controls[1]).SelectedIndex = 0;

            ((DropDownList)e.Row.Cells[8].Controls[1]).DataSource = dtHorarios;
            ((DropDownList)e.Row.Cells[8].Controls[1]).DataValueField = "timeid";
            ((DropDownList)e.Row.Cells[8].Controls[1]).DataTextField = "timename";
            ((DropDownList)e.Row.Cells[8].Controls[1]).DataBind();
            ((DropDownList)e.Row.Cells[8].Controls[1]).Items.Insert(0, "...");
            //((DropDownList)e.Row.Cells[8].Controls[1]).SelectedIndex = 0;
        }
    }

    protected void drpHorarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridViewRow _linea = (GridViewRow)((DropDownList)sender).Parent.Parent;

        ((DropDownList)_linea.Cells[2].Controls[1]).SelectedIndex = ((DropDownList)_linea.Cells[2].Controls[1]).Items.IndexOf(((DropDownList)_linea.Cells[2].Controls[1]).Items.FindByValue(((DropDownList)sender).SelectedValue));
        ((DropDownList)_linea.Cells[3].Controls[1]).SelectedIndex = ((DropDownList)_linea.Cells[3].Controls[1]).Items.IndexOf(((DropDownList)_linea.Cells[3].Controls[1]).Items.FindByValue(((DropDownList)sender).SelectedValue));
        ((DropDownList)_linea.Cells[4].Controls[1]).SelectedIndex = ((DropDownList)_linea.Cells[4].Controls[1]).Items.IndexOf(((DropDownList)_linea.Cells[4].Controls[1]).Items.FindByValue(((DropDownList)sender).SelectedValue));
        ((DropDownList)_linea.Cells[5].Controls[1]).SelectedIndex = ((DropDownList)_linea.Cells[5].Controls[1]).Items.IndexOf(((DropDownList)_linea.Cells[5].Controls[1]).Items.FindByValue(((DropDownList)sender).SelectedValue));
        ((DropDownList)_linea.Cells[6].Controls[1]).SelectedIndex = ((DropDownList)_linea.Cells[6].Controls[1]).Items.IndexOf(((DropDownList)_linea.Cells[6].Controls[1]).Items.FindByValue(((DropDownList)sender).SelectedValue));
        ((DropDownList)_linea.Cells[7].Controls[1]).SelectedIndex = ((DropDownList)_linea.Cells[7].Controls[1]).Items.IndexOf(((DropDownList)_linea.Cells[7].Controls[1]).Items.FindByValue(((DropDownList)sender).SelectedValue));
        ((DropDownList)_linea.Cells[8].Controls[1]).SelectedIndex = ((DropDownList)_linea.Cells[8].Controls[1]).Items.IndexOf(((DropDownList)_linea.Cells[8].Controls[1]).Items.FindByValue(((DropDownList)sender).SelectedValue));
        ((CheckBox)_linea.Cells[9].Controls[1]).Checked = true;
    }

    protected void drpHorariosFecha_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridViewRow _linea = (GridViewRow) ((TableCell)((DropDownList)sender).Parent).Parent;
        ((CheckBox)_linea.Cells[9].Controls[1]).Checked = true;
    }

    protected void btnFiltrar_Click(object sender, EventArgs e)
    {
        daTrabajadores.Fill(dtTrabajadores);
        if (daTrabajadores.SelectCommand.Connection.State != ConnectionState.Closed)
            daTrabajadores.SelectCommand.Connection.Close();

        grvTrabajador.DataSource = dtTrabajadores;
        grvTrabajador.DataBind();

        DateTime _primeraFecha = DateTime.Parse(txtFechaDesde.Text);
        for (int _columna = 2; _columna < grvTrabajador.HeaderRow.Cells.Count - 1; _columna++)
        {
            grvTrabajador.HeaderRow.Cells[_columna].Text = _primeraFecha.AddDays(_columna - 2).ToString("ddd dd-MMM");
            grvTrabajador.HeaderRow.Cells[_columna].ToolTip = _primeraFecha.AddDays(_columna - 2).ToString("yyyy-MM-dd");
        }

        CargarHorariosParaSemanaSeleccionada();
    }

    protected void txtFechaDesde_TextChanged(object sender, EventArgs e)
    {
        SetearFechaDesdeElMiercoles(DateTime.Parse(txtFechaDesde.Text));

        btnFiltrar_Click(sender, e);
        //DateTime _primeraFecha = DateTime.Parse(txtFechaDesde.Text);
        //for (int _columna = 2; _columna < grvTrabajador.HeaderRow.Cells.Count - 1; _columna++)
        //{
        //    grvTrabajador.HeaderRow.Cells[_columna].Text = _primeraFecha.AddDays(_columna - 2).ToString("ddd dd-MMM");
        //    grvTrabajador.HeaderRow.Cells[_columna].ToolTip = _primeraFecha.AddDays(_columna - 2).ToString("yyyy-MM-dd");
        //}

        //CargarHorariosParaSemanaSeleccionada();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.RRHHAsignarHorario.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (conRRHH.State != ConnectionState.Open) conRRHH.Open();

        foreach (GridViewRow _linea in grvTrabajador.Rows)
        {
            if (_linea.RowType == DataControlRowType.DataRow)
            {
                if (((CheckBox)_linea.Cells[9].Controls[1]).Checked)
                {
                    for (int _fecha = 2; _fecha < grvTrabajador.HeaderRow.Cells.Count - 1; _fecha++)
                    {
                        if (grvTrabajador.HeaderRow.Cells[_fecha].ToolTip != "")
                        {
                            if (((DropDownList)_linea.Cells[_fecha].Controls[1]).SelectedIndex > 0)
                            {
                                if (new DateTime(
                                    int.Parse(grvTrabajador.HeaderRow.Cells[_fecha].ToolTip.Substring(0, 4)),
                                    int.Parse(grvTrabajador.HeaderRow.Cells[_fecha].ToolTip.Substring(5, 2)),
                                    int.Parse(grvTrabajador.HeaderRow.Cells[_fecha].ToolTip.Substring(8, 2))).DayOfWeek == DayOfWeek.Saturday ||
                                    new DateTime(
                                    int.Parse(grvTrabajador.HeaderRow.Cells[_fecha].ToolTip.Substring(0, 4)),
                                    int.Parse(grvTrabajador.HeaderRow.Cells[_fecha].ToolTip.Substring(5, 2)),
                                    int.Parse(grvTrabajador.HeaderRow.Cells[_fecha].ToolTip.Substring(8, 2))).DayOfWeek == DayOfWeek.Sunday
                                    )
                                    continue;

                                OleDbCommand cmdExisteHorario = new OleDbCommand("select * from usertempshift " +
                                                                                 "where Userid = '" + ((Label)_linea.Cells[0].Controls[1]).ToolTip + "' and " +
                                                                                       "workdate = '" + grvTrabajador.HeaderRow.Cells[_fecha].ToolTip + "'", conRRHH);
                                OleDbCommand cmdInsertarHorario = new OleDbCommand("insert into usertempshift " +
                                                                                               "(Userid, Timeid, WorkDate) " +
                                                                                   "values ('" + ((Label)_linea.Cells[0].Controls[1]).ToolTip + "', " + ((DropDownList)_linea.Cells[_fecha].Controls[1]).SelectedValue + ", '" + grvTrabajador.HeaderRow.Cells[_fecha].ToolTip + "')", conRRHH);
                                OleDbCommand cmdActualizarHorario = new OleDbCommand("update usertempshift " +
                                                                                     "set Timeid = " + ((DropDownList)_linea.Cells[_fecha].Controls[1]).SelectedValue + " " +
                                                                                     "where Userid = '" + ((Label)_linea.Cells[0].Controls[1]).ToolTip + "' and " +
                                                                                           "workdate = '" + grvTrabajador.HeaderRow.Cells[_fecha].ToolTip + "'", conRRHH);
                                try
                                {
                                    OleDbDataReader _reader = cmdExisteHorario.ExecuteReader();
                                    if (_reader.Read()) cmdActualizarHorario.ExecuteNonQuery();
                                    else cmdInsertarHorario.ExecuteNonQuery();
                                }
                                catch { }
                            }
                        }
                    }
                }
            }
        }

        if (conRRHH.State != ConnectionState.Closed) conRRHH.Close();
    }

    private void CargarHorariosParaSemanaSeleccionada()
    {
        string _fechas = "";
        foreach (TableCell _celda in grvTrabajador.HeaderRow.Cells)
        {
            if (_celda.ToolTip == "")
                continue;

            if(_fechas != "")
                _fechas = _fechas + ", ";
            _fechas = _fechas + "'" + _celda.ToolTip + "'";
        }
        
        daTrabajadoresHorarios = new OleDbDataAdapter("select * from usertempshift where workdate in (" + _fechas + ")", conRRHH);
        daTrabajadoresHorarios.Fill(dtTrabajadoresHorarios);

        foreach (DataRow _dr in dtTrabajadoresHorarios.Rows)
        {
            foreach (GridViewRow _linea in grvTrabajador.Rows)
            {
                if (((Label)_linea.Cells[0].Controls[1]).ToolTip == _dr["UserId"].ToString())
                {
                    for (int _fecha = 2; _fecha < _linea.Cells.Count; _fecha++)
                    {
                        if (grvTrabajador.HeaderRow.Cells[_fecha].ToolTip == _dr["WorkDate"].ToString())
                            ((DropDownList)_linea.Cells[_fecha].Controls[1]).SelectedIndex =
                                ((DropDownList)_linea.Cells[_fecha].Controls[1]).Items.IndexOf(((DropDownList)_linea.Cells[_fecha].Controls[1]).Items.FindByValue(_dr["Timeid"].ToString()));
                    }
                }
            }
        }
    }

    protected void drpDepartamento_SelectedIndexChanged(object sender, EventArgs e)
    {
        btnFiltrar_Click(sender, e);
    }
}