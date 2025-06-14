using Datos;
using Datos.Compras;
using Datos.General;
using Datos.Inventario;
using Dominio.Compras;
using Dominio.General;
using Dominio.Inventario;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Compras_Evaluaciones_GenerarResumenDeEvaluaciones : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);
    List<comProveedor> _proveedores = new List<comProveedor>();
    List<comGrupoProveedor> _gruposProveedor = new List<comGrupoProveedor>();
    List<comProveedorTipoProveedor> _proveedorTiposProveedor = new List<comProveedorTipoProveedor>();

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Generar evaluaciones para el período" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ComEvaluaciones.Substring(0, 1) == "1")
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

        _proveedores = MetodosProveedor.ObtenerActivos(conZupla).Where(prov => prov.Critico).ToList();
        _gruposProveedor = MetodosGrupoProveedor.ObtenerTodos(conZupla);
        _proveedorTiposProveedor = MetodosProveedorTipoProveedor.ObtenerTodos(conZupla);

        if (!IsPostBack)
        {
            DateTime _hoy = DateTime.Today;

            //CultureInfo cultureInfo = Thread.CurrentThread.CurrentCulture;
            CultureInfo cultureInfo = new CultureInfo("es-VE", true);
            TextInfo textInfo = cultureInfo.TextInfo;

            //txtDesde.Text = textInfo.ToTitleCase(_hoy.ToString("MMMM yyyy"));
            txtDesde.Text = "Septiembre " + (_hoy.Year - 1).ToString();
            txtHasta.Text = "Agosto " + _hoy.Year.ToString();

            txtDesde.ToolTip = "09-" + (_hoy.Year - 1).ToString();
            txtHasta.ToolTip = "08-" + _hoy.Year.ToString();

            //lblDesde.Text = "septiembre " + (_hoy.Year - 1).ToString();
            //lblHasta.Text = "agosto " + _hoy.Year.ToString();

            grvProveedores.DataSource = _proveedores.OrderBy(pro => pro.NombreProveedor);
            grvProveedores.DataBind();

            CargarHistorico();
        }
    }

    protected void btnGenerarEvaluaciones_Click(object sender, EventArgs e)
    {
        //// verifica si tiene permisos para guardar
        genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);
        if (_usuario != null && _usuario.ComHistoricoDeEvaluacion.Substring(1, 1) != "1")
        {
            lblInfo.Text = "No tiene permisos para realizar esta acción.";
            lblInfo.ForeColor = System.Drawing.Color.Red;
            return;
        }

        //DateTime _hoy = DateTime.Today;
        int _mesDesde = 0;
        switch (txtDesde.Text.Split(' ').ElementAt(0))
        {
            case "Enero": case "January": _mesDesde = 1; break;
            case "Febrero": case "February": _mesDesde = 2; break;
            case "Marzo": case "March": _mesDesde = 3; break;
            case "Abril": case "April": _mesDesde = 4; break;
            case "Mayo": case "May": _mesDesde = 5; break;
            case "Junio": case "June": _mesDesde = 6; break;
            case "Julio": case "July": _mesDesde = 7; break;
            case "Agosto": case "August": _mesDesde = 8; break;
            case "Septiembre": case "September": _mesDesde = 9; break;
            case "Octubre": case "October": _mesDesde = 10; break;
            case "Noviembre": case "Nobember": _mesDesde = 11; break;
            case "Diciembre": case "December": _mesDesde = 12; break;
            default: break;
        }
        int _mesHasta = 0;
        switch (txtHasta.Text.Split(' ').ElementAt(0))
        {
            case "Enero": case "January": _mesHasta = 1; break;
            case "Febrero": case "February": _mesHasta = 2; break;
            case "Marzo": case "March": _mesHasta = 3; break;
            case "Abril": case "April": _mesHasta = 4; break;
            case "Mayo": case "May": _mesHasta = 5; break;
            case "Junio": case "June": _mesHasta = 6; break;
            case "Julio": case "July": _mesHasta = 7; break;
            case "Agosto": case "August": _mesHasta = 8; break;
            case "Septiembre": case "September": _mesHasta = 9; break;
            case "Octubre": case "October": _mesHasta = 10; break;
            case "Noviembre": case "Nobember": _mesHasta = 11; break;
            case "Diciembre": case "December": _mesHasta = 12; break;
            default: break;
        }

        List<comTipoProveedor> _tiposProveedor = MetodosTipoProveedor.ObtenerTodos(conZupla);
        List<comAspecto> _aspectos = MetodosAspecto.ObtenerTodos(conZupla);
        List<comOrdenCompra> _ocs = MetodosOrdenCompra.BuscarOrdenesAprobadasPorRangoDeFecha(
            new DateTime(Int16.Parse(txtDesde.Text.Split(' ').ElementAt(1)), _mesDesde, 1), new DateTime(Int16.Parse(txtHasta.Text.Split(' ').ElementAt(1)), _mesHasta, DateTime.DaysInMonth(Int16.Parse(txtHasta.Text.Split(' ').ElementAt(1)), _mesHasta)), conZupla);
        List<comOrdenCompraDetalle> _detallesOCs = MetodosOrdenCompraDetalle.BuscarPorIdsOrdenCompra(_ocs.Select(oc => oc.Id).ToList(), conZupla);
        List<invArticulo> _articulos = MetodosArticulo.ObtenerTodos(conZupla);
        List<comEvaluacion> _evaluacionesPorOcs = MetodosEvaluacion.BuscarPorIdsOrdenCompra(_ocs.Select(oc => oc.Id).ToList(), conZupla);
            
        tblResumenDeEvaluaciones.Rows[0].Style.Add("border-bottom-style", "double");
        tblResumenDeEvaluaciones.Rows[0].Style.Add("border-bottom-width", "1px");

        //bool _sombrearLinea = true;
        List<string> _proveedoresSelecionados = new List<string>();
        foreach (GridViewRow _linea in grvProveedores.Rows)
        {
            if (((CheckBox)_linea.Cells[1].Controls[1]).Checked)
                _proveedoresSelecionados.Add(TraducirHTML(_linea.Cells[0].Text));
        }

        List<comHistoricoDeEvaluacion> _historicos = MetodosHistoricoDeEvaluacion.BuscarPorIdsProveedorTipoAno(_proveedores.Select(pro => pro.Id).ToList(), Int16.Parse(txtHasta.Text.Split(' ').ElementAt(1)), conZupla);

        foreach (comProveedor _proveedor in _proveedores.Where(prov => _proveedoresSelecionados.Contains(prov.NombreProveedor)).OrderBy(prov => prov.NombreProveedor)
            //.Where(prov => prov.NombreProveedor.Contains("Transuvenca"))
            )
        {
            if (!_ocs.Any(oc => oc.IdProveedor == _proveedor.Id))
            {
                _proveedor.Activo = false;
                _proveedor.Critico = false;
                MetodosProveedor.Actualizar(_proveedor, conZupla);
                continue;
            }
            else
            {
                _proveedor.Activo = true;
                MetodosProveedor.Actualizar(_proveedor, conZupla);
            }

            List<comOrdenCompra> _ocsParaProveedor = _ocs.Where(oc => oc.IdProveedor == _proveedor.Id).ToList();
            List<comOrdenCompraDetalle> _detallesOcsParaProveedor = _detallesOCs.Where(det => _ocsParaProveedor.Select(oc => oc.Id).Contains(det.IdOrdenCompra)).ToList();
            List<invArticulo> _articulosEnOcsParaProveedor = _articulos.Where(art => _detallesOcsParaProveedor.Any(det => det.IdArticulo == art.Id)).ToList();
            foreach (comProveedorTipoProveedor _proveedorTipo in _proveedorTiposProveedor.Where(proTip => proTip.IdProveedor == _proveedor.Id))
            {
                List<Tuple<int, int, decimal, decimal>> _aspectosEvaluados = new List<Tuple<int, int, decimal, decimal>>();

                //// aspectos en cada compra
                List<comEvaluacion> _evaluacionesPorProveedor = _evaluacionesPorOcs.Where(eva => eva.IdOrdenCompra.HasValue &&
                    _ocs.Where(oc => oc.IdProveedor == _proveedor.Id).Select(oc => oc.Id).Contains(eva.IdOrdenCompra.Value)).ToList();

                foreach (var _aspecto in _evaluacionesPorProveedor.GroupBy(eva => eva.IdAspecto))
                {
                    foreach (var _evaluacion in _aspecto)
                    {
                        //int _idTipoDeProveedor = _articulos.First(art => art.Id == _detallesOCs.First(det => det.NumeroItem == _evaluacion.NumeroItem && det.IdOrdenCompra == _evaluacion.IdOrdenCompra).IdArticulo).IdTipoProveedor.Value;
                        int _idTipoDeProveedor = _articulosEnOcsParaProveedor.First(art => art.Id == _detallesOCs.First(det => det.NumeroItem == _evaluacion.NumeroItem && det.IdOrdenCompra == _evaluacion.IdOrdenCompra).IdArticulo).IdTipoProveedor.Value;
                        int _idAspecto = _aspecto.Key;
                        decimal _calificacion = (decimal)_evaluacion.Calificacion;
                        decimal _pesoEspecifico = _evaluacion.PesoEspecifico;
                        decimal _pesoPonderado = _calificacion * _pesoEspecifico / (decimal)100;
                        _aspectosEvaluados.Add(new Tuple<int, int, decimal, decimal>(_idTipoDeProveedor, _idAspecto, _calificacion, _pesoPonderado));
                    }
                }

                List<Tuple<int, decimal>> _resultadosDeEvaluacionPorTipoDeProveedor = new List<Tuple<int, decimal>>();
                foreach (var _tipoDeProveedor in _aspectosEvaluados.GroupBy(asp => asp.Item1))
                {
                    List<Tuple<int, decimal>> _resumenDeAspectosPorTipoDeProveedor = new List<Tuple<int, decimal>>();
                    foreach (var _aspecto in _tipoDeProveedor.GroupBy(asp => asp.Item2))
                        _resumenDeAspectosPorTipoDeProveedor.Add(new Tuple<int, decimal>(_aspecto.Key, _aspecto.Sum(asp => asp.Item4) / (decimal)_aspecto.Count()));

                    _resultadosDeEvaluacionPorTipoDeProveedor.Add(new Tuple<int, decimal>(_tipoDeProveedor.Key, (decimal)_resumenDeAspectosPorTipoDeProveedor.Sum(asp => asp.Item2) / (decimal)5));
                }
                
                decimal _resultadoDeEvaluacion = _resultadosDeEvaluacionPorTipoDeProveedor.Count > 0 ?
                    (decimal)_resultadosDeEvaluacionPorTipoDeProveedor.Sum(asp => asp.Item2) / (decimal)_resultadosDeEvaluacionPorTipoDeProveedor.Count :
                    0;

                if (_resultadoDeEvaluacion > 0)
                {
                    comHistoricoDeEvaluacion _historico = _historicos.FirstOrDefault(his => his.IdProveedor == _proveedor.Id && his.IdTipoProveedor == _proveedorTipo.IdGrupoProveedor && his.Ano == Int16.Parse(txtHasta.Text.Split(' ').ElementAt(1)));
                    if (_historico == null)
                    {
                        int _idProveedor = _proveedor.Id;
                        int _idTipoProveedor = _proveedorTipo.IdGrupoProveedor;
                        int _ano = Int16.Parse(txtHasta.Text.Split(' ').ElementAt(1));
                        MetodosHistoricoDeEvaluacion.Insertar(new comHistoricoDeEvaluacion { IdProveedor = _idProveedor, IdTipoProveedor = _proveedorTipo.IdGrupoProveedor, Ano = _ano, Evaluacion = Math.Round(_resultadoDeEvaluacion * (decimal)100, 2) }, conZupla, false);
                    }
                    else
                    {
                        _historico.Evaluacion = Math.Round(_resultadoDeEvaluacion * (decimal)100, 2);
                        MetodosHistoricoDeEvaluacion.Actualizar(_historico, conZupla, false);
                    }
                }
                //lblInfo.Text += string.Format("{0} -- {1} -- {2:n2} %", _proveedor.NombreProveedor, _gruposProveedor.Where(grup => grup.Id == _proveedorTipo.IdGrupoProveedor).First().CodigoGrupoProveedor, (decimal)_resumenDeAspectos.Sum(asp => asp.Item2) * (decimal)100 / (decimal)5);
            }
        }
        CargarHistorico();
    }

    protected void chkProveedores_CheckedChanged(object sender, EventArgs e)
    {
        foreach (GridViewRow _linea in grvProveedores.Rows)
        {
            ((CheckBox)_linea.Cells[1].Controls[1]).Checked = ((CheckBox)sender).Checked;
        }
    }

    private void CargarHistorico()
    {
        bool _sombrearLinea = false;
        List<string> _proveedoresSelecionados = new List<string>();
        foreach (GridViewRow _linea in grvProveedores.Rows)
        {
            if (((CheckBox)_linea.Cells[1].Controls[1]).Checked)
                _proveedoresSelecionados.Add(TraducirHTML(_linea.Cells[0].Text));
        }

        List<comHistoricoDeEvaluacion> _historicos = MetodosHistoricoDeEvaluacion.BuscarPorAno(Int16.Parse(txtHasta.Text.Split(' ').ElementAt(1)), conZupla);
        List<comProveedor> _proveedoresEvaluados = _proveedores.Where(pro => _proveedoresSelecionados.Contains(pro.NombreProveedor)).OrderBy(pro => pro.NombreProveedor).ToList();
        foreach (comProveedor _proveedor in _proveedoresEvaluados)
        {
            if (!_historicos.Any(his => his.IdProveedor == _proveedor.Id))
                continue;

            foreach (comHistoricoDeEvaluacion _historico in _historicos.Where(his => his.IdProveedor == _proveedor.Id))
            {
                TableRow _tr = new TableRow { BackColor = _sombrearLinea ? Color.LightGray : Color.Transparent };
                _tr.Cells.AddRange(new TableCell[]
                {
                    new TableCell { Text = _proveedores.First(pro => pro.Id == _historico.IdProveedor).NombreProveedor.ToUpper(), HorizontalAlign = HorizontalAlign.Left },
                    new TableCell { Text = _gruposProveedor.Where(grup => grup.Id == _historico.IdTipoProveedor).First().CodigoGrupoProveedor },
                    new TableCell { Text = string.Format("{0:n2} %", _historico.Evaluacion), HorizontalAlign = HorizontalAlign.Right }
                });
                tblResumenDeEvaluaciones.Rows.Add(_tr);

                _sombrearLinea = !_sombrearLinea;
            }
        }
    }

    private string TraducirHTML(string pCadena)
    {
        string res = "";
        if (pCadena.IndexOf("&#225;") > 0)
            res = pCadena.Replace("&#225;", "á");
        else if (pCadena.IndexOf("&#233;") > 0)
            res = pCadena.Replace("&#233;", "é");
        else if (pCadena.IndexOf("&#237;") > 0)
            res = pCadena.Replace("&#237;", "í");
        else if (pCadena.IndexOf("&#243;") > 0)
            res = pCadena.Replace("&#243;", "ó");
        else if (pCadena.IndexOf("&#250;") > 0)
            res = pCadena.Replace("&#250;", "ú");
        else if (pCadena.IndexOf("&#211;") > 0)
            res = pCadena.Replace("&#211;", "Ó");
        else if (pCadena.IndexOf("&#211;") > 0)
            res = pCadena.Replace("&#211;", "Ó");
        else if (pCadena.IndexOf("&#205;") > 0)
            res = pCadena.Replace("&#205;", "Í");
        else if (pCadena.IndexOf("&#211;") > 0)
            res = pCadena.Replace("&#211;", "Ó");
        else if (pCadena.IndexOf("&#211;") > 0)
            res = pCadena.Replace("&#211;", "Ó");
        else if (pCadena.IndexOf("&#209;") > 0)
            res = pCadena.Replace("&#209;", "Ñ");
        else if (pCadena.IndexOf("&#241;") > 0)
            res = pCadena.Replace("&#241;", "ñ");
        else
            res = pCadena;

        if (res.IndexOf("&#") > 0)
            res = TraducirHTML(res);

        return res;
    }
}