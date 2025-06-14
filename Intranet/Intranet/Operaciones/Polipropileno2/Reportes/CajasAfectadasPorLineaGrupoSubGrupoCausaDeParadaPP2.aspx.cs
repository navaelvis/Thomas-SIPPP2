using Datos;
using Datos.Compras;
using Datos.General;
using Datos.Produccion;
using Datos.RRHH;
using Dominio.Compras;
using Dominio.General;
using Dominio.Produccion;
using Dominio.RRHH;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class Operaciones_Polipropileno2_Reportes_CajasAfectadasPorLineaGrupoSubGrupoCausaDeParadaPP2 : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Compras";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Reporte de cajas afectadas por grupo de causas de parada" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.ReportesPP2.Substring(0, 1) == "1")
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
            drpMes.SelectedIndex = hoy.Month;

            List<rrhhTrabajador> _trabajadores = MetodosTrabajador.ObtenerTodos(conZupla).Where(tra => tra.Activo && tra.IdPlanta == 5).ToList();
            //// agrega los supervisores y operadores a su respectivo combo
            foreach (rrhhTrabajador _trabajador in _trabajadores)
            {
                if ((_trabajador.Supervisor || _trabajador.IdRol == 4))
                    drpSupervisor.Items.Add(new ListItem(_trabajador.Nombre, _trabajador.id.ToString()));
                if (_trabajador.IdRol == 2 || _trabajador.IdRol == 4)
                    drpOperador.Items.Add(new ListItem(_trabajador.Nombre, _trabajador.id.ToString()));
            }
            drpSupervisor.Items.Insert(0, new ListItem("Todos"));
            drpSupervisor.Items.Insert(1, new ListItem("Sin supervisor"));
            drpOperador.Items.Insert(0, new ListItem("Todos"));
            drpOperador.Items.Insert(1, new ListItem("Sin operador"));
        }
    }

    protected void btnAceptar_Click(object sender, EventArgs e)
    {
        List<proProduccion> _produccionAnual = new List<proProduccion>();
        List<proProduccionParada> _paradasAnual = new List<proProduccionParada>();
        List<proCausaParada> _causasParadasAnual = new List<proCausaParada>();
        List<proProduccion> _produccionEnMes = new List<proProduccion>();
        //List<proProduccion> _produccionEnMesFiltrado = new List<proProduccion>();
        List<proProduccionParada> _paradasEnMes = new List<proProduccionParada>();
        List<proCausaParada> _causasParadasEnMes = new List<proCausaParada>();
        if (drpMes.SelectedIndex > 0)
        {
            _produccionEnMes = MetodosProduccion.BuscarPorMesPlanta((Mes)(drpMes.SelectedIndex), int.Parse(txtAno.Text), 5, conZupla);
            //// con supervisor y operador
            if (drpSupervisor.SelectedIndex > 1 && drpOperador.SelectedIndex > 1)
                _produccionEnMes = _produccionEnMes.Where(pro => pro.IdSupervisor.ToString() == drpSupervisor.SelectedValue &&
                                                                 pro.IdOperador.ToString() == drpOperador.SelectedValue).ToList();
            //// con supervisor sin operador
            else if (drpSupervisor.SelectedIndex > 1 && drpOperador.SelectedIndex == 1)
                _produccionEnMes = _produccionEnMes.Where(pro => pro.IdSupervisor.ToString() == drpSupervisor.SelectedValue &&
                                                                 !pro.IdOperador.HasValue).ToList();
            //// sin supervisor todos operador
            else if (drpSupervisor.SelectedIndex == 1 && drpOperador.SelectedIndex == 0)
                _produccionEnMes = _produccionEnMes.Where(pro => !pro.IdSupervisor.HasValue).ToList();
            //// con supervisor todos operador
            else if (drpSupervisor.SelectedIndex > 1 && drpOperador.SelectedIndex == 0)
                _produccionEnMes = _produccionEnMes.Where(pro => pro.IdSupervisor.ToString() == drpSupervisor.SelectedValue).ToList();
            //// con operador sin supervisor
            else if (drpSupervisor.SelectedIndex == 1 && drpOperador.SelectedIndex > 1)
                _produccionEnMes = _produccionEnMes.Where(pro => !pro.IdSupervisor.HasValue &&
                                                                 pro.IdOperador.ToString() == drpOperador.SelectedValue).ToList();
            //// con operador todos supervisor
            else if (drpSupervisor.SelectedIndex == 0 && drpOperador.SelectedIndex > 1)
                _produccionEnMes = _produccionEnMes.Where(pro => pro.IdOperador.ToString() == drpOperador.SelectedValue).ToList();
            //// todos supervisor sin operador
            else if (drpSupervisor.SelectedIndex == 0 && drpOperador.SelectedIndex == 1)
                _produccionEnMes = _produccionEnMes.Where(pro => !pro.IdOperador.HasValue).ToList();
            //// sin supervisor sin operador
            else if (drpSupervisor.SelectedIndex == 1 && drpOperador.SelectedIndex == 1)
                _produccionEnMes = _produccionEnMes.Where(pro => !pro.IdSupervisor.HasValue &&
                                                                 !pro.IdOperador.HasValue).ToList();

            _paradasEnMes = MetodosProduccionParada.BuscarCausasParadaPorIdsProduccion(_produccionEnMes.Select(pro => pro.Id).ToList(), conZupla);
            _causasParadasEnMes = MetodosCausaParada.ObtenerTodos(conZupla)
                .Where(cau => _paradasEnMes.Select(par => par.IdCausaParada).Contains(cau.Id))
                .ToList();
            CrearPlantilla(_causasParadasEnMes);
            CargarDatos(_produccionEnMes,
                _paradasEnMes, _causasParadasEnMes);
        }
        else
        {
            _produccionAnual = MetodosProduccion.BuscarPorAno(int.Parse(txtAno.Text), conZupla).Where(pro => pro.IdPlanta == 5).ToList();
            //// con supervisor y operador
            if (drpSupervisor.SelectedIndex > 1 && drpOperador.SelectedIndex > 1)
                _produccionAnual = _produccionAnual.Where(pro => pro.IdSupervisor.ToString() == drpSupervisor.SelectedValue &&
                                                                 pro.IdOperador.ToString() == drpOperador.SelectedValue).ToList();
            //// con supervisor sin operador
            else if (drpSupervisor.SelectedIndex > 1 && drpOperador.SelectedIndex == 1)
                _produccionAnual = _produccionAnual.Where(pro => pro.IdSupervisor.ToString() == drpSupervisor.SelectedValue &&
                                                                 !pro.IdOperador.HasValue).ToList();
            //// sin supervisor todos operador
            else if (drpSupervisor.SelectedIndex == 1 && drpOperador.SelectedIndex == 0)
                _produccionAnual = _produccionAnual.Where(pro => !pro.IdSupervisor.HasValue).ToList();
            //// con supervisor todos operador
            else if (drpSupervisor.SelectedIndex > 1 && drpOperador.SelectedIndex == 0)
                _produccionAnual = _produccionAnual.Where(pro => pro.IdSupervisor.ToString() == drpSupervisor.SelectedValue).ToList();
            //// con operador sin supervisor
            else if (drpSupervisor.SelectedIndex == 1 && drpOperador.SelectedIndex > 1)
                _produccionAnual = _produccionAnual.Where(pro => !pro.IdSupervisor.HasValue &&
                                                                 pro.IdOperador.ToString() == drpOperador.SelectedValue).ToList();
            //// con operador todos supervisor
            else if (drpSupervisor.SelectedIndex == 0 && drpOperador.SelectedIndex > 1)
                _produccionAnual = _produccionAnual.Where(pro => pro.IdOperador.ToString() == drpOperador.SelectedValue).ToList();
            //// todos supervisor sin operador
            else if (drpSupervisor.SelectedIndex == 0 && drpOperador.SelectedIndex == 1)
                _produccionAnual = _produccionAnual.Where(pro => !pro.IdOperador.HasValue).ToList();
            //// sin supervisor sin operador
            else if (drpSupervisor.SelectedIndex == 1 && drpOperador.SelectedIndex == 1)
                _produccionAnual = _produccionAnual.Where(pro => !pro.IdSupervisor.HasValue &&
                                                                 !pro.IdOperador.HasValue).ToList();

            _paradasAnual = MetodosProduccionParada.BuscarCausasParadaPorIdsProduccion(_produccionAnual.Select(pro => pro.Id).ToList(), conZupla);
            _causasParadasAnual = MetodosCausaParada.ObtenerTodos(conZupla)
                .Where(cau => _paradasAnual.Select(par => par.IdCausaParada).Contains(cau.Id))
                .ToList();
            CrearPlantilla(_causasParadasAnual);
            CargarDatos(_produccionAnual,
                _paradasAnual, _causasParadasAnual);
        }

        TotalizarTabla();
    }

    private void TotalizarTabla()
    {
        int[] _totalPorCausa = new int[tblReporte.Rows[2].Cells.Count];
        int[] _totalPorMaquina = new int[tblReporte.Rows.Count];
        int _totalGeneral = 0;

        for (int i = 2; i < tblReporte.Rows.Count; i++)
        {
            for (int j = 1; j < tblReporte.Rows[i].Cells.Count; j++)
            {
                _totalPorCausa[j] += tblReporte.Rows[i].Cells[j].Text != "" ? int.Parse(tblReporte.Rows[i].Cells[j].Text.Replace(".", "")) : 0;
                _totalPorMaquina[i] += tblReporte.Rows[i].Cells[j].Text != "" ? int.Parse(tblReporte.Rows[i].Cells[j].Text.Replace(".", "")) : 0;

                _totalGeneral += tblReporte.Rows[i].Cells[j].Text != "" ? int.Parse(tblReporte.Rows[i].Cells[j].Text.Replace(".", "")) : 0;
            }

            tblReporte.Rows[i].Cells.Add(new TableCell
            {
                Text = _totalPorMaquina[i] > 0 ? string.Format("{0:n0}", _totalPorMaquina[i]) : "",
                BorderWidth = new Unit(1),
                BackColor = tblReporte.Rows[0].Cells[tblReporte.Rows[0].Cells.Count - 1].BackColor,
                HorizontalAlign = HorizontalAlign.Center
            });
        }

        TableRow trTotales = new TableRow {};
        trTotales.Cells.Add(new TableCell
        {
            Text = "Total por causa",
            BorderWidth = new Unit(1),
            BackColor = tblReporte.Rows[0].Cells[tblReporte.Rows[0].Cells.Count - 1].BackColor,
            HorizontalAlign = HorizontalAlign.Center
        });
        for (int j = 1; j < _totalPorCausa.Length; j++)
        {
            trTotales.Cells.Add(new TableCell
            {
                Text = _totalPorCausa[j] > 0 ? string.Format("{0:n0}", _totalPorCausa[j]) : "",
                BorderWidth = new Unit(1),
                BackColor = tblReporte.Rows[2].Cells[j].BackColor,
                HorizontalAlign = HorizontalAlign.Center
            });
        }
        trTotales.Cells.Add(new TableCell
        {
            Text = _totalGeneral > 0 ? string.Format("{0:n0}", _totalGeneral) : "",
            BorderWidth = new Unit(1),
            BackColor = tblReporte.Rows[0].Cells[tblReporte.Rows[0].Cells.Count - 1].BackColor,
            HorizontalAlign = HorizontalAlign.Center
        });

        tblReporte.Rows.Add(trTotales);
    }

    private void CargarDatos(List<proProduccion> pProduccionEnMes,
        List<proProduccionParada> pParadasEnMes, List<proCausaParada> pCausasParadasEnMes)
    {
        List<proMaquina> _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 5).ToList();
        foreach (proMaquina _maquina in _maquinasEnPlanta.Where(maq => maq.Nombre != "Abollo"))
        {
            TableRow trMaquina = new TableRow { };
            trMaquina.Cells.Add(new TableCell
            {
                Text = _maquina.Nombre,
                BorderWidth = new Unit(1),
                BackColor = tblReporte.Rows[0].Cells[0].BackColor,
                HorizontalAlign = HorizontalAlign.Center
            });

            for (int i = 0; i < tblReporte.Rows[1].Cells.Count; i++)
            {
                var _paradasPorSubGrupo = pParadasEnMes.Where(par => pCausasParadasEnMes.Any(cau => cau.Id == par.IdCausaParada &&
                                                                                                   cau.IdSubGrupoCausaParada.ToString() == tblReporte.Rows[1].Cells[i].ToolTip))
                                                      .ToList();
                if (_paradasPorSubGrupo.Count > 0)
                {

                }
                trMaquina.Cells.Add(new TableCell
                {
                    Text = _paradasPorSubGrupo.Any(par => pProduccionEnMes.Where(pro => pro.IdMaquina == _maquina.Id).Select(pro => pro.Id).Contains(par.IdProduccion) &&
                                                          par.CajasAfectadas.HasValue) ?
                           string.Format("{0:n0}", _paradasPorSubGrupo.Where(par => pProduccionEnMes.Where(pro => pro.IdMaquina == _maquina.Id).Select(pro => pro.Id).Contains(par.IdProduccion) &&
                                                                                    par.CajasAfectadas.HasValue)
                                                                .Sum(par => par.CajasAfectadas.Value)) :
                           "",
                    BorderWidth = new Unit(1),
                    BackColor = tblReporte.Rows[1].Cells[i].BackColor,
                    HorizontalAlign = HorizontalAlign.Center
                });
            }

            //// si existen sin clasificar las suma en esta celda
            if (tblReporte.Rows[0].Cells[tblReporte.Rows[0].Cells.Count - 2].Text == "Sin clasificar")
            {
                trMaquina.Cells.Add(new TableCell
                {
                    Text = pParadasEnMes.Any(par => pCausasParadasEnMes.Where(cau => !cau.IdSubGrupoCausaParada.HasValue)
                                                                       .Select(cau => cau.Id)
                                                                       .Contains(par.IdCausaParada) &&
                                                                       pProduccionEnMes.Any(pro => pro.IdMaquina == _maquina.Id &&
                                                                                                   pro.Id == par.IdProduccion)) ?
                           string.Format("{0:n0}", pParadasEnMes.Where(par => pCausasParadasEnMes.Where(cau => !cau.IdSubGrupoCausaParada.HasValue)
                                                                       .Select(cau => cau.Id)
                                                                       .Contains(par.IdCausaParada) &&
                                                                       pProduccionEnMes.Any(pro => pro.IdMaquina == _maquina.Id &&
                                                                                                     pro.Id == par.IdProduccion) &&
                                                                       par.CajasAfectadas.HasValue)
                                                                .Sum(par => par.CajasAfectadas.Value)) :
                           "",
                    BorderWidth = new Unit(1),
                    BackColor = tblReporte.Rows[0].Cells[tblReporte.Rows[0].Cells.Count - 2].BackColor,
                    HorizontalAlign = HorizontalAlign.Center
                });
            }
            tblReporte.Rows.Add(trMaquina);
        }
    }

    private void CrearPlantilla(List<proCausaParada> pCausasParadasEnMes)
    {
        List<proGrupoCausaParada> _grupos = MetodosGrupoCausaParada.ObtenerTodos(conZupla);
        List<proSubGrupoCausaParada> _subGrupos = MetodosSubGrupoCausaParada.ObtenerTodos(conZupla);
        

        Queue _colaDeColores = new Queue(5);
        _colaDeColores.Enqueue(Color.FromArgb(147, 205, 221));
        _colaDeColores.Enqueue(Color.FromArgb(178, 161, 199));
        _colaDeColores.Enqueue(Color.FromArgb(194, 214, 154));
        _colaDeColores.Enqueue(Color.FromArgb(217, 151, 149));
        _colaDeColores.Enqueue(Color.FromArgb(149, 179, 215));

        Color _colorDeLineas = Color.FromName("#00b0f0");
        Color _colorDeFondo;
        TableRow trCabecera = new TableRow { };
        trCabecera.Cells.Add(new TableCell { Text = "Línea", RowSpan = 2, BorderWidth = new Unit(1), BackColor = _colorDeLineas });
        foreach (proGrupoCausaParada _grupo in _grupos.Where(gru => pCausasParadasEnMes.Select(cau => cau.IdGrupo).Contains(gru.Id)))
        {
            _colorDeFondo = (Color)_colaDeColores.Dequeue();
            TableCell tcGrupo = new TableCell { Text = _grupo.CodigoGrupoCausaParada, ToolTip = _grupo.Id.ToString(),
                BorderWidth = new Unit(1), BackColor = _colorDeFondo, HorizontalAlign = HorizontalAlign.Center };
            tcGrupo.ColumnSpan = _subGrupos.Count(sub => sub.IdGrupoCausaParada == _grupo.Id &&
                                                         pCausasParadasEnMes.Select(cau => cau.IdSubGrupoCausaParada).Contains(sub.Id));
            trCabecera.Cells.Add(tcGrupo);

            _colaDeColores.Enqueue(_colorDeFondo);
        }

        if (pCausasParadasEnMes.Any(cau => !cau.IdSubGrupoCausaParada.HasValue))
        {
            _colorDeFondo = (Color)_colaDeColores.Dequeue();
            TableCell tcSinGrupo = new TableCell
            {
                Text = "Sin clasificar",
                RowSpan = 2,
                BorderWidth = new Unit(1),
                BackColor = _colorDeFondo,
                HorizontalAlign = HorizontalAlign.Center
            };
            tcSinGrupo.ColumnSpan = pCausasParadasEnMes.Count(cau => !cau.IdGrupo.HasValue);
            trCabecera.Cells.Add(tcSinGrupo);
            _colaDeColores.Enqueue(_colorDeFondo);
        }

        trCabecera.Cells.Add(new TableCell
        {
            Text = "Total x línea",
            RowSpan = 2,
            BorderWidth = new Unit(1),
            BackColor = _colorDeLineas,
            HorizontalAlign = HorizontalAlign.Center
        });

        //// subGrupos
        TableRow trSubGrupos = new TableRow { };
        for (int i = 1; i < trCabecera.Cells.Count - 1; i++)
        {
            foreach (proSubGrupoCausaParada _subGrupo in _subGrupos.Where(sub => sub.IdGrupoCausaParada.ToString() == trCabecera.Cells[i].ToolTip &&
                                                                                 pCausasParadasEnMes.Select(cau => cau.IdSubGrupoCausaParada).Contains(sub.Id)))
            {
                trSubGrupos.Cells.Add(new TableCell
                {
                    Text = _subGrupo.CodigoSubGrupoCausaParada,
                    ToolTip = _subGrupo.Id.ToString(),
                    BorderWidth = new Unit(1),
                    BackColor = trCabecera.Cells[i].BackColor,
                    HorizontalAlign = HorizontalAlign.Center
                });
            }
        }

        tblReporte.Rows.Add(trCabecera);
        tblReporte.Rows.Add(trSubGrupos);
    }

    
}