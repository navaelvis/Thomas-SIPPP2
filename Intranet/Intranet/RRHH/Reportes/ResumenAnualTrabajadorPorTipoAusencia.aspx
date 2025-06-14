<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ResumenAnualTrabajadorPorTipoAusencia.aspx.cs" Inherits="RRHH_Reportes_ResumenAnualTrabajadorPorTipoAusencia" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <asp:Panel ID="pnlTiposAusencia" runat="server" GroupingText="Filtro:" HorizontalAlign="Center" style="text-align: left;" Font-Size="12px" >
        <asp:Table runat="server" Font-Size="12px" CellSpacing="0">
            <asp:TableRow>
                <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White" Width="120px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
                <asp:TableCell BorderWidth="1px" Width="200px" HorizontalAlign="Center" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" style="text-align: center;" ></asp:TextBox></asp:TableCell>
                <asp:TableCell></asp:TableCell>
                <asp:TableCell></asp:TableCell>
                <asp:TableCell></asp:TableCell>
                <asp:TableCell></asp:TableCell>
                <asp:TableCell>
                    <asp:Button ID="btnReporte" runat="server" Text="Generar reporte" Font-Size="12px" OnClick="btnReporte_Click" />
                </asp:TableCell>
            </asp:TableRow>
            <asp:TableRow>
                <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White" Width="120px"><asp:Label ID="lblDepartamento" runat="server" Text="Departamento" Font-Bold="true" ></asp:Label></asp:TableCell>
                <asp:TableCell BorderWidth="1px" ><asp:DropDownList ID="drpDepartamentos" runat="server" Font-Size="12px" style="border-style: none;" ></asp:DropDownList></asp:TableCell>
            </asp:TableRow>
            <asp:TableRow>
                <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White" Width="60px"><asp:Label ID="Label1" runat="server" Text="Tipo de ausencia" Font-Bold="true" ></asp:Label></asp:TableCell>
                <asp:TableCell BorderWidth="1px" ColumnSpan="5" Width="700px" Wrap="false" >
                    <asp:ListView ID="lstTiposDeAusencias" runat="server" style="border-width: 1px;" >
                        <ItemTemplate>
                            <asp:CheckBox ID="chkTipoDeAusencia" runat="server" Checked='<%# Eval("checkeado").ToString() == "True" ? true : false %>' ToolTip='<%# Bind("id") %>' /><asp:Label ID="lblTipoDeAusencia" runat="server" Text='<%# Bind("codigoTipoAusencia") %>' ToolTip='<%# Bind("id") %>' Font-Size="12px" ></asp:Label>
                        </ItemTemplate>
                    </asp:ListView>
                </asp:TableCell>
            </asp:TableRow>
        </asp:Table>
        
        <%--<asp:CheckBoxList ID="chkTiposDeAusencia" runat="server" TextAlign="Right" RepeatDirection="Horizontal" Font-Size="12px" CellPadding="0" ></asp:CheckBoxList>--%>
        <%--<asp:Table ID="tblTiposAusencia" runat="server" HorizontalAlign="Center" Font-Size="11px" ></asp:Table>--%>
    </asp:Panel>
    <div style="overflow:scroll; width: 1030px; height: 500px; margin: auto;">
    <asp:GridView ID="grvAusencias" runat="server" OnRowDataBound="grvAusencias_RowDataBound"
        AutoGenerateColumns="false"
        HeaderStyle-BackColor="#00b0f0"
        Font-Size="9px"
        AlternatingRowStyle-BackColor="LightGray"
            >
        <Columns>
            <asp:TemplateField HeaderText="Trabajador" ItemStyle-Wrap="false" >
                <ItemTemplate>
                    <asp:Label ID="lblIdTrabajador" runat="server" Text='<%# Bind("nombre") %>' ToolTip='<%# Bind("id") %>' ></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <HeaderTemplate>
                    <asp:Table ID="tblMes" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow>
                            <asp:TableCell ToolTip="1" >Enero</asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Table ID="tblAusencias" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <HeaderTemplate>
                    <asp:Table ID="tblMes" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow>
                            <asp:TableCell ToolTip="2" >Febrero</asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Table ID="tblAusencias" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <HeaderTemplate>
                    <asp:Table ID="tblMes" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow>
                            <asp:TableCell ToolTip="3" >Marzo</asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Table ID="tblAusencias" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <HeaderTemplate>
                    <asp:Table ID="tblMes" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow>
                            <asp:TableCell ToolTip="4" >Abril</asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Table ID="tblAusencias" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <HeaderTemplate>
                    <asp:Table ID="tblMes" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow>
                            <asp:TableCell ToolTip="5" >Mayo</asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Table ID="tblAusencias" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <HeaderTemplate>
                    <asp:Table ID="tblMes" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow>
                            <asp:TableCell ToolTip="6" >Junio</asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Table ID="tblAusencias" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <HeaderTemplate>
                    <asp:Table ID="tblMes" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow>
                            <asp:TableCell ToolTip="7" >Julio</asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Table ID="tblAusencias" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <HeaderTemplate>
                    <asp:Table ID="tblMes" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow>
                            <asp:TableCell ToolTip="8" >Agosto</asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Table ID="tblAusencias" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <HeaderTemplate>
                    <asp:Table ID="tblMes" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow>
                            <asp:TableCell ToolTip="9" >Septiembre</asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Table ID="tblAusencias" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <HeaderTemplate>
                    <asp:Table ID="tblMes" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow>
                            <asp:TableCell ToolTip="10" >Octubre</asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Table ID="tblAusencias" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <HeaderTemplate>
                    <asp:Table ID="tblMes" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow>
                            <asp:TableCell ToolTip="11" >Noviembre</asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Table ID="tblAusencias" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField>
                <HeaderTemplate>
                    <asp:Table ID="tblMes" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow>
                            <asp:TableCell ToolTip="12" >Diciembre</asp:TableCell>
                        </asp:TableRow>
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </HeaderTemplate>
                <ItemTemplate>
                    <asp:Table ID="tblAusencias" runat="server" CellSpacing="0" CellPadding="0" >
                        <asp:TableRow></asp:TableRow>
                    </asp:Table>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
    </div>
    <%--<asp:Table ID="tblResumen" runat="server" CellSpacing="0" Font-Size="12px" HorizontalAlign="Center" >
        <asp:TableRow>
            <asp:TableCell></asp:TableCell>
            <asp:TableCell ColumnSpan="13" BackColor="#c5e3f1" HorizontalAlign="Center" ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" Wrap="false" RowSpan="2" >Trabajador</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="1" ColumnSpan="4" >Enero</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="2" ColumnSpan="4" >Febrero</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="3" ColumnSpan="4" >Marzo</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="4" ColumnSpan="4" >Abril</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="5" ColumnSpan="4" >Mayo</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="6" ColumnSpan="4" >Junio</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="7" ColumnSpan="4" >Julio</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="8" ColumnSpan="4" >Agosto</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="9" ColumnSpan="4" >Septiembre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="10" ColumnSpan="4" >Octubre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="11" ColumnSpan="4" >Noviembre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="68px" ToolTip="12" ColumnSpan="4" >Diciembre</asp:TableCell>
            <asp:TableCell BackColor="#00b0f0" BorderWidth="1px" HorizontalAlign="Center" Width="80px" RowSpan="2" >Total</asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Rep.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Con.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Per.</asp:TableCell>
            <asp:TableCell Font-Size="8px" BorderWidth="1px" HorizontalAlign="Center" >Inj.</asp:TableCell>
        </asp:TableRow>
    </asp:Table>--%>
</asp:Content>

