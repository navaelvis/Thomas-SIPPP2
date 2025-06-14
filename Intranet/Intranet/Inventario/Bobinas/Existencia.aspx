<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Existencia.aspx.cs" Inherits="Inventario_Bobinas_Existencia" %>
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
            <table style="font-size: 12px; margin:auto;">
                <tr>
                    <td>
                        <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" >
                            <asp:TableRow>
                                <asp:TableCell>
                                    <asp:Label ID="lblFecha" runat="server" Font-Size="11px" Text="Fecha: " ></asp:Label>
                                    <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" OnTextChanged="txtFecha_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                    <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                                    <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                                </asp:TableCell>
                            </asp:TableRow>
                        </asp:Table>
                        <hr />
                        <br />
                        <asp:Table ID="tblResumen" runat="server" HorizontalAlign="Center" Font-Size="11px" CellSpacing="0" ></asp:Table>
                    </td>
                </tr>
            </table>
            <ajax:ModalPopupExtender ID="modDetalleDeBobinasPorProducto" runat="server" PopupControlID="pnlDetalleDeBobinasPorProducto" TargetControlID="btn" CancelControlID="btnVolver" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Button ID="btn" runat="server" BackColor="White" BorderStyle="None" />
            <asp:Panel ID="pnlDetalleDeBobinasPorProducto" runat="server" BackColor="White" HorizontalAlign="Center" ScrollBars="Vertical" Height="400px" >
                &nbsp;&nbsp;
                <asp:Label ID="lblProducto" runat="server" Font-Size="13px" ></asp:Label>
                &nbsp;&nbsp;
                <br />
                <br />
                <asp:GridView ID="grvDetalleDeBobinasPorProducto" runat="server" Font-Size="13px"
                    HeaderStyle-BackColor="#8db4e3"
                    AutoGenerateColumns="false" 
                     >
                    <Columns>
                        <asp:BoundField DataField="fechaDeBobina" HeaderText="Fecha de bobina" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="numeroDeBobina" HeaderText="N° de bobina" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="peso" HeaderText="Peso" ItemStyle-HorizontalAlign="Right" />
                    </Columns>
                </asp:GridView>
                <asp:LinkButton ID="btnVolver" runat="server" Text="Volver" Font-Size="12px" />
            </asp:Panel>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="txtFecha" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>