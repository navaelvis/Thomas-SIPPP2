using Datos;
using Datos.General;
using System;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class IntranetMaster : System.Web.UI.MasterPage
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Application["genConfiguracion"] == null)
            Application.Add("genConfiguracion", MetodosConfiguracion.ObtenerTodos(conZupla).FirstOrDefault());
        if (Session["genUsuario"] == null && Page.User.Identity.Name.Contains('\\'))
            Session.Add("genUsuario", MetodosUsuario.Buscar(Page.User.Identity.Name.Split('\\').ElementAt(1), conZupla));

        if (Page.User.Identity.IsAuthenticated)
        {
            if (Page.User.Identity.Name != "ZUPLA\\eapedraja" && Page.User.Identity.Name != "ZUPLA\\epedraja" && Page.User.Identity.Name != "ZUPLA\\scoy")
            {
                if (((Menu)mnuPrincipal.Controls[1]).Items[2].ChildItems[5].ChildItems.Count > 4)
                    ((Menu)mnuPrincipal.Controls[1]).Items[2].ChildItems[5].ChildItems.RemoveAt(4);
            }

            HttpCookie cookieUser = new HttpCookie("zuplero", Page.User.Identity.Name);
            Response.Cookies.Add(cookieUser);
        }
        else if (Environment.MachineName != "ELVISNAVA" && Environment.MachineName != "INSPIRON7786")
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        if (Request.Url.AbsolutePath.Contains("Operaciones"))
        {
            ((Menu)mnuPrincipal.Controls[1]).Items[2].Selectable = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[2].Selected = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[2].Selectable = false;
        }
        else if (Request.Url.AbsolutePath.Contains("Ventas"))
        {
            ((Menu)mnuPrincipal.Controls[1]).Items[4].Selectable = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[4].Selected = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[4].Selectable = false;
        }
        else if (Request.Url.AbsolutePath.Contains("Compras"))
        {
            ((Menu)mnuPrincipal.Controls[1]).Items[6].Selectable = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[6].Selected = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[6].Selectable = false;
        }
        else if (Request.Url.AbsolutePath.Contains("Inventario"))
        {
            ((Menu)mnuPrincipal.Controls[1]).Items[8].Selectable = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[8].Selected = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[8].Selectable = false;
        }
        //else if (Request.Url.AbsolutePath.Contains("Administracion"))
        //    ((Menu)mnuPrincipal.Controls[1]).Items[10].Selected = true;
        else if (Request.Url.AbsolutePath.Contains("RRHH"))
        {
            ((Menu)mnuPrincipal.Controls[1]).Items[12].Selectable = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[12].Selected = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[12].Selectable = false;
        }
        else if (Request.Url.AbsolutePath.Contains("SGC"))
        {
            ((Menu)mnuPrincipal.Controls[1]).Items[14].Selectable = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[14].Selected = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[14].Selectable = false;
        }
        else if (Request.Url.AbsolutePath.Contains("Mantenimiento"))
        {
            ((Menu)mnuPrincipal.Controls[1]).Items[16].Selectable = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[16].Selected = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[16].Selectable = false;
        }
        else if (Request.Url.AbsolutePath.Contains("Sistemas"))
        {
            ((Menu)mnuPrincipal.Controls[1]).Items[18].Selectable = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[18].Selected = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[18].Selectable = false;
        }
        else if (Request.Url.AbsolutePath.Contains("General"))
        {
            ((Menu)mnuPrincipal.Controls[1]).Items[20].Selectable = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[20].Selected = true;
            ((Menu)mnuPrincipal.Controls[1]).Items[20].Selectable = false;
        }
    }

    protected void mnuPrincipal_MenuItemClick(object sender, MenuEventArgs e)
    {
        if (e.Item.Value == "mnuSistemasForSolSrvTec")
        {
            Response.Redirect("https://" + Request.Url.Host + (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") + "/Intranet/Q/11. FORMULARIOS/SISTEMAS/FOR-SIS-002 SOL SERV TECNICO rev 0.docx");

            //Response.ContentType = "Application/msword";
            //string disHeader = "Attachment; Filename=FOR-SIS-002 SOL SERV TECNICO rev 0.docx";
            //Response.AppendHeader("Content-Disposition", disHeader);

            //System.IO.FileInfo fileToDownload = new System.IO.FileInfo("\\\\dc\\departamentos$\\Gestion_Calidad\\11. FORMULARIOS\\SISTEMAS\\FOR-SIS-002 SOL SERV TECNICO rev 0.docx");
            //Response.Flush();
            //Response.WriteFile(fileToDownload.FullName);
        }
        else if (e.Item.Value == "mnuSistemasForSolActUsr")
        {
            Response.Redirect("https://" + Request.Url.Host + (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") + "/Intranet/Q/11. FORMULARIOS/SISTEMAS/FOR-SIS-006 SOL ACTUA USUARIO CTA RED rev 0.docx");
        }


    }
}
