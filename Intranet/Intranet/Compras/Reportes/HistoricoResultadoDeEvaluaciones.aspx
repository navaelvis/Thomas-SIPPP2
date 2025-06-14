<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="HistoricoResultadoDeEvaluaciones.aspx.cs" Inherits="Compras_Reportes_HistoricoResultadoDeEvaluaciones" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Panel ID="pnlParametros" runat="server" Font-Size="12px" GroupingText="Parámetros:" >
        <table>
            <tr>
                <td>
                    Proveedor:
                </td>
                <td>
                    <asp:DropDownList ID="drpProveedores" runat="server" Font-Size="12px" ></asp:DropDownList>
                </td>
            </tr>
            <%--<tr>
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
            </tr>--%>
        </table>
        <br />
        <asp:Button ID="btnGenerarReporte" runat="server" OnClick="btnGenerarReporte_Click" Font-Size="12px" Text="Generar reporte" />
    </asp:Panel>
    <hr />
    <div id="divReporte" runat="server" ></div>
</asp:Content>

