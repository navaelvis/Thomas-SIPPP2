<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ProduccionDePSEmpacadores.aspx.cs" Inherits="Operaciones_Poliestireno_Registros_ProduccionDePSEmpacadores" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:UpdatePanel ID="updProduccionPorEmpacador" runat="server" >
        <ContentTemplate>
            <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" >
                <asp:TableRow>
                    <asp:TableCell></asp:TableCell>
                    <asp:TableCell>
                        <asp:Label ID="lblTurno" runat="server" Text="Máquina" ></asp:Label>
                        &nbsp;
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>
                        <asp:Label ID="lblFecha" runat="server" Font-Size="11px" Text="Fecha: " ></asp:Label>
                        <asp:TextBox ID="txtFecha" runat="server" Font-Size="12px" ></asp:TextBox>
                        <ajax:MaskedEditExtender ID="mskFecha" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtFecha" ></ajax:MaskedEditExtender>
                        <ajax:CalendarExtender ID="calFecha" runat="server" Animated="true" Format="dd/MM/yyyy" TargetControlID="txtFecha" ></ajax:CalendarExtender>
                    </asp:TableCell>
                    <asp:TableCell>
                        <asp:DropDownList ID="drpMaquina" runat="server" Font-Size="12px" ></asp:DropDownList>
                        &nbsp;&nbsp;
                    </asp:TableCell>
                    <asp:TableCell>
                        <asp:Button ID="btnConsulta" runat="server" Font-Size="11px" Text="Consultar" OnClick="btnConsulta_Click" />
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
            <hr />
            <asp:Table ID="tblPaneles" runat="server" >
                <asp:TableRow>
                    <asp:TableCell>
                        <asp:Panel ID="pnlT1" runat="server" GroupingText="T1:" BackColor="AliceBlue" Font-Size="12px">
                            <asp:GridView ID="grvProduccionT1" runat="server"
                                HeaderStyle-BorderStyle="None"
                                Font-Size="11px"
                                AutoGenerateColumns="false"
                                BorderStyle="None"
                                OnRowDataBound="grvProduccionT1_RowDataBound"
                                >
                                <Columns>
                                    <asp:TemplateField HeaderText="Producto:" HeaderStyle-HorizontalAlign="Left" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtProductoT1" runat="server" ReadOnly="true" BorderStyle="None" Text='<%# Bind("producto") %>' ToolTip='<%# Bind("idProducto") %>' ></asp:TextBox>
                                            <br />
                                            <br />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Supervisor:" HeaderStyle-HorizontalAlign="Left" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:DropDownList ID="drpSupervisorT1" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpSupervisorT1_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                            <asp:Label ID="lblSupervisorT1" runat="server" Visible="false" Text='<%# Bind("idSupervisor") %>' ></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Operador:" HeaderStyle-HorizontalAlign="Left" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:DropDownList ID="drpOperadorT1" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpOperadorT1_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                            <asp:Label ID="lblOperadorT1" runat="server" Visible="false" Text='<%# Bind("idOperador") %>' ></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Empacador(es):" HeaderStyle-HorizontalAlign="Left" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:DropDownList ID="drpEmpacadorT1" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpEmpacadorT1_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                            <asp:GridView ID="grvEmpacadoresPorProductoT1" runat="server"
                                                HeaderStyle-BorderStyle="None" HeaderStyle-HorizontalAlign="Left" ShowHeader="false"
                                                Font-Size="11px"
                                                AutoGenerateColumns="false"
                                                 >
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-BackColor="White">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkEmpacadorT1" runat="server" Text='<%# Bind("nombre") %>' ToolTip='<%# Bind("idTrabajador") %>' OnClick="lnkEmpacadorT1_Click" ></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtCajasPorEmpacadorT1" runat="server" Text='<%# Bind("cajas") %>' Width="50px" style="text-align: center;" ToolTip='<%# Bind("idProduccion") %>' BorderStyle="None" OnTextChanged="txtCajasPorEmpacadorT1_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cajas:" HeaderStyle-HorizontalAlign="Left" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCajasT1" runat="server" ReadOnly="true" BorderStyle="None" Width="50px" style="text-align: center;" Text='<%# Bind("cajas") %>' ToolTip='<%# Bind("idProduccion") %>' ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <asp:Panel ID="pnlCausasT1" runat="server" GroupingText="Causas de parada:" >
                                <asp:GridView ID="grvCausasDeParadaT1" runat="server"
                                    Font-Size="11px"
                                    HeaderStyle-BackColor="#00b0f0" 
                                    AutoGenerateColumns="false"
                                    OnRowDataBound="grvCausasDeParada_RowDataBound"
                                    >
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnQuitarCausaT1" runat="server" Text='<%# Bind("id") %>' ForeColor="Red" CommandName='<%# Bind("codigoCausaParada") %>' CommandArgument='<%# Bind("id") %>' OnClick="btnQuitarCausa_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Código" >
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpCausasDeParadaT1" runat="server" Font-Size="11px" style="border-style: none;" ></asp:DropDownList>
                                                <asp:Label ID="lblCausaParadaT1" runat="server" Text='<%# Bind("idCausaParada") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hora<br />de<br />parada" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtHoraDeParadaT1" runat="server" Font-Size="11px" Text='<%# Bind("horaParada") %>' Style="text-align:center;" BorderStyle="None" Width="40px" MaxLength="5" ></asp:TextBox>
                                                <ajax:MaskedEditExtender ID="mskHoraT1" runat="server" Mask="99:99" MaskType="Time" MessageValidatorTip="true" TargetControlID="txtHoraDeParadaT1" ></ajax:MaskedEditExtender>
                                                <asp:RegularExpressionValidator ID="valHoraT1" runat="server" ControlToValidate="txtHoraDeParadaT1" ValidationExpression="(([01]?[0-9]|2[0-3]):[0-5][0-9])?" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tiempo<br />de<br />parada" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtTiempoDeParadaT1" runat="server" Font-Size="11px" Text='<%# Bind("tiempoParada") %>' Style="text-align:center;" BorderStyle="None" Width="40px" MaxLength="3" OnTextChanged="txtTiempoDeParadaT1_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="valTiempoT1" runat="server" ControlToValidate="txtTiempoDeParadaT1" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cajas<br />afectadas" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:Label ID="txtCajasAfectadasT1" runat="server" Font-Size="11px" Width="70px" Text='<%# Bind("cajasAfectadas") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Observacion" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservacionT1" runat="server" Font-Size="11px" Width="400px" Text='<%# Bind("observacion") %>' OnTextChanged="txtObservacionT1_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <asp:LinkButton ID="btnAgregarCausaT1" runat="server" Text="Agregar" Font-Size="11px" OnClick="btnAgregarCausaT1_Click" ></asp:LinkButton>
                            </asp:Panel>
                        </asp:Panel>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>
                        <asp:Panel ID="pnlT2" runat="server" GroupingText="T2:" BackColor="AliceBlue" Font-Size="12px">
                            <asp:GridView ID="grvProduccionT2" runat="server"
                                HeaderStyle-BorderStyle="None"
                                Font-Size="11px"
                                AutoGenerateColumns="false"
                                BorderStyle="None"
                                OnRowDataBound="grvProduccionT2_RowDataBound"
                                >
                                <Columns>
                                    <asp:TemplateField HeaderText="Producto:" HeaderStyle-HorizontalAlign="Left" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtProductoT2" runat="server" ReadOnly="true" BorderStyle="None" Text='<%# Bind("producto") %>' ToolTip='<%# Bind("idProducto") %>' ></asp:TextBox>
                                            <br />
                                            <br />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Supervisor:" HeaderStyle-HorizontalAlign="Left" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:DropDownList ID="drpSupervisorT2" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpSupervisorT2_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                            <asp:Label ID="lblSupervisorT2" runat="server" Visible="false" Text='<%# Bind("idSupervisor") %>' ></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Operador:" HeaderStyle-HorizontalAlign="Left" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:DropDownList ID="drpOperadorT2" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpOperadorT2_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                            <asp:Label ID="lblOperadorT2" runat="server" Visible="false" Text='<%# Bind("idOperador") %>' ></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Empacador(es):" HeaderStyle-HorizontalAlign="Left" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:DropDownList ID="drpEmpacadorT2" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpEmpacadorT2_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                            <asp:GridView ID="grvEmpacadoresPorProductoT2" runat="server"
                                                HeaderStyle-BorderStyle="None" HeaderStyle-HorizontalAlign="Left" ShowHeader="false"
                                                Font-Size="11px"
                                                AutoGenerateColumns="false"
                                                
                                                 >
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-BackColor="White">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkEmpacadorT2" runat="server" Text='<%# Bind("nombre") %>' ToolTip='<%# Bind("idTrabajador") %>' OnClick="lnkEmpacadorT2_Click" ></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtCajasPorEmpacadorT2" runat="server" Text='<%# Bind("cajas") %>' Width="50px" style="text-align: center;" BorderStyle="None" OnTextChanged="txtCajasPorEmpacadorT2_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cajas:" HeaderStyle-HorizontalAlign="Left" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCajasT2" runat="server" ReadOnly="true" BorderStyle="None" Width="50px" style="text-align: center;" Text='<%# Bind("cajas") %>' ToolTip='<%# Bind("idProduccion") %>' ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <asp:Panel ID="pnlCausasT2" runat="server" GroupingText="Causas de parada:" >
                                <asp:GridView ID="grvCausasDeParadaT2" runat="server"
                                    Font-Size="11px"
                                    HeaderStyle-BackColor="#00b0f0" 
                                    AutoGenerateColumns="false"
                                    OnRowDataBound="grvCausasDeParada_RowDataBound"
                                    >
                                    <Columns>
                                        <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnQuitarCausaT2" runat="server" Text='<%# Bind("id") %>' ForeColor="Red" CommandName='<%# Bind("codigoCausaParada") %>' CommandArgument='<%# Bind("id") %>' OnClick="btnQuitarCausa_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Código" >
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpCausasDeParadaT2" runat="server" Font-Size="11px" style="border-style: none;" ></asp:DropDownList>
                                                <asp:Label ID="lblCausaParadaT2" runat="server" Text='<%# Bind("idCausaParada") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hora<br />de<br />parada" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtHoraDeParadaT2" runat="server" Font-Size="11px" Text='<%# Bind("horaParada") %>' Style="text-align:center;" BorderStyle="None" Width="40px" MaxLength="5" ></asp:TextBox>
                                                <ajax:MaskedEditExtender ID="mskHoraT2" runat="server" Mask="99:99" MaskType="Time" MessageValidatorTip="true" TargetControlID="txtHoraDeParadaT2" ></ajax:MaskedEditExtender>
                                                <asp:RegularExpressionValidator ID="valHoraT2" runat="server" ControlToValidate="txtHoraDeParadaT2" ValidationExpression="(([01]?[0-9]|2[0-3]):[0-5][0-9])?" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tiempo<br />de<br />parada" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtTiempoDeParadaT2" runat="server" Font-Size="11px" Text='<%# Bind("tiempoParada") %>' Style="text-align:center;" BorderStyle="None" Width="40px" MaxLength="3" OnTextChanged="txtTiempoDeParadaT2_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="valTiempoT2" runat="server" ControlToValidate="txtTiempoDeParadaT2" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cajas<br />afectadas" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:Label ID="txtCajasAfectadasT2" runat="server" Font-Size="11px" Width="70px" Text='<%# Bind("cajasAfectadas") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Observacion" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservacionT2" runat="server" Font-Size="11px" Width="400px" Text='<%# Bind("observacion") %>' OnTextChanged="txtObservacionT2_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <asp:LinkButton ID="btnAgregarCausaT2" runat="server" Text="Agregar" Font-Size="11px" OnClick="btnAgregarCausaT2_Click" ></asp:LinkButton>
                            </asp:Panel>
                        </asp:Panel>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell>
                        <asp:Panel ID="pnlT3" runat="server" GroupingText="T3:" BackColor="AliceBlue" Font-Size="12px">
                            <asp:GridView ID="grvProduccionT3" runat="server"
                                HeaderStyle-BorderStyle="None"
                                Font-Size="11px"
                                AutoGenerateColumns="false"
                                BorderStyle="None"
                                OnRowDataBound="grvProduccionT3_RowDataBound"
                                >
                                <Columns>
                                    <asp:TemplateField HeaderText="Producto:" HeaderStyle-HorizontalAlign="Left" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtProductoT3" runat="server" ReadOnly="true" BorderStyle="None" Text='<%# Bind("producto") %>' ToolTip='<%# Bind("idProducto") %>' ></asp:TextBox>
                                            <br />
                                            <br />
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Supervisor:" HeaderStyle-HorizontalAlign="Left" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:DropDownList ID="drpSupervisorT3" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpSupervisorT3_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                            <asp:Label ID="lblSupervisorT3" runat="server" Visible="false" Text='<%# Bind("idSupervisor") %>' ></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Operador:" HeaderStyle-HorizontalAlign="Left" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:DropDownList ID="drpOperadorT3" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpOperadorT3_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                            <asp:Label ID="lblOperadorT3" runat="server" Visible="false" Text='<%# Bind("idOperador") %>' ></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Empacador(es):" HeaderStyle-HorizontalAlign="Left" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:DropDownList ID="drpEmpacadorT3" runat="server" Font-Size="11px" OnSelectedIndexChanged="drpEmpacadorT3_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                                            <asp:GridView ID="grvEmpacadoresPorProductoT3" runat="server"
                                                HeaderStyle-BorderStyle="None" HeaderStyle-HorizontalAlign="Left" ShowHeader="false"
                                                Font-Size="11px"
                                                AutoGenerateColumns="false"
                                                
                                                 >
                                                <Columns>
                                                    <asp:TemplateField ItemStyle-BackColor="White">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkEmpacadorT3" runat="server" Text='<%# Bind("nombre") %>' ToolTip='<%# Bind("idTrabajador") %>' OnClick="lnkEmpacadorT3_Click" ></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField>
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtCajasPorEmpacadorT3" runat="server" Text='<%# Bind("cajas") %>' Width="50px" style="text-align: center;" BorderStyle="None" OnTextChanged="txtCajasPorEmpacadorT3_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Cajas:" HeaderStyle-HorizontalAlign="Left" HeaderStyle-BorderStyle="None" ItemStyle-BorderStyle="None" ItemStyle-VerticalAlign="Top" >
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtCajasT3" runat="server" ReadOnly="true" BorderStyle="None" Width="50px" style="text-align: center;" Text='<%# Bind("cajas") %>' ToolTip='<%# Bind("idProduccion") %>' ></asp:TextBox>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                            <asp:Panel ID="pnlCausasT3" runat="server" GroupingText="Causas de parada:" >
                                <asp:GridView ID="grvCausasDeParadaT3" runat="server"
                                    Font-Size="11px"
                                    HeaderStyle-BackColor="#00b0f0" 
                                    AutoGenerateColumns="false"
                                    OnRowDataBound="grvCausasDeParada_RowDataBound"
                                    >
                                    <Columns>
                                        <asp:TemplateField >
                                            <ItemTemplate>
                                                <asp:LinkButton ID="btnQuitarCausaT3" runat="server" Text='<%# Bind("id") %>' ForeColor="Red" CommandName='<%# Bind("codigoCausaParada") %>' CommandArgument='<%# Bind("id") %>' OnClick="btnQuitarCausa_Click" ></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Código" >
                                            <ItemTemplate>
                                                <asp:DropDownList ID="drpCausasDeParadaT3" runat="server" Font-Size="11px" style="border-style: none;" ></asp:DropDownList>
                                                <asp:Label ID="lblCausaParadaT3" runat="server" Text='<%# Bind("idCausaParada") %>' Visible="false" ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Hora<br />de<br />parada" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtHoraDeParadaT3" runat="server" Font-Size="11px" Text='<%# Bind("horaParada") %>' Style="text-align:center;" BorderStyle="None" Width="40px" MaxLength="5" ></asp:TextBox>
                                                <ajax:MaskedEditExtender ID="mskHoraT3" runat="server" Mask="99:99" MaskType="Time" MessageValidatorTip="true" TargetControlID="txtHoraDeParadaT3" ></ajax:MaskedEditExtender>
                                                <asp:RegularExpressionValidator ID="valHoraT3" runat="server" ControlToValidate="txtHoraDeParadaT3" ValidationExpression="(([01]?[0-9]|2[0-3]):[0-5][0-9])?" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Tiempo<br />de<br />parada" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtTiempoDeParadaT3" runat="server" Font-Size="11px" Text='<%# Bind("tiempoParada") %>' Style="text-align:center;" BorderStyle="None" Width="40px" MaxLength="3" OnTextChanged="txtTiempoDeParadaT3_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="valTiempoT3" runat="server" ControlToValidate="txtTiempoDeParadaT3" ValidationExpression="[0-9]*" ErrorMessage="*"  SetFocusOnError="true" ></asp:RegularExpressionValidator>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Cajas<br />afectadas" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:Label ID="txtCajasAfectadasT3" runat="server" Font-Size="11px" Width="70px" Text='<%# Bind("cajasAfectadas") %>' ></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Observacion" ItemStyle-HorizontalAlign="Center" >
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtObservacionT3" runat="server" Font-Size="11px" Width="400px" Text='<%# Bind("observacion") %>' OnTextChanged="txtObservacionT3_TextChanged" AutoPostBack="true" ></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <asp:LinkButton ID="btnAgregarCausaT3" runat="server" Text="Agregar" Font-Size="11px" OnClick="btnAgregarCausaT3_Click" ></asp:LinkButton>
                            </asp:Panel>
                        </asp:Panel>
                    </asp:TableCell>
                </asp:TableRow>
                <asp:TableRow>
                    <asp:TableCell HorizontalAlign="Center">
                        <asp:Label ID="lblInfo" runat="server" ></asp:Label>
                    </asp:TableCell>
                </asp:TableRow>
            </asp:Table>
        </ContentTemplate>
    </asp:UpdatePanel>
    
</asp:Content>

