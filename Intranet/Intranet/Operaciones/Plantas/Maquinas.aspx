<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Maquinas.aspx.cs" Inherits="Operaciones_Plantas_Maquinas" %>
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
    <asp:Table ID="tblMaquinas" runat="server" BackColor="AliceBlue" >
        <asp:TableRow runat="server" >
            <asp:TableCell runat="server" VerticalAlign="Top"  >
                <asp:UpdatePanel ID="updLstMaquinas" runat="server" >
                    <ContentTemplate>
                        <asp:Label ID="lblMaquinas" runat="server" Text="Maquinas:" Font-Size="11px" ></asp:Label>
                        <asp:GridView ID="grvMaquinas" runat="server" ShowHeader="false" Font-Size="11px" BackColor="LightGray"
                            AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" >
                            <Columns>
                                <asp:TemplateField >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="nombre" ItemStyle-Width="50px" />
                                <asp:BoundField DataField="nombrePlanta" ItemStyle-Width="50px"  />
                            </Columns>
                            <SelectedRowStyle BackColor="AliceBlue" BorderWidth="1px" />
                        </asp:GridView>
                    </ContentTemplate>
                    <Triggers>
                    </Triggers>
                </asp:UpdatePanel>
            </asp:TableCell>
            <asp:TableCell runat="server" >
                &nbsp;&nbsp;&nbsp;
            </asp:TableCell>
            <asp:TableCell runat="server" VerticalAlign="Top" >
                <asp:UpdatePanel ID="updEdiMaquina" runat="server" >
                    <ContentTemplate>
                        <asp:Table ID="tblEdiMaquina" runat="server" Font-Size="11px" >
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblId" runat="server" Text="" Visible="false" ></asp:Label>
                                    <asp:Label ID="lblNombre" runat="server" Text="Nombre de la máquina: " ></asp:Label>
                                    <asp:TextBox ID="txtNombre" runat="server" Font-Size="11px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblPlanta" runat="server" Text="Planta: " ></asp:Label>
                                    <asp:DropDownList ID="drpPlanta" runat="server" Font-Size="11px" ></asp:DropDownList>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    Capacidad instalada (ciclos/min):
                                    <asp:TextBox ID="txtCapacidadInstalada" runat="server" Font-Size="11px" MaxLength="2" Width="20px" OnTextChanged="txtCapacidadInstalada_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    Tolerancia (%): 
                                    <asp:TextBox ID="txtTolerancia" runat="server" Font-Size="11px" Width="25px" OnTextChanged="txtCapacidadInstalada_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <asp:Panel ID="pnlProductos" runat="server" GroupingText="Productos:" >
                                        <asp:GridView ID="grvProductos" runat="server" AutoGenerateColumns="false" BackColor="White" OnDataBound="grvProductos_DataBound" >
                                            <HeaderStyle BackColor="#00b0f0" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Producto" >
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkProducto" runat="server" Text='<%# Bind("codigoProducto") %>' Font-Size="11px" OnClick="lnkProducto_Click" ></asp:LinkButton>
                                                        <asp:Label ID="lblId" runat="server" Text='<%# Bind("id") %>' Font-Size="11px" Visible="false" ></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Velocidad<br />(ciclos/min)" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtVelocidadTrabajo" runat="server" Font-Size="11px" Width="50px" BorderStyle="None" Text='<%# Bind("velocidadTrabajo") %>' style="text-align:center;" OnTextChanged="txtVelocidadTrabajo_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                        <asp:RegularExpressionValidator ID="valVelocidadTrabajo" runat="server" ControlToValidate="txtVelocidadTrabajo" ValidationExpression="[0-9]?[0-9](\,[0-9][0-9]?)?" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                        <ajax:TextBoxWatermarkExtender ID="txtExtVelocidadTrabajo" runat="server" TargetControlID="txtVelocidadTrabajo" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="% de<br />utilización" ItemStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtUtilizacion" runat="server" Font-Size="11px" Width="20px" BorderStyle="None" Text="" style="text-align:center;" ReadOnly="true" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Capacidad<br />T1" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtCapacidadT1" runat="server" Font-Size="11px" Width="50px" BorderStyle="None" Text='<%# Bind("capacidadT1") %>' style="text-align:center;" OnPreRender="txtCapacidadT1_PreRender" ></asp:TextBox>
                                                        <asp:RegularExpressionValidator ID="valCapacidadT1" runat="server" ControlToValidate="txtCapacidadT1" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                        <ajax:TextBoxWatermarkExtender ID="txtExtCapacidadT1" runat="server" TargetControlID="txtCapacidadT1" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Capacidad<br />T2" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtCapacidadT2" runat="server" Font-Size="11px" Width="50px" BorderStyle="None" Text='<%# Bind("capacidadT2") %>' style="text-align:center;" OnPreRender="txtCapacidadT2_PreRender" ></asp:TextBox>
                                                        <asp:RegularExpressionValidator ID="valCapacidadT2" runat="server" ControlToValidate="txtCapacidadT2" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                        <ajax:TextBoxWatermarkExtender ID="txtExtCapacidadT2" runat="server" TargetControlID="txtCapacidadT2" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Capacidad<br />T3" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtCapacidadT3" runat="server" Font-Size="11px" Width="50px" BorderStyle="None" Text='<%# Bind("capacidadT3") %>' style="text-align:center;" OnPreRender="txtCapacidadT3_PreRender" ></asp:TextBox>
                                                        <asp:RegularExpressionValidator ID="valCapacidadT3" runat="server" ControlToValidate="txtCapacidadT3" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                        <ajax:TextBoxWatermarkExtender ID="txtExtCapacidadT3" runat="server" TargetControlID="txtCapacidadT3" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Total día" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtTotalDia" runat="server" Font-Size="11px" Width="50px" BorderStyle="None" Text='<%# Bind("totalDia") %>' style="text-align:center;" ReadOnly="true" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <asp:LinkButton ID="btnAgregarProducto" runat="server" Text="Agregar" Font-Size="11px" ></asp:LinkButton>
                                        <ajax:ModalPopupExtender ID="modExtProducto" runat="server" TargetControlID="btnAgregarProducto" CancelControlID="lstExtProductos" PopupControlID="pnlExtProductos" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                    </asp:Panel>
                                    <br />
                                    <asp:Panel ID="pnlProductosPrograma" runat="server" GroupingText="Valores para la programación de la produccón:" >
                                        <asp:GridView ID="grvProductosPrograma" runat="server" AutoGenerateColumns="false" BackColor="White" OnDataBound="grvProductosPrograma_DataBound" >
                                            <HeaderStyle BackColor="#00b0f0" />
                                            <Columns>
                                                <asp:TemplateField HeaderText="Producto" >
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkProductoPrograma" runat="server" Text='<%# Bind("codigoProducto") %>' Font-Size="11px" OnClick="lnkProductoPrograma_Click" ></asp:LinkButton>
                                                        <asp:Label ID="lblIdPrograma" runat="server" Text='<%# Bind("id") %>' Font-Size="11px" Visible="false" ></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Velocidad<br />(ciclos/min)" Visible="false" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtVelocidadTrabajoPrograma" runat="server" Font-Size="11px" Width="50px" BorderStyle="None" Text='<%# Bind("velocidadTrabajo") %>' style="text-align:center;" OnTextChanged="txtVelocidadTrabajo_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                        <asp:RegularExpressionValidator ID="valVelocidadTrabajoPrograma" runat="server" ControlToValidate="txtVelocidadTrabajoPrograma" ValidationExpression="[0-9]?[0-9](\,[0-9][0-9]?)?" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                        <ajax:TextBoxWatermarkExtender ID="txtExtVelocidadTrabajoPrograma" runat="server" TargetControlID="txtVelocidadTrabajoPrograma" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="% de<br />utilización" ItemStyle-HorizontalAlign="Center" Visible="false" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtUtilizacionPrograma" runat="server" Font-Size="11px" Width="20px" BorderStyle="None" Text="" style="text-align:center;" ReadOnly="true" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Capacidad<br />T1" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtCapacidadT1Programa" runat="server" Font-Size="11px" Width="50px" BorderStyle="None" Text='<%# Bind("capacidadT1") %>' style="text-align:center;" OnPreRender="txtCapacidadT1_PreRender" OnTextChanged="txtCapacidad_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                        <asp:RegularExpressionValidator ID="valCapacidadT1Programa" runat="server" ControlToValidate="txtCapacidadT1Programa" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                        <ajax:TextBoxWatermarkExtender ID="txtExtCapacidadT1Programa" runat="server" TargetControlID="txtCapacidadT1Programa" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Capacidad<br />T2" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtCapacidadT2Programa" runat="server" Font-Size="11px" Width="50px" BorderStyle="None" Text='<%# Bind("capacidadT2") %>' style="text-align:center;" OnPreRender="txtCapacidadT2_PreRender" OnTextChanged="txtCapacidad_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                        <asp:RegularExpressionValidator ID="valCapacidadT2Programa" runat="server" ControlToValidate="txtCapacidadT2Programa" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                        <ajax:TextBoxWatermarkExtender ID="txtExtCapacidadT2Programa" runat="server" TargetControlID="txtCapacidadT2Programa" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Capacidad<br />T3" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtCapacidadT3Programa" runat="server" Font-Size="11px" Width="50px" BorderStyle="None" Text='<%# Bind("capacidadT3") %>' style="text-align:center;" OnPreRender="txtCapacidadT3_PreRender" OnTextChanged="txtCapacidad_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                        <asp:RegularExpressionValidator ID="valCapacidadT3Programa" runat="server" ControlToValidate="txtCapacidadT3Programa" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                        <ajax:TextBoxWatermarkExtender ID="txtExtCapacidadT3Programa" runat="server" TargetControlID="txtCapacidadT3Programa" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Total día" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtTotalDiaPrograma" runat="server" Font-Size="11px" Width="50px" BorderStyle="None" Text='<%# Bind("totalDia") %>' style="text-align:center;" ReadOnly="true" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <asp:LinkButton ID="btnAgregarProductoPrograma" runat="server" Text="Agregar" Font-Size="11px" ></asp:LinkButton>
                                        <ajax:ModalPopupExtender ID="modExtProductoPrograma" runat="server" TargetControlID="btnAgregarProductoPrograma" CancelControlID="lstExtProductosPrograma" PopupControlID="pnlExtProductosPrograma" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                    </asp:Panel>
                                    <asp:Panel ID="pnlMoldes" runat="server" GroupingText="Moldes:" Visible="false" >
                                        <asp:ListBox ID="lstMoldes" runat="server" Font-Size="11px" Visible="false" ></asp:ListBox>
                                        <asp:LinkButton ID="btnAgregarMolde" runat="server" Text="Agregar" Font-Size="11px" ></asp:LinkButton>
                                        <asp:LinkButton ID="btnQuitarMolde" runat="server" Text="Quitar" Font-Size="11px" OnClick="btnQuitarMolde_Click" ></asp:LinkButton>
                                        <ajax:ModalPopupExtender ID="modExtMolde" runat="server" TargetControlID="btnAgregarMolde" CancelControlID="lstExtMoldes" PopupControlID="pnlMolde" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                    </asp:Panel>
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
                        <asp:Panel ID="pnlMolde" runat="server" Visible="false" >
                            <asp:ListBox ID="lstExtMoldes" runat="server" Font-Size="11px" OnSelectedIndexChanged="lstExtMoldes_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                        </asp:Panel>
                        <asp:Panel ID="pnlExtProductos" runat="server" >
                            <asp:ListBox ID="lstExtProductos" runat="server" Font-Size="11px" Height="400px" OnSelectedIndexChanged="lstExtProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                        </asp:Panel>
                        <asp:Panel ID="pnlExtProductosPrograma" runat="server" >
                            <asp:ListBox ID="lstExtProductosPrograma" runat="server" Font-Size="11px" Height="400px" OnSelectedIndexChanged="lstExtProductosPrograma_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                        </asp:Panel>
                    </ContentTemplate>
                    <Triggers>
                    </Triggers>
                </asp:UpdatePanel>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
</asp:Content>

