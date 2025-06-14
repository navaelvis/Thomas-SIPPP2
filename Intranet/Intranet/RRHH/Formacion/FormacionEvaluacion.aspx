<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="FormacionEvaluacion.aspx.cs" Inherits="RRHH_Formacion_FormacionEvaluacion" %>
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
    <div style="background-color: aliceblue; margin:auto; width:810px;">
        <asp:Panel ID="pnlEncabezado" runat="server" GroupingText="Formación" Font-Size="12px" >
            <table style="margin: auto;">
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td>Nombre de la formación:</td><td><asp:TextBox ID="txtDescripcion" runat="server" Width="485px" ReadOnly="true" ></asp:TextBox><asp:ImageButton ID="btnBuscarFormacion" runat="server" ImageUrl="~/Images/search.gif" OnClick="btnBuscarFormacion_Click" /></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td>Participante:</td>
                                <td>
                                    <asp:DropDownList ID="drpParticipantes" runat="server" Font-Size="12px" Width="300px" AutoPostBack="true" OnSelectedIndexChanged="drpParticipantes_SelectedIndexChanged" ></asp:DropDownList>
                                </td>
                                <td>C.I.:</td>
                                <td>
                                    <asp:TextBox ID="txtCI" runat="server" ReadOnly="true" Font-Size="12px" Width="150px" ></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td>A continuación se señala Resumen de Evaluación a fin de suministrar  información y sugerencias para futuros programas de formación y conocer su opinión sobre el curso. Indique sus respuestas marcando una  x en el recuadro que mejor considere, según la siguiente escala: <b>Excelente (4)</b>, <b>Bueno (3)</b>, <b>Regular (2)</b> y <b>Deficiente (1)</b>.</td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <br />
        <asp:Panel ID="pnlCriteriosA" runat="server" GroupingText="A.	CRITERIOS A EVALUAR POR EL PARTICIPANTE" Font-Size="12px" HorizontalAlign="Center"  >
            <asp:Table ID="tblCriteriosA" runat="server" CellSpacing="0" CellPadding="0" >
                <asp:TableRow>
                    <asp:TableCell></asp:TableCell><asp:TableCell Width="70px" BorderColor="Black" BorderWidth="1px" >Excelnte</asp:TableCell><asp:TableCell Width="70px" BorderColor="Black" BorderWidth="1px" >Bueno</asp:TableCell><asp:TableCell Width="70px" BorderColor="Black" BorderWidth="1px" >Regular</asp:TableCell><asp:TableCell Width="70px" BorderColor="Black" BorderWidth="1px" >Deficiente</asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        1. El contenido del curso cumplió con las expectativas de manera
                    </asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkExcelente1" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkBueno1" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkRegular1" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkDeficiente1" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        2. Material de apoyo utilizado
                    </asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkExcelente2" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkBueno2" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkRegular2" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkDeficiente2" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        3. Dominio y Conocimiento del Tema
                    </asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkExcelente3" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkBueno3" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkRegular3" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkDeficiente3" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        4. Capacidad para comunicar el contenido
                    </asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkExcelente4" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkBueno4" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkRegular4" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkDeficiente4" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        5. Presentación del contenido en secuencia lógica
                    </asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkExcelente5" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkBueno5" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkRegular5" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkDeficiente5" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        6. Capacidad para mantener la dinámica del curso y motivación del participante
                    </asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkExcelente6" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkBueno6" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkRegular6" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkDeficiente6" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        7. Capacidad de respuestas a dudas e interrogantes de los participantes
                    </asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkExcelente7" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkBueno7" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkRegular7" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkDeficiente7" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        8. Condición de las instalaciones
                    </asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkExcelente8" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkBueno8" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkRegular8" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkDeficiente8" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        9. Equipos audiovisuales
                    </asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkExcelente9" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkBueno9" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkRegular9" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkDeficiente9" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        10. Refrigerios y/o almuerzos
                    </asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkExcelente10" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkBueno10" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkRegular10" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkDeficiente10" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        11. El instructor cumplió con el contenido programático del curso
                    </asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkExcelente11" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkBueno11" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkRegular11" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkDeficiente11" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        12. Relación entre el contenido programado del curso y el material suministrado
                    </asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkExcelente12" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkBueno12" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkRegular12" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkDeficiente12" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        13. Aporte del curso a sus labores diarias
                    </asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkExcelente13" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkBueno13" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkRegular13" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkDeficiente13" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                </asp:TableRow>
            </asp:Table>
        </asp:Panel>
        <br />
        <asp:Panel ID="pnlCriteriosB" runat="server" GroupingText="B.	CRITERIOS A CONSIDERAR POR EL SUPERVISOR" Font-Size="12px" HorizontalAlign="Center"  >
            <asp:Table ID="tblCriteriosB" runat="server" CellSpacing="0" CellPadding="0" >
                <asp:TableRow>
                    <asp:TableCell Width="490px"></asp:TableCell><asp:TableCell Width="70px" BorderColor="Black" BorderWidth="1px" >Excelnte</asp:TableCell><asp:TableCell Width="70px" BorderColor="Black" BorderWidth="1px" >Bueno</asp:TableCell><asp:TableCell Width="70px" BorderColor="Black" BorderWidth="1px" >Regular</asp:TableCell><asp:TableCell Width="70px" BorderColor="Black" BorderWidth="1px" >Deficiente</asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        14. Relación entre el (los) objetivo (s) planteado (s) y el (los) resultado (s) obtenido (s) una vez culminada la formación
                    </asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkExcelente14" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkBueno14" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkRegular14" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkDeficiente14" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell ColumnSpan="5" HorizontalAlign="Left" >
                        Explique: <asp:TextBox ID="txtExplique14" runat="server" TextMode="MultiLine" Height="30px" Width="650px" ></asp:TextBox>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell><br /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        15. El curso recibido mejoró el desempeño de las labores del trabajador
                    </asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkExcelente15" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkBueno15" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkRegular15" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                    <asp:TableCell BorderColor="Black" BorderWidth="1px" ><asp:CheckBox ID="chkDeficiente15" runat="server" AutoPostBack="true" OnCheckedChanged="chk_CheckedChanged" /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell ColumnSpan="5" HorizontalAlign="Left" >
                        Explique: <asp:TextBox ID="txtExplique15" runat="server" TextMode="MultiLine" Height="30px" Width="650px" ></asp:TextBox>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell><br /></asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell ColumnSpan="3" HorizontalAlign="Left" BorderColor="Black" BorderWidth="1px" >
                        16. ¿La formación recibida está asociada a una oportunidad de mejora o proyecto de mejora?
                    </asp:TableCell>
                    <asp:TableCell ColumnSpan="2" BorderColor="Black" BorderWidth="1px" >
                        <asp:TextBox ID="txtMejora16" runat="server" Width="130px" ></asp:TextBox>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell ColumnSpan="5" HorizontalAlign="Left" >
                        Comentario: <asp:TextBox ID="txtCometario" runat="server" TextMode="MultiLine" Height="30px" Width="650px" ></asp:TextBox>
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
        </asp:Panel>
        <table style="margin: auto;">
            <tr>
                <td style="text-align: center;">
                    <asp:Button ID="btnGuardarEvaluacion" runat="server" Text="Guardar" style="border-radius: 4px;" BackColor="#00cc99" OnClick="btnGuardarEvaluacion_Click" />
                    <br />
                    <asp:Label ID="lblInfo" runat="server" Text="" ></asp:Label>
                </td>
            </tr>
        </table>
        <asp:Panel ID="pnlFormaciones" runat="server" BackColor="White" Height="500px" ScrollBars="Vertical" >
            <asp:GridView ID="grvFormaciones" runat="server" AutoGenerateColumns="false" Font-Size="12px"
                AlternatingRowStyle-BackColor="LightGray" HeaderStyle-BackColor="#00b0f0"
                >
                <Columns>
                    <asp:TemplateField HeaderText="Formación" >
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkFormacion" runat="server" ToolTip='<%# Bind("id") %>' Text='<%# Bind("descripcion") %>' OnClick="lnkFormacion_Click" ></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="fechaInicio" HeaderText="Inicio" ItemStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                    <asp:BoundField DataField="fechaFin" HeaderText="Fin" ItemStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                </Columns>
            </asp:GridView>
        </asp:Panel>
        <asp:Button ID="btn" runat="server" BackColor="Transparent" BorderStyle="None" Enabled="false" />
        <ajax:ModalPopupExtender ID="modFormaciones" runat="server"
            TargetControlID="btn"
            PopupControlID="pnlFormaciones"
            CancelControlID="btn"
            BackgroundCssClass="modalEmpacadores"
                ></ajax:ModalPopupExtender>
    </div>
</asp:Content>