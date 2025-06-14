<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="RegistrarMuestras.aspx.cs" Inherits="SGC_AtributosDeCalidad_RegistrarMuestras" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
        function drp_Changed(sender) {
            if (sender.selectedIndex > 0)
                sender.style.backgroundColor = "#ffffff";
            else 
                sender.style.backgroundColor = "orange";
        }

        function txtPeso_OnBlur(sender) {
            var ctrl = document.getElementById(sender.id);
            if (ctrl != null) {
                CambiarPuntoPorComa(ctrl);
                return;
            }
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
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updRegistroMuestras" runat="server" >
        <ContentTemplate>
            <div >
                <table style="margin: auto; background-color: aliceblue;" >
                    <tr>
                        <td>
                            <asp:Panel ID="pnlParametros" runat="server" GroupingText="Parámetros de busqueda:" Font-Size="12px" >
                                <table style="font-size: 12px; border-spacing: 0px; padding: 0px;" >
                                <tr>
                                    <td>
                                        <asp:Label ID="lblFecha" runat="server" Text="Fecha:" ></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblPlanta" runat="server" Text="Planta:" ></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblProducto" runat="server" Text="Producto:" ></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblTurno" runat="server" Text="Turno:" ></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblVasosSegunEstuche" runat="server" Text="Vasos segun estuche" ></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 100px;">
                                        <asp:TextBox ID="txtFecha" runat="server" Font-Size="11px" Width="70px" ></asp:TextBox>
                                        <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                                        <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                                    </td>
                                    <td style="width: 120px;">
                                        <asp:DropDownList ID="drpPlanta" runat="server" Font-Size="12px" onchange="drp_Changed(this)" OnSelectedIndexChanged="drpPlanta_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                    </td>
                                    <td style="width: 180px;">
                                        <asp:DropDownList ID="drpProducto" runat="server" Font-Size="12px" onchange="drp_Changed(this)" OnSelectedIndexChanged="drpProducto_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                    </td>
                                    <td style="width: 180px;">
                                        <asp:DropDownList ID="drpTurno" runat="server" Font-Size="12px" onchange="drp_Changed(this)" ></asp:DropDownList>
                                    </td>
                                    <td style="width: 180px;">
                                        <asp:Label ID="lblVasosEnEstucheValor" runat="server" Font-Size="20px" Font-Bold="true" ForeColor="Green" ></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4">
                                        <br />
                                        <asp:Button ID="btnBuscarMuestras" runat="server" Text="Buscar muestras" Font-Size="11px" OnClick="btnBuscarMuestras_Click" />
                                        &nbsp;
                                        <asp:Label ID="lblInfo" runat="server" Font-Size="11px" ForeColor="Red" ></asp:Label>
                                    </td>
                                </tr>
                            </table>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Panel ID="pblMuestras" runat="server" GroupingText="Muestras:" Font-Size="12px" >
                                <asp:GridView ID="grvMuestras" runat="server" AutoGenerateColumns="false" Font-Size="11px"
                                    AlternatingRowStyle-BackColor="LightGray" HeaderStyle-BackColor="#8db4e3" 
                                    >
                                    <Columns>
                                        <asp:TemplateField HeaderText="#" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnNumeroDeMuestra" runat="server" Text='<%# Bind("NumeroDeMuestra") %>' ToolTip='<%# Bind("id") %>' Font-Size="11px" OnClick="btnNumeroDeMuestra_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Vasos<br />en<br />estuche" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtVasosEnEstuche" runat="server" Text='<%# Bind("VasosEnEstuche") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" Font-Size="11px" Width="50px" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="regValTxtVasosEnEstuche" runat="server" ControlToValidate="txtVasosEnEstuche" Text="*" ValidationExpression="\d+" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Peso 1" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtPeso1" runat="server" Text='<%# Bind("Peso1") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" Font-Size="11px" Width="35px" onblur="txtPeso_OnBlur(this)" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="regValTxtPeso1" runat="server" ControlToValidate="txtPeso1" Text="*" ValidationExpression="\d+((\.)*(\,)*\d+)*" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Peso 2" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtPeso2" runat="server" Text='<%# Bind("Peso2") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;"  Font-Size="11px" Width="35px" onblur="txtPeso_OnBlur(this)" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="regValTxtPeso2" runat="server" ControlToValidate="txtPeso2" Text="*" ValidationExpression="\d+((\.)*(\,)*\d+)*" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Peso 3" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtPeso3" runat="server" Text='<%# Bind("Peso3") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;"  Font-Size="11px" Width="35px" onblur="txtPeso_OnBlur(this)" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="regValTxtPeso3" runat="server" ControlToValidate="txtPeso3" Text="*" ValidationExpression="\d+((\.)*(\,)*\d+)*" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Peso 4" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtPeso4" runat="server" Text='<%# Bind("Peso4") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;"  Font-Size="11px" Width="35px" onblur="txtPeso_OnBlur(this)" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="regValTxtPeso4" runat="server" ControlToValidate="txtPeso4" Text="*" ValidationExpression="\d+((\.)*(\,)*\d+)*" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Peso estuche" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtPesoEstuche" runat="server" Text='<%# Bind("PesoEstuche") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;"  Font-Size="11px" Width="35px" onblur="txtPeso_OnBlur(this)" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="regValTxtPesoEstuche" runat="server" ControlToValidate="txtPesoEstuche" Text="*" ValidationExpression="\d+((\.)*(\,)*\d+)*" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Filtracion" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtFiltracion" runat="server" Text='<%# Bind("Filtracion") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" Font-Size="11px" Width="50px" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="regValTxtFiltracion" runat="server" ControlToValidate="txtFiltracion" Text="*" ValidationExpression="\d+" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Deformación<br />de fondo o<br />borde" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtDeformacionDeFondoBorde" runat="server" Text='<%# Bind("DeformacionDeFondoBorde") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" Font-Size="11px" Width="50px" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="regValTxtDeformacionDeFondoBorde" runat="server" ControlToValidate="txtDeformacionDeFondoBorde" Text="*" ValidationExpression="\d+" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Bloqueo" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtBloqueo" runat="server" Text='<%# Bind("Bloqueo") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" Font-Size="11px" Width="50px" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="regValTxtBloqueo" runat="server" ControlToValidate="txtBloqueo" Text="*" ValidationExpression="\d+" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Contaminacion <br />apreciable" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtContaminacionApreciable" runat="server" Text='<%# Bind("ContaminacionApreciable") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" Font-Size="11px" Width="50px" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="regValTxtContaminacionApreciable" runat="server" ControlToValidate="txtContaminacionApreciable" Text="*" ValidationExpression="\d+" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Espesor de<br />pared y fondo" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtEspesorDeParedFondo" runat="server" Text='<%# Bind("EspesorDeParedFondo") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" Font-Size="11px" Width="50px" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="regValTxtEspesorDeParedFondo" runat="server" ControlToValidate="txtEspesorDeParedFondo" Text="*" ValidationExpression="\d+" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Manchas de<br />material quemado" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtManchasDeMaterialQuemado" runat="server" Text='<%# Bind("ManchasDeMaterialQuemado") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" Font-Size="11px" Width="50px" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="regValTxtManchasDeMaterialQuemado" runat="server" ControlToValidate="txtManchasDeMaterialQuemado" Text="*" ValidationExpression="\d+" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Defectos<br />superficiales" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtDefectosSuperficiales" runat="server" Text='<%# Bind("DefectosSuperficiales") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" Font-Size="11px" Width="50px" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="regValTxtDefectosSuperficiales" runat="server" ControlToValidate="txtDefectosSuperficiales" Text="*" ValidationExpression="\d+" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Vetas de<br />color" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtVetasDeColor" runat="server" Text='<%# Bind("VetasDeColor") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" Font-Size="11px" Width="50px" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="regValTxtVetasDeColor" runat="server" ControlToValidate="txtVetasDeColor" Text="*" ValidationExpression="\d+" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Puntos<br />negros" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Top" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtPuntosNegros" runat="server" Text='<%# Bind("PuntosNegros") %>' BorderStyle="None" BackColor="Transparent" style="text-align: center;" Font-Size="11px" Width="50px" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="regValTxtPuntosNegros" runat="server" ControlToValidate="txtPuntosNegros" Text="*" ValidationExpression="\d+" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <br />
                                <asp:Button ID="btnGuardar" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardar_Click" />
                            </asp:Panel>
                            <br />
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>

