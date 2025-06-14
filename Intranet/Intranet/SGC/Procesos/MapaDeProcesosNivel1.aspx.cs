using Datos;
using Datos.General;
using Dominio.General;
using PdfViewer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class SGC_Procesos_MapaDeProcesosNivel1 : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SGC";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Sistema de Gestión de la calidad" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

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

        tcMapaProcedoNivel2.Controls.Add(new ShowPdf
        {
            FilePath = ("https://" +
                       Request.Url.Host +
                       (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") +
                       "/Intranet/Q/4. MAPAS DE PROCESOS/MAPA DE PROCESO NIVEL 2//" + "MP-CAL-002 Mapa de Procesos Nivel 2 Rev. 5.pdf").Replace(" ", "%20"),
            Width = new Unit(760),
            Height = new Unit(450)
        });

        if (!Page.IsPostBack)
        {

        }
    }
}