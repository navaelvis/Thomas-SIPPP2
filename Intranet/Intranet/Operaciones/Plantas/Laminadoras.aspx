<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Laminadoras.aspx.cs" Inherits="Operaciones_Plantas_Laminadoras" %>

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
    <asp:Table ID="tblLaminadoras" runat="server" BackColor="AliceBlue" >
        <asp:TableRow runat="server" >
            <asp:TableCell runat="server" VerticalAlign="Top"  >
                <asp:UpdatePanel ID="updLstLaminadoras" runat="server" >
                    <ContentTemplate>
                        <asp:Label ID="lblLaminadoras" runat="server" Text="Laminadoras:" Font-Size="11px" ></asp:Label>
                        <asp:GridView ID="grvLaminadoras" runat="server" ShowHeader="false" Font-Size="11px" BackColor="LightGray"
                            AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" >
                            <Columns>
                                <asp:TemplateField >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="codigoLaminadora" />
                                <asp:BoundField DataField="descripcion" />
                            </Columns>
                            <SelectedRowStyle BackColor="AliceBlue" BorderWidth="1px" />
                        </asp:GridView>
                    </ContentTemplate>
                    <Triggers>
                        <%--<asp:AsyncPostBackTrigger ControlID="grvLaminadoras" EventName="RowCommand" />--%>
                    </Triggers>
                </asp:UpdatePanel>
            </asp:TableCell>
            <asp:TableCell runat="server" >
                &nbsp;&nbsp;&nbsp;
            </asp:TableCell>
            <asp:TableCell runat="server" VerticalAlign="Top" >
                <asp:UpdatePanel ID="updEdiLaminadora" runat="server" >
                    <ContentTemplate>
                        <asp:Table ID="tblEdiLaminadora" runat="server" Font-Size="11px" >
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblId" runat="server" Text="" Visible="false" ></asp:Label>
                                    <asp:Label ID="lblCodigo" runat="server" Text="Código de producto: " ></asp:Label>
                                    <asp:TextBox ID="txtCodigo" runat="server" Font-Size="11px" ></asp:TextBox>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblDescripcion" runat="server" Text="Descripción: " ></asp:Label>
                                    <asp:TextBox ID="txtDescripcion" runat="server" Font-Size="11px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblCapacidad" runat="server" Text="Capacidad: " ></asp:Label>
                                    <asp:TextBox ID="txtCapacidad" runat="server" Font-Size="11px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblPlanta" runat="server" Text="Planta: " ></asp:Label>
                                    <asp:DropDownList ID="drpPlanta" runat="server" Font-Size="11px" ></asp:DropDownList>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <br />
                                    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" Font-Size="11px" OnClick="btnNuevo_Click" />
                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />
                                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" Font-Size="11px" OnClick="btnEliminar_Click" />
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblError" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>                                    
                                </asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </ContentTemplate>
                    <Triggers>
                        <%--<asp:AsyncPostBackTrigger ControlID="lstLaminadoras" EventName="SelectedIndexChanged" />--%>
                    </Triggers>
                </asp:UpdatePanel>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
</asp:Content>