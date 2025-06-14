using Datos;
using Datos.General;
using Datos.RRHH;
using Dominio.General;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class RRHH_Formacion_FormacionEvaluacion : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();
    List<rrhhFormacion> _formaciones = new List<rrhhFormacion>();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Evaluación de formación" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHFormacion.Substring(0, 1) == "1")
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
                new DataColumn("descripcion"),
                new DataColumn("fechaInicio"),
                new DataColumn("fechaFin")
            });

        if (!IsPostBack)
        {
            
        }
    }

    protected void btnBuscarFormacion_Click(object sender, ImageClickEventArgs e)
    {
        _formaciones = MetodosFormacion.ObtenerTodos(conZupla);

        foreach (rrhhFormacion _formacion in _formaciones.OrderByDescending(form => form.FechaInicio))
            _dt.Rows.Add(_formacion.Id, _formacion.Descripcion, _formacion.FechaInicio.ToShortDateString(), _formacion.FechaFin.ToShortDateString());

        grvFormaciones.DataSource = _dt;
        grvFormaciones.DataBind();

        modFormaciones.Show();
    }

    protected void btnGuardarEvaluacion_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.RRHHFormacion.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        int _idFormacion = int.Parse(txtDescripcion.ToolTip);
        int _idTrabajador = int.Parse(drpParticipantes.SelectedValue);

        rrhhFormacionTrabajador _formacionTrabajador = MetodosFormacionTrabajador.BuscarPorIdFormacionIdTrabajador(_idFormacion, _idTrabajador, conZupla);
        MetodosFormacionEvaluacion.BorrarPorIdFormacion(_formacionTrabajador.Id, conZupla);

        for (int _criterio = 1; _criterio <= 16; _criterio++)
        {
            rrhhFormacionEvaluacion _formacionEvaluacion = new rrhhFormacionEvaluacion();
            _formacionEvaluacion.IdFormacionTrabajador = _formacionTrabajador.Id;
            _formacionEvaluacion.IdCriterio = _criterio;
            _formacionEvaluacion.Usuario = _usuario.UserName;
            
            if (_criterio <= 15)
            {
                if (((CheckBox)tblCriteriosA.FindControl("chkExcelente" + _criterio.ToString())).Checked)
                    _formacionEvaluacion.IdEscala = 1;
                else if (((CheckBox)tblCriteriosA.FindControl("chkBueno" + _criterio.ToString())).Checked)
                    _formacionEvaluacion.IdEscala = 2;
                else if (((CheckBox)tblCriteriosA.FindControl("chkRegular" + _criterio.ToString())).Checked)
                    _formacionEvaluacion.IdEscala = 3;
                else if (((CheckBox)tblCriteriosA.FindControl("chkDeficiente" + _criterio.ToString())).Checked)
                    _formacionEvaluacion.IdEscala = 4;
            }

            if (_criterio == 14)
                _formacionEvaluacion.Explique = txtExplique14.Text;
            if (_criterio == 15)
                _formacionEvaluacion.Explique = txtExplique15.Text;
            if (_criterio == 16)
            {
                _formacionEvaluacion.Explique = txtCometario.Text;
                _formacionEvaluacion.Mejora = txtMejora16.Text;
            }

            MetodosFormacionEvaluacion.Insertar(_formacionEvaluacion, conZupla);
        }

        lblInfo.Text = "Registro ingresado con éxito.";
        lblInfo.ForeColor = System.Drawing.Color.Green;
    }

    protected void lnkFormacion_Click(object sender, EventArgs e)
    {
        LimpiarControles();
        drpParticipantes.Items.Clear();

        rrhhFormacion _formacion = MetodosFormacion.Buscar(int.Parse(((LinkButton)sender).ToolTip), conZupla);
        List<rrhhFormacionTrabajador> _formacionTrabajadores = MetodosFormacionTrabajador.BuscarPorIdFormacion(_formacion.Id, conZupla);

        txtDescripcion.ToolTip = _formacion.Id.ToString();
        txtDescripcion.Text = _formacion.Descripcion;

        List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);

        foreach (rrhhTrabajador _trabajador in _trabajadores.OrderBy(tra => tra.Nombre))
        {
            if (_formacionTrabajadores.Any(forTra => forTra.IdTrabajador == _trabajador.id))
                drpParticipantes.Items.Add(new ListItem { Text = _trabajador.Nombre, Value = _trabajador.id.ToString() });
        }
        drpParticipantes.Items.Insert(0, "Seleccione...");
    }

    protected void chk_CheckedChanged(object sender, EventArgs e)
    {
        if (!((CheckBox)sender).Checked)
            return;

        int _numero = 0;
        if (!int.TryParse(((CheckBox)sender).ID.Substring(((CheckBox)sender).ID.Length - 2), out _numero))
            int.TryParse(((CheckBox)sender).ID.Substring(((CheckBox)sender).ID.Length - 1), out _numero);

        if (_numero < 14)
        {
            if (!((CheckBox)sender).ID.Contains("Excelente")) ((CheckBox)tblCriteriosA.FindControl("chkExcelente" + _numero.ToString())).Checked = false;
            if (!((CheckBox)sender).ID.Contains("Bueno")) ((CheckBox)tblCriteriosA.FindControl("chkBueno" + _numero.ToString())).Checked = false;
            if (!((CheckBox)sender).ID.Contains("Regular")) ((CheckBox)tblCriteriosA.FindControl("chkRegular" + _numero.ToString())).Checked = false;
            if (!((CheckBox)sender).ID.Contains("Deficiente")) ((CheckBox)tblCriteriosA.FindControl("chkDeficiente" + _numero.ToString())).Checked = false;
        }
        else
        {
            if (!((CheckBox)sender).ID.Contains("Excelente")) ((CheckBox)tblCriteriosB.FindControl("chkExcelente" + _numero.ToString())).Checked = false;
            if (!((CheckBox)sender).ID.Contains("Bueno")) ((CheckBox)tblCriteriosB.FindControl("chkBueno" + _numero.ToString())).Checked = false;
            if (!((CheckBox)sender).ID.Contains("Regular")) ((CheckBox)tblCriteriosB.FindControl("chkRegular" + _numero.ToString())).Checked = false;
            if (!((CheckBox)sender).ID.Contains("Deficiente")) ((CheckBox)tblCriteriosB.FindControl("chkDeficiente" + _numero.ToString())).Checked = false;
        }
    }

    protected void drpParticipantes_SelectedIndexChanged(object sender, EventArgs e)
    {
        LimpiarControles();

        if (drpParticipantes.SelectedIndex > 0)
        {
            txtCI.Text = MetodosTrabajador.Buscar(int.Parse(drpParticipantes.SelectedValue), conZupla).Cedula;

            rrhhFormacionTrabajador _formacionTrabajador = MetodosFormacionTrabajador.BuscarPorIdFormacionIdTrabajador(int.Parse(txtDescripcion.ToolTip), int.Parse(drpParticipantes.SelectedValue), conZupla);
            List<rrhhFormacionEvaluacion> _formacionEvaluaciones = MetodosFormacionEvaluacion.BuscarPorIdFormacionTrabajador(_formacionTrabajador.Id, conZupla);

            foreach (rrhhFormacionEvaluacion _formacionEvaluacion in _formacionEvaluaciones)
            {
                if (_formacionEvaluacion.IdCriterio < 14)
                {
                    switch (_formacionEvaluacion.IdEscala)
                    {
                        case 1: ((CheckBox)tblCriteriosA.FindControl("chkExcelente" + _formacionEvaluacion.IdCriterio.ToString())).Checked = true; break;
                        case 2: ((CheckBox)tblCriteriosA.FindControl("chkBueno" + _formacionEvaluacion.IdCriterio.ToString())).Checked = true; break;
                        case 3: ((CheckBox)tblCriteriosA.FindControl("chkRegular" + _formacionEvaluacion.IdCriterio.ToString())).Checked = true; break;
                        case 4: ((CheckBox)tblCriteriosA.FindControl("chkDeficiente" + _formacionEvaluacion.IdCriterio.ToString())).Checked = true; break;
                    }
                }
                else if (_formacionEvaluacion.IdCriterio < 16)
                {
                    switch (_formacionEvaluacion.IdEscala)
                    {
                        case 1: ((CheckBox)tblCriteriosB.FindControl("chkExcelente" + _formacionEvaluacion.IdCriterio.ToString())).Checked = true; break;
                        case 2: ((CheckBox)tblCriteriosB.FindControl("chkBueno" + _formacionEvaluacion.IdCriterio.ToString())).Checked = true; break;
                        case 3: ((CheckBox)tblCriteriosB.FindControl("chkRegular" + _formacionEvaluacion.IdCriterio.ToString())).Checked = true; break;
                        case 4: ((CheckBox)tblCriteriosB.FindControl("chkDeficiente" + _formacionEvaluacion.IdCriterio.ToString())).Checked = true; break;
                    }
                }

                if (_formacionEvaluacion.IdCriterio == 14)
                    txtExplique14.Text = _formacionEvaluacion.Explique;
                else if (_formacionEvaluacion.IdCriterio == 15)
                    txtExplique15.Text = _formacionEvaluacion.Explique;
                else if (_formacionEvaluacion.IdCriterio == 16)
                {
                    txtCometario.Text = _formacionEvaluacion.Explique;
                    txtMejora16.Text = _formacionEvaluacion.Mejora;
                }
            }
        }
    }

    private void LimpiarControles()
    {
        txtCI.Text = "";
        for (int _numero = 1; _numero <= 15; _numero++)
        {
            if (_numero < 14)
            {
                ((CheckBox)tblCriteriosA.FindControl("chkExcelente" + _numero.ToString())).Checked = false;
                ((CheckBox)tblCriteriosA.FindControl("chkBueno" + _numero.ToString())).Checked = false;
                ((CheckBox)tblCriteriosA.FindControl("chkRegular" + _numero.ToString())).Checked = false;
                ((CheckBox)tblCriteriosA.FindControl("chkDeficiente" + _numero.ToString())).Checked = false;
            }
            else
            {
                ((CheckBox)tblCriteriosB.FindControl("chkExcelente" + _numero.ToString())).Checked = false;
                ((CheckBox)tblCriteriosB.FindControl("chkBueno" + _numero.ToString())).Checked = false;
                ((CheckBox)tblCriteriosB.FindControl("chkRegular" + _numero.ToString())).Checked = false;
                ((CheckBox)tblCriteriosB.FindControl("chkDeficiente" + _numero.ToString())).Checked = false;
            }
        }

        txtExplique14.Text = "";
        txtExplique15.Text = "";
        txtCometario.Text = "";
        txtMejora16.Text = "";
        lblInfo.Text = "";
    }
}