<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ProduccionPP2Empacadores.aspx.cs" Inherits="Operaciones_Polipropileno2_ProduccionPP2Empacadores" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" >
        function txtPesoPromT1_KeyPress() {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_txtPesoPromT1");
            CambiarPuntoPorComa(ctrl);
            //for (var i = 0; i < ctrl.value.length; i++) {
            //    if (ctrl.value.charCodeAt(i) == 46) {
            //        ctrl.value = ctrl.value.replace('.', ',');
            //    }
            //}
        }

        function txtPesoPromT2_KeyPress() {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_txtPesoPromT2");
            CambiarPuntoPorComa(ctrl);
            //for (var i = 0; i < ctrl.value.length; i++) {
            //    if (ctrl.value.charCodeAt(i) == 46) {
            //        ctrl.value = ctrl.value.replace('.', ',');
            //    }
            //}
        }

        function txtPesoPromT3_KeyPress() {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_txtPesoPromT3");
            CambiarPuntoPorComa(ctrl);
            //for (var i = 0; i < ctrl.value.length; i++) {
            //    if (ctrl.value.charCodeAt(i) == 46) {
            //        ctrl.value = ctrl.value.replace('.', ',');
            //    }
            //}
        }

        function txtCajasProducidasT1_KeyPress(indice) {
            var ctrl = null;
            if (indice < 10)
                ctrl = document.getElementById("ctl00_ContentPlaceHolder1_grvEmpacadoresT1_ctl0" + indice + "_txtCajasProducidasT1");
            else
                ctrl = document.getElementById("ctl00_ContentPlaceHolder1_grvEmpacadoresT1_ctl" + indice + "_txtCajasProducidasT1");
            CambiarPuntoPorComa(ctrl);
        }

        function txtCajasProducidasT2_KeyPress(indice) {
            var ctrl = null;
            if (indice < 10)
                ctrl = document.getElementById("ctl00_ContentPlaceHolder1_grvEmpacadoresT2_ctl0" + indice + "_txtCajasProducidasT2");
            else
                ctrl = document.getElementById("ctl00_ContentPlaceHolder1_grvEmpacadoresT2_ctl" + indice + "_txtCajasProducidasT2");
            CambiarPuntoPorComa(ctrl);
        }

        function txtCajasProducidasT3_KeyPress(indice) {
            var ctrl = null;
            if (indice < 10)
                ctrl = document.getElementById("ctl00_ContentPlaceHolder1_grvEmpacadoresT3_ctl0" + indice + "_txtCajasProducidasT3");
            else
                ctrl = document.getElementById("ctl00_ContentPlaceHolder1_grvEmpacadoresT3_ctl" + indice + "_txtCajasProducidasT3");
            CambiarPuntoPorComa(ctrl);
        }

        function txtPesoT1_KeyPress(indice) {
            var ctrl = null;
            if(indice < 10)
                ctrl = document.getElementById("ctl00_ContentPlaceHolder1_grvPesajesT1_ctl0" + indice + "_txtPesoT1");
            else
                ctrl = document.getElementById("ctl00_ContentPlaceHolder1_grvPesajesT1_ctl" + indice + "_txtPesoT1");
            CambiarPuntoPorComa(ctrl);
        }

        function txtPesoT2_KeyPress(indice) {
            var ctrl = null;
            if (indice < 10)
                ctrl = document.getElementById("ctl00_ContentPlaceHolder1_grvPesajesT2_ctl0" + indice + "_txtPesoT2");
            else
                ctrl = document.getElementById("ctl00_ContentPlaceHolder1_grvPesajesT2_ctl" + indice + "_txtPesoT2");
            CambiarPuntoPorComa(ctrl);
        }

        function txtPesoT3_KeyPress(indice) {
            var ctrl = null;
            if (indice < 10)
                ctrl = document.getElementById("ctl00_ContentPlaceHolder1_grvPesajesT3_ctl0" + indice + "_txtPesoT3");
            else
                ctrl = document.getElementById("ctl00_ContentPlaceHolder1_grvPesajesT3_ctl" + indice + "_txtPesoT3");
            CambiarPuntoPorComa(ctrl);
        }

        function CambiarPuntoPorComa(pObjeto) {
            for (var i = 0; i < pObjeto.value.length; i++) {
                if (pObjeto.value.charCodeAt(i) == 46) {
                    pObjeto.value = pObjeto.value.replace('.', ',');
                }
            }
        }
    </script>
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updEncabezado" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" >
                <asp:TableRow runat="server" >
                    <asp:TableCell runat="server" ></asp:TableCell>
                    <asp:TableCell runat="server" >
                        <asp:Label ID="lblTurno" runat="server" Text="Máquina" ></asp:Label>
                        &nbsp;
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow runat="server" >
                    <asp:TableCell runat="server" >
                        <asp:Label ID="lblFecha" runat="server" Font-Size="11px" Text="Fecha: " ></asp:Label>
                        <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" OnTextChanged="txtFecha_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                        <asp:Panel ID="pnlFecha" runat="server" >
                            <asp:Calendar ID="calFecha" runat="server" BackColor="White" WeekendDayStyle-BackColor="WhiteSmoke" TodayDayStyle-BorderWidth="1px" TodayDayStyle-BorderColor="Blue" OtherMonthDayStyle-BackColor="LightGray" OnSelectionChanged="calFecha_SelectionChanged" ></asp:Calendar>
                        </asp:Panel>
                        <ajax:PopupControlExtender ID="popCalFecha" runat="server" TargetControlID="txtFecha" PopupControlID="pnlFecha" Position="Bottom" ></ajax:PopupControlExtender>
                        <%--<ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>--%>
                        &nbsp;&nbsp;
                    </asp:TableCell>
                    <asp:TableCell runat="server" >
                        <asp:DropDownList ID="drpMaquina" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpMaquina_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        &nbsp;&nbsp;
                    </asp:TableCell>
                    <asp:TableCell>
                        <asp:Button ID="btnConsulta" runat="server" Font-Size="11px" Text="Consultar" OnClick="btnConsulta_Click" />
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
        </ContentTemplate>
    </asp:UpdatePanel>
    <hr />
    <asp:UpdatePanel ID="updProduccion" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblProduccion" runat="server" Font-Size="12px" >
                <asp:TableRow runat="server" >
                    <asp:TableCell runat="server" >
                        <asp:Panel ID="pnlT1" runat="server" GroupingText="T1:" BackColor="AliceBlue" Width="1004px" >
                            <table>
                                <tr>
                                    <td style="vertical-align:top;">
                                        <table>
                                            <tr>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblProductoT1" runat="server" Text="Producto:" ></asp:Label>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblSupervisorT1" runat="server" Text="Supervisor:" ></asp:Label>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblOperadorT1" runat="server" Text="Operador:" ></asp:Label>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblEmpacadorT1" runat="server" Text="Empacador(es):" ></asp:Label>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblProduccionT1" runat="server" Text="Cajas:" ></asp:Label>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblPesoPromT1" runat="server" Text="Peso prom:" ></asp:Label>
                                                </td>
                                            </tr>
                                            <tr style="border:none; vertical-align:top;">
                                                <td style="vertical-align:top;">
                                                    <asp:DropDownList ID="drpProductoT1" runat="server" Font-Size="11px" Width="90px" ></asp:DropDownList>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:DropDownList ID="drpSupervisorT1" runat="server" Font-Size="11px" Width="125px" ></asp:DropDownList>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:DropDownList ID="drpOperadorT1" runat="server" Font-Size="11px" Width="125px" ></asp:DropDownList>
                                                </td>
                                                <td style="vertical-align:top; border:none;">
                                                    <asp:DropDownList ID="drpEmpacadoresT1" runat="server" Font-Size="11px" Width="170px" OnSelectedIndexChanged="drpEmpacadoresT1_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                    <asp:GridView ID="grvEmpacadoresT1" runat="server" AutoGenerateColumns="false" Font-Size="10px" BackColor="White" ShowHeader="false" OnRowCreated="grvEmpacadoresT1_RowCreated" >
                                                        <Columns>
                                                            <asp:TemplateField ItemStyle-Width="131px" >
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="lnkNombreT1" runat="server" Text='<%# Bind("text") %>' Font-Size="10px" OnClick="lnkNombreT1_Click" ></asp:LinkButton>
                                                                    <asp:Label ID="lblId" runat="server" Text='<%# Bind("id") %>' Font-Size="10px" Visible="false" ></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtCajasProducidasT1" runat="server" Font-Size="11px" Width="30px" BorderStyle="None" Text='<%# Bind("cajas") %>' OnTextChanged="txtCajasProducidasT1_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                                    <asp:RegularExpressionValidator ID="valCajasProducidas" runat="server" ControlToValidate="txtCajasProducidasT1" ValidationExpression="[0-9]?[0-9](\,[0-9][0-9]?)?" ErrorMessage=""  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                                    <ajax:TextBoxWatermarkExtender ID="txtExtCajasProducidas" runat="server" TargetControlID="txtCajasProducidasT1" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:TextBox ID="txtProduccionT1" runat="server" Width="25px" Font-Size="11px" OnTextChanged="txtProduccionT1_TextChanged" AutoPostBack="true" ReadOnly="true" ></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="valProduccionT1" runat="server" ControlToValidate="txtProduccionT1" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                    <ajax:TextBoxWatermarkExtender ID="txtExtProduccionT1" runat="server" TargetControlID="txtProduccionT1" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:TextBox ID="txtPesoPromT1" runat="server" Width="30px" Font-Size="11px" ></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="valPesoPromT1" runat="server" ControlToValidate="txtPesoPromT1" ValidationExpression="[0-9]?[0-9](\,[0-9][0-9]?)?" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                    <ajax:TextBoxWatermarkExtender ID="txtExtPesoPromT1" runat="server" TargetControlID="txtPesoPromT1" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                    <ajax:ModalPopupExtender ID="modTxtPesoPromT1" runat="server" TargetControlID="txtPesoPromT1" PopupControlID="pnlPesoPromT1" CancelControlID="btnAceptarT1" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="vertical-align:top;">
                                        <asp:Panel ID="pnlCausaT1" runat="server" GroupingText="Causas de parada" >
                                            <asp:GridView ID="grvCausasT1" runat="server" AutoGenerateColumns="false" Font-Size="11px" OnRowCommand="grvCausasT1_RowCommand" >
                                                <HeaderStyle BackColor="#00b0f0" />
                                                <Columns>
                                                    <asp:TemplateField ControlStyle-Width="12px">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="btnQuitarCausaT1" runat="server" Text='<%# Bind("id") %>' ForeColor="Red" CommandName='<%# Bind("codigoCausaParada") %>' CommandArgument='<%# Bind("id") %>' ></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="codigoCausaParada" HeaderText="Código" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="185px" />
                                                    <asp:TemplateField HeaderText="Hora de parada" ItemStyle-HorizontalAlign="Center" >
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtHoraDeParadaT1" runat="server" Font-Size="11px" Text='<%# Bind("horaParada") %>' Style="text-align:center;" BorderStyle="None" Width="40px" MaxLength="5" ></asp:TextBox>
                                                            <ajax:MaskedEditExtender ID="mskHoraT1" runat="server" Mask="99:99" MaskType="Time" MessageValidatorTip="true" TargetControlID="txtHoraDeParadaT1" ></ajax:MaskedEditExtender>
                                                            <asp:RegularExpressionValidator ID="valHoraT1" runat="server" ControlToValidate="txtHoraDeParadaT1" ValidationExpression="(([01]?[0-9]|2[0-3]):[0-5][0-9])?" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Tiempo de parada" ItemStyle-HorizontalAlign="Center" >
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtTiempoDeParadaT1" runat="server" Font-Size="11px" Text='<%# Bind("tiempoParada") %>' Style="text-align:center;" BorderStyle="None" Width="40px" MaxLength="3" OnTextChanged="txtTiempoDeParadaT1_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                            <asp:RegularExpressionValidator ID="valTiempoT1" runat="server" ControlToValidate="txtTiempoDeParadaT1" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="cajasAfectadas" HeaderText="Cajas afectadas" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="95px" />
                                                    <asp:TemplateField HeaderText="Observación" ItemStyle-HorizontalAlign="Center" >
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtObservacionT1" runat="server" Font-Size="11px" Text='<%# Bind("observacion") %>' Style="text-align:center;" BorderStyle="None" Width="450px" ></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                            <asp:LinkButton ID="btnAgregarCausaT1" runat="server" Text="Agregar" Font-Size="11px" ></asp:LinkButton>
                                            <ajax:ModalPopupExtender ID="modExtCausaT1" runat="server" TargetControlID="btnAgregarCausaT1" CancelControlID="lstExtCausasT1" PopupControlID="pnlCausasT1" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                        </asp:Panel>
                                        <%--<asp:Panel ID="pnlCausaT1" runat="server" GroupingText="Causas de parada" Width="320px"  >
                                            <asp:GridView ID="grvCausasT1" runat="server" AutoGenerateColumns="false" Font-Size="11px" OnRowCommand="grvCausasT1_RowCommand" >
                                                <HeaderStyle BackColor="#00b0f0" />
                                                <Columns>
                                                    <asp:TemplateField ControlStyle-Width="12px">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="btnQuitarCausaT1" runat="server" Text='<%# Bind("id") %>' ForeColor="Red" CommandName='<%# Bind("codigoCausaParada") %>' CommandArgument='<%# Bind("id") %>' ></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="codigoCausaParada" HeaderText="Código" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="200px" />
                                                    <asp:TemplateField HeaderText="Cajas afectadas" ItemStyle-HorizontalAlign="Center" >
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtCajasAfectadasT1" runat="server" Font-Size="11px" Width="70px" Text='<%# Bind("cajasAfectadas") %>' Style="text-align:center;" BorderStyle="None" ></asp:TextBox>
                                                            <asp:RegularExpressionValidator ID="valCausaT1" runat="server" ControlToValidate="txtCajasAfectadasT1" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                            <ajax:TextBoxWatermarkExtender ID="txtExtCausaT1" runat="server" TargetControlID="txtCajasAfectadasT1" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                            <asp:LinkButton ID="btnAgregarCausaT1" runat="server" Text="Agregar" Font-Size="11px" ></asp:LinkButton>
                                            <ajax:ModalPopupExtender ID="modExtCausaT1" runat="server" TargetControlID="btnAgregarCausaT1" CancelControlID="lstExtCausasT1" PopupControlID="pnlCausasT1" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                        </asp:Panel>--%>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow runat="server" >
                    <asp:TableCell runat="server" >
                        <asp:Panel ID="pnlT2" runat="server" GroupingText="T2:" BackColor="AliceBlue" >
                            <table>
                                <tr>
                                    <td style="vertical-align:top;">
                                        <table>
                                            <tr>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblProductoT2" runat="server" Text="Producto:" ></asp:Label>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblSupervisorT2" runat="server" Text="Supervisor:" ></asp:Label>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblOperadorT2" runat="server" Text="Operador:" ></asp:Label>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblEmpacadorT2" runat="server" Text="Empacador(es):" ></asp:Label>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblProduccionT2" runat="server" Text="Cajas:" ></asp:Label>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblPesoPromT2" runat="server" Text="Peso prom:" ></asp:Label>
                                                </td>
                                            </tr>
                                            <tr style="vertical-align:top;">
                                                <td style="vertical-align:top;">
                                                    <asp:DropDownList ID="drpProductoT2" runat="server" Font-Size="11px" Width="90px" ></asp:DropDownList>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:DropDownList ID="drpSupervisorT2" runat="server" Font-Size="11px" Width="125px" ></asp:DropDownList>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:DropDownList ID="drpOperadorT2" runat="server" Font-Size="11px" Width="125px" ></asp:DropDownList>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:DropDownList ID="drpEmpacadoresT2" runat="server" Font-Size="11px" Width="170px" OnSelectedIndexChanged="drpEmpacadoresT2_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                    <%--<asp:Panel ID="pnlLstEmpacadoresT2" runat="server" >
                                                        <asp:ListBox ID="lstEmpacadoresT2" runat="server" Font-Size="11px" Height="50px" Width="170px" Visible="false" OnSelectedIndexChanged="lstEmpacadoresT2_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                                    </asp:Panel>--%>
                                                    <asp:GridView ID="grvEmpacadoresT2" runat="server" AutoGenerateColumns="false" Font-Size="10px" BackColor="White" ShowHeader="false"  OnRowCreated="grvEmpacadoresT2_RowCreated" >
                                                        <Columns>
                                                            <asp:TemplateField ItemStyle-Width="131px" >
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="lnkNombreT2" runat="server" Text='<%# Bind("text") %>' Font-Size="10px" OnClick="lnkNombreT2_Click" ></asp:LinkButton>
                                                                    <asp:Label ID="lblId" runat="server" Text='<%# Bind("id") %>' Font-Size="10px" Visible="false" ></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtCajasProducidasT2" runat="server" Font-Size="11px" Width="30px" BorderStyle="None" Text='<%# Bind("cajas") %>' OnTextChanged="txtCajasProducidasT2_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                                    <asp:RegularExpressionValidator ID="valCajasProducidas" runat="server" ControlToValidate="txtCajasProducidasT2" ValidationExpression="[0-9]?[0-9](\,[0-9][0-9]?)?" ErrorMessage=""  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                                    <ajax:TextBoxWatermarkExtender ID="txtExtCajasProducidas" runat="server" TargetControlID="txtCajasProducidasT2" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:TextBox ID="txtProduccionT2" runat="server" Width="25px" Font-Size="11px" OnTextChanged="txtProduccionT2_TextChanged" AutoPostBack="true" ReadOnly="true" ></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="valProduccionT2" runat="server" ControlToValidate="txtProduccionT2" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                    <ajax:TextBoxWatermarkExtender ID="txtExtProduccionT2" runat="server" TargetControlID="txtProduccionT2" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:TextBox ID="txtPesoPromT2" runat="server" Width="30px" Font-Size="11px" ></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="valPesoPromT2" runat="server" ControlToValidate="txtPesoPromT2" ValidationExpression="[0-9]?[0-9](\,[0-9][0-9]?)?" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                    <ajax:TextBoxWatermarkExtender ID="txtExtPesoPromT2" runat="server" TargetControlID="txtPesoPromT2" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                    <ajax:ModalPopupExtender ID="modTxtPesoPromT2" runat="server" TargetControlID="txtPesoPromT2" PopupControlID="pnlPesoPromT2" CancelControlID="btnAceptarT2" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="vertical-align:top;">
                                        <asp:Panel ID="pnlCausaT2" runat="server" GroupingText="Causas de parada" >
                                            <asp:GridView ID="grvCausasT2" runat="server" AutoGenerateColumns="false" Font-Size="11px" OnRowCommand="grvCausasT2_RowCommand" >
                                                <HeaderStyle BackColor="#00b0f0" />
                                                <Columns>
                                                    <asp:TemplateField ControlStyle-Width="12px">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="btnQuitarCausaT2" runat="server" Text='<%# Bind("id") %>' ForeColor="Red" CommandName='<%# Bind("codigoCausaParada") %>' CommandArgument='<%# Bind("id") %>' ></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="codigoCausaParada" HeaderText="Código" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="185px" />
                                                    <asp:TemplateField HeaderText="Hora de parada" ItemStyle-HorizontalAlign="Center" >
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtHoraDeParadaT2" runat="server" Font-Size="11px" Text='<%# Bind("horaParada") %>' Style="text-align:center;" BorderStyle="None" Width="40px" MaxLength="5" ></asp:TextBox>
                                                            <ajax:MaskedEditExtender ID="mskHoraT2" runat="server" Mask="99:99" MaskType="Time" MessageValidatorTip="true" TargetControlID="txtHoraDeParadaT2" ></ajax:MaskedEditExtender>
                                                            <asp:RegularExpressionValidator ID="valHoraT2" runat="server" ControlToValidate="txtHoraDeParadaT2" ValidationExpression="(([01]?[0-9]|2[0-3]):[0-5][0-9])?" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Tiempo de parada" ItemStyle-HorizontalAlign="Center" >
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtTiempoDeParadaT2" runat="server" Font-Size="11px" Text='<%# Bind("tiempoParada") %>' Style="text-align:center;" BorderStyle="None" Width="40px" MaxLength="3" OnTextChanged="txtTiempoDeParadaT2_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                            <asp:RegularExpressionValidator ID="valTiempoT2" runat="server" ControlToValidate="txtTiempoDeParadaT2" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="cajasAfectadas" HeaderText="Cajas afectadas" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="95px" />
                                                    <asp:TemplateField HeaderText="Observación" ItemStyle-HorizontalAlign="Center" >
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtObservacionT2" runat="server" Font-Size="11px" Text='<%# Bind("observacion") %>' Style="text-align:center;" BorderStyle="None" Width="450px" ></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                            <asp:LinkButton ID="btnAgregarCausaT2" runat="server" Text="Agregar" Font-Size="11px" ></asp:LinkButton>
                                            <ajax:ModalPopupExtender ID="modExtCausaT2" runat="server" TargetControlID="btnAgregarCausaT2" CancelControlID="lstExtCausasT2" PopupControlID="pnlCausasT2" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                        </asp:Panel>
                                        <%--<asp:Panel ID="pnlCausaT2" runat="server" GroupingText="Causas de parada" Width="320px">
                                            <asp:GridView ID="grvCausasT2" runat="server" AutoGenerateColumns="false" Font-Size="11px" OnRowCommand="grvCausasT2_RowCommand" >
                                                <HeaderStyle BackColor="#00b0f0" />
                                                <Columns>
                                                    <asp:TemplateField ControlStyle-Width="12px">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="btnQuitarCausaT2" runat="server" Text='<%# Bind("id") %>' ForeColor="Red" CommandName='<%# Bind("codigoCausaParada") %>' CommandArgument='<%# Bind("id") %>' ></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="codigoCausaParada" HeaderText="Código" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="200px" />
                                                    <asp:TemplateField HeaderText="Cajas afectadas" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtCajasAfectadasT2" runat="server" Font-Size="11px" Width="70px" Text='<%# Bind("cajasAfectadas") %>' Style="text-align:center;" BorderStyle="None" ></asp:TextBox>
                                                            <asp:RegularExpressionValidator ID="valCausaT2" runat="server" ControlToValidate="txtCajasAfectadasT2" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                            <ajax:TextBoxWatermarkExtender ID="txtExtCausaT2" runat="server" TargetControlID="txtCajasAfectadasT2" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                            <asp:LinkButton ID="btnAgregarCausaT2" runat="server" Text="Agregar" Font-Size="11px" ></asp:LinkButton>
                                            <ajax:ModalPopupExtender ID="modExtCausaT2" runat="server" TargetControlID="btnAgregarCausaT2" CancelControlID="lstExtCausasT2" PopupControlID="pnlCausasT2" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                        </asp:Panel>--%>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow runat="server" >
                    <asp:TableCell runat="server" >
                        <asp:Panel ID="pnlT3" runat="server" GroupingText="T3:" BackColor="AliceBlue" >
                            <table>
                                <tr>
                                    <td style="vertical-align:top;">
                                        <table>
                                            <tr>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblProductoT3" runat="server" Text="Producto:" ></asp:Label>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblSupervisorT3" runat="server" Text="Supervisor:" ></asp:Label>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblOperadorT3" runat="server" Text="Operador:" ></asp:Label>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblEmpacadorT3" runat="server" Text="Empacador(es):" ></asp:Label>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblProduccionT3" runat="server" Text="Cajas:" ></asp:Label>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:Label ID="lblPesoPromT3" runat="server" Text="Peso prom:" ></asp:Label>
                                                </td>
                                            </tr>
                                            <tr style="vertical-align:top;">
                                                <td style="vertical-align:top;">
                                                    <asp:DropDownList ID="drpProductoT3" runat="server" Font-Size="11px" Width="90px" ></asp:DropDownList>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:DropDownList ID="drpSupervisorT3" runat="server" Font-Size="11px" Width="125px" ></asp:DropDownList>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:DropDownList ID="drpOperadorT3" runat="server" Font-Size="11px" Width="125px" ></asp:DropDownList>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:DropDownList ID="drpEmpacadoresT3" runat="server" Font-Size="11px" Width="170px" OnSelectedIndexChanged="drpEmpacadoresT3_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                                    <%--<asp:Panel ID="pnllstEmpacadoresT3" runat="server" >
                                                        <asp:ListBox ID="lstEmpacadoresT3" runat="server" Font-Size="11px" Height="50px" Width="170px" Visible="false" OnSelectedIndexChanged="lstEmpacadoresT3_SelectedIndexChanged" AutoPostBack="true" ></asp:ListBox>
                                                    </asp:Panel>--%>
                                                    <asp:GridView ID="grvEmpacadoresT3" runat="server" AutoGenerateColumns="false" Font-Size="10px" BackColor="White" ShowHeader="false" OnRowCreated="grvEmpacadoresT3_RowCreated" >
                                                        <Columns>
                                                            <asp:TemplateField ItemStyle-Width="131px" >
                                                                <ItemTemplate>
                                                                    <asp:LinkButton ID="lnkNombreT3" runat="server" Text='<%# Bind("text") %>' Font-Size="10px" OnClick="lnkNombreT3_Click" ></asp:LinkButton>
                                                                    <asp:Label ID="lblId" runat="server" Text='<%# Bind("id") %>' Font-Size="10px" Visible="false" ></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField>
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtCajasProducidasT3" runat="server" Font-Size="11px" Width="30px" BorderStyle="None" Text='<%# Bind("cajas") %>' OnTextChanged="txtCajasProducidasT3_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                                    <asp:RegularExpressionValidator ID="valCajasProducidas" runat="server" ControlToValidate="txtCajasProducidasT3" ValidationExpression="[0-9]?[0-9](\,[0-9][0-9]?)?" ErrorMessage=""  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                                    <ajax:TextBoxWatermarkExtender ID="txtExtCajasProducidas" runat="server" TargetControlID="txtCajasProducidasT3" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:TextBox ID="txtProduccionT3" runat="server" Width="25px" Font-Size="11px" OnTextChanged="txtProduccionT3_TextChanged" AutoPostBack="true" ReadOnly="true" ></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="valProduccionT3" runat="server" ControlToValidate="txtProduccionT3" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                    <ajax:TextBoxWatermarkExtender ID="txtExtProduccionT3" runat="server" TargetControlID="txtProduccionT3" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                </td>
                                                <td style="vertical-align:top;">
                                                    <asp:TextBox ID="txtPesoPromT3" runat="server" Width="30px" Font-Size="11px" ></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="valPesoPromT3" runat="server" ControlToValidate="txtPesoPromT3" ValidationExpression="[0-9]?[0-9](\,[0-9][0-9]?)?" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                    <ajax:TextBoxWatermarkExtender ID="txtExtPesoPromT3" runat="server" TargetControlID="txtPesoPromT3" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                    <ajax:ModalPopupExtender ID="modTxtPesoPromT3" runat="server" TargetControlID="txtPesoPromT3" PopupControlID="pnlPesoPromT3" CancelControlID="btnAceptarT3" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="vertical-align:top;">
                                        <asp:Panel ID="pnlCausaT3" runat="server" GroupingText="Causas de parada" >
                                            <asp:GridView ID="grvCausasT3" runat="server" AutoGenerateColumns="false" Font-Size="11px" OnRowCommand="grvCausasT3_RowCommand" >
                                                <HeaderStyle BackColor="#00b0f0" />
                                                <Columns>
                                                    <asp:TemplateField ControlStyle-Width="12px">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="btnQuitarCausaT3" runat="server" Text='<%# Bind("id") %>' ForeColor="Red" CommandName='<%# Bind("codigoCausaParada") %>' CommandArgument='<%# Bind("id") %>' ></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="codigoCausaParada" HeaderText="Código" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="185px" />
                                                    <asp:TemplateField HeaderText="Hora de parada" ItemStyle-HorizontalAlign="Center" >
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtHoraDeParadaT3" runat="server" Font-Size="11px" Text='<%# Bind("horaParada") %>' Style="text-align:center;" BorderStyle="None" Width="40px" MaxLength="5" ></asp:TextBox>
                                                            <ajax:MaskedEditExtender ID="mskHoraT3" runat="server" Mask="99:99" MaskType="Time" MessageValidatorTip="true" TargetControlID="txtHoraDeParadaT3" ></ajax:MaskedEditExtender>
                                                            <asp:RegularExpressionValidator ID="valHoraT3" runat="server" ControlToValidate="txtHoraDeParadaT3" ValidationExpression="(([01]?[0-9]|2[0-3]):[0-5][0-9])?" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Tiempo de parada" ItemStyle-HorizontalAlign="Center" >
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtTiempoDeParadaT3" runat="server" Font-Size="11px" Text='<%# Bind("tiempoParada") %>' Style="text-align:center;" BorderStyle="None" Width="40px" MaxLength="3" OnTextChanged="txtTiempoDeParadaT3_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                            <asp:RegularExpressionValidator ID="valTiempoT3" runat="server" ControlToValidate="txtTiempoDeParadaT3" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="cajasAfectadas" HeaderText="Cajas afectadas" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="95px" />
                                                    <asp:TemplateField HeaderText="Observación" ItemStyle-HorizontalAlign="Center" >
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtObservacionT3" runat="server" Font-Size="11px" Text='<%# Bind("observacion") %>' Style="text-align:center;" BorderStyle="None" Width="450px" ></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                            <asp:LinkButton ID="btnAgregarCausaT3" runat="server" Text="Agregar" Font-Size="11px" ></asp:LinkButton>
                                            <ajax:ModalPopupExtender ID="modExtCausasT3" runat="server" TargetControlID="btnAgregarCausaT3" CancelControlID="lstExtCausasT3" PopupControlID="pnlCausasT3" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                        </asp:Panel>
                                        <%--<asp:Panel ID="pnlCausaT3" runat="server" GroupingText="Causas de parada" Width="320px">
                                            <asp:GridView ID="grvCausasT3" runat="server" AutoGenerateColumns="false" Font-Size="11px" OnRowCommand="grvCausasT3_RowCommand" >
                                                <HeaderStyle BackColor="#00b0f0" />
                                                <Columns>
                                                    <asp:TemplateField ControlStyle-Width="12px">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="btnQuitarCausaT3" runat="server" Text='<%# Bind("id") %>' ForeColor="Red" CommandName='<%# Bind("codigoCausaParada") %>' CommandArgument='<%# Bind("id") %>' ></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="codigoCausaParada" HeaderText="Código" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="200px" />
                                                    <asp:TemplateField HeaderText="Cajas afectadas" ItemStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtCajasAfectadasT3" runat="server" Font-Size="11px" Width="70px" Text='<%# Bind("cajasAfectadas") %>' Style="text-align:center;" BorderStyle="None" ></asp:TextBox>
                                                            <asp:RegularExpressionValidator ID="valCausaT3" runat="server" ControlToValidate="txtCajasAfectadasT3" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                            <ajax:TextBoxWatermarkExtender ID="txtExtCausaT3" runat="server" TargetControlID="txtCajasAfectadasT3" WatermarkText=" " WatermarkCssClass="fondoRequerido" ></ajax:TextBoxWatermarkExtender>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                            <asp:LinkButton ID="btnAgregarCausaT3" runat="server" Text="Agregar" Font-Size="11px" ></asp:LinkButton>
                                            <ajax:ModalPopupExtender ID="modExtCausasT3" runat="server" TargetControlID="btnAgregarCausaT3" CancelControlID="lstExtCausasT3" PopupControlID="pnlCausasT3" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
                                        </asp:Panel>--%>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow runat="server" >
                    <asp:TableCell runat="server" HorizontalAlign="Center" >
                        <asp:Button ID="btnGuardar" runat="server" Font-Size="11px" Text="Guardar registro" OnClick="btnGuardar_Click" />
                        <br />
                        <asp:Label ID="lblInfo" runat="server" Font-Size="11px" Text="" ></asp:Label>
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <asp:Panel ID="pnlCausasT1" runat="server" >
                <asp:ListBox ID="lstExtCausasT1" runat="server" Font-Size="11px" Height="300px" OnSelectedIndexChanged="lstExtCausasT1_SelectedIndexChanged" AutoPostBack="true" >
                </asp:ListBox>
            </asp:Panel>
            <asp:Panel ID="pnlCausasT2" runat="server" >
                <asp:ListBox ID="lstExtCausasT2" runat="server" Font-Size="11px" Height="300px" OnSelectedIndexChanged="lstExtCausasT2_SelectedIndexChanged" AutoPostBack="true" >
                </asp:ListBox>
            </asp:Panel>
            <asp:Panel ID="pnlCausasT3" runat="server" >
                <asp:ListBox ID="lstExtCausasT3" runat="server" Font-Size="11px" Height="300px" OnSelectedIndexChanged="lstExtCausasT3_SelectedIndexChanged" AutoPostBack="true" >
                </asp:ListBox>
            </asp:Panel>
            <asp:Panel ID="pnlPesoPromT1" runat="server" HorizontalAlign="Center" BackColor="White" Font-Size="11px" >
                <asp:Label ID="lblPesajeT1" runat="server" Text="Pesaje:" ></asp:Label>
                <table>
                    <tr>
                        <td>
                            <asp:GridView ID="grvPesajesT1" runat="server" AutoGenerateColumns="false" OnRowCreated="grvPesajesT1_RowCreated" >
                                <HeaderStyle BackColor="#00b0f0" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Ronda" ItemStyle-Width="50px" >
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkNumeroPesaje" runat="server" Text='<%# Bind("pesaje") %>' OnClick="lnkNumeroPesajeT1_Click" ></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Peso" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtPesoT1" runat="server" Text='<%# Bind("peso") %>' Width="50px" BorderStyle="None" style="text-align:center;" onKeyPress="txtPesoT1_KeyPress()" OnTextChanged="txtPesoT1_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                        <td>
                            <asp:Label ID="lblPromedioT1" runat="server" Text="Promedio:" ></asp:Label>
                            <br />
                            <asp:Label ID="lblPesoPromedioT1" runat="server" Text="" ></asp:Label>
                            <br />
                            <br />
                            <asp:Button ID="btnAceptarT1" runat="server" Text="Aceptar" Font-Size="11px"  />
                        </td>
                    </tr>
                </table>
                <asp:Label ID="lblInfoPesajeT1" runat="server" Text="" ForeColor="Red" ></asp:Label>
                <br>
                <asp:Button ID="btnCancelarPesoPromT1" runat="server" Text="Cancelar" Font-Size="11px" OnClick="btnCancelarPesoPromT1_Click" />
            </asp:Panel>
            <asp:Panel ID="pnlPesoPromT2" runat="server" HorizontalAlign="Center" BackColor="White" Font-Size="11px" >
                <asp:Label ID="lblPesajeT2" runat="server" Text="Pesaje:" ></asp:Label>
                <table>
                    <tr>
                        <td>
                            <asp:GridView ID="grvPesajesT2" runat="server" AutoGenerateColumns="false" OnRowCreated="grvPesajesT2_RowCreated" >
                                <HeaderStyle BackColor="#00b0f0" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Ronda" ItemStyle-Width="50px" >
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkNumeroPesaje" runat="server" Text='<%# Bind("pesaje") %>' OnClick="lnkNumeroPesajeT2_Click" ></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Peso" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtPesoT2" runat="server" Text='<%# Bind("peso") %>' Width="50px" BorderStyle="None" style="text-align:center;" onKeyPress="txtPesoT2_KeyPress()" OnTextChanged="txtPesoT2_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                        <td>
                            <asp:Label ID="lblPromedioT2" runat="server" Text="Promedio:" ></asp:Label>
                            <br />
                            <asp:Label ID="lblPesoPromedioT2" runat="server" Text="" ></asp:Label>
                            <br />
                            <br />
                            <asp:Button ID="btnAceptarT2" runat="server" Text="Aceptar" Font-Size="11px"  />
                        </td>
                    </tr>
                </table>
                <asp:Label ID="lblInfoPesajeT2" runat="server" Text="" ForeColor="Red" ></asp:Label>
                <br>
                <asp:Button ID="btnCancelarPesoPromT2" runat="server" Text="Cancelar" Font-Size="11px" OnClick="btnCancelarPesoPromT2_Click" />
            </asp:Panel>
            <asp:Panel ID="pnlPesoPromT3" runat="server" HorizontalAlign="Center" BackColor="White" Font-Size="11px" >
                <asp:Label ID="lblPesajeT3" runat="server" Text="Pesaje:" ></asp:Label>
                <table>
                    <tr>
                        <td>
                            <asp:GridView ID="grvPesajesT3" runat="server" AutoGenerateColumns="false" OnRowCreated="grvPesajesT3_RowCreated" >
                                <HeaderStyle BackColor="#00b0f0" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Muestra" ItemStyle-Width="50px" >
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkNumeroPesaje" runat="server" Text='<%# Bind("pesaje") %>' OnClick="lnkNumeroPesajeT3_Click" ></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Peso" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtPesoT3" runat="server" Text='<%# Bind("peso") %>' Width="50px" BorderStyle="None" style="text-align:center;" onKeyPress="txtPesoT3_KeyPress()" OnTextChanged="txtPesoT3_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>
                        <td>
                            <asp:Label ID="lblPromedioT3" runat="server" Text="Promedio:" ></asp:Label>
                            <br />
                            <asp:Label ID="lblPesoPromedioT3" runat="server" Text="" ></asp:Label>
                            <br />
                            <br />
                            <asp:Button ID="btnAceptarT3" runat="server" Text="Aceptar" Font-Size="11px"  />
                        </td>
                    </tr>
                </table>
                <asp:Label ID="lblInfoPesajeT3" runat="server" Text="" ForeColor="Red" ></asp:Label>
                <br>
                <asp:Button ID="btnCancelarPesoPromT3" runat="server" Text="Cancelar" Font-Size="11px" OnClick="btnCancelarPesoPromT3_Click" />
            </asp:Panel>
            <ajax:RoundedCornersExtender ID="rouT1" runat="server" TargetControlID="pnlT1" Radius="10" Corners="All" ></ajax:RoundedCornersExtender>
            <ajax:RoundedCornersExtender ID="rouT2" runat="server" TargetControlID="pnlT2" Radius="10" Corners="All" ></ajax:RoundedCornersExtender>
            <ajax:RoundedCornersExtender ID="rouT3" runat="server" TargetControlID="pnlT3" Radius="10" Corners="All" ></ajax:RoundedCornersExtender>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="txtFecha" EventName="TextChanged" />
            <asp:AsyncPostBackTrigger ControlID="drpMaquina" EventName="SelectedIndexChanged" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>