<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="EvaluarAspectosAnualesPorProveedor.aspx.cs" Inherits="Compras_Evaluaciones_Evaluar_aspectos_anuales" %>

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
    <asp:UpdatePanel ID="updProveedores" runat="server" style="font-size: 12px;" >
        <ContentTemplate>
            <asp:Panel ID="pnlProveedores" runat="server" GroupingText="Evaluación:" HorizontalAlign="Center" >
                Generar evaluaciones para el período <br />
                Desde: <asp:Label ID="lblDesde" runat="server" Font-Bold="true" Font-Size="15px" ></asp:Label>&nbsp;&nbsp;&nbsp;Hasta: <asp:Label ID="lblHasta" runat="server" Font-Bold="true" Font-Size="15px" ></asp:Label><br /><br />
                <br />
                <div style="height: 400px; overflow-y: scroll;">
                    <asp:GridView ID="grvProveedores" runat="server" AutoGenerateColumns="false" Font-Size="12px"
                                    HeaderStyle-BackColor="#8db4e3" HorizontalAlign="Center"
                                    OnRowDataBound="grvProveedores_RowDataBound"
                         >
                        <Columns>
                            <asp:TemplateField Visible="false" >
                                <ItemTemplate>
                                    <asp:Label ID="lblIdProveedor" runat="server" Text='<%# Bind("idProveedor") %>' ></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="proveedor" HeaderText="Proveedor" ItemStyle-HorizontalAlign="Left" />
                            <asp:TemplateField Visible="false" >
                                <ItemTemplate>
                                    <asp:Label ID="lblIdTipoProveedor" runat="server" Text='<%# Bind("idTipoProveedor") %>' ></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="tipoProveedor" HeaderText="Grupo de proveedor" ItemStyle-HorizontalAlign="Left" />
                            <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="1" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-Font-Size="9px" >
                                <HeaderTemplate>
                                    <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="DOCUMENTACIÓN<br />LEGAL" ></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:DropDownList ID="drpDocumentacion" runat="server" Font-Size="12px" style="border: none;" ToolTip="1-2-3-4-6-7-8-9-10-11-12-14-15-16" OnSelectedIndexChanged="drpDocumentacion_SelectedIndexChanged" AutoPostBack="true" >
                                        <asp:ListItem Text="" Value="0" />
                                        <asp:ListItem Text="EXCELENTE" Value="5" />
                                        <asp:ListItem Text="MUY BUENO" Value="4" />
                                        <asp:ListItem Text="BUENO" Value="3" />
                                        <asp:ListItem Text="REGULAR" Value="2" />
                                        <asp:ListItem Text="DEFICIENTE" Value="1" />
                                    </asp:DropDownList>
                                    <asp:Label ID="lblDocumentacion" runat="server" Text='<%# Bind("documentacionLegal") %>' Visible="false" ></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="8" ItemStyle-HorizontalAlign="Center"
                                HeaderStyle-Font-Size="9px" >
                                <HeaderTemplate>
                                    <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="SERVICIO<br />POST-VENTA" ></asp:Label>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:DropDownList ID="drpServicioPostVenta" runat="server" Font-Size="12px" style="border: none;" ToolTip="5-6-7-8-9-10-11-12-13-14-15-16" OnSelectedIndexChanged="drpServicioPostVenta_SelectedIndexChanged" AutoPostBack="true" >
                                        <asp:ListItem Text="" Value="0" />
                                        <asp:ListItem Text="EXCELENTE" Value="5" />
                                        <asp:ListItem Text="MUY BUENO" Value="4" />
                                        <asp:ListItem Text="BUENO" Value="3" />
                                        <asp:ListItem Text="REGULAR" Value="2" />
                                        <asp:ListItem Text="DEFICIENTE" Value="1" />
                                    </asp:DropDownList>
                                    <asp:Label ID="lblServicioPostVenta" runat="server" Text='<%# Bind("servicioPostVenta") %>' Visible="false" ></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField ItemStyle-HorizontalAlign="Left"
                                HeaderStyle-Font-Size="9px" HeaderStyle-BackColor="White" HeaderStyle-BorderColor="White" HeaderStyle-BorderWidth="1px"
                                ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="White"
                                 >
                                <ItemTemplate>
                                    <asp:Label ID="lblInforPorLinea" runat="server" ></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
                <br />
                &nbsp;
                <asp:Label ID="lblInfo" runat="server" ></asp:Label>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

