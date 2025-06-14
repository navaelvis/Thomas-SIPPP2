using Datos;
using Datos.General;
using Dominio.General;
using PdfViewer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class SGC_SGC : System.Web.UI.Page
{
    private Conexion con = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SHA";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Sistema de Gestión de la calidad" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), con);

            if (_usuario != null && _usuario.SGC.Substring(0, 1) == "1")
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


        if (!Page.IsPostBack)
        {
            ////// llenado del treeView
            //DirectoryInfo[] dirSGC = new DirectoryInfo(@"\\dc\departamentos$\Gestion_Calidad\").GetDirectories();
            //llenarTreView(dirSGC, null);
            //trvSGC.CollapseAll();
        }
        else
        {
            
        }
    }

    protected void imaDocumentosRectores_Click(object sender, ImageMapEventArgs e)
    {
        //LinkButton btnDocumento = (LinkButton)sender;
        string _ruta = "";
        string _documento = "";
        switch (e.PostBackValue)
	    {
            case "Visión":
                _ruta = "0. DOCUMENTOS RECTORES\\0. VISIÓN\\";
                _documento = Directory.GetFiles("\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta).Where(fil => fil.Contains("VISION")).First();
                break;
            case "Misión":
                _ruta = "0. DOCUMENTOS RECTORES\\1. MISIÓN\\";
                _documento = Directory.GetFiles("\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta).Where(fil => fil.Contains("MISION")).First();
                break;
            case "Valores":
                _ruta = "0. DOCUMENTOS RECTORES\\2. VALORES ORGANIZACIONALES\\";
                _documento = Directory.GetFiles("\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta).Where(fil => fil.Contains("VALORES ORGANIZACIONALES") && !fil.Contains("Thumbs")).First();
                break;
            case "Política":
                _ruta = "1. POLITICA DE LA CALIDAD Y SEGURIDAD, HIGIENE Y AMBIENTE\\";
                break;
            case "Objetivos":
                _ruta = "2. OBJETIVOS DE LA CALIDAD Y DE SEGURIDAD Y SALUD LABORAL\\";
                break;
            case "Alineación":
                _ruta = "7. ALINEACION ORGANIZACIONAL\\";
                _documento = Directory.GetFiles("\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta).Where(fil => fil.Contains("ALINEACION ORGANIZACIONAL")).First();
                break;
            case "Estructura":
                _ruta = "0. DOCUMENTOS RECTORES\\3. ESTR ORGANIZATIVA\\";
                _documento = Directory.GetFiles("\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta).Where(fil => fil.Contains("ESTRUCTURA ORGANIZACIONAL")).First();
                break;
            //case "Manual":
            //    _ruta = "3. MANUAL DE LA CALIDAD\\";
            //    _documento = Directory.GetFiles("\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta).Where(fil => fil.Contains("MANUAL CALIDAD")).First();
            //    break;
            case "GuiaDeImplementacion":
                _ruta = "3. GUÍA DE IMPLEMENTACIÓN DEL SGC\\";
                _documento = Directory.GetFiles("\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta).Where(fil => fil.Contains("GUÍA")).First();
                break;
            case "Compromiso":
                _ruta = "6. COMPROMISO CON LA CALIDAD\\";
                _documento = Directory.GetFiles("\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta).Where(fil => fil.Contains("Carta de compromiso SGC")).First();
                break;
    	}

        try
        {
            #region POLITICA
            if (_ruta.Contains("POLITICA"))
            {
                AjaxControlToolkit.TabContainer _tabDocumentos = new AjaxControlToolkit.TabContainer();

                AjaxControlToolkit.TabPanel _tabPanel1 = new AjaxControlToolkit.TabPanel { HeaderText = "POLÍTICA ALCOHOL DROGAS ARMAS" };
                string _politicaAlcoholDrogasArmas = Directory.GetFiles("\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta).Where(fil => fil.Contains("POLÍTICA ALCOHOL DROGAS ARMAS")).First();
                StringBuilder sb1 = new StringBuilder();
                sb1.Append("<iframe src=\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta + _politicaAlcoholDrogasArmas);
                sb1.Append("width=81px; height=500px;");
                sb1.Append("<View PDF: <a href=\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta + _politicaAlcoholDrogasArmas + "</a></p>");
                sb1.Append("</iframe>");
                _tabPanel1.Controls.Add(new ShowPdf
                {
                    FilePath = ("https://" +
                                Request.Url.Host +
                                (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") +
                                "/Intranet/Q/" + _ruta + _politicaAlcoholDrogasArmas.Substring(_politicaAlcoholDrogasArmas.LastIndexOf("\\") + 1).Replace("\\", "/")).Replace(" ", "%20"),
                    Width = new Unit(1000),
                    Height = new Unit(600)
                });

                AjaxControlToolkit.TabPanel _tabPanel2 = new AjaxControlToolkit.TabPanel { HeaderText = "POLÍTICA DE LA CALIDAD" };
                string _politicaDeLaCalidad = Directory.GetFiles("\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta).Where(fil => fil.Contains("POLÍTICA DE LA CALIDAD")).First();
                StringBuilder sb2 = new StringBuilder();
                sb2.Append("<iframe src=\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta + _politicaDeLaCalidad);
                sb2.Append("width=81px; height=500px;");
                sb2.Append("<View PDF: <a href=\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta + _politicaDeLaCalidad + "</a></p>");
                sb2.Append("</iframe>");
                _tabPanel2.Controls.Add(new ShowPdf
                {
                    FilePath = ("https://" +
                                Request.Url.Host +
                                "/Intranet/Q/" + _ruta + _politicaDeLaCalidad.Substring(_politicaDeLaCalidad.LastIndexOf("\\") + 1).Replace("\\", "/")).Replace(" ", "%20"),
                    Width = new Unit(1000),
                    Height = new Unit(600)
                });

                AjaxControlToolkit.TabPanel _tabPanel3 = new AjaxControlToolkit.TabPanel { HeaderText = "POLÍTICA DE SSL" };
                string _politicaDeSSL = Directory.GetFiles("\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta).Where(fil => fil.Contains("POLÍTICA DE SSL")).First();
                StringBuilder sb3 = new StringBuilder();
                sb3.Append("<iframe src=\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta + _politicaDeSSL);
                sb3.Append("width=81px; height=500px;");
                sb3.Append("<View PDF: <a href=\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta + _politicaDeSSL + "</a></p>");
                sb3.Append("</iframe>");
                _tabPanel3.Controls.Add(new ShowPdf
                {
                    FilePath = ("https://" +
                                Request.Url.Host +
                                (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") +
                                "/Intranet/Q/" + _ruta + _politicaDeSSL.Substring(_politicaDeSSL.LastIndexOf("\\") + 1).Replace("\\", "/")).Replace(" ", "%20"),
                    Width = new Unit(1000),
                    Height = new Unit(600)
                });

                _tabDocumentos.Tabs.Add(_tabPanel1);
                _tabDocumentos.Tabs.Add(_tabPanel2);
                _tabDocumentos.Tabs.Add(_tabPanel3);
                tcDocumento.Controls.Add(_tabDocumentos);
            }
            #endregion
            #region OBJETIVOS
            else if (_ruta.Contains("OBJETIVOS"))
            {
                AjaxControlToolkit.TabContainer _tabDocumentos = new AjaxControlToolkit.TabContainer();

                AjaxControlToolkit.TabPanel _tabPanel1 = new AjaxControlToolkit.TabPanel { HeaderText = "OBJETIVOS CALIDAD" };
                string _objetivoCalidad = Directory.GetFiles("\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta).Where(fil => fil.Contains("OBJETIVOS CALIDAD")).First();
                StringBuilder sb1 = new StringBuilder();
                sb1.Append("<iframe src=\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta + _objetivoCalidad);
                sb1.Append("width=81px; height=500px;");
                sb1.Append("<View PDF: <a href=\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta + _objetivoCalidad + "</a></p>");
                sb1.Append("</iframe>");
                _tabPanel1.Controls.Add(new ShowPdf
                {
                    FilePath = ("https://" +
                                Request.Url.Host +
                                (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") +
                                "/Intranet/Q/" + _ruta + _objetivoCalidad.Substring(_objetivoCalidad.LastIndexOf("\\") + 1).Replace("\\", "/")).Replace(" ", "%20"),
                    Width = new Unit(1000),
                    Height = new Unit(600)
                });

                AjaxControlToolkit.TabPanel _tabPanel2 = new AjaxControlToolkit.TabPanel { HeaderText = "OBJETIVOS SSL" };
                string _objetivoSSL = Directory.GetFiles("\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta).Where(fil => fil.Contains("OBJETIVOS SSL")).First(); 
                StringBuilder sb2 = new StringBuilder();
                sb2.Append("<iframe src=\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta + _objetivoSSL);
                sb2.Append("width=81px; height=500px;");
                sb2.Append("<View PDF: <a href=\\\\dc\\departamentos$\\Gestion_Calidad\\" + _ruta + _objetivoSSL + "</a></p>");
                sb2.Append("</iframe>");
                _tabPanel2.Controls.Add(new ShowPdf
                {
                    FilePath = ("https://" +
                                Request.Url.Host +
                                (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") +
                                "/Intranet/Q/" + _ruta + _objetivoSSL.Substring(_objetivoSSL.LastIndexOf("\\") + 1).Replace("\\", "/")).Replace(" ", "%20"),
                    Width = new Unit(1000),
                    Height = new Unit(600)
                });

                _tabDocumentos.Tabs.Add(_tabPanel1);
                _tabDocumentos.Tabs.Add(_tabPanel2);
                tcDocumento.Controls.Add(_tabDocumentos);
            }
            #endregion
            else
            {
                StringBuilder sb = new StringBuilder();

                sb.Append("<iframe src="
                //sb.Append("<iframe src="
                          + _ruta + _documento);
                sb.Append("width=81px; height=500px;");
                sb.Append("<View PDF: <a href=" + _ruta + _documento + "</a></p>");
                //sb.Append("<View PDF: <a href=" + _ruta + _documento + "</a></p>");
                sb.Append("</iframe>");

                tcDocumento.Controls.Add(new ShowPdf
                {
                    FilePath = ("https://" +
                               Request.Url.Host +
                               (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") +
                               "/Intranet/Q/" + _ruta + _documento.Substring(_documento.LastIndexOf("\\") + 1).Replace("\\", "/")).Replace(" ", "%20"),
                    Width = new Unit(1000),
                    Height = new Unit(600)
                });
            }
            
            modDocumento.Show();
        }
        catch
        {


        }
    }
}