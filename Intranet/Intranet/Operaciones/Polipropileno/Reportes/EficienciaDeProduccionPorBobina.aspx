<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="EficienciaDeProduccionPorBobina.aspx.cs" Inherits="Operaciones_Poliestireno_Reportes_DiarioIndicadoresProduccionPP_EficienciaDeProduccionPorBobina" %>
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
                    Producto: <asp:DropDownList ID="drpProductos" runat="server" ></asp:DropDownList>
                </td>
                <td style="width: 100px;"> </td>
                <td>
                    <asp:Button ID="btnGenerarReporte" runat="server" Font-Size="12px" Text="Generar reporte" OnClick="btnGenerarReporte_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <hr />
    <asp:UpdatePanel ID="updProductos" runat="server" >
        <ContentTemplate>
            <hr />
            <div id="divReporte" runat="server" ></div>
            <br />
            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
    <asp:Panel ID="pnlErrorInfo" runat="server" Font-Size="12px" HorizontalAlign="Center" BackColor="White" >
        <br />
        Se produjo un error al generar el reporte.<br />
        Revise la información relacionada con la bobina<br />
        n° <asp:Label ID="lblNumeroDeBobina" runat="server" ></asp:Label> producida el día <asp:Label ID="lblFechaDeBobina" runat="server" ></asp:Label>
        <br />
        <br />
        <asp:Button ID="btnErrorInfo" runat="server" Text="Confirmar" Font-Size="12px" />
    </asp:Panel>
    <asp:Button ID="btn" runat="server" BackColor="White" BorderStyle="None" Enabled="false" />
    <ajax:ModalPopupExtender ID="modErrorInfo" runat="server"
        TargetControlID="btn"
        PopupControlID="pnlErrorInfo"
        CancelControlID="btnErrorInfo"
        BackgroundCssClass="modalEmpacadores"
            ></ajax:ModalPopupExtender>
</asp:Content>