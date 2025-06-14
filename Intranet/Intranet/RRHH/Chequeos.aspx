<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Chequeos.aspx.cs" Inherits="RRHH_Chequeos" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style type="text/css">
        .ModalPopupBG {
            background-color: #666699;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }

        .NoBorder {
            border: none;
        }
    </style>
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Panel ID="pnlThrobber" runat="server" HorizontalAlign="Center" >
        <asp:Label runat="server" ID="myThrobber" style="display:none;" >
            <img alt="" src="../Images/progress_bar.gif" />  
        </asp:Label>
    </asp:Panel>
    <asp:Panel ID="pnlCarga" runat="server" GroupingText="Carga de archivo:" >
        <asp:UpdatePanel ID="pnlHasta" runat="server" >
            <ContentTemplate>
                <asp:Table ID="tblCarga" runat="server" >
                    <asp:TableRow runat="server" >
                        <asp:TableCell runat="server" >
                            <asp:Label ID="Label1" runat="server" Font-Size="12px" Text="Indique la semana a cargar:"></asp:Label>
                            <br />
                            <asp:Label ID="lblDesde" runat="server" Font-Size="12px" Text="Desde:"></asp:Label>
                            <asp:TextBox ID="txtDesde" runat="server" Font-Size="12px" Width="70px" OnTextChanged="txtDesde_TextChanged" AutoPostBack="true" ></asp:TextBox>
                            <ajax:MaskedEditExtender ID="mskDesde" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtDesde" ></ajax:MaskedEditExtender>
                            <ajax:CalendarExtender ID="calDesde" runat="server" TargetControlID="txtDesde" Format="dd/MM/yyyy" ></ajax:CalendarExtender>
                            &nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Label ID="lblHasta" runat="server" Font-Size="12px" Text="Hasta:"></asp:Label>
                            <asp:TextBox ID="txtHasta" runat="server" Font-Size="12px" Width="70px" OnTextChanged="txtHasta_TextChanged" AutoPostBack="true" ></asp:TextBox>
                            &nbsp;&nbsp;
                            <asp:RequiredFieldValidator ID="reqDesde" runat="server" ControlToValidate="txtDesde" Text="Se requiere el campo &quot;Desde&quot;" Font-Size="12px" ></asp:RequiredFieldValidator>
                            <ajax:MaskedEditExtender ID="mskHasta" runat="server" Mask="99/99/9999" MaskType="Date" MessageValidatorTip="true" TargetControlID="txtHasta" ></ajax:MaskedEditExtender>
                            <ajax:CalendarExtender ID="calHasta" runat="server" TargetControlID="txtHasta" Format="dd/MM/yyyy" ></ajax:CalendarExtender>
                        </asp:TableCell>
                        <asp:TableCell runat="server" RowSpan="2" >
                            <asp:Panel ID="pnlInstrucciones" runat="server" GroupingText="Instrucciones" Font-Size="11px" ForeColor="Red" >    
                                <asp:ListBox ID="lstInstrucciones" runat="server" CssClass="NoBorder" ForeColor="Red" >
                                    <asp:ListItem Text="1.- Seleccionar las fechas." ></asp:ListItem>
                                    <asp:ListItem Text="2.- Cargar el archivo de chequeos." ></asp:ListItem>
                                    <asp:ListItem Text="3.- Guardar el resultado." ></asp:ListItem>
                                    <asp:ListItem Text="4.- Verificar los conceptos para los trabajdores resaltados." ></asp:ListItem>
                                    <asp:ListItem Text="5.- Generar .txt para GALAC." ></asp:ListItem>
                                </asp:ListBox>
                            </asp:Panel>
                        </asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow runat="server" >
                        <asp:TableCell runat="server" >
                            <asp:Label ID="lblChequeos" runat="server" Font-Size="12px" Text="Cargar chequeos:" ></asp:Label><br />
                            <ajax:AsyncFileUpload ID="fupChequeos" runat="server" Font-Size="12px" ThrobberID="myThrobber" OnUploadedComplete="fupChequeos_UploadedComplete" />
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
        </ContentTemplate>
            <Triggers>
                <%--<asp:AsyncPostBackTrigger ControlID="txtDesde" EventName="TextChanged" />
                <asp:PostBackTrigger ControlID="txtDesde" />--%>
            </Triggers>
        </asp:UpdatePanel>
        <asp:Button ID="btnCargar" runat="server" Text="Cargar" Font-Size="12px" OnClick="btnCargar_Click" />
    </asp:Panel>
    <asp:Panel ID="pnlChequeos" runat="server" GroupingText="Chequeos" Height="420px" >
        <asp:UpdatePanel ID="updChequeos" runat="server" >
            <ContentTemplate>
                <asp:Table ID="tblChequeos" runat="server" >
                    <asp:TableRow runat="server" >
                        <asp:TableCell runat="server" >
                            <asp:Label ID="lblDepartamento" runat="server" Font-Size="12px" Text="Departamentos" ></asp:Label>
                            <asp:DropDownList ID="drpDepartamentos" runat="server" Font-Size="12px" OnSelectedIndexChanged="drpDepartamentos_SelectedIndexChanged" AutoPostBack="true" >
                                <asp:ListItem Text="Todos" Value="Todos" ></asp:ListItem>
                            </asp:DropDownList>
                            &nbsp;&nbsp;&nbsp;&nbsp;
                        </asp:TableCell>
                        <asp:TableCell runat="server" >
                            <asp:UpdatePanel ID="updGuardar" runat="server" >
                                <ContentTemplate>
                                    <asp:Button ID="btnGuardarChequeos" runat="server" Text="Guardar" Font-Size="11px" OnClick="btnGuardarChequeos_Click" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
                <br />
                <asp:Table ID="tblChequeosHeader" runat="server" Font-Size="11px" Font-Bold="true" CellSpacing="0" >
                    <asp:TableRow ID="TableRow1" runat="server" BackColor="#8db4e3" Height="20px" >
                        <asp:TableCell ID="TableCell13" runat="server" Text="Cédula" Width="55px" HorizontalAlign="Center" BorderColor="LightGray" BorderWidth="1px"></asp:TableCell>
                        <asp:TableCell ID="TableCell1" runat="server" Text="Trabajador" Width="150px" HorizontalAlign="Center" BorderColor="LightGray" BorderWidth="1px"></asp:TableCell>
                        <asp:TableCell ID="TableCell2" runat="server" Text="mié" Width="40px" BorderColor="LightGray" BorderWidth="1px" ></asp:TableCell>
                        <asp:TableCell ID="TableCell3" runat="server" Text="jue" Width="40px" BorderColor="LightGray" BorderWidth="1px" ></asp:TableCell>
                        <asp:TableCell ID="TableCell4" runat="server" Text="vie" Width="40px" BorderColor="LightGray" BorderWidth="1px" ></asp:TableCell>
                        <asp:TableCell ID="TableCell5" runat="server" Text="sáb" Width="40px" BorderColor="LightGray" BorderWidth="1px" ></asp:TableCell>
                        <asp:TableCell ID="TableCell6" runat="server" Text="dom" Width="40px" BorderColor="LightGray" BorderWidth="1px" ></asp:TableCell>
                        <asp:TableCell ID="TableCell7" runat="server" Text="lun" Width="40px" BorderColor="LightGray" BorderWidth="1px" ></asp:TableCell>
                        <asp:TableCell ID="TableCell8" runat="server" Text="mar" Width="40px" BorderColor="LightGray" BorderWidth="1px" ></asp:TableCell>
                        <asp:TableCell ID="TableCell9" runat="server" Text="Bono nocturno<br />1180" Width="100px" HorizontalAlign="Center" BorderColor="LightGray" BorderWidth="1px" ></asp:TableCell>
                        <asp:TableCell ID="TableCell10" runat="server" Text="Falta justificada<br />2190" Width="100px" HorizontalAlign="Center" BorderColor="LightGray" BorderWidth="1px" ></asp:TableCell>
                        <asp:TableCell ID="TableCell11" runat="server" Text="Falta injustificada<br />21100" Width="100px" HorizontalAlign="Center" BorderColor="LightGray" BorderWidth="1px" ></asp:TableCell>
                        <asp:TableCell ID="TableCell12" runat="server" Text="" Width="100px" HorizontalAlign="Center" BorderColor="LightGray" BorderWidth="1px" ></asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
        <%--<asp:UpdatePanel ID="updChequeos" runat="server" >
            <ContentTemplate>--%>
                <div id="divChequeos" style="height:295px; overflow:scroll;" runat="server" >
                    <%--AlternatingRowStyle-BackColor="#e6e6e6"--%>
                    <asp:GridView ID="grvChequeos" runat="server" Font-Size="11px" ShowHeader="false"
                        AutoGenerateColumns="false" HeaderStyle-BackColor="#8db4e3" HeaderStyle-Height="20px"  >
                        <Columns>
                            <asp:BoundField HeaderText="Cedula" DataField="trabajador" ItemStyle-Width="55px" HeaderStyle-BorderColor="LightGray" HeaderStyle-BorderStyle="Groove" HeaderStyle-BorderWidth="1px" ItemStyle-BorderWidth="1px" ItemStyle-BorderStyle="Groove" ItemStyle-BorderColor="LightGray" />
                            <asp:BoundField HeaderText="Tabajador" DataField="nombre" ItemStyle-Width="150px" HeaderStyle-BorderColor="LightGray" HeaderStyle-BorderStyle="Groove" HeaderStyle-BorderWidth="1px" ItemStyle-BorderWidth="1px" ItemStyle-BorderStyle="Groove" ItemStyle-BorderColor="LightGray" />
                            <asp:BoundField DataField="codigoTrabajador" Visible="false" />
                            <asp:BoundField DataField="departamento" Visible="false" />
                            <asp:BoundField HeaderText="mié" DataField="mie" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="LightGray" HeaderStyle-BorderStyle="Groove" HeaderStyle-BorderWidth="1px" HeaderStyle-Width="10px" HeaderStyle-HorizontalAlign="Left" ItemStyle-BorderWidth="1px" ItemStyle-BorderStyle="Groove" ItemStyle-BorderColor="LightGray" />
                            <asp:BoundField HeaderText="jue" DataField="jue" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="LightGray" HeaderStyle-BorderStyle="Groove" HeaderStyle-BorderWidth="1px" HeaderStyle-Width="10px" HeaderStyle-HorizontalAlign="Left" ItemStyle-BorderWidth="1px" ItemStyle-BorderStyle="Groove" ItemStyle-BorderColor="LightGray" />
                            <asp:BoundField HeaderText="vie" DataField="vie" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="LightGray" HeaderStyle-BorderStyle="Groove" HeaderStyle-BorderWidth="1px" HeaderStyle-Width="10px" HeaderStyle-HorizontalAlign="Left" ItemStyle-BorderWidth="1px" ItemStyle-BorderStyle="Groove" ItemStyle-BorderColor="LightGray" />
                            <asp:BoundField HeaderText="sáb" DataField="sab" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="LightGray" HeaderStyle-BorderStyle="Groove" HeaderStyle-BorderWidth="1px" HeaderStyle-Width="10px" HeaderStyle-HorizontalAlign="Left" ItemStyle-BorderWidth="1px" ItemStyle-BorderStyle="Groove" ItemStyle-BorderColor="LightGray" />
                            <asp:BoundField HeaderText="dom" DataField="dom" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="LightGray" HeaderStyle-BorderStyle="Groove" HeaderStyle-BorderWidth="1px" HeaderStyle-Width="10px" HeaderStyle-HorizontalAlign="Left" ItemStyle-BorderWidth="1px" ItemStyle-BorderStyle="Groove" ItemStyle-BorderColor="LightGray" />
                            <asp:BoundField HeaderText="lun" DataField="lun" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="LightGray" HeaderStyle-BorderStyle="Groove" HeaderStyle-BorderWidth="1px" HeaderStyle-Width="10px" HeaderStyle-HorizontalAlign="Left" ItemStyle-BorderWidth="1px" ItemStyle-BorderStyle="Groove" ItemStyle-BorderColor="LightGray" />
                            <asp:BoundField HeaderText="mar" DataField="mar" ItemStyle-Width="40px" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="LightGray" HeaderStyle-BorderStyle="Groove" HeaderStyle-BorderWidth="1px" HeaderStyle-Width="10px" HeaderStyle-HorizontalAlign="Left" ItemStyle-BorderWidth="1px" ItemStyle-BorderStyle="Groove" ItemStyle-BorderColor="LightGray" />
                            <asp:TemplateField HeaderText="Concepto 1" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="LightGray" HeaderStyle-BorderStyle="Groove" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px" ItemStyle-BorderStyle="Groove" ItemStyle-BorderColor="LightGray" >
                                <ItemTemplate>
                                    <asp:TextBox ID="txtConcepto1" runat="server" Text='<%# Bind("concepto1") %>' AutoPostBack="false" Font-Size="11px" Width="80px" ></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Concepto 2" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="LightGray" HeaderStyle-BorderStyle="Groove" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px" ItemStyle-BorderStyle="Groove" ItemStyle-BorderColor="LightGray" >
                                <ItemTemplate>
                                    <asp:TextBox ID="txtConcepto2" runat="server" Text='<%# Bind("concepto2") %>' AutoPostBack="false" Font-Size="11px" Width="80px" ></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Concepto 3" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="LightGray" HeaderStyle-BorderStyle="Groove" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px" ItemStyle-BorderStyle="Groove" ItemStyle-BorderColor="LightGray" >
                                <ItemTemplate>
                                    <asp:TextBox ID="txtConcepto3" runat="server" Text='<%# Bind("concepto3") %>' AutoPostBack="false" Font-Size="11px" Width="80px" ></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Concepto 4" ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Center" HeaderStyle-BorderColor="LightGray" HeaderStyle-BorderStyle="Groove" HeaderStyle-BorderWidth="1px" HeaderStyle-HorizontalAlign="Center" ItemStyle-BorderWidth="1px" ItemStyle-BorderStyle="Groove" ItemStyle-BorderColor="LightGray" >
                                <ItemTemplate>
                                    <asp:TextBox ID="txtConcepto4" runat="server" Text='<%# Bind("concepto4") %>' AutoPostBack="false" Font-Size="11px" Width="80px" ></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="revisar" Visible="false" />
                        </Columns>
                    </asp:GridView>
                </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnCargar" EventName="CLick" />
            </Triggers>
        </asp:UpdatePanel>
    </asp:Panel>
    <asp:Panel ID="pnlArchivo" runat="server" GroupingText=".txt para GALAC" >
        <asp:Button ID="btnTxt" runat="server" Text="Generar .txt" Font-Size="12px" OnClick="btnTxt_Click" />
    </asp:Panel>
    <ajax:ModalPopupExtender ID="modPopExtender" runat="server" BackgroundCssClass="ModalPopupBG" TargetControlID="lblException" PopupControlID="modException" OkControlID="OKButton" />
    <asp:Panel ID="modException" runat="server" Width="500px" HorizontalAlign="Center" Font-Size="12px" Style="display:none;" BackColor="White" >
        <asp:Label ID="lblException" runat="server" Text="" ></asp:Label><br /><br />
        <asp:Button ID="OKButton" runat="server" Text="Cerrar" Font-Size="12px" />
    </asp:Panel>
</asp:Content>

