<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="DefinicionDeIndicador.aspx.cs" Inherits="SGC_Indicadores_DefinicionDeIndicador" %>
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
    <asp:Panel ID="pnlIndicadores" runat="server" BackColor="AliceBlue" Font-Size="12px" >
        <table>
            <tr>
                <td style="width: 370px; vertical-align: top;">
                    <table>
                        <tr>
                            <td>Indicadores:&nbsp;&nbsp;<asp:DropDownList ID="drpFiltroDeProcesos" runat="server" OnSelectedIndexChanged="drpFiltroDeProcesos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:GridView ID="grvIndicadores" runat="server" HeaderStyle-BackColor="#00b0f0" Font-Size="11px" BackColor="LightGray"
                                    AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" >
                                    <Columns>
                                        <%--<asp:TemplateField >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <%--<asp:BoundField HeaderText="Código de indicador" DataField="codigoDeIndicador" />--%>
                                        <asp:TemplateField HeaderText="Código de indicador" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnCodigoDeIndicador" runat="server" Text='<%# Bind("codigoDeIndicador") %>' ToolTip='<%# Bind("id") %>' OnClick="btnCodigoDeIndicador_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField HeaderText="Proceso" DataField="proceso" />
                                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" >
                                            <HeaderTemplate>
                                                <asp:CheckBox ID="chkActivoHeader" runat="server" Text="Solo<br />activos<br />" TextAlign="Left" AutoPostBack="true" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkActivo" runat="server" Checked='<%# Eval("activo").ToString() == "True" ? true : false %>' Enabled="false" ></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <SelectedRowStyle BackColor="GreenYellow" BorderWidth="1px" />
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </td>
                <td style="vertical-align: top;">
                    <asp:Panel ID="pnlEditarIndicador" runat="server" Width="650" GroupingText="Editar indicador:" >
                        <asp:Table ID="tblEditarIndicador" runat="server" >
                            <asp:TableRow>
                                <asp:TableCell>
                                    Código de indicador:
                                </asp:TableCell>
                                <asp:TableCell >
                                    <asp:TextBox ID="txtCodigoDeIndicador" runat="server" Width="170px" ></asp:TextBox>
                                </asp:TableCell>
                                <asp:TableCell >
                                    Activo:
                                </asp:TableCell>
                                <asp:TableCell>
                                    <asp:CheckBox ID="chkActivo" runat="server" />
                                </asp:TableCell>
                                <asp:TableCell Width="90px"></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <%--<asp:TableCell >Peso ponderado para IG:</asp:TableCell>
                                <asp:TableCell >
                                    <asp:TextBox ID="txtPeso" Width="170px" runat="server" style="text-align: center;" ></asp:TextBox>
                                </asp:TableCell>--%>
                                <asp:TableCell >Proceso:</asp:TableCell>
                                <asp:TableCell>
                                    <asp:DropDownList ID="drpProcesos" runat="server" Width="170px" ></asp:DropDownList>
                                </asp:TableCell>
                                <asp:TableCell></asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    Descripción:
                                </asp:TableCell>
                                <asp:TableCell ColumnSpan="5">
                                    <asp:TextBox ID="txtDescripcion" runat="server" Width="480px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    Prioridades Estrategicas: 
                                </asp:TableCell>
                                <asp:TableCell ColumnSpan="5">
                                    <asp:UpdatePanel ID="updObjetivoEstrategico" runat="server" >
                                        <ContentTemplate>
                                            <asp:DropDownList ID="drpObjetivoEstrategico" runat="server" Width="480px" AutoPostBack="true" OnSelectedIndexChanged="drpObjetivoEstrategico_SelectedIndexChanged" ></asp:DropDownList>
                                            <asp:ListBox ID="lstObjetivoEstrategico" runat="server" Width="480px" Height="17px" AutoPostBack="true" OnSelectedIndexChanged="lstObjetivoEstrategico_SelectedIndexChanged" ></asp:ListBox>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    Objetivo de la<br />calidad:
                                </asp:TableCell>
                                <asp:TableCell ColumnSpan="5">
                                    <asp:UpdatePanel ID="udpObjetivoDeCalidad" runat="server" >
                                        <ContentTemplate>
                                            <asp:DropDownList ID="drpObjetivoDeCalidad" runat="server" Width="480px" AutoPostBack="true" OnSelectedIndexChanged="drpObjetivoDeCalidad_SelectedIndexChanged" ></asp:DropDownList>
                                            <asp:ListBox ID="lstObjetivoDeCalidad" runat="server" Width="480px" Height="17px" AutoPostBack="true" OnSelectedIndexChanged="lstObjetivoDeCalidad_SelectedIndexChanged" ></asp:ListBox>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    Fuentes de<br />información:
                                </asp:TableCell>
                                <asp:TableCell ColumnSpan="5">
                                    <asp:TextBox ID="txtFuentesDeInformacion" runat="server" Width="480px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    Unidad de<br />medida:
                                </asp:TableCell>
                                <asp:TableCell ColumnSpan="5">
                                    <asp:TextBox ID="txtUnidadDeMedida" runat="server" Width="480px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    Registro y<br />control de<br />información:
                                </asp:TableCell>
                                <asp:TableCell ColumnSpan="5">
                                    <asp:TextBox ID="txtRegistroControlDeInformacion" runat="server" Width="480px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    Responsable:
                                </asp:TableCell>
                                <asp:TableCell ColumnSpan="5">
                                    <asp:TextBox ID="txtResponsable" runat="server" Width="480px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <asp:Label ID="lblId" runat="server" Visible="false" ></asp:Label>
                                </asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                        <asp:Panel ID="pnlParametros" runat="server" GroupingText="Parámetros:" >
                            <asp:GridView ID="grvParametros" runat="server" HeaderStyle-BackColor="#00b0f0" Font-Size="11px" BackColor="LightGray"
                                AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" OnRowDataBound="grvParametros_RowDataBound" >
                                <Columns>
                                    <asp:TemplateField HeaderText="Fecha de vigencia" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:Label ID="lblId" runat="server" Text='<%# Bind("fechaDeVigencia") %>' ToolTip='<%# Bind("id") %>' ></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField HeaderText="Formula" DataField="formula" HeaderStyle-Width="380px" />
                                    <asp:BoundField HeaderText="Valor de control" DataField="valorDeControl" HeaderStyle-Width="50px" ItemStyle-HorizontalAlign="Center" />
                                    <asp:BoundField HeaderText="Frecuencia de medición" DataField="frecuenciaDeMedicion" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" />
                                    <asp:TemplateField HeaderText="Inicio de período" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:DropDownList ID="drpInicioDePeriodo" runat="server" >
                                                <asp:ListItem Text="..." Value="0" ></asp:ListItem>
                                                <asp:ListItem Text="Ene" Value="1" ></asp:ListItem>
                                                <asp:ListItem Text="Feb" Value="2" ></asp:ListItem>
                                                <asp:ListItem Text="Mar" Value="3" ></asp:ListItem>
                                                <asp:ListItem Text="Abr" Value="4" ></asp:ListItem>
                                                <asp:ListItem Text="May" Value="5" ></asp:ListItem>
                                                <asp:ListItem Text="Jun" Value="6" ></asp:ListItem>
                                                <asp:ListItem Text="Jul" Value="7" ></asp:ListItem>
                                                <asp:ListItem Text="Ago" Value="8" ></asp:ListItem>
                                                <asp:ListItem Text="Sep" Value="9" ></asp:ListItem>
                                                <asp:ListItem Text="OCt" Value="10" ></asp:ListItem>
                                                <asp:ListItem Text="Nov" Value="11" ></asp:ListItem>
                                                <asp:ListItem Text="Dic" Value="12" ></asp:ListItem>
                                            </asp:DropDownList>
                                            <asp:Label ID="lblIndiceDePeriodo" runat="server" Text='<%# Bind("indiceDePeriodo") %>' Visible="false" ></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <asp:LinkButton ID="btnAgregar" runat="server" Text="Agregar" ></asp:LinkButton>
                        </asp:Panel>
                        <asp:Panel ID="pnlIndiceGlobal" runat="server" GroupingText="Indice global:" >
                            <asp:GridView ID="grvIndiceGlobal" runat="server" HeaderStyle-BackColor="#00b0f0" Font-Size="11px" BackColor="LightGray"
                                AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" >
                                <Columns>
                                    <asp:TemplateField HeaderText="Fecha de vigencia" HeaderStyle-Width="60px" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lblId" runat="server" Text='<%# Bind("fechaDeVigencia") %>' ToolTip='<%# Bind("id") %>' OnClick="lblIdBorrarIG_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    <asp:BoundField HeaderText="Peso" DataField="peso" HeaderStyle-Width="150px" ItemStyle-HorizontalAlign="Center" />
                                </Columns>
                            </asp:GridView>
                            <asp:LinkButton ID="btnAgregarIndiceGlobal" runat="server" Text="Agregar" ></asp:LinkButton>
                        </asp:Panel>
                        <table>
                            <tr>
                                <td>
                                    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" Font-Size="12px" OnClick="btnNuevo_Click" />
                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="12px" OnClick="btnGuardar_Click" />
                                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" Font-Size="12px" OnClick="btnEliminar_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblInfo" runat="server" ></asp:Label>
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
    </asp:Panel>
    <ajax:ModalPopupExtender ID="modParametro" runat="server"
        TargetControlID="btnAgregar"
        PopupControlID="pnlParametroNuevo"
        CancelControlID="btnCancelar"
        BackgroundCssClass="modalEmpacadores"
            ></ajax:ModalPopupExtender>
    <asp:Panel ID="pnlParametroNuevo" runat="server" Font-Size="12px" HorizontalAlign="Center" BackColor="AliceBlue" >
        <table >
            <tr>
                <td>Fecha de vigencia:</td>
                <td>
                    <asp:TextBox ID="txtFechaDeVigencia" runat="server" Font-Size="12px" style="text-align: center;" ></asp:TextBox>
                    <ajax:MaskedEditExtender ID="mskFechaDeVigencia" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaDeVigencia" ></ajax:MaskedEditExtender>
                    <ajax:CalendarExtender ID="calFechaDeVigencia" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaDeVigencia" ></ajax:CalendarExtender>
                </td>
            </tr>
            <tr>
                <td>Formula:</td>
                <td><asp:TextBox ID="txtFormula" runat="server" ></asp:TextBox></td>
            </tr>
            <tr>
                <td>Valor de control:</td>
                <td><asp:TextBox ID="txtValorDeControl" runat="server" ></asp:TextBox></td>
            </tr>
            <tr>
                <td>Frecuencia de medición:</td>
                <td><asp:TextBox ID="txtFrecuenciaDeMedicion" runat="server" ></asp:TextBox></td>
            </tr>
            <tr>
                <td>Indice de período:</td>
                <td>
                    <asp:DropDownList ID="drpInicioDePeriodoNuevo" runat="server" >
                        <asp:ListItem Text="..." Value="0" ></asp:ListItem>
                        <asp:ListItem Text="Ene" Value="1" ></asp:ListItem>
                        <asp:ListItem Text="Feb" Value="2" ></asp:ListItem>
                        <asp:ListItem Text="Mar" Value="3" ></asp:ListItem>
                        <asp:ListItem Text="Abr" Value="4" ></asp:ListItem>
                        <asp:ListItem Text="May" Value="5" ></asp:ListItem>
                        <asp:ListItem Text="Jun" Value="6" ></asp:ListItem>
                        <asp:ListItem Text="Jul" Value="7" ></asp:ListItem>
                        <asp:ListItem Text="Ago" Value="8" ></asp:ListItem>
                        <asp:ListItem Text="Sep" Value="9" ></asp:ListItem>
                        <asp:ListItem Text="OCt" Value="10" ></asp:ListItem>
                        <asp:ListItem Text="Nov" Value="11" ></asp:ListItem>
                        <asp:ListItem Text="Dic" Value="12" ></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <table style="margin: auto;">
                        <tr>
                            <td>
                                <asp:Button ID="btnGuardarParametro" runat="server" Text="Guardar" OnClick="btnGuardarParametro_Click" />
                            </td>
                            <td>
                                <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </asp:Panel>
    <ajax:ModalPopupExtender ID="modIndiceGlobal" runat="server"
        TargetControlID="btnAgregarIndiceGlobal"
        PopupControlID="pnlIndiceGlobalNuevo"
        CancelControlID="btnCancelarIndiceGlobal"
        BackgroundCssClass="modalEmpacadores"
            ></ajax:ModalPopupExtender>
    <asp:Panel ID="pnlIndiceGlobalNuevo" runat="server" Font-Size="12px" HorizontalAlign="Center" BackColor="AliceBlue" >
        <table >
            <tr>
                <td>Fecha de vigencia:</td>
                <td>
                    <asp:TextBox ID="txtFechaDeVigenciaNuevo" runat="server" Font-Size="12px" style="text-align: center;" ></asp:TextBox>
                    <ajax:MaskedEditExtender ID="mskFechaDeVigenciaNuevo" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaDeVigenciaNuevo" ></ajax:MaskedEditExtender>
                    <ajax:CalendarExtender ID="calFechaDeVigenciaNuevo" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaDeVigenciaNuevo" ></ajax:CalendarExtender>
                </td>
            </tr>
            <tr>
                <td>Peso:</td>
                <td><asp:TextBox ID="txtPesoNuevo" runat="server" style="text-align: center;" ></asp:TextBox></td>
            </tr>
            <tr>
                <td colspan="2">
                    <table style="margin: auto;">
                        <tr>
                            <td>
                                <asp:Button ID="btnGuardarIndiceGlobalNuevo" runat="server" Text="Guardar" OnClick="btnGuardarIndiceGlobalNuevo_Click" />
                            </td>
                            <td>
                                <asp:Button ID="btnCancelarIndiceGlobal" runat="server" Text="Cancelar" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>