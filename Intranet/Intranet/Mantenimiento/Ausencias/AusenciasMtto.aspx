<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="AusenciasMtto.aspx.cs" Inherits="Mantenimiento_Ausencias_AusenciasMtto" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="upd" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" >
                <asp:TableRow>
                    <asp:TableCell></asp:TableCell>
                    <asp:TableCell>
                        <%--Turno:--%>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>
                        <asp:Label ID="lblFecha" runat="server" Font-Size="11px" Text="Fecha: " ></asp:Label>
                        <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" OnTextChanged="txtFecha_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                        <asp:Panel ID="pnlFecha" runat="server" >
                            <asp:Calendar ID="calFecha" runat="server" BackColor="White" OnSelectionChanged="calFecha_SelectionChanged" OnVisibleMonthChanged="calFecha_VisibleMonthChanged"
                                WeekendDayStyle-BackColor="WhiteSmoke"
                                TitleStyle-BackColor="White"
                                TodayDayStyle-BorderWidth="1px"
                                TodayDayStyle-BorderColor="Blue"
                                OtherMonthDayStyle-BackColor="LightGray" ></asp:Calendar>
                        </asp:Panel>
                        <ajax:PopupControlExtender ID="popCalFecha" runat="server" TargetControlID="txtFecha" PopupControlID="pnlFecha" Position="Bottom" ></ajax:PopupControlExtender>
                    </asp:TableCell>
                    <asp:TableCell>
                        <%--<asp:DropDownList ID="drpTurno" runat="server" OnSelectedIndexChanged="drpTurno_SelectedIndexChanged" AutoPostBack="true" >
                        </asp:DropDownList>--%>
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <hr />
            <table>
                <tr>
                    <td style="vertical-align: top; width: 400px;">
                        Ausentes
                        <asp:GridView ID="grvAusentes" runat="server" AutoGenerateColumns="false" AlternatingRowStyle-BackColor="LightGray" Font-Size="11px"
                            OnRowCommand="grvAusentes_RowCommand"
                            OnDataBound="grvAusentes_DataBound"
                            HeaderStyle-BackColor="#00b0f0" >
                            <Columns>
                                <asp:TemplateField HeaderText="Id" >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkId" runat="server" Text='<%# Bind("idTrabajador") %>' ToolTip='<%# Bind("id") %>' ForeColor="Red" CommandName='<%# Bind("idTrabajador") %>' CommandArgument='<%# Bind("idTrabajador") %>' ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="nombre" HeaderText="Nombre" />
                                <asp:TemplateField HeaderText="Tipo ausencia" >
                                    <ItemTemplate>
                                        <asp:DropDownList ID="drpTipoAusencia" runat="server" DataTextField="codigoTipoAusencia" DataValueField="id" style="border:none;" BackColor="Transparent" ></asp:DropDownList>
                                        <asp:Label ID="lblTipoAusencia" runat="server" ToolTip='<%# Bind("idTipoAusencia") %>' ></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                    <td style="vertical-align: top;">
                        Trabajadores
                        <br />
                        <asp:ListBox ID="lstTrabajadores" runat="server" Font-Size="11px" Height="200px" OnSelectedIndexChanged="lstTrabajadores_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                    </td>
                </tr>
            </table>
            <asp:Button ID="btnGuardarAusencias" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardarAusencias_Click" />
            <br />
            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

