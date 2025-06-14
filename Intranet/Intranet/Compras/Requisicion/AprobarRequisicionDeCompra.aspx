<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="AprobarRequisicionDeCompra.aspx.cs" Inherits="Compras_Requisicion_AprobarRequisicionDeCompra" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updProveedores" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblRequisiciones" runat="server" Font-Size="12px" HorizontalAlign="Center" >
                <asp:TableRow>
                    <asp:TableCell>
                        <asp:Panel ID="pnlRequisiciones" runat="server" GroupingText="Requisiciones pendientes" Font-Size="12px" Width="800px" HorizontalAlign="Center" BackColor="AliceBlue" >
                            <div style="overflow: auto; height: 150px">
                                <asp:GridView ID="grvRequisiciones" runat="server" AutoGenerateColumns="false" Font-Size="12px" HorizontalAlign="Center"
                                    SelectedRowStyle-BackColor="LightGreen"
                                    HeaderStyle-BackColor="#8db4e3" >
                                    <Columns>
                                        <asp:TemplateField HeaderText="Fecha" HeaderStyle-Width="70px" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnFecha" runat="server" Text='<%# Bind("fecha") %>' ToolTip='<%# Bind("id") %>' OnClick="btnFecha_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="numeroRequisicionDeCompra" HeaderText="N° de Requisición" HeaderStyle-Width="75px" />
                                        <asp:BoundField DataField="solicitante" HeaderText="Solicitante" HeaderStyle-Width="300px" />
                                        <asp:TemplateField HeaderText="Aprobar" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkAprobarRequisicion" runat="server" OnCheckedChanged="chkAprobarRequisicion_CheckedChanged" AutoPostBack="true"
                                                    Checked='<%# Eval("aprobada").ToString() == "True" ? true : false %>'
                                                    Enabled='<%# Eval("aprobada").ToString() == "True" ? false : true %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:Panel>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>
                        <hr />
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>
                        <asp:Panel ID="pnlRequisicion" runat="server" Font-Size="12" HorizontalAlign="Center" BackColor="AliceBlue" >
                            <table style="border: thin solid #000000; font-size: 12px; " align="center">
                                <tr>
                                    <td >
                                        <table>
                                            <tr>
                                                <td style="vertical-align: top; text-align: right;">Solicitante:</td><td style="vertical-align: top; text-align: left;"><asp:DropDownList ID="drpSolicitante" runat="server" ></asp:DropDownList></td>
                                                <td style="text-align: right">Prioridad:</td><td style="text-align: left"><asp:DropDownList ID="drpPrioridad" runat="server" ></asp:DropDownList></td>
                                                <td style="width: 120px;" rowspan="3"></td>
                                                <td style="text-align:right; width: 150px;">N°</td>
                                                <td style="vertical-align: top; text-align: left;">
                                                    <asp:LinkButton ID="lnkNumeroDeRequisicion" runat="server" Font-Size="15px" ForeColor="Blue" Font-Names="Calibri" Visible="false" BackColor="White" ></asp:LinkButton>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: right">Proceso:</td><td style="text-align: left"><asp:DropDownList ID="drpProceso" runat="server" ></asp:DropDownList></td>
                                                <td colspan="2"></td>
                            
                                                <td style="vertical-align: top; text-align: right;">Fecha:</td>
                                                <td style="vertical-align: top; text-align: left;"><asp:TextBox ID="txtFecha" runat="server" ReadOnly="true" Width="70px" ></asp:TextBox></td>
                                            </tr>
                                            <tr>
                                                <td style="text-align: right" >Uso:</td>
                                                <td style="text-align: left" colspan="3" ><asp:TextBox ID="txtUso" runat="server" Width="320px" TextMode="MultiLine" Height="45px" ></asp:TextBox></td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="text-align: left; background-color: lightgray;">
                                        <asp:GridView ID="grvItems" runat="server"
                                            AutoGenerateColumns="false" CellPadding="0" CellSpacing="0"
                                            >
                                            <Columns>
                                                <asp:TemplateField HeaderText="Referencia" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtReferencia" runat="server" Font-Size="12px" BorderStyle="None" Width="100px" Text='<%# Bind("referencia") %>' ToolTip='<%# Bind("id") %>' style="text-align: center;" ></asp:TextBox>
                                                        <%--<ajax:AutoCompleteExtender ID="autoArticulo" runat="server" ServiceMethod="BuscarCoincidenciaDeArticulo"
                                                            MinimumPrefixLength="3" CompletionInterval="10" EnableCaching="false" CompletionSetCount="1" TargetControlID="txtArticulo"
                                                            FirstRowSelected="false" OnClientShown="resetPositionArticulo" ></ajax:AutoCompleteExtender>--%>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Descripción" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtDescripcion" runat="server" Font-Size="12px" BorderStyle="None" Width="400px" Text='<%# Bind("descripcion") %>' ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Cantidad" >
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="txtCantidad" runat="server" Font-Size="12px" BorderStyle="None" Width="100px" Text='<%# Bind("cantidad") %>' style="text-align: right;" ></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Requiere<br />verificación" ItemStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkRequiereVerificacion" runat="server" Checked='<%# Eval("requiereVerificacion").ToString() == "True" ? true : false %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Requiere certificado<br />de calidad" ItemStyle-HorizontalAlign="Center" >
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkRequiereCertificado" runat="server" Checked='<%# Eval("requiereCertificado").ToString() == "True" ? true : false %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                        <br />
                                        <br />
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <asp:Label ID="lblInfo" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

