<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="AvanceAccion.aspx.cs" Inherits="SGC_Acciones_AvanceAccion" %>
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
    <asp:UpdatePanel ID="updAvanceAccion" runat="server" >
        <ContentTemplate>
            <table style="margin: auto; background-color: aliceblue;" >
                <tr>
                    <td style="vertical-align: text-top;" >
                        <asp:Panel ID="pnlAvanceAccion" runat="server" GroupingText="Avance de acciones:" Font-Names="Calibri" Font-Size="12px" HorizontalAlign="Center" >
                            <table>
                                <tr>
                                    <td style="vertical-align:top;">
                                        <table>
                                            <tr>
                                                <td style="text-align: left;">Proceso:</td>
                                                <td style="text-align: left;">Tipo de acción:</td>
                                                <td id="tcFiltroDePermisoDeDesviacion" runat="server" style="text-align: left;" >Acción a aplicar:</td>
                                                <td id="tcTipoDeMejora" runat="server" style="text-align: left;" >Tipo de mejora:</td>
                                                <td style="text-align: left;">Estado:</td>
                                                <td style="text-align: left;">Vía de detección:</td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:DropDownList ID="drpProcesos" runat="server" Font-Size="11px" Font-Names="Calibri" ></asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="drpTiposAcciones" runat="server" Font-Size="11px" Font-Names="Calibri" AutoPostBack="true" OnSelectedIndexChanged="drpTiposAcciones_SelectedIndexChanged" ></asp:DropDownList>
                                                </td>
                                                <td id="tcCheckBoxesPermisoDeDeviacion" runat="server" >
                                                    <table>
                                                        <tr>
                                                            <td>Permiso de desviación</td><td><asp:CheckBox ID="chkPermisoDeDesviacion" runat="server" /></td>
                                                            <td></td><td></td>
                                                        </tr>
                                                    </table>
                                                </td>
                                                <td id="tcDrpTipoDeMejora" runat="server" >
                                                    <asp:DropDownList ID="drpTipoDeMejora" runat="server" Font-Size="11px" Font-Names="Calibri" >
                                                        <asp:ListItem Text="Mejora" ></asp:ListItem>
                                                        <asp:ListItem Text="Proyecto de mejora" ></asp:ListItem>
                                                        <asp:ListItem Text="Proyecto de innovación" ></asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="drpEstadosAccion" runat="server" Font-Size="11px" Font-Names="Calibri" ></asp:DropDownList>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="drpViasDeteccion" runat="server" Font-Size="11px" Font-Names="Calibri" ></asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Button ID="btnFiltrar" runat="server" Font-Size="12px" Text="Filtrar" OnClick="btnFiltrar_Click" BackColor="#0099cc" />
                                                    <ajax:RoundedCornersExtender ID="rndBtnFiltrar" runat="server" Corners="All" Radius="4" TargetControlID="btnFiltrar" ></ajax:RoundedCornersExtender>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td>
                            
                                    </td>
                                </tr>
                                <tr>
                                    <td style="text-align: left;">
                                        <div style="height: 200px; overflow: auto; width: 1000px;" >
                                            <asp:GridView ID="grvAcciones" runat="server" Font-Size="12px" AutoGenerateColumns="false" 
                                                HeaderStyle-BackColor="#8db4e3" AlternatingRowStyle-BackColor="#f1f1f1" EmptyDataText="Sin acciones" ShowHeaderWhenEmpty="true"
                                                SelectedRowStyle-BackColor="LightGreen"
                                                >
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Código" HeaderStyle-Width="90px" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-BorderStyle="None" ItemStyle-Wrap="false" >
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="btnCodigo" runat="server" Text='<%# Bind("codigoAccion") %>' Tooltip='<%# Bind("id") %>' Font-Size="11px" OnClick="btnCodigo_Click" ></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="proceso" HeaderStyle-Width="60px" HeaderText="Proceso" ItemStyle-BorderStyle="None" ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" />
                                                    <asp:BoundField DataField="fecha" HeaderText="Fecha" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" ItemStyle-BorderStyle="None" ItemStyle-Wrap="false" />
                                                    <asp:BoundField DataField="viaDeteccion" HeaderText="Vía de detección" HeaderStyle-Width="150px" ItemStyle-BorderStyle="None" ItemStyle-HorizontalAlign="Center" ItemStyle-Wrap="false" />
                                                    <asp:BoundField DataField="estado" HeaderText="Estado" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" ItemStyle-BorderStyle="None" ItemStyle-Wrap="false" />
                                                    <asp:BoundField DataField="descripcion" HeaderText="Descripción" ItemStyle-BorderStyle="None" ItemStyle-Wrap="false" />
                                                </Columns>
                                            </asp:GridView>
                                        </div>
                                        <br />
                                        Total de acciones: <asp:Label ID="lblTotalAcciones" runat="server" Text="" Font-Bold="true" ></asp:Label>
                                    </td>
                                </tr>
                            </table>
                            <br />
                            <asp:Panel ID="pnlAvanceDeAccion" runat="server" GroupingText="Avance de acción:" HorizontalAlign="Left" >
                                <asp:LinkButton ID="btnAvanceAccion" runat="server" Text="Avance de acción" Font-Size="12px" OnClick="btnAvanceAccion_Click" ></asp:LinkButton>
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
                                <br />
                                <asp:Button ID="btnCerrarAccion" runat="server" Text="Cerrar acción" Font-Size="12px" OnClick="btnCerrarAccion_Click" />
                                <ajax:RoundedCornersExtender ID="rndBtnCerrarAccion" runat="server" Corners="All" Radius="4" TargetControlID="btnCerrarAccion" BorderColor="Black" ></ajax:RoundedCornersExtender>
                                <ajax:ConfirmButtonExtender ID="cnfBtnCerrarAccion" runat="server"
                                    ConfirmText="Se va marcar como cerrada la acción seleccionada."
                                    TargetControlID="btnCerrarAccion"
                                    ></ajax:ConfirmButtonExtender>
                                &nbsp;&nbsp;
                                <asp:Button ID="btnPausarAccion" runat="server" Text="Pausar acción" Font-Size="12px" OnClick="btnPausarAccion_Click" />
                                <ajax:RoundedCornersExtender ID="rndBtnPausarAccion" runat="server" Corners="All" Radius="4" TargetControlID="btnPausarAccion" BorderColor="Black" ></ajax:RoundedCornersExtender>
                                <ajax:ConfirmButtonExtender ID="cnfBtnPausarAccion" runat="server"
                                    ConfirmText="Se va marcar como pausada la acción seleccionada."
                                    TargetControlID="btnPausarAccion"
                                    ></ajax:ConfirmButtonExtender>
                            </asp:Panel>
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />
                            <asp:Label ID="lblError" runat="server" Text="" Font-Size="12px" ></asp:Label>
                        </asp:Panel>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblInfo" runat="server" Font-Names="Calibri" Font-Size="12px" ></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Panel ID="pnlVerAccion" runat="server" GroupingText="" Font-Size="12px" Font-Names="Calibri" BackColor="AliceBlue" Visible="false" >
                            <asp:Table ID="tblVerAccion" runat="server" HorizontalAlign="Center" >
                                <asp:TableRow>
                                    <asp:TableCell>
                                        <table>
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
                                                                <asp:GridView ID="grvAdjuntosDelHallazgo" runat="server" 
                                                                    AutoGenerateColumns="false"
                                                                    Font-Size="12px"
                                                                    ShowHeader="false"
                                                                    BorderStyle="None"
                                                                    >
                                                                    <Columns>
                                                                        <asp:TemplateField ItemStyle-BorderStyle="None">
                                                                            <ItemTemplate>
                                                                                <asp:LinkButton ID="lnkDescargarAdjuntoDelHallazgo" runat="server" Font-Size="12px" Font-Underline="false" Text='<%# Bind("adjunto") %>' ToolTip='<%# Bind("codigoDelAdjunto") %>' ></asp:LinkButton>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                            </td>
                                                            <td style="vertical-align: top;">
                                                                <asp:TextBox ID="txtAnalisisDeCausa" runat="server" Font-Size="12px" Font-Names="Calibri" TextMode="MultiLine" Width="450px" Height="100px" ></asp:TextBox>
                                                                <br />
                                                                <asp:GridView ID="grvAdjuntosDelAnalisis" runat="server"
                                                                    AutoGenerateColumns="false"
                                                                    Font-Size="12px"
                                                                    ShowHeader="false"
                                                                    BorderStyle="None"
                                                                    >
                                                                    <Columns>
                                                                        <asp:TemplateField ItemStyle-BorderStyle="None">
                                                                            <ItemTemplate>
                                                                                <asp:LinkButton ID="lnkEliminarAdjuntoDelAnalisis" runat="server" Font-Size="12px" Font-Underline="false" Text="X" ForeColor="Red" ToolTip='<%# Bind("id") %>' Visible="false" ></asp:LinkButton>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField ItemStyle-BorderStyle="None">
                                                                            <ItemTemplate>
                                                                                <asp:FileUpload ID="fupAdjuntoDelAnalisis" runat="server" Font-Size="12px" Font-Names="Calibri" Width="456px" Visible="false" />
                                                                                <asp:LinkButton ID="lnkDescargarAdjuntoDelAnalisis" runat="server" Font-Size="12px" Font-Underline="false" Text='<%# Bind("adjunto") %>' ToolTip='<%# Bind("codigoDelAdjunto") %>' ></asp:LinkButton>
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
                                                                            Acción aplicar a la no<br />conformidad/PNC
                                                                        </td>
                                                                        <td style="text-align:center; width: 710px; " >
                                                                            <asp:CheckBoxList ID="chkPNC" runat="server" Font-Size="12px" RepeatDirection="Horizontal" TextAlign="Left" RepeatLayout="Flow" >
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
                                                                                <asp:ListItem Text="Reclasificación" Value="Reclasificación" ></asp:ListItem>
                                                                                <asp:ListItem Text="&nbsp;&nbsp;&nbsp;Reproceso" Value="Reproceso" ></asp:ListItem>
                                                                                <asp:ListItem Text="&nbsp;&nbsp;&nbsp;Desecho" Value="Desecho" ></asp:ListItem>
                                                                            </asp:RadioButtonList>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                                <%--<table style="border-spacing: 0px; padding: 0px; border-style: groove; border-width: 1px;" >
                                                                    <tr>
                                                                        <td style="text-align:center; width: 200px; " >
                                                                            Acción aplicar a la no<br />conformidad/PNC
                                                                        </td>
                                                                        <td style="text-align:center; width: 710px; " >
                                                                            <asp:RadioButtonList ID="radAccionAplicarNoConformidad" runat="server" Font-Size="12px" RepeatDirection="Horizontal" TextAlign="Left" RepeatLayout="Flow" >
                                                                                <asp:ListItem Text="Corrección" Value="Corrección" ></asp:ListItem>
                                                                                <asp:ListItem Text="&nbsp;&nbsp;&nbsp;Permiso de desviación" Value="PermisoDeDesviacion" ></asp:ListItem>
                                                                                <asp:ListItem Text="&nbsp;&nbsp;&nbsp;Plan de acción" Value="PlanDeAccion" ></asp:ListItem>
                                                                                <asp:ListItem Text="&nbsp;&nbsp;&nbsp;Concesión" Value="Concesion" ></asp:ListItem>
                                                                            </asp:RadioButtonList>
                                                                        </td>
                                                                    </tr>
                                                                </table>--%>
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
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="4" >
                                                    <table>
                                                        <tr>
                                                            <td>
                                                                <asp:Panel ID="pnlPlanDeAccion" runat="server" Font-Size="12px" GroupingText="Plan de acción correctiva o preventiva:" Width="918px" >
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
                                        </table>
                                    </asp:TableCell>
                                </asp:TableRow>
                            </asp:Table>
                        </asp:Panel>
                        <ajax:RoundedCornersExtender ID="rndPnlVerAccion" runat="server" Corners="All" Radius="5" TargetControlID="pnlVerAccion" ></ajax:RoundedCornersExtender>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>