using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AccesoDenegado : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Seguridad";
        if (User.Identity.IsAuthenticated)
        {
            ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
        }
        else
        {
        }
    }
}