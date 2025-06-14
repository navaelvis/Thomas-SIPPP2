<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Ausencias.aspx.cs" Inherits="RRHH_Ausencias_Ausencias" %>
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
    <asp:Label ID="lblFecha" runat="server" Font-Size="11px" Text="Fecha: " ></asp:Label>
    <asp:UpdatePanel ID="updFecha" runat="server" >
        <ContentTemplate>
            <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" OnTextChanged="txtFecha_TextChanged" AutoPostBack="true" Width="80px" ></asp:TextBox>
            <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
            <ajax:PopupControlExtender ID="popCalFecha" runat="server" TargetControlID="txtFecha" PopupControlID="pnlFecha" Position="Bottom" ></ajax:PopupControlExtender>
            <asp:Panel ID="pnlFecha" runat="server" Font-Size="11px" >
                <asp:Calendar ID="calFecha" runat="server" BackColor="White"
                    OnSelectionChanged="calFecha_SelectionChanged"
                    WeekendDayStyle-BackColor="WhiteSmoke"
                    TitleStyle-BackColor="White"
                    TodayDayStyle-BorderWidth="1px"
                    TodayDayStyle-BorderColor="Blue"
                    OtherMonthDayStyle-BackColor="LightGray" ></asp:Calendar>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
    <hr />
    <asp:Panel ID="pnlAusencias" runat="server" HorizontalAlign="Center" >
        <asp:UpdatePanel ID="updAusencias" runat="server" >
            <ContentTemplate>
                <asp:GridView ID="grvAusencias" runat="server" OnRowDataBound="grvAusencias_RowDataBound"
                    AlternatingRowStyle-BackColor="LightGray"
                    AutoGenerateColumns="false"
                    HeaderStyle-BackColor="#00b0f0"
                    Font-Size="12px"
                    BorderStyle="None"
                    HorizontalAlign="Center"
                    >
                    <Columns>
                        <asp:TemplateField HeaderStyle-BackColor="White" ItemStyle-BorderWidth="1px" >
                            <ItemTemplate>
                                <asp:LinkButton ID="btnEliminarAusencia" runat="server" Text="x" ToolTip='<%# Bind("id") %>' ForeColor="Red" OnClick="btnEliminarAusencia_Click" ></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Trabajador" HeaderStyle-BorderWidth="1px" ItemStyle-BorderWidth="1px" >
                            <ItemTemplate>
                                <asp:DropDownList ID="drpTrabajadores" runat="server" Font-Size="11px" style="border-style: none;" BackColor="Transparent" ></asp:DropDownList>
                                <asp:Label ID="lblTrabajador" runat="server" Text='<%# Bind("nombre") %>' ToolTip='<%# Bind("idTrabajador") %>' Font-Size="11px" ></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Tipo de ausencia" HeaderStyle-BorderWidth="1px" ItemStyle-BorderWidth="1px" >
                            <ItemTemplate>
                                <asp:DropDownList ID="drpTiposDeAusencia" runat="server" Font-Size="11px" style="border-style: none;" BackColor="Transparent" ></asp:DropDownList>
                                <asp:Label ID="lblAusencia" runat="server" Text='<%# Bind("codigoTipoAusencia") %>' ToolTip='<%# Bind("idTipoAusencia") %>' ></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Turno" HeaderStyle-BorderWidth="1px" ItemStyle-BorderWidth="1px" >
                            <ItemTemplate>
                                <asp:DropDownList ID="drpTurnos" runat="server" Font-Size="11px" style="border-style: none;" BackColor="Transparent" ></asp:DropDownList>
                                <asp:Label ID="lblTurno" runat="server" Text='<%# Bind("codigoTurno") %>' ToolTip='<%# Bind("idTurno") %>' Font-Size="11px" ></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:BoundField HeaderStyle-BackColor="White" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-BackColor="White"  />--%>
                        <asp:TemplateField HeaderStyle-BackColor="White" HeaderStyle-BorderStyle="None" ItemStyle-BorderWidth="1px" >
                            <ItemTemplate>
                                <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                                <asp:Button ID="btnGuardarAusencia" runat="server" Text="Guardar" Font-Size="11px" CommandArgument='<%# Bind("nuevo") %>' OnClick="btnGuardarAusencia_Click" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <br />
                <asp:LinkButton ID="btnAgregarAusencia" runat="server" Text="Agregar" OnClick="btnAgregarAusencia_Click" Font-Size="13px" ></asp:LinkButton>
                <br />
                <asp:Label ID="lblInfo" runat="server" ></asp:Label>
            </ContentTemplate>
        </asp:UpdatePanel>
    </asp:Panel>
    <%-- OnVisibleMonthChanged="calFecha_VisibleMonthChanged"--%>
</asp:Content>

