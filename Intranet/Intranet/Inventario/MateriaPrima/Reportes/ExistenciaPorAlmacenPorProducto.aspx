<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ExistenciaPorAlmacenPorProducto.aspx.cs" Inherits="Inventario_MateriaPrima_Reportes_ExistenciaPorAlmacenPorProducto" %>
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
    <asp:Panel ID="pnlParametros" runat="server" Font-Size="12px" GroupingText="Parámetros:" >
        <table>
            <tr>
                <td>
                    A la fecha:
                </td>
                <td>
                    <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" Width="70px" ></asp:TextBox>
                    <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                    <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                </td>
            </tr>
            <tr style="vertical-align:top;">
                <td>
                    Almacen:
                </td>
                <td>
                    <asp:DropDownList ID="drpAlmacenes" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpAlmacenes_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList><br />
                    <asp:ListBox ID="lstAlmacenes" runat="server" Font-Size="12px" OnSelectedIndexChanged="lstAlmacenes_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                </td>
                <td>
                    <asp:DropDownList ID="drpArticulos" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpArticulos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList><br />
                    <asp:ListBox ID="lstArticulos" runat="server" Font-Size="12px" OnSelectedIndexChanged="lstArticulos_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                </td>
                <td>
                    <asp:Button ID="btnGenerarReporte" runat="server" OnClick="btnGenerarReporte_Click" Font-Size="12px" Text="Generar reporte" />
                </td>
            </tr>
        </table>
    </asp:Panel>
    <hr />
</asp:Content>

