using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class General_EditarMultiplesAccionesDelSgc : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
    }

    //private void MarcarLineaComoSeleccionada(string pId)
    //{
    //    lblId.Text = pId;
    //    foreach (GridViewRow fila in grvAcciones.Rows)
    //    {
    //        if (((LinkButton)fila.Cells[0].Controls[1]).ToolTip == pId)
    //            grvAcciones.SelectedIndex = fila.RowIndex;
    //    }
    //}

    protected void btnDescargarAdjunto_Click(object sender, EventArgs e)
    {

    }

    protected void btnAgregarAccion_Click(object sender, EventArgs e)
    {

    }

    protected void btnNumeroDeAccion_Click(object sender, EventArgs e)
    {

    }

    protected void grvPlanDeAccion_DataBound(object sender, EventArgs e)
    {

    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {

    }

    protected void btnCerrarAccion_Click(object sender, EventArgs e)
    {
        this.Controls.Add(new LiteralControl("Text dentro del evento click en [Cerrar]"));
    }
}