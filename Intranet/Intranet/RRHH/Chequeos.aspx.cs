using Datos;
using Dominio.RRHH;
using MySql.Data.MySqlClient;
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

public partial class RRHH_Chequeos : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Recolección de chequeos en Hand Punch" });
        if (User.Identity.IsAuthenticated)
        {
            if (new string[] { "ZUPLA\\mrivero", "ZUPLA\\cmontiel", "ZUPLA\\enava" }.Contains(User.Identity.Name))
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
    }

    protected void txtDesde_TextChanged(object sender, EventArgs e)
    {
        txtHasta.Text = new DateTime(Int16.Parse(txtDesde.Text.Substring(6, 4)), Int16.Parse(txtDesde.Text.Substring(3, 2)), Int16.Parse(txtDesde.Text.Substring(0, 2))).AddDays(6).ToShortDateString();
        if (lstInstrucciones.Items[0].Text.Contains("fecha"))
            lstInstrucciones.Items.RemoveAt(0);
    }

    protected void txtHasta_TextChanged(object sender, EventArgs e)
    {
        txtDesde.Text = new DateTime(Int16.Parse(txtHasta.Text.Substring(6, 4)), Int16.Parse(txtHasta.Text.Substring(3, 2)), Int16.Parse(txtHasta.Text.Substring(0, 2))).AddDays(-6).ToShortDateString();
        if (lstInstrucciones.Items[0].Text.Contains("fecha"))
            lstInstrucciones.Items.RemoveAt(0);
    }

    protected void fupChequeos_UploadedComplete(object sender, AjaxControlToolkit.AsyncFileUploadEventArgs e)
    {
        // carga el archivo
        string filename = Path.GetFileName(fupChequeos.FileName);
        fupChequeos.SaveAs(Server.MapPath("~/RRHH/Uploads/") + filename);

        Session.Add("filename", filename);
    }

    protected void btnCargar_Click(object sender, EventArgs e)
    {
        if (lstInstrucciones.Items[0].Text.Contains("Cargar"))
            lstInstrucciones.Items.RemoveAt(0);
        DateTime _diaMie = new DateTime(Int16.Parse(txtDesde.Text.Substring(6, 4)), Int16.Parse(txtDesde.Text.Substring(3, 2)), Int16.Parse(txtDesde.Text.Substring(0, 2)));

        // lectura del archivo de excel
        DataSet dsChequeos = new DataSet();
        OleDbConnection connChequeos = new OleDbConnection();
        OleDbDataAdapter excelAdapter = new OleDbDataAdapter("", connChequeos);
        connChequeos.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Server.MapPath("~/RRHH/Uploads/") + Session["filename"].ToString() +
                             ";Extended Properties=\"Excel 12.0;HDR=No;IMEX=1\";";
        excelAdapter.SelectCommand.CommandText = "SELECT * FROM [Sheet1$]";
        excelAdapter.Fill(dsChequeos, "Chequeos");

        //List<Tuple<long, string, TimeSpan, string>> chequeo = new List<Tuple<long, string, TimeSpan, string>>();
        List<rrhhChequeo> _chequeos = new List<rrhhChequeo>();
        DataTable dtChequeos = new DataTable();
        dtChequeos.Columns.AddRange(new DataColumn[] { new DataColumn("nombre"),
                                                           new DataColumn("trabajador"),
                                                           new DataColumn("codigoTrabajador"),
                                                           new DataColumn("departamento"),
                                                           new DataColumn("mie"),
                                                           new DataColumn("jue"),
                                                           new DataColumn("vie"),
                                                           new DataColumn("sab"),
                                                           new DataColumn("dom"),
                                                           new DataColumn("lun"),
                                                           new DataColumn("mar"),
                                                           new DataColumn("concepto1"),
                                                           new DataColumn("concepto2"),
                                                           new DataColumn("concepto3"),
                                                           new DataColumn("concepto4")});
        for (int i = 0; i < dsChequeos.Tables["Chequeos"].Rows.Count; i++)
        {
            TimeSpan[] timeMie = new TimeSpan[] { new TimeSpan(), new TimeSpan() };
            TimeSpan[] timeJue = new TimeSpan[] { new TimeSpan(), new TimeSpan() };
            TimeSpan[] timeVie = new TimeSpan[] { new TimeSpan(), new TimeSpan() };
            TimeSpan[] timeSab = new TimeSpan[] { new TimeSpan(), new TimeSpan() };
            TimeSpan[] timeDom = new TimeSpan[] { new TimeSpan(), new TimeSpan() };
            TimeSpan[] timeLun = new TimeSpan[] { new TimeSpan(), new TimeSpan() };
            TimeSpan[] timeMar = new TimeSpan[] { new TimeSpan(), new TimeSpan() };
            long cedula = 0;
            string codigoTrabajador = "";
            string nombreTrabajador = "";
            string departamento = "";

            // si el primer campo es una cédula
            if (dsChequeos.Tables["Chequeos"].Rows[i][0].ToString() != "" && Int64.TryParse(dsChequeos.Tables["Chequeos"].Rows[i][0].ToString(), out cedula))
            {
                codigoTrabajador = conZupla.ObtenerTrabajador(cedula.ToString()).Codigo;
                nombreTrabajador = conZupla.ObtenerTrabajador(cedula.ToString()).Nombre;
                departamento = conZupla.ObtenerDepartamentoParaTrabajador(cedula.ToString());

                // TODO: Chequear contra baseDatos si es obrero o empreado
                // Si empleado?

                // De lo contrario, Si obrero?
                // lee los primeros registros de chequeos
                TimeSpan.TryParse(dsChequeos.Tables["Chequeos"].Rows[i][5].ToString(), out timeMie[0]);
                TimeSpan.TryParse(dsChequeos.Tables["Chequeos"].Rows[i][6].ToString(), out timeJue[0]);
                TimeSpan.TryParse(dsChequeos.Tables["Chequeos"].Rows[i][7].ToString(), out timeVie[0]);
                TimeSpan.TryParse(dsChequeos.Tables["Chequeos"].Rows[i][8].ToString(), out timeSab[0]);
                TimeSpan.TryParse(dsChequeos.Tables["Chequeos"].Rows[i][9].ToString(), out timeDom[0]);
                TimeSpan.TryParse(dsChequeos.Tables["Chequeos"].Rows[i][10].ToString(), out timeLun[0]);
                TimeSpan.TryParse(dsChequeos.Tables["Chequeos"].Rows[i][11].ToString(), out timeMar[0]);

                // agrega a la lista para llevar a la base de datos
                //chequeo.Add(new Tuple<long, string, TimeSpan, string>(cedula, VoltearFechaYYYYMMDD(_diaMie), timeMie[0], codigoTrabajador));
                //chequeo.Add(new Tuple<long, string, TimeSpan, string>(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(1)), timeJue[0], codigoTrabajador));
                //chequeo.Add(new Tuple<long, string, TimeSpan, string>(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(2)), timeVie[0], codigoTrabajador));
                //chequeo.Add(new Tuple<long, string, TimeSpan, string>(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(3)), timeSab[0], codigoTrabajador));
                //chequeo.Add(new Tuple<long, string, TimeSpan, string>(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(4)), timeDom[0], codigoTrabajador));
                //chequeo.Add(new Tuple<long, string, TimeSpan, string>(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(5)), timeLun[0], codigoTrabajador));
                //chequeo.Add(new Tuple<long, string, TimeSpan, string>(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(6)), timeMar[0], codigoTrabajador));

                _chequeos.Add(new rrhhChequeo(cedula, VoltearFechaYYYYMMDD(_diaMie), timeMie[0], codigoTrabajador));
                _chequeos.Add(new rrhhChequeo(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(1)), timeJue[0], codigoTrabajador));
                _chequeos.Add(new rrhhChequeo(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(2)), timeVie[0], codigoTrabajador));
                _chequeos.Add(new rrhhChequeo(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(3)), timeSab[0], codigoTrabajador));
                _chequeos.Add(new rrhhChequeo(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(4)), timeDom[0], codigoTrabajador));
                _chequeos.Add(new rrhhChequeo(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(5)), timeLun[0], codigoTrabajador));
                _chequeos.Add(new rrhhChequeo(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(6)), timeMar[0], codigoTrabajador));

                // agrega al dataTable para el gridVew de la interface
                dtChequeos.Rows.Add(nombreTrabajador, cedula, codigoTrabajador, departamento,
                    timeMie[0].ToString(@"hh\:mm") != "00:00" ? timeMie[0].ToString(@"hh\:mm") : "",
                    timeJue[0].ToString(@"hh\:mm") != "00:00" ? timeJue[0].ToString(@"hh\:mm") : "",
                    timeVie[0].ToString(@"hh\:mm") != "00:00" ? timeVie[0].ToString(@"hh\:mm") : "",
                    timeSab[0].ToString(@"hh\:mm") != "00:00" ? timeSab[0].ToString(@"hh\:mm") : "",
                    timeDom[0].ToString(@"hh\:mm") != "00:00" ? timeDom[0].ToString(@"hh\:mm") : "",
                    timeLun[0].ToString(@"hh\:mm") != "00:00" ? timeLun[0].ToString(@"hh\:mm") : "",
                    timeMar[0].ToString(@"hh\:mm") != "00:00" ? timeMar[0].ToString(@"hh\:mm") : "",
                    "",
                    "",
                    "",
                    "");

                i += 1;
                for (int j = i; j < dsChequeos.Tables["Chequeos"].Rows.Count; j++)
                {
                    // si la siguiente línea no es una cédula, corresponde al mismo trabajador
                    if (dsChequeos.Tables["Chequeos"].Rows[j][0].ToString() == "" &&
                        (dsChequeos.Tables["Chequeos"].Rows[i][5].ToString() != "" ||
                        dsChequeos.Tables["Chequeos"].Rows[i][6].ToString() != "" ||
                        dsChequeos.Tables["Chequeos"].Rows[i][7].ToString() != "" ||
                        dsChequeos.Tables["Chequeos"].Rows[i][8].ToString() != "" ||
                        dsChequeos.Tables["Chequeos"].Rows[i][9].ToString() != "" ||
                        dsChequeos.Tables["Chequeos"].Rows[i][10].ToString() != "" ||
                        dsChequeos.Tables["Chequeos"].Rows[i][11].ToString() != ""))
                    //!Int64.TryParse(dsChequeos.Tables["Chequeos"].Rows[j][0].ToString(), out cedula))
                    {
                        TimeSpan.TryParse(dsChequeos.Tables["Chequeos"].Rows[i][5].ToString(), out timeMie[1]);
                        TimeSpan.TryParse(dsChequeos.Tables["Chequeos"].Rows[i][6].ToString(), out timeJue[1]);
                        TimeSpan.TryParse(dsChequeos.Tables["Chequeos"].Rows[i][7].ToString(), out timeVie[1]);
                        TimeSpan.TryParse(dsChequeos.Tables["Chequeos"].Rows[i][8].ToString(), out timeSab[1]);
                        TimeSpan.TryParse(dsChequeos.Tables["Chequeos"].Rows[i][9].ToString(), out timeDom[1]);
                        TimeSpan.TryParse(dsChequeos.Tables["Chequeos"].Rows[i][10].ToString(), out timeLun[1]);
                        TimeSpan.TryParse(dsChequeos.Tables["Chequeos"].Rows[i][11].ToString(), out timeMar[1]);

                        //chequeo.Add(new Tuple<long, string, TimeSpan, string>(cedula, VoltearFechaYYYYMMDD(_diaMie), timeMie[1], codigoTrabajador));
                        //chequeo.Add(new Tuple<long, string, TimeSpan, string>(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(1)), timeJue[1], codigoTrabajador));
                        //chequeo.Add(new Tuple<long, string, TimeSpan, string>(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(2)), timeVie[1], codigoTrabajador));
                        //chequeo.Add(new Tuple<long, string, TimeSpan, string>(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(3)), timeSab[1], codigoTrabajador));
                        //chequeo.Add(new Tuple<long, string, TimeSpan, string>(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(4)), timeDom[1], codigoTrabajador));
                        //chequeo.Add(new Tuple<long, string, TimeSpan, string>(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(5)), timeLun[1], codigoTrabajador));
                        //chequeo.Add(new Tuple<long, string, TimeSpan, string>(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(6)), timeMar[1], codigoTrabajador));

                        _chequeos.Add(new rrhhChequeo(cedula, VoltearFechaYYYYMMDD(_diaMie), timeMie[1], codigoTrabajador));
                        _chequeos.Add(new rrhhChequeo(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(1)), timeJue[1], codigoTrabajador));
                        _chequeos.Add(new rrhhChequeo(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(2)), timeVie[1], codigoTrabajador));
                        _chequeos.Add(new rrhhChequeo(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(3)), timeSab[1], codigoTrabajador));
                        _chequeos.Add(new rrhhChequeo(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(4)), timeDom[1], codigoTrabajador));
                        _chequeos.Add(new rrhhChequeo(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(5)), timeLun[1], codigoTrabajador));
                        _chequeos.Add(new rrhhChequeo(cedula, VoltearFechaYYYYMMDD(_diaMie.AddDays(6)), timeMar[1], codigoTrabajador));

                        // agrega al dataTable para el gridVew de la interface
                        dtChequeos.Rows.Add("", "", "", departamento,
                            timeMie[1].ToString(@"hh\:mm") != "00:00" ? timeMie[1].ToString(@"hh\:mm") : "",
                            timeJue[1].ToString(@"hh\:mm") != "00:00" ? timeJue[1].ToString(@"hh\:mm") : "",
                            timeVie[1].ToString(@"hh\:mm") != "00:00" ? timeVie[1].ToString(@"hh\:mm") : "",
                            timeSab[1].ToString(@"hh\:mm") != "00:00" ? timeSab[1].ToString(@"hh\:mm") : "",
                            timeDom[1].ToString(@"hh\:mm") != "00:00" ? timeDom[1].ToString(@"hh\:mm") : "",
                            timeLun[1].ToString(@"hh\:mm") != "00:00" ? timeLun[1].ToString(@"hh\:mm") : "",
                            timeMar[1].ToString(@"hh\:mm") != "00:00" ? timeMar[1].ToString(@"hh\:mm") : "",
                            "",
                            "",
                            "",
                            "");

                        i += 1;
                    }
                    else
                    {
                        if (dsChequeos.Tables["Chequeos"].Rows[j][0].ToString() != "")
                            i -= 1;
                        break;
                    }
                }
            }
        }

        //chequeo = chequeo.Where(che => che.Item3 != new TimeSpan(0,0,0)).ToList();
        _chequeos = _chequeos.Where(che => che.Hora != new TimeSpan(0, 0, 0)).ToList();
        //conZupla.InsertarChequeos(chequeo);
        conZupla.InsertarChequeos(_chequeos);

        for (int i = 0; Int16.Parse(txtDesde.Text.Substring(0, 2)) + i <= Int16.Parse(txtHasta.Text.Substring(0, 2)); i++)
        {
            grvChequeos.Columns[i + 3].HeaderText += " " + (Int16.Parse(txtDesde.Text.Substring(0, 2)) + i).ToString("d2");
        }

        Session.Add("dtChequeos", dtChequeos);
        Session.Timeout = 30;

        grvChequeos.DataSource = Session["dtChequeos"];
        grvChequeos.DataBind();

        // sombrea la línea que contiene la cédula para diferenciar
        foreach (GridViewRow fila in grvChequeos.Rows)
        {
            if (fila.Cells[0].Text != "&nbsp;")
            {
                fila.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);
            }
            else
            {
                fila.Cells[11].Controls.RemoveAt(1);
                fila.Cells[12].Controls.RemoveAt(1);
                fila.Cells[13].Controls.RemoveAt(1);
                fila.Cells[14].Controls.RemoveAt(1);
            }
        }

        drpDepartamentos.Items.Clear();
        drpDepartamentos.Items.Add("Todos");
        DataTable dtDepartamentos = conZupla.ObtenerDepartamentos();
        foreach (DataRow dep in dtDepartamentos.Rows)
        {
            drpDepartamentos.Items.Add(dep[0].ToString());
        }

        /***********análisis para determinar conceptos*************/
        DataTable dtChequeosRevisar = new DataTable();
        dtChequeosRevisar.Columns.AddRange(new DataColumn[] { new DataColumn("cedula"), new DataColumn("valor") });
        DateTime _desde = new DateTime(Int16.Parse(txtDesde.Text.Substring(6, 4)), Int16.Parse(txtDesde.Text.Substring(3, 2)), Int16.Parse(txtDesde.Text.Substring(0, 2)));
        DateTime _hasta = new DateTime(Int16.Parse(txtHasta.Text.Substring(6, 4)), Int16.Parse(txtHasta.Text.Substring(3, 2)), Int16.Parse(txtHasta.Text.Substring(0, 2)));
        DataTable dtChequeosAnalisis = conZupla.ObtenerChequeosPorFechaDesdeHasta(_desde, _hasta);
        for (int j = 0; j < grvChequeos.Rows.Count; j++)
        {
            if (grvChequeos.Rows[j].Cells[0].Text != "&nbsp;")
            {
                int _bonoNocturno = 0;
                bool _agregadoARevisar = false;
                // filtra la tabla para la cédula
                DataView dvChequeosAnalisis = new DataView(dtChequeosAnalisis);
                dvChequeosAnalisis.RowFilter = "cedula = '" + grvChequeos.Rows[j].Cells[0].Text + "'";

                // recorre los dias.
                for (int i = 0; i < 7; i++)
                {
                    DataView dvChequeoDiario = new DataView(dvChequeosAnalisis.ToTable());
                    dvChequeoDiario.RowFilter = "fechaRegistro = '" + _desde.AddDays(i) + "'";

                    if (i < 3 || i == 6) // si es miércoles, jueves, viernes o martes
                    {
                        if (dvChequeoDiario.Count != 2) // si el registro del dia no tiene dos chequeos, pinta la línea y marca para revisar
                        {
                            grvChequeos.Rows[j].BackColor = System.Drawing.Color.FromArgb(251, 82, 0);
                            dtChequeosRevisar.Rows.Add(grvChequeos.Rows[j].Cells[0].Text, "1");
                            _agregadoARevisar = true;
                        }
                        else
                        {
                            TimeSpan _horaEntrada = new TimeSpan(Int16.Parse(dvChequeoDiario[0][3].ToString().Substring(0, 2)), Int16.Parse(dvChequeoDiario[0][3].ToString().Substring(3, 2)), 0);
                            TimeSpan _horaSalida = new TimeSpan(Int16.Parse(dvChequeoDiario[1][3].ToString().Substring(0, 2)), Int16.Parse(dvChequeoDiario[1][3].ToString().Substring(3, 2)), 0);

                            if (_horaEntrada.Hours > 5 && _horaEntrada.Hours < 7)
                            {
                                // verificar si la otra lectura es a las 10 para determinar turno de amanecer.
                                if (_horaSalida.Hours > 21)
                                {
                                    // es turno de amanecer
                                    if (i < 6)
                                    {
                                        int _horasBonoNocturno = 1;
                                        DataView dvChequeoDiarioAmanecer = new DataView(dvChequeosAnalisis.ToTable());
                                        dvChequeoDiarioAmanecer.RowFilter = "fechaRegistro = '" + _desde.AddDays(i + 1) + "'";
                                        TimeSpan _horaSalidaAmanecer = new TimeSpan(Int16.Parse(dvChequeoDiario[0][3].ToString().Substring(0, 2)), Int16.Parse(dvChequeoDiario[0][3].ToString().Substring(3, 2)), 0);
                                        int dif = _horaSalidaAmanecer.Hours - 5;
                                        if (dif > 0)
                                        {
                                            _horasBonoNocturno += 5;
                                            _bonoNocturno += _horasBonoNocturno;
                                            //grvChequeos.Rows[j].BackColor = System.Drawing.Color.FromArgb(251, 82, 0);
                                            //if (!_agregadoARevisar)
                                            //    dtChequeosRevisar.Rows.Add(grvChequeos.Rows[j].Cells[0].Text, "1");
                                        }
                                    }
                                    if (i == 6)
                                    {
                                        _bonoNocturno += 6;
                                    }
                                }
                            }
                            else if (_horaEntrada.Hours > 13 && _horaEntrada.Hours < 16)
                            {
                                // cantidad de horas trabajadas
                                int dif = _horaSalida.Hours - 15;
                                if (dif > 4)
                                {
                                    _bonoNocturno += dif - 4;
                                }
                            }
                        }
                    }
                    else if (i == 4) // si es sábado
                    {

                    }
                    else if (i == 5) // si es lunes
                    {
                        if (dvChequeoDiario.Count == 2) // si el registro del dia lunes tiene dos chequeos, calcula los conceptos
                        {
                            TimeSpan _horaEntrada = new TimeSpan(Int16.Parse(dvChequeoDiario[0][3].ToString().Substring(0, 2)), Int16.Parse(dvChequeoDiario[0][3].ToString().Substring(3, 2)), 0);
                            TimeSpan _horaSalida = new TimeSpan(Int16.Parse(dvChequeoDiario[1][3].ToString().Substring(0, 2)), Int16.Parse(dvChequeoDiario[1][3].ToString().Substring(3, 2)), 0);

                            if (_horaEntrada.Hours > 5 && _horaEntrada.Hours < 7)
                            {

                            }
                            else if (_horaEntrada.Hours > 13 && _horaEntrada.Hours < 16)
                            {
                                // cantidad de horas trabajadas
                                int dif = _horaSalida.Hours - 15;
                                if (dif > 4)
                                {
                                    _bonoNocturno += dif - 4;
                                }
                            }
                        }
                        else if (dvChequeoDiario.Count == 1) // si el registro del dia lunes tiene un chequeo, verifica que sea turno de amanecer
                        {
                            TimeSpan _horaEntrada = new TimeSpan(Int16.Parse(dvChequeoDiario[0][3].ToString().Substring(0, 2)), Int16.Parse(dvChequeoDiario[0][3].ToString().Substring(3, 2)), 0);
                            if (_horaEntrada.Hours > 21) // es turno de amanecer
                            {
                                int _horasBonoNocturno = 1;
                                DataView dvChequeoDiarioAmanecer = new DataView(dvChequeosAnalisis.ToTable());
                                dvChequeoDiarioAmanecer.RowFilter = "fechaRegistro = '" + _desde.AddDays(i + 1) + "'";
                                TimeSpan _horaSalidaAmanecer = new TimeSpan(Int16.Parse(dvChequeoDiarioAmanecer[0][3].ToString().Substring(0, 2)), Int16.Parse(dvChequeoDiarioAmanecer[0][3].ToString().Substring(3, 2)), 0);
                                if (_horaSalidaAmanecer.Hours > 13)
                                {
                                    grvChequeos.Rows[j].BackColor = System.Drawing.Color.FromArgb(251, 82, 0);
                                    if (!_agregadoARevisar)
                                    {
                                        dtChequeosRevisar.Rows.Add(grvChequeos.Rows[j].Cells[0].Text, "1");
                                        _agregadoARevisar = true;
                                    }
                                }
                                else
                                {
                                    int dif = _horaSalidaAmanecer.Hours - 5;
                                    if (dif > 0)
                                    {
                                        _horasBonoNocturno += 5;
                                        _bonoNocturno += _horasBonoNocturno;
                                    }
                                }
                            }
                            else
                            {
                                grvChequeos.Rows[j].BackColor = System.Drawing.Color.FromArgb(251, 82, 0);
                                if (!_agregadoARevisar)
                                {
                                    dtChequeosRevisar.Rows.Add(grvChequeos.Rows[j].Cells[0].Text, "1");
                                    _agregadoARevisar = true;
                                }
                            }
                        }
                        else
                        {
                            grvChequeos.Rows[j].BackColor = System.Drawing.Color.FromArgb(251, 82, 0);
                            if (!_agregadoARevisar)
                            {
                                dtChequeosRevisar.Rows.Add(grvChequeos.Rows[j].Cells[0].Text, "1");
                                _agregadoARevisar = true;
                            }
                        }
                    }
                }
                ((TextBox)grvChequeos.Rows[j].Cells[11].Controls[1]).Text = _bonoNocturno > 0 ? _bonoNocturno.ToString() : null;
            }
        }
        Session.Add("dtChequeosRevisar", dtChequeosRevisar);
        /**********************************************************/

        Session.Add("grvChequeos", (DataTable)grvChequeos.DataSource);
    }

    protected void btnTxt_Click(object sender, EventArgs e)
    {
        lstInstrucciones.Items.Clear();
        DataTable dtChequeosOriginal = (DataTable)Session["dtChequeos"];
        if (dtChequeosOriginal == null)
        {
            lblException.Text = "Vuelva a cargar el documento de chequeos.";
            modPopExtender.Show();
        }
        else
        {
            StreamWriter sw = new StreamWriter(Server.MapPath("~/RRHH/Downloads/") + "chequeos" + txtDesde.Text.Substring(0, 2) + txtDesde.Text.Substring(3, 2) + "al" + txtHasta.Text.Substring(0, 2) + txtHasta.Text.Substring(3, 2) + ".txt", false, Encoding.ASCII);
            foreach (DataRow fila in dtChequeosOriginal.Rows)
            {
                string codigoCompania = "0001";
                string codigoTipoNomina = "0002";
                string codigoTrabajador = "0000000000".Substring(0, 10 - fila[2].ToString().Length) + fila[2].ToString();
                string fechaRegistro = txtHasta.Text.Replace("/", "");
                string valorConcepto1 = "0000000000".Substring(0, 10 - fila[11].ToString().Length) + fila[11].ToString() + "00";
                string valorConcepto2 = "0000000000".Substring(0, 10 - fila[12].ToString().Length) + fila[12].ToString() + "00";
                string valorConcepto3 = "0000000000".Substring(0, 10 - fila[13].ToString().Length) + fila[13].ToString() + "00";
                string valorConcepto4 = "0000000000".Substring(0, 10 - fila[14].ToString().Length) + fila[14].ToString() + "00";

                if (codigoTrabajador != "0000000000")
                {
                    if (valorConcepto1 != "000000000000")
                        sw.WriteLine(codigoCompania + "\t" + codigoTipoNomina + "\t" + codigoTrabajador + "\t" + fechaRegistro + "\t01180\t" + valorConcepto1);
                    if (valorConcepto2 != "000000000000")
                        sw.WriteLine(codigoCompania + "\t" + codigoTipoNomina + "\t" + codigoTrabajador + "\t" + fechaRegistro + "\t02190\t" + valorConcepto2);
                    if (valorConcepto3 != "000000000000")
                        sw.WriteLine(codigoCompania + "\t" + codigoTipoNomina + "\t" + codigoTrabajador + "\t" + fechaRegistro + "\t21100\t" + valorConcepto3);
                    //if (valorConcepto4 != "000000000000")
                    //    sw.WriteLine(codigoCompania + "\t" + codigoTipoNomina + "\t" + codigoTrabajador + "\t" + fechaRegistro + "\tTCON4\t" + valorConcepto4);
                }
            }
            sw.Close();

            // descarga el archivo
            System.IO.FileStream fs = null;
            fs = System.IO.File.Open(Server.MapPath("~/RRHH/Downloads/") + "chequeos" + txtDesde.Text.Substring(0, 2) + txtDesde.Text.Substring(3, 2) + "al" + txtHasta.Text.Substring(0, 2) + txtHasta.Text.Substring(3, 2) + ".txt", System.IO.FileMode.Open);
            byte[] btFile = new byte[fs.Length];
            fs.Read(btFile, 0, Convert.ToInt32(fs.Length));
            fs.Close();
            Response.AddHeader("Content-disposition", "attachment; filename=" +
                               "chequeos" + txtDesde.Text.Substring(0, 2) + txtDesde.Text.Substring(3, 2) + "al" + txtHasta.Text.Substring(0, 2) + txtHasta.Text.Substring(3, 2) + ".txt");
            Response.ContentType = "application/octet-stream";
            Response.BinaryWrite(btFile);
            Response.End();
        }
    }

    protected void drpDepartamentos_SelectedIndexChanged(object sender, EventArgs e)
    {
        //DataTable dtChequeosOriginal = (DataTable)Session["dtChequeos"];
        DataTable dtChequeosOriginal = (DataTable)Session["grvChequeos"];
        DataTable dtChequeosRevisar = (DataTable)Session["dtChequeosRevisar"];

        if (dtChequeosOriginal == null)
        {
            lblException.Text = "Vuelva a cargar el documento de chequeos.";
            modPopExtender.Show();
        }
        else
        {
            DataTable dtChequeos = new DataTable();
            dtChequeos.Columns.AddRange(new DataColumn[] { new DataColumn("nombre"),
                                                           new DataColumn("trabajador"),
                                                           new DataColumn("codigoTrabajador"),
                                                           new DataColumn("departamento"),
                                                           new DataColumn("mie"),
                                                           new DataColumn("jue"),
                                                           new DataColumn("vie"),
                                                           new DataColumn("sab"),
                                                           new DataColumn("dom"),
                                                           new DataColumn("lun"),
                                                           new DataColumn("mar"),
                                                           new DataColumn("concepto1"),
                                                           new DataColumn("concepto2"),
                                                           new DataColumn("concepto3"),
                                                           new DataColumn("concepto4")});

            if (drpDepartamentos.SelectedValue == "Todos")
                grvChequeos.DataSource = dtChequeosOriginal;
            else
            {
                foreach (var chequeo in dtChequeosOriginal.AsEnumerable())
                {
                    if (chequeo[3].ToString() == drpDepartamentos.SelectedValue)
                    {
                        dtChequeos.Rows.Add(chequeo.ItemArray);
                    }
                }
                grvChequeos.DataSource = dtChequeos;
            }
            grvChequeos.DataBind();

            foreach (GridViewRow fila in grvChequeos.Rows)
            {
                if (fila.Cells[0].Text != "&nbsp;")
                {
                    if (dtChequeosRevisar.Select("cedula = '" + fila.Cells[0].Text + "'").Any())
                    {
                        fila.BackColor = System.Drawing.Color.FromArgb(251, 82, 0);
                    }
                    else
                    {
                        fila.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);
                    }
                }
                else
                {
                    fila.Cells[11].Controls.RemoveAt(1);
                    fila.Cells[12].Controls.RemoveAt(1);
                    fila.Cells[13].Controls.RemoveAt(1);
                    fila.Cells[14].Controls.RemoveAt(1);
                }
            }
        }
    }

    protected void btnGuardarChequeos_Click(object sender, EventArgs e)
    {
        if (lstInstrucciones.Items[0].Text.Contains("Guardar"))
            lstInstrucciones.Items.RemoveAt(0);
        System.Threading.Thread.Sleep(5000);
        //DataTable dtChequeosOriginal = (DataTable)Session["dtChequeos"];
        DataTable dtChequeosOriginal = (DataTable)Session["grvChequeos"];
        if (dtChequeosOriginal == null)
        {
            lblException.Text = "Vuelva a cargar el documento de chequeos.";
            modPopExtender.Show();
        }
        else
        {
            foreach (GridViewRow fila in grvChequeos.Rows)
            {
                if (!string.IsNullOrEmpty(((TextBox)(fila.Cells[11].Controls[1])).Text) ||
                    !string.IsNullOrEmpty(((TextBox)(fila.Cells[12].Controls[1])).Text) ||
                    !string.IsNullOrEmpty(((TextBox)(fila.Cells[13].Controls[1])).Text) ||
                    !string.IsNullOrEmpty(((TextBox)(fila.Cells[14].Controls[1])).Text))
                {
                    string concepto1 = !string.IsNullOrEmpty(((TextBox)(fila.Cells[11].Controls[1])).Text) ? ((TextBox)(fila.Cells[11].Controls[1])).Text : null;
                    string concepto2 = !string.IsNullOrEmpty(((TextBox)(fila.Cells[12].Controls[1])).Text) ? ((TextBox)(fila.Cells[12].Controls[1])).Text : null;
                    string concepto3 = !string.IsNullOrEmpty(((TextBox)(fila.Cells[13].Controls[1])).Text) ? ((TextBox)(fila.Cells[13].Controls[1])).Text : null;
                    string concepto4 = !string.IsNullOrEmpty(((TextBox)(fila.Cells[14].Controls[1])).Text) ? ((TextBox)(fila.Cells[14].Controls[1])).Text : null;

                    foreach (DataRow linea in dtChequeosOriginal.Rows)
                    {
                        if (linea[1].ToString() == fila.Cells[0].Text)
                        {
                            linea[11] = concepto1;
                            linea[12] = concepto2;
                            linea[13] = concepto3;
                            linea[14] = concepto4;
                            break;
                        }
                    }
                }
            }
            Session.Add("grvChequeos", dtChequeosOriginal);

            RemoverTextBoxGridView();
        }
    }

    /// <summary>
    /// Convierte la fecha en una cadena representada con el formáto yyyy-MM-dd.
    /// </summary>
    /// <param name="pFecha"></param>
    /// <returns></returns>
    private string VoltearFechaYYYYMMDD(DateTime pFecha)
    {
        return pFecha.ToShortDateString().Substring(6, 4) + "-" + pFecha.ToShortDateString().Substring(3, 2) + "-" + pFecha.ToShortDateString().Substring(0, 2);
    }

    /// <summary>
    /// Quita los cuadros de text de las líneas que no tienen info en campo cedula
    /// </summary>
    private void RemoverTextBoxGridView()
    {
        foreach (GridViewRow fila in grvChequeos.Rows)
        {
            if (fila.Cells[0].Text != "&nbsp;")
            {
            }
            else
            {
                fila.Cells[11].Controls.RemoveAt(1);
                fila.Cells[12].Controls.RemoveAt(1);
                fila.Cells[13].Controls.RemoveAt(1);
                fila.Cells[14].Controls.RemoveAt(1);
            }
        }
    }

    /// <summary>
    /// Convierte un valor expresado en horas a decimal
    /// </summary>
    /// <param name="pHora"></param>
    /// <returns></returns>
    private double HoraADecimal(TimeSpan pHora)
    {
        int _hora = pHora.Hours;
        int _minutos = pHora.Minutes;
        return Double.Parse(_hora.ToString() + "," + (_minutos * 100 / 60).ToString());
    }
}