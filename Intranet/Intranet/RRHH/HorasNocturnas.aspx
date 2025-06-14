<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="HorasNocturnas.aspx.cs" Inherits="RRHH_HorasNocturnas" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script>
        function posicionDeDetalleDeChequeo(object, args) {
            var tb = document.getElementById(object._element.id); // tb.id is the associated textbox ID in the grid.
            // Get the position with scrolling.
            var tbposition = [tb.offsetLeft + tb.offsetParent.offsetLeft, tb.offsetTop + tb.offsetParent.offsetTop];
            var xposition = tbposition[0] - 40; // -40 lined it up horizontally with the textbox in my circumstance
            var yposition = tbposition[1] + 22; // 22 = textbox height + no spacing

            var ex = object._completionListElement;
            if (ex)
                $common.setLocation(
                    ex,
                    new Sys.UI.Point(
                        tb.offsetParent.offsetParent.offsetParent.offsetParent.offsetLeft +
                        tb.offsetParent.offsetParent.offsetParent.offsetLeft +
                        tb.offsetParent.offsetParent.offsetLeft +
                        tb.offsetParent.offsetLeft + 200,
                        tb.offsetParent.offsetParent.offsetParent.offsetParent.offsetTop +
                        tb.offsetParent.offsetParent.offsetParent.offsetTop +
                        tb.offsetParent.offsetParent.offsetTop +
                        tb.offsetParent.offsetTop + 8
                        ));
        }
    </script>
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updHorasNocturnas" runat="server" >
        <ContentTemplate>
            <div>   
                <table style="font-size: 12px; margin: auto;">
                    <%--<tr>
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
                    </tr>--%>
                    <tr>
                        <td>Departamento:</td>
                        <td>
                            <asp:DropDownList ID="drpDepartamento" runat="server" OnSelectedIndexChanged="drpDepartamento_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </td>
                        <%--<td>Cargo:</td>
                        <td>
                            <asp:DropDownList ID="drpCargo" runat="server" ></asp:DropDownList>
                        </td>--%>
                        <td>
                            <%--<asp:Button ID="btnFiltrar" runat="server" Font-Size="11px" Text="Filtrar" />--%>
                        </td>
                        <td style="width: 200px;"></td>
                        <td>
                            <asp:Button ID="btnGenerarHorasNocturnas" runat="server" Font-Size="11px" Width="103px" Text="Horas nocturnas" OnClick="btnGenerarHorasNocturnas_Click" />
                        </td>
                        <td>
                            <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>Chequeos:</td>
                        <td>
                            <asp:FileUpload ID="fupChequeos" runat="server" />
                            <asp:Label ID="lblFileName" runat="server" ForeColor="White" ></asp:Label>
                        </td>
                        <td></td>
                        <td></td>
                        <td>
                            <asp:Button ID="btnGenerarTxtParaGalac" runat="server" Font-Size="11px" Width="103px" Text="Generar .txt" OnClick="btnGenerarTxtParaGalac_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5">
                            <hr />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="5">
                            <table>
                                <tr>
                                    <td>
                                        <asp:Panel ID="pnlHorasNocturnas" runat="server" GroupingText="Resumen:" ScrollBars="Vertical" style="height: 400px; width: 290px; " >
                                            <asp:GridView ID="grvHorasNocturnas" runat="server" AutoGenerateColumns="false"
                                                SelectedRowStyle-BackColor="LightGreen"
                                                HeaderStyle-BackColor="#8db4e3"
                                                 >
                                                <Columns>
                                                    <asp:BoundField DataField="id" HeaderText="Id" />
                                                    <asp:TemplateField HeaderText="Trabajador" ItemStyle-HorizontalAlign="Left" >
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblTrabajador" runat="server" Text='<%# Bind("nombre") %>' ToolTip='<%# Bind("codigo") %>' ></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Horas nocturnas" ItemStyle-HorizontalAlign="Right" >
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkHorasNocturnas" runat="server" Text='<%# Bind("horasNocturnas") %>' ToolTip='<%# Bind("id") %>' OnClick="lnkHorasNocturnas_Click" ></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                    </td>
                                    <td style="vertical-align: top; height: 400px; width: 360px; text-align: center;">
                                        <asp:Panel ID="pnlDetalleDeChequeoPorTrabajador" runat="server" GroupingText="Detalle:" >
                                            <asp:GridView ID="grvDetalleDeChqueoPorTrabajador" runat="server" AutoGenerateColumns="false" HorizontalAlign="Center" Visible="false"
                                                HeaderStyle-BackColor="#8db4e3"
                                                Font-Size="12px"
                                                    >
                                                <Columns>
                                                    <asp:BoundField DataField="registroDeEntrada" HeaderText="Registro de entrada" />
                                                    <asp:BoundField DataField="registroDeSalida" HeaderText="Registro de salida" />
                                                </Columns>
                                            </asp:GridView>
                                        </asp:Panel>
                                        <br />
                                        <asp:Button ID="btnVolver" runat="server" Text="Volver" OnClick="btnVolver_Click" Visible="false" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnGenerarHorasNocturnas" />
            <asp:PostBackTrigger ControlID="btnGenerarTxtParaGalac" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

