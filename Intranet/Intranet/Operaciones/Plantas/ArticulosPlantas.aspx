<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ArticulosPlantas.aspx.cs" Inherits="Operaciones_Plantas_ArticulosPlantas" %>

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
    <hr />
    <asp:UpdatePanel ID="updArticulosPlantas" runat="server" >
        <ContentTemplate>
            <table style="font-size:12px; background-color:aliceblue;">
                <tr>
                    <td style="vertical-align: top;">
                        <asp:Panel ID="pnlPlantas" runat="server" GroupingText="Plantas:" >
                            <div style="overflow: auto;">
                                <asp:GridView ID="grvPlantas" runat="server" ShowHeader="false" Font-Size="12px" BackColor="LightGray"
                                    AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White"
                                    SelectedRowStyle-BackColor="AliceBlue" >
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="nombre" />
                                        <asp:BoundField DataField="descripcion" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>
                    </td>
                    <td style="vertical-align: top;">
                        Planta seleccionada:&nbsp;<asp:Label ID="lblPlanta" runat="server" Font-Size="12px" Font-Bold="true" ></asp:Label>
                        <br />
                        <br />
                        <asp:DropDownList ID="drpArticulos" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpArticulos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList><br />
                        <asp:ListBox ID="lstArticulos" runat="server" Font-Size="12px" OnSelectedIndexChanged="lstArticulos_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                        <br />
                        <br />
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />&nbsp;
                        <asp:Label ID="lblInfo" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

