<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Aspectos.aspx.cs" Inherits="Compras_Evaluaciones_Aspectos" %>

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
    <asp:Table ID="tblAspecto" runat="server" BackColor="AliceBlue" >
        <asp:TableRow>
            <asp:TableCell VerticalAlign="Top"  >
                <asp:UpdatePanel ID="updLstAspectos" runat="server" >
                    <ContentTemplate>
                        <asp:Label ID="lblTiposProveedor" runat="server" Text="Aspectos de evaluación:" Font-Size="11px" ></asp:Label>
                        <asp:GridView ID="grvAspectos" runat="server" ShowHeader="false" Font-Size="11px" BackColor="LightGray"
                            AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" >
                            <Columns>
                                <asp:TemplateField >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="codigoAspecto" />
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
                <asp:UpdatePanel ID="updEdiAspecto" runat="server" >
                    <ContentTemplate>
                        <asp:Table ID="tblEdiAspecto" runat="server" Font-Size="11px" >
                            <asp:TableRow>
                                <asp:TableCell style="vertical-align: top;" >
                                    <asp:Label ID="lblId" runat="server" Text="" Visible="false" ></asp:Label>
                                    <asp:Label ID="lblCodigo" runat="server" Text="Códigode aspecto de evaluación: " ></asp:Label>
                                    <asp:TextBox ID="txtCodigoAspecto" runat="server" Font-Size="11px" Width="150px" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell style="vertical-align: top;" >
                                    &nbsp;&nbsp;
                                    <asp:Label ID="lblDescripcion" runat="server" Text="Descripción: " ></asp:Label>
                                </asp:TableCell>
                                <asp:TableCell style="vertical-align: top;" >
                                    <asp:TextBox ID="txtDescripcion" runat="server" Font-Size="11px" Height="100px" Width="300px" TextMode="MultiLine" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell ColumnSpan="3" >
                                    <asp:Panel ID="pnlTipoProveedor" runat="server" GroupingText="Tipos de proveedor que aplican:" Font-Size="12px" >
                                        <asp:DropDownList ID="drpTiposProveedor" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpTiposProveedor_SelectedIndexChanged" Width="150px" AutoPostBack="true" ></asp:DropDownList>
                                        <br />
                                        <asp:GridView ID="grvTiposProveedor" runat="server" AutoGenerateColumns="false"
                                            AlternatingRowStyle-BackColor="LightGray" HeaderStyle-BackColor="#00b0f0"
                                            >
                                            <Columns>
                                                <asp:TemplateField HeaderText="Tipo" >
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTipoProveedor" runat="server" Font-Size="12px" ToolTip='<%# Bind("idTipoProveedor") %>' Text='<%# Bind("codigoTipoProveedor") %>' ></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Peso específico" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtTipoProveedor" runat="server" Font-Size="12px" BorderStyle="None" style="text-align: center;" Text='<%# Bind("pesoEspecifico") %>' ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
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

