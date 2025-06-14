using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Login : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Seguridad";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Identificación" });

        txtUserName.Focus();
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        if ((txtUserName.Text.ToLower() == "ruta03" && txtPass.Text == "tumireligion") ||
            (txtUserName.Text.ToLower() == "ruta04" && txtPass.Text == "PraTlo") ||
            (txtUserName.Text.ToLower() == "ruta05" && txtPass.Text == "fleDro") ||
            (txtUserName.Text.ToLower() == "ruta06" && txtPass.Text == "4TKope") ||
            (txtUserName.Text.ToLower() == "ruta07" && txtPass.Text == "SinfDA") ||
            (txtUserName.Text.ToLower() == "ruta09" && txtPass.Text == "larry14942") ||
            (txtUserName.Text.ToLower() == "ruta15" && txtPass.Text == "KLopar") ||
            (txtUserName.Text.ToLower() == "ruta16" && txtPass.Text == "3Akrep") ||
            (txtUserName.Text.ToLower() == "ruta17" && txtPass.Text == "Npequi") ||
            (txtUserName.Text.ToLower() == "supe02" && txtPass.Text == "Jmiken"))
        {
            FormsAuthentication.RedirectFromLoginPage(txtUserName.Text, true);
        }
        else
            lblInfo.Text = "Verifique sus credenciales y vuelva a intentar.";
    }
}