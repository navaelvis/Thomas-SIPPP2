using Datos;
using Datos.RRHH;
using Dominio.RRHH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Transversal.Enums;

public partial class RRHH_ActivarTrabajador : System.Web.UI.Page
{
    private Conexion conZupla = new Conexion(TipoBaseDatos.MySql);

    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        List<rrhhTrabajador> _trabajadores = MetodosTrabajador.BuscarTrabajadorPorCoincidencia(txtNombreCriterio.Text, txtCedulaCriterio.Text, conZupla);
        if (_trabajadores.Count == 0)
            return;
        else if (_trabajadores.Count == 1)
        {
            rrhhTrabajador _trabajador = _trabajadores.First();
            txtCodigo.Text = _trabajador.Codigo;
            txtNombre.Text = _trabajador.Nombre;
            txtCedula.Text = _trabajador.Cedula;
            txtClase.Text = _trabajador.Clase;
            txtCargo.Text = _trabajador.Cargo;
            txtDepartamento.Text = _trabajador.Departamento;
            chkActivo.Checked = _trabajador.Activo;
            txtFechaDesactivacion.Text = _trabajador.FechaDesactivacion.HasValue ? _trabajador.FechaDesactivacion.Value.ToShortDateString() : "";
        }
    }

    protected void btnProcesar_Click(object sender, EventArgs e)
    {

    }
}