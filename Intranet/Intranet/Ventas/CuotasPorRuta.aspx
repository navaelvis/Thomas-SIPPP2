<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="CuotasPorRuta.aspx.cs" Inherits="Ventas_CuotasPorRuta" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit"%>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">

        function show(texto) {
            //var a = document.getElementById('btnCopy');
            //alert(a.id);
            while (texto.indexOf('[r]') > -1) {
                texto = texto.replace('[r]', '\r');
            }

            clipboardData.clearData('Text');
            clipboardData.setData('Text', texto);
            
            //if (location.toString().indexOf('?') < 0)
            //    window.navigate(location + "?resumen=1&mes=" + form1.elements[2].value + "&ano=" + form1.elements[1].value);
            //else
            //    window.navigate(location.toString().substr(0, location.toString().indexOf('?')) + "?resumen=1&mes=" + form1.elements[2].value + "&ano=" + form1.elements[1].value);
        }

        function copiarRuta(ruta, texto)
        {
            while (texto.indexOf('[r]') > -1) {
                texto = texto.replace('[r]', '\r');
            }

            clipboardData.clearData('Text');
            clipboardData.setData('Text', texto);

            //if (location.toString().indexOf('?') < 0)
            //    window.navigate(location + "?resumen=1&mes=" + form1.elements[2].value + "&ano=" + form1.elements[1].value);
            //else
            //    window.navigate(location.toString().substr(0, location.toString().indexOf('?')) + "?resumen=1&mes=" + form1.elements[2].value + "&ano=" + form1.elements[1].value);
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
    <asp:Table ID="tblParameters" runat="server" Font-Names="Consolas" Font-Size="11px" CellSpacing="0" >
        <asp:TableRow ID="TableRow1" runat="server">
            <asp:TableCell ID="TableCell1" runat="server" BorderWidth="1px" BackColor="#8db4e3" Width="60px"><asp:Label ID="lblAno" runat="server" Text="Año" Font-Bold="true" ></asp:Label></asp:TableCell>
            <asp:TableCell ID="TableCell9" runat="server" BorderWidth="1px" ><asp:TextBox ID="txtAno" runat="server" Text="" Width="127" BorderWidth="0" Font-Size="11px" ></asp:TextBox></asp:TableCell>
            <asp:TableCell ID="TableCell2" runat="server" ></asp:TableCell>
        </asp:TableRow>
        <asp:TableRow ID="TableRow2" runat="server">
            <asp:TableCell ID="TableCell3" runat="server" BorderWidth="1px" BackColor="#8db4e3"><asp:Label ID="lblMes" runat="server" Text="Mes" Font-Bold="true"  ></asp:Label></asp:TableCell>
            <asp:TableCell ID="TableCell4" runat="server" BorderWidth="1px" VerticalAlign="Top" >
                <asp:DropDownList ID="drpMes" runat="server" style="border-width:0px;" Width="129px" EnableViewState="true" Font-Size="11px" >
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
            <asp:TableCell ID="TableCell5" runat="server" ></asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <br />
    <ajax:TabContainer ID="tabRutas" runat="server" >
        <ajax:TabPanel ID="tabResumen" runat="server" HeaderText="Resumen" >
            <ContentTemplate>
                <asp:Table ID="tblButtons" runat="server" >
                    <asp:TableRow runat="server">
                        <asp:TableCell runat="server" >
                            <asp:UpdatePanel ID="updButton" runat="server">
                                <ContentTemplate>
                                    <asp:Button ID="btnResumen" runat="server" Text="Generar resumen" OnClick="btnResumen_Click" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </asp:TableCell>
                        <asp:TableCell runat="server" >
                            <asp:UpdatePanel ID="updCopiar" runat="server" >
                                <ContentTemplate>
                                    <asp:Button ID="btnCopy" runat="server" Text="Copy" OnClientClick="show();" />
                                </ContentTemplate>
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="btnCopy" EventName="CLick" />
                                </Triggers>
                            </asp:UpdatePanel>
                        </asp:TableCell>
                    </asp:TableRow>
                </asp:Table>
                <asp:UpdateProgress ID="updPro" runat="server" AssociatedUpdatePanelID="updButton" >
                    <ProgressTemplate>
                        Actualizando...
                    </ProgressTemplate>
                </asp:UpdateProgress>
                <asp:UpdatePanel ID="updResumen" runat="server" >
                    <ContentTemplate>
                        <div id="Div1" runat="server" style="overflow:auto; width:950px;" >
                            <asp:Table ID="tblResumen" runat="server" CellSpacing="0" Font-Size="10px" Width="1700PX" >
                                <asp:TableRow ID="TableRow5" runat="server" HorizontalAlign="Center" >
                                    <asp:TableCell ID="TableCell28" runat="server" ></asp:TableCell>
                                    <asp:TableCell ID="TableCell29" runat="server" ></asp:TableCell>
                                    <asp:TableCell ID="TableCell30" runat="server" ></asp:TableCell>
                                    <asp:TableCell ID="TableCell31" runat="server" ></asp:TableCell>
                                    <asp:TableCell ID="TableCell32" runat="server" ></asp:TableCell>
                                    <asp:TableCell ID="TableCell33" runat="server" ColumnSpan="3" BackColor="#92d050" BorderStyle="Groove" BorderWidth="1px" >Volumen</asp:TableCell>
                                    <asp:TableCell ID="TableCell34" runat="server" ColumnSpan="3" BackColor="#ffc000" BorderStyle="Groove" BorderWidth="1px" >Activación</asp:TableCell>
                                    <asp:TableCell ID="TableCell35" runat="server" ></asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow ID="TableRow6" runat="server" HorizontalAlign="Center" >
                                    <asp:TableCell ID="TableCell11" runat="server" ></asp:TableCell>
                                    <asp:TableCell ID="TableCell12" runat="server" ></asp:TableCell>
                                    <asp:TableCell ID="TableCell13" runat="server" ></asp:TableCell>
                                    <asp:TableCell ID="TableCell14" runat="server" ></asp:TableCell>
                                    <asp:TableCell ID="TableCell15" runat="server" ></asp:TableCell>
                                    <asp:TableCell ID="tcResumenTotalCuotaVolumen" runat="server" BackColor="#92d050" BorderStyle="Groove" BorderWidth="1px" >0</asp:TableCell>
                                    <asp:TableCell ID="tcResumenTotalResultadoVolumen" runat="server" BackColor="#92d050" BorderStyle="Groove" BorderWidth="1px" >0</asp:TableCell>
                                    <asp:TableCell ID="tcResumenTotalCumplimientoVolumen" runat="server" BackColor="#92d050" BorderStyle="Groove" BorderWidth="1px" >0</asp:TableCell>
                                    <asp:TableCell ID="tcResumenTotalCuotaActivacion" runat="server" BackColor="#ffc000" BorderStyle="Groove" BorderWidth="1px" >0</asp:TableCell>
                                    <asp:TableCell ID="tcResumenTotalResultadoActivacion" runat="server" BackColor="#ffc000" BorderStyle="Groove" BorderWidth="1px" >0</asp:TableCell>
                                    <asp:TableCell ID="tcResumenTotalCumplimientoActivacion" runat="server" BackColor="#ffc000" BorderStyle="Groove" BorderWidth="1px" >0</asp:TableCell>
                                    <asp:TableCell ID="TableCell16" runat="server" ></asp:TableCell>
                                </asp:TableRow>
                                <asp:TableRow ID="TableRow7" runat="server" HorizontalAlign="Center" BackColor="#8db4e3" >
                                    <asp:TableCell ID="TableCell17" runat="server" BorderStyle="Groove" BorderWidth="1px" Width="50px">Código</asp:TableCell>
                                    <asp:TableCell ID="TableCell18" runat="server" BorderStyle="Groove" BorderWidth="1px" Width="300px" >Producto</asp:TableCell>
                                    <asp:TableCell ID="TableCell19" runat="server" BorderStyle="Groove" BorderWidth="1px" Width="250px" >SubGrupo</asp:TableCell>
                                    <asp:TableCell ID="TableCell20" runat="server" BorderStyle="Groove" BorderWidth="1px" >Ruta</asp:TableCell>
                                    <asp:TableCell ID="TableCell21" runat="server" BorderStyle="Groove" BorderWidth="1px" >Supervisor</asp:TableCell>
                                    <asp:TableCell ID="TableCell22" runat="server" BorderStyle="Groove" BorderWidth="1px" >Cuota volumen</asp:TableCell>
                                    <asp:TableCell ID="TableCell23" runat="server" BorderStyle="Groove" BorderWidth="1px" >Resultado cuota</asp:TableCell>
                                    <asp:TableCell ID="TableCell24" runat="server" BorderStyle="Groove" BorderWidth="1px" >% cumplimiento</asp:TableCell>
                                    <asp:TableCell ID="TableCell25" runat="server" BorderStyle="Groove" BorderWidth="1px" >Cuota activación</asp:TableCell>
                                    <asp:TableCell ID="TableCell26" runat="server" BorderStyle="Groove" BorderWidth="1px" >Resultado activación</asp:TableCell>
                                    <asp:TableCell ID="TableCell27" runat="server" BorderStyle="Groove" BorderWidth="1px" >% cumplimiento</asp:TableCell>
                                    <asp:TableCell ID="TableCell36" runat="server" BorderStyle="Groove" BorderWidth="1px" >Período</asp:TableCell>
                                </asp:TableRow>
                            </asp:Table>
                        </div>
                    </ContentTemplate>
                    <Triggers>
                        <asp:AsyncPostBackTrigger ControlID="btnResumen" EventName="Click" />
                    </Triggers>
                </asp:UpdatePanel>
            </ContentTemplate>
        </ajax:TabPanel>
    </ajax:TabContainer>
</asp:Content>

