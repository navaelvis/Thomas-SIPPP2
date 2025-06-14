using Datos;
using Datos.General;
using Datos.SGC;
using Dominio.General;
using Dominio.SGC;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class SGC_Definicion_UsuarioProceso : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Asociar usuarios a procesos del SGC" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.SgcUsuarioProceso.Substring(0, 1) == "1")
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
            List<genUsuario> _usuarios = MetodosUsuario.ObtenerTodos(conZupla);
            lstUsuarios.DataSource = _usuarios;
            lstUsuarios.DataTextField = "nombre";
            lstUsuarios.DataValueField = "userName";
            lstUsuarios.DataBind();

            EnlazarProcesos();
        }
        lblInfo.Text = "";
    }

    void EnlazarProcesos()
    {
        List<sgcProceso> _procesos = MetodosProceso.ObtenerTodos(conZupla);
        drpProcesos.DataSource = _procesos;
        drpProcesos.DataTextField = "codigoProceso";
        drpProcesos.DataValueField = "id";
        drpProcesos.DataBind();
        drpProcesos.Items.Insert(0, "Seleccione...");

        lstProcesos.Items.Clear();
    }

    protected void lstUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        EnlazarProcesos();
        List<sgcUsuarioProceso> _usuarioProcesos = MetodosUsuarioProceso.BuscarPorUserName(lstUsuarios.SelectedValue, conZupla);

        foreach (sgcUsuarioProceso _usuarioProceso in _usuarioProcesos)
        {
            for(int i = 1; i < drpProcesos.Items.Count; i++)
            {
                if (drpProcesos.Items[i].Value == _usuarioProceso.IdProceso.ToString())
                {
                    lstProcesos.Items.Add(new ListItem(drpProcesos.Items[i].Text, drpProcesos.Items[i].Value));
                    drpProcesos.Items.RemoveAt(i);
                }
            }
        }
    }

    protected void lstProcesos_SelectedIndexChanged(object sender, EventArgs e)
    {
        bool _itemInsertado = false;
        ListItem _item = lstProcesos.SelectedItem;
        lstProcesos.Items.Remove(_item);
        for (int i = 1; i < drpProcesos.Items.Count; i++)
        {
            var x = drpProcesos.Items[i].Text.CompareTo(_item.Text);
            if (x > 0)
            {
                drpProcesos.Items.Insert(i, new ListItem(_item.Text, _item.Value));
                _itemInsertado = true;
                break;
            }
        }

        if (!_itemInsertado)
            drpProcesos.Items.Add(_item);
        drpProcesos.SelectedIndex = 0;
        lstProcesos.SelectedIndex = -1;
    }

    protected void drpProcesos_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (drpProcesos.SelectedIndex == 0 || lstUsuarios.SelectedIndex < 0)
            return;

        bool _itemInsertado = false;
        ListItem _item = drpProcesos.SelectedItem;
        drpProcesos.Items.Remove(_item);
        drpProcesos.SelectedIndex = 0;
        for (int i = 0; i < lstProcesos.Items.Count; i++)
        {
            var x = lstProcesos.Items[i].Text.CompareTo(_item.Text);
            if (x > 0)
            {
                lstProcesos.Items.Insert(i, new ListItem(_item.Text, _item.Value));
                _itemInsertado = true;
                break;
            }
        }

        if (!_itemInsertado)
            lstProcesos.Items.Add(_item);
        lstProcesos.SelectedIndex = -1;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para eliminar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.SgcUsuarioProceso.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        MetodosUsuarioProceso.BorrarPorUserName(lstUsuarios.SelectedValue, conZupla);
        foreach (ListItem item in lstProcesos.Items)
        {
            sgcUsuarioProceso _usuarioProceso = new sgcUsuarioProceso
            {
                UserName = lstUsuarios.SelectedValue,
                IdProceso = int.Parse(item.Value)
            };

            if (MetodosUsuarioProceso.Insertar(_usuarioProceso, conZupla))
            {
                Session.Add("genUsuario", _usuario);

                lblInfo.Text = "Registro ingresado con éxito";
                lblInfo.ForeColor = Color.Green;
            }
        }

        
    }
}