using Datos;
using Datos.Administracion;
using Datos.General;
using Dominio.Administracion;
using Dominio.General;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Administracion_Bancos : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable _dt = new DataTable();
    DataTable _dtCuentas = new DataTable();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Administración";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Bancos" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.AdmBanco.Substring(0, 1) == "1")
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
            new DataColumn("nombreDeBanco")
        });

        _dtCuentas.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("id"),
            new DataColumn("numeroDeCuenta"),
            new DataColumn("tipoDeCuenta")
        });

        if (!IsPostBack)
        {
            CargarBancos();
        }
    }

    private void CargarBancos()
    {
        foreach (admBanco _banco in MetodosBanco.ObtenerTodos(conZupla))
        {
            _dt.Rows.Add(_banco.Id, _banco.NombreDeBanco);
        }

        if (_dt.Rows.Count <= 0) _dt.Rows.Add("");

        grvBancos.DataSource = _dt;
        grvBancos.DataBind();

        _dtCuentas.Rows.Add("");
        grvCuentas.DataSource = _dtCuentas;
        grvCuentas.DataBind();
    }

    private void LimpiarControles()
    {
        txtNombreDeBanco.Text = "";
        txtNombreDeBanco.ToolTip = "";
        btnAgregarCuenta.Visible = true;
        lstCuentas.Items.Clear();
        //grvCuentas.DataSource = null;
        //grvCuentas.DataBind();
        lblInfo.Text = "";

        grvBancos.SelectedIndex = -1;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        LimpiarControles();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para Guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.AdmBanco.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        if (txtNombreDeBanco.Text != "")
        {
            admBanco _banco = new admBanco
            {
                NombreDeBanco = txtNombreDeBanco.Text,
                Usuario = User.Identity.Name.Split('\\').ElementAt(1)
            };

            try
            {
                if (txtNombreDeBanco.ToolTip != "")
                {
                    _banco.Id = int.Parse(txtNombreDeBanco.ToolTip);

                    MetodosBanco.Actualizar(_banco, conZupla);
                }
                else
                    _banco.Id = MetodosBanco.Insertar(_banco, conZupla);

                //foreach (ListItem _item in lstCuentas.Items)
                //{
                //    admCuenta _cuenta = new admCuenta
                //    {
                //        IdBanco = _idBanco,
                //        NumeroDeCuenta = _item.Text
                //    };

                //    if (_item.Value.Split('-').ElementAt(0) == "0")
                //        MetodosCuenta.Insertar(_cuenta, conZupla);
                //    else if (_item.Value.Split('-').ElementAt(1) == "1")
                //    {
                //        _cuenta.Id = int.Parse(_item.Value.Split('-').ElementAt(0));

                //        MetodosCuenta.Actualizar(_cuenta, conZupla);
                //    }
                //}

                foreach (GridViewRow _row in grvCuentas.Rows)
                {
                    if (((TextBox)_row.Cells[0].Controls[1]).Text == "")
                        continue;

                    admCuenta _cuenta = new admCuenta
                    {
                        IdBanco = _banco.Id,
                        NumeroDeCuenta = ((TextBox)_row.Cells[0].Controls[1]).Text,
                        TipoDeCuenta = ((TextBox)_row.Cells[1].Controls[1]).Text,
                        Id = ((TextBox)_row.Cells[0].Controls[1]).ToolTip != "" ? int.Parse(((TextBox)_row.Cells[0].Controls[1]).ToolTip) : 0,
                    };

                    if (_cuenta.Id == 0)
                        _cuenta.Id = MetodosCuenta.Insertar(_cuenta, conZupla);
                    else
                        MetodosCuenta.Actualizar(_cuenta, conZupla);
                }

                LimpiarControles();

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
                CargarBancos();
            }
        }
    }

    protected void btnId_Click(object sender, EventArgs e)
    {
        LimpiarControles();

        if (((LinkButton)sender).Text != "")
        {
            int _id = int.Parse(((LinkButton)sender).Text);

            admBanco _banco = MetodosBanco.Buscar(_id, conZupla);

            txtNombreDeBanco.Text = _banco.NombreDeBanco;
            txtNombreDeBanco.ToolTip = _banco.Id.ToString();
        }

        foreach (admCuenta _cuenta in MetodosCuenta.BuscarPorIdBanco(int.Parse(((LinkButton)sender).Text), conZupla))
        {
            _dtCuentas.Rows.Add(
                _cuenta.Id,
                _cuenta.NumeroDeCuenta,
                _cuenta.TipoDeCuenta
                );
        }

        _dtCuentas.Rows.Add("");
        grvCuentas.DataSource = _dtCuentas;
        grvCuentas.DataBind();

        foreach (GridViewRow _banco in grvBancos.Rows)
        {
            if (((LinkButton)_banco.Cells[0].Controls[1]).Text == ((LinkButton)sender).Text)
            {
                grvBancos.SelectedIndex = _banco.RowIndex;
                break;
            }
        }
    }

    protected void btnAgregarCuenta_Click(object sender, EventArgs e)
    {
        foreach (GridViewRow _row in grvCuentas.Rows)
            _dtCuentas.Rows.Add(((TextBox)_row.Cells[0].Controls[1]).ToolTip, ((TextBox)_row.Cells[0].Controls[1]).Text);

        _dtCuentas.Rows.Add("");
        grvCuentas.DataSource = _dtCuentas;
        grvCuentas.DataBind();

        //btnAgregarCuenta.Visible = false;
        //txtNumeroDeCuentaNuevo.Visible = true;
        //txtNumeroDeCuentaNuevo.Text = "";
        //txtNumeroDeCuentaNuevo.ToolTip = "";
    }

    protected void txtNumeroDeCuentaNuevo_TextChanged(object sender, EventArgs e)
    {
        if(lstCuentas.SelectedIndex >= 0)
        {
            foreach (ListItem _item in lstCuentas.Items)
            {
                if(_item.Value == txtNumeroDeCuentaNuevo.ToolTip)
                {
                    _item.Text = txtNumeroDeCuentaNuevo.Text;
                    _item.Value = txtNumeroDeCuentaNuevo.ToolTip.Substring(0, 1) + "-1";

                    break;
                }
            }
        }
        else
            lstCuentas.Items.Add(new ListItem { Text = txtNumeroDeCuentaNuevo.Text, Value = txtNumeroDeCuentaNuevo.ToolTip != "" ? txtNumeroDeCuentaNuevo.ToolTip.Substring(0,1) + "-1" : "0-0" });
        lstCuentas.SelectedIndex = -1;

        btnAgregarCuenta.Visible = true;
        txtNumeroDeCuentaNuevo.Visible = false;
        txtNumeroDeCuentaNuevo.Text = "";
        txtNumeroDeCuentaNuevo.ToolTip = "";
    }

    protected void lstCuentas_SelectedIndexChanged(object sender, EventArgs e)
    {
        btnAgregarCuenta.Visible = false;
        txtNumeroDeCuentaNuevo.Visible = true;
        txtNumeroDeCuentaNuevo.Text = lstCuentas.SelectedItem.Text;
        txtNumeroDeCuentaNuevo.ToolTip = lstCuentas.SelectedItem.Value;
    }
}