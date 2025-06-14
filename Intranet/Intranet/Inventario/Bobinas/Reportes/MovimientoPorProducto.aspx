<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="MovimientoPorProducto.aspx.cs" Inherits="Inventario_Bobinas_Reportes_MovimientoPorProducto" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Panel ID="pnlParametros" runat="server" Font-Size="12px" GroupingText="Parámetros:" >
        <table>
            <tr>
                <td>
                    Producto:
                </td>
                <td>
                    <asp:DropDownList ID="drpProductos" runat="server" Font-Size="12px" ></asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>
                    Desde:
                </td>
                <td>
                    <asp:TextBox ID="txtFechaDesde" runat="server" Font-Size="12px" Width="70px" ></asp:TextBox>
                    <ajax:MaskedEditExtender ID="mskFechaDesde" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaDesde" ></ajax:MaskedEditExtender>
                    <ajax:CalendarExtender ID="calFechaDesde" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaDesde" ></ajax:CalendarExtender>
                </td>
                <td>
                    Hasta:
                </td>
                <td>
                    <asp:TextBox ID="txtFechaHasta" runat="server" Font-Size="12px" Width="70px" ></asp:TextBox>
                    <ajax:MaskedEditExtender ID="mskFechaHasta" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaHasta" ></ajax:MaskedEditExtender>
                    <ajax:CalendarExtender ID="calFechaHasta" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaHasta" ></ajax:CalendarExtender>
                </td>
            </tr>
            <tr style="vertical-align:top;">
                <td>
                    Almacen:
                </td>
                <td>
                    <asp:DropDownList ID="drpAlmacenes" runat="server" Font-Size="12px" ></asp:DropDownList><br />
                </td>
            </tr>
        </table>
        <br />
        <asp:Button ID="btnGenerarReporte" runat="server" OnClick="btnGenerarReporte_Click" Font-Size="12px" Text="Generar reporte" />
    </asp:Panel>
    <hr />
    <div id="divReporte" runat="server" ></div>
</asp:Content>

