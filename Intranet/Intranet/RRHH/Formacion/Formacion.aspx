<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Formacion.aspx.cs" Inherits="RRHH_Formacion_Formacion" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/search.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <div style="background-color: aliceblue; margin:auto; width:720px;">
        <asp:Panel ID="pnlEncabezado" runat="server" GroupingText="Formación" Font-Size="12px" >
            <table style="margin: auto;">
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td>Nombre de la formación:</td><td><asp:TextBox ID="txtDescripcion" runat="server" Width="485px" ></asp:TextBox><asp:ImageButton ID="btnBuscarFormacion" runat="server" ImageUrl="~/Images/search.gif" OnClick="btnBuscarFormacion_Click" /></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td>Fecha inicio:</td>
                                <td>
                                    <asp:TextBox ID="txtFechaInicio" runat="server" Font-Size="12px" Width="70px" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskFechaInicio" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaInicio" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calFechaInicio" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaInicio" ></ajax:CalendarExtender>
                                </td>
                                <td>Fecha fin:</td>
                                <td>
                                    <asp:TextBox ID="txtFechaFin" runat="server" Font-Size="12px" Width="70px" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskFechaFin" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaFin" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calFechaFin" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaFin" ></ajax:CalendarExtender>
                                </td>
                                <td>Lugar:</td><td><asp:TextBox ID="txtLugar" runat="server" Width="320px" ></asp:TextBox></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table>
                            <tr>
                                <%--<td>Tutor:</td><td><asp:TextBox ID="txtTutor" runat="server" Width="236px" ></asp:TextBox></td>
                                <td>Empresa:</td><td><asp:TextBox ID="txtEmpresa" runat="server" Width="320px" ></asp:TextBox></td>--%>
                                <td>Tutor:</td><td><asp:DropDownList ID="drpTutores" runat="server" Font-Size="12px" ></asp:DropDownList></td>
                                <td>Empresa:</td><td><asp:DropDownList ID="drpEmpresas" runat="server" Font-Size="12px" ></asp:DropDownList></td>
                            </tr>
                        </table>
                    </td>
                </tr>
                <tr>
                    <td>
                        <table>
                            <tr>
                                <td>Duración:</td><td><asp:TextBox ID="txtDuracion" runat="server" Width="50px" ></asp:TextBox></td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlParticipantes" runat="server" GroupingText="Participantes" Font-Size="12px" >
            <table>
                <tr>
                    <td style="vertical-align:top;"><asp:DropDownList ID="drpTrabajadores" runat="server" Font-Size="12px" Width="300px" AutoPostBack="true" OnSelectedIndexChanged="drpTrabajadores_SelectedIndexChanged" ></asp:DropDownList></td>
                    <td>
                        <asp:ListBox ID="lstParticipantes" runat="server" AutoPostBack="true" OnSelectedIndexChanged="lstParticipantes_SelectedIndexChanged" Font-Size="12px" Width="300px" ></asp:ListBox>
                    </td>
                </tr>
                <tr>
                
                </tr>
            </table>
        </asp:Panel>
        <br />
        <table style="margin: auto;">
            <tr>
                <td style="text-align: center;">
                    <asp:Button ID="btnGuardarFormacion" runat="server" Text="Guardar" style="border-radius: 4px;" BackColor="#00cc99" OnClick="btnGuardarFormacion_Click" />
                    <br />
                    <asp:Label ID="lblInfo" runat="server" Text="" ></asp:Label>
                </td>
            </tr>
        </table>
        <asp:Panel ID="pnlFormaciones" runat="server" BackColor="White" ScrollBars="Vertical" Height="500px" >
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

