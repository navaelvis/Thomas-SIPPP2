using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RRHH_Test : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Session.Add("a", "a");
    }

    protected void btnTest_Click(object sender, EventArgs e)
    {
        var a = Session["a"];
    }
}