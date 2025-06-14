<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Bancos.aspx.cs" Inherits="Administracion_Bancos" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <table>
        <tr>
            <td style="width: 350px; vertical-align: top;">
                <asp:UpdatePanel ID="updBancos" runat="server" >
                    <ContentTemplate>
                        <asp:GridView ID="grvBancos" runat="server"
                            AutoGenerateColumns="false"
                            BorderStyle="None"
                            Font-Size="12px"
                            AlternatingRowStyle-BackColor="LightGray"
                            Width="340px"
                            SelectedRowStyle-BackColor="LightGreen"
                                >
                            <Columns>
                                <asp:TemplateField ShowHeader="false" HeaderStyle-BorderStyle="None" ItemStyle-BorderWidth="1px" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20px" >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="nombreDeBanco" HeaderText="Nombre del Banco" HeaderStyle-BorderWidth="1px" ItemStyle-BorderWidth="1px" HeaderStyle-BackColor="#00b0f0" ItemStyle-HorizontalAlign="Left" />
                            </Columns>
                        </asp:GridView>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnGuardar" EventName="Click" />
                    </Triggers>
                </asp:UpdatePanel>
            </td>
            <td>
                <asp:UpdatePanel ID="updEditarBanco" runat="server" >
                    <ContentTemplate>
                        <table style="background-color: aliceblue; font-size: 12px;">
                            <tr>
                                <td style="vertical-align: top;">Nombre del Banco:</td>
                                <td style="vertical-align: top;"><asp:TextBox ID="txtNombreDeBanco" runat="server" Width="325px" ></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td style="vertical-align: top;">Cuentas:</td>
                                <td>
                                    <asp:GridView ID="grvCuentas" runat="server" Width="325px"
                                        AutoGenerateColumns="false"
                                        Font-Size="12px"
                                        HeaderStyle-BackColor="#00b0f0"
                                        >
                                        <Columns>
                                            <asp:TemplateField HeaderText="Numero de cuenta" >
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtNumeroDeCuenta" runat="server" Text='<%# Bind("numeroDeCuenta") %>' ToolTip='<%# Bind("id") %>' style="" BorderWidth="0" Width="230px" ></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Tipo" >
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtTipoDeCuenta" runat="server" Text='<%# Bind("tipoDeCuenta") %>' BorderWidth="0" ></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                    <asp:ListBox ID="lstCuentas" runat="server" Width="325px" OnSelectedIndexChanged="lstCuentas_SelectedIndexChanged" AutoPostBack="true" SelectionMode="Single" Visible="false" ></asp:ListBox>
                                    <br />
                                    <asp:LinkButton ID="btnAgregarCuenta" runat="server" Text="Agregar cuenta" Font-Size="12px" OnClick="btnAgregarCuenta_Click" ></asp:LinkButton>
                                    <asp:TextBox ID="txtNumeroDeCuentaNuevo" runat="server" Width="325px" Visible="false" AutoPostBack="true" OnTextChanged="txtNumeroDeCuentaNuevo_TextChanged" ></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" CssClass="botonNuevo" />&nbsp;
                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" CssClass="botonGuardar" />&nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnAgregarCuenta" EventName="Click" />
                        <%--<asp:AsyncPostBackTrigger ControlID="txtNumeroDeCuenta" EventName="TextChanged" />--%>
                    </Triggers>
                </asp:UpdatePanel>
            </td>
        </tr>
    </table>

</asp:Content>