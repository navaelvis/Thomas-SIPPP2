<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Traza.aspx.cs" Inherits="Operaciones_Traza" %>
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
    <asp:Panel ID="pnlTraza" runat="server" BackColor="AliceBlue" Font-Size="13px" >
        <asp:Panel ID="pnlParametros" runat="server" GroupingText="-" >
            <table>
                <tr>
                    <td>
                        Planta:
                    </td>
                    <td>
                        <asp:DropDownList ID="drpPlanta" runat="server" Font-Size="10" OnSelectedIndexChanged="drpPlanta_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                    </td>
                    <td>
                        <asp:UpdatePanel ID="updTurnosDePS" runat="server" >
                            <ContentTemplate>
                                <div id="divTurnosDePS" runat="server" visible="false" >
                                    &nbsp;
                                    Turno:
                                    <asp:DropDownList ID="drpTurnos" runat="server" >
                                        <asp:ListItem Value="T1" >Azul/Negro</asp:ListItem>
                                        <asp:ListItem Value="T2" >Rojo</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        Sello de trazabilidad:
                    </td>
                    <td>
                        <asp:TextBox ID="txtSelloDeTrazabilidad" runat="server" style="text-align: center;" ></asp:TextBox>
                    </td>
                    <td>
                        &nbsp;
                    </td>
                    <td>
                        <asp:Button ID="btnTrazar" runat="server" Text="Trazar" OnClick="btnTrazar_Click" />
                    </td>
                    <td>
                        <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlFabricación" runat="server" GroupingText="Fabricación" >
            <table>
                <tr>
                    <td>Fecha:</td><td>Máquina:</td><td>Turno:</td><td>Producto:</td><td>Total de cajas:</td>
                </tr>
                <tr>
                    <td style="text-align: center; width: 100px;">
                        <asp:Label ID="lblFecha" runat="server" BackColor="LightGray" Font-Bold="true" ></asp:Label>
                    </td>
                    <td style="text-align: center; width: 100px;">
                        <asp:Label ID="lblMaquina" runat="server" BackColor="LightGray" Font-Bold="true" ></asp:Label>
                    </td>
                    <td style="text-align: center; width: 100px;">
                        <asp:Label ID="lblTurno" runat="server" BackColor="LightGray" Font-Bold="true" ></asp:Label>
                    </td>
                    <td style="text-align: center; width: 100px;">
                        <asp:Label ID="lblProducto" runat="server" BackColor="LightGray" Font-Bold="true" ></asp:Label>
                    </td>
                    <td style="text-align: center; width: 100px;">
                        <asp:Label ID="lblTotalDeCajas" runat="server" BackColor="LightGray" Font-Bold="true" ></asp:Label>
                    </td>
                </tr>
            </table>
            <table>
                <tr>
                    <td>
                        Operadores:
                    </td>
                    <td>
                        Ayudante(s) de línea/Empacador(es):
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:ListBox ID="lstOperadores" runat="server" Width="220px" ></asp:ListBox>
                    </td>
                    <td>
                        <asp:ListBox ID="lstAyudantesDeLinea" runat="server" Width="220px" ></asp:ListBox>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlBobinaUtilizada" runat="server" GroupingText="Bobina utilizada:" >
            <table>
                <tr>
                    <td>Bobina utilizada:</td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="grvBobinaUtilizada" runat="server" HeaderStyle-BackColor="#00b0f0" AutoGenerateColumns="false" >
                            <Columns>
                                <asp:BoundField DataField="fechaDeBobina" HeaderText="Fecha de fabricaci&oacute;n" HeaderStyle-Width="180px" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="numeroDeBobina" HeaderText="N° de bobina" HeaderStyle-Width="170px" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="turnoDeBobina" HeaderText="Turno de frabicaci&oacute;n" HeaderStyle-Width="180px" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="operadorDeBobina" HeaderText="Operador" HeaderStyle-Width="180px" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="pesoDeCaja" HeaderText="Peso de caja" HeaderStyle-Width="180px" ItemStyle-HorizontalAlign="Center" />
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlInsumos" runat="server" GroupingText="Insumos:" >
            <table>
                <tr>
                    <td>Bolsas/Bobinas de empaque:</td>
                    <td>Cartones:</td>
                </tr>
                <tr>
                    <td>
                        <asp:GridView ID="grvBolsas" runat="server" HeaderStyle-BackColor="#00b0f0" AutoGenerateColumns="false" >
                            <Columns>
                                <asp:BoundField DataField="lote" HeaderText="Lote" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="ocReferencia" HeaderText="N° de Oc/Referencia" HeaderStyle-Width="170px" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="fechaDeCompra" HeaderText="Fecha de compra" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="fechaDeRecepcion" HeaderText="Fecha de recepción" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                            </Columns>
                        </asp:GridView>
                    </td>
                    <td>
                        <asp:GridView ID="grvCartones" runat="server" HeaderStyle-BackColor="#00b0f0" AutoGenerateColumns="false" >
                            <Columns>
                                <asp:BoundField DataField="lote" HeaderText="Lote" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="ocReferencia" HeaderText="N° de Oc/Referencia" HeaderStyle-Width="170px" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="fechaDeCompra" HeaderText="Fecha de compra" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="fechaDeRecepcion" HeaderText="Fecha de recepción" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <asp:Panel ID="pnlMateriaPrima" runat="server" GroupingText="Materia prima:" >
            <table>
                <tr>
                    <td>
                        <asp:GridView ID="grvMateriaPrima" runat="server" HeaderStyle-BackColor="#00b0f0" AutoGenerateColumns="false" >
                            <Columns>
                                <asp:BoundField DataField="lote" HeaderText="Lote" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="ocReferencia" HeaderText="N° de Oc/Referencia" HeaderStyle-Width="170px" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="fechaDeCompra" HeaderText="Fecha de compra" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                                <asp:BoundField DataField="fechaDeRecepcion" HeaderText="Fecha de recepción" HeaderStyle-Width="80px" ItemStyle-HorizontalAlign="Center" />
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </asp:Panel>
</asp:Content>

