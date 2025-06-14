<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="RegistroDeAsistencia.aspx.cs" Inherits="RRHH_Formacion_RegistroDeAsistencia" %>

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
    <asp:Panel ID="pnlRegistroDeAsistencia" runat="server" BackColor="AliceBlue" >
        <table style="font-size: 12px;">
            <tr>
                <td style="vertical-align: top; height: 20px;">
                    Formaciones:<br />
                    <asp:DropDownList ID="drpFormaciones" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpFormaciones_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                </td>
                <td style="vertical-align: top;" >
                    <asp:UpdatePanel ID="updParticipantes" runat="server" >
                        <ContentTemplate>
                            <asp:Panel ID="pnlParticipantes" runat="server" GroupingText="Participantes:" >
                                <asp:GridView ID="grvParticipantes" runat="server" Font-Size="12px" BackColor="White" AutoGenerateColumns="false" ShowHeader="false"
                                    AlternatingRowStyle-BackColor="LightGray"
                                    >
                                    <Columns>
                                        <asp:TemplateField >
                                            <ItemTemplate>
                                                <asp:Label ID="lblParticipante" runat="server" Text='<%# Bind("participante") %>' ToolTip='<%# Bind("id") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField >
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkAsistio" runat="server" 
                                                    Checked='<%# Eval("asistio").ToString() == "True" ? true : false %>'
                                                    ></asp:CheckBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </asp:Panel>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
                    &nbsp;
                    <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>