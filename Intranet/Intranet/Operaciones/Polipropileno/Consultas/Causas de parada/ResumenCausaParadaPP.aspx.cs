using Datos;
using Datos.General;
using Datos.Produccion;
using Dominio.General;
using Dominio.Produccion;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Polipropileno_Consultas_Causas_de_parada_ResumenCausaParadaPP : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Resumen mensual de causas de parada en PP" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ConsultaPP.Substring(0, 1) == "1")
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
            txtAno.Text = hoy.Year.ToString();
            drpMes.SelectedIndex = hoy.Month - 1;
        }
        CrarTabsPorMaquinas();
        CargarResumen(0, tblResumenCausas);
        foreach (AjaxControlToolkit.TabPanel _tabPanel in tabsMaquinas.Tabs)
        {
            foreach (Control _ctrl in _tabPanel.Controls)
            {
                if (_ctrl is Table)
                {
                    CargarResumen(int.Parse(((Table)_ctrl).ToolTip), (Table)_ctrl);
                }
            }
        }
    }

    private void CrarTabsPorMaquinas()
    {
        List<proMaquina> _maquinasEnPP = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 4).ToList();
        foreach (proMaquina _maquina in _maquinasEnPP)
        {
            AjaxControlToolkit.TabPanel _tab = new AjaxControlToolkit.TabPanel { HeaderText = _maquina.Nombre, ToolTip = _maquina.Id.ToString() };
            Table tblMaquina = new Table { ID = "tbl" + _maquina.Nombre, ToolTip = _maquina.Id.ToString(), CellPadding = 0, CellSpacing = 0, HorizontalAlign = HorizontalAlign.Center };
            tblMaquina.Font.Size = new FontUnit(9);
            CrearCabeceraEnTablas(tblMaquina);
            _tab.Controls.Add(tblMaquina);
            tabsMaquinas.Tabs.Add(_tab);   
        }
    }

    private void CrearCabeceraEnTablas(Table pTbl)
    {
        TableRow tr = new TableRow { BackColor = Color.FromName("#c5be97") };
        tr.Cells.AddRange(new TableCell[] { new TableCell { Text = "Grupo", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                            new TableCell { Text = "Causas de parada", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                            new TableCell { Text = "Cajas afectadas", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                            new TableCell { Text = "%", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }});
        pTbl.Rows.Add(tr);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="pIdMaquina">Si se indica 0 se carga el resumen para todas las máquinas</param>
    /// <param name="pTable"></param>
    private void CargarResumen(int pIdMaquina, Table pTable)
    {
        List<int> _idsProduccion = new List<int>();
        if (pIdMaquina > 0)
            _idsProduccion = MetodosProduccion.BuscarPorMesPlanta((Mes)drpMes.SelectedIndex + 1, int.Parse(txtAno.Text), 4, conZupla).Where(pro => pro.IdMaquina == pIdMaquina).Select(pro => pro.Id).ToList();
        else
            _idsProduccion = MetodosProduccion.BuscarPorMesPlanta((Mes)drpMes.SelectedIndex + 1, int.Parse(txtAno.Text), 4, conZupla).Select(pro => pro.Id).ToList();
        if(_idsProduccion.Count == 0)
            return;

        int _totalCajasAfectadas = 0;
        List<proProduccionParada> _paradas = MetodosProduccionParada.BuscarCausasParadaPorIdsProduccion(_idsProduccion, conZupla);
        List<proCausaParada> _causas = MetodosCausaParada.ObtenerTodos(conZupla);
        List<proGrupoCausaParada> _grupoCausas = MetodosGrupoCausaParada.ObtenerTodos(conZupla);
        foreach (proGrupoCausaParada _grupo in _grupoCausas)
        {
            int _totalCajasAfectadasGrupo = 0;
            decimal _totalPorcentajeGrupo = 0;
            if(_causas.Count(cau => _paradas.Select(par => par.IdCausaParada).Contains(cau.Id) && cau.IdGrupo == _grupo.Id) == 0)
                continue;
            TableRow tr = new TableRow { };
            TableCell tcGrupo = new TableCell { Text = _grupo.CodigoGrupoCausaParada,
                                                BorderWidth = new Unit(1),
                                                RowSpan = _causas.Count(cau => _paradas.Select(par => par.IdCausaParada).Distinct().Contains(cau.Id) && cau.IdGrupo == _grupo.Id) };
            tr.Cells.Add(tcGrupo);
            List<TableRow> trs = new List<TableRow>();
            foreach (var _parada in _paradas.Where(par => _causas.Any(cau => cau.IdGrupo == _grupo.Id && cau.Id == par.IdCausaParada)).GroupBy(par => par.IdCausaParada))
            {
                TableCell tcCausa = new TableCell
                {
                    Text = _causas.Where(cau => cau.Id == _parada.Key).Select(cau => cau.CodigoCausaParada).Single().ToString(),
                    BorderWidth = new Unit(1)
                };

                //// Crea y linkButton para agregarlo a la celda
                LinkButton btnCajasAfectadas = new LinkButton
                {
                    Text = _parada.Sum(par => par.CajasAfectadas.Value).ToString(), 
                    ToolTip = _parada.Key.ToString(), 
                    CommandArgument = pIdMaquina.ToString(),
                    CommandName = tcCausa.Text
                };
                //if(pIdMaquina > 0)
                btnCajasAfectadas.Click += btnCajasAfectadas_Click;

                TableCell tcCajasAfectadas = new TableCell
                {
                    BorderWidth = new Unit(1),
                    HorizontalAlign = HorizontalAlign.Center
                };
                tcCajasAfectadas.Controls.Add(btnCajasAfectadas);
                TableCell tcPorcentaje = new TableCell
                {
                    //Text = string.Format("{0:p}", decimal.Parse(tcCajasAfectadas.Text) / _paradas.Sum(par => par.CajasAfectadas.Value)),
                    Text = string.Format("{0:p}", decimal.Parse(((LinkButton)tcCajasAfectadas.Controls[0]).Text) / _paradas.Sum(par => par.CajasAfectadas.Value)),
                    BorderWidth = new Unit(1),
                    HorizontalAlign = HorizontalAlign.Right
                };
                if (tr.Cells.Count == 1)
                {
                    tr.Cells.Add(tcCausa);
                    tr.Cells.Add(tcCajasAfectadas);
                    tr.Cells.Add(tcPorcentaje);
                }
                else
                {
                    TableRow trAux = new TableRow { };
                    trAux.Cells.Add(tcCausa);
                    trAux.Cells.Add(tcCajasAfectadas);
                    trAux.Cells.Add(tcPorcentaje);
                    trs.Add(trAux);
                }

                _totalCajasAfectadasGrupo += _parada.Sum(par => par.CajasAfectadas.Value);
                //_totalPorcentajeGrupo += decimal.Parse(tcCajasAfectadas.Text) / _paradas.Sum(par => par.CajasAfectadas.Value);
                _totalPorcentajeGrupo += decimal.Parse(((LinkButton)tcCajasAfectadas.Controls[0]).Text) / _paradas.Sum(par => par.CajasAfectadas.Value);
            }
            pTable.Rows.Add(tr);
            foreach (TableRow row in trs)
            {
                pTable.Rows.Add(row);
            }

            TableRow trTotalGrupo = new TableRow { BackColor = Color.FromName("#c5be97") };
            trTotalGrupo.Font.Bold = true;
            trTotalGrupo.Cells.AddRange(new TableCell[] { new TableCell { Text = "Total " +_grupo.CodigoGrupoCausaParada, BorderWidth = new Unit(1), ColumnSpan = 2 },
                                                          new TableCell { Text = _totalCajasAfectadasGrupo.ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                                                          new TableCell { Text = string.Format("{0:p}", _totalPorcentajeGrupo), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Right }});
            pTable.Rows.Add(trTotalGrupo);
            _totalCajasAfectadas += _totalCajasAfectadasGrupo;
        }
        TableRow trTotal = new TableRow { BackColor = Color.FromName("#c5be97") };
        trTotal.Font.Bold = true;
        trTotal.Cells.AddRange(new TableCell[] { new TableCell { Text = "Total", BorderWidth = new Unit(1), ColumnSpan = 2 },
                                                          new TableCell { Text = _totalCajasAfectadas.ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }});
        pTable.Rows.Add(trTotal);
    }

    void btnCajasAfectadas_Click(object sender, EventArgs e)
    {
        int _idMaquina = int.Parse(((LinkButton)sender).CommandArgument);
        //lblMaquina.Text = _idMaquina > 0 ? "Máquina: " + MetodosMaquina.Buscar(_idMaquina, conZupla).Nombre : "";
        List<proProduccion> _producciones = MetodosProduccion.BuscarPorMesPlanta((Mes)drpMes.SelectedIndex + 1, int.Parse(txtAno.Text), 4, conZupla);
        List<proMaquina> _maquinas = MetodosMaquina.ObtenerTodos(conZupla);

        List<int> _idsProduccion = new List<int>();
        

        foreach (int _idMaq in _producciones.Select(pro => pro.IdMaquina).Distinct())
        {
            if (_idMaq > 0)
                _idsProduccion = _producciones.Where(pro => pro.IdMaquina == _idMaq).Select(pro => pro.Id).ToList();
            else
                _idsProduccion = _producciones.Select(pro => pro.Id).ToList();

            if (_idsProduccion.Count == 0)
                continue;

            Table tblParadasPorMaquina = new Table { CellSpacing = 0 };
            List<proProduccionParada> _paradas = MetodosProduccionParada.BuscarCausasParadaPorIdsProduccion(_idsProduccion, conZupla)
                .Where(par => par.IdCausaParada.ToString() == ((LinkButton)sender).ToolTip).ToList();

            if (_paradas.Count == 0)
                continue;

            TableRow trDias = new TableRow { };
            trDias.Cells.Add(new TableCell { });
            TableRow trParadas = new TableRow { };
            trParadas.Cells.Add(new TableCell { Text = ((LinkButton)sender).CommandName, BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center });
            foreach (proProduccion _produccion in MetodosProduccion.BuscarPorIds(_paradas.Select(par => par.IdProduccion).ToList(), conZupla))
            {
                trDias.Cells.Add(new TableCell
                {
                    Text = _produccion.Fecha.ToString("dd-MMM"),
                    ToolTip = _produccion.Id.ToString(),
                    BorderWidth = new Unit(1), 
                    HorizontalAlign = HorizontalAlign.Center, 
                    BackColor = Color.FromName("#c5be97") 
                });

                trParadas.Cells.Add(new TableCell
                {
                    Text = _paradas.Where(par => par.IdProduccion == _produccion.Id).Select(par => par.CajasAfectadas.Value).Single().ToString(),
                    BorderWidth = new Unit(1),
                    HorizontalAlign = HorizontalAlign.Center
                });
            }
            tblParadasPorMaquina.Rows.Add(trDias);
            tblParadasPorMaquina.Rows.Add(trParadas);

            pnlParadas.Controls.Add(new LiteralControl { Text = "<br />" });
            pnlParadas.Controls.Add(new LiteralControl { Text = "Maquina: " + _maquinas.Where(maq => maq.Id == _idMaq).Select(maq => maq.Nombre).Single() });
            pnlParadas.Controls.Add(new LiteralControl { Text = "<br />" });
            pnlParadas.Controls.Add(new LiteralControl { Text = "<br />" });
            pnlParadas.Controls.Add(tblParadasPorMaquina);
        }

        modParadas.Show();
    }
}