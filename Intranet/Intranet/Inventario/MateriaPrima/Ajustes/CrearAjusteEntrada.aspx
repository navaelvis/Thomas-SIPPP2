<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="CrearAjusteEntrada.aspx.cs" Inherits="Inventario_MateriaPrima_Ajustes_CrearAjusteEntrada" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <asp:Image ID="a" runat="server" />
                    <img id="imgProgressBar" runat="server" alt="" src="~/Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updAjuste" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblBody" runat="server" HorizontalAlign="Center" >
                <asp:TableRow>
                    <asp:TableCell>
                        <asp:Panel ID="pnlAjuste" runat="server" GroupingText="Ajustes pendientes:" Width="625px" Font-Size="12px" >
                            <asp:GridView ID="grvAjustes" runat="server" Font-Size="12px"
                                AutoGenerateColumns="false" SelectedRowStyle-BackColor="AliceBlue"
                                HeaderStyle-BackColor="#8db4e3" >
                                <Columns>
                                    <asp:TemplateField HeaderText="Id" ItemStyle-HorizontalAlign="Center" >
                                        <ItemTemplate>
                                            <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="fecha" HeaderText="Fecha" />
                                    <asp:BoundField DataField="almacen" HeaderText="Almacén" />
                                    <asp:BoundField DataField="observacion" HeaderText="Observacion" />
                                </Columns>
                            </asp:GridView>
                        </asp:Panel>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>
                        <table style="font-size:12px;
                          background-color:aliceblue;
                          margin: auto;
                          width: 625px;
                          ">
                            <tr>
                                <td style="vertical-align: top;">
                                    <br />
                                    &nbsp;Número de ajuste:
                                    <asp:Label ID="lblId" runat="server" Font-Size="12px" Width="70px" ForeColor="Blue" ></asp:Label>
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td style="vertical-align: top;">
                                    <br />
                                    &nbsp;Fecha:
                                    <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" Width="70px" ReadOnly="true" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                                    <br />
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    &nbsp;Almacén: <br />
                                    &nbsp;<asp:DropDownList ID="drpAlmacen" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpAlmacen_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" >
                                    &nbsp;Observación:<br />
                                    &nbsp;<asp:TextBox ID="txtObservacion" runat="server" Font-Size="12px" TextMode="MultiLine"
                                        Height="40px" Width="600px" ></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" >
                                    <div style="overflow: auto;" >
                                        <table style="border-spacing: 0px; padding: 0px;">
                                            <tr>
                                                <td>
                                                    &nbsp;
                                                </td>
                                                <td>
                                                    <asp:GridView ID="grvAjusteDetalle" runat="server" AutoGenerateColumns="false"
                                                        HeaderStyle-BackColor="#8db4e3" Font-Size="12px"
                                                        OnRowDataBound="grvTransferenciaDetalle_RowDataBound"
                                                         >
                                                        
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Artículo" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="100px" >
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="btnCodigoArticulo" runat="server" Font-Size="11px" OnClick="btnCodigoArticulo_Click" Text='<%# Bind("codigoArticulo") %>' ToolTip='<%# Bind("idArticulo") %>' ></asp:LinkButton>
                                                                    <asp:DropDownList ID="drpArticulos" runat="server" Font-Size="11px" style="border: none;"
                                                                        OnSelectedIndexChanged="drpArticulos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:BoundField HeaderText="Descripción" DataField="descripcion" ItemStyle-Width="370px" ItemStyle-Font-Size="11px" />
                                                            <%--<asp:BoundField HeaderText="Disponible" DataField="disponible" ItemStyle-HorizontalAlign="Center" ItemStyle-Font-Size="11px" />--%>
                                                            <asp:TemplateField HeaderText="Cantidad" ItemStyle-HorizontalAlign="Center" >
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblCantidad" runat="server" Text='<%# Bind("cantidad") %>' Font-Size="11px" ></asp:Label>
                                                                    <asp:TextBox ID="txtCantidad" runat="server" Text='<%# Bind("cantidad") %>' Font-Size="11px" BorderStyle="None"
                                                                        style="text-align: center;" Width="50px" ></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Numero de lote" ItemStyle-HorizontalAlign="Center" >
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblNumeroDeLote" runat="server" Text='<%# Bind("numeroDeLote") %>' Font-Size="11px" ></asp:Label>
                                                                    <asp:TextBox ID="txtNumeroDeLote" runat="server" Text='<%# Bind("numeroDeLote") %>' Font-Size="11px" BorderStyle="None"
                                                                        style="text-align: center;" Width="50px" ></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                    &nbsp;
                                    <asp:LinkButton ID="btnAgregarArticulo" runat="server" Font-Size="12px" Text="Agregar artículo" OnClick="btnAgregarArticulo_Click" ></asp:LinkButton>
                                    <br />
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Total de ítems: <asp:Label ID="lblTotalCantidad" runat="server" Font-Size="14px" Font-Bold="true" ></asp:Label>
                                    <br />
                                    <br />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" Font-Size="11px" OnClick="btnNuevo_Click" />
                                    <asp:Button ID="btnEnviar" runat="server" Text="Enviar" Font-Size="11px" OnClick="btnEnviar_Click" />
                                    <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" Font-Size="11px" OnClick="btnCancelar_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td >
                                    <asp:Label ID="lblInfo" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <%--<div style="height:15px;">
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal1" runat="server" HorizontalAlign="Center" >
                    <asp:Image ID="a" runat="server" />
                    <img id="imgProgressBar" runat="server" alt="" src="~/Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>--%>
</asp:Content>

