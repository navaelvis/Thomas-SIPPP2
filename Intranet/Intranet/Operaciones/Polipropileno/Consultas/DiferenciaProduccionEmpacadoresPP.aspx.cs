using Datos;
using Datos.General;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Consultas_DiferenciaProduccionEmpacadoresPP : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Diferencia en registros de producción PP" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ConsultaPP.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else if (new string[] { "ZUPLA\\eapedraja", "ZUPLA\\ftorrealba" }.Contains(User.Identity.Name))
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

        DateTime hoy = DateTime.Now;
        if (!Page.IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;
        }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        DateTime _fechaInicio = new DateTime(Int32.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
        DateTime _fechaFin = _fechaInicio.AddDays(DateTime.DaysInMonth(_fechaInicio.Year, _fechaInicio.Month) - 1);
        List<proTurno> _turnos = MetodosTurno.ObtenerTodos(conZupla);
        List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);
        List<proProduccion> _producciones = MetodosProduccion.BuscarPorRangoFechaPlanta(_fechaInicio, _fechaFin, 4, conZupla);
        List<proProduccionEmpacador> _produccionesEmpacador = MetodosProduccionEmpacador.BuscarPorIdsProduccion(_producciones.Select(pro => pro.Id).ToList(), conZupla);

        DataTable dtProduccion = new DataTable();
        dtProduccion.Columns.AddRange(new DataColumn[] {
            new DataColumn("fecha"),
            new DataColumn("turno"),
            new DataColumn("maquina"),
            new DataColumn("produccion"),
            new DataColumn("empacadores"),
            new DataColumn("diferencia")
        });

        foreach (proProduccion _produccion in _producciones.OrderBy(pro => pro.IdMaquina).OrderBy(pro => pro.IdTurno).OrderBy(pro => pro.Fecha).ToList())
        {
            var _dif = _produccion.CajasBulto - _produccionesEmpacador.Where(pro => pro.IdProduccion == _produccion.Id).Sum(pro => pro.CajasProducidas);
            if (_dif > 1 || _dif < -1)
                dtProduccion.Rows.Add(_produccion.Fecha.ToString("dd-MM-yyyy"),
                                      _turnos.Where(tur => tur.Id == _produccion.IdTurno).Select(tur => tur.CodigoTurno).Single(),
                                      _maquinas.Where(maq => maq.Id == _produccion.IdMaquina).Select(maq => maq.Nombre).Single(),
                                      _produccion.CajasBulto,
                                      _produccionesEmpacador.Where(pro => pro.IdProduccion == _produccion.Id).Sum(pro => pro.CajasProducidas),
                                      _dif);
        }

        grvProduccion.DataSource = dtProduccion;
        grvProduccion.DataBind();
    }
}