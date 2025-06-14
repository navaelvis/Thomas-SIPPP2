using Datos;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class RRHH_CargaTrabajadores : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "RRHH";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Mantenimiento de trabajadores" });
        if (User.Identity.IsAuthenticated)
        {
            if (new string[] { "ZUPLA\\mrivero", "ZUPLA\\a", "ZUPLA\\cmontiel" }.Contains(User.Identity.Name))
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

    protected void btnCargarTrabajadores_Click(object sender, EventArgs e)
    {
        string trabajdoresConError = "";
        if (fupTrabajadores.HasFile)
        {
            string filename = Path.GetFileName(fupTrabajadores.FileName);
            fupTrabajadores.SaveAs(Server.MapPath("~/RRHH/Uploads/") + filename);

            DataSet dsTrabajadores = new DataSet();
            OleDbConnection connChequeos = new OleDbConnection();
            OleDbDataAdapter excelAdapter = new OleDbDataAdapter("", connChequeos);
            connChequeos.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + Server.MapPath("~/RRHH/Uploads/") + filename +
                                 ";Extended Properties=\"Excel 12.0;HDR=No;IMEX=1\";";
            excelAdapter.SelectCommand.CommandText = "SELECT * FROM [GENERAL$]";
            excelAdapter.Fill(dsTrabajadores, "Trabajdores");

            DataView dvTrabajadores = new DataView(dsTrabajadores.Tables[0], "F1 <> ''", "F1", DataViewRowState.Unchanged);

            for (int i = 0; i < dvTrabajadores.Count; i++)
            {
                long cedula = 0;
                if (Int64.TryParse(dvTrabajadores[i][2].ToString(), out cedula))
                {
                    try
                    {
                        rrhhTrabajador _trabajador = conZupla.ObtenerTrabajador(cedula.ToString());
                        if (_trabajador.Nombre == "")
                        {
                            conZupla.InsertarTrabajador(dvTrabajadores[i][0].ToString(),
                                                        dvTrabajadores[i][1].ToString(),
                                                        dvTrabajadores[i][2].ToString(),
                                                        dvTrabajadores[i][3].ToString(),
                                                        dvTrabajadores[i][4].ToString(),
                                                        dvTrabajadores[i][5].ToString(),
                                                        dvTrabajadores[i][6].ToString().Substring(6, 2) + "-" + dvTrabajadores[i][6].ToString().Substring(3, 2) + "-" + dvTrabajadores[i][6].ToString().Substring(0, 2),
                                                        dvTrabajadores[i][7].ToString() != "" ? Int32.Parse(dvTrabajadores[i][7].ToString()) : (int?)null,
                                                        dvTrabajadores[i][8].ToString() != "" ? Int32.Parse(dvTrabajadores[i][8].ToString()) : (int?)null);
                        }
                        else
                        {
                            if (_trabajador.Codigo != dvTrabajadores[i][0].ToString() ||
                               _trabajador.Cedula != dvTrabajadores[i][2].ToString() ||
                               _trabajador.Nombre != dvTrabajadores[i][1].ToString() ||
                               _trabajador.Departamento != dvTrabajadores[i][3].ToString() ||
                               _trabajador.Cargo != dvTrabajadores[i][4].ToString() ||
                               _trabajador.Clase != dvTrabajadores[i][5].ToString() ||
                               _trabajador.FechaIngreso != DateTime.Parse(dvTrabajadores[i][6].ToString()) ||
                               _trabajador.IdIbix.ToString() != dvTrabajadores[i][7].ToString() ||
                               _trabajador.IdHandPunch.ToString() != dvTrabajadores[i][8].ToString())
                            {
                                _trabajador.Codigo = dvTrabajadores[i][0].ToString();
                                _trabajador.Cedula = dvTrabajadores[i][2].ToString();
                                _trabajador.Nombre = dvTrabajadores[i][1].ToString();
                                _trabajador.Departamento = dvTrabajadores[i][3].ToString();
                                _trabajador.Cargo = dvTrabajadores[i][4].ToString();
                                _trabajador.Clase = dvTrabajadores[i][5].ToString();
                                _trabajador.FechaIngreso = DateTime.Parse(dvTrabajadores[i][6].ToString());
                                _trabajador.IdIbix = dvTrabajadores[i][7].ToString() != "" ? Int32.Parse(dvTrabajadores[i][7].ToString()) : (long?)null;
                                _trabajador.IdHandPunch = dvTrabajadores[i][8].ToString() != "" ? Int32.Parse(dvTrabajadores[i][8].ToString()) : (long?)null;

                                conZupla.ActualizarTrabajador(_trabajador);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        trabajdoresConError += cedula + " -- " + ex.Message + "\n";
                    }

                    try
                    {
                        conZupla.InsertarDepartamento(new rrhhDepartamento { Nombre = dvTrabajadores[i][3].ToString() });
                    }
                    catch
                    {
                    }
                }
            }
        }

        if (trabajdoresConError != "")
            txtError.Text = trabajdoresConError;
    }
}