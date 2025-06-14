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

public partial class SGC_Procesos_Proceso : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    public object Indicadores { get; private set; }

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SGC";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Sistema de Gestión de la Calidad" });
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

        CargarDocumentos(Request.QueryString.GetValues(0).ElementAt(0));
        EscribirElNivelActual(Request.QueryString.GetValues(0).ElementAt(0));

        if (!Page.IsPostBack)
        {
            
        }
    }

    private void EscribirElNivelActual(string p)
    {
        
    }

    private void CargarDocumentos(string pDepartamento)
    {
        CargarFicha(pDepartamento);
        if (pDepartamento == "POLIESTIRENO" || pDepartamento == "POLIPROPILENO" || pDepartamento == "POLIPROPILENO 2")
            CargarManualDeLaCalidad(pDepartamento);
        
        CargarProcedimientos(pDepartamento);
        CargarInstruccionesDeTrabajo(pDepartamento);
        CargarFormularios(pDepartamento);
        CargarAnexos(pDepartamento);
        CargarDescripcionesDeCargo(pDepartamento);
        CargarLMDs(pDepartamento);
        CargarIndicadores(pDepartamento);
        //CargarRegistros(pDepartamento);

        if(pDepartamento == "CALIDAD" || pDepartamento == "SHA")
            CargarPSST(pDepartamento);
        else if(pDepartamento == "MERCADEO Y VENTAS")
            CargarGuiasDeUsuario(pDepartamento);
    }

    private void CargarGuiasDeUsuario(string pDepartamento)
    {
        try
        {
            int _col = 0;
            int _fila = 1;
            FileInfo[] _guias = new DirectoryInfo(@"\\dc\departamentos$\Gestion_Calidad\17. GUIAS DE USUARIO (VENTOR)\").GetFiles();
            if (_guias.Count() == 0)
                return;

            Table tblGuias = new Table { };
            foreach (FileInfo _guia in _guias)
            {
                if (_guia.Name.Contains("Thum"))
                    continue;

                _col += 1;
                //// si pasamo a otra fila se crea una nueva
                if (tblGuias.Rows.Count < _fila)
                    tblGuias.Rows.Add(new TableRow { });

                //// agrega una nueva celda para el documento
                string icon = "";
                if (_guia.Name.Contains(".pdf"))
                    icon = "~/Images/PDFIcon.gif";
                else if (_guia.Name.Contains(".doc"))
                    icon = "~/Images/WordIcon.gif";
                else if (_guia.Name.Contains(".xls"))
                    icon = "~/Images/ExcelIcon.gif";
                else if (_guia.Name.Contains(".ppt"))
                    icon = "~/Images/PowerPointIcon.gif";
                tblGuias.Rows[_fila - 1].Cells.Add(new TableCell { Width = 200 });
                tblGuias.Rows[_fila - 1].Cells[_col - 1].Style.Add("text-align", "center");
                tblGuias.Rows[_fila - 1].Cells[_col - 1].Style.Add("vertical-align", "top");
                tblGuias.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new Image { ImageUrl = icon });
                tblGuias.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new LiteralControl("<br />"));

                LinkButton btnGuia = new LinkButton { Text = _guia.Name, CommandArgument = @"17. GUIAS DE USUARIO (VENTOR)\" };
                btnGuia.Click += btnDocumento_Click;
                btnGuia.Font.Size = new FontUnit(8);
                tblGuias.Rows[_fila - 1].Cells[_col - 1].Controls.Add(btnGuia);

                //// verifica si saltamos la fila y resetea la columna
                if (_col == 4)
                {
                    _fila += 1;
                    _col = 0;
                }
            }
            tabGuiasDeUsuario.Controls.Add(tblGuias);
            tabGuiasDeUsuario.Visible = true;
        }
        catch { };
    }

    private void CargarPSST(string pDepartamento)
    {
        try
        {
            int _col = 0;
            int _fila = 1;
            FileInfo[] _pssts = new DirectoryInfo(@"\\dc\departamentos$\Gestion_Calidad\15. PROGRAMA DE SEGURIDAD Y SALUD EN EL TRABAJO\").GetFiles();
            if (_pssts.Count() == 0)
                return;

            Table tblPSSTs = new Table { };
            foreach (FileInfo _psst in _pssts)
            {
                if (_psst.Name.Contains("Thum"))
                    continue;

                _col += 1;
                //// si pasamo a otra fila se crea una nueva
                if (tblPSSTs.Rows.Count < _fila)
                    tblPSSTs.Rows.Add(new TableRow { });

                //// agrega una nueva celda para el documento
                string icon = "";
                if (_psst.Name.Contains(".pdf"))
                    icon = "~/Images/PDFIcon.gif";
                else if (_psst.Name.Contains(".doc"))
                    icon = "~/Images/WordIcon.gif";
                else if (_psst.Name.Contains(".xls"))
                    icon = "~/Images/ExcelIcon.gif";
                else if (_psst.Name.Contains(".ppt"))
                    icon = "~/Images/PowerPointIcon.gif";
                tblPSSTs.Rows[_fila - 1].Cells.Add(new TableCell { Width = 200 });
                tblPSSTs.Rows[_fila - 1].Cells[_col - 1].Style.Add("text-align", "center");
                tblPSSTs.Rows[_fila - 1].Cells[_col - 1].Style.Add("vertical-align", "top");
                tblPSSTs.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new Image { ImageUrl = icon });
                tblPSSTs.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new LiteralControl("<br />"));

                LinkButton btnPSST = new LinkButton { Text = _psst.Name, CommandArgument = @"15. PROGRAMA DE SEGURIDAD Y SALUD EN EL TRABAJO\" };
                btnPSST.Click += btnDocumento_Click;
                btnPSST.Font.Size = new FontUnit(8);
                tblPSSTs.Rows[_fila - 1].Cells[_col - 1].Controls.Add(btnPSST);

                //// verifica si saltamos la fila y resetea la columna
                if (_col == 4)
                {
                    _fila += 1;
                    _col = 0;
                }
            }
            tabPSST.Controls.Add(tblPSSTs);
            tabPSST.Visible = true;
        }
        catch { };
    }

    private void CargarIndicadores(string pDepartamento)
    {
        try
        {
            int _col = 0;
            int _fila = 1;
            FileInfo[] _indicadores = new DirectoryInfo(@"\\dc\departamentos$\Gestion_Calidad\19. FICHAS DE INDICADORES\" + pDepartamento).GetFiles();
            if (_indicadores.Count() == 0)
                return;

            Table tblIndicadores = new Table { };
            foreach (FileInfo _indicador in _indicadores)
            {
                if (_indicador.Name.Contains("Thum"))
                    continue;

                _col += 1;
                //// si pasamo a otra fila se crea una nueva
                if (tblIndicadores.Rows.Count < _fila)
                    tblIndicadores.Rows.Add(new TableRow { });

                //// agrega una nueva celda para el documento
                string icon = "";
                if (_indicador.Name.Contains(".pdf"))
                    icon = "~/Images/PDFIcon.gif";
                else if (_indicador.Name.Contains(".doc"))
                    icon = "~/Images/WordIcon.gif";
                else if (_indicador.Name.Contains(".xls"))
                    icon = "~/Images/ExcelIcon.gif";
                else if (_indicador.Name.Contains(".ppt"))
                    icon = "~/Images/PowerPointIcon.gif";
                tblIndicadores.Rows[_fila - 1].Cells.Add(new TableCell { Width = 235 });
                tblIndicadores.Rows[_fila - 1].Cells[_col - 1].Style.Add("text-align", "center");
                tblIndicadores.Rows[_fila - 1].Cells[_col - 1].Style.Add("vertical-align", "top");
                tblIndicadores.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new Image { ImageUrl = icon });
                tblIndicadores.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new LiteralControl("<br />"));

                LinkButton btnIndicador = new LinkButton { Text = _indicador.Name, CommandArgument = @"19. FICHAS DE INDICADORES\" };
                btnIndicador.Click += btnDocumento_Click;
                btnIndicador.Font.Size = new FontUnit(8);
                tblIndicadores.Rows[_fila - 1].Cells[_col - 1].Controls.Add(btnIndicador);

                //// verifica si saltamos la fila y resetea la columna
                if (_col == 4)
                {
                    _fila += 1;
                    _col = 0;
                }
            }
            tabIndicadores.Controls.Add(tblIndicadores);

            //// indicadores de procesos
            //this.Indicadores _indicadores = (this.Indicadores)LoadControl("~/SGC/Procesos/Indicadores.ascx");
            
        }
        catch { };
    }

    private void CargarLMDs(string pDepartamento)
    {
        try
        {
            string _departamento = "";
            switch (pDepartamento)
            {
                case "POLIESTIRENO":
                    //_departamento = "PS";
                    _departamento = pDepartamento;
                    break;
                case "POLIPROPILENO":
                    //_departamento = "PP";
                    _departamento = pDepartamento;
                    break;
                case "POLIPROPILENO 2":
                    //_departamento = "PP2";
                    _departamento = pDepartamento;
                    break;
                default:
                    _departamento = pDepartamento;
                    break;
            }

            int _col = 0;
            int _fila = 1;
            FileInfo[] _lMDs = new DirectoryInfo(@"\\dc\departamentos$\Gestion_Calidad\14. LISTA MAESTRA DE DOCUMENTOS\" + _departamento).GetFiles();
            if (_lMDs.Count() == 0)
                return;

            Table tblLMDs = new Table { };
            foreach (FileInfo _lMD in _lMDs)
            {
                if (_lMD.Name.Contains("Thum"))
                    continue;

                _col += 1;
                //// si pasamo a otra fila se crea una nueva
                if (tblLMDs.Rows.Count < _fila)
                    tblLMDs.Rows.Add(new TableRow { });

                //// agrega una nueva celda para el documento
                string icon = "";
                if (_lMD.Name.Contains(".pdf"))
                    icon = "~/Images/PDFIcon.gif";
                else if (_lMD.Name.Contains(".doc"))
                    icon = "~/Images/WordIcon.gif";
                else if (_lMD.Name.Contains(".xls"))
                    icon = "~/Images/ExcelIcon.gif";
                else if (_lMD.Name.Contains(".ppt"))
                    icon = "~/Images/PowerPointIcon.gif";
                tblLMDs.Rows[_fila - 1].Cells.Add(new TableCell { Width = 235 });
                tblLMDs.Rows[_fila - 1].Cells[_col - 1].Style.Add("text-align", "center");
                tblLMDs.Rows[_fila - 1].Cells[_col - 1].Style.Add("vertical-align", "top");
                tblLMDs.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new Image { ImageUrl = icon });
                tblLMDs.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new LiteralControl("<br />"));

                LinkButton btnLMD = new LinkButton { Text = _lMD.Name, CommandArgument = @"14. LISTA MAESTRA DE DOCUMENTOS\" };
                btnLMD.Click += btnDocumento_Click;
                btnLMD.Font.Size = new FontUnit(8);
                tblLMDs.Rows[_fila - 1].Cells[_col - 1].Controls.Add(btnLMD);

                //// verifica si saltamos la fila y resetea la columna
                if (_col == 4)
                {
                    _fila += 1;
                    _col = 0;
                }
            }
            pnlLMD.Controls.Add(tblLMDs);
        }
        catch { };
    }

    private void CargarDescripcionesDeCargo(string pDepartamento)
    {
        try
        {
            pDepartamento = pDepartamento == "DIRECCION" ? "GERENCIA GENERAL" : pDepartamento;
            int _col = 0;
            int _fila = 1;
            string _path = "";
            string _commandArgument = "";
            if (new string[] { "ADMINISTRACION", "GERENCIA GENERAL", "MERCADEO Y VENTAS", "OPERACIONES", "RRHH", "CALIDAD", "ALMACEN" }.Contains(pDepartamento))
            {
                _path = @"\\dc\Departamentos$\Gestion_Calidad\16. DESCRIPCIONES DE CARGO\";
                _commandArgument = @"16. DESCRIPCIONES DE CARGO\";
            }
            else if (new string[] { "ALMACEN" }.Contains(pDepartamento))
            {
                _path = @"\\dc\Departamentos$\Gestion_Calidad\16. DESCRIPCIONES DE CARGO\OPERACIONES\";
                _commandArgument = @"16. DESCRIPCIONES DE CARGO\ADMINISTRACION\";
            }
            else if (new string[] { "COMPRAS", "MANTENIMIENTO", "POLIESTIRENO", "POLIPROPILENO", "POLIPROPILENO 2", "SISTEMAS" }.Contains(pDepartamento))
            {
                _path = @"\\dc\Departamentos$\Gestion_Calidad\16. DESCRIPCIONES DE CARGO\OPERACIONES\";
                _commandArgument = @"16. DESCRIPCIONES DE CARGO\OPERACIONES\";
            }
            else if (new string[] { "SHA" }.Contains(pDepartamento))
            {
                _path = @"\\dc\Departamentos$\Gestion_Calidad\16. DESCRIPCIONES DE CARGO\";
                _commandArgument = @"16. DESCRIPCIONES DE CARGO\GERENCIA GENERAL\";
            }
            
            FileInfo[] _descripcionesDeCargo = null;
            switch (pDepartamento)
            {
                case "CALIDAD": case "SHA":
                    _descripcionesDeCargo = new DirectoryInfo(_path + "GERENCIA GENERAL").GetFiles();
                    break;
                case "ALMACEN": case "ADMINISTRACION":
                    _descripcionesDeCargo = new DirectoryInfo(_path + "ADMINISTRACIÓN").GetFiles();
                    break;
                default:
                    _descripcionesDeCargo = new DirectoryInfo(_path + pDepartamento).GetFiles();
                    break;
            }
            
            if (_descripcionesDeCargo.Count() == 0)
                return;

            Table tblDescripcionesDeCargo = new Table { };
            if (pDepartamento == "CALIDAD" || pDepartamento == "SHA")
                _descripcionesDeCargo = _descripcionesDeCargo.Where(des => des.Name.Contains("SHA")).ToArray();
            else if (pDepartamento == "ALMACEN")
                _descripcionesDeCargo = _descripcionesDeCargo.Where(des => des.Name.Contains("ALMACEN")).ToArray();
            else if (pDepartamento == "ADMINISTRACION")
                _descripcionesDeCargo = _descripcionesDeCargo.Where(des => !des.Name.Contains("ALMACEN")).ToArray();
            foreach (FileInfo _descripcionDeCargo in _descripcionesDeCargo)
            {
                if (_descripcionDeCargo.Name.Contains("Thum"))
                    continue;

                _col += 1;
                //// si pasamo a otra fila se crea una nueva
                if (tblDescripcionesDeCargo.Rows.Count < _fila)
                    tblDescripcionesDeCargo.Rows.Add(new TableRow { });

                //// agrega una nueva celda para el documento
                string icon = "";
                if (_descripcionDeCargo.Name.Contains(".pdf"))
                    icon = "~/Images/PDFIcon.gif";
                else if (_descripcionDeCargo.Name.Contains(".doc"))
                    icon = "~/Images/WordIcon.gif";
                else if (_descripcionDeCargo.Name.Contains(".xls"))
                    icon = "~/Images/ExcelIcon.gif";
                else if (_descripcionDeCargo.Name.Contains(".ppt"))
                    icon = "~/Images/PowerPointIcon.gif";
                tblDescripcionesDeCargo.Rows[_fila - 1].Cells.Add(new TableCell { Width = 235 });
                tblDescripcionesDeCargo.Rows[_fila - 1].Cells[_col - 1].Style.Add("text-align", "center");
                tblDescripcionesDeCargo.Rows[_fila - 1].Cells[_col - 1].Style.Add("vertical-align", "top");
                tblDescripcionesDeCargo.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new Image { ImageUrl = icon });
                tblDescripcionesDeCargo.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new LiteralControl("<br />"));

                LinkButton btnFormulario = new LinkButton { Text = _descripcionDeCargo.Name, CommandArgument = _commandArgument };
                btnFormulario.Click += btnDocumento_Click;
                btnFormulario.Font.Size = new FontUnit(8);
                tblDescripcionesDeCargo.Rows[_fila - 1].Cells[_col - 1].Controls.Add(btnFormulario);

                //// verifica si saltamos la fila y resetea la columna
                if (_col == 4)
                {
                    _fila += 1;
                    _col = 0;
                }
            }
            pnlDescripcionesDeCargo.Controls.Add(tblDescripcionesDeCargo);
        }
        catch { };
    }

    private void CargarRegistros(string pDepartamento)
    {
        throw new NotImplementedException();
    }

    private void CargarAnexos(string pDepartamento)
    {
        try
        {
            int _col = 0;
            int _fila = 1;
            FileInfo[] _anexos = new DirectoryInfo(@"\\dc\departamentos$\Gestion_Calidad\12. ANEXOS\" + pDepartamento).GetFiles();
            if (_anexos.Count() == 0)
                return;

            Table tblAnexos = new Table { };
            foreach (FileInfo _anexo in _anexos)
            {
                if (_anexo.Name.Contains("Thum"))
                    continue;

                _col += 1;
                //// si pasamo a otra fila se crea una nueva
                if (tblAnexos.Rows.Count < _fila)
                    tblAnexos.Rows.Add(new TableRow { });

                //// agrega una nueva celda para el documento
                string icon = "";
                if (_anexo.Name.Contains(".pdf"))
                    icon = "~/Images/PDFIcon.gif";
                else if (_anexo.Name.Contains(".doc"))
                    icon = "~/Images/WordIcon.gif";
                else if (_anexo.Name.Contains(".xls"))
                    icon = "~/Images/ExcelIcon.gif";
                else if (_anexo.Name.Contains(".ppt"))
                    icon = "~/Images/PowerPointIcon.gif";
                tblAnexos.Rows[_fila - 1].Cells.Add(new TableCell { Width = 235 });
                tblAnexos.Rows[_fila - 1].Cells[_col - 1].Style.Add("text-align", "center");
                tblAnexos.Rows[_fila - 1].Cells[_col - 1].Style.Add("vertical-align", "top");
                tblAnexos.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new Image { ImageUrl = icon });
                tblAnexos.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new LiteralControl("<br />"));

                LinkButton btnAnexo = new LinkButton { Text = _anexo.Name, CommandArgument = @"12. ANEXOS\" };
                btnAnexo.Click += btnDocumento_Click;
                btnAnexo.Font.Size = new FontUnit(8);
                tblAnexos.Rows[_fila - 1].Cells[_col - 1].Controls.Add(btnAnexo);

                //// verifica si saltamos la fila y resetea la columna
                if (_col == 4)
                {
                    _fila += 1;
                    _col = 0;
                }
            }
            pnlAnexos.Controls.Add(tblAnexos);
        }
        catch { };
    }

    private void CargarFormularios(string pDepartamento)
    {
        try
        {
            int _col = 0;
            int _fila = 1;
            FileInfo[] _formularios = new DirectoryInfo(@"\\dc\departamentos$\Gestion_Calidad\11. FORMULARIOS\" + pDepartamento).GetFiles();
            if (_formularios.Count() == 0)
                return;

            Table tblFormularios = new Table { };
            foreach (FileInfo _formulario in _formularios)
            {
                if (_formulario.Name.Contains("Thum"))
                    continue;

                _col += 1;
                //// si pasamo a otra fila se crea una nueva
                if (tblFormularios.Rows.Count < _fila)
                    tblFormularios.Rows.Add(new TableRow { });

                //// agrega una nueva celda para el documento
                string icon = "";
                if (_formulario.Name.Contains(".pdf"))
                    icon = "~/Images/PDFIcon.gif";
                else if (_formulario.Name.Contains(".doc"))
                    icon = "~/Images/WordIcon.gif";
                else if (_formulario.Name.Contains(".xls"))
                    icon = "~/Images/ExcelIcon.gif";
                else if (_formulario.Name.Contains(".ppt"))
                    icon = "~/Images/PowerPointIcon.gif";
                tblFormularios.Rows[_fila - 1].Cells.Add(new TableCell { Width = 235 });
                tblFormularios.Rows[_fila - 1].Cells[_col - 1].Style.Add("text-align", "center");
                tblFormularios.Rows[_fila - 1].Cells[_col - 1].Style.Add("vertical-align", "top");
                tblFormularios.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new Image { ImageUrl = icon });
                tblFormularios.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new LiteralControl("<br />"));

                LinkButton btnFormulario = new LinkButton { Text = _formulario.Name, CommandArgument = @"11. FORMULARIOS\" };
                btnFormulario.Click += btnDocumento_Click;
                btnFormulario.Font.Size = new FontUnit(8);
                tblFormularios.Rows[_fila - 1].Cells[_col - 1].Controls.Add(btnFormulario);

                //// verifica si saltamos la fila y resetea la columna
                if (_col == 4)
                {
                    _fila += 1;
                    _col = 0;
                }
            }
            pnlFormularios.Controls.Add(tblFormularios);
        }
        catch (Exception ex) { };
    }

    private void CargarInstruccionesDeTrabajo(string pDepartamento)
    {
        try
        {
            int _col = 0;
            int _fila = 1;
            FileInfo[] _instruccionesDeTrabajo = new DirectoryInfo(@"\\dc\departamentos$\Gestion_Calidad\10. INSTRUCCIONES DE TRABAJO\" + pDepartamento).GetFiles();
            if (_instruccionesDeTrabajo.Count() == 0)
                return;

            Table tblInstruccionesDeTrabajo = new Table { };
            foreach (FileInfo _instruccionDeTrabajo in _instruccionesDeTrabajo)
            {
                if (_instruccionDeTrabajo.Name.Contains("Thum"))
                    continue;

                _col += 1;
                //// si pasamo a otra fila se crea una nueva
                if (tblInstruccionesDeTrabajo.Rows.Count < _fila)
                    tblInstruccionesDeTrabajo.Rows.Add(new TableRow { });

                //// agrega una nueva celda para el documento
                string icon = "";
                if (_instruccionDeTrabajo.Name.Contains(".pdf"))
                    icon = "~/Images/PDFIcon.gif";
                else if (_instruccionDeTrabajo.Name.Contains(".doc"))
                    icon = "~/Images/WordIcon.gif";
                else if (_instruccionDeTrabajo.Name.Contains(".xls"))
                    icon = "~/Images/ExcelIcon.gif";
                else if (_instruccionDeTrabajo.Name.Contains(".ppt"))
                    icon = "~/Images/PowerPointIcon.gif";
                tblInstruccionesDeTrabajo.Rows[_fila - 1].Cells.Add(new TableCell { Width = 235 });
                tblInstruccionesDeTrabajo.Rows[_fila - 1].Cells[_col - 1].Style.Add("text-align", "center");
                tblInstruccionesDeTrabajo.Rows[_fila - 1].Cells[_col - 1].Style.Add("vertical-align", "top");
                tblInstruccionesDeTrabajo.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new Image { ImageUrl = icon });
                tblInstruccionesDeTrabajo.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new LiteralControl("<br />"));

                LinkButton btnFormulario = new LinkButton { Text = _instruccionDeTrabajo.Name, CommandArgument = @"10. INSTRUCCIONES DE TRABAJO\" };
                btnFormulario.Click += btnDocumento_Click;
                btnFormulario.Font.Size = new FontUnit(8);
                tblInstruccionesDeTrabajo.Rows[_fila - 1].Cells[_col - 1].Controls.Add(btnFormulario);

                //// verifica si saltamos la fila y resetea la columna
                if (_col == 4)
                {
                    _fila += 1;
                    _col = 0;
                }
            }
            pnlInstruccionesDeTrabajo.Controls.Add(tblInstruccionesDeTrabajo);
        }
        catch { };
    }

    private void CargarProcedimientos(string pDepartamento)
    {
        //foreach (FileInfo _procedimiento in new DirectoryInfo(@"\\dc\departamentos$\Gestion_Calidad\9. PROCEDIMIENTOS\" + pDepartamento).GetFiles())
        //{
        //    if (_procedimiento.Name.Contains("Thum"))
        //        continue;

        //    tabProcedimientos.Controls.Add(new LiteralControl { Text = "<br />" });
        //    LinkButton btnProcedimiento = new LinkButton { Text = _procedimiento.Name, CommandArgument = @"9. PROCEDIMIENTOS\" };
        //    btnProcedimiento.Click += btnDocumento_Click;
        //    btnProcedimiento.Font.Size = new FontUnit(8);
        //    tabProcedimientos.Controls.Add(btnProcedimiento);
        //    tabProcedimientos.Height = new Unit(400);
        //    tabProcedimientos.Width = new Unit(750);
        //}

        try
        {
            int _col = 0;
            int _fila = 1;
            FileInfo[] _procedimientos = new DirectoryInfo(@"\\dc\departamentos$\Gestion_Calidad\9. PROCEDIMIENTOS\" + pDepartamento).GetFiles();
            if (_procedimientos.Count() == 0)
                return;

            Table tblProcedimientos = new Table { };
            foreach (FileInfo _procedimiento in _procedimientos)
            {
                if (_procedimiento.Name.Contains("Thum"))
                    continue;

                _col += 1;
                //// si pasamo a otra fila se crea una nueva
                if (tblProcedimientos.Rows.Count < _fila)
                    tblProcedimientos.Rows.Add(new TableRow { });

                //// agrega una nueva celda para el documento
                string icon = "";
                if (_procedimiento.Name.Contains(".pdf"))
                    icon = "~/Images/PDFIcon.gif";
                else if (_procedimiento.Name.Contains(".doc"))
                    icon = "~/Images/WordIcon.gif";
                else if (_procedimiento.Name.Contains(".xls"))
                    icon = "~/Images/ExcelIcon.gif";
                else if (_procedimiento.Name.Contains(".ppt"))
                    icon = "~/Images/PowerPointIcon.gif";
                tblProcedimientos.Rows[_fila - 1].Cells.Add(new TableCell { Width = 235 });
                tblProcedimientos.Rows[_fila - 1].Cells[_col - 1].Style.Add("text-align", "center");
                tblProcedimientos.Rows[_fila - 1].Cells[_col - 1].Style.Add("vertical-align", "top");
                tblProcedimientos.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new Image { ImageUrl = icon });
                tblProcedimientos.Rows[_fila - 1].Cells[_col - 1].Controls.Add(new LiteralControl("<br />"));

                LinkButton btnFormulario = new LinkButton { Text = _procedimiento.Name, CommandArgument = @"9. PROCEDIMIENTOS\" };
                btnFormulario.Click += btnDocumento_Click;
                btnFormulario.Font.Size = new FontUnit(8);
                tblProcedimientos.Rows[_fila - 1].Cells[_col - 1].Controls.Add(btnFormulario);

                //// verifica si saltamos la fila y resetea la columna
                if (_col == 4)
                {
                    _fila += 1;
                    _col = 0;
                }
            }
            pnlProcedimientos.Controls.Add(tblProcedimientos);
        }
        catch { };
    }

    private void CargarManualDeLaCalidad(string pDepartamento)
    {
        FileInfo[] _objetos = null;
        switch (pDepartamento)
        {
            case "POLIESTIRENO":
                _objetos = new DirectoryInfo(@"\\dc\departamentos$\Gestion_Calidad\8. PLANES DE LA CALIDAD\" + pDepartamento).GetFiles();
                break;
            case "POLIPROPILENO":
                _objetos = new DirectoryInfo(@"\\dc\departamentos$\Gestion_Calidad\8. PLANES DE LA CALIDAD\" + pDepartamento).GetFiles();
                break;
            case "POLIPROPILENO 2":
                _objetos = new DirectoryInfo(@"\\dc\departamentos$\Gestion_Calidad\8. PLANES DE LA CALIDAD\" + pDepartamento).GetFiles();
                break;
        }

        tcManualDeLaCalidad.Controls.Add(new ShowPdf
        {
            FilePath = ("https://" +
                       Request.Url.Host +
                       (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") +
                       //"/Intranet/Q/8. PLANES DE LA CALIDAD/PLANES  DE LA CALIDAD/" + pDepartamento + "/" +
                       "/Intranet/Q/8. PLANES DE LA CALIDAD/" + pDepartamento + "/" +
                       _objetos.Where(obj => obj.Name.Contains("PC-")).Select(obj => obj.Name).First()).Replace(" ", "%20"),
            Width = new Unit(978),
            Height = new Unit(485)
        });
        tabManualDeLaCalidad.Visible = true;
    }

    private void CargarFicha(string pDepartamento)
    {
        string _departamento = "";
        switch (pDepartamento)
        {
            case "POLIESTIRENO":
                //_departamento = "PS";
                _departamento = "POLIESTIRENO";
                break;
            case "POLIPROPILENO":
                //_departamento = "PP";
                _departamento = "POLIPROPILENO";
                break;
            case "POLIPROPILENO 2":
                //_departamento = "PP2";
                _departamento = "POLIPROPILENO 2";
                break;
            default:
                _departamento = pDepartamento;
                break;
        }
        FileInfo[] _objetos = new DirectoryInfo(@"\\dc\departamentos$\Gestion_Calidad\4. MAPAS DE PROCESOS\CARACTERIZACIONES Y FICHA DE PROCESOS\" + _departamento).GetFiles();

        tcFichaDeProceso.Controls.Add(new ShowPdf
        {
            FilePath = ("https://" +
                       Request.Url.Host +
                       (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") +
                       "/Intranet/Q/4. MAPAS DE PROCESOS/CARACTERIZACIONES Y FICHA DE PROCESOS/" + _departamento + "/" +
                       _objetos.Where(obj => obj.Name.Contains("FP-")).Select(obj => obj.Name).First()).Replace(" ", "%20"),
            Width = new Unit(978),
            Height = new Unit(450)
        });

        tcCaracterizacionDeProceso.Controls.Add(new LinkButton { Text = "<br />" });

        LinkButton btnFormulario = new LinkButton { Text = _objetos.Where(obj => obj.Name.Contains("CP-")).Select(obj => obj.Name).First(), CommandArgument = @"4. MAPAS DE PROCESOS\CARACTERIZACIONES Y FICHA DE PROCESOS\" }; //(pDepartamento == "POLIESTIRENO" ? @"PS\" : (pDepartamento == "POLIPROPILENO" ? @"PP\" : (pDepartamento == "POLIESTIRENO II" ? @"PP2\" : ""))) };
        btnFormulario.Click += btnDocumento_Click;
        btnFormulario.Font.Size = new FontUnit(8);
        tcCaracterizacionDeProceso.Controls.Add(btnFormulario);
    }

    void btnDocumento_Click(object sender, EventArgs e)
    {
        LinkButton btnDocumento = (LinkButton)sender;
        string _departamento = Request.QueryString.GetValues(0).ElementAt(0);
        if (btnDocumento.CommandArgument.Contains("DESCRIPCIONES DE CARGO") && new string[] { "DIRECCION", "CALIDAD", "SHA" }.Contains(_departamento))
            _departamento = "GERENCIA GENERAL";
        if (btnDocumento.CommandArgument.Contains("DESCRIPCIONES DE CARGO") && new string[] { "ALMACEN" }.Contains(_departamento))
            _departamento = "ADMINISTRACION";

        try
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<iframe src=\\\\dc\\departamentos$\\Gestion_Calidad\\"
                      + btnDocumento.CommandArgument + _departamento + "\\" + btnDocumento.Text);

            sb.Append("width=81px; height=500px;");

            sb.Append("<View PDF: <a href=\\\\dc\\departamentos$\\Gestion_Calidad\\" + btnDocumento.CommandArgument +
                (btnDocumento.CommandArgument.Contains("PS") || btnDocumento.CommandArgument.Contains("PP") || btnDocumento.CommandArgument.Contains("PP2") ? _departamento : "") + "\\" + btnDocumento.Text + "</a></p>");

            sb.Append("</iframe>");

            //tcDocumento.Controls.Add(new LiteralControl(sb.ToString()));
            tcDocumento.Controls.Add(new ShowPdf
            {
                FilePath = ("https://" +
                           Request.Url.Host +
                           (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") +
                           "/Intranet/Q/" + btnDocumento.CommandArgument +
                           (btnDocumento.CommandArgument.Contains("PS") || btnDocumento.CommandArgument.Contains("PP") || btnDocumento.CommandArgument.Contains("PP2") ? "" : (btnDocumento.CommandArgument.Contains("DESCRIPCIONES DE CARGO") && _departamento == "ADMINISTRACION" ? "ADMINISTRACIÓN" : _departamento))
                           + "/" + btnDocumento.Text).Replace(" ", "%20"),
                Width = new Unit(978),
                Height = new Unit(600)
            });

            if(btnDocumento.Text.Contains("pdf"))
                modDocumento.Show();

            //Response.Redirect("https://" + Request.Url.Host + (Request.Url.Port != 80 ? ":" + Request.Url.Port.ToString() : "") +
            //  "/Intranet/SGC/DownloadFile.aspx?tar=" + btnDocumento.CommandArgument + _departamento + "\\" + btnDocumento.Text);
        }
        catch
        {


        }  // end try-catch
    }
}