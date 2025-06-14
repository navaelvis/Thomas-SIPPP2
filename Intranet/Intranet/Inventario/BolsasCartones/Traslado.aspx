<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Traslado.aspx.cs" Inherits="Inventario_BolsasCartones_Traslado" %>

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
    <asp:UpdatePanel ID="updTraslado" runat="server" >
        <ContentTemplate>
            <asp:Panel ID="pnlDesde" runat="server" GroupingText="Ubicación origen:" Font-Size="12px" >
                <table style="font-size: 12px;">
                    <tr style="vertical-align: top;"><td>Almacén:</td><td>Locación:</td><td>Producto:</td><td>Estibado:</td><td>Estiba<br />Competa:</td><td>Cantidad:</td></tr>
                    <tr>
                        <td><asp:DropDownList ID="drpAlmacenOrigen" runat="server" OnSelectedIndexChanged="drpAlmacenOrigen_SelectedIndexChanged" AutoPostBack="true" Width="100px" ></asp:DropDownList></td>
                        <td><asp:DropDownList ID="drpLocacionOrigen" runat="server" Width="200px" OnSelectedIndexChanged="drpLocacionOrigen_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList></td>
                        <td><asp:DropDownList ID="drpProductoOrigen" runat="server" Width="200px" OnSelectedIndexChanged="drpProductoOrigen_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList></td>
                        <%--<td><asp:DropDownList ID="drpEstibadoOrigen" runat="server" Width="100px" OnSelectedIndexChanged="drpEstibadoOrigen_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList></td>--%>
                        <%--<td><asp:CheckBox ID="chkCompletaOrigen" runat="server" Checked="true" OnCheckedChanged="chkCompletaOrigen_CheckedChanged" AutoPostBack="true" /></td>--%>
                        <td><asp:TextBox ID="txtCantidadOrigen" runat="server" Width="50px" Enabled="false" ></asp:TextBox><asp:RegularExpressionValidator ID="regCantidadOrigen" runat="server" ControlToValidate="txtCantidadOrigen" ErrorMessage="*" ValidationExpression="\d+" ></asp:RegularExpressionValidator> </td>
                        
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlHasta" runat="server" GroupingText="Ubicación destino:" Font-Size="12px" >
                <table style="font-size: 12px;">
                    <tr style="vertical-align: top;"><td>Almacén:</td><td>Locación:</td></tr>
                    <tr>
                        <td><asp:DropDownList ID="drpAlmacenDestino" runat="server" OnSelectedIndexChanged="drpAlmacenDestino_SelectedIndexChanged" AutoPostBack="true" Width="100px" ></asp:DropDownList></td>
                        <td><asp:DropDownList ID="drpLocacionDestino" runat="server" Width="200px" OnSelectedIndexChanged="drpLocacionDestino_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList></td>
                    </tr>
                </table>
            </asp:Panel>
            <br />
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="12px" OnClick="btnGuardar_Click" />
            <br />
            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

