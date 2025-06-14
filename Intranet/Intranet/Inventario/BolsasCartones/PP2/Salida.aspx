<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Salida.aspx.cs" Inherits="Inventario_BolsasCartones_PP2_Salida" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <asp:Image ID="a" runat="server" />
                    <img id="imgProgressBar" runat="server" alt="" src="~/Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updSalida" runat="server" >
        <ContentTemplate>
            <table style="font-size: 12px;">
                <tr style="vertical-align: top;"><td>Almacén:</td><td>Locación:</td><%--<td>Producto:</td>--%><%--<td>Estibado:</td>--%><%--<td>Estiba<br />Competa:</td>--%><td>Cantidad:</td><td>Número de lote:</td></tr>
                <tr>
                    <td><asp:DropDownList ID="drpAlmacen" runat="server" Width="100px" ></asp:DropDownList></td>
                    <td><asp:DropDownList ID="drpLocacion" runat="server" Width="200px" OnSelectedIndexChanged="drpLocacion_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList></td>
                    <%--<td><asp:DropDownList ID="drpArticulo" runat="server" Width="200px" OnSelectedIndexChanged="drpArticulo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList></td>--%>
                    <%--<td><asp:DropDownList ID="drpEstibado" runat="server" Width="100px" OnSelectedIndexChanged="drpEstibado_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList></td>--%>
                    <%--<td><asp:CheckBox ID="chkCompleta" runat="server" Checked="true" OnCheckedChanged="chkCompleta_CheckedChanged" AutoPostBack="true" /></td>--%>
                    <td><asp:TextBox ID="txtCantidad" runat="server" Width="50px" OnTextChanged="txtCantidad_TextChanged" AutoPostBack="true" ></asp:TextBox><asp:RegularExpressionValidator ID="regCantidad" runat="server" ControlToValidate="txtCantidad" ErrorMessage="*" ValidationExpression="\d+(\,\d*)?|\,\d+" ></asp:RegularExpressionValidator></td>
                    <%--<td><asp:TextBox ID="txtNumeroDeLote" runat="server" Width="100px" AutoPostBack="true" OnTextChanged="txtNumeroDeLote_TextChanged" ></asp:TextBox></td>--%>
                    <td><asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="12px" OnClick="btnGuardar_Click" /></td>
                </tr>
            </table>
            <br />
            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

