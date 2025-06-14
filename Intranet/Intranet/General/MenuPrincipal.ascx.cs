using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class General_MenuPrincipal : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {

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