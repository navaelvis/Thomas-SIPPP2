<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="EvaluacionesPorProveedor.aspx.cs" Inherits="Compras_Reportes_Evaluaciones" %>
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
                    Desde: <asp:TextBox ID="txtDesde" runat="server" Font-Size="12px" OnTextChanged="txtDesde_TextChanged" AutoPostBack="true" ></asp:TextBox>
                    <ajax:MaskedEditExtender ID="mskDesde" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtDesde" ></ajax:MaskedEditExtender>
                    <ajax:CalendarExtender ID="calDesde" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtDesde" ></ajax:CalendarExtender>&nbsp;
                    Hasta: <asp:TextBox ID="txtHasta" runat="server" Font-Size="12px" OnTextChanged="txtHasta_TextChanged" AutoPostBack="true" ></asp:TextBox>
                    <ajax:MaskedEditExtender ID="mskHasta" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtHasta" ></ajax:MaskedEditExtender>
                    <ajax:CalendarExtender ID="calHasta" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtHasta" ></ajax:CalendarExtender>
                </td>
                <td style="width: 100px;"> </td>
            </tr>
            <tr>
                <td>
                    Proveedor: <asp:DropDownList ID="drpProveedores" runat="server" ></asp:DropDownList>
                </td>
                <td style="width: 100px;"> </td>
                <td>
                    <asp:Button ID="btnEvaluarProveedor" runat="server" Font-Size="12px" Text="Generar reporte" OnClick="btnEvaluarProveedor_Click" />
                </td>
            </tr>
        </table>
        
    </asp:Panel>
    <hr />
    <asp:UpdatePanel ID="updProveedores" runat="server" >
        <ContentTemplate>
            <hr />
            <div id="divReporte" runat="server" ></div>
            <br />
            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

