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

public partial class RRHH_Formacion_Formacion : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();
    List<rrhhFormacion> _formaciones = new List<rrhhFormacion>();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Formación" });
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
            string _hoy = DateTime.Now.ToShortDateString();
            txtFechaInicio.Text = _hoy;
            txtFechaFin.Text = _hoy;

            drpTrabajadores.DataSource = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Activo).ToList();
            drpTrabajadores.DataTextField = "nombre";
            drpTrabajadores.DataValueField = "id";
            drpTrabajadores.DataBind();
            drpTrabajadores.Items.Insert(0, "Seleccione...");

            drpEmpresas.DataSource = MetodosEmpresa.ObtenerTodos(conZupla);
            drpEmpresas.DataValueField = "id";
            drpEmpresas.DataTextField = "codigoDeEmpresa";
            drpEmpresas.DataBind();
            drpEmpresas.Items.Insert(0, "Seleccione...");

            drpTutores.DataSource = MetodosTutor.ObtenerTodos(conZupla);
            drpTutores.DataValueField = "id";
            drpTutores.DataTextField = "nombreDeTutor";
            drpTutores.DataBind();
            drpTutores.Items.Insert(0, "Seleccione...");
        }
    }

    protected void lstParticipantes_SelectedIndexChanged(object sender, EventArgs e)
    {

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

    protected void lnkFormacion_Click(object sender, EventArgs e)
    {
        drpTrabajadores.Items.Clear();
        lstParticipantes.Items.Clear();

        rrhhFormacion _formacion = MetodosFormacion.Buscar(int.Parse(((LinkButton)sender).ToolTip), conZupla);
        List<rrhhFormacionTrabajador> _formacionTrabajadores = MetodosFormacionTrabajador.BuscarPorIdFormacion(_formacion.Id, conZupla);

        txtDescripcion.ToolTip = _formacion.Id.ToString();
        txtDescripcion.Text = _formacion.Descripcion;
        txtFechaInicio.Text = _formacion.FechaInicio.ToShortDateString();
        txtFechaFin.Text = _formacion.FechaFin.ToShortDateString();
        txtLugar.Text = _formacion.Lugar;
        //txtTutor.Text = _formacion.Tutor;
        //txtEmpresa.Text = _formacion.Empresa;
        drpTutores.SelectedIndex = _formacion.IdTutor.HasValue ?
            drpTutores.Items.IndexOf(drpTutores.Items.FindByValue(_formacion.IdTutor.Value.ToString())) : 0;
        drpEmpresas.SelectedIndex = _formacion.IdEmpresa.HasValue ?
            drpEmpresas.Items.IndexOf(drpEmpresas.Items.FindByValue(_formacion.IdEmpresa.Value.ToString())) : 0;
        txtDuracion.Text = _formacion.Duracion;
        if (_formacion.IdEstado != 3)
        {
            btnGuardarFormacion.Enabled = true;

            List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Activo || tra.FechaDesactivacion > _formacion.FechaInicio).ToList();

            foreach (rrhhTrabajador _trabajador in _trabajadores.OrderBy(tra => tra.Nombre))
            {
                if (_formacionTrabajadores.Any(forTra => forTra.IdTrabajador == _trabajador.id))
                    lstParticipantes.Items.Add(new ListItem { Text = _trabajador.Nombre, Value = _trabajador.id.ToString() });
                else
                    drpTrabajadores.Items.Add(new ListItem { Text = _trabajador.Nombre, Value = _trabajador.id.ToString() });
            }
            drpTrabajadores.Items.Insert(0, "Seleccione...");
        }
        else
        {
            btnGuardarFormacion.Enabled = false;

            List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);

            foreach (rrhhTrabajador _trabajador in _trabajadores.OrderBy(tra => tra.Nombre))
            {
                if (_formacionTrabajadores.Any(forTra => forTra.IdTrabajador == _trabajador.id))
                    lstParticipantes.Items.Add(new ListItem { Text = _trabajador.Nombre, Value = _trabajador.id.ToString() });
            }
        }
    }

    protected void btnGuardarFormacion_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.RRHHFormacion.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (FormularioEsValido())
        {
            rrhhFormacion _formacion = new rrhhFormacion();
            _formacion.Id = txtDescripcion.ToolTip != "" ? int.Parse(txtDescripcion.ToolTip) : 0;
            _formacion.Descripcion = txtDescripcion.Text;
            _formacion.FechaInicio = DateTime.Parse(txtFechaInicio.Text);
            _formacion.FechaFin = DateTime.Parse(txtFechaFin.Text);
            _formacion.Lugar = txtLugar.Text;
            //_formacion.Tutor = txtTutor.Text;
            //_formacion.Empresa = txtEmpresa.Text;
            _formacion.IdTutor = drpTutores.SelectedIndex > 0 ? int.Parse(drpTutores.SelectedValue) : (int?)null;
            _formacion.IdEmpresa = drpEmpresas.SelectedIndex > 0 ? int.Parse(drpEmpresas.SelectedValue) : (int?)null;
            _formacion.Duracion = txtDuracion.Text;
            _formacion.IdEstado = 1;
            _formacion.Usuario = _usuario.UserName;

            try
            {
                if (_formacion.Id == 0)
                {
                    if (MetodosFormacion.Insertar(_formacion, conZupla))
                    {
                        _formacion = MetodosFormacion.BuscarPorDescripcion(_formacion.Descripcion, conZupla);
                        List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);

                        foreach (ListItem _item in lstParticipantes.Items)
                        {
                            rrhhFormacionTrabajador _formacionTrabajador = new rrhhFormacionTrabajador
                            {
                                IdFormacion = _formacion.Id,
                                IdTrabajador = int.Parse(_item.Value),
                                Cargo = _trabajadores.First(tra => tra.id.ToString() == _item.Value).Cargo
                            };
                            MetodosFormacionTrabajador.Insertar(_formacionTrabajador, conZupla);
                        }

                        lblInfo.Text = "Registro ingresado con éxito.";
                        lblInfo.ForeColor = System.Drawing.Color.Green;
                    }
                }
                else
                {
                    if (MetodosFormacion.Actualizar(_formacion, conZupla))
                    {
                        MetodosFormacionTrabajador.BorrarPorIdFormacion(_formacion.Id, conZupla);
                        List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);

                        foreach (ListItem _item in lstParticipantes.Items)
                        {
                            rrhhFormacionTrabajador _formacionTrabajador = new rrhhFormacionTrabajador
                            {
                                IdFormacion = _formacion.Id,
                                IdTrabajador = int.Parse(_item.Value),
                                Cargo = _trabajadores.First(tra => tra.id.ToString() == _item.Value).Cargo
                            };
                            MetodosFormacionTrabajador.Insertar(_formacionTrabajador, conZupla);
                        }

                        lblInfo.Text = "Registro actualizado con éxito.";
                        lblInfo.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
            catch (Exception ex)
            {
                lblInfo.Text = ex.Message;
                lblInfo.ForeColor = System.Drawing.Color.Red;
            }
        }
    }

    private bool FormularioEsValido()
    {
        return txtDescripcion.Text != "";
    }

    protected void drpTrabajadores_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpTrabajadores.SelectedIndex > 0)
        {
            ListItem _item = new ListItem { Text = drpTrabajadores.SelectedItem.Text, Value = drpTrabajadores.SelectedValue };

            for (int _participante = 0; _participante < lstParticipantes.Items.Count; _participante++)
            {
                if (lstParticipantes.Items[_participante].Text.CompareTo(_item.Text) >= 0)
                {
                    lstParticipantes.Items.Insert(_participante, _item);
                    drpTrabajadores.Items.Remove(drpTrabajadores.SelectedItem);
                    return;
                }
            }

            lstParticipantes.Items.Add(_item);
            drpTrabajadores.Items.Remove(drpTrabajadores.SelectedItem);
        }
    }
}