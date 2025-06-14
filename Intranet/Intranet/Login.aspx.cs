using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Utilidades;
using Transversal.Utilities;

public partial class Login : System.Web.UI.Page
{
    private JwtAuthenticationManager jwtAuthenticationManager = new JwtAuthenticationManager();
    protected void Page_Load(object sender, EventArgs e)
    {
        if(Request.Cookies.Count == 0)
            Response.Write("No Valido");
        else if(jwtAuthenticationManager.ValidateToken(Request.Cookies.Get("zuplano").Value) != null)
            Response.Write(jwtAuthenticationManager.ValidateToken(Request.Cookies.Get("zuplano").Value));

        if (!IsPostBack)
        {
            string token = jwtAuthenticationManager.Authenticate("enava", "L30p0ld0Pr351d3n73");
            if (token != null)
                Response.Cookies.Add(new HttpCookie("zuplano", token));
        }

        
    }
}