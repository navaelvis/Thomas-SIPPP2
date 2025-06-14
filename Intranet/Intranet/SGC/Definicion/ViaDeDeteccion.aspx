<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ViaDeDeteccion.aspx.cs" Inherits="SGC_Definicion_ViaDeteccion" %>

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
    <asp:Table ID="tblViaDeteccion" runat="server" BackColor="AliceBlue" >
        <asp:TableRow>
            <asp:TableCell VerticalAlign="Top"  >
                <asp:UpdatePanel ID="updLstViaDeteccions" runat="server" >
                    <ContentTemplate>
                        <asp:Label ID="lblViaDeteccions" runat="server" Text="Vías de detección:" Font-Size="11px" ></asp:Label>
                        <asp:GridView ID="grvViaDeteccions" runat="server" ShowHeader="false" Font-Size="11px" BackColor="LightGray"
                            AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" >
                            <Columns>
                                <asp:TemplateField >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="codigoViaDeteccion" />
                                <asp:BoundField DataField="descripcion" />
                            </Columns>
                            <SelectedRowStyle BackColor="AliceBlue" BorderWidth="1px" />
                        </asp:GridView>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </asp:TableCell>
            <asp:TableCell>
                &nbsp;&nbsp;&nbsp;
            </asp:TableCell>
            <asp:TableCell VerticalAlign="Top" >
                <asp:UpdatePanel ID="updEdiViaDeteccion" runat="server" >
                    <ContentTemplate>
                        <asp:Table ID="tblEdiViaDeteccion" runat="server" Font-Size="11px" >
                            <asp:TableRow>
                                <asp:TableCell>
                                    <asp:Label ID="lblId" runat="server" Text="" Visible="false" ></asp:Label>
                                    <asp:Label ID="lblCodigo" runat="server" Text="Código vía de detección: " ></asp:Label>
                                    <asp:TextBox ID="txtCodigoViaDeteccion" runat="server" Font-Size="11px" ></asp:TextBox>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblDescripcion" runat="server" Text="Descripción: " ></asp:Label>
                                    <asp:TextBox ID="txtDescripcion" runat="server" Font-Size="11px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    Activa: <asp:CheckBox ID="chkActiva" runat="server" />&nbsp;&nbsp;
                                    Calidad: <asp:CheckBox ID="chkCalidad" runat="server" />&nbsp;&nbsp;
                                    SHA: <asp:CheckBox ID="chkSHA" runat="server" />
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <asp:Panel ID="pnlAplicaA" runat="server" GroupingText="Aplica a:" >
                                        <asp:Table HorizontalAlign="Center" >
                                            <asp:TableRow>
                                                <asp:TableCell>
                                                    Acciones: <asp:CheckBox ID="chkAcciones" runat="server" />
                                                </asp:TableCell>
                                                <asp:TableCell>
                                                    Mejoras: <asp:CheckBox ID="chkMejoras" runat="server" />
                                                </asp:TableCell>
                                                <asp:TableCell>
                                                    PNC: <asp:CheckBox ID="chkPNC" runat="server" />
                                                </asp:TableCell>
                                            </asp:TableRow>
                                        </asp:Table>
                                    </asp:Panel>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <br />
                                    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" Font-Size="11px" OnClick="btnNuevo_Click" />
                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />
                                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" Font-Size="11px" OnClick="btnEliminar_Click" />
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <asp:Label ID="lblError" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>                                    
                                </asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </ContentTemplate>
                    <Triggers>
                    </Triggers>
                </asp:UpdatePanel>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
</asp:Content>

