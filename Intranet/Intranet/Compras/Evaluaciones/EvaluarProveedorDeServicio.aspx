<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="EvaluarProveedorDeServicio.aspx.cs" Inherits="Compras_Evaluaciones_EvaluarProveedorDeServicio" %>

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
            Proveedor:<br />
            <asp:DropDownList ID="drpProveedores" runat="server" OnSelectedIndexChanged="drpProveedores_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
            <br />
            <br />
            <asp:Panel ID="pnlDetalle" runat="server" GroupingText="Evaluación:" >
                <asp:GridView ID="grvDetalleOrdenCompra" runat="server" AutoGenerateColumns="false" Font-Size="12px"
                                HeaderStyle-BackColor="#8db4e3" >
                    <Columns>
                        <asp:BoundField DataField="numeroItem" HeaderText="Item" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="articulo" HeaderText="Artículo" Visible="false" />
                        <asp:BoundField DataField="cantidad" HeaderText="Cantidad solicitada" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="75px" Visible="false" />
                        <asp:TemplateField HeaderText="Cantidad recibida" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="75px" Visible="false" >
                            <ItemTemplate>
                                <asp:Label ID="txtCantidadRecibida" runat="server" Text='<%# Bind("cantidadRecibida") %>' ToolTip='<%# Bind("idTipoProveedor") %>'
                                    BorderStyle="None" style="text-align: center;"
                                    Font-Size="12px"
                                    Width="75px"  ></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="0" ItemStyle-HorizontalAlign="Center" Visible="false"
                            HeaderStyle-Font-Size="9px" >
                            <HeaderTemplate>
                                <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="DOCUMENTACIÓN<br />LEGAL" ></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpDocumentacion" runat="server" Font-Size="12px" style="border: none;" ToolTip="1-2-3-4-6-7-8-9-10-11-12-14-15-16" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="2" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" >
                            <HeaderTemplate>
                                <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="CRÉDITO" ></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpCredito" runat="server" Font-Size="12px" style="border: none;" ToolTip="1-2-3-4-6-7-9-10-12-14-15-16" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="3" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" >
                            <HeaderTemplate>
                                <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="CERT.<Br >DE CALIDAD" ></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpCertificados" runat="server" Font-Size="12px" style="border: none;" ToolTip="1-2-4-15" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="4" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" >
                            <HeaderTemplate>
                                <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="PRECIO" ></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpPrecio" runat="server" Font-Size="12px" style="border: none;" ToolTip="1-2-3-4-5-6-7-9-10-12-14-15-16" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="5" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" >
                            <HeaderTemplate>
                                <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="TIEMPO<br />DE ENTREGA" ></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpTiempoEntrega" runat="server" Font-Size="12px" style="border: none;" ToolTip="1-2-3-4-14-15-16" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="6" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" >
                            <HeaderTemplate>
                                <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="CANTIDAD" ></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpCantidad" runat="server" Font-Size="12px" style="border: none;" ToolTip="1-2-3-4-5-6-7-8-9-10-11-12-13-14-15-16" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="7" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" >
                            <HeaderTemplate>
                                <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="CARAC. DEL<br />PRODUCTO" ></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpCaracteristicas" runat="server" Font-Size="12px" style="border: none;" ToolTip="1-2-3-4-5-6-7-9-10-12-14-15-16" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="8" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" >
                            <HeaderTemplate>
                                <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="SERVICIO<br />POST-VENTA" ></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpServicioPostVenta" runat="server" Font-Size="12px" style="border: none;" ToolTip="5-6-7-8-9-10-11-12-13-14-15-16" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="9" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" >
                            <HeaderTemplate>
                                <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="TIEMPO DE INICIO DEL SERVICIO" ></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpTiempoInicioServicio" runat="server" Font-Size="12px" style="border: none;" ToolTip="5-6-7-9-10-12" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="10" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" >
                            <HeaderTemplate>
                                <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="TIEMPO DE DURACIÓN DEL SERVICIO" ></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpTiempoDuracionServicio" runat="server" Font-Size="12px" style="border: none;" ToolTip="5-6-7-9-10-12" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="11" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" >
                            <HeaderTemplate>
                                <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="CONDICIONES DE LA UNIDAD" ></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpCondicionesDeLaUnidad" runat="server" Font-Size="9px" style="border: none;" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="12" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" >
                            <HeaderTemplate>
                                <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="EVALUACIÓN DE LA EFICACIA" ></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpEvaluacioEficacia" runat="server" Font-Size="9px" style="border: none;" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="13" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" >
                            <HeaderTemplate>
                                <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="EVALUACIÓN DE LA ACCIÓN DE FORMACIÓN" ></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpEvaluacionFormacion" runat="server" Font-Size="9px" style="border: none;" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderStyle-BackColor="Orange" AccessibleHeaderText="14" ItemStyle-HorizontalAlign="Center"
                            HeaderStyle-Font-Size="9px" >
                            <HeaderTemplate>
                                <asp:Label ID="lbl" runat="server" CssClass="vertical" Text="ACUERDO DE<br />SERVICIO" ></asp:Label>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:DropDownList ID="drpAcuerdoServicio" runat="server" Font-Size="12px" style="border: none;" ToolTip="8-11-13" >
                                    <asp:ListItem Text="" Value="0" />
                                    <asp:ListItem Text="EXCELENTE" Value="5" />
                                    <asp:ListItem Text="MUY BUENO" Value="4" />
                                    <asp:ListItem Text="BUENO" Value="3" />
                                    <asp:ListItem Text="REGULAR" Value="2" />
                                    <asp:ListItem Text="DEFICIENTE" Value="1" />
                                </asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <asp:Table ID="tblDetalleOredenCompra" runat="server" Font-Size="12px" CellSpacing="0" ></asp:Table>
                <br />
                <br />
                <br />
                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="12px" OnClick="btnGuardar_Click" />
                &nbsp;
                <asp:Label ID="lblInfo" runat="server" ></asp:Label>
            </asp:Panel>
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

