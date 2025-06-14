<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ProgramaAnualProduccionPP2.aspx.cs" Inherits="Operaciones_Polipropileno2_Programas_de_produccion_ProgramaAnualProduccionPP2" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" >
        function txtDiasHabiles_Change(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }

            CalcularTotal();
        }

        function txtCajasTurno_Change(sender) {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_" + sender);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
            }

            CalcularTotal();
        }

        function CambiarPuntoPorComa(pObjeto) {
            for (var i = 0; i < pObjeto.value.length; i++) {
                if (pObjeto.value.charCodeAt(i) == 46) {
                    pObjeto.value = pObjeto.value.replace('.', ',');
                }
            }
        }

        function CalcularTotal() {
            var txtDiasHabiles = document.getElementById("ctl00_ContentPlaceHolder1_txtDiasHabiles");
            var txtT1 = document.getElementById("ctl00_ContentPlaceHolder1_txtT1");
            var txtT2 = document.getElementById("ctl00_ContentPlaceHolder1_txtT2");
            var txtT3 = document.getElementById("ctl00_ContentPlaceHolder1_txtT3");

            var txtTotalMes = document.getElementById("ctl00_ContentPlaceHolder1_txtTotalMes");
            txtTotalMes.value = (txtDiasHabiles.value * txtT1.value) + (txtDiasHabiles.value * txtT2.value) + (txtDiasHabiles.value * txtT3.value);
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
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="70" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
            <asp:TableCell><asp:Button ID="btnConsultar" runat="server" Text="Consultar" Font-Size="12px" OnClick="btnConsultar_Click" /></asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <hr />
    <asp:UpdatePanel ID="updPrograma" runat="server" >
        <ContentTemplate>
            <%--<div style="margin: auto; overflow:scroll; width:1020px; font-size:13px;">--%>
            <div style="margin: auto; width:1020px; font-size:13px;">
                <table style="border-spacing: 0px;">
                    <tr >
                        <td style="vertical-align:top; padding:0px; text-align: center;">
                            <asp:Label ID="lblAnoActual" runat="server" Font-Names="Calibri" Font-Size="15px" Text='<%# txtAno.Text %>' ></asp:Label><br />
                            <table style="border-spacing: 0px;">
                                <tr >
                                    <td id="tcPrograma" runat="server" style="vertical-align:top; padding:0px; text-align: center;">

                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <br />
                                        <asp:Button ID="btnGuardarPrograma" runat="server" Text="Guardar programa" OnClick="btnGuardarPrograma_Click" Enabled="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblInfo" runat="server" />
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </div>
            <ajax:ModalPopupExtender ID="modCalculoDeCajasAlMes" runat="server" PopupControlID="pnlCalculoDeCajasAlMes" TargetControlID="btn" CancelControlID="btn" BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
            <asp:Panel ID="pnlCalculoDeCajasAlMes" runat="server" BackColor="White" BorderStyle="Outset" BorderColor="LightGray" >
                <asp:Table ID="tblCalculoDeCajasAlMes" runat="server" Font-Size="13px" CellSpacing="0" CellPadding="0"
                     >
                    <asp:TableHeaderRow BackColor="#00b0f0" >
                        <asp:TableCell ColumnSpan="2" HorizontalAlign="Center" >
                            <asp:Label ID="lblProducto" runat="server" Font-Size="13px" Text="PRODUCTO" ></asp:Label>
                            &nbsp;&nbsp;
                            <asp:Label ID="lblMesACalcular" runat="server" Font-Size="13px" Text="MES" ></asp:Label>
                        </asp:TableCell>
                    </asp:TableHeaderRow>
                    <asp:TableRow>
                        <asp:TableCell>
                            <br />
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell>
                            <asp:Label ID="lblDiasHabiles" runat="server" Text="Días hábiles:" ></asp:Label>
                        </asp:TableCell>
                        <asp:TableCell>
                            <asp:TextBox ID="txtDiasHabiles" runat="server" Text="" style="text-align: center;" Width="50px" onchange="txtDiasHabiles_Change()" ></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell><br /></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell>
                            <asp:Label ID="lblTurnos" runat="server" Text="Turnos:" ></asp:Label>
                        </asp:TableCell>
                        <asp:TableCell>
                            <table>
                                <tr>
                                    <td>
                                        <asp:TextBox ID="txtT1" runat="server" style="text-align: center;" Width="50px" onchange="txtCajasTurno_Change()" ></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtT2" runat="server" style="text-align: center;" Width="50px" onchange="txtCajasTurno_Change()" ></asp:TextBox>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtT3" runat="server" style="text-align: center;" Width="50px" onchange="txtCajasTurno_Change()" ></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell><br /></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell>
                            <asp:Label ID="lblTotal" runat="server" Text="Total del mes:" ></asp:Label>
                        </asp:TableCell>
                        <asp:TableCell HorizontalAlign="Center" >
                            <asp:TextBox ID="txtTotalMes" runat="server" BorderStyle="None" style="text-align: center;" ></asp:TextBox>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell>
                            <asp:Button ID="btn" runat="server" BackColor="White" BorderStyle="None" Enabled="false" />
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ColumnSpan="2" HorizontalAlign="Center" >
                            <asp:Button ID="btnAceptar" runat="server" Text="Aceptar" OnClick="btnAceptar_Click" />
                            &nbsp;&nbsp;
                            <asp:Button ID="btnCancelar" runat="server" Text="Cancelar" OnClick="btnCancelar_Click" />
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell>
                            <br />
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
            </asp:Panel>
        </ContentTemplate>
        <Triggers>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

