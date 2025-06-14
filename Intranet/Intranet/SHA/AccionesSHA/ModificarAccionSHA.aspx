<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ModificarAccionSHA.aspx.cs" Inherits="SHA_Acciones_ModificarAccionSHA" %>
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
    <%--<asp:UpdatePanel ID="updAcciones" runat="server" >
        <Triggers>
            <asp:PostBackTrigger ControlID="btnGuardar" />
        </Triggers>
        <ContentTemplate>--%>
            <asp:Panel ID="pnlEditarAccion" runat="server" GroupingText="Editar acción:" Font-Size="12px" Font-Names="Calibri" BackColor="AliceBlue" >
                <asp:Table runat="server" HorizontalAlign="Center" >
                <asp:TableRow>
                <asp:TableCell>
                <table>
                    <tr>
                        <td>
                            <table>
                                <tr>
                                    <td style="width: 200px;">Número de reporte:
                                        <asp:Label ID="lblId" runat="server" Font-Size="12px" Visible="false"></asp:Label>
                                    </td>
                                    <td style="width: 200px;">Área al cual afecta: </td>
                                    <td style="width: 200px;">Persona que detecta: </td>
                                    <td style="width: 200px;">Fecha de detección: </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtCriterioDeBusqueda" runat="server" Font-Names="Calibri" Font-Size="14px" ToolTip="Ingrese el año y el correlativo. Ej.: 14-002" Visible="true" Width="50px"></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="mskCriterioDeBusqueda" runat="server" Mask="99-999" TargetControlID="txtCriterioDeBusqueda" ></ajax:MaskedEditExtender>
                                        <asp:LinkButton ID="btnNumeroReporte" runat="server" BackColor="LightGray" Font-Bold="true" Font-Names="Calibri" Font-Size="14px" Visible="false" Width="125px"
                                            OnClick="btnNumeroReporte_Click" Font-Underline="false" ></asp:LinkButton>
                                        <asp:ImageButton ID="btnBuscarAccion" runat="server" ImageUrl="~/Images/search.gif" OnClick="btnBuscarAccion_Click" />
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="drpProceso" runat="server" Font-Names="Calibri" Font-Size="12px" Width="125px">
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtPersonaQueDetecta" runat="server" Font-Names="Calibri" Font-Size="12px" Width="125px"></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" Width="125px" ReadOnly="true" ></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha">
                                        </ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha">
                                        </ajax:CalendarExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" style="width: 200px;">Lugar específico: </td>
                                    <td style="width: 200px;">Mecanismo de detección: </td>
                                </tr>
                                <tr>
                                    <td colspan="3" >
                                        <asp:TextBox ID="txtLugarEspecifico" runat="server" Font-Size="12px" Font-Names="Calibri" Width="530px" ></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="drpViaDeteccion" runat="server" Font-Names="Calibri" Font-Size="12px" Width="125px" ></asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="6" style="width: 200px;">Referencia: </td>
                                </tr>
                                <tr>
                                    <td colspan="6">
                                        <asp:TextBox ID="txtReferencia" runat="server" Font-Size="12px" Font-Names="Calibri" Width="530px" ></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr >
                        <td >
                            <table>
                                <tr>
                                    <td>
                                        Situación detectada:<br />
                                        <asp:TextBox ID="txtSituacionDetectada" runat="server" Font-Size="12px" Font-Names="Calibri" TextMode="MultiLine" Width="730px" Height="100px" ></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" >
                            <table>
                                <tr>
                                    <td>
                                        <asp:UpdatePanel ID="updPlanAccion" runat="server" Visible="false" >
                                            <ContentTemplate>
                                                <asp:Panel ID="pnlPlanDeAccion" runat="server" Font-Size="12px" GroupingText="Plan de acción:" Width="750px" >
                                                    <asp:LinkButton ID="btnAgregarAccion" runat="server" Text="Agregar acción" Font-Size="12px" OnClick="btnAgregarAccion_Click" ></asp:LinkButton>
                                                    <asp:GridView ID="grvPlanDeAccion" runat="server" Font-Size="12px" AutoGenerateColumns="false"
                                                        HeaderStyle-BackColor="#8db4e3" 
                                                        >
                                                        <Columns>
                                                            <asp:TemplateField ItemStyle-VerticalAlign="Top" >
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="btnNumeroDeAccion" runat="server" Text='<%# Bind("numeroAccion") %>' ToolTip='<%# Bind("id") %>' Font-Size="12px" ></asp:LinkButton>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Acción" HeaderStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtDescripcion" runat="server" Font-Size="12px" Font-Names="Calibri" BackColor="Transparent" TextMode="MultiLine" BorderStyle="None" Width="500px" Text='<%# Bind("accion") %>' ></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Responsable(s)" HeaderStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtResponsable" runat="server" Font-Size="12px" Font-Names="Calibri" BackColor="Transparent" TextMode="MultiLine" BorderStyle="None" Text='<%# Bind("responsable") %>' Width="202px" ></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Fecha inicio" HeaderStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtFechaDeInicio" runat="server" Font-Size="12px" Font-Names="Calibri" BackColor="Transparent" BorderStyle="None" Width="80px" Text='<%# Bind("fechaInicio") %>' ></asp:TextBox>
                                                                    <ajax:MaskedEditExtender ID="mskFechaDeInicio" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaDeInicio" ></ajax:MaskedEditExtender>
                                                                    <ajax:CalendarExtender ID="calFechaDeInicio" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaDeInicio" ></ajax:CalendarExtender>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Fecha fin" HeaderStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtFechaDeFin" runat="server" Font-Size="12px" Font-Names="Calibri" BackColor="Transparent" BorderStyle="None" Width="80px" Text='<%# Bind("fechaFin") %>' ></asp:TextBox>
                                                                    <ajax:MaskedEditExtender ID="mskFechaDeFin" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaDeFin" ></ajax:MaskedEditExtender>
                                                                    <ajax:CalendarExtender ID="calFechaDeFin" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaDeFin" ></ajax:CalendarExtender>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </asp:Panel>
                                                </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />&nbsp;
                            <asp:Label ID="lblError" runat="server" Text="" Font-Size="12px" ></asp:Label>
                        </td>
                    </tr>
                </table>
                </asp:TableCell></asp:TableRow></asp:Table></asp:Panel><ajax:RoundedCornersExtender ID="rndPnlEditarAccion" runat="server" Corners="All" Radius="5" TargetControlID="pnlEditarAccion" ></ajax:RoundedCornersExtender>
        <%--</ContentTemplate>
    </asp:UpdatePanel>--%>
</asp:Content>