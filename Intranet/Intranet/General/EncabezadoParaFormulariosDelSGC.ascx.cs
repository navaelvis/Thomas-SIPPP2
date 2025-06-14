using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class General_EncabezadoParaFormulariosDelSGC : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        lblTituloDelFormulario.Text = _tituloDelFormulario;
        lblCodigoDelFormulario.Text = _codigoDelFormulario;
        lblFecha.Text = _fecha;
        lblRevision.Text = _revision;
        lblPaginaActual.Text = _paginaActual;
        lblTotalDePaginas.Text = _totalDePaginas;

        tblEncabezado.Width = (_anchoDelTitulo > 0 ? _anchoDelTitulo : 500).ToString() + "px;";
    }

    #region Propiedades del encabezado
    private string _tituloDelFormulario;
    public string TituloDelFormulario
    {
        get { return _tituloDelFormulario; }
        set { _tituloDelFormulario = value; }
    }

    private string _codigoDelFormulario;
    public string CodigoDelFormulario
    {
        get { return _codigoDelFormulario; }
        set { _codigoDelFormulario = value; }
    }

    private string _fecha;
    public string Fecha
    {
        get { return _fecha; }
        set { _fecha = value; }
    }

    private string _revision;
    public string Revision
    {
        get { return _revision; }
        set { _revision = value; }
    }

    private string _paginaActual;
    public string PaginaActual
    {
        get { return _paginaActual; }
        set { _paginaActual = value; }
    }

    private string _totalDePaginas;
    public string TotalDePaginas
    {
        get { return _totalDePaginas; }
        set { _totalDePaginas = value; }
    }

    private int _anchoDelTitulo;
    public int AnchoDelTitulo
    {
        get { return _anchoDelTitulo; }
        set { _anchoDelTitulo = value; }
    }

    #endregion
}