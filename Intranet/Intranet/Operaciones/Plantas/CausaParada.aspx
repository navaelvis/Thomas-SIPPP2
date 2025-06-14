<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="CausaParada.aspx.cs" Inherits="Operaciones_Plantas_CausaParada" %>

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
    <asp:Table ID="tblCausaParadas" runat="server" BackColor="AliceBlue" >
        <asp:TableRow runat="server" >
            <asp:TableCell runat="server" VerticalAlign="Top"  >
                <asp:UpdatePanel ID="updLstCausaParadas" runat="server" >
                    <ContentTemplate>
                        <asp:Label ID="lblCausaParadas" runat="server" Text="Causas de paradas:" Font-Size="11px" ></asp:Label>
                        <div style="height:350px; overflow:auto;" >
                            <asp:GridView ID="grvCausaParadas" runat="server" Font-Size="11px" BackColor="LightGray"
                                AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" HeaderStyle-BackColor="#00b0f0" >
                                <Columns>
                                    <asp:TemplateField HeaderText="Id" >
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="codigoCausaParada" HeaderText="Código" />
                                    <asp:BoundField DataField="grupo" HeaderText="Grupo" />
                                    <asp:BoundField DataField="subGrupo" HeaderText="Subgrupo" />
                                </Columns>
                                <SelectedRowStyle BackColor="AliceBlue" BorderWidth="1px" />
                            </asp:GridView>
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <%--<asp:AsyncPostBackTrigger ControlID="grvCausaParadas" EventName="RowCommand" />--%>
                    </Triggers>
                </asp:UpdatePanel>
            </asp:TableCell>
            <asp:TableCell runat="server" >
                &nbsp;&nbsp;&nbsp;
            </asp:TableCell>
            <asp:TableCell runat="server" VerticalAlign="Top" >
                <asp:UpdatePanel ID="updEdiCausaParada" runat="server" >
                    <ContentTemplate>
                        <asp:Table ID="tblEdiCausaParada" runat="server" Font-Size="11px" >
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblId" runat="server" Text="" Visible="false" ></asp:Label>
                                    <asp:Label ID="lblCodigo" runat="server" Text="Código de causa: " ></asp:Label>
                                    <asp:TextBox ID="txtCodigo" runat="server" Font-Size="11px" ></asp:TextBox>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <asp:Label ID="lblDescripcion" runat="server" Text="Descripción: " ></asp:Label>
                                    <asp:TextBox ID="txtDescripcion" runat="server" Font-Size="11px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <asp:Panel ID="pnlPlantas" runat="server" Font-Size="12px" GroupingText="Planas:" >
                                        <asp:DropDownList ID="drpPlanta" runat="server" Font-Size="11px" Width="100px"
                                            OnSelectedIndexChanged="drpPlanta_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                        <br />
                                        <asp:ListBox ID="lstPlantas" runat="server" Font-Size="11px" Height="40px" Width="100px"
                                             OnSelectedIndexChanged="lstPlantas_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                    </asp:Panel>
                                    <%--<asp:Label ID="lblPlanta" runat="server" Text="Planta: " ></asp:Label>--%>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <%--<asp:Label ID="lblGrupo" runat="server" Text="Grupo: " ></asp:Label>--%>
                                    Grupo:
                                    <asp:DropDownList ID="drpGrupo" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpGrupo_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    Subgrupo:
                                    <asp:DropDownList ID="drpSubGrupo" runat="server" Font-Size="11px" ></asp:DropDownList>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    Activa:
                                    <asp:CheckBox ID="chkActivo" runat="server" />
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <br />
                                    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" Font-Size="11px" OnClick="btnNuevo_Click" />
                                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />
                                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" Font-Size="11px" OnClick="btnEliminar_Click" />
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblError" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>                                    
                                </asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                    </ContentTemplate>
                    <Triggers>
                        <%--<asp:AsyncPostBackTrigger ControlID="lstCausaParadas" EventName="SelectedIndexChanged" />--%>
                    </Triggers>
                </asp:UpdatePanel>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
</asp:Content>

