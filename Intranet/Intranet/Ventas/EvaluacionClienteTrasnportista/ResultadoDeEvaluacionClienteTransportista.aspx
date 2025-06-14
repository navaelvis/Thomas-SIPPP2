<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ResultadoDeEvaluacionClienteTransportista.aspx.cs" Inherits="Ventas_EvaluacionClienteTrasnportista_ResultadoDeEvaluacionClienteTransportista" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Panel ID="pnlParámetros" runat="server" GroupingText="Parámetros:" Font-Size="12px" >
        <table>
            <tr>
                <td>
                    Período:<br />
                    Desde: <asp:TextBox ID="txtDesde" runat="server" Font-Size="12px" ></asp:TextBox>
                    <ajax:MaskedEditExtender ID="mskDesde" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtDesde" ></ajax:MaskedEditExtender>
                    <ajax:CalendarExtender ID="calDesde" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtDesde" ></ajax:CalendarExtender>&nbsp;
                    Hasta: <asp:TextBox ID="txtHasta" runat="server" Font-Size="12px" ></asp:TextBox>
                    <ajax:MaskedEditExtender ID="mskHasta" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtHasta" ></ajax:MaskedEditExtender>
                    <ajax:CalendarExtender ID="calHasta" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtHasta" ></ajax:CalendarExtender>
                </td>
                <td style="width: 100px;"> </td>
            </tr>
            <tr>
                <td>
                    Transporte: <asp:DropDownList ID="drpTransporte" runat="server" ></asp:DropDownList>
                </td>
                <td style="width: 100px;"> </td>
                <td>
                    <asp:Button ID="btnGenerarReporte" runat="server" Font-Size="12px" Text="Generar reporte" OnClick="btnGenerarReporte_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <asp:UpdatePanel ID="updEvaluacion" runat="server" >
        <ContentTemplate>
            <hr />
            <div id="divReporte" runat="server" ></div>
            <br />
            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>