<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Evaluacion.aspx.cs" Inherits="RRHH_Evaluacion_Evaluacion" %>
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
    <asp:UpdatePanel ID="updEvaluacion" runat="server" >
        <ContentTemplate>

        
    <div style="text-align: center; font-size: 12px;" >
        <asp:Label ID="lblInfo1" runat="server" style="margin: auto;" ></asp:Label>
    </div>
    <table style="margin: auto; font-size: 12px; border-spacing: 0px; border-color: black; border-width: 1px; border-style: groove;">
        <tr style="background-color: #f0f0f0;">
            <td colspan="2">
                <asp:Table ID="tblEncabezado" runat="server" HorizontalAlign="Center" Font-Size="12px" >
                    <asp:TableRow>
                        <asp:TableCell>Fecha:</asp:TableCell>
                        <asp:TableCell Width="100px" HorizontalAlign="Left">
                            <asp:TextBox ID="txtFecha" runat="server" Width="70px" ></asp:TextBox>
                            <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                            <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                        </asp:TableCell>
                        <asp:TableCell>Periodo de evaluación:</asp:TableCell>
                        <asp:TableCell>
                            <asp:DropDownList ID="drpPeriodo" runat="server" OnSelectedIndexChanged="drpPeriodo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>&nbsp;
                        </asp:TableCell>
                        <asp:TableCell>
                            Desde:
                            <br />
                            Hasta:
                        </asp:TableCell>
                        <asp:TableCell>
                            <asp:Label ID="lblDesde" runat="server" Width="70px" ></asp:Label>
                            <br />
                            <asp:Label ID="lblHasta" runat="server" ></asp:Label>
                        </asp:TableCell>
                        <asp:TableCell>
                            Evaluador:
                            <asp:DropDownList ID="drpEvaluador" runat="server" ></asp:DropDownList>&nbsp;
                        </asp:TableCell>
                        <asp:TableCell>
                            Nivel:
                            <asp:DropDownList ID="drpNivel" runat="server" OnSelectedIndexChanged="drpNivel_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top;">
                <b>Datos del<br />evaluado:</b>
            </td>
            <td style="text-align: left;">
                <asp:Table ID="Table1" runat="server" HorizontalAlign="Left" CellSpacing="0" Width="800px" >
                    <asp:TableRow>
                        <asp:TableCell HorizontalAlign="Left" Font-Size="14px">
                    
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell BorderWidth="1px">
                            <table>
                                <tr>
                                    <td style="text-align: left;">
                                        Nombres y Apellidos
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="drpTrabajador" runat="server" OnSelectedIndexChanged="drpTrabajador_SelectedIndexChanged" AutoPostBack="true" BackColor="LightGray" ></asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </asp:TableCell>
                        <asp:TableCell VerticalAlign="Top" BorderWidth="1px">
                            <table>
                                <tr>
                                    <td style="text-align: left;">
                                        Cédula de identidad
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblCedula" runat="server" BackColor="LightGray" Font-Size="14px" ></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </asp:TableCell>
                        <asp:TableCell VerticalAlign="Top" BorderWidth="1px">
                            <table>
                                <tr>
                                    <td style="text-align: left;">
                                        Fecha de ingreso al cargo
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblFechaIngreso" runat="server" BackColor="LightGray" Font-Size="14px" ></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell BorderWidth="1px">
                            <table>
                                <tr>
                                    <td style="text-align: left;">
                                        Cargo
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblCargo" runat="server" BackColor="LightGray" Font-Size="14px" ></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px">
                            <table>
                                <tr>
                                    <td style="text-align: left;">
                                        Gerencia o departamento
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblDepartamento" runat="server" BackColor="LightGray" Font-Size="14px" ></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
            </td>
        </tr>
        <tr style="background-color: #f0f0f0;">
            <td style="vertical-align: top;">
                <b>Factores<br />evaluados:</b>
            </td>
            <td style="text-align: left;">
                <div style="overflow-x: auto; width:900px;">
                    <asp:Table ID="tblEvaluacion" runat="server" HorizontalAlign="Center" Font-Size="12px" BorderWidth="1px" CellSpacing="0" CellPadding="0" >
                        
                    </asp:Table>
                    <br />
                    <asp:Panel ID="Panel1" runat="server" HorizontalAlign="Center" >
                        <asp:Button ID="btnCalcularEvaluacion" runat="server" Text="Calcular resultado" OnClick="btnCalcularEvaluacion_Click" />
                    </asp:Panel>
                </div>
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top;">
                <b>Orientación sobre<br />programas de<br />formación:<br />(según su importancia y prioridad)</b>
            </td>
            <td>
                <table>
                    <tr>
                        <td style="text-align: center;"><b>Formación</b></td>
                        <td style="text-align: center;"><b>Mejoramiento</b></td>
                        <td style="text-align: center;"><b>Desarrollo</b></td>
                    </tr>
                    <tr>
                        <td>Dirigido a la adquisición de nuevos<br />conocimientos y habilidades<br />relacionadas con el cargo actual.</td>
                        <td>Dirigido a actualizar conocimientos relacionados con el cargo actual.</td>
                        <td>Dirigido a la adquisición de conocimientos y<br />habilidades necesarias para el desempeño de<br />un nuevo cargo, (si aplica).</td>
                    </tr>
                    <tr>
                        <td>
                            <asp:TextBox ID="txtFormacion" runat="server" TextMode="MultiLine" Width="210px" Height="100px" ></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="txtMejoramiento" runat="server" TextMode="MultiLine" Width="410px" Height="100px" ></asp:TextBox>
                        </td>
                        <td>
                            <asp:TextBox ID="txtDesarrollo" runat="server" TextMode="MultiLine" Width="270px" Height="100px" ></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr style="background-color: #f0f0f0;">
            <td style="vertical-align: top;">
                <b>Entrevista de<br />evaluación:</b>
            </td>
            <td>
                <table>
                    <tr>
                        <td>
                            <table>
                                <tr>
                                    <td style="text-align: center;"><b>Aspectos positivos</b></td>
                                    <td style="text-align: center;"><b>Aspectos a fortalecer</b></td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtAspectosPositivos" runat="server" TextMode="MultiLine" Width="300px" ></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAspectosFortalecer" runat="server" TextMode="MultiLine" Width="600px" ></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <table>
                                <tr>
                                    <td>
                                        <b>Establecer de objetivos: </b>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtObjetivos" runat="server" TextMode="MultiLine" Width="740px" ></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <b>Comentarios del evaluado: </b>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtComentarios" runat="server" TextMode="MultiLine" Width="740px" ></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td style="vertical-align: top; text-align: center;" colspan="2">
                <asp:Button ID="btnGuardarEvaluación" runat="server" Text="Guardar evaluación" OnClick="btnGuardarEvaluación_Click" Width="175px" />
                &nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnImprimir" runat="server" Text="Imprimir" OnClick="btnImprimir_Click" Width="175px" Enabled="false" />
            </td>
        </tr>
    </table>
    <div style="text-align: center; font-size: 12px;" >
        <asp:Label ID="lblInfo2" runat="server" style="margin: auto;" ></asp:Label>
    </div>
    <br />
    </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnGuardarEvaluación" EventName="Click" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>