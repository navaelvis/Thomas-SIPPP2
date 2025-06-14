<%@ Control Language="C#" AutoEventWireup="true" CodeFile="DetalleDeMedicion.ascx.cs" Inherits="SGC_Indicadores_DetalleDeMedicion" %>

<table id="tblDetalle" runat="server" style="margin: auto; background-color: aliceblue;">
    <tr>
        <td colspan="4">
            <table>
                <tr>
                    <td style="text-align: left;" >Meta:</td>
                    <td style="text-align: left;" >Resultado de la medición:</td>
                    <td style="text-align: left;" >Planificado:</td>
                    <td style="text-align: left;" >Ejecutado:</td>
                </tr>
                <tr>
                    <td style="text-align: left;" >
                        <asp:TextBox ID="txtMeta" runat="server" ReadOnly="true" BackColor="LightGray" Font-Bold="true" style="text-align: center;" Width="218px" ></asp:TextBox>
                    </td>
                    <td style="text-align: left;" >
                        <asp:TextBox ID="txtResultadoDeMedicion" runat="server" Font-Bold="true" style="text-align: center;" Width="218px" ></asp:TextBox>
                    </td>
                    <td style="text-align: left;" >
                        <asp:TextBox ID="txtPlanificado" runat="server" Font-Bold="true" style="text-align: center;" Width="218px" ></asp:TextBox>
                    </td>
                    <td style="text-align: left;" >
                        <asp:TextBox ID="txtEjecutado" runat="server" Font-Bold="true" style="text-align: center;" Width="218px" ></asp:TextBox>
                    </td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td style="text-align: left;" colspan="2" >
            Análisis de datos:
        </td>
        <td style="text-align: left;" colspan="2" >
            Observaciones:
        </td>
    </tr>
    <tr>
        <td style="text-align: left;" colspan="2" >
            <asp:TextBox ID="txtAnalisisDeDatos" runat="server" TextMode="MultiLine" Width="400px" Height="200px" Font-Names="Arial" Font-Size="14px" ></asp:TextBox>
        </td>
        <td style="text-align: left;" colspan="2" >
            <asp:TextBox ID="txtObservaciones" runat="server" TextMode="MultiLine" Width="400px" Height="200px" ></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td style="text-align: center;" colspan="4" >
            Accion para su seguimiento:
        </td>
    </tr>
    <tr>
        <td style="text-align: center;" colspan="4" >
            <asp:TextBox ID="txtAccionParaSeguimiento" runat="server" style="text-align: center;" ></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td style="text-align: center;" colspan="4" >
            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
        </td>
    </tr>
</table>
