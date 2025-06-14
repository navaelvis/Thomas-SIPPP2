using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Configuracion_Configuracion : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Configuracion";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Configuraciones" });
        if (User.Identity.IsAuthenticated)
        {
            if (new string[] { "ZUPLA\\enava", "ZUPLA\\eaguirre", "ZUPLA\\tleal", "ZUPLA\\opirela", "ZUPLA\\scoy", "ZUPLA\\eapedraja" }.Contains(User.Identity.Name))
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
            DataTable dtTrabajadores = conZupla.ObtenerTrabajadores();
            foreach (DataRow _trabajador in dtTrabajadores.Rows)
            {
                //// supervisores PS
                if (_trabajador["idRol"].ToString() == "4")
                {
                    drpSupervisorT1PS.Items.Add(new ListItem(_trabajador["nombre"].ToString(), _trabajador["id"].ToString()));
                    drpSupervisorT2PS.Items.Add(new ListItem(_trabajador["nombre"].ToString(), _trabajador["id"].ToString()));
                    drpSupervisorT3PS.Items.Add(new ListItem(_trabajador["nombre"].ToString(), _trabajador["id"].ToString()));
                }

                //// supervisores PP
                if (_trabajador["idRol"].ToString() == "4" && _trabajador["idPlanta"].ToString() == "4")
                {
                    drpSupervisorT1PP.Items.Add(new ListItem(_trabajador["nombre"].ToString(), _trabajador["id"].ToString()));
                    drpSupervisorT2PP.Items.Add(new ListItem(_trabajador["nombre"].ToString(), _trabajador["id"].ToString()));
                    drpSupervisorT3PP.Items.Add(new ListItem(_trabajador["nombre"].ToString(), _trabajador["id"].ToString()));
                }
            }
            drpSupervisorT1PS.Items.Insert(0, new ListItem("Seleccione..."));
            drpSupervisorT2PS.Items.Insert(0, new ListItem("Seleccione..."));
            drpSupervisorT3PS.Items.Insert(0, new ListItem("Seleccione..."));
            drpSupervisorT1PP.Items.Insert(0, new ListItem("Seleccione..."));
            drpSupervisorT2PP.Items.Insert(0, new ListItem("Seleccione..."));
            drpSupervisorT3PP.Items.Insert(0, new ListItem("Seleccione..."));

            List<proTurno> _turnos = MetodosTurno.ObtenerTodos(conZupla);
            foreach (proTurno _turno in _turnos)
            {
                drpTurno1.Items.Add(new ListItem(_turno.CodigoTurno, _turno.Id.ToString()));
                drpTurno2.Items.Add(new ListItem(_turno.CodigoTurno, _turno.Id.ToString()));
                drpTurno3.Items.Add(new ListItem(_turno.CodigoTurno, _turno.Id.ToString()));
            }
            drpTurno1.Items.Insert(0, new ListItem("Seleccione..."));
            drpTurno2.Items.Insert(0, new ListItem("Seleccione..."));
            drpTurno3.Items.Insert(0, new ListItem("Seleccione..."));

            genConfiguracion _configuracion = MetodosConfiguracion.ObtenerTodos(conZupla).FirstOrDefault();
            if (_configuracion != null)
            {
                lblId.Text = _configuracion.Id.ToString();
                drpTurno1.SelectedIndex = _configuracion.IdTurno1 > 0 ? drpTurno1.Items.IndexOf(drpTurno1.Items.FindByValue(_configuracion.IdTurno1.ToString())) : 0;
                drpTurno2.SelectedIndex = _configuracion.IdTurno2 > 0 ? drpTurno1.Items.IndexOf(drpTurno2.Items.FindByValue(_configuracion.IdTurno2.ToString())) : 0;
                drpTurno3.SelectedIndex = _configuracion.IdTurno3 > 0 ? drpTurno1.Items.IndexOf(drpTurno3.Items.FindByValue(_configuracion.IdTurno3.ToString())) : 0;
                drpSupervisorT1PS.SelectedIndex = _configuracion.IdSupervisorTurno1PS > 0 ? drpSupervisorT1PS.Items.IndexOf(drpSupervisorT1PS.Items.FindByValue(_configuracion.IdSupervisorTurno1PS.ToString())) : 0;
                drpSupervisorT2PS.SelectedIndex = _configuracion.IdSupervisorTurno2PS > 0 ? drpSupervisorT2PS.Items.IndexOf(drpSupervisorT2PS.Items.FindByValue(_configuracion.IdSupervisorTurno2PS.ToString())) : 0;
                drpSupervisorT3PS.SelectedIndex = _configuracion.IdSupervisorTurno3PS > 0 ? drpSupervisorT3PS.Items.IndexOf(drpSupervisorT3PS.Items.FindByValue(_configuracion.IdSupervisorTurno3PS.ToString())) : 0;
                txtDiasParaEnvioDeAlertaDeCompra.Text = _configuracion.DiasParaEnvioDeAlertaDeCompra.ToString();
                txtCorreoParaEnvioDeAlertaDeCompra.Text = _configuracion.CorreoParaEnvioDeAlertaDeCompra.ToString();
            }
            else
                lblId.Text = "";

            CargarCalendario();
            CargarImpuestos();
        }

        lblInfo.Text = "";
    }

    private void CargarImpuestos()
    {
        grvImpuestos.DataSource = MetodosImpuesto.ObtenerTodos(conZupla);
        grvImpuestos.DataBind();
    }

    private void CargarCalendario()
    {
        List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Fecha.Year >= DateTime.Now.Year).OrderByDescending(cal => cal.Fecha).ToList();
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[] { new DataColumn("id"), new DataColumn("fecha"), new DataColumn("laborable") });
        foreach (proCalendario _cal in _calendario)
        {
            dt.Rows.Add(_cal.Id, _cal.Fecha.ToShortDateString(), _cal.Laborable);
        }
        grvCalendario.DataSource = dt;
        grvCalendario.DataBind();
    }

    protected void btnGuardarConfiguracion_Click(object sender, EventArgs e)
    {
        genConfiguracion _configuracion;
        if (lblId.Text != "")
        {
            _configuracion = MetodosConfiguracion.Buscar(Int16.Parse(lblId.Text), conZupla);
            _configuracion.IdTurno1 = drpTurno1.SelectedIndex > 0 ? Int16.Parse(drpTurno1.SelectedValue) : 0;
            _configuracion.IdTurno2 = drpTurno2.SelectedIndex > 0 ? Int16.Parse(drpTurno2.SelectedValue) : 0;
            _configuracion.IdTurno3 = drpTurno3.SelectedIndex > 0 ? Int16.Parse(drpTurno3.SelectedValue) : 0;
            _configuracion.IdSupervisorTurno1PS = drpSupervisorT1PS.SelectedIndex > 0 ? Int16.Parse(drpSupervisorT1PS.SelectedValue) : 0;
            _configuracion.IdSupervisorTurno2PS = drpSupervisorT2PS.SelectedIndex > 0 ? Int16.Parse(drpSupervisorT2PS.SelectedValue) : 0;
            _configuracion.IdSupervisorTurno3PS = drpSupervisorT3PS.SelectedIndex > 0 ? Int16.Parse(drpSupervisorT3PS.SelectedValue) : 0;
            _configuracion.DiasParaEnvioDeAlertaDeCompra = int.Parse(txtDiasParaEnvioDeAlertaDeCompra.Text);
            _configuracion.CorreoParaEnvioDeAlertaDeCompra = txtCorreoParaEnvioDeAlertaDeCompra.Text;

            if (MetodosConfiguracion.Actualizar(_configuracion, conZupla))
            {
                
            }

            //// actualiza o inserta el calendario
            foreach (GridViewRow _linea in grvCalendario.Rows)
            {
                if (((LinkButton)_linea.Cells[0].Controls[1]).Text != "")
                {
                    proCalendario _calendario = new proCalendario { Id = int.Parse(((LinkButton)_linea.Cells[0].Controls[1]).Text), Fecha = DateTime.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text), Laborable = ((CheckBox)_linea.Cells[2].Controls[1]).Checked };

                    MetodosCalendario.Actualizar(_calendario, conZupla);
                }
                else
                {
                    proCalendario _calendario = new proCalendario { Fecha = DateTime.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text), Laborable = ((CheckBox)_linea.Cells[2].Controls[1]).Checked };

                    MetodosCalendario.Insertar(_calendario, conZupla);
                }
            }

            /// actualiza o inserta los impuestos
            foreach (GridViewRow _impuesto in grvImpuestos.Rows)
            {
                if (_impuesto.Cells[0].Text == "&nbsp;")
                {
                    genImpuesto _imp = new genImpuesto
                    {
                        Valor = decimal.Parse(_impuesto.Cells[1].Text),
                        Vigencia = DateTime.Parse(_impuesto.Cells[2].Text),
                        Compras = ((CheckBox)_impuesto.Cells[3].Controls[1]).Checked,
                        Ventas = ((CheckBox)_impuesto.Cells[4].Controls[1]).Checked,
                        Usuario = User.Identity.Name.Split('\\').ElementAt(1)
                    };

                    MetodosImpuesto.Insertar(_imp, conZupla);
                }
            }

            lblInfo.Text = "Registro actualizado con éxito.";
            lblInfo.ForeColor = Color.Green;
        }
        else
        {
            _configuracion = new genConfiguracion
            {
                IdTurno1 = drpTurno1.SelectedIndex > 0 ? Int16.Parse(drpTurno1.SelectedValue) : 0,
                IdTurno2 = drpTurno2.SelectedIndex > 0 ? Int16.Parse(drpTurno2.SelectedValue) : 0,
                IdTurno3 = drpTurno3.SelectedIndex > 0 ? Int16.Parse(drpTurno3.SelectedValue) : 0,
                IdSupervisorTurno1PS = drpSupervisorT1PS.SelectedIndex > 0 ? Int16.Parse(drpSupervisorT1PS.SelectedValue) : 0,
                IdSupervisorTurno2PS = drpSupervisorT2PS.SelectedIndex > 0 ? Int16.Parse(drpSupervisorT2PS.SelectedValue) : 0,
                IdSupervisorTurno3PS = drpSupervisorT3PS.SelectedIndex > 0 ? Int16.Parse(drpSupervisorT3PS.SelectedValue) : 0
            };
            if (MetodosConfiguracion.Insertar(_configuracion, conZupla))
            {
                
            }

            //// inserta el calendario
            foreach (GridViewRow _linea in grvCalendario.Rows)
            {
                proCalendario _calendario = new proCalendario { Fecha = DateTime.Parse(((TextBox)_linea.Cells[1].Controls[1]).Text), Laborable = ((CheckBox)_linea.Cells[2].Controls[1]).Checked };

                MetodosCalendario.Insertar(_calendario, conZupla);
            }

            lblInfo.Text = "Registro ingresado con éxito.";
            lblInfo.ForeColor = Color.Green;
        }

        CargarCalendario();
    }

    protected void grvCalendario_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        MetodosCalendario.Borrar(int.Parse(e.CommandName), conZupla);
        CargarCalendario();
    }

    protected void btnAgregarFecha_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[] { new DataColumn("id"), new DataColumn("fecha"), new DataColumn("laborable") });

        foreach (GridViewRow _linea in grvCalendario.Rows)
        {
            dt.Rows.Add(((LinkButton)_linea.Cells[0].Controls[1]).Text, ((TextBox)_linea.Cells[1].Controls[1]).Text, ((CheckBox)_linea.Cells[2].Controls[1]).Checked);
        }

        dt.Rows.Add("", "", false);

        grvCalendario.DataSource = dt;
        grvCalendario.DataBind();
    }

    protected void btnConfirmarImpuesto_Click(object sender, EventArgs e)
    {
        DataTable dtImpuestos = new DataTable();
        dtImpuestos.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("vigencia"),
            new DataColumn("valor"),
            new DataColumn("compras"),
            new DataColumn("ventas")
        });

        foreach (GridViewRow _impuesto in grvImpuestos.Rows)
        {
            dtImpuestos.Rows.Add(
                _impuesto.Cells[0].Text != "&nbsp;" ? _impuesto.Cells[0].Text : null,
                _impuesto.Cells[1].Text,
                _impuesto.Cells[2].Text,
                ((CheckBox)_impuesto.Cells[3].Controls[1]).Checked,
                ((CheckBox)_impuesto.Cells[4].Controls[1]).Checked);
        }
        dtImpuestos.Rows.Add(null, txtValorImpuesto.Text, txtFecha.Text, chkCompras.Checked, chkVentas.Checked);

        grvImpuestos.DataSource = dtImpuestos;
        grvImpuestos.DataBind();

        txtValorImpuesto.Text = "";
        txtFecha.Text = "";
    }
}