using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.General;
using Dominio.Produccion;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.App_GlobalResources;
using Transversal.Enums;

public partial class Operaciones_Polipropileno_Reportes_DesempeñoAnualEmpacadores : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte de desempeño anual de empacadoras de PP" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ReportesPP.Substring(0, 1) == "1")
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
        if (!IsPostBack)
        {

        }

        CargarDatos();
    }

    private void CargarDatos()
    {
        List<rrhhTrabajador> _empacadores = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.IdRol == 1 && tra.IdPlanta == 4).ToList();
        List<proEficaciaMensualEmpacador> _eficaciaEmpacadores = MetodosEficaciaMensualEmpacador.ObtenerTodos(conZupla);
            //.Where(efi => efi.Ano == DateTime.Now.Year - 1)
            //.ToList();
        List<proEficaciaMensualEmpacador> _eficaciaEmpacadoresAbrMar = _eficaciaEmpacadores.Where(efi => efi.Ano == DateTime.Now.Year - 1 && efi.Mes >= 4).ToList();
        _eficaciaEmpacadoresAbrMar.AddRange(_eficaciaEmpacadores.Where(efi => efi.Ano == DateTime.Now.Year && efi.Mes < 4).ToList());
        //List<proProduccion> _producciones = MetodosProduccion.BuscarPorAno(DateTime.Now.Year - 1, conZupla);
        //List<proMaquinaProducto> _maquinaProductos = MetodosMaquinaProducto.BuscarPorIdsMaquina(_producciones.Select(pro => pro.IdMaquina).ToList(), conZupla);
        //List<proCalendario> _calendario = MetodosCalendario.ObtenerTodos(conZupla).Where(cal => cal.Laborable == false && cal.Fecha.Year == DateTime.Now.Year - 1).ToList();
        
        bool _lineaSombreada = false;
        foreach (rrhhTrabajador _empacador in _empacadores)
        {
            var x1 = _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year && efi.Mes == 3).Select(efi => efi.Eficacia).SingleOrDefault();
            //BackColor = _lineaSombreada ? Color.LightGray : Color.Transparent
            TableRow tr = new TableRow {  };
            tr.Font.Size = new FontUnit(7.5);
            TableCell tc = new TableCell { Text = _empacador.Nombre, HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) };
            tr.Cells.AddRange(new TableCell[]
            {
                tc,
                new TableCell {
                    Text = _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 4).Select(efi => efi.Eficacia).SingleOrDefault() != null &&
                           _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 4).Select(efi => efi.Eficacia).SingleOrDefault() > 0 ?
                           string.Format("{0:p}", _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 4).Select(efi => efi.Eficacia).SingleOrDefault()) :
                           "",
                    HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell {
                    Text = _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 5).Select(efi => efi.Eficacia).SingleOrDefault() != null &&
                           _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 5).Select(efi => efi.Eficacia).SingleOrDefault() > 0 ?
                           string.Format("{0:p}", _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 5).Select(efi => efi.Eficacia).SingleOrDefault()) :
                           "",
                    HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell {
                    Text = _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 6).Select(efi => efi.Eficacia).SingleOrDefault() != null &&
                           _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 6).Select(efi => efi.Eficacia).SingleOrDefault() > 0 ?
                           string.Format("{0:p}", _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 6).Select(efi => efi.Eficacia).SingleOrDefault()) :
                           "",
                    HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell {
                    Text = _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 7).Select(efi => efi.Eficacia).SingleOrDefault() != null &&
                           _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 7).Select(efi => efi.Eficacia).SingleOrDefault() > 0 ?
                           string.Format("{0:p}", _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 7).Select(efi => efi.Eficacia).SingleOrDefault()) :
                           "",
                    HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell {
                    Text = _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 8).Select(efi => efi.Eficacia).SingleOrDefault() != null &&
                           _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 8).Select(efi => efi.Eficacia).SingleOrDefault() > 0 ?
                           string.Format("{0:p}", _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 8).Select(efi => efi.Eficacia).SingleOrDefault()) :
                           "",
                    HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell {
                    Text = _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 9).Select(efi => efi.Eficacia).SingleOrDefault() != null &&
                           _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 9).Select(efi => efi.Eficacia).SingleOrDefault() > 0 ?
                           string.Format("{0:p}", _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 9).Select(efi => efi.Eficacia).SingleOrDefault()) :
                           "",
                    HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell {
                    Text = _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 10).Select(efi => efi.Eficacia).SingleOrDefault() != null &&
                           _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 10).Select(efi => efi.Eficacia).SingleOrDefault() > 0 ?
                           string.Format("{0:p}", _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 10).Select(efi => efi.Eficacia).SingleOrDefault()) :
                           "",
                    HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell {
                    Text = _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 11).Select(efi => efi.Eficacia).SingleOrDefault() != null &&
                           _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 11).Select(efi => efi.Eficacia).SingleOrDefault() > 0 ?
                           string.Format("{0:p}", _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 11).Select(efi => efi.Eficacia).SingleOrDefault()) :
                           "",
                    HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell {
                    Text = _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 12).Select(efi => efi.Eficacia).SingleOrDefault() != null &&
                           _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 12).Select(efi => efi.Eficacia).SingleOrDefault() > 0 ?
                           string.Format("{0:p}", _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year - 1 && efi.Mes == 12).Select(efi => efi.Eficacia).SingleOrDefault()) :
                           "",
                    HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell {
                    Text = _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year && efi.Mes == 1).Select(efi => efi.Eficacia).SingleOrDefault() != null &&
                           _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year && efi.Mes == 1).Select(efi => efi.Eficacia).SingleOrDefault() > 0 ?
                           string.Format("{0:p}", _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year && efi.Mes == 1).Select(efi => efi.Eficacia).SingleOrDefault()) :
                           "",
                    HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell {
                    Text = _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year && efi.Mes == 2).Select(efi => efi.Eficacia).SingleOrDefault() != null &&
                           _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year && efi.Mes == 2).Select(efi => efi.Eficacia).SingleOrDefault() > 0 ?
                           string.Format("{0:p}", _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year && efi.Mes == 2).Select(efi => efi.Eficacia).SingleOrDefault()) :
                           "",
                    HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell {
                    Text = _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year && efi.Mes == 3).Select(efi => efi.Eficacia).SingleOrDefault() != null &&
                           _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year && efi.Mes == 3).Select(efi => efi.Eficacia).SingleOrDefault() > 0 ?
                           string.Format("{0:p}", _eficaciaEmpacadoresAbrMar.Where(efi => efi.IdTrabajador == _empacador.id && efi.Ano == DateTime.Now.Year && efi.Mes == 3).Select(efi => efi.Eficacia).SingleOrDefault()) :
                           "",
                    HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) },
                new TableCell {
                    HorizontalAlign = HorizontalAlign.Center, BorderWidth = new Unit(1) }
            });
            tblDesempenioAnualEmpacadores.Rows.Add(tr);

            _lineaSombreada = !_lineaSombreada;
        }

        TotalizarTabla();
        OrdenerTabla();

        tblDesempenioAnualEmpacadores.Rows[1].Font.Size = new FontUnit(9);
        tblDesempenioAnualEmpacadores.Rows[1].BackColor = Color.LightGray;
    }

    private void TotalizarTabla()
    {
        for (int _linea = 1; _linea < tblDesempenioAnualEmpacadores.Rows.Count; _linea++)
        {
            decimal _eficaciaAcumulada = 0;
            decimal _cantidadContada = 0;
            for (int _mes = 1; _mes < tblDesempenioAnualEmpacadores.Rows[_linea].Cells.Count - 1; _mes++)
            {
                decimal _eficaciaMes = tblDesempenioAnualEmpacadores.Rows[_linea].Cells[_mes].Text != "" ? decimal.Parse(tblDesempenioAnualEmpacadores.Rows[_linea].Cells[_mes].Text.Replace(" %", "")) : 0;
                _eficaciaAcumulada += _eficaciaMes;
                if (_eficaciaMes > 0)
                    _cantidadContada += 1;
            }

            tblDesempenioAnualEmpacadores.Rows[_linea].Cells[13].Text = _eficaciaAcumulada > 0 ? string.Format("{0:n2} %", _eficaciaAcumulada / _cantidadContada) : "";
        }
    }

    private void OrdenerTabla()
    {
        for (int _recorrido = tblDesempenioAnualEmpacadores.Rows.Count - 1; _recorrido > 0; _recorrido--)
        {
            int _lineaSeleccionadaParaMoverAlFinal = 0;
            decimal _menorValor = 0;
            for (int _linea = 1; _linea <= _recorrido; _linea++)
            {
                decimal _valorEvaluado = tblDesempenioAnualEmpacadores.Rows[_linea].Cells[13].Text == "" ? 0 : decimal.Parse(tblDesempenioAnualEmpacadores.Rows[_linea].Cells[13].Text.Replace(" %", ""));
                if (_valorEvaluado == 0)
                {
                    _lineaSeleccionadaParaMoverAlFinal = _linea;
                    break;
                }
                else if (_menorValor == 0 || _valorEvaluado < _menorValor)
                {
                    _menorValor = _valorEvaluado;
                    _lineaSeleccionadaParaMoverAlFinal = _linea;
                }
            }

            if (_lineaSeleccionadaParaMoverAlFinal > 0)
            {
                TableRow _aux = tblDesempenioAnualEmpacadores.Rows[_lineaSeleccionadaParaMoverAlFinal];
                tblDesempenioAnualEmpacadores.Rows.RemoveAt(_lineaSeleccionadaParaMoverAlFinal);
                tblDesempenioAnualEmpacadores.Rows.AddAt(_recorrido, _aux);
            }
        }
    }
}