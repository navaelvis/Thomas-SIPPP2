<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ProveedoresActivos.aspx.cs" Inherits="Compras_Reportes_ProveedoresActivos" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Panel ID="pnlParámetros" runat="server" GroupingText="Parámetros:" Font-Size="12px" >
        <table>
            <tr>
                <td>
                    Desde: <asp:TextBox ID="txtDesde" runat="server" Font-Bold="true" Width="110px" Font-Size="11px" OnTextChanged="txtDesde_TextChanged" ></asp:TextBox>
                    <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtDesde" DefaultView="Months" ></ajax:CalendarExtender>
                    Hasta: <asp:TextBox ID="txtHasta" runat="server" Font-Bold="true" Width="110px" Font-Size="11px" OnTextChanged="txtHasta_TextChanged" ></asp:TextBox>
                    <ajax:CalendarExtender ID="calFechaHasta" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtHasta" DefaultView="Months" ></ajax:CalendarExtender>
                    Crítico: <asp:CheckBox ID="chkCritico" runat="server" />
                </td>
                <td style="width: 100px;"> </td>
                <td>
                    <asp:Button ID="btnGenerarReporte" runat="server" Font-Size="12px" Text="Generar reporte" OnClick="btnGenerarReporte_Click" />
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

