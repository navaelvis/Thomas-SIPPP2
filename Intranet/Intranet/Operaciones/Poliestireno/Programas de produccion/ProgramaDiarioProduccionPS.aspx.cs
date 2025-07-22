using Aplicacion.Produccion;
using Datos;
using Datos.General;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Transversal.App_GlobalResources;
using Transversal.Enums;

public partial class Operaciones_Poliestireno_Programas_de_produccion_ProgramaDiarioProduccionPS : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    private DataTable dt = new DataTable();
    List<proMaquina> _maquinasEnPlanta;
    List<proCalendario> _calendario;

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Programa diario de producción de PS" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ProgramaPS.Substring(0, 1) == "1")
            {
                ((Label)this.Master.FindControl("lblUsuarioLogeado")).Text = User.Identity.Name;
                ((LinkButton)this.Master.FindControl("btnSesion")).Text = "Cerrar sesión";
            }
            else
            {
                Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
            }
        }
        else if (System.Environment.MachineName != "INSPIRON7786")
        {
            Response.Redirect("~\\Seguridad\\AccesoDenegado.aspx", true);
        }

        DateTime _hoy = DateTime.Now;
        dt.Columns.AddRange(new DataColumn[]
        {
            new DataColumn("idMaquina"),
            new DataColumn("maquina"),
            new DataColumn("idProductoLunes"),
            new DataColumn("cajasLunes"),
            new DataColumn("idProductoMartes"),
            new DataColumn("cajasMartes"),
            new DataColumn("idProductoMiercoles"),
            new DataColumn("cajasMiercoles"),
            new DataColumn("idProductoJueves"),
            new DataColumn("cajasJueves"),
            new DataColumn("idProductoViernes"),
            new DataColumn("cajasViernes"),
            new DataColumn("lunesEditable"),
            new DataColumn("martesEditable"),
            new DataColumn("miercolesEditable"),
            new DataColumn("juevesEditable"),
            new DataColumn("viernesEditable"),
            new DataColumn("idLunes"),
            new DataColumn("idMartes"),
            new DataColumn("idMiercoles"),
            new DataColumn("idJueves"),
            new DataColumn("idViernes")
        });

        _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 1).ToList();
        List<int> _idsMaquinasEnPlanta = _maquinasEnPlanta.Select(maq => maq.Id).ToList();
        List<proMaquinaProducto> _maquinaProductos = MetodosMaquinaProducto.ObtenerTodos(conZupla).Where(maq => _idsMaquinasEnPlanta.Contains(maq.IdMaquina)).ToList();
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).Where(pro => _maquinaProductos.Any(maq => maq.IdProducto == pro.Id)).ToList();
        

        if (!IsPostBack)
        {
            txtAno.Text = _hoy.Year.ToString();
            drpMes.SelectedIndex = _hoy.Month - 1;
        }

        DateTime _inicioDeMes = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
        DateTime _finDeMes = new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1));

        CrearPlantilla(_inicioDeMes, _finDeMes);

        if (!IsPostBack)
        {
            foreach (proMaquina _maquina in _maquinasEnPlanta.OrderBy(maq => maq.Nombre))
            {
                lstMaquinasSemana1.Items.Add(new ListItem(_maquina.Nombre, _maquina.Id.ToString()));
                lstMaquinasSemana2.Items.Add(new ListItem(_maquina.Nombre, _maquina.Id.ToString()));
                lstMaquinasSemana3.Items.Add(new ListItem(_maquina.Nombre, _maquina.Id.ToString()));
                lstMaquinasSemana4.Items.Add(new ListItem(_maquina.Nombre, _maquina.Id.ToString()));
                lstMaquinasSemana5.Items.Add(new ListItem(_maquina.Nombre, _maquina.Id.ToString()));
            }
            CargarProduccion(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1);
        }

        lblInfo.Text = "";
    }

    private void CrearPlantilla(DateTime _inicioDeMes, DateTime _finDeMes)
    {
        _calendario = MetodosCalendario.ObtenerTodosParaAno(int.Parse(txtAno.Text), conZupla);
        DateTime _inicioDeSemana1; DateTime _inicioDeSemana2; DateTime _inicioDeSemana3; DateTime _inicioDeSemana4; DateTime _inicioDeSemana5;
        if (_inicioDeMes.DayOfWeek == DayOfWeek.Saturday)
            _inicioDeSemana1 = _inicioDeMes.AddDays(2);
        else if (_inicioDeMes.DayOfWeek == DayOfWeek.Sunday)
            _inicioDeSemana1 = _inicioDeMes.AddDays(1);
        else
            _inicioDeSemana1 = _inicioDeMes;
        _inicioDeSemana2 = _inicioDeSemana1.AddDays(7 - (int)_inicioDeSemana1.DayOfWeek + 1);
        _inicioDeSemana3 = _inicioDeSemana2.AddDays(7);
        _inicioDeSemana4 = _inicioDeSemana3.AddDays(7);
        _inicioDeSemana5 = _inicioDeSemana4.AddDays(7);

        CrearTablaDeSemana(_inicioDeSemana1, grvSemana1);
        CrearTablaDeSemana(_inicioDeSemana2, grvSemana2);
        CrearTablaDeSemana(_inicioDeSemana3, grvSemana3);
        CrearTablaDeSemana(_inicioDeSemana4, grvSemana4);
        CrearTablaDeSemana(_inicioDeSemana5, grvSemana5);
    }

    private void CrearTablaDeSemana(DateTime pInicioDeSemana, GridView pGrvSemana)
    {
        if (!IsPostBack)
        {
            pGrvSemana.DataSource = dt;
            pGrvSemana.DataBind();
        }

        //int _diasEscritos = 0;
        //for (int _dia = (int)pInicioDeSemana.DayOfWeek; _dia < 6; _dia++)
        //{
        //    if (!_calendario.Any(cal => cal.Fecha == pInicioDeSemana.AddDays(_diasEscritos)) || _calendario.Any(cal => cal.Fecha == pInicioDeSemana.AddDays(_diasEscritos) && cal.Laborable))
        //    {
        //        ((Label)pGrvSemana.HeaderRow.Cells[_dia].Controls[1]).Text = pInicioDeSemana.AddDays(_diasEscritos).ToShortDateString();
        //        _diasEscritos++;
        //    }
        //}

        int _diasEscritos = 0;
        for (int _dia = 1; _dia < 6; _dia++)
        {
            ((Label)pGrvSemana.HeaderRow.Cells[_dia].Controls[1]).Text = "";
        }
        
        for (int _dia = (int)pInicioDeSemana.DayOfWeek; _dia < 6; _dia++)
        {
            if (pInicioDeSemana.AddDays(_diasEscritos).Month != new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1).Month)
                break;

            if (!_calendario.Any(cal => cal.Fecha == pInicioDeSemana.AddDays(_diasEscritos)) || _calendario.Any(cal => cal.Fecha == pInicioDeSemana.AddDays(_diasEscritos) && cal.Laborable))
                ((Label)pGrvSemana.HeaderRow.Cells[_dia].Controls[1]).Text = pInicioDeSemana.AddDays(_diasEscritos).ToShortDateString();
            _diasEscritos++;
        }
    }

    private void CargarProduccion(int pAno, int pMes)
    {
        List<proProgramaProduccionDiaria> _programa = MetodosProgramaProduccionDiaria.BuscarPorMesAnoPlanta(drpMes.SelectedIndex + 1, int.Parse(txtAno.Text), 1, conZupla);
        if(_programa.Count > 0)
            AlternarBotonesAprobadoGuardar(_programa[0].Aprobado);
        else
            AlternarBotonesAprobadoGuardar(false);

        CargarProduccionDeLaSemana(_programa, grvSemana1, lstMaquinasSemana1);
        CargarProduccionDeLaSemana(_programa, grvSemana2, lstMaquinasSemana2);
        CargarProduccionDeLaSemana(_programa, grvSemana3, lstMaquinasSemana3);
        CargarProduccionDeLaSemana(_programa, grvSemana4, lstMaquinasSemana4);
        CargarProduccionDeLaSemana(_programa, grvSemana5, lstMaquinasSemana5);

        CalcularTotalMes();
    }

    private void CargarProduccionDeLaSemana(List<proProgramaProduccionDiaria> pPrograma, GridView pGrvSemana, ListBox pLstMaquinasSemana)
    {
        List<proProductoEspecificacion> _especificacionesProductos = (List<proProductoEspecificacion>)Session["_especificacionesProductos"];
        DateTime _inicioSemana = new DateTime();
        DateTime _finSemana = new DateTime();

        string _fechaLunes = ((Label)pGrvSemana.HeaderRow.Cells[1].Controls[1]).Text;
        string _fechaMartes = ((Label)pGrvSemana.HeaderRow.Cells[2].Controls[1]).Text;
        string _fechaMiercoles = ((Label)pGrvSemana.HeaderRow.Cells[3].Controls[1]).Text;
        string _fechaJueves = ((Label)pGrvSemana.HeaderRow.Cells[4].Controls[1]).Text;
        string _fechaViernes = ((Label)pGrvSemana.HeaderRow.Cells[5].Controls[1]).Text;

        if (_fechaLunes != "")
            _inicioSemana = DateTime.Parse(_fechaLunes);
        else if (_fechaMartes != "")
            _inicioSemana = DateTime.Parse(_fechaMartes);
        else if (_fechaMiercoles != "")
            _inicioSemana = DateTime.Parse(_fechaMiercoles);
        else if (_fechaJueves != "")
            _inicioSemana = DateTime.Parse(_fechaJueves);
        else if (_fechaViernes != "")
            _inicioSemana = DateTime.Parse(_fechaViernes);

        if (_fechaViernes != "")
            _finSemana = DateTime.Parse(_fechaViernes);
        else if (_fechaJueves != "")
            _finSemana = DateTime.Parse(_fechaJueves);
        else if (_fechaMiercoles != "")
            _finSemana = DateTime.Parse(_fechaMiercoles);
        else if (_fechaMartes != "")
            _finSemana = DateTime.Parse(_fechaMartes);
        else if (_fechaLunes != "")
            _finSemana = DateTime.Parse(_fechaLunes);

        pPrograma = pPrograma.Where(pro => pro.Fecha >= _inicioSemana && pro.Fecha <= _finSemana).OrderBy(pro => pro.Fecha).ToList();

        foreach (var _programaPorMaquina in pPrograma.GroupBy(pro => pro.IdMaquina))
        {
            QuitarMaquinaDeLaLista(_programaPorMaquina.Key, pLstMaquinasSemana);

            dt.Rows.Add(
                /* idMaquina */           _programaPorMaquina.Key,
                /* nombreMaquina */       _maquinasEnPlanta.Where(maq => maq.Id == _programaPorMaquina.Key).First().Nombre,
                /* idProductoLunes */     _fechaLunes != "" && _programaPorMaquina.Any(pro => pro.Fecha == DateTime.Parse(_fechaLunes)) ? _programaPorMaquina.Where(pro => pro.Fecha == DateTime.Parse(_fechaLunes)).First().IdProducto.ToString() : null,
                /* cajasLunes */          _fechaLunes != "" && _programaPorMaquina.Any(pro => pro.Fecha == DateTime.Parse(_fechaLunes)) ? _programaPorMaquina.Where(pro => pro.Fecha == DateTime.Parse(_fechaLunes)).First().Cajas.ToString() : null,
                /* idProductoMartes */    _fechaMartes != "" && _programaPorMaquina.Any(pro => pro.Fecha == DateTime.Parse(_fechaMartes)) ? _programaPorMaquina.Where(pro => pro.Fecha == DateTime.Parse(_fechaMartes)).First().IdProducto.ToString() : null,
                /* cajasMartes */         _fechaMartes != "" && _programaPorMaquina.Any(pro => pro.Fecha == DateTime.Parse(_fechaMartes)) ? _programaPorMaquina.Where(pro => pro.Fecha == DateTime.Parse(_fechaMartes)).First().Cajas.ToString() : null,
                /* idProductoMiercoles */ _fechaMiercoles != "" && _programaPorMaquina.Any(pro => pro.Fecha == DateTime.Parse(_fechaMiercoles)) ? _programaPorMaquina.Where(pro => pro.Fecha == DateTime.Parse(_fechaMiercoles)).First().IdProducto.ToString() : null,
                /* cajasMiercoles */      _fechaMiercoles != "" && _programaPorMaquina.Any(pro => pro.Fecha == DateTime.Parse(_fechaMiercoles)) ? _programaPorMaquina.Where(pro => pro.Fecha == DateTime.Parse(_fechaMiercoles)).First().Cajas.ToString() : null,
                /* idProductoJueves */    _fechaJueves != "" && _programaPorMaquina.Any(pro => pro.Fecha == DateTime.Parse(_fechaJueves)) ? _programaPorMaquina.Where(pro => pro.Fecha == DateTime.Parse(_fechaJueves)).First().IdProducto.ToString() : null,
                /* cajasJueves */         _fechaJueves != "" && _programaPorMaquina.Any(pro => pro.Fecha == DateTime.Parse(_fechaJueves)) ? _programaPorMaquina.Where(pro => pro.Fecha == DateTime.Parse(_fechaJueves)).First().Cajas.ToString() : null,
                /* idProductoViernes */   _fechaViernes != "" && _programaPorMaquina.Any(pro => pro.Fecha == DateTime.Parse(_fechaViernes)) ? _programaPorMaquina.Where(pro => pro.Fecha == DateTime.Parse(_fechaViernes)).First().IdProducto.ToString() : null,
                /* cajasViernes */        _fechaViernes != "" && _programaPorMaquina.Any(pro => pro.Fecha == DateTime.Parse(_fechaViernes)) ? _programaPorMaquina.Where(pro => pro.Fecha == DateTime.Parse(_fechaViernes)).First().Cajas.ToString() : null,
                /* lunesEditable */       _fechaLunes == "" ? 0 : 1,
                /* martesEditable */      _fechaMartes == "" ? 0 : 1,
                /* miercolesEditable */   _fechaMiercoles == "" ? 0 : 1,
                /* juevesEditable */      _fechaJueves == "" ? 0 : 1,
                /* viernesEditable */     _fechaViernes == "" ? 0 : 1,
                /* idLunes */       _fechaLunes != "" && _programaPorMaquina.Any(pro => pro.Fecha == DateTime.Parse(_fechaLunes)) ? _programaPorMaquina.Where(pro => pro.Fecha == DateTime.Parse(_fechaLunes)).First().Id.ToString() : "0",
                /* idMartes */      _fechaMartes != "" && _programaPorMaquina.Any(pro => pro.Fecha == DateTime.Parse(_fechaMartes)) ? _programaPorMaquina.Where(pro => pro.Fecha == DateTime.Parse(_fechaMartes)).First().Id.ToString() : "0",
                /* idMiercoles */   _fechaMiercoles != "" && _programaPorMaquina.Any(pro => pro.Fecha == DateTime.Parse(_fechaMiercoles)) ? _programaPorMaquina.Where(pro => pro.Fecha == DateTime.Parse(_fechaMiercoles)).First().Id.ToString() : "0",
                /* idJueves */      _fechaJueves != "" && _programaPorMaquina.Any(pro => pro.Fecha == DateTime.Parse(_fechaJueves)) ? _programaPorMaquina.Where(pro => pro.Fecha == DateTime.Parse(_fechaJueves)).First().Id.ToString() : "0",
                /* idViernes */     _fechaViernes != "" && _programaPorMaquina.Any(pro => pro.Fecha == DateTime.Parse(_fechaViernes)) ? _programaPorMaquina.Where(pro => pro.Fecha == DateTime.Parse(_fechaViernes)).First().Id.ToString() : "0"
                );
        }
        pGrvSemana.DataSource = dt;
        pGrvSemana.DataBind();

        ((Label)pGrvSemana.HeaderRow.Cells[1].Controls[1]).Text = _fechaLunes;
        ((Label)pGrvSemana.HeaderRow.Cells[2].Controls[1]).Text = _fechaMartes;
        ((Label)pGrvSemana.HeaderRow.Cells[3].Controls[1]).Text = _fechaMiercoles;
        ((Label)pGrvSemana.HeaderRow.Cells[4].Controls[1]).Text = _fechaJueves;
        ((Label)pGrvSemana.HeaderRow.Cells[5].Controls[1]).Text = _fechaViernes;

        if (pGrvSemana.FooterRow != null)
            CalcularTotalesDelGridView(pGrvSemana);

        dt.Rows.Clear();
    }

    private void QuitarMaquinaDeLaLista(int pIdMaquina, ListBox pLstMaquinaSemana)
    {
        pLstMaquinaSemana.Items.Remove(pLstMaquinaSemana.Items.FindByValue(pIdMaquina.ToString()));
    }

    protected void lstMaquinasSemana1_SelectedIndexChanged(object sender, EventArgs e)
    {
        AgregarLineaParaMaquinaAlGridView(grvSemana1, MetodosMaquina.Buscar(int.Parse(lstMaquinasSemana1.SelectedValue), conZupla));
        QuitarMaquinaSeleccionadaDeLaLista(lstMaquinasSemana1);
    }

    protected void lstMaquinasSemana2_SelectedIndexChanged(object sender, EventArgs e)
    {
        AgregarLineaParaMaquinaAlGridView(grvSemana2, MetodosMaquina.Buscar(int.Parse(lstMaquinasSemana2.SelectedValue), conZupla));
        QuitarMaquinaSeleccionadaDeLaLista(lstMaquinasSemana2);
    }

    protected void lstMaquinasSemana3_SelectedIndexChanged(object sender, EventArgs e)
    {
        AgregarLineaParaMaquinaAlGridView(grvSemana3, MetodosMaquina.Buscar(int.Parse(lstMaquinasSemana3.SelectedValue), conZupla));
        QuitarMaquinaSeleccionadaDeLaLista(lstMaquinasSemana3);
    }

    protected void lstMaquinasSemana4_SelectedIndexChanged(object sender, EventArgs e)
    {
        AgregarLineaParaMaquinaAlGridView(grvSemana4, MetodosMaquina.Buscar(int.Parse(lstMaquinasSemana4.SelectedValue), conZupla));
        QuitarMaquinaSeleccionadaDeLaLista(lstMaquinasSemana4);
    }

    protected void lstMaquinasSemana5_SelectedIndexChanged(object sender, EventArgs e)
    {
        AgregarLineaParaMaquinaAlGridView(grvSemana5, MetodosMaquina.Buscar(int.Parse(lstMaquinasSemana5.SelectedValue), conZupla));
        QuitarMaquinaSeleccionadaDeLaLista(lstMaquinasSemana5);
    }

    private void AgregarMaquinaSeleccionadaALaLista(ListBox pLstMaquinasSemana, proMaquina pMaquina)
    {
        bool _maquinaAgregadaALaLista = false;
        foreach (ListItem _maquina in pLstMaquinasSemana.Items)
        {
            if (_maquina.Text.CompareTo(pMaquina.Nombre) > 0)
            {
                int _indice = pLstMaquinasSemana.Items.IndexOf(_maquina);
                pLstMaquinasSemana.Items.Insert(_indice, new ListItem(pMaquina.Nombre, pMaquina.Id.ToString()));
                _maquinaAgregadaALaLista = true;
                break;
            }
        }
        if (!_maquinaAgregadaALaLista)
            pLstMaquinasSemana.Items.Add(new ListItem(pMaquina.Nombre, pMaquina.Id.ToString()));

        pLstMaquinasSemana.SelectedIndex = -1;
    }

    private void QuitarMaquinaSeleccionadaDeLaLista(ListBox pLstMaquinasSemana)
    {
        pLstMaquinasSemana.Items.Remove(pLstMaquinasSemana.SelectedItem);
        pLstMaquinasSemana.SelectedIndex = -1;
    }

    private void AgregarLineaParaMaquinaAlGridView(GridView pGrvSemana, proMaquina pMaquina)
    {
        string _fechaLunes = ((Label)pGrvSemana.HeaderRow.Cells[1].Controls[1]).Text;
        string _fechaMartes = ((Label)pGrvSemana.HeaderRow.Cells[2].Controls[1]).Text;
        string _fechaMiercoles = ((Label)pGrvSemana.HeaderRow.Cells[3].Controls[1]).Text;
        string _fechaJueves = ((Label)pGrvSemana.HeaderRow.Cells[4].Controls[1]).Text;
        string _fechaViernes = ((Label)pGrvSemana.HeaderRow.Cells[5].Controls[1]).Text;

        foreach (GridViewRow _linea in pGrvSemana.Rows)
        {
            if (_linea.RowType == DataControlRowType.Header)
            {

            }
            if (_linea.RowType == DataControlRowType.DataRow)
                dt.Rows.Add(
                    ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip,
                    ((LinkButton)_linea.Cells[0].Controls[1]).Text,
                    ((DropDownList)_linea.Cells[1].Controls[1]).SelectedValue,
                    ((TextBox)_linea.Cells[1].Controls[2]).Text,
                    ((DropDownList)_linea.Cells[2].Controls[1]).SelectedValue,
                    ((TextBox)_linea.Cells[2].Controls[2]).Text,
                    ((DropDownList)_linea.Cells[3].Controls[1]).SelectedValue,
                    ((TextBox)_linea.Cells[3].Controls[2]).Text,
                    ((DropDownList)_linea.Cells[4].Controls[1]).SelectedValue,
                    ((TextBox)_linea.Cells[4].Controls[2]).Text,
                    ((DropDownList)_linea.Cells[5].Controls[1]).SelectedValue,
                    ((TextBox)_linea.Cells[5].Controls[2]).Text,
                    _fechaLunes == "" ? 0 : 1,
                    _fechaMartes == "" ? 0 : 1,
                    _fechaMiercoles == "" ? 0 : 1,
                    _fechaJueves == "" ? 0 : 1,
                    _fechaViernes == "" ? 0 : 1
                    );
        }
        dt.Rows.Add(pMaquina.Id, pMaquina.Nombre,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            null,
            _fechaLunes == "" ? 0 : 1,
            _fechaMartes == "" ? 0 : 1,
            _fechaMiercoles == "" ? 0 : 1,
            _fechaJueves == "" ? 0 : 1,
            _fechaViernes == "" ? 0 : 1
            );
        pGrvSemana.DataSource = dt;
        pGrvSemana.DataBind();

        ((Label)pGrvSemana.HeaderRow.Cells[1].Controls[1]).Text = _fechaLunes;
        ((Label)pGrvSemana.HeaderRow.Cells[2].Controls[1]).Text = _fechaMartes;
        ((Label)pGrvSemana.HeaderRow.Cells[3].Controls[1]).Text = _fechaMiercoles;
        ((Label)pGrvSemana.HeaderRow.Cells[4].Controls[1]).Text = _fechaJueves;
        ((Label)pGrvSemana.HeaderRow.Cells[5].Controls[1]).Text = _fechaViernes;

        CalcularTotalesDelGridView(pGrvSemana);
        CalcularTotalMes();
    }

    private void QuitarLineaParaMaquinaDelGridView(GridView pGrvSemana, proMaquina pMaquina)
    {
        string _fechaLunes = ((Label)pGrvSemana.HeaderRow.Cells[1].Controls[1]).Text;
        string _fechaMartes = ((Label)pGrvSemana.HeaderRow.Cells[2].Controls[1]).Text;
        string _fechaMiercoles = ((Label)pGrvSemana.HeaderRow.Cells[3].Controls[1]).Text;
        string _fechaJueves = ((Label)pGrvSemana.HeaderRow.Cells[4].Controls[1]).Text;
        string _fechaViernes = ((Label)pGrvSemana.HeaderRow.Cells[5].Controls[1]).Text;

        foreach (GridViewRow _linea in pGrvSemana.Rows)
        {
            if (_linea.RowType == DataControlRowType.DataRow && ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip != pMaquina.Id.ToString())
                dt.Rows.Add(
                    ((LinkButton)_linea.Cells[0].Controls[1]).ToolTip,
                    ((LinkButton)_linea.Cells[0].Controls[1]).Text,
                    ((DropDownList)_linea.Cells[1].Controls[1]).SelectedValue,
                    ((TextBox)_linea.Cells[1].Controls[2]).Text,
                    ((DropDownList)_linea.Cells[2].Controls[1]).SelectedValue,
                    ((TextBox)_linea.Cells[2].Controls[2]).Text,
                    ((DropDownList)_linea.Cells[3].Controls[1]).SelectedValue,
                    ((TextBox)_linea.Cells[3].Controls[2]).Text,
                    ((DropDownList)_linea.Cells[4].Controls[1]).SelectedValue,
                    ((TextBox)_linea.Cells[4].Controls[2]).Text,
                    ((DropDownList)_linea.Cells[5].Controls[1]).SelectedValue,
                    ((TextBox)_linea.Cells[5].Controls[2]).Text
                    );
        }
        pGrvSemana.DataSource = dt;
        pGrvSemana.DataBind();

        ((Label)pGrvSemana.HeaderRow.Cells[1].Controls[1]).Text = _fechaLunes;
        ((Label)pGrvSemana.HeaderRow.Cells[2].Controls[1]).Text = _fechaMartes;
        ((Label)pGrvSemana.HeaderRow.Cells[3].Controls[1]).Text = _fechaMiercoles;
        ((Label)pGrvSemana.HeaderRow.Cells[4].Controls[1]).Text = _fechaJueves;
        ((Label)pGrvSemana.HeaderRow.Cells[5].Controls[1]).Text = _fechaViernes;

        CalcularTotalesDelGridView(pGrvSemana);
        CalcularTotalMes();
    }

    protected void grvSemana_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string _idMaquina = ((LinkButton)e.Row.Cells[0].Controls[1]).ToolTip;
            List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
            List<proMaquinaProductoPrograma> _maquinaProductos = MetodosMaquinaProductoPrograma.BuscarPorIdMaquina(int.Parse(_idMaquina), conZupla);
            foreach (proProducto _producto in _productos.Where(pro => _maquinaProductos.Select(maqPro => maqPro.IdProducto).Distinct().Contains(pro.Id)))
            {
                ((DropDownList)e.Row.Cells[1].Controls[1]).Items.Add(new ListItem(_producto.CodigoProducto, _producto.Id.ToString()));
                ((DropDownList)e.Row.Cells[2].Controls[1]).Items.Add(new ListItem(_producto.CodigoProducto, _producto.Id.ToString()));
                ((DropDownList)e.Row.Cells[3].Controls[1]).Items.Add(new ListItem(_producto.CodigoProducto, _producto.Id.ToString()));
                ((DropDownList)e.Row.Cells[4].Controls[1]).Items.Add(new ListItem(_producto.CodigoProducto, _producto.Id.ToString()));
                ((DropDownList)e.Row.Cells[5].Controls[1]).Items.Add(new ListItem(_producto.CodigoProducto, _producto.Id.ToString()));
            }
            ((DropDownList)e.Row.Cells[1].Controls[1]).Items.Insert(0, "Seleccione...");
            ((DropDownList)e.Row.Cells[1].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[1].Controls[1]).Items.IndexOf(((DropDownList)e.Row.Cells[1].Controls[1]).Items.FindByValue(((Label)e.Row.Cells[1].Controls[4]).Text));

            ((DropDownList)e.Row.Cells[2].Controls[1]).Items.Insert(0, "Seleccione...");
            ((DropDownList)e.Row.Cells[2].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[2].Controls[1]).Items.IndexOf(((DropDownList)e.Row.Cells[2].Controls[1]).Items.FindByValue(((Label)e.Row.Cells[2].Controls[4]).Text));

            ((DropDownList)e.Row.Cells[3].Controls[1]).Items.Insert(0, "Seleccione...");
            ((DropDownList)e.Row.Cells[3].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[3].Controls[1]).Items.IndexOf(((DropDownList)e.Row.Cells[3].Controls[1]).Items.FindByValue(((Label)e.Row.Cells[3].Controls[4]).Text));

            ((DropDownList)e.Row.Cells[4].Controls[1]).Items.Insert(0, "Seleccione...");
            ((DropDownList)e.Row.Cells[4].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[4].Controls[1]).Items.IndexOf(((DropDownList)e.Row.Cells[4].Controls[1]).Items.FindByValue(((Label)e.Row.Cells[4].Controls[4]).Text));

            ((DropDownList)e.Row.Cells[5].Controls[1]).Items.Insert(0, "Seleccione...");
            ((DropDownList)e.Row.Cells[5].Controls[1]).SelectedIndex = ((DropDownList)e.Row.Cells[5].Controls[1]).Items.IndexOf(((DropDownList)e.Row.Cells[5].Controls[1]).Items.FindByValue(((Label)e.Row.Cells[5].Controls[4]).Text));
        }
    }

    protected void btnGuardarPrograma_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ProgramaPS.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        //// borra lo programado y vuelve a guardar los datos
        //MetodosProgramaProduccionDiaria.BorrarPorMesPlanta(drpMes.SelectedIndex + 1, int.Parse(txtAno.Text), 1, conZupla);

        ProcesarTabla(grvSemana1);
        ProcesarTabla(grvSemana2);
        ProcesarTabla(grvSemana3);
        ProcesarTabla(grvSemana4);
        ProcesarTabla(grvSemana5);
    }

    private void ProcesarTabla(GridView pGrvSemana)
    {
        foreach (GridViewRow _linea in pGrvSemana.Rows)
        {
            for (int j = 1; j < 6; j++)
            {
                if (((DropDownList)_linea.Cells[j].Controls[1]).SelectedIndex > 0 && ((TextBox)_linea.Cells[j].Controls[2]).Text != "")
                {
                    proProgramaProduccionDiaria _programa = new proProgramaProduccionDiaria
                    {
                        Id = ((TextBox)_linea.Cells[j].Controls[2]).ToolTip != "" ? int.Parse(((TextBox)_linea.Cells[j].Controls[2]).ToolTip) : 0,
                        IdPlanta = 1,
                        IdMaquina = int.Parse(((LinkButton)_linea.Cells[0].Controls[1]).ToolTip),
                        IdProducto = int.Parse(((DropDownList)_linea.Cells[j].Controls[1]).SelectedValue),
                        Fecha = DateTime.Parse(((Label)pGrvSemana.HeaderRow.Cells[j].Controls[1]).Text),
                        Cajas = int.Parse(((TextBox)_linea.Cells[j].Controls[2]).Text.Replace(".", "")),
                        Usuario = "enava"// User.Identity.Name.Split('\\').ElementAt(1)
                    };

                    if (_programa.Id == 0)
                    {
                        var _programaTemp = MetodosProgramaProduccionDiaria.BuscarPorMesAnoPlanta(_programa.Fecha.Month, _programa.Fecha.Year, _programa.IdPlanta)
                                                                           .Where(p => p.Fecha == _programa.Fecha &&
                                                                                       p.IdMaquina == _programa.IdMaquina &&
                                                                                       p.IdProducto == _programa.IdProducto)
                                                                           .FirstOrDefault();

                        if (_programaTemp != null)
                            MetodosProgramaProduccionDiaria.Borrar(_programaTemp.Id, conZupla);

                        if (MetodosProgramaProduccionDiaria.Insertar(_programa, conZupla))
                        {
                            lblInfo.Text = "Registro ingresado con éxito.";
                            lblInfo.ForeColor = System.Drawing.Color.Green;
                        }
                    }
                    else
                    {
                        if (MetodosProgramaProduccionDiaria.Actualizar(_programa, conZupla))
                        {
                            lblInfo.Text = "Registro actualizado con éxito.";
                            lblInfo.ForeColor = System.Drawing.Color.Green;
                        }
                    }
                }
            }
        }
    }

    protected void btnMaquinaSemana1_Click(object sender, EventArgs e)
    {
        proMaquina _maquina = MetodosMaquina.Buscar(int.Parse(((LinkButton)sender).ToolTip), conZupla);
        QuitarLineaParaMaquinaDelGridView(grvSemana1, _maquina);
        AgregarMaquinaSeleccionadaALaLista(lstMaquinasSemana1, _maquina);
    }

    protected void btnMaquinaSemana2_Click(object sender, EventArgs e)
    {
        proMaquina _maquina = MetodosMaquina.Buscar(int.Parse(((LinkButton)sender).ToolTip), conZupla);
        QuitarLineaParaMaquinaDelGridView(grvSemana2, _maquina);
        AgregarMaquinaSeleccionadaALaLista(lstMaquinasSemana2, _maquina);
    }

    protected void btnMaquinaSemana3_Click(object sender, EventArgs e)
    {
        proMaquina _maquina = MetodosMaquina.Buscar(int.Parse(((LinkButton)sender).ToolTip), conZupla);
        QuitarLineaParaMaquinaDelGridView(grvSemana3, _maquina);
        AgregarMaquinaSeleccionadaALaLista(lstMaquinasSemana3, _maquina);
    }

    protected void btnMaquinaSemana4_Click(object sender, EventArgs e)
    {
        proMaquina _maquina = MetodosMaquina.Buscar(int.Parse(((LinkButton)sender).ToolTip), conZupla);
        QuitarLineaParaMaquinaDelGridView(grvSemana4, _maquina);
        AgregarMaquinaSeleccionadaALaLista(lstMaquinasSemana4, _maquina);
    }

    protected void btnMaquinaSemana5_Click(object sender, EventArgs e)
    {
        proMaquina _maquina = MetodosMaquina.Buscar(int.Parse(((LinkButton)sender).ToolTip), conZupla);
        QuitarLineaParaMaquinaDelGridView(grvSemana5, _maquina);
        AgregarMaquinaSeleccionadaALaLista(lstMaquinasSemana5, _maquina);
    }

    protected void drpProductos_SelectedIndexChanged(object sender, EventArgs e)
    {
        TableRow tr = (TableRow)((TableCell)((DropDownList)sender).Parent).Parent;
        int _indiceDeCelda = tr.Cells.GetCellIndex((TableCell)((DropDownList)sender).Parent);
        string _idMaquina = ((LinkButton)tr.Cells[0].Controls[1]).ToolTip;
        bool _calcularT1 = false; bool _calcularT2 = false; bool _calcularT3 = false;
        foreach (Control _ctrl in tr.Parent.Parent.Parent.Controls)
        {
            if (_ctrl is CheckBox)
            {
                if (_ctrl.ID.Contains("Turno1"))
                    _calcularT1 = ((CheckBox)_ctrl).Checked;
                else if (_ctrl.ID.Contains("Turno2"))
                    _calcularT2 = ((CheckBox)_ctrl).Checked;
                else if (_ctrl.ID.Contains("Turno3"))
                    _calcularT3 = ((CheckBox)_ctrl).Checked;
            }
        }

        proMaquinaProductoPrograma _maquinaProductoPrograma = ((DropDownList)sender).SelectedValue != "Seleccione..." ?
            MetodosMaquinaProductoPrograma.BuscarPorIdMaquina(int.Parse(_idMaquina), conZupla)
            .Where(maqPro => maqPro.IdProducto.ToString() == ((DropDownList)sender).SelectedValue).Single() : new proMaquinaProductoPrograma();

        ((TextBox)tr.Cells[_indiceDeCelda].Controls[2]).Text = string.Format("{0:n0}",
            (_calcularT1 ? _maquinaProductoPrograma.CapacidadT1 : 0) +
            (_calcularT2 ? _maquinaProductoPrograma.CapacidadT2 : 0) +
            (_calcularT3 ? _maquinaProductoPrograma.CapacidadT3 : 0));

        CalcularTotalesDelGridView((GridView)tr.Parent.Parent);
        CalcularTotalMes();
    }

    private void CalcularTotalesDelGridView(GridView pGrvSemana)
    {
        List<proProductoEspecificacion> _especificacionesProductos = MetodosProductoEspecificacion.ObtenerTodos(conZupla)
            .OrderByDescending(esp => esp.FechaVigencia).ToList();
        
        long[] _totalDia = new long[6];
        long _totalSemana = 0;

        decimal _totalKgSemana = 0;
        foreach (GridViewRow _linea in pGrvSemana.Rows)
        {
            long _totalMaquina = 0;
            decimal _totalKgMaquina = 0;
            if (_linea.RowType == DataControlRowType.DataRow)
            {
                for (int _dia = 1; _dia <= 5; _dia++)
                {
                    long _cajas = 0;
                    if (((TextBox)_linea.Cells[_dia].Controls[2]).Text != "" && long.TryParse(((TextBox)_linea.Cells[_dia].Controls[2]).Text.Replace(".", ""), out _cajas))
                    {
                        _totalMaquina += _cajas;
                        _totalDia[_dia] += _cajas;
                        _totalSemana += _cajas;

                        _totalKgMaquina += (decimal)_cajas *
                            (((DropDownList)_linea.Cells[_dia].Controls[1]).SelectedValue != "Seleccione..." ?
                            (decimal)_especificacionesProductos.Where(esp => esp.IdProducto == int.Parse(((DropDownList)_linea.Cells[_dia].Controls[1]).SelectedValue)).Select(esp => esp.KgCaja.Value).First() :
                            0);
                        _totalKgSemana += (decimal)_cajas *
                            (((DropDownList)_linea.Cells[_dia].Controls[1]).SelectedValue != "Seleccione..." ?
                            (decimal)_especificacionesProductos.Where(esp => esp.IdProducto == int.Parse(((DropDownList)_linea.Cells[_dia].Controls[1]).SelectedValue)).Select(esp => esp.KgCaja.Value).First() :
                            0);
                    }
                    ((Label)pGrvSemana.FooterRow.Cells[_dia].Controls[1]).Text = _totalDia[_dia] > 0 ? string.Format("{0:n0}", _totalDia[_dia]) : "";
                }
            }
            ((Label)_linea.Cells[7].Controls[1]).Text = _totalMaquina > 0 ? string.Format("{0:n0}", _totalMaquina) : "";
            ((Label)_linea.Cells[8].Controls[1]).Text = _totalKgMaquina > 0 ? string.Format("{0:n2}", _totalKgMaquina) : "";
        }
        ((Label)pGrvSemana.FooterRow.Cells[7].Controls[1]).Text = _totalSemana > 0 ? string.Format("{0:n0}", _totalSemana) : "";
        ((Label)pGrvSemana.FooterRow.Cells[8].Controls[1]).Text = _totalKgSemana > 0 ? string.Format("{0:n2}", _totalKgSemana) : "";
    }

    private void CalcularTotalMes()
    {
        decimal _totalCajasSemana1 = grvSemana1.FooterRow != null && ((Label)grvSemana1.FooterRow.Cells[7].Controls[1]).Text != "" ?
            decimal.Parse(((Label)grvSemana1.FooterRow.Cells[7].Controls[1]).Text) :
            0;
        decimal _totalCajasSemana2 = grvSemana2.FooterRow != null && ((Label)grvSemana2.FooterRow.Cells[7].Controls[1]).Text != "" ?
            decimal.Parse(((Label)grvSemana2.FooterRow.Cells[7].Controls[1]).Text) :
            0;
        decimal _totalCajasSemana3 = grvSemana3.FooterRow != null && ((Label)grvSemana3.FooterRow.Cells[7].Controls[1]).Text != "" ?
            decimal.Parse(((Label)grvSemana3.FooterRow.Cells[7].Controls[1]).Text) :
            0;
        decimal _totalCajasSemana4 = grvSemana4.FooterRow != null && ((Label)grvSemana4.FooterRow.Cells[7].Controls[1]).Text != "" ?
            decimal.Parse(((Label)grvSemana4.FooterRow.Cells[7].Controls[1]).Text) :
            0;
        decimal _totalCajasSemana5 = grvSemana5.FooterRow != null && ((Label)grvSemana5.FooterRow.Cells[7].Controls[1]).Text != "" ?
            decimal.Parse(((Label)grvSemana5.FooterRow.Cells[7].Controls[1]).Text) :
            0;

        decimal _totalKgSemana1 = grvSemana1.FooterRow != null && ((Label)grvSemana1.FooterRow.Cells[8].Controls[1]).Text != "" ?
            decimal.Parse(((Label)grvSemana1.FooterRow.Cells[8].Controls[1]).Text) :
            0;
        decimal _totalKgSemana2 = grvSemana2.FooterRow != null && ((Label)grvSemana2.FooterRow.Cells[8].Controls[1]).Text != "" ?
            decimal.Parse(((Label)grvSemana2.FooterRow.Cells[8].Controls[1]).Text) :
            0;
        decimal _totalKgSemana3 = grvSemana3.FooterRow != null && ((Label)grvSemana3.FooterRow.Cells[8].Controls[1]).Text != "" ?
            decimal.Parse(((Label)grvSemana3.FooterRow.Cells[8].Controls[1]).Text) :
            0;
        decimal _totalKgSemana4 = grvSemana4.FooterRow != null && ((Label)grvSemana4.FooterRow.Cells[8].Controls[1]).Text != "" ?
            decimal.Parse(((Label)grvSemana4.FooterRow.Cells[8].Controls[1]).Text) :
            0;
        decimal _totalKgSemana5 = grvSemana5.FooterRow != null && ((Label)grvSemana5.FooterRow.Cells[8].Controls[1]).Text != "" ?
            decimal.Parse(((Label)grvSemana5.FooterRow.Cells[8].Controls[1]).Text) :
            0;

        lblTotalCajasMes.Text = _totalCajasSemana1 + _totalCajasSemana2 + _totalCajasSemana3 + _totalCajasSemana4 + _totalCajasSemana5 > 0 ?
            string.Format("{0:n0}", _totalCajasSemana1 + _totalCajasSemana2 + _totalCajasSemana3 + _totalCajasSemana4 + _totalCajasSemana5) :
            "";
        lblTotalKgMes.Text = _totalKgSemana1 + _totalKgSemana2 + _totalKgSemana3 + _totalKgSemana4 + _totalKgSemana5 > 0 ?
            string.Format("{0:n2}", _totalKgSemana1 + _totalKgSemana2 + _totalKgSemana3 + _totalKgSemana4 + _totalKgSemana5) :
            "";
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        lstMaquinasSemana1.Items.Clear();
        lstMaquinasSemana2.Items.Clear();
        lstMaquinasSemana3.Items.Clear();
        lstMaquinasSemana4.Items.Clear();
        lstMaquinasSemana5.Items.Clear();

        foreach (proMaquina _maquina in _maquinasEnPlanta.OrderBy(maq => maq.Nombre))
        {
            lstMaquinasSemana1.Items.Add(new ListItem(_maquina.Nombre, _maquina.Id.ToString()));
            lstMaquinasSemana2.Items.Add(new ListItem(_maquina.Nombre, _maquina.Id.ToString()));
            lstMaquinasSemana3.Items.Add(new ListItem(_maquina.Nombre, _maquina.Id.ToString()));
            lstMaquinasSemana4.Items.Add(new ListItem(_maquina.Nombre, _maquina.Id.ToString()));
            lstMaquinasSemana5.Items.Add(new ListItem(_maquina.Nombre, _maquina.Id.ToString()));
        }
        CargarProduccion(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1);
    }

    protected void txtCajas_TextChanged(object sender, EventArgs e)
    {
        CalcularTotalesDelGridView((GridView)((Control)sender).Parent.Parent.Parent.Parent);
        CalcularTotalMes();
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {
        btnConsultar_Click(new object(), e);
    }

    protected void txtCajasLunes_TextChanged(object sender, EventArgs e)
    {

    }

    //protected void chkAprobado_CheckedChanged(object sender, EventArgs e)
    //{
    //    if (chkAprobado.Checked)
    //        chkAprobado.BackColor = Color.Green;
    //    else
    //        chkAprobado.BackColor = Color.Transparent;
    //    Response.Write(chkAprobado.Controls.Count.ToString());
    //}

    protected void btnAprobar_Click(object sender, EventArgs e)
    {
        try
        {
            if (ServicioProProduccion.AprobarProgramaDeProduccionDiaria(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1, User.Identity.Name.Split('\\').ElementAt(1), true))
            {
                
                AlternarBotonesAprobadoGuardar(true);

                lblInfo.Text = "Programa aprobado con éxito";
                lblInfo.ForeColor = Color.Green;
            }
        }
        catch (Exception exp)
        {
            lblInfo.Text = exp.Message;
            lblInfo.ForeColor = Color.Red;
        }
    }

    private void AlternarBotonesAprobadoGuardar(bool pProgramaAprobado)
    {
        if (pProgramaAprobado)
        {
            btnAprobar.BorderStyle = BorderStyle.Inset;
            btnAprobar.Text = Recursos.Aprobado;
            btnAprobar.BackColor = Color.Green;
        }
        else
        {
            btnAprobar.BorderStyle = BorderStyle.Inset;
            btnAprobar.Text = Recursos.Aprobar;
            btnAprobar.BackColor = Color.Orange;
        }
        btnAprobar.Enabled = !pProgramaAprobado;
        btnGuardarPrograma.Enabled = !pProgramaAprobado;
    }
}