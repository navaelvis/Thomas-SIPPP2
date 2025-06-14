using Datos;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.Produccion;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Consultas_AuditoriaDeCargaDeDatos : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        //((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        //((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Crear acciones" });
        //if (User.Identity.IsAuthenticated)
        //{
        //    genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

        //    if (_usuario != null && _usuario.SgcAccion.Substring(0, 1) == "1")
        //    {
        //        ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
        //        ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
        //    }
        //    else
        //    {
        //        Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        //    }
        //}
        //else
        //{
        //    Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        //}

        DateTime hoy = DateTime.Now;
        if (!Page.IsPostBack)
        {
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;
        }

        DateTime _inicioMes = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
        DateTime _finMes = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month));
        DataTable dt = new DataTable();
        dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("fecha"),
            new DataColumn("produccion"),
            new DataColumn("pesoPromedio"),
            new DataColumn("produccionPorEmpacador"),
            new DataColumn("laminacion"),
            new DataColumn("ausencias")
        });

        List<proProduccion> _produccionParaElMes = MetodosProduccion.BuscarPorMesPlanta((Mes)_inicioMes.Month, _inicioMes.Year, 1, conZupla);
        List<proPesoProm> _pesoPromedio = MetodosPesoProm.BuscarPorIdsProduccion(_produccionParaElMes.Select(pro => pro.Id).ToList(), conZupla);
        List<proProduccionEmpacador> _produccionEmpacadorParaElMes = MetodosProduccionEmpacador.BuscarPorIdsProduccion(_produccionParaElMes.Select(pro => pro.Id).ToList(), conZupla);
        List<proProduccionBobinas> _laminacionWelex1 = MetodosProduccionBobinas.BuscarPorMesLaminadora(_inicioMes.Year, _inicioMes.Month, 3, conZupla);
        List<proProduccionBobinas> _laminacionWelex2 = MetodosProduccionBobinas.BuscarPorMesLaminadora(_inicioMes.Year, _inicioMes.Month, 4, conZupla);
        List<rrhhAusencia> _ausencias = MetodosAusencia.BuscarPorMesPlanta(_inicioMes.Month, _inicioMes.Year, 1, conZupla);

        for(int _dia = 1; _dia <= _finMes.Day; _dia++)
        {
            //if (new DateTime(_inicioMes.Year, _inicioMes.Month, _dia).DayOfWeek == DayOfWeek.Sunday ||
            //    new DateTime(_inicioMes.Year, _inicioMes.Month, _dia).DayOfWeek == DayOfWeek.Saturday)
            //    continue;

            dt.Rows.Add(
                new DateTime(_inicioMes.Year, _inicioMes.Month, _dia).ToShortDateString(),
                _produccionParaElMes.Any(pro => pro.Fecha == new DateTime(_inicioMes.Year, _inicioMes.Month, _dia)) ? true : false,
                !_produccionParaElMes.Any(pro => pro.Fecha == new DateTime(_inicioMes.Year, _inicioMes.Month, _dia)) ? false :
                (_pesoPromedio.Any(pes => pes.IdProduccion == _produccionParaElMes.Where(pro => pro.Fecha == new DateTime(_inicioMes.Year, _inicioMes.Month, _dia)).Select(pro => pro.Id).First()) ? true : false),
                !_produccionParaElMes.Any(pro => pro.Fecha == new DateTime(_inicioMes.Year, _inicioMes.Month, _dia)) ? false :
                (_produccionEmpacadorParaElMes.Any(proEmp => proEmp.IdProduccion == _produccionParaElMes.Where(pro => pro.Fecha == new DateTime(_inicioMes.Year, _inicioMes.Month, _dia)).Select(pro => pro.Id).First()) ? true : false),
                _laminacionWelex1.Any(lam => lam.Fecha == new DateTime(_inicioMes.Year, _inicioMes.Month, _dia)) ? true :
                (_laminacionWelex2.Any(lam => lam.Fecha == new DateTime(_inicioMes.Year, _inicioMes.Month, _dia)) ? true : false),
                _ausencias.Any(aus => aus.Fecha == new DateTime(_inicioMes.Year, _inicioMes.Month, _dia)) ? true : false
                );
        }
        grvCargaDeDatos.DataSource = dt;
        grvCargaDeDatos.DataBind();
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void grvCargaDeDatos_DataBound(object sender, EventArgs e)
    {
        int i = 0;
        foreach (GridViewRow _linea in grvCargaDeDatos.Rows)
        {
            if (DateTime.Parse(_linea.Cells[0].Text).DayOfWeek == DayOfWeek.Saturday ||
                DateTime.Parse(_linea.Cells[0].Text).DayOfWeek == DayOfWeek.Sunday)
            { }
            else
                _linea.BackColor = Color.FromName("#c8daee");
            //else
            //    _linea.BackColor = Color.FromName("#e4edf6");

            foreach (TableCell _celda in _linea.Cells)
            {

                int _indiceDeCelda = _linea.Cells.GetCellIndex(_celda);
                if (_indiceDeCelda == 0)
                    continue;

                if (_celda.Text == "True")
                    _celda.BackColor = Color.FromName("#c8daee");
                else
                    _celda.BackColor = Color.White;
                _celda.Text = "";
            }
            i++;
        }
    }
}