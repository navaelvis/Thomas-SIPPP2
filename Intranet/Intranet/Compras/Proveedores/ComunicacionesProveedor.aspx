<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ComunicacionesProveedor.aspx.cs" Inherits="Compras_Proveedores_ComunicacionesProveedor" %>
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
    <%--<asp:UpdatePanel ID="updProveedores" runat="server" >
        <ContentTemplate>--%>
            <table style="font-size:12px; background-color:aliceblue; margin: auto;">
                <tr>
                    <td style="vertical-align: top; margin: auto;">
                        <asp:Panel ID="pnlProveedores" runat="server" GroupingText="Proveedores:" ScrollBars="Vertical" Height="300px" Width="950px"  >
                            <asp:Table ID="tblParámetros" runat="server" >
                                <asp:TableRow>
                                    <asp:TableCell>
                                        Nombre:
                                    </asp:TableCell>
                                    <asp:TableCell>
                                        <asp:TextBox ID="txtNombre" runat="server" Font-Size="12px" Width="100px" ></asp:TextBox>
                                    </asp:TableCell>
                                    <asp:TableCell>
                                        Razon social:
                                    </asp:TableCell>
                                    <asp:TableCell>
                                        <asp:TextBox ID="txtRazonSicial" runat="server" Font-Size="12px" Width="200px" ></asp:TextBox>
                                    </asp:TableCell>
                                    <asp:TableCell>
                                        RIF:
                                    </asp:TableCell>
                                    <asp:TableCell>
                                        <asp:TextBox ID="txtRIF" runat="server" Font-Size="12px" Width="250px" ></asp:TextBox>
                                    </asp:TableCell>
                                    <asp:TableCell>
                                        <asp:Button ID="btnBuscarProveedor" runat="server" Text="Buscar" OnClick="btnBuscarProveedor_Click" />
                                    </asp:TableCell>
                                </asp:TableRow>
                            </asp:Table>
                            <br />
                            <asp:GridView ID="grvProveedores" runat="server" ShowHeader="false" Font-Size="12px" BackColor="LightGray" Width="900px"
                                AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" SelectedRowStyle-BackColor="GreenYellow" >
                                <Columns>
                                    <asp:TemplateField>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="nombreProveedor" />
                                    <asp:BoundField DataField="razonSocial" />
                                    <asp:BoundField DataField="rif" />
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td style="vertical-align: top; width: 750px;">
                        <asp:Panel ID="pnlComunicaciones" runat="server" GroupingText="Comunicaciones:" >
                            <asp:GridView ID="grvComunicaciones" runat="server" Font-Size="12px" HeaderStyle-BackColor="#00b0f0"
                                AutoGenerateColumns="false" OnSelectedIndexChanged="grvComunicaciones_SelectedIndexChanged" OnRowCommand="grvComunicaciones_RowCommand" >
                                <Columns>
                                    <asp:TemplateField HeaderText="Fecha" HeaderStyle-Width="75px" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtFecha" runat="server" Text='<%# Bind("fecha") %>' ToolTip='<%# Bind("id") %>' Width="70px" ></asp:TextBox>
                                            <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                                            <ajax:CalendarExtender ID="calFecha" runat="server" PopupPosition="BottomLeft" TargetControlID="txtFecha" Format="dd/MM/yyyy" ></ajax:CalendarExtender>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Observación" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtObservacion" runat="server" Text='<%# Bind("observacion") %>' TextMode="MultiLine" Width="350px" Height="70px" ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Documento" HeaderStyle-Width="400px" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnAbrirArchivo" runat="server" Text="Abrir documento"
                                                ToolTip='<%# Bind("archivo") %>'
                                                Visible='<%# Eval("archivo").ToString() == "" ? false : true %>'
                                                OnClick="btnAbrirArchivo_Click" ></asp:LinkButton>
                                            <asp:FileUpload ID="fileUpload" runat="server" ToolTip='<%# Bind("archivo") %>'
                                                Visible='<%# Eval("archivo").ToString() == "" ? true : false %>' />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:ButtonField Text="X" ItemStyle-Font-Underline="true" ItemStyle-ForeColor="Red" />
                                </Columns>
                            </asp:GridView>
                            <asp:Button ID="btnAgregarArchivo" runat="server" Text="Agregar" OnClick="btnAgregarArchivo_Click" Enabled="false" />
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: center;" >
                        <br />
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />
                    </td>
                </tr>
                <tr>
                    <td >
                        <asp:Label ID="lblInfo" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>
                    </td>
                </tr>
            </table>
    <ajax:ModalPopupExtender ID="modDocumento" runat="server" TargetControlID="lblModal" CancelControlID="btnCerrarModal" PopupControlID="pnlDocumento" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
    <asp:Panel ID="pnlDocumento" runat="server" HorizontalAlign="Center" >
        <table style="background-color: white;">
            <tr style="text-align: center;">
                <td><asp:LinkButton ID="btnCerrarModal" runat="server" Text="Volver" Font-Underline="false" Font-Size="13px" ></asp:LinkButton></td>
                <td></td>
            </tr>
            <tr>
                <td id="tcDocumento" runat="server" >
                    
                </td>
                <td></td>
            </tr>
        </table>
    </asp:Panel>
    <asp:Label ID="lblModal" runat="server" ></asp:Label>
<%--        </ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>

