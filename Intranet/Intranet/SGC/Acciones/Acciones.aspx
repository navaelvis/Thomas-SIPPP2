<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Acciones.aspx.cs" Inherits="SGC_Acciones" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<%@ Register TagPrefix="Intranet" TagName="EditarMultiplesAccionesDelSgc" Src="~/General/EditarMultiplesAccionesDelSgc.ascx" %>
<%--<%@ Reference Control="~/General/EditarMultiplesAccionesDelSgc.ascx" %>--%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
        function showPopUp() {
            var x = $find('modEditarAccion');
            x.show();
            return false;

            //var elemets = document.getElementsByTagName("*");
            //var mpe;
            //for (var i = 0; i < elemets.length; i++) {
            //    var id = elemets[i].id
            //    if (id.indexOf("modEditar") >= 0) {
            //        mpe = elemets[i];
            //        mpe.show();
            //    }
            //}
        }
    </script>
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updAcciones" runat="server" >
        <ContentTemplate>
            <asp:Panel ID="pnlAcciones" runat="server" GroupingText="Acciones:" Font-Size="12px" Font-Names="Calibri" BackColor="AliceBlue" >
                <table>
                    <tr>
                        <td style="vertical-align:top;">
                            <table>
                                <tr>
                                    <td>Proceso:</td>
                                    <td>Tipo de acción:</td>
                                    <td>Estado:</td>
                                    <td>Vía de detección:</td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:DropDownList ID="drpProcesos" runat="server" Font-Size="11px" Font-Names="Calibri" ></asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="drpTiposAcciones" runat="server" Font-Size="11px" Font-Names="Calibri" ></asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="drpEstadosAccion" runat="server" Font-Size="11px" Font-Names="Calibri" ></asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="drpViasDeteccion" runat="server" Font-Size="11px" Font-Names="Calibri" ></asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Button ID="btnFiltrar" runat="server" Font-Size="12px" Text="Filtrar" OnClick="btnFiltrar_Click" BackColor="#0099cc" />
                                        <ajax:RoundedCornersExtender ID="rndBtnFiltrar" runat="server" Corners="All" Radius="4" TargetControlID="btnFiltrar" ></ajax:RoundedCornersExtender>
                                    </td>
                                </tr>
                            </table>
                        </td>
                        <td>
                            
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div style="height: 200px; overflow: auto;" >
                                <asp:GridView ID="grvAcciones" runat="server" Font-Size="12px" AutoGenerateColumns="false" 
                                    HeaderStyle-BackColor="#8db4e3" AlternatingRowStyle-BackColor="#f1f1f1" EmptyDataText="Sin acciones" ShowHeaderWhenEmpty="true"
                                    SelectedRowStyle-BackColor="LightGreen"  
                                    >
                                    <Columns>
                                        <asp:TemplateField HeaderText="Código" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-BorderStyle="None" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnCodigo" runat="server" Text='<%# Bind("codigoAccion") %>' Tooltip='<%# Bind("id") %>' Font-Size="11px" OnClick="btnCodigo_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="proceso" HeaderText="Proceso" HeaderStyle-Width="100px" ItemStyle-BorderStyle="None" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="fecha" HeaderText="Fecha" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-BorderStyle="None" />
                                        <asp:BoundField DataField="viaDeteccion" HeaderText="Vía de detección" HeaderStyle-Width="115px" ItemStyle-BorderStyle="None" ItemStyle-HorizontalAlign="Center" />
                                        <asp:BoundField DataField="estado" HeaderText="Estado" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" ItemStyle-BorderStyle="None" />
                                        <asp:BoundField DataField="descripcion" HeaderText="Descripción" HeaderStyle-Width="485px" ItemStyle-BorderStyle="None" ItemStyle-Wrap="false" />
                                    </Columns>
                                </asp:GridView>
                                <br />
                            </div>
                            Total de acciones: <asp:Label ID="lblTotalAcciones" runat="server" Text="" Font-Bold="true" ></asp:Label>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            <ajax:RoundedCornersExtender ID="rndPnlAcciones" runat="server" Corners="All" Radius="5" TargetControlID="pnlAcciones" ></ajax:RoundedCornersExtender>
            <asp:Panel ID="pnlEditarAccion" runat="server" GroupingText="" Font-Size="12px" Font-Names="Calibri" BackColor="AliceBlue" >
                <div style="overflow-x: auto;" >
                    <ajax:TabContainer ID="tabAcciones" runat="server" ></ajax:TabContainer>
                    <asp:Table ID="tbl" runat="server" HorizontalAlign="Center" >
                        <asp:TableRow>
                            <asp:TableCell>
                                <asp:Button ID="btnVolver" runat="server" Text="Volver" Font-Size="12px" Font-Names="Calibri" />
                                <asp:Button ID="btnCerrarPop" runat="server" Text="" BorderStyle="None" BackColor="Transparent" />
                            </asp:TableCell>
                        </asp:TableRow>
                    </asp:Table>
                </div>
            </asp:Panel>
            <ajax:RoundedCornersExtender ID="rndPnlEditarAccion" runat="server" Corners="All" Radius="5" TargetControlID="pnlEditarAccion" ></ajax:RoundedCornersExtender>
            <asp:Button ID="btn" runat="server" Enabled="false" BackColor="Transparent" BorderStyle="None" />
            <ajax:ModalPopupExtender ID="modEditarAccion" runat="server"
                CancelControlID="btnCerrarPop"
                PopupControlID="pnlEditarAccion"
                TargetControlID="btn"
                BehaviorID="modEditarAccion"
                BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:ListBox ID="lstAccionesEnEdicion" runat="server" Visible="false" ></asp:ListBox>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

