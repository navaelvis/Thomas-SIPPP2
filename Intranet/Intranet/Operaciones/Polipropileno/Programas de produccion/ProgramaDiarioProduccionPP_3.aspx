<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="ProgramaDiarioProduccionPP_3.aspx.cs" Inherits="Operaciones_Poliestireno_Programas_de_produccion_ProgramaDiarioProduccionPP_3" %>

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
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" CellSpacing="0" CellPadding="0" >
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" AutoPostBack="true" ></asp:TextBox></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow>
            <asp:TableCell BorderWidth="1px" BackColor="#8db4e3" ForeColor="White"  ><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell BorderWidth="1px" VerticalAlign="Top" >
                <asp:DropDownList ID="drpMes" runat="server" style="border-width:0px;" Width="129px" Font-Size="11px" AutoPostBack="true" >
                    <asp:ListItem>Enero</asp:ListItem>
                    <asp:ListItem>Febrero</asp:ListItem>
                    <asp:ListItem>Marzo</asp:ListItem>
                    <asp:ListItem>Abril</asp:ListItem>
                    <asp:ListItem>Mayo</asp:ListItem>
                    <asp:ListItem>Junio</asp:ListItem>
                    <asp:ListItem>Julio</asp:ListItem>
                    <asp:ListItem>Agosto</asp:ListItem>
                    <asp:ListItem>Septiembre</asp:ListItem>
                    <asp:ListItem>Octubre</asp:ListItem>
                    <asp:ListItem>Noviembre</asp:ListItem>
                    <asp:ListItem>Diciembre</asp:ListItem>
                </asp:DropDownList>
            </asp:TableCell>
            <asp:TableCell>
                <%--<asp:Button ID="btnConsultar" runat="server" Text="Consultar" Font-Size="11px" />--%>
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <hr />
    <table style="text-align: center; margin: auto;">
        <tr>
            <td><asp:Button ID="btnAprobar" runat="server" OnClick="btnAprobar_Click" BorderStyle="OutSet" BackColor="Orange" Text="Aprobar" style="border-radius: 4px;" /></td>
        </tr>
    </table>
    <br />
    <div style="overflow:auto; height:650px;">
        <asp:UpdatePanel ID="updPrograma" runat="server" >
            <ContentTemplate>
                <asp:Table ID="tblSemana1" runat="server" CellSpacing="0" Font-Size="12px" HorizontalAlign="Center" >
                    <asp:TableRow>
                        <asp:TableCell></asp:TableCell>
                        <asp:TableCell ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" >LUN</asp:TableCell>
                        <asp:TableCell ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" >MAR</asp:TableCell>
                        <asp:TableCell ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" >MIE</asp:TableCell>
                        <asp:TableCell ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" >JUE</asp:TableCell>
                        <asp:TableCell ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" >VIE</asp:TableCell>
                        <asp:TableCell></asp:TableCell>
                        <asp:TableCell></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" >TERMF N°</asp:TableCell>
                        <asp:TableCell ID="tcDia1Semana1" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia2Semana1" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia3Semana1" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia4Semana1" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia5Semana1" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell></asp:TableCell>
                        <asp:TableCell></asp:TableCell>
                        <asp:TableCell BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" >Kg. requeridos</asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina1Semana1" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina1Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina1Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina1Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina1Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina1Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina1Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina1Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina1Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina1Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina1Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina1Semana1_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" Width="40px" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina2Semana1" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina2Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina2Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina2Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina2Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina2Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina2Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina2Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina2Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina2Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina2Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina2Semana1_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina3Semana1" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina3Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina3Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina3Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina3Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina3Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina3Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina3Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina3Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina3Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina3Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina3Semana1_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina4Semana1" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina4Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina4Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina4Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina4Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina4Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina4Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina4Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina4Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina4Semana1" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina4Semana1" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina4Semana1_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" >TOTAL/DÍA</asp:TableCell>
                        <asp:TableCell ID="tcTotalDia1Semana1" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia2Semana1" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia3Semana1" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia4Semana1" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia5Semana1" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" >TOTAL/SEMANA</asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
                <asp:Table ID="tblSemana2" runat="server" CellSpacing="0" Font-Size="12px" HorizontalAlign="Center" >
                    <asp:TableRow>
                        <asp:TableCell></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" >TERMF N°</asp:TableCell>
                        <asp:TableCell ID="tcDia1Semana2" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia2Semana2" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia3Semana2" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia4Semana2" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia5Semana2" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell></asp:TableCell>
                        <asp:TableCell></asp:TableCell>
                        <asp:TableCell BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" >Kg. requeridos</asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina1Semana2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina1Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina1Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina1Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina1Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina1Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina1Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina1Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina1Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina1Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina1Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina1Semana2_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" Width="40px" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina2Semana2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina2Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina2Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina2Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina2Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina2Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina2Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina2Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina2Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina2Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina2Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina2Semana2_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina3Semana2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina3Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina3Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina3Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina3Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina3Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina3Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina3Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina3Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina3Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina3Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina3Semana2_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina4Semana2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina4Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina4Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina4Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina4Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina4Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina4Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina4Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina4Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina4Semana2" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina4Semana2" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina4Semana2_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" >TOTAL/DÍA</asp:TableCell>
                        <asp:TableCell ID="tcTotalDia1Semana2" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia2Semana2" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia3Semana2" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia4Semana2" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia5Semana2" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" >TOTAL/SEMANA</asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
                <asp:Table ID="tblSemana3" runat="server" CellSpacing="0" Font-Size="12px" HorizontalAlign="Center" >
                    <asp:TableRow>
                        <asp:TableCell></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" >TERMF N°</asp:TableCell>
                        <asp:TableCell ID="tcDia1Semana3" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia2Semana3" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia3Semana3" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia4Semana3" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia5Semana3" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell></asp:TableCell>
                        <asp:TableCell></asp:TableCell>
                        <asp:TableCell BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" >Kg. requeridos</asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina1Semana3" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina1Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina1Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina1Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina1Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina1Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina1Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina1Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina1Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina1Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina1Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina1Semana3_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" Width="40px" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina2Semana3" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina2Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina2Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina2Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina2Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina2Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina2Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina2Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina2Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina2Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina2Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina2Semana3_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina3Semana3" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina3Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina3Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina3Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina3Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina3Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina3Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina3Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina3Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina3Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina3Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina3Semana3_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina4Semana3" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina4Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina4Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina4Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina4Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina4Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina4Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina4Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina4Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina4Semana3" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina4Semana3" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina4Semana3_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" >TOTAL/DÍA</asp:TableCell>
                        <asp:TableCell ID="tcTotalDia1Semana3" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia2Semana3" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia3Semana3" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia4Semana3" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia5Semana3" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" >TOTAL/SEMANA</asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
                <asp:Table ID="tblSemana4" runat="server" CellSpacing="0" Font-Size="12px" HorizontalAlign="Center" >
                    <asp:TableRow>
                        <asp:TableCell></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" >TERMF N°</asp:TableCell>
                        <asp:TableCell ID="tcDia1Semana4" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia2Semana4" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia3Semana4" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia4Semana4" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia5Semana4" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell></asp:TableCell>
                        <asp:TableCell></asp:TableCell>
                        <asp:TableCell BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" >Kg. requeridos</asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina1Semana4" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina1Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina1Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina1Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina1Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina1Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina1Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina1Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina1Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina1Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina1Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina1Semana4_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" Width="40px" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina2Semana4" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina2Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina2Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina2Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina2Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina2Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina2Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina2Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina2Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina2Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina2Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina2Semana4_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina3Semana4" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina3Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina3Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina3Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina3Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina3Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina3Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina3Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina3Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina3Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina3Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina3Semana4_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina4Semana4" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina4Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina4Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina4Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina4Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina4Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina4Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina4Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina4Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina4Semana4" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina4Semana4" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina4Semana4_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" >TOTAL/DÍA</asp:TableCell>
                        <asp:TableCell ID="tcTotalDia1Semana4" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia2Semana4" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia3Semana4" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia4Semana4" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia5Semana4" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" >TOTAL/SEMANA</asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
                <asp:Table ID="tblSemana5" runat="server" CellSpacing="0" Font-Size="12px" HorizontalAlign="Center" >
                    <asp:TableRow>
                        <asp:TableCell></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" >TERMF N°</asp:TableCell>
                        <asp:TableCell ID="tcDia1Semana5" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia2Semana5" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia3Semana5" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia4Semana5" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell ID="tcDia5Semana5" runat="server" ColumnSpan="2" BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" ></asp:TableCell>
                        <asp:TableCell></asp:TableCell>
                        <asp:TableCell></asp:TableCell>
                        <asp:TableCell BackColor="#eeece1" BorderWidth="1px" HorizontalAlign="Center" >Kg. requeridos</asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina1Semana5" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina1Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina1Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina1Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina1Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina1Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina1Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina1Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina1Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina1Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina1Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina1Semana5_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" Width="40px" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina2Semana5" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina2Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina2Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina2Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina2Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina2Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina2Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina2Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina2Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina2Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina2Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina2Semana5_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina3Semana5" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina3Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina3Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina3Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina3Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina3Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina3Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina3Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina3Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina3Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina3Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina3Semana5_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell ID="tcMaquina4Semana5" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia1Maquina4Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia1Maquina4Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia2Maquina4Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia2Maquina4Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia3Maquina4Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia3Maquina4Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia4Maquina4Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia4Maquina4Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell BackColor="#c5be97" BorderWidth="1px" >
                            <asp:DropDownList ID="drpProductosDia5Maquina4Semana5" runat="server" Font-Size="11px" BackColor="Transparent" OnSelectedIndexChanged="drpProductos_SelectedIndexChanged" AutoPostBack="true" ></asp:DropDownList>
                        </asp:TableCell>
                        <asp:TableCell BorderWidth="1px" >
                            <asp:TextBox ID="txtCajasDia5Maquina4Semana5" runat="server" Width="38px" BorderStyle="None" style="text-align:right;" OnTextChanged="txtCajas_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </asp:TableCell>
                        <asp:TableCell ID="tcMaquina4Semana5_2" runat="server" BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                    <asp:TableRow>
                        <asp:TableCell BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" >TOTAL/DÍA</asp:TableCell>
                        <asp:TableCell ID="tcTotalDia1Semana5" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia2Semana5" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia3Semana5" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia4Semana5" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell ID="tcTotalDia5Semana5" runat="server" ColumnSpan="2" BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BackColor="#5a5a5a" ForeColor="White"  BorderWidth="1px" BorderColor="Black" >TOTAL/SEMANA</asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                        <asp:TableCell BorderWidth="1px" HorizontalAlign="Right" ></asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    <table style="font-size: 12px;">
        <tr>
            <td></td>
            <td>
                <b>TOTAL MES:</b>
                <asp:Label ID="lblTotalMensual" runat="server" Font-Size="12px" Font-Bold="true" ></asp:Label>
            </td>
        </tr>
        <tr>
            <td></td>
            <td>
                TOTAL KG REQUERIDOS DE PP:
                <asp:Label ID="lblTotalKgRequeridos" runat="server" Font-Size="12px" ></asp:Label>
            </td>
        </tr>
    </table>
    <br />
    <asp:Button ID="btnGuardarPrograma" runat="server" Text="Guardar programa" OnClick="btnGuardarPrograma_Click" />&nbsp;
    <asp:Label ID="lblInfo" runat="server" ></asp:Label>
</asp:Content>