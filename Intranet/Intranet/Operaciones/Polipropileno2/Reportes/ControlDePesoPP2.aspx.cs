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

public partial class Operaciones_Polipropileno2_Reportes_ControlDePesoPP2 : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "Operaciones";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Control de pesos de PP2" });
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
            drpMes.SelectedIndex = hoy.Month - 1;

            CargarPlantilla();
            CargarDatos();
            TotalizarTabla();
        }
    }

    private void TotalizarTabla()
    {
        decimal _totalKgEntregados = 0;
        decimal _totalReferencia = 0;
        List<proProduccion> _produccionEnMes = MetodosProduccion.BuscarPorMesPlanta((Mes)(drpMes.SelectedIndex + 1), int.Parse(txtAno.Text), 5, conZupla);

        for (int i = 1; i < tblMateriaPrima.Rows.Count - 1; i++)
        {
            decimal _entregados = 0;
            decimal _referenciales = 0;
            decimal.TryParse(tblMateriaPrima.Rows[i].Cells[1].Text, out _entregados);
            decimal.TryParse(tblMateriaPrima.Rows[i].Cells[2].Text, out _referenciales);

            _totalKgEntregados += _entregados;
            _totalReferencia += _referenciales;
        }
        tblMateriaPrima.Rows[tblMateriaPrima.Rows.Count - 1].Cells[1].Text = _totalKgEntregados > 0 ?
            string.Format("{0:n2}", _totalKgEntregados) :
            "";
        tblMateriaPrima.Rows[tblMateriaPrima.Rows.Count - 1].Cells[2].Text = _totalReferencia > 0 ?
            string.Format("{0:n2}", _totalReferencia) :
            "";
        tblMateriaPrima.Rows[tblMateriaPrima.Rows.Count - 1].Cells[3].Text = _totalKgEntregados > 0 ?
            string.Format("{0:n2}", _totalKgEntregados - _totalReferencia) :
            "";
        tblMateriaPrima.Rows[tblMateriaPrima.Rows.Count - 1].Cells[4].Text = _totalKgEntregados > 0 ?
            string.Format("{0:p}", (_totalKgEntregados / _totalReferencia) - 1) :
            "";
        tblMateriaPrima.Rows[tblMateriaPrima.Rows.Count - 1].Cells[5].Text = _totalKgEntregados > 0 ?
            string.Format("{0:n2}", _totalKgEntregados / _produccionEnMes.Sum(pro => pro.CajasBulto)) :
            "";
        tblMateriaPrima.Rows[tblMateriaPrima.Rows.Count - 1].Cells[6].Text = _totalReferencia > 0 ?
            string.Format("{0:n2}", _totalReferencia / _produccionEnMes.Sum(pro => pro.CajasBulto)) :
            "";
    }

    private void CargarDatos()
    {
        List<proProduccion> _produccionEnMes = MetodosProduccion.BuscarPorMesPlanta((Mes)(drpMes.SelectedIndex + 1), int.Parse(txtAno.Text), 5, conZupla);

        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<proCategoria> _categorias = MetodosCategoria.ObtenerTodos(conZupla);
        List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.ObtenerTodos(conZupla);
        //// busca la producción del mes /////
        DateTime _inicioMes = new DateTime(Int32.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1);
        List<proProduccion> _produccion = MetodosProduccion.BuscarPorRangoFechaPlanta(_inicioMes, _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1), 5, conZupla);
        //List<proProduccionFunparm> _produccionFunparm = MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(_inicioMes, _inicioMes.AddDays(DateTime.DaysInMonth(_inicioMes.Year, _inicioMes.Month) - 1), 1, conZupla);
        //List<proProduccion> _produccion = MetodosProduccion.BuscarPorRangoFechaPlanta(_inicioMes, new DateTime(2014, 1, 13), 1, conZupla);
        //List<proProduccionFunparm> _produccionFunparm = MetodosProduccionFunparm.BuscarPorRangoFechaPlanta(_inicioMes, new DateTime(2014, 1, 13), 1, conZupla);
        List<DTOPesoPromDiario> _DtoPesoPromDiario = new List<DTOPesoPromDiario>();
        List<proProgramaProduccionMensual> _programaProduccion = MetodosProgramaProduccionMensual.BuscarPorMesAnoPlanta(_inicioMes.Month, _inicioMes.Year, 5, conZupla);

        //// revisa los pesos promedio
        foreach (proProduccion _pro in _produccion)
        {
            DTOPesoPromDiario _dtoPesoProm = new DTOPesoPromDiario();
            _dtoPesoProm.IdProduccion = _pro.Id;
            _dtoPesoProm.IdProducto = _pro.IdProducto.Value;
            _dtoPesoProm.Fecha = _pro.Fecha;
            _dtoPesoProm.CajasFabricadas = _pro.CajasBulto;

            List<proPesoProm> _pesosProm = new List<proPesoProm>();
            decimal k = (decimal)0.001;
            
            if (new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1) < DateTime.Parse("01/02/2016"))
                _pesosProm = MetodosPesoProm.BuscarPorProduccion(_pro.Id, conZupla);
            else
                _pesosProm = MetodosPesoPromEstuche.BuscarPorProduccion(_pro.Id, conZupla)
                    .Select(pro => new proPesoProm
                    {
                        Id = pro.Id,
                        IdProduccion = pro.IdProduccion,
                        FechaCreacion = pro.FechaCreacion,
                        FechaModificacion = pro.FechaModificacion,
                        Funparm = pro.Funparm,
                        Pesaje1 = pro.Pesaje1 * k,
                        Pesaje2 = pro.Pesaje2 * k,
                        Pesaje3 = pro.Pesaje3 * k,
                        Pesaje4 = pro.Pesaje4 * k,
                        Pesaje5 = pro.Pesaje5 * k,
                        Pesaje6 = pro.Pesaje6 * k,
                        Pesaje7 = pro.Pesaje7 * k,
                        Pesaje8 = pro.Pesaje8 * k,
                        Pesaje9 = pro.Pesaje9 * k,
                        Pesaje10 = pro.Pesaje10 * k
                    }).ToList();

            foreach (proPesoProm _peso in _pesosProm)
            {
                //// si la fecha es mayor al 01/02/2016 se utiliza la cantidad de estuches por caja de lo contrario se deja en 1 
                decimal _estuchesPorCaja = 1;
                if (new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1) >= DateTime.Parse("01/02/2016"))
                    _estuchesPorCaja = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                           decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                      .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.EstucheCaja)
                                                      .Last().ToString()) :
                           1;
                //// si la fecha es menor al 01/02/2016 se utiliza el peso del carton mas la bolsa de lo contrario se deja en cero 
                decimal _pesoCajaBolsa = 0;
                if (new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1) < DateTime.Parse("01/02/2016"))
                    _pesoCajaBolsa = _especificaciones.Any(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue) ?
                           decimal.Parse(_especificaciones.Where(esp => esp.IdProducto == _pro.IdProducto && _inicioMes >= esp.FechaVigencia && esp.KgCajaBolsa.HasValue)
                                                      .OrderBy(esp => esp.FechaVigencia).Select(esp => esp.KgCajaBolsa.Value)
                                                      .Last().ToString()) :
                           0;
                //if (_peso.IdProduccion == 24485) { var x = ""; }
                if (_peso.Pesaje1.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje1.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                if (_peso.Pesaje2.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje2.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                if (_peso.Pesaje3.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje3.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                if (_peso.Pesaje4.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje4.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                if (_peso.Pesaje5.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje5.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                if (_peso.Pesaje6.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje6.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                if (_peso.Pesaje7.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje7.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                if (_peso.Pesaje8.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje8.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                if (_peso.Pesaje9.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje9.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
                if (_peso.Pesaje10.HasValue) { _dtoPesoProm.CantidadPesos += 1; _dtoPesoProm.SumaDePesosProm += (_peso.Pesaje10.Value * _estuchesPorCaja) - _pesoCajaBolsa; }
            }

            _DtoPesoPromDiario.Add(_dtoPesoProm);
        }

        for (int i = 1; i < tblMateriaPrima.Rows.Count - 1; i++)
        {
            if (tblMateriaPrima.Rows[i].Cells[0].ToolTip == "72") { var x = ""; }
            proProgramaProduccionMensual _programa = _programaProduccion.Where(prog => prog.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip).FirstOrDefault();
            decimal _cajasProgramadas = _programa != null ?
                                        ((_programa.CajasSemana1.HasValue ? _programa.CajasSemana1.Value : 0) +
                                        (_programa.CajasSemana2.HasValue ? _programa.CajasSemana2.Value : 0) +
                                        (_programa.CajasSemana3.HasValue ? _programa.CajasSemana3.Value : 0) +
                                        (_programa.CajasSemana4.HasValue ? _programa.CajasSemana4.Value : 0) +
                                        (_programa.CajasSemana5.HasValue ? _programa.CajasSemana5.Value : 0)) :
                                        0;
            decimal _cajasFabricadas = _produccion.Where(pro => pro.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip).Sum(pro => pro.CajasBulto);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id).Sum(pro => pro.CajasProducidas);
            decimal _diferencia = _cajasFabricadas - _cajasProgramadas;
            decimal _eficaciaProducto = _cajasProgramadas > 0 ? _cajasFabricadas / _cajasProgramadas : 1;

            //var _Dtos = _DtoPesoPromDiario.GroupBy(pes => pes.Fecha).ToList();
            var _Dtos = _DtoPesoPromDiario.Where(pes => pes.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip).GroupBy(pes => pes.Fecha).ToList();
            decimal _totalPeso = 0;
            int _cantidadPesos = 0;
            decimal _totalFecha = 0;
            int _cajasFabricadasFecha = 0;
            foreach (var _dto in _Dtos)
            {
                _totalPeso = _dto.Where(pes => pes.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip).Sum(pes => pes.SumaDePesosProm);
                _cantidadPesos = _dto.Where(pes => pes.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip).Sum(pes => pes.CantidadPesos);
                _cajasFabricadasFecha = _dto.Where(pes => pes.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip).Sum(pes => pes.CajasFabricadas);// +_produccionFunparm.Where(pro => pro.IdProducto == _producto.Id && pro.Fecha == _dto.Key).Sum(pro => pro.CajasProducidas);
                //_totalFecha += _cantidadPesos > 0 ? Math.Round(_totalPeso / _cantidadPesos, 2) * _cajasFabricadasFecha : 0;
                _totalFecha += _cantidadPesos > 0 ? _totalPeso / _cantidadPesos * _cajasFabricadasFecha : 0;
            }

            //// llena las celdas de la tabla
            proProductoEspecificacion _especificacionProducto = _especificaciones.Where(esp => esp.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip &&
                new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1)) >= esp.FechaVigencia)
                .OrderByDescending(esp => esp.FechaVigencia)
                .FirstOrDefault();
            if (_especificacionProducto == null)
            {
                tblMateriaPrima.Rows[i].Cells[1].Text = "";
                tblMateriaPrima.Rows[i].Cells[2].Text = "";
                tblMateriaPrima.Rows[i].Cells[3].Text = "";
                tblMateriaPrima.Rows[i].Cells[4].Text = "";
                tblMateriaPrima.Rows[i].Cells[5].Text = "";
                tblMateriaPrima.Rows[i].Cells[6].Text = "";
                continue;
            }

            //// kg entregados
            tblMateriaPrima.Rows[i].Cells[1].Text = _totalFecha > 0 ? string.Format("{0:n2}", _totalFecha) : "";
            //// kg referencial
            tblMateriaPrima.Rows[i].Cells[2].Text = _cajasFabricadas > 0 ?
                string.Format("{0:n2}", _cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip &&
                                                                                                                                  esp.FechaVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1)))
                .OrderBy(esp => esp.FechaVigencia).Select(pro => pro.KgCaja.Value.ToString()).Last())) : "";
            //// diferencia kg
            tblMateriaPrima.Rows[i].Cells[3].Text = _totalFecha > 0 && _cajasFabricadas > 0 ?
                string.Format("{0:n2}", _totalFecha - (_cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip &&
                                                                                                                                  esp.FechaVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1)))
                .OrderBy(esp => esp.FechaVigencia).Select(pro => pro.KgCaja.Value.ToString()).Last()))) : "";
            //// diferencia %
            tblMateriaPrima.Rows[i].Cells[4].Text = _totalFecha > 0 && _cajasFabricadas > 0 ?
                string.Format("{0:p}", (_totalFecha / (_cajasFabricadas * decimal.Parse(_especificaciones.Where(esp => esp.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip &&
                                                                                                                       esp.FechaVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1)))
                                                                                                         .OrderBy(esp => esp.FechaVigencia).Select(pro => pro.KgCaja.Value.ToString())
                                                                                                         .Last()))) - 1) : "";
            //// peso promedio real
            if (tblMateriaPrima.Rows[i].Cells[0].Text == "107SS PP2")
            {
                var x1 = _especificaciones.Where(esp => esp.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip &&
                                                        new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1)) >= esp.FechaVigencia)
                                          .OrderByDescending(esp => esp.FechaVigencia)
                                          .FirstOrDefault();
            }
            var _diferenciaPorcentual = _especificaciones.Where(esp => esp.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip &&
                                                        new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1)) >= esp.FechaVigencia)
                                          .OrderByDescending(esp => esp.FechaVigencia)
                                          .FirstOrDefault();
            //if (tblMateriaPrima.Rows[i].Cells[0].ToolTip == "72")
            //{
            //    decimal _pesoPromedioReal = _totalFecha > 0 && _cajasFabricadas > 0 ? _totalFecha / _cajasFabricadas : 0;
            //    string _rango = string.Format("{0:n2}", (decimal)_especificacionProducto.KgCaja.Value * (100 - _especificacionProducto.DiferenciaPorcentual) / 100) + " - " +
            //                    string.Format("{0:n2}", (decimal)_especificacionProducto.KgCaja.Value * (100 + _especificacionProducto.DiferenciaPorcentual) / 100);
            //    decimal _limiteInferior = Math.Round((decimal)_especificacionProducto.KgCaja.Value * (100 - _especificacionProducto.DiferenciaPorcentual) / 100, 2, MidpointRounding.ToEven);
            //    decimal _limiteSuperior = Math.Round((decimal)_especificacionProducto.KgCaja.Value * (100 + _especificacionProducto.DiferenciaPorcentual) / 100, 2);
            //}
            tblMateriaPrima.Rows[i].Cells[5].Text = _totalFecha > 0 && _cajasFabricadas > 0 ?
                string.Format("{0:n2}", _totalFecha / _cajasFabricadas) : "";
            tblMateriaPrima.Rows[i].Cells[5].ForeColor = _cajasFabricadas > 0 &&
                                //((decimal)(_totalFecha / _cajasFabricadas) < Math.Round((decimal)_especificacionProducto.KgCaja.Value * (100 - _especificacionProducto.DiferenciaPorcentual) / 100, 2, MidpointRounding.ToEven) ||
                                //(decimal)(_totalFecha / _cajasFabricadas) > Math.Round((decimal)_especificacionProducto.KgCaja.Value * (100 + _especificacionProducto.DiferenciaPorcentual) / 100, 2)) ? Color.Red : Color.Black;
                                ((decimal)(_totalFecha / _cajasFabricadas) < (decimal)_especificacionProducto.KgCaja.Value * (100 - _especificacionProducto.DiferenciaPorcentual) / 100 ||
                                (decimal)(_totalFecha / _cajasFabricadas) > (decimal)_especificacionProducto.KgCaja.Value * (100 + _especificacionProducto.DiferenciaPorcentual) / 100) ? Color.Red : Color.Black;

            tblMateriaPrima.Rows[i].Cells[5].ToolTip = string.Format("{0:n2}", (decimal)_especificacionProducto.KgCaja.Value * (100 - _especificacionProducto.DiferenciaPorcentual) / 100) + " - " +
                                                       string.Format("{0:n2}", (decimal)_especificacionProducto.KgCaja.Value * (100 + _especificacionProducto.DiferenciaPorcentual) / 100);
            //tblMateriaPrima.Rows[i].Cells[5].ForeColor = _cajasFabricadas > 0 &&
            //                    ((double)(_totalFecha / _cajasFabricadas) < Math.Round(_especificaciones.Where(esp => esp.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip &&
            //                                                                                                                      esp.FechaVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1)))
            //    .OrderBy(esp => esp.FechaVigencia).Select(pro => pro.KgCaja.Value).Last() * 0.97, 2, MidpointRounding.ToEven) ||
            //                    (double)(_totalFecha / _cajasFabricadas) > _especificaciones.Where(esp => esp.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip &&
            //                                                                                                                      esp.FechaVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1)))
            //    .OrderBy(esp => esp.FechaVigencia).Select(pro => pro.KgCaja.Value).Last() * 1.03) ?
            //                    Color.Red : Color.Black;
            //tblMateriaPrima.Rows[i].Cells[5].ToolTip = string.Format("{0:n2}", _especificaciones.Where(esp => esp.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip &&
            //                                                                                                                      esp.FechaVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1)))
            //    .OrderBy(esp => esp.FechaVigencia).Select(pro => pro.KgCaja.Value).Last() * 0.97)
            //    + " - " +
            //    string.Format("{0:n2}", _especificaciones.Where(esp => esp.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip &&
            //                                                                                                                      esp.FechaVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1)))
            //    .OrderBy(esp => esp.FechaVigencia).Select(pro => pro.KgCaja.Value).Last() * 1.03);
            //// peso promedio referncial
            tblMateriaPrima.Rows[i].Cells[6].Text = _cajasFabricadas > 0 ? string.Format("{0:n2}", _especificacionProducto.KgCaja.Value.ToString()) : "";
            //tblMateriaPrima.Rows[i].Cells[6].Text = _cajasFabricadas > 0 ? string.Format("{0:n2}", _especificaciones.Where(esp => esp.IdProducto.ToString() == tblMateriaPrima.Rows[i].Cells[0].ToolTip &&
            //                                                                                                                      esp.FechaVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, DateTime.DaysInMonth(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1)))
            //    .OrderBy(esp => esp.FechaVigencia).Select(pro => pro.KgCaja.Value).Last()) : "";
        }
    }

    private void CargarPlantilla()
    {
        var _maquinasEnPlanta = MetodosMaquina.ObtenerTodos(conZupla).Where(maq => maq.IdPlanta == 5);
        var _maquinasProductos = MetodosMaquinaProducto.BuscarPorIdsMaquina(_maquinasEnPlanta.Select(maq => maq.Id).ToList(), conZupla);
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla).Where(pro => _maquinasProductos.Select(maqPro => maqPro.IdProducto).Distinct().Contains(pro.Id)).ToList();

        foreach (proProducto _producto in _productos)
        {
            TableRow trProducto = new TableRow { };
            trProducto.Cells.AddRange(new TableCell[]
            {
                new TableCell { Text = _producto.CodigoProducto, ToolTip = _producto.Id.ToString(), BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
                new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
            });
            tblMateriaPrima.Rows.Add(trProducto);
        }

        TableRow trTotales = new TableRow { BackColor = tblMateriaPrima.Rows[0].BackColor };
        trTotales.Cells.AddRange(new TableCell[]
        {
            new TableCell { Text = "Total", BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center },
            new TableCell { BorderWidth = new Unit(1), HorizontalAlign = HorizontalAlign.Center }
        });
        tblMateriaPrima.Rows.Add(trTotales);
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {
        CargarPlantilla();
        CargarDatos();
        TotalizarTabla();
    }
}