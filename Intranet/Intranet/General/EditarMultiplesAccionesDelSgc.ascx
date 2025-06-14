<%@ Control Language="C#" AutoEventWireup="true" CodeFile="EditarMultiplesAccionesDelSgc.ascx.cs" Inherits="General_EditarMultiplesAccionesDelSgc" ClassName="General_EditarMultiplesAccionesDelSgc" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Table ID="tblEditarAccion" runat="server" HorizontalAlign="Center" >
    <asp:TableRow>
        <asp:TableCell>
            <table>
                <tr>
                    <td style="text-align: right;" >
                        <asp:LinkButton ID="btnCerrarAccion" runat="server" Text="Cerrar" Font-Size="12px" ForeColor="Red" OnClick="btnCerrarAccion_Click" ></asp:LinkButton>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td style="width: 200px;">Número de reporte:
                                    <asp:Label ID="lblId" runat="server" Font-Size="12px" Visible="false"></asp:Label>
                                </td>
                                <td style="width: 200px;">Proceso: </td>
                                <td style="width: 200px;">Persona que detecta: </td>
                                <td style="width: 200px;">Fecha de dectección: </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblNumeroReporte" runat="server" BackColor="LightGray" Font-Bold="true" Font-Names="Calibri" Font-Size="14px" Width="125px"
                                        ></asp:Label>
                                </td>
                                <td>
                                    <asp:DropDownList ID="drpProceso" runat="server" Enabled="false" Font-Names="Calibri" Font-Size="12px" Width="125px">
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtPersonaQueDetecta" runat="server" Enabled="false" Font-Names="Calibri" Font-Size="12px" Width="125px"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtFecha" runat="server" Enabled="false" Font-Size="12px" Width="125px"></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha">
                                    </ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha">
                                    </ajax:CalendarExtender>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 200px;">Vía de detección: </td>
                                <td style="width: 200px;">Proceso al cual impacta: </td>
                                <td style="width: 200px;">Tipo acción: </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:DropDownList ID="drpViaDeteccion" runat="server" Enabled="false" Font-Names="Calibri" Font-Size="12px">
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:DropDownList ID="drpAreaImpacto" runat="server" Enabled="false" Font-Names="Calibri" Font-Size="12px">
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:DropDownList ID="drpTipoAccion" runat="server" Enabled="false" Font-Names="Calibri" Font-Size="12px">
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <br />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td >
                        <table>
                            <tr>
                                <td style="vertical-align: bottom;" >
                                    Descripción de hallazgo:
                                    <asp:Label ID="lblDescripcion" runat="server" Font-Size="10px" >
                                        (describa claramente cuál fue la situación detectada,<br />la evidencia que lo respalda, lugar donde se detectó y todo antecedente que se estme<br />necesario)
                                    </asp:Label>
                                </td>
                                <td style="vertical-align: bottom;" >
                                    Análisis de la causa:
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:TextBox ID="txtDescripcion" runat="server" Font-Size="12px" Font-Names="Calibri" TextMode="MultiLine" Width="450px" Height="100px" Enabled="false" ></asp:TextBox>
                                </td>
                                <td>
                                    <%--<ajax:TabContainer ID="tabAnalisis" runat="server" Font-Size="12px" >
                                        <ajax:TabPanel ID="tabAnalisisCausa" runat="server" Font-Size="12px" HeaderText="Analisis" >
                                                
                                        </ajax:TabPanel>
                                        <ajax:TabPanel ID="tabAnalisisCausaAdjunto" runat="server" Font-Size="12px" HeaderText="Adjunto" >

                                        </ajax:TabPanel>
                                    </ajax:TabContainer>--%>
                                    <asp:TextBox ID="txtAnalisisDeCausa" runat="server" Font-Size="12px" Font-Names="Calibri" TextMode="MultiLine" Width="450px" Height="80px" ></asp:TextBox>
                                    <br />
                                    <%--<asp:FileUpload ID="fupAnalisisAdjunto" runat="server" Font-Size="12px" Font-Names="Calibri" Width="456px" />--%>
                                    <asp:LinkButton ID="btnDescargarAdjunto" runat="server" Font-Size="12px" Font-Names="Calibri" OnClick="btnDescargarAdjunto_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Valor agregado: 
                                    <asp:Label ID="lblValorAgregado" runat="server" Font-Size="10px" >
                                        (indique el impacto que tendría aplicar la acción)
                                    </asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" >
                                    <asp:TextBox ID="txtValorAgregado" runat="server" Font-Size="12px" Font-Names="Calibri" Width="910px" TextMode="MultiLine" Height="40px" ></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" >
                                    <table style="border-spacing: 0px; padding: 0px; border-style: groove; border-width: 1px;" >
                                        <tr>
                                            <td style="text-align:center; width: 200px; " >
                                                Acción aplicar a la no<br />conformidad
                                            </td>
                                            <td style="text-align:center; width: 710px; " >
                                                <asp:RadioButtonList ID="radAccionAplicarNoConformidad" runat="server" Font-Size="12px" RepeatDirection="Horizontal" TextAlign="Left" RepeatLayout="Flow" >
                                                    <asp:ListItem Text="Corrección" Value="Corrección" ></asp:ListItem>
                                                    <asp:ListItem Text="&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Permiso de desviación" Value="PermisoDeDesviacion" ></asp:ListItem>
                                                    <asp:ListItem Text="&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Plan de acción" Value="PlanDeAccion" ></asp:ListItem>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                    </table>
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
                                    <asp:Panel ID="pnlPlanDeAccion" runat="server" Font-Size="12px" GroupingText="Plan de acción correctiva o preventiva:" Width="918px" >
                                        <asp:LinkButton ID="btnAgregarAccion" runat="server" Text="Agregar acción" Font-Size="12px" OnClick="btnAgregarAccion_Click" ></asp:LinkButton>
                                        <asp:GridView ID="grvPlanDeAccion" runat="server" Font-Size="12px" AutoGenerateColumns="false"
                                            HeaderStyle-BackColor="#8db4e3" OnDataBound="grvPlanDeAccion_DataBound"
                                            >
                                            <Columns>
                                                <asp:TemplateField ItemStyle-VerticalAlign="Top" >
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="btnNumeroDeAccion" runat="server" Text='<%# Bind("numeroAccion") %>' ToolTip='<%# Bind("id") %>' Font-Size="12px" OnClick="btnNumeroDeAccion_Click" ></asp:LinkButton>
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
                                                <asp:TemplateField HeaderText="Fecha fin" HeaderStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" Visible="false" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtEditable" runat="server" Font-Size="12px" Font-Names="Calibri" BackColor="Transparent" BorderStyle="None" Width="80px" Text='<%# Bind("editable") %>' ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <table>
                                            <tr>
                                                <td style="text-align: center;" >
                                                    Cuáles documentos de<br />calidad afecta (si aplica):
                                                </td>
                                                <td style="text-align: right;" >
                                                    <asp:TextBox ID="txtDocumentosQueAfecta" runat="server" Font-Size="12px" Width="740px" Height="25px" ></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </asp:Panel>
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
        </asp:TableCell>
    </asp:TableRow>
</asp:Table>