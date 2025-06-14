<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ModificarAccion.aspx.cs" Inherits="SGC_Acciones_ModificarAccion" %>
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
                                    <td style="width: 200px;">Proceso: </td>
                                    <td style="width: 200px;">Persona que detecta: </td>
                                    <%--<td style="width: 200px;">Fecha de dectección: </td>--%>
                                    <td style="width: 200px;">Fecha de creación: </td>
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
                                        <asp:DropDownList ID="drpViaDeteccion" runat="server" Font-Names="Calibri" Font-Size="12px">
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
                                <tr id="trTipoProductoNoConforme" runat="server" visible="false" >
                                    <td colspan="4" >
                                        <table style="border-spacing: 0px; padding: 0px; border-style: groove; border-width: 1px;" >
                                            <tr>
                                                <td style="text-align:center; width: 200px; " >
                                                    Tipo de Producto No<br />Conforme
                                                </td>
                                                <td style="text-align:center; width: 600px;" >
                                                    <asp:RadioButtonList ID="radTipoProductoNoConforme" runat="server" Enabled="false" Font-Size="12px" RepeatDirection="Horizontal" TextAlign="Left" RepeatLayout="Flow" ></asp:RadioButtonList>
                                                </td>
                                            </tr>
                                        </table>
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
                        <td>
                            <asp:Label ID="lblResumenHallazgo" runat="server" Text="Referencia:" ></asp:Label>
                            <asp:TextBox ID="txtReferenciaHallazgo" runat="server" Font-Size="12px" Font-Names="Calibri" Width="480px" ></asp:TextBox>
                        </td>
                        <td>
                                        
                        </td>
                    </tr>
                    <tr id="trDatosPreventivaCorrectiva" runat="server" >
                        <td >
                            <table>
                                <tr>
                                    <td style="vertical-align: top;" >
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
                                    <td style="vertical-align: top;" >
                                        <asp:TextBox ID="txtDescripcion" runat="server" Font-Size="12px" Font-Names="Calibri" TextMode="MultiLine" Width="450px" Height="100px" Enabled="true" ></asp:TextBox>
                                        <br />
                                        <%--<asp:LinkButton ID="btnDescargarAdjuntoDelHallazgo" runat="server" Font-Size="12px" Font-Names="Calibri" OnClick="btnDescargarAdjuntoDelHallazgo_Click" />--%>
                                        <asp:GridView ID="grvAdjuntosDelHallazgo" runat="server" 
                                            AutoGenerateColumns="false"
                                            Font-Size="12px"
                                            ShowHeader="false"
                                            BorderStyle="None"
                                            >
                                            <Columns>
                                                <asp:TemplateField ItemStyle-BorderStyle="None">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkDescargarAdjuntoDelHallazgo" runat="server" Font-Size="12px" Font-Underline="false" Text='<%# Bind("adjunto") %>' ToolTip='<%# Bind("codigoDelAdjunto") %>' OnClick="lnkDescargarAdjuntoDelHallazgo_Click" ></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                    <td style="vertical-align: top;">
                                        <asp:TextBox ID="txtAnalisisDeCausa" runat="server" Font-Size="12px" Font-Names="Calibri" TextMode="MultiLine" Width="450px" Height="100px" ></asp:TextBox>
                                        <br />
                                        <%--<asp:FileUpload ID="fupAnalisisAdjunto" runat="server" Font-Size="12px" Font-Names="Calibri" Width="456px" />
                                        <asp:LinkButton ID="btnDescargarAdjunto" runat="server" Font-Size="12px" Font-Names="Calibri" OnClick="btnDescargarAdjunto_Click" />--%>
                                        <asp:GridView ID="grvAdjuntosDelAnalisis" runat="server" OnRowDataBound="grvAdjuntosDelAnalisis_RowDataBound"
                                            AutoGenerateColumns="false"
                                            Font-Size="12px"
                                            ShowHeader="false"
                                            BorderStyle="None"
                                            >
                                            <Columns>
                                                <asp:TemplateField ItemStyle-BorderStyle="None">
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lnkEliminarAdjuntoDelAnalisis" runat="server" Font-Size="12px" Font-Underline="false" Text="X" ForeColor="Red" ToolTip='<%# Bind("id") %>' OnClick="lnkEliminarAdjuntoDelAnalisis_Click" Visible="false" ></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-BorderStyle="None">
                                                    <ItemTemplate>
                                                        <asp:FileUpload ID="fupAdjuntoDelAnalisis" runat="server" Font-Size="12px" Font-Names="Calibri" Width="456px" Visible="false" />
                                                        <asp:LinkButton ID="lnkDescargarAdjuntoDelAnalisis" runat="server" Font-Size="12px" Font-Underline="false" Text='<%# Bind("adjunto") %>' ToolTip='<%# Bind("codigoDelAdjunto") %>' OnClick="lnkDescargarAdjuntoDelAnalisis_Click" ></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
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
                                                    <%--Acción aplicar a la no<br />conformidad/PNC--%>
                                                    Acción aplicar al PNC
                                                </td>
                                                <td style="text-align:center; width: 710px; " >
                                                    <asp:CheckBoxList ID="chkPNC" runat="server" AutoPostBack="true" OnSelectedIndexChanged="chkPNC_SelectedIndexChanged" Font-Size="12px" RepeatDirection="Horizontal" TextAlign="Left" RepeatLayout="Flow" >
                                                        <asp:ListItem Text="Acciones para abordar nuevos riesgos y/o oportunidades" Value="Acciones para abordar nuevos riesgos y/o oportunidades" ></asp:ListItem>
                                                        <asp:ListItem Text="&nbsp;&nbsp;&nbsp;&nbsp;Acciones Correctivas" Value="Acciones Correctivas" ></asp:ListItem>
                                                        <asp:ListItem Text="&nbsp;&nbsp;&nbsp;&nbsp;Concesión, liberación" Value="Concesión, liberación" ></asp:ListItem>
                                                        <asp:ListItem Text="&nbsp;&nbsp;&nbsp;Permiso de desviación" Value="Permiso de desviación" ></asp:ListItem>
                                                        <asp:ListItem Text="&nbsp;&nbsp;&nbsp;Corrección" Value="Corrección" ></asp:ListItem>
                                                    </asp:CheckBoxList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align:center; width: 200px; " ></td>
                                                <td style="text-align:center; width: 710px; " >
                                                    <asp:RadioButtonList ID="radAccionAplicarNoConformidad" runat="server" Font-Size="12px" RepeatDirection="Horizontal" TextAlign="Left" RepeatLayout="Flow" Visible="false" >
                                                        <%--<asp:ListItem Text="Corrección" Value="Corrección" ></asp:ListItem>
                                                        <asp:ListItem Text="&nbsp;&nbsp;&nbsp;Permiso de desviación" Value="PermisoDeDesviacion" ></asp:ListItem>
                                                        <asp:ListItem Text="&nbsp;&nbsp;&nbsp;Plan de acción" Value="PlanDeAccion" ></asp:ListItem>
                                                        <asp:ListItem Text="&nbsp;&nbsp;&nbsp;Concesión" Value="Concesion" ></asp:ListItem>--%>
                                                        <asp:ListItem Text="Reclasificación" Value="Reclasificación" ></asp:ListItem>
                                                        <asp:ListItem Text="&nbsp;&nbsp;&nbsp;Reproceso" Value="Reproceso" ></asp:ListItem>
                                                        <asp:ListItem Text="&nbsp;&nbsp;&nbsp;Desecho" Value="Desecho" ></asp:ListItem>
                                                    </asp:RadioButtonList>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr id="trDatosMejora" runat="server" visible="false" >
                        <td>
                            <table>
                                <tr>
                                    <td colspan="2" style="text-align: center; background-color: lightgray;" >
                                        <asp:Label ID="lblDescripcionMejora" runat="server"
                                            Text="Descipción de la mejora (describa claramente qué es lo que se desea mejorar, evidencia que respalda dicha información,<br /> lugar donde se aplicará y todo antecedente que se estime necesario)." >
                                        </asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="text-align: center; vertical-align: middle;" >
                                        Estado actual:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtEstadoActual" runat="server" Font-Size="12px" Font-Names="Calibri" TextMode="MultiLine" Width="795px" ></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="text-align: center; vertical-align: middle;" >
                                        Estado esperado:
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtEstadoEsperado" runat="server" Font-Size="12px" Font-Names="Calibri" TextMode="MultiLine" Width="795px" ></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td>
                                        <asp:GridView ID="grvAdjuntosDelEstadoEsperado" runat="server" OnRowDataBound="grvAdjuntosDelEstadoEsperado_RowDataBound"
                                            AutoGenerateColumns="false"
                                            Font-Size="12px"
                                            ShowHeader="false"
                                            BorderStyle="None"
                                            >
                                            <Columns>
                                                <asp:TemplateField ItemStyle-BorderStyle="None">
                                                    <ItemTemplate>
                                                        <asp:FileUpload ID="fupAdjuntoDelEstadoEsperado" runat="server" Font-Size="12px" Font-Names="Calibri" Width="456px" />
                                                        <asp:LinkButton ID="lnkDescargarAdjuntoDelEstadoEsperado" runat="server" Font-Size="12px" Font-Underline="false" Text='<%# Bind("adjunto") %>' ToolTip='<%# Bind("codigoDelAdjunto") %>' OnClick="lnkDescargarAdjuntoDelEstadoEsperado_Click" ></asp:LinkButton>
                                                        <br />
                                                        <asp:Label ID="lblAdjuntoDelEstadorEsperado" runat="server" Font-Size="11px" ></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" >
                                        <table style="border-spacing: 0px; padding: 0px; border-style: groove; border-width: 1px;" >
                                            <tr>
                                                <td style="text-align:center; width: 200px; " >
                                                    Acción aplicar a la mejora
                                                </td>
                                                <td style="text-align:center; width: 710px; " >
                                                    <asp:CheckBoxList ID="chkMejora" runat="server" AutoPostBack="true" OnSelectedIndexChanged="chkMejora_SelectedIndexChanged" Font-Size="12px" RepeatDirection="Horizontal" TextAlign="Left" RepeatLayout="Flow" >
                                                        <asp:ListItem Text="Acciones para abordar nuevos riesgos y/o oportunidades" Value="Acciones para abordar nuevos riesgos y/o oportunidades" ></asp:ListItem>
                                                        <asp:ListItem Text="&nbsp;&nbsp;Proyecto de mejora" Value="Proyecto de mejora" ></asp:ListItem>
                                                        <asp:ListItem Text="&nbsp;&nbsp;Proyecto de innovación" Value="Proyecto de innovación" ></asp:ListItem>
                                                    </asp:CheckBoxList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align:center;" colspan="2" >
                                                    <table id="tblCamposProyectosDeMejora" runat="server" visible="false" >
                                                        <tr>
                                                            <td style="text-align: right;">
                                                                Tipo:
                                                            </td>
                                                            <td style="text-align: left;">
                                                                <asp:DropDownList ID="drpTiposDeProyectosDeMejora" runat="server" Visible="false" Width="680px" >
                                                                    <asp:ListItem Text="Desarrollo tecnológico" Value="DesarrolloTecnologico" ></asp:ListItem>
                                                                    <asp:ListItem Text="Desarrollo de nuevos productos / procesos o servicios" Value="DesarrolloProducto" ></asp:ListItem>
                                                                    <asp:ListItem Text="Desarrollo educativo y formativo / Gestión de conocimiento / Desarrollo de competencias individuales grupales" Value="DesarrolloEducativo" ></asp:ListItem>
                                                                    <asp:ListItem Text="Desarrollo organizacional" Value="DesarrolloOrganizacional" ></asp:ListItem>
                                                                    <asp:ListItem Text="Desarrollo operativo y de producción" Value="DesarrolloOperactivo" ></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="text-align: right;">
                                                                Recursos:
                                                            </td>
                                                            <td style="text-align: left;">
                                                                <asp:TextBox ID="txtRecursos" runat="server" Width="680px" ></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style="text-align: right;">
                                                                Partes interesadas:
                                                            </td>
                                                            <td style="text-align: left;">
                                                                <asp:TextBox ID="txtPartesInteresadas" runat="server" Width="680px" ></asp:TextBox>
                                                            </td>
                                                        </tr>
                                                    </table>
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
                                        <%--<asp:Panel ID="pnlPlanDeAccion" runat="server" Font-Size="12px" GroupingText="Plan de acción correctiva o preventiva:" Width="918px" >--%>
                                        <asp:Panel ID="pnlPlanDeAccion" runat="server" Font-Size="12px" GroupingText="Plan de acción:" Width="918px" >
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
                                                            <asp:TextBox ID="txtFechaDeFin" runat="server" Font-Size="12px" Font-Names="Calibri" BackColor="Transparent" BorderStyle="None" Width="80px" Text='<%# Bind("fechaFin") %>' Enabled="false" ></asp:TextBox>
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
                                            <table id="tblDocumentosQueAfecta" runat="server" >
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
                    <hr /><hr />
                    <asp:Panel ID="pnlAvanceDeAccion" runat="server" GroupingText="Avance de acción:" HorizontalAlign="Left" Visible="false" >
                        <asp:GridView ID="grvAvance" runat="server" Font-Size="12px" AutoGenerateColumns="false" 
                            HeaderStyle-BackColor="#8db4e3" AlternatingRowStyle-BackColor="#f1f1f1" EmptyDataText="Sin acciones" ShowHeaderWhenEmpty="true"
                            SelectedRowStyle-BackColor="LightGreen"  
                            >
                            <Columns>
                                <asp:TemplateField HeaderText="Fecha" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtFecha" runat="server" Font-Names="Calibri" Font-Size="12px" Width="65px" Text='<%# Bind("fecha") %>' Tooltip='<%# Bind("id") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" ></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha"></ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha"></ajax:CalendarExtender>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Comentario" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="500px" ItemStyle-HorizontalAlign="Center" ItemStyle-BorderStyle="None" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtComentario" runat="server" Font-Names="Calibri" Font-Size="12px" TextMode="MultiLine" Text='<%# Bind("comentario") %>' BorderStyle="None" BackColor="Transparent" Width="780px" ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="% de avance" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ItemStyle-BorderStyle="None" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtPorcentajeDeAvance" runat="server" Font-Names="Calibri" Font-Size="12px" Text='<%# Bind("porcentajeDeAvance") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" Width="50px    " ></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Extensión de<br />fecha fin" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtExtensionFechaFin" runat="server" Font-Names="Calibri" Font-Size="12px" Width="65px" Text='<%# Bind("extensionDeFechaFin") %>' Tooltip='<%# Bind("id") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" ></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="mskExtensionFechaFin" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtExtensionFechaFin"></ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="calExtensionFechaFin" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtExtensionFechaFin"></ajax:CalendarExtender>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </asp:TableCell>
            </asp:TableRow>
        </asp:Table>
    </asp:Panel>
    <ajax:RoundedCornersExtender ID="rndPnlEditarAccion" runat="server" Corners="All" Radius="5" TargetControlID="pnlEditarAccion" ></ajax:RoundedCornersExtender>
</asp:Content>