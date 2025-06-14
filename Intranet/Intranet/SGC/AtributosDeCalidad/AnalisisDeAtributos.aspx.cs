using Datos;
using Datos.General;
using Datos.Produccion;
using Datos.SGC;
using Dominio.General;
using Dominio.Produccion;
using Dominio.SGC;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class SGC_AtributosDeCalidad_AnalisisDeAtributos : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {
        ((Label)this.Master.FindControl("lblModulo")).Text = "SGC";
        ((Panel)this.Master.FindControl("pnlPageHeader")).Controls.Add(new Label { Text = "Análisis de atributos" });
        if (User.Identity.IsAuthenticated)
        {
            genUsuario _usuario = Session["genUsuario"] != null ? (genUsuario)Session["genUsuario"] : MetodosUsuario.Buscar(User.Identity.Name.Split('\\').ElementAt(1), conZupla);

            if (_usuario != null && _usuario.SgcAnalisisDeAtributos.Substring(0, 1) == "1")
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

        DateTime _hoy = DateTime.Now;
           
        if (!Page.IsPostBack)
        {
            txtAno.Text = _hoy.Year.ToString();
            drpMes.SelectedIndex = _hoy.Month - 1;

            CargarDatos();
        }
    }

    private void CargarDatos()
    {
        #region crea el encabezado
        TableRow tr1 = new TableRow { };
        TableCell tc1 = new TableCell { Text = "Planta", BackColor = Color.FromArgb(197, 190, 151), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, RowSpan = 2 };
        TableCell tc2 = new TableCell { Text = "Tipo de<br />producto", BackColor = Color.FromArgb(197, 190, 151), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, RowSpan = 2 };
        TableCell tc3 = new TableCell { Text = "Defectos mayores", BackColor = Color.FromArgb(230, 185, 184), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, ColumnSpan = 6 };
        TableCell tc4 = new TableCell { Text = "Defectos críticos", BackColor = Color.FromArgb(221, 217, 195), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, ColumnSpan = 5 };
        TableCell tc5 = new TableCell { Text = "Defectos mayores", BackColor = Color.FromArgb(230, 185, 184), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, ColumnSpan = 2 };
        TableCell tc6 = new TableCell { Text = "Defectos mayores", BackColor = Color.FromArgb(230, 185, 184), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, ColumnSpan = 3 };
        TableCell tc7 = new TableCell { Text = "Defectos menores", BackColor = Color.FromArgb(215, 228, 188), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, ColumnSpan = 5 };
        tr1.Cells.AddRange(new TableCell[]
        {
            tc1, tc2, tc3, tc4, tc5, tc6, tc7
        });
        TableRow tr2 = new TableRow { };
        TableCell tc10 = new TableCell { Text = "Peso<br />promedio<br />vaso", BackColor = Color.FromArgb(230, 185, 184), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc11 = new TableCell { Text = "Peso<br />envase<br />mínimo<br />(gramos)", BackColor = Color.FromArgb(230, 185, 184), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc12 = new TableCell { Text = "Peso<br />envase<br />máximo<br />(gramos)", BackColor = Color.FromArgb(230, 185, 184), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc13 = new TableCell { Text = "Peso<br />promedio<br />estuche", BackColor = Color.FromArgb(230, 185, 184), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc14 = new TableCell { Text = "Peso<br />estuche<br />mínimo<br />(gramos)", BackColor = Color.FromArgb(230, 185, 184), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc15 = new TableCell { Text = "Peso<br />estuche<br />máximo<br />(gramos)", BackColor = Color.FromArgb(230, 185, 184), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc16 = new TableCell { Text = "Filtración", BackColor = Color.FromArgb(221, 217, 195), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc17 = new TableCell { Text = "Deformación<br />de fondo<br />o borde", BackColor = Color.FromArgb(221, 217, 195), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc18 = new TableCell { Text = "Bloqueo", BackColor = Color.FromArgb(221, 217, 195), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc19 = new TableCell { Text = "Contaminación<br />apreciable<br />a simple<br />vista", BackColor = Color.FromArgb(221, 217, 195), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc20 = new TableCell { Text = "Defecto<br />crítico<br />máximo<br />permisible", BackColor = Color.FromArgb(221, 217, 195), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc21 = new TableCell { Text = "Espesor de<br />pared y fondo", BackColor = Color.FromArgb(230, 185, 184), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc22 = new TableCell { Text = "Defecto<br />mayor<br />máximo<br />permisible", BackColor = Color.FromArgb(230, 185, 184), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc23 = new TableCell { Text = "Cantidad<br />promedio", BackColor = Color.FromArgb(230, 185, 184), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc24 = new TableCell { Text = "Cantidad<br />mínima<br />permisible", BackColor = Color.FromArgb(230, 185, 184), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc25 = new TableCell { Text = "Cantidad<br />máxima<br />permisible", BackColor = Color.FromArgb(230, 185, 184), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc26 = new TableCell { Text = "Manchas de<br />material<br />quemado", BackColor = Color.FromArgb(215, 228, 188), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc27 = new TableCell { Text = "Defectos<br />superficiales", BackColor = Color.FromArgb(215, 228, 188), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc28 = new TableCell { Text = "Vetas de<br />color", BackColor = Color.FromArgb(215, 228, 188), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc29 = new TableCell { Text = "Puntos<br />negros", BackColor = Color.FromArgb(215, 228, 188), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        TableCell tc30 = new TableCell { Text = "Defecto<br />menor<br />máximo<br />permisible", BackColor = Color.FromArgb(215, 228, 188), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
        tr2.Cells.AddRange(new TableCell[]
        {
            tc10, tc11, tc12, tc13, tc14, tc15, tc16, tc17, tc18, tc19, tc20, tc21, tc22, tc23, tc24, tc25, tc26, tc27, tc28, tc29, tc30
        });
        tblAnalisisDeAtributos.Rows.Add(tr1);
        tblAnalisisDeAtributos.Rows.Add(tr2);
        #endregion

        List<proPlanta> _plantas = MetodosPlanta.ObtenerTodos(conZupla);
        List<proProducto> _productos = MetodosProducto.ObtenerTodos(conZupla);
        List<proProductoEspecificacion> _especificaciones = MetodosProductoEspecificacion.ObtenerTodos(conZupla).Where(esp => esp.FechaVigencia <= new DateTime(int.Parse(txtAno.Text), drpMes.SelectedIndex + 1, 1)).ToList();
        List<sgcAtributosDeCalidad> _registrosDeAtributos = MetodosAtributosDeCalidad.BuscarPorMes(drpMes.SelectedIndex + 1, int.Parse(txtAno.Text), conZupla);

        foreach (var _planta in _registrosDeAtributos.OrderBy(atr => atr.IdPlanta).GroupBy(atr => atr.IdPlanta))
        {
            TableRow trPlanta = new TableRow { };
            trPlanta.Font.Size = new FontUnit(8);
            TableCell tcPlanta = new TableCell { Text = _plantas.Where(pla => pla.Id == _planta.Key).Single().Nombre, RowSpan = _planta.GroupBy(pla => pla.IdProducto).Count(), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
            trPlanta.Cells.Add(tcPlanta);
            
            bool _primerRegistro = true;
            foreach (var _producto in _planta.GroupBy(pla => pla.IdProducto))
            {
                //// defectos criticos
                var _totalMuestras = _producto.Count();
                var _totalVasosDeMuestras = _producto.Sum(pla => pla.VasosEnEstuche);
                decimal _pesajes = 0; decimal _peso = 0;
                decimal _pesajeEstuche = 0; decimal _pesoEstuche = 0;
                foreach (var _muestra in _producto)
                {
                    if (_muestra.Peso1.HasValue)
                    {
                        _pesajes += 1;
                        _peso += _muestra.Peso1.Value;
                    }
                    if (_muestra.Peso2.HasValue)
                    {
                        _pesajes += 1;
                        _peso += _muestra.Peso1.Value;
                    }
                    if (_muestra.Peso3.HasValue)
                    {
                        _pesajes += 1;
                        _peso += _muestra.Peso1.Value;
                    }
                    if (_muestra.Peso4.HasValue)
                    {
                        _pesajes += 1;
                        _peso += _muestra.Peso1.Value;
                    }

                    if (_muestra.PesoEstuche.HasValue)
                        _pesajeEstuche += 1;
                    _pesoEstuche += _muestra.PesoEstuche.HasValue ? _muestra.PesoEstuche.Value : 0;
                }
                var _pesoPromedioVaso = _peso / _pesajes;
                var _pesoPromedioEstuche = txtAno.Text == "2015" && drpMes.SelectedItem.Text == "Marzo" && _pesajeEstuche > 0 ? _pesoEstuche / _pesajeEstuche : _pesoEstuche / _producto.Count();
                var _totalFiltracion = _producto.Where(pla => pla.Filtracion.HasValue).Sum(pla => pla.Filtracion.Value);
                var _totalDeformacion = _producto.Where(pla => pla.DeformacionDeFondoBorde.HasValue).Sum(pla => pla.DeformacionDeFondoBorde.Value);
                var _totalBloqueo = _producto.Where(pla => pla.Bloqueo.HasValue).Sum(pla => pla.Bloqueo.Value);
                var _totalContaminacion = _producto.Where(pla => pla.ContaminacionApreciable.HasValue).Sum(pla => pla.ContaminacionApreciable.Value);
                //// defectos mayores
                var _totalEspesor = _producto.Where(pla => pla.EspesorDeParedFondo.HasValue).Sum(pla => pla.EspesorDeParedFondo.Value);
                //// defectos menores
                var _totalManchas = _producto.Where(pla => pla.ManchasDeMaterialQuemado.HasValue).Sum(pla => pla.ManchasDeMaterialQuemado.Value);
                var _totalDefectos = _producto.Where(pla => pla.DefectosSuperficiales.HasValue).Sum(pla => pla.DefectosSuperficiales.Value);
                var _totalVetas = _producto.Where(pla => pla.VetasDeColor.HasValue).Sum(pla => pla.VetasDeColor.Value);
                var _totalPuntos = _producto.Where(pla => pla.PuntosNegros.HasValue).Sum(pla => pla.PuntosNegros.Value);

                proProductoEspecificacion _especificacionProducto = _especificaciones.Where(esp => esp.IdProducto == _producto.Key).OrderByDescending(esp => esp.FechaVigencia).FirstOrDefault();
                decimal _pesoVaso = ((decimal)_especificacionProducto.GrEstuche.Value / (decimal)_especificacionProducto.ProductoEstuche.Value);
                if (_producto.Key == 53)
                {
                    var x1 = _especificacionProducto.DiferenciaPorcentual;
                }
                var _pesoMinimoVaso = _especificacionProducto != null && _especificacionProducto.GrEstuche.HasValue && _especificacionProducto.ProductoEstuche.HasValue ?
                    Math.Round((((decimal)_especificacionProducto.GrEstuche.Value / (decimal)_especificacionProducto.ProductoEstuche.Value)) * (100 - _especificacionProducto.DiferenciaPorcentual) / (decimal)100, 2, MidpointRounding.ToEven) :
                    0;
                var _pesoMaximoVaso = _especificacionProducto != null && _especificacionProducto.GrEstuche.HasValue && _especificacionProducto.ProductoEstuche.HasValue ?
                    (((decimal)_especificacionProducto.GrEstuche.Value / (decimal)_especificacionProducto.ProductoEstuche.Value)) * (100 + _especificacionProducto.DiferenciaPorcentual) / (decimal)100 :
                    0;
                var _pesoMinimoEstuche = _especificacionProducto != null && _especificacionProducto.GrEstuche.HasValue ?
                    Math.Round((decimal)_especificacionProducto.GrEstuche.Value * (100 - _especificacionProducto.DiferenciaPorcentual) / (decimal)100, 2, MidpointRounding.ToEven) :
                    0;
                var _pesoMaximoEstuche = _especificacionProducto != null && _especificacionProducto.GrEstuche.HasValue ?
                    (decimal)_especificacionProducto.GrEstuche.Value * (100 + _especificacionProducto.DiferenciaPorcentual) / (decimal)100 :
                    0;
                if (_pesoPromedioVaso > 2 && _pesoPromedioVaso < 3) { }
                TableCell tcPesoPromedioVaso = new TableCell { Text = string.Format("{0:n2}", _pesoPromedioVaso), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, Wrap = false, ForeColor = _pesoPromedioVaso < _pesoMinimoVaso || _pesoPromedioVaso > _pesoMaximoVaso ? Color.Red : Color.Black };
                TableCell tcPesoMinimoVaso = new TableCell { Text = _pesoMinimoVaso != 0 ? string.Format("{0:n2}", _pesoMinimoVaso) : "", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, Wrap = false };
                TableCell tcPesoMaximoVaso = new TableCell { Text = _pesoMaximoVaso != 0 ? string.Format("{0:n2}", _pesoMaximoVaso) : "", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, Wrap = false };
                TableCell tcPesoPromedioEstuche = new TableCell { Text = string.Format("{0:n2}", _pesoPromedioEstuche), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, Wrap = false, ForeColor = _pesoPromedioEstuche < _pesoMinimoEstuche || _pesoPromedioEstuche > _pesoMaximoEstuche ? Color.Red : Color.Black };
                TableCell tcPesoMinimoEstuche = new TableCell { Text = _pesoMinimoEstuche != 0 ? string.Format("{0:n1}", _pesoMinimoEstuche) : "", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, Wrap = false };
                TableCell tcPesoMaximoEstuche = new TableCell { Text = _pesoMaximoEstuche != 0 ? string.Format("{0:n1}", _pesoMaximoEstuche) : "", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, Wrap = false };
                TableCell tcProducto = new TableCell { Text = _productos.Where(pro => pro.Id == _producto.Key).Single().CodigoProducto, HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, Wrap = false };
                TableCell tcFiltracion = new TableCell { Text = _totalFiltracion > 0 ? string.Format("{0:p}", _totalFiltracion / _totalVasosDeMuestras) : "0,00 %", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
                TableCell tcDeformacion = new TableCell { Text = _totalDeformacion > 0 ? string.Format("{0:p}", (decimal)_totalDeformacion / (decimal)_totalVasosDeMuestras) : "0,00 %", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
                TableCell tcBloqueo = new TableCell { Text = _totalBloqueo > 0 ? string.Format("{0:p}", (decimal)_totalBloqueo / (decimal)_totalVasosDeMuestras) : "0,00 %", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
                TableCell tcContaminacion = new TableCell { Text = _totalContaminacion > 0 ? string.Format("{0:p}", (decimal)_totalContaminacion / (decimal)_totalVasosDeMuestras) : "0,00 %", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
                TableCell tcDefectoCriticoMaximo = new TableCell { Text = "1,5 %", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
                TableCell tcEspesor = new TableCell { Text = _totalEspesor > 0 ? string.Format("{0:p}", (decimal)_totalEspesor / (decimal)_totalVasosDeMuestras) : "0,00 %", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
                TableCell tcDefectoMayorMaximo = new TableCell { Text = "2,5 %", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
                TableCell tcCantidadPromedio = new TableCell { Text = string.Format("{0:n2}", (decimal)_totalVasosDeMuestras / (decimal)_totalMuestras), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
                TableCell tcCantidadMinima = new TableCell { Text = _especificacionProducto.ProductoEstuche.ToString(), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
                TableCell tcCantidadMaxima = new TableCell { Text = (_especificacionProducto.ProductoEstuche + 4).ToString(), HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
                TableCell tcManchas = new TableCell { Text = _totalManchas > 0 ? string.Format("{0:p}", (decimal)_totalManchas / (decimal)_totalVasosDeMuestras) : "0,00 %", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
                TableCell tcDefectos = new TableCell { Text = _totalDefectos > 0 ? string.Format("{0:p}", (decimal)_totalDefectos / (decimal)_totalVasosDeMuestras) : "0,00 %", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };
                TableCell tcVetas = new TableCell { Text = _totalVetas > 0 ? string.Format("{0:p}", (decimal)_totalVetas / (decimal)_totalVasosDeMuestras) : "0,00 %", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, Wrap = false };
                TableCell tcPuntos = new TableCell { Text = _totalPuntos > 0 ? string.Format("{0:p}", (decimal)_totalPuntos / (decimal)_totalVasosDeMuestras) : "0,00 %", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1, Wrap = false };
                TableCell tcDefectoMenorMaximo = new TableCell { Text = "4,0 %", HorizontalAlign = HorizontalAlign.Center, BorderWidth = 1 };

                if (_primerRegistro)
                {
                    trPlanta.Cells.Add(tcProducto);
                    trPlanta.Cells.Add(tcPesoPromedioVaso);
                    trPlanta.Cells.Add(tcPesoMinimoVaso);
                    trPlanta.Cells.Add(tcPesoMaximoVaso);
                    trPlanta.Cells.Add(tcPesoPromedioEstuche);
                    trPlanta.Cells.Add(tcPesoMinimoEstuche);
                    trPlanta.Cells.Add(tcPesoMaximoEstuche);
                    trPlanta.Cells.Add(tcFiltracion);
                    trPlanta.Cells.Add(tcDeformacion);
                    trPlanta.Cells.Add(tcBloqueo);
                    trPlanta.Cells.Add(tcContaminacion);
                    trPlanta.Cells.Add(tcDefectoCriticoMaximo);
                    trPlanta.Cells.Add(tcEspesor);
                    trPlanta.Cells.Add(tcDefectoMayorMaximo);
                    trPlanta.Cells.Add(tcCantidadPromedio);
                    trPlanta.Cells.Add(tcCantidadMinima);
                    trPlanta.Cells.Add(tcCantidadMaxima);
                    trPlanta.Cells.Add(tcManchas);
                    trPlanta.Cells.Add(tcDefectos);
                    trPlanta.Cells.Add(tcVetas);
                    trPlanta.Cells.Add(tcPuntos);
                    trPlanta.Cells.Add(tcDefectoMenorMaximo);

                    tblAnalisisDeAtributos.Rows.Add(trPlanta);
                    _primerRegistro = false;
                }
                else
                {
                    TableRow trRegistro = new TableRow { };
                    trRegistro.Font.Size = new FontUnit(8);
                    trRegistro.Cells.Add(tcProducto);
                    trRegistro.Cells.Add(tcPesoPromedioVaso);
                    trRegistro.Cells.Add(tcPesoMinimoVaso);
                    trRegistro.Cells.Add(tcPesoMaximoVaso);
                    trRegistro.Cells.Add(tcPesoPromedioEstuche);
                    trRegistro.Cells.Add(tcPesoMinimoEstuche);
                    trRegistro.Cells.Add(tcPesoMaximoEstuche);
                    trRegistro.Cells.Add(tcFiltracion);
                    trRegistro.Cells.Add(tcDeformacion);
                    trRegistro.Cells.Add(tcBloqueo);
                    trRegistro.Cells.Add(tcContaminacion);
                    trRegistro.Cells.Add(tcDefectoCriticoMaximo);
                    trRegistro.Cells.Add(tcEspesor);
                    trRegistro.Cells.Add(tcDefectoMayorMaximo);
                    trRegistro.Cells.Add(tcCantidadPromedio);
                    trRegistro.Cells.Add(tcCantidadMinima);
                    trRegistro.Cells.Add(tcCantidadMaxima);
                    trRegistro.Cells.Add(tcManchas);
                    trRegistro.Cells.Add(tcDefectos);
                    trRegistro.Cells.Add(tcVetas);
                    trRegistro.Cells.Add(tcPuntos);
                    trRegistro.Cells.Add(tcDefectoMenorMaximo);

                    tblAnalisisDeAtributos.Rows.Add(trRegistro);
                }
            }
        }
    }

    protected void drpMes_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        CargarDatos();
    }
}