using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class SGC_DownloadFile : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string target = Request.QueryString["tar"];
        //Response.Redirect("https://" + Request.Url.Host + (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") + "/Intranet/Q/" + target.Replace("\\", "/"));

        //descarga el archivo
        if (target.Contains(".doc"))
            Response.ContentType = "application/msword";
        else if (target.Contains(".docx"))
            Response.ContentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
        else if (target.Contains(".xls"))
            Response.ContentType = "application/vnd.ms-excel";
        else if (target.Contains(".xlsx"))
            Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        else if (target.Contains(".pdf"))
            Response.ContentType = "application/pdf";

        string disHeader = "Attachment; Filename=" + target;
        Response.AppendHeader("Content-Disposition", disHeader);

        System.IO.FileInfo fileToDownload = new System.IO.FileInfo("\\\\dc\\departamentos$\\Gestion_Calidad\\" + target.Replace("/", "\\"));
        Response.Flush();
        Response.WriteFile(fileToDownload.FullName);
    }
}