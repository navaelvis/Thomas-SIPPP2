<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Productos.aspx.cs" Inherits="Operaciones_Productos_Productos" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
        function txtPeso_KeyPress() {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_txtPeso");
            for (var i = 0; i < ctrl.value.length; i++) {
                if (ctrl.value.charCodeAt(i) == 46) {
                    ctrl.value = ctrl.value.replace('.', ',');
                }
            }
        }

        function txtKgCaja_KeyPress() {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_txtKgCaja");
            for (var i = 0; i < ctrl.value.length; i++) {
                if (ctrl.value.charCodeAt(i) == 46) {
                    ctrl.value = ctrl.value.replace('.', ',');
                }
            }
        }

        function txtKgCajaBolsa_KeyPress() {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_txtKgCajaBolsa");
            for (var i = 0; i < ctrl.value.length; i++) {
                if (ctrl.value.charCodeAt(i) == 46) {
                    ctrl.value = ctrl.value.replace('.', ',');
                }
            }
        }
        
        function txtGrEstuche_KeyPress() {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_txtGrEstuche");
            for (var i = 0; i < ctrl.value.length; i++) {
                if (ctrl.value.charCodeAt(i) == 46) {
                    ctrl.value = ctrl.value.replace('.', ',');
                }
            }
        }

        function txtPesoEspec_KeyPress() {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_txtPesoEspec");
            for (var i = 0; i < ctrl.value.length; i++) {
                if (ctrl.value.charCodeAt(i) == 46) {
                    ctrl.value = ctrl.value.replace('.', ',');
                }
            }
        }

        function txtKgCajaEspec_KeyPress() {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_txtKgCajaEspec");
            for (var i = 0; i < ctrl.value.length; i++) {
                if (ctrl.value.charCodeAt(i) == 46) {
                    ctrl.value = ctrl.value.replace('.', ',');
                }
            }
        }

        function txtKgCajaBolsaEspec_KeyPress() {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_txtKgCajaBolsaEspec");
            for (var i = 0; i < ctrl.value.length; i++) {
                if (ctrl.value.charCodeAt(i) == 46) {
                    ctrl.value = ctrl.value.replace('.', ',');
                }
            }
        }

        function txtGrEstucheEspec_KeyPress() {
            var ctrl = document.getElementById("ctl00_ContentPlaceHolder1_txtGrEstucheEspec");
            for (var i = 0; i < ctrl.value.length; i++) {
                if (ctrl.value.charCodeAt(i) == 46) {
                    ctrl.value = ctrl.value.replace('.', ',');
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
    <asp:Table ID="tblProductos" runat="server" BackColor="AliceBlue" >
        <asp:TableRow runat="server" >
            <asp:TableCell runat="server" VerticalAlign="Top"  >
                <asp:UpdatePanel ID="updLstProductos" runat="server" >
                    <ContentTemplate>
                        <asp:Label ID="lblProductos" runat="server" Text="Productos:" Font-Size="11px" ></asp:Label>
                        <asp:GridView ID="grvProductos" runat="server" ShowHeader="false" Font-Size="11px" BackColor="LightGray"
                            AutoGenerateColumns="false" AlternatingRowStyle-BackColor="White" >
                            <Columns>
                                <asp:TemplateField >
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnId" runat="server" Text='<%# Bind("id") %>' OnClick="btnId_Click" ></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="codigoProducto" />
                                <asp:BoundField DataField="descripcion" />
                            </Columns>
                            <SelectedRowStyle BackColor="Green" ForeColor="White" BorderWidth="1px" />
                        </asp:GridView>
                    </ContentTemplate>
                </asp:UpdatePanel>
            </asp:TableCell>
            <asp:TableCell runat="server" >
                &nbsp;&nbsp;&nbsp;
            </asp:TableCell>
            <asp:TableCell runat="server" VerticalAlign="Top" >
                <asp:UpdatePanel ID="updEdiProducto" runat="server" >
                    <ContentTemplate>
                        <asp:Table ID="tblEdiProducto" runat="server" Font-Size="11px" >
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblId" runat="server" Text="" Visible="false" ></asp:Label>
                                    <asp:Label ID="lblCodigo" runat="server" Text="Código de producto: " ></asp:Label>
                                    <asp:TextBox ID="txtCodigo" runat="server" Font-Size="11px" ></asp:TextBox>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblDescripcion" runat="server" Text="Descripción: " ></asp:Label>
                                    <asp:TextBox ID="txtDescripcion" runat="server" Font-Size="11px" ></asp:TextBox>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow runat="server" >
                                <asp:TableCell runat="server" >
                                    <asp:Label ID="lblCodigoSAP" runat="server" Text="Código en SAP: " ></asp:Label>
                                    <asp:TextBox ID="txtCodigoSAP" runat="server" Font-Size="11px" ></asp:TextBox>
                                    <asp:Label ID="lblCodigoVentor" runat="server" Text="Código en ventor: " Visible="false" ></asp:Label>
                                    <asp:TextBox ID="txtCodigoVentor" runat="server" Font-Size="11px" Visible="false" ></asp:TextBox>
                                    &nbsp;&nbsp;&nbsp;&nbsp;
                                    <asp:Label ID="lblCategoria" runat="server" Text="Categoría: " ></asp:Label>
                                    <asp:DropDownList ID="drpCategoria" runat="server" Font-Size="11px" ></asp:DropDownList>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <asp:Label ID="lblBlank" runat="server" Width="350px" ></asp:Label>
                                    Grupo:
                                    <asp:DropDownList ID="drpGrupoMateriaPrima" runat="server" ></asp:DropDownList>
                                </asp:TableCell>
                            </asp:TableRow>
                            <asp:TableRow>
                                <asp:TableCell>
                                    <asp:Panel ID="pnlEspecificacion" runat="server" GroupingText="Especificaciones:" >
                                        <asp:GridView ID="grvEspecificaciones" runat="server"
                                            AutoGenerateColumns="false" HeaderStyle-BackColor="#00b0f0" Font-Size="12px"  >
                                            <Columns>
                                                <asp:BoundField DataField="fechaVigencia" HeaderText="Fecha" DataFormatString="{0:d}" />
                                                <asp:BoundField DataField="pesoRef" HeaderText="Peso" ItemStyle-HorizontalAlign="Center" Visible="false" />
                                                <asp:BoundField DataField="kgCaja" HeaderText="Peso caja (kg)" ItemStyle-HorizontalAlign="Center" HeaderStyle-Wrap="true" HeaderStyle-Width="80px" />
                                                <asp:BoundField DataField="grEstuche" HeaderText="Peso estuche (g)" ItemStyle-HorizontalAlign="Center" HeaderStyle-Wrap="true" HeaderStyle-Width="80px" />
                                                <asp:BoundField DataField="kgCajaBolsa" HeaderText="Peso caja + bolsa (kg)" ItemStyle-HorizontalAlign="Center" HeaderStyle-Wrap="true" HeaderStyle-Width="80px" />
                                                <asp:BoundField DataField="productoEstuche" HeaderText="Producto / estuche" ItemStyle-HorizontalAlign="Center" HeaderStyle-Wrap="true" HeaderStyle-Width="80px" />
                                                <asp:BoundField DataField="estucheCaja" HeaderText="Estuche / caja" ItemStyle-HorizontalAlign="Center" HeaderStyle-Wrap="true" HeaderStyle-Width="80px" />
                                                <asp:BoundField DataField="diferenciaPorcentual" HeaderText="Diferencia porcentual" ItemStyle-HorizontalAlign="Center" HeaderStyle-Wrap="true" HeaderStyle-Width="80px" />
                                                <asp:BoundField DataField="aprovechamientoDeBobina" HeaderText="Aprovechamiento de bobina" ItemStyle-HorizontalAlign="Center" HeaderStyle-Wrap="true" HeaderStyle-Width="80px" />
                                            </Columns>
                                        </asp:GridView>
                                        <asp:LinkButton ID="btnAgregarEspecificacion" runat="server" Text="Agregar" ></asp:LinkButton>
                                    </asp:Panel>
                                    <ajax:DragPanelExtender ID="drgAgregarEspecificacion" runat="server" TargetControlID="pnlAgregarEspecificacion" DragHandleID="tblAgregarEspecificacion" ></ajax:DragPanelExtender>
                                    <asp:Panel ID="pnlAgregarEspecificacion" runat="server" Font-Size="12px" BackColor="White" >
                                        <asp:Table ID="tblAgregarEspecificacion" runat="server" >
                                            <asp:TableRow>
                                                <asp:TableCell>
                                                    Fecha de vigencia: 
                                                </asp:TableCell><asp:TableCell>
                                                    <asp:TextBox ID="txtFechaDeVigencia" runat="server" Font-Size="11px" BackColor="Transparent" style="text-align:center;" ></asp:TextBox>
                                                    <ajax:MaskedEditExtender ID="mskFechaDeVigencia" runat="server" Mask="99/99/9999" MaskType="Date" TargetControlID="txtFechaDeVigencia" ></ajax:MaskedEditExtender>
                                                    <ajax:CalendarExtender ID="calFechaDeVigencia" runat="server" PopupPosition="BottomLeft" TargetControlID="txtFechaDeVigencia" Format="dd/MM/yyyy" ></ajax:CalendarExtender>
                                                </asp:TableCell>
                                            </asp:TableRow>
                                            <asp:TableRow>
                                                <asp:TableCell>
                                                    Peso: 
                                                </asp:TableCell><asp:TableCell>
                                                    <asp:TextBox ID="txtPesoEspec" runat="server" Font-Size="11px" ></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtPesoEspec" ValidationExpression="[0-9]?[0-9](\,[0-9][0-9]?)?" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                </asp:TableCell>
                                            </asp:TableRow>
                                            <asp:TableRow>
                                                <asp:TableCell>
                                                    Peso caja (kg):
                                                </asp:TableCell><asp:TableCell>
                                                    <asp:TextBox ID="txtKgCajaEspec" runat="server" Font-Size="11px" ></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="valKgCajaEspec" runat="server" ControlToValidate="txtKgCajaEspec" ValidationExpression="[0-9]?[0-9](\,[0-9][0-9]?)?" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                </asp:TableCell><asp:TableCell>
                                                    Peso caja + bolsa (kg): 
                                                </asp:TableCell><asp:TableCell>
                                                    <asp:TextBox ID="txtKgCajaBolsaEspec" runat="server" Font-Size="11px" ></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="valKgCajaBolsaEspec" runat="server" ControlToValidate="txtKgCajaBolsaEspec" ValidationExpression="[0-9]?[0-9](\,[0-9][0-9]?[0-9]?)?" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                </asp:TableCell>
                                            </asp:TableRow>
                                            <asp:TableRow>
                                                <asp:TableCell>
                                                    Peso estuche (g): 
                                                </asp:TableCell><asp:TableCell>
                                                    <asp:TextBox ID="txtGrEstucheEspec" runat="server" Font-Size="11px" ></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="valGrEstucheEspec" runat="server" ControlToValidate="txtGrEstucheEspec" ValidationExpression="[0-9]?[0-9]?[0-9]?[0-9](\,[0-9][0-9]?)?" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                </asp:TableCell>
                                            </asp:TableRow>
                                            <asp:TableRow>
                                                <asp:TableCell>
                                                    Producto / estuche: 
                                                </asp:TableCell><asp:TableCell>
                                                    <asp:TextBox ID="txtProductoEstucheEspec" runat="server" Font-Size="11px" ></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="valProductoEstucheEspec" runat="server" ControlToValidate="txtProductoEstucheEspec" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                </asp:TableCell><asp:TableCell>
                                                    Estuche / caja: 
                                                </asp:TableCell><asp:TableCell>
                                                    <asp:TextBox ID="txtEstucheCajaEspec" runat="server" Font-Size="11px" ></asp:TextBox>
                                                    <asp:RegularExpressionValidator ID="valEstucheCajaEspec" runat="server" ControlToValidate="txtEstucheCajaEspec" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                                </asp:TableCell>
                                            </asp:TableRow>
                                            <asp:TableRow>
                                                <asp:TableCell>
                                                    Diferencia porcentual:
                                                </asp:TableCell><asp:TableCell>
                                                    <asp:TextBox ID="txtDiferenciaPorcentual" runat="server" Font-Size="11px" ></asp:TextBox>
                                                </asp:TableCell>
                                                <asp:TableCell RowSpan="2">
                                                    Aprovechamiento<br />de<br />bobina:
                                                </asp:TableCell><asp:TableCell>
                                                    <asp:TextBox ID="txtAprovechamientoDeLaBobina" runat="server" Font-Size="11px" ></asp:TextBox>
                                                </asp:TableCell>
                                            </asp:TableRow>
                                            <asp:TableRow>
                                                <asp:TableCell HorizontalAlign="Center">
                                                    <asp:Button ID="btnAceptarEspecificacion" runat="server" Text="Aceptar" Font-Size="12px" OnClick="btnAceptarEspecificacion_Click" />
                                                    <asp:Button ID="btnCancelarEspecificacion" runat="server" Text="Cancelar" Font-Size="12px" />
                                                </asp:TableCell>
                                            </asp:TableRow>
                                        </asp:Table>
                                    </asp:Panel>
                                    <ajax:ModalPopupExtender ID="modAgregarEspecificacion" runat="server" 
                                        TargetControlID="btnAgregarEspecificacion"
                                        CancelControlID="btnCancelarEspecificacion"
                                        PopupControlID="pnlAgregarEspecificacion"
                                        BackgroundCssClass="modalEmpacadores" ></ajax:ModalPopupExtender>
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
                </asp:UpdatePanel>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
</asp:Content>