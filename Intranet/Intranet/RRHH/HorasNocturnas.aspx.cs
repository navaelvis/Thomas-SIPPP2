using Datos;
using Datos.General;
using Datos.RRHH;
using Dominio.General;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class RRHH_HorasNocturnas : System.Web.UI.Page
{
    OleDbConnection conRRHH = new OleDbConnection(@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=""\\dc\Control_de_asistencia\standard\Att2003.mdb"";");
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    DataTable dtHorasNocturnas = new DataTable();
    DataTable dtTrabajadores = new DataTable();
    OleDbDataAdapter daHorasNocturnas;
    OleDbDataAdapter daTrabajadores;
    private string filename = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Horas nocturnas" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.RRHHHorasNocturnas.Substring(0, 1) == "1")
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

        if (!IsPostBack)
        {
            //SetearFechaDesdeElMiercoles(System.DateTime.Today);

            drpDepartamento.DataSource = MetodosDepartamento.ObtenerTodos(conZupla);
            drpDepartamento.DataValueField = "id";
            drpDepartamento.DataTextField = "nombre";
            drpDepartamento.DataBind();
            drpDepartamento.Items.Insert(0, "Todos");
        }
    }

    protected void drpDepartamento_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    //protected void txtFechaDesde_TextChanged(object sender, EventArgs e)
    //{
    //    SetearFechaDesdeElMiercoles(DateTime.Parse(txtFechaDesde.Text));
    //}

    //private void SetearFechaDesdeElMiercoles(DateTime pFechaSeleccionada)
    //{
    //    int _diaDeSemanaDeHorario = (int)pFechaSeleccionada.DayOfWeek;
    //    if (pFechaSeleccionada.DayOfWeek >= DayOfWeek.Monday)
    //        txtFechaDesde.Text = pFechaSeleccionada.AddDays(3 - _diaDeSemanaDeHorario).ToShortDateString();
    //    else if (pFechaSeleccionada.DayOfWeek < DayOfWeek.Monday)
    //        txtFechaDesde.Text = pFechaSeleccionada.AddDays((-1) * (2 + _diaDeSemanaDeHorario)).ToShortDateString();
    //    txtFechaHasta.Text = DateTime.Parse(txtFechaDesde.Text).AddDays(6).ToShortDateString();
    //}

    protected void btnGenerarHorasNocturnas_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.RRHHHorasNocturnas.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        filename = Path.GetFileName(fupChequeos.FileName);
        fupChequeos.SaveAs(Server.MapPath("~/RRHH/Uploads/") + filename);
        fupChequeos.ToolTip = filename;

        List<HorasNocturnasPorTrabajador> _horasNocturnasPorTrabajador = new List<HorasNocturnasPorTrabajador>();
        List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla);

        DataSet _dsUserInfo = new DataSet();
        OleDbDataAdapter _daUserInfo = new OleDbDataAdapter("select * from userinfo", conRRHH);
        _daUserInfo.Fill(_dsUserInfo);

        DataSet dsChequeos = new DataSet();
        OleDbConnection connChequeos = new OleDbConnection();
        OleDbDataAdapter excelAdapter = new OleDbDataAdapter("", connChequeos);
        connChequeos.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Server.MapPath("~/RRHH/Uploads/") + filename +
                             ";Extended Properties=\"Excel 12.0;HDR=YES;IMEX=1\";";
        excelAdapter.SelectCommand.CommandText = "SELECT * FROM [" + filename.Replace(".xlsx", "").Replace(".xls", "") + "$]";
        excelAdapter.Fill(dsChequeos, "Chequeos");

        foreach (DataRow _chequeo in dsChequeos.Tables["Chequeos"].Rows)
        {
            //// si tiene registro de entrada y salida puedo calcular horas nocturnas
            if (_chequeo["Registro Entrada"].ToString() != "" && _chequeo["Registro Salida"].ToString() != "")
            {
                DateTime _registroDeEntrada = DateTime.Parse(_chequeo["Registro Entrada"].ToString());
                DateTime _registroDeSalida = DateTime.Parse(_chequeo["Registro Salida"].ToString());


                DateTime _inicioHorarioNocturno = new DateTime(_registroDeEntrada.Year, _registroDeEntrada.Month, _registroDeEntrada.Day, 19, 0, 0);
                DateTime _finHorarioNocturno = _inicioHorarioNocturno.AddHours(10);
                DateTime _horaDeEntrada = DateTime.Parse(_chequeo[5].ToString());
                DateTime _horaDeSalida = DateTime.Parse(_chequeo[6].ToString());

                double _horasNocturnas = 0;
                if (_registroDeSalida >= _inicioHorarioNocturno)
                {
                    //// si registro de entrada es antes de las 7 pm y la salida igual o antes de las 5 am
                    if (_registroDeEntrada < _inicioHorarioNocturno && (_registroDeSalida >= _inicioHorarioNocturno && _registroDeSalida <= _finHorarioNocturno))
                    {
                        if(_horaDeSalida.Hour <= _registroDeSalida.Hour)
                            _horasNocturnas = _horaDeSalida.Subtract(_inicioHorarioNocturno).TotalHours;
                        else
                            _horasNocturnas = _registroDeSalida.Subtract(_inicioHorarioNocturno).TotalHours;
                    }
                    //// si registro de entrada es antes de las 7 pm y la salida despues de las 5 am
                    else if (_registroDeEntrada < _inicioHorarioNocturno && (_registroDeSalida > _finHorarioNocturno))
                        _horasNocturnas = 10;
                    //// si registro de entrada es despues o igual a las 7 pm y la salida igual o antes de las 5 am
                    else if (_registroDeEntrada >= _inicioHorarioNocturno && (_registroDeSalida >= _inicioHorarioNocturno && _registroDeSalida <= _finHorarioNocturno))
                    {
                        if (DateTime.Parse(_chequeo[5].ToString()).Hour == 23)
                            _horasNocturnas = _finHorarioNocturno.Subtract(DateTime.Parse(_chequeo[5].ToString())).TotalHours;
                        else
                            _horasNocturnas = _registroDeSalida.Subtract(_registroDeEntrada).TotalHours;
                    }
                    //// si registro de entrada es despues o igual a las 7 pm y la salida despues de las 5 am
                    else if (_registroDeEntrada >= _inicioHorarioNocturno && (_registroDeSalida > _finHorarioNocturno))
                    {
                        if (_horaDeEntrada.Hour == 23)
                            _horasNocturnas = _finHorarioNocturno.Subtract(DateTime.Parse(_chequeo[5].ToString())).TotalHours;
                        else
                            _horasNocturnas = _finHorarioNocturno.Subtract(_registroDeEntrada).TotalHours;
                    }
                }

                string _cedula = "";
                foreach (DataRow _userInfo in _dsUserInfo.Tables[0].Rows)
	            {
                    if (_userInfo["Userid"].ToString() == _chequeo[2].ToString())
                    {
                        _cedula = _userInfo["IDCard"].ToString();
                        break;
                    }
	            }

                if (_horasNocturnas > 0)
                    _horasNocturnasPorTrabajador.Add(new HorasNocturnasPorTrabajador
                    {
                        Id = Int16.Parse(_chequeo[2].ToString()),
                        Nombre = _chequeo[1].ToString(),
                        HorasNocturnas = _horasNocturnas,
                        Codigo = _trabajadores.Any(tra => tra.Cedula == _cedula) ? _trabajadores.Where(tra => tra.Cedula == _cedula).First().Codigo : ""
                    });
            }
        }

        
        List<HorasNocturnasPorTrabajador> _horasNocturnasAgrupadasPorTrabajador = new List<HorasNocturnasPorTrabajador>();
        foreach (var _grupo in _horasNocturnasPorTrabajador.OrderBy(hrs => hrs.Nombre).GroupBy(hrs => hrs.Id))
        {
            _horasNocturnasAgrupadasPorTrabajador.Add(new HorasNocturnasPorTrabajador { Id = _grupo.Key, Nombre = _grupo.First().Nombre, HorasNocturnas = Math.Round(_grupo.Sum(x => x.HorasNocturnas), 2), Codigo = _grupo.First().Codigo });
        }

        grvHorasNocturnas.DataSource = _horasNocturnasAgrupadasPorTrabajador;
        grvHorasNocturnas.DataBind();
    }

    private class HorasNocturnasPorTrabajador
    {
        public Int16 Id { get; set; }
        public string Nombre { get; set; }
        public double HorasNocturnas { get; set; }
        public string Codigo { get; set; }
    }

    protected void lnkHorasNocturnas_Click(object sender, EventArgs e)
    {
        grvHorasNocturnas.SelectedIndex = ((GridViewRow)((Control)((Control)sender).Parent).Parent).RowIndex;

        List<DetalleDeChequeoParaTrabajador> _registrosDeChequeoParaTrabajador = new List<DetalleDeChequeoParaTrabajador>();

        DataSet dsChequeos = new DataSet();
        OleDbConnection connChequeos = new OleDbConnection();
        OleDbDataAdapter excelAdapter = new OleDbDataAdapter("", connChequeos);
        connChequeos.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Server.MapPath("~/RRHH/Uploads/") + fupChequeos.ToolTip +
                             ";Extended Properties=\"Excel 12.0;HDR=YES;IMEX=1\";";
        excelAdapter.SelectCommand.CommandText = "SELECT * FROM [" + fupChequeos.ToolTip.Replace(".xlsx", "") + "$]";
        excelAdapter.Fill(dsChequeos, "Chequeos");

        foreach (DataRow _chequeo in dsChequeos.Tables["Chequeos"].Rows)
        {
            DateTime _registroDeEntrada = new DateTime();
            DateTime _registroDeSalida = new DateTime();

            if (_chequeo[2].ToString() == ((LinkButton)sender).ToolTip)
            {
                _registrosDeChequeoParaTrabajador.Add(new DetalleDeChequeoParaTrabajador {
                    RegistroDeEntrada =  DateTime.TryParse(_chequeo[7].ToString(), out _registroDeEntrada) ? _registroDeEntrada.ToString() : "",
                    RegistroDeSalida = DateTime.TryParse(_chequeo[8].ToString(), out _registroDeSalida) ? _registroDeSalida.ToString() : ""});
            }
        }

        grvDetalleDeChqueoPorTrabajador.DataSource = _registrosDeChequeoParaTrabajador;
        grvDetalleDeChqueoPorTrabajador.DataBind();

        grvDetalleDeChqueoPorTrabajador.Visible = true;
        btnVolver.Visible = true;
    }

    private class DetalleDeChequeoParaTrabajador
    {
        public string RegistroDeEntrada { get; set; }
        public string RegistroDeSalida { get; set; }
    }

    protected void btnVolver_Click(object sender, EventArgs e)
    {
        grvDetalleDeChqueoPorTrabajador.DataSource = null;
        grvDetalleDeChqueoPorTrabajador.DataBind();

        grvDetalleDeChqueoPorTrabajador.Visible = false;
        btnVolver.Visible = false;

        grvHorasNocturnas.SelectedIndex = -1;
    }

    protected void btnGenerarTxtParaGalac_Click(object sender, EventArgs e)
    {
        StreamWriter swASCIIParaGalac = new System.IO.StreamWriter(
            new FileStream(Server.MapPath("~/RRHH/Temporales/") + "AD Personal para importar a GALAC.txt", FileMode.OpenOrCreate),
            Encoding.ASCII);

        foreach (GridViewRow _linea in grvHorasNocturnas.Rows)
        {
            swASCIIParaGalac.WriteLine(
                //// cod de compañia
                "0001" + "\t" +
                //// cod del tipo de nomina
                "0001" + "\t" +
                //// cod del trabajador
                ((Label)_linea.Cells[1].Controls[1]).ToolTip + "\t" +
                //// fecha del registro
                System.DateTime.Now.ToString("ddMMyyyy") + "\t" +
                //// cod del concepto
                "01080" + "\t" +
                //// valor del concepto
                ((LinkButton)_linea.Cells[2].Controls[1]).Text.PadLeft(10, '0') + "00"
                );
        }
        swASCIIParaGalac.Close();

        System.IO.FileStream fs = null;
        fs = System.IO.File.Open(Server.MapPath("~/RRHH/Temporales/") + "AD Personal para importar a GALAC.txt", System.IO.FileMode.Open);
        byte[] btFile = new byte[fs.Length];
        fs.Read(btFile, 0, Convert.ToInt32(fs.Length));
        fs.Close();
        Response.AddHeader("Content-disposition", "attachment; filename=" +
                           "AD Personal para importar a GALAC.txt");
        Response.ContentType = "application/octet-stream";
        Response.BinaryWrite(btFile);
        Response.End();
    }
}