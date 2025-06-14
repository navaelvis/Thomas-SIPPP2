<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="AsignarTurnoPorTrabajador.aspx.cs" Inherits="RRHH_AsignarTurnoPorTrabajador" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <table style="font-size: 12px">
        <tr>
            <td>Desde:</td>
            <td>
                <asp:TextBox ID="txtFechaDesde" runat="server" Font-Size="12px" Width="70px" OnTextChanged="txtFechaDesde_TextChanged" AutoPostBack="true" ></asp:TextBox>
                <ajax:MaskedEditExtender ID="mskFechaDesde" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaDesde" ></ajax:MaskedEditExtender>
                <ajax:CalendarExtender ID="calFechaDesde" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaDesde" ></ajax:CalendarExtender>
            </td>
            <td>Hasta:</td>
            <td>
                <asp:TextBox ID="txtFechaHasta" runat="server" Font-Size="12px" Width="70px" Enabled="false" ></asp:TextBox>
                <ajax:MaskedEditExtender ID="mskFechaHasta" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFechaHasta" ></ajax:MaskedEditExtender>
                <ajax:CalendarExtender ID="calFechaHasta" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFechaHasta" ></ajax:CalendarExtender>
            </td>
        </tr>
        <tr>
            <td>Departamento:</td>
            <td>
                <asp:DropDownList ID="drpDepartamento" runat="server" OnSelectedIndexChanged="drpDepartamento_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
            </td>
            <td>Cargo:</td>
            <td>
                <asp:DropDownList ID="drpCargo" runat="server" ></asp:DropDownList>
            </td>
            <td>
                <asp:Button ID="btnFiltrar" runat="server" Font-Size="11px" Text="Filtrar" OnClick="btnFiltrar_Click" />
            </td>
            <td style="width: 200px;"></td>
            <td>
                <asp:Button ID="btnGuardar" runat="server" Font-Size="11px" Text="Guardar horarios" OnClick="btnGuardar_Click" />
            </td>
            <td>
                <asp:Label ID="lblInfo" runat="server" ></asp:Label>
            </td>
        </tr>
    </table>
    <asp:Panel ID="pnlAsignacionDeTurnos" runat="server" GroupingText="Asignar turnos" HorizontalAlign="Center" Font-Size="12px" >
        <asp:UpdatePanel ID="updAsignacionDeTurnos" runat="server" >
            <ContentTemplate>
                <asp:GridView ID="grvTrabajador" runat="server"
                    AutoGenerateColumns="false"
                    Font-Size="11px"
                    HeaderStyle-BackColor="#8db4e3"
                    HorizontalAlign="Center"
                    AlternatingRowStyle-BackColor="LightGray"
                    OnRowDataBound="grvTrabajador_RowDataBound"
                    >
                    <Columns>
                        <asp:TemplateField HeaderText="Tranajador" ItemStyle-HorizontalAlign="Left" >
                            <ItemTemplate>
                                <asp:Label ID="lblNombre" runat="server" Text='<%# Bind("Name") %>' ToolTip='<%# Bind("UserId") %>' ></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Semana" >
                            <ItemTemplate>
                                <asp:DropDownList ID="drpHorarios" runat="server" Font-Size="11px" style="border: none; background-color: transparent;" OnSelectedIndexChanged="drpHorarios_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField >
                            <ItemTemplate>
                                <asp:DropDownList ID="drpHorariosLunes" runat="server" Font-Size="11px" style="border: none; background-color: transparent;" OnSelectedIndexChanged="drpHorariosFecha_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField >
                            <ItemTemplate>
                                <asp:DropDownList ID="drpHorariosMartes" runat="server" Font-Size="11px" style="border: none; background-color: transparent;" OnSelectedIndexChanged="drpHorariosFecha_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField >
                            <ItemTemplate>
                                <asp:DropDownList ID="drpHorariosMiercoles" runat="server" Font-Size="11px" style="border: none; background-color: transparent;" OnSelectedIndexChanged="drpHorariosFecha_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField >
                            <ItemTemplate>
                                <asp:DropDownList ID="drpHorariosJueves" runat="server" Font-Size="11px" style="border: none; background-color: transparent;" OnSelectedIndexChanged="drpHorariosFecha_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField >
                            <ItemTemplate>
                                <asp:DropDownList ID="drpHorariosViernes" runat="server" Font-Size="11px" style="border: none; background-color: transparent;" OnSelectedIndexChanged="drpHorariosFecha_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false" >
                            <ItemTemplate>
                                <asp:DropDownList ID="drpHorariosSabado" runat="server" Font-Size="11px" style="border: none; background-color: transparent;" OnSelectedIndexChanged="drpHorariosFecha_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false" >
                            <ItemTemplate>
                                <asp:DropDownList ID="drpHorariosDomingo" runat="server" Font-Size="11px" style="border: none; background-color: transparent;" OnSelectedIndexChanged="drpHorariosFecha_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField >
                            <ItemTemplate>
                                <asp:CheckBox ID="chkModificado" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="txtFechaDesde" EventName="TextChanged" />
                <asp:AsyncPostBackTrigger ControlID="drpDepartamento" EventName="SelectedIndexChanged" />
                <asp:AsyncPostBackTrigger ControlID="btnFiltrar" EventName="Click" />
            </Triggers>
        </asp:UpdatePanel>
    </asp:Panel>
</asp:Content>

