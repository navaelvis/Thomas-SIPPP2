<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="RegistroDeConteo.aspx.cs" Inherits="Inventario_ProductosTerminados_InventarioFisico_RegistroDeConteo" %>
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
    <asp:UpdatePanel ID="updRegistroDeConteo" runat="server" >
        <ContentTemplate>
            <asp:Panel ID="pnlPorEstiba" runat="server" Font-Size="12px" GroupingText="Registo por estiba:" >
                <table style="font-size: 12px;">
                    <tr style="vertical-align: top;"><td>Almacen:</td><td>Locación:</td><td>Producto:</td><td>Cantidad:</td><td>Lote:</td></tr>
                    <tr>
                        <td><asp:DropDownList ID="drpAlmacen" runat="server" OnSelectedIndexChanged="drpAlmacen_SelectedIndexChanged" AutoPostBack="true" Width="100px" ></asp:DropDownList></td>
                        <td><asp:DropDownList ID="drpLocacion" runat="server" Width="200px" OnSelectedIndexChanged="drpLocacion_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList></td>
                        <td><asp:DropDownList ID="drpProducto" runat="server" Width="200px" ></asp:DropDownList></td>
                        <td><asp:TextBox ID="txtCantidad" runat="server" Width="50px" ></asp:TextBox><asp:RegularExpressionValidator ID="regCantidad" runat="server" ControlToValidate="txtCantidad" ErrorMessage="*" ValidationExpression="\d+" ></asp:RegularExpressionValidator> </td>
                        <td><asp:TextBox ID="txtLote" runat="server" Width="100px" ></asp:TextBox></td>
                        <td><asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="12px" OnClick="btnGuardar_Click" /></td>
                    </tr>
                </table>
            </asp:Panel>
            <asp:Panel ID="pnlPorNivel" runat="server" Font-Size="12px" GroupingText="Registo por nivel:" >
                <table>
                    <tr style="vertical-align: top;"><td>Almacen:</td><td>Locación:</td><td>Estiba desde:</td><td>Estiba hasta:</td><td>Producto:</td><td>Cantidad:</td></tr>
                    <tr>
                        <td><asp:DropDownList ID="drpAlmacenPorNivel" runat="server" OnSelectedIndexChanged="drpAlmacenPorNivel_SelectedIndexChanged" AutoPostBack="true" Width="100px" ></asp:DropDownList></td>
                        <td><asp:DropDownList ID="drpLocacionPorNivel" runat="server" Width="200px" OnSelectedIndexChanged="drpLocacionPorNivel_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList></td>
                        <td><asp:DropDownList ID="drpEstibaDesdePorNivel" runat="server" ></asp:DropDownList></td>
                        <td><asp:DropDownList ID="drpEstibaHastaPorNivel" runat="server" ></asp:DropDownList></td>
                        <td><asp:DropDownList ID="drpProductoPorNivel" runat="server" Width="200px" ></asp:DropDownList></td>
                        <td><asp:TextBox ID="txtCantidadPorNivel" runat="server" Width="50px" ></asp:TextBox><asp:RegularExpressionValidator ID="regCantidadPorNivel" runat="server" ControlToValidate="txtCantidadPorNivel" ErrorMessage="*" ValidationExpression="\d+" ></asp:RegularExpressionValidator> </td>
                        <td><asp:TextBox ID="txtLotePorNivel" runat="server" Width="100px" ></asp:TextBox></td>
                        <td><asp:Button ID="btnGuardarPorNivel" runat="server" Text="Guardar" Font-Size="12px" OnClick="btnGuardarPorNivel_Click" /></td>
                    </tr>
                </table>
            </asp:Panel>
            <br />
            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

