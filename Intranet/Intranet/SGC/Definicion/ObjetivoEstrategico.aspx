<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ObjetivoEstrategico.aspx.cs" Inherits="SGC_Definicion_ObjetivoEstrategico" %>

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
    <asp:Table ID="tblTipoAccion" runat="server" BackColor="AliceBlue" >
        <asp:TableRow>
            <asp:TableCell VerticalAlign="Top"  >
                <asp:UpdatePanel ID="updLstObjetivoEstrategicos" runat="server" >
                    <ContentTemplate>
                        <asp:Label ID="lblObjetivoEstrategicos" runat="server" Text="Objetivos estratégico:" Font-Size="11px" ></asp:Label>
                        <asp:GridView ID="grvObjetivoEstrategicos" runat="server" ShowHeader="false" Font-Size="11px" BackColor="LightGray"
                            AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" >
                            <Columns>
                                <asp:TemplateField >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="codigoObjetivoEstrategico" ItemStyle-Width="100px" ItemStyle-Wrap="true" />
                                <asp:BoundField DataField="descripcion" ItemStyle-Width="300px" ItemStyle-Wrap="true" />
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
                <asp:UpdatePanel ID="updEdiObjetivoEstrategico" runat="server" >
                    <ContentTemplate>
                        <asp:Table ID="tblEdiObjetivoEstrategico" runat="server" Font-Size="11px" >
                            <asp:TableRow>
                                <asp:TableCell>
                                    <asp:Label ID="lblId" runat="server" Text="" Visible="false" ></asp:Label>
                                    <asp:Label ID="lblCodigo" runat="server" Text="Código de objetivo<br />estratégico: " ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell>
                                    <asp:TextBox ID="txtCodigoObjetivoEstrategico" runat="server" Font-Size="11px" Width="410px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <asp:Label ID="lblDescripcion" runat="server" Text="Descripción: " ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell>
                                    <asp:TextBox ID="txtDescripcion" runat="server" Font-Size="11px" Width="410px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <asp:Label ID="lblActivo" runat="server" Text="Activo" ></asp:Label>
                                    <asp:CheckBox ID="chkActivo" runat="server" />
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <br />
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="2" HorizontalAlign="Center">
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

