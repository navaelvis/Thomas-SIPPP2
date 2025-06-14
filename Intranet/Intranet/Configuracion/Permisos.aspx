<%@ Page Title="" Language="C#" MasterPageFile="~/IntranetMaster.master" AutoEventWireup="true" CodeFile="Permisos.aspx.cs" Inherits="Configuracion_Permisos" %>
<%@ Register TagPrefix="ajax" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style type="text/css">  
        .accordion {  
            /*width: 400px;*/
        }  
          
        .accordionHeader {  
            border: 1px solid #2F4F4F;
            color: white;
            background-color: #5078B3;
            font-family: Arial, Sans-Serif;
            font-size: 12px;
            font-weight: bold;
            padding: 5px;
            margin-top: 5px;
            cursor: pointer;
        }  
          
        .accordionHeaderSelected {  
            border: 1px solid #2F4F4F;
            color: white;
            background-color: #8db4e3;
            font-family: Arial, Sans-Serif;
            font-size: 12px;
            font-weight: bold;
            padding: 5px;
            margin-top: 5px;
            cursor: pointer;
        }  
          
        .accordionContent {  
            /*background-color: #D3DEEF;*/
            border: 1px dashed #2F4F4F;
            border-top: none;
            padding: 5px;
            padding-top: 10px;
        }  
    </style>
    <div style="height:15px;">
        <asp:UpdateProgress ID="proGlobal" runat="server" >
            <ProgressTemplate>
                <asp:Panel ID="pnlGlobal" runat="server" HorizontalAlign="Center" >
                    <img alt="" src="../../Images/progress_bar.gif" />
                </asp:Panel>
            </ProgressTemplate>
        </asp:UpdateProgress>
    </div>
    <asp:Table ID="tblEncabezado" runat="server" Font-Size="11px" >
        <asp:TableRow runat="server" >
            <asp:TableCell runat="server" >
                <table>
                    <tr>
                        <td>
                            <asp:Label ID="lblUserName" runat="server" Text="Nombre de usuario:" ></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtUserName" runat="server" Font-Size="11px" OnTextChanged="txtUserName_TextChanged" AutoPostBack="true" ></asp:TextBox>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            Activo:
                        </td>
                        <td>
                            <asp:CheckBox ID="chkActivo" runat="server" Text="" TextAlign="Right" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            Nombre completo:
                        </td>
                        <td>
                            <asp:TextBox ID="txtNombre" runat="server" Font-Size="11px" ></asp:TextBox>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            Email:
                        </td>
                        <td>
                            <asp:TextBox ID="txtCorreoElectrónico" runat="server" Font-Size="11px" ></asp:TextBox>
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td>
                            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
                        </td>
                        <td>
                            <asp:Label ID="lblInfo" runat="server" Font-Size="11px" ></asp:Label>
                        </td>
                    </tr>
                </table>
                
                
                
                
                &nbsp;
                
                &nbsp;
                
                <br />
                <br />
                 
                &nbsp;
                 
            </asp:TableCell>
        </asp:TableRow>
    </asp:Table>
    <hr />
    <ajax:Accordion ID="acoTurnos" runat="server" HeaderCssClass="accordionHeader" HeaderSelectedCssClass="accordionHeaderSelected" >
        <Panes>
            <ajax:AccordionPane ID="acoOperaciones" runat="server" >
                <Header><div style="text-align:center;" >Operaciones</div></Header>
                <Content>
                    <asp:Panel ID="pnlOperaciones" runat="server" BackColor="AliceBlue" Font-Size="11px" Width="1000px" >
                        Indicadores de gestión de plantas:<asp:CheckBox ID="chkTableroIndicadoresPlantas" runat="server" /><br />
                        Existencia de inventario:<asp:CheckBox ID="chkOpeExistenciaInventario" runat="server" /><br />
                        Aprobar programas de producción:<asp:CheckBox ID="chkOpeAprobarProgramaDeProduccion" runat="server" />
                        <table style="width: 990px" >
                            <tr style="vertical-align: top;" >
                                <td></td>
                            </tr>
                            <tr style="vertical-align:top;">
                                <td >
                                    <asp:Panel ID="pnlProducto" runat="server" GroupingText="Producto:" Width="190px" >
                                        <div style="height:250px; ">
                                            <table id="tblProducto" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Producto:</td>
                                                    <td><asp:CheckBox ID="chkProductoOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkProductoSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkProductoDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td>Categoria:</td>
                                                    <td><asp:CheckBox ID="chkCategoriaOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkCategoriaSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkCategoriaDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td>Tipos de empaque:</td>
                                                    <td><asp:CheckBox ID="chkTipoEmpaqueOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkTipoEmpaqueSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkTipoEmpaqueDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td>
                                    <asp:Panel ID="pnlPlanta" runat="server" GroupingText="Planta:" Width="190px" >
                                        <div style="height:250px;" >
                                            <asp:Table ID="tblPlanta" runat="server" CellSpacing="0" Width="178px" >
                                                <asp:TableRow style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >
                                                    <asp:TableCell Font-Bold="true" >Módulo</asp:TableCell>
                                                    <asp:TableCell><img src="../Images/Open16x16.ico" alt="Entrar" /></asp:TableCell>
                                                    <asp:TableCell><img src="../Images/Save.ico" alt="Entrar" /></asp:TableCell>
                                                    <asp:TableCell><img src="../Images/Delete16x16.ico" alt="Entrar" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Planta:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkPlantaOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkPlantaSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkPlantaDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell>Maquina:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkMaquinaOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkMaquinaSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkMaquinaDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell>Turno:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkTurnoOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkTurnoSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkTurnoDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell>Roles:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkRolesOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkRolesSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkRolesDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell>Molde:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkMoldeOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkMoldeSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkMoldeDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell>Laminadora:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkLaminadoraOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkLaminadoraSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkLaminadoraDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell>Causas de parada:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkCausasOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkCausasSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkCausasDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell>Grupos de causas:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkGrupoCausasOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkGrupoCausasSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkGrupoCausasDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell>Tipos de ausencia:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkTipoAusenciaOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkTipoAusenciaSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkTipoAusenciaDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell>Materia prima:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkMateriaPrimaOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkMateriaPrimaSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkMateriaPrimaDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell>Asociar artículos:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkArticuloPlantaOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkArticuloPlantaSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkArticuloPlantaDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                            </asp:Table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td>
                                    <asp:Panel ID="pnlPS" runat="server" GroupingText="PS:" Width="190px" >
                                        <div style="height:250px;">
                                            <asp:Table ID="tblPS" runat="server" CellSpacing="0" Width="178px" >
                                                <asp:TableRow style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >
                                                    <asp:TableCell Font-Bold="true" >Módulo</asp:TableCell>
                                                    <asp:TableCell><img src="../Images/Open16x16.ico" alt="Entrar" /></asp:TableCell>
                                                    <asp:TableCell><img src="../Images/Save.ico" alt="Entrar" /></asp:TableCell>
                                                    <asp:TableCell><img src="../Images/Delete16x16.ico" alt="Entrar" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Producción:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProduccionPSOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProduccionPSSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProduccionPSDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Programa:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProgramaPSOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProgramaPSSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProgramaPSDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Laminación:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkLaminacionPSOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkLaminacionPSSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkLaminacionPSDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Ausencias:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkAusenciasPSOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkAusenciasPSSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkAusenciasPSDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Consultas:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkConsultaPSOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkConsultaPSSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkConsultaPSDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Reportes:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkReportesPSOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkReportesPSSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkReportesPSDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                            </asp:Table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td>
                                    <asp:Panel ID="pnlPP" runat="server" GroupingText="PP:" Width="190px" >
                                        <div style="height:250px;">
                                            <asp:Table ID="tblPP" runat="server" CellSpacing="0" Width="178px" >
                                                <asp:TableRow style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >
                                                    <asp:TableCell Font-Bold="true" >Módulo</asp:TableCell>
                                                    <asp:TableCell><img src="../Images/Open16x16.ico" alt="Entrar" /></asp:TableCell>
                                                    <asp:TableCell><img src="../Images/Save.ico" alt="Entrar" /></asp:TableCell>
                                                    <asp:TableCell><img src="../Images/Delete16x16.ico" alt="Entrar" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Producción:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProduccionPPOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProduccionPPSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProduccionPPDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Programa:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProgramaPPOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProgramaPPSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProgramaPPDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Laminación:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkLaminacionPPOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkLaminacionPPSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkLaminacionPPDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Ausencias:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkAusenciasPPOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkAusenciasPPSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkAusenciasPPDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Consultas:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkConsultaPPOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkConsultaPPSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkConsultaPPDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Reportes:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkReportesPPOpen" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkReportesPPSave" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkReportesPPDelete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                            </asp:Table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td>
                                    <asp:Panel ID="pnlPP2" runat="server" GroupingText="PP2:" Width="190px" >
                                        <div style="height:250px;">
                                            <asp:Table ID="tblPP2" runat="server" CellSpacing="0" Width="178px" >
                                                <asp:TableRow style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >
                                                    <asp:TableCell Font-Bold="true" >Módulo</asp:TableCell>
                                                    <asp:TableCell><img src="../Images/Open16x16.ico" alt="Entrar" /></asp:TableCell>
                                                    <asp:TableCell><img src="../Images/Save.ico" alt="Entrar" /></asp:TableCell>
                                                    <asp:TableCell><img src="../Images/Delete16x16.ico" alt="Entrar" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Producción:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProduccionPP2Open" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProduccionPP2Save" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProduccionPP2Delete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Programa:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProgramaPP2Open" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProgramaPP2Save" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkProgramaPP2Delete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Ausencias:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkAusenciasPP2Open" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkAusenciasPP2Save" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkAusenciasPP2Delete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Consultas:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkConsultaPP2Open" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkConsultaPP2Save" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkConsultaPP2Delete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                                <asp:TableRow>
                                                    <asp:TableCell Width="147px" >Reportes:</asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkReportesPP2Open" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkReportesPP2Save" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                    <asp:TableCell><asp:CheckBox ID="chkReportesPP2Delete" runat="server" Text="" TextAlign="Left" /></asp:TableCell>
                                                </asp:TableRow>
                                            </asp:Table>
                                        </div>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </Content>
            </ajax:AccordionPane>
            <ajax:AccordionPane ID="acoMercadeo" runat="server" >
                <Header><div style="text-align:center;" >Mercadeo</div></Header>
                <Content>
                    <asp:Panel ID="pnlMercadeo" runat="server" BackColor="AliceBlue" Font-Size="11px" >
                        <table >
                        <tr style="vertical-align:top;">
                            <td >
                                <asp:Panel ID="pnlCuotas" runat="server" GroupingText="Cuotas:" Width="190px" >
                                    <div style="height:188px; ">
                                        <table id="tblCuotas" runat="server" style="width:178px; border-spacing:0px" >
                                            <tr style="font-weight: bold">
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                            </tr>
                                            <tr >
                                                <td style="width:147px;" >Mtto. de cuotas:</td>
                                                <td><asp:CheckBox ID="chkMttoCuotasOpen" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkMttoCuotasSave" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkMttoCuotasDelete" runat="server" /></td>
                                            </tr>
                                            <tr >
                                                <td>Resultados por rutas:</td>
                                                <td><asp:CheckBox ID="chkResultadosRutasOpen" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkResultadosRutasSave" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkResultadosRutasDelete" runat="server" /></td>
                                            </tr>
                                            <tr >
                                                <td>Usuario a rutas:</td>
                                                <td><asp:CheckBox ID="chkUsuarioRutasOpen" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkUsuarioRutasSave" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkUsuarioRutasDelete" runat="server" /></td>
                                            </tr>
                                        </table>
                                    </div>
                                </asp:Panel>
                            </td>
                            <td >
                                <asp:Panel ID="pnlLogistica" runat="server" GroupingText="Logística y despacho:" Width="190px" >
                                    <div style="height:188px; ">
                                        <table id="tblLogistica" runat="server" style="width:178px; border-spacing:0px" >
                                            <tr style="font-weight: bold">
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                            </tr>
                                            <tr >
                                                <td style="width:147px;" >Efec. de operaciones:</td>
                                                <td><asp:CheckBox ID="chkEfectividadOperacionesOpen" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkEfectividadOperacionesSave" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkEfectividadOperacionesDelete" runat="server" /></td>
                                            </tr>
                                        </table>
                                    </div>
                                </asp:Panel>
                            </td>
                            <td >
                                <asp:Panel ID="pnlCobranza" runat="server" GroupingText="Cobranza:" Width="190px" >
                                    <div style="height:188px; ">
                                        <table id="tblCobranza" runat="server" style="width:178px; border-spacing:0px" >
                                            <tr style="font-weight: bold">
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                            </tr>
                                            <tr >
                                                <td style="width:147px;" >Cobranza:</td>
                                                <td><asp:CheckBox ID="chkVenCobranzaOpen" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkVenCobranzaSave" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkVenCobranzaDelete" runat="server" /></td>
                                            </tr>
                                            <tr >
                                                <td style="width:147px;" >Aviso de cobro:</td>
                                                <td><asp:CheckBox ID="chkVenAvisoDeCobroOpen" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkVenAvisoDeCobroSave" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkVenAvisoDeCobroDelete" runat="server" /></td>
                                            </tr>
                                        </table>
                                    </div>
                                </asp:Panel>
                            </td>
                            <td >
                                <asp:Panel ID="pblVenEvaluacion" runat="server" GroupingText="Cobranza:" Width="190px" >
                                    <div style="height:188px; ">
                                        <table id="tblVenEvaluacion" runat="server" style="width:178px; border-spacing:0px" >
                                            <tr style="font-weight: bold">
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                            </tr>
                                            <tr >
                                                <td style="width:147px;" >Aspectos:</td>
                                                <td><asp:CheckBox ID="chkVenAspectoOpen" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkVenAspectoSave" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkVenAspectoDelete" runat="server" /></td>
                                            </tr>
                                            <tr >
                                                <td style="width:147px;" >Transporte:</td>
                                                <td><asp:CheckBox ID="chkVenTransporteOpen" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkVenTransporteSave" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkVenTransporteDelete" runat="server" /></td>
                                            </tr>
                                            <tr >
                                                <td style="width:147px;" >Evaluacion Cliente-Trans:</td>
                                                <td><asp:CheckBox ID="chkVenEvaluacionClienteTransportistaOpen" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkVenEvaluacionClienteTransportistaSave" runat="server" /></td>
                                                <td><asp:CheckBox ID="chkVenEvaluacionClienteTransportistaDelete" runat="server" /></td>
                                            </tr>
                                        </table>
                                    </div>
                                </asp:Panel>
                            </td>
                        </tr>
                    </table>
                    </asp:Panel>
                </Content>
            </ajax:AccordionPane>
            <ajax:AccordionPane ID="acoCompra" runat="server" >
                <Header><div style="text-align:center;" >Compra</div></Header>
                <Content>
                    <asp:Panel ID="pnlCompra" runat="server" BackColor="AliceBlue" Font-Size="11px" >
                        <table >
                            <tr style="vertical-align:top;">
                                <td >
                                    <asp:Panel ID="pnlProveedor" runat="server" GroupingText="Proveedor:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblProveedor" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Proveedor:</td>
                                                    <td><asp:CheckBox ID="chkComProveedorOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComProveedorSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComProveedorDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Grupo de proveedor:</td>
                                                    <td><asp:CheckBox ID="chkComGrupoProveedorOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComGrupoProveedorSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComGrupoProveedorDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Tipo de proveedor:</td>
                                                    <td><asp:CheckBox ID="chkComTipoProveedorOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComTipoProveedorSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComTipoProveedorDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Requisito:</td>
                                                    <td><asp:CheckBox ID="chkComRequisitoOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComRequisitoSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComRequisitoDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Evaluaciones:</td>
                                                    <td><asp:CheckBox ID="chkComEvaluacionesOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComEvaluacionesSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComEvaluacionesDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td >
                                    <asp:Panel ID="pnlOrdenCompra" runat="server" GroupingText="Orden de compra:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblOrdenCompra" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Orden de compra:</td>
                                                    <td><asp:CheckBox ID="chkComOrdenCompraOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComOrdenCompraSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComOrdenCompraDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Recepcion:</td>
                                                    <td><asp:CheckBox ID="chkComRecepcionOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComRecepcionSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComRecepcionDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Condiciones de pago:</td>
                                                    <td><asp:CheckBox ID="chkComCondicionPagoOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComCondicionPagoSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComCondicionPagoDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Aprobar orden de compra:</td>
                                                    <td><asp:CheckBox ID="chkComAprobarOrdenCompraOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComAprobarOrdenCompraSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComAprobarOrdenCompraDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Eliminar orden de compra:</td>
                                                    <td><asp:CheckBox ID="chkComEliminarOrdenCompraOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComEliminarOrdenCompraSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComEliminarOrdenCompraDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Requisición de compra:</td>
                                                    <td><asp:CheckBox ID="chkComRequisicionDeCompraOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComRequisicionDeCompraSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComRequisicionDeCompraDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td >
                                    <asp:Panel ID="pnlEvaluaciones" runat="server" GroupingText="Evaluacion:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblEvaluaciones" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Aspecto:</td>
                                                    <td><asp:CheckBox ID="chkComAspectoOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComAspectoSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComAspectoDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Histórico de evaluación:</td>
                                                    <td><asp:CheckBox ID="chkComHistoricoDeEvaluacionOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComHistoricoDeEvaluacionSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComHistoricoDeEvaluacionDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Reporte:</td>
                                                    <td><asp:CheckBox ID="chkComReporteOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComReporteSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkComReporteDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </Content>
            </ajax:AccordionPane>
            <ajax:AccordionPane ID="acoInventario" runat="server" >
                <Header><div style="text-align:center;" >Inventario</div></Header>
                <Content>
                    <asp:Panel ID="pnlInventario" runat="server" BackColor="AliceBlue" Font-Size="11px" >
                        <table >
                            <tr style="vertical-align:top;">
                                <td>
                                    <asp:Panel ID="pnlAlmacen" runat="server" GroupingText="Almacen:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblAlmacen" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Almacen:</td>
                                                    <td><asp:CheckBox ID="chkInvAlmacenOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvAlmacenSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvAlmacenDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Tipo de almacén:</td>
                                                    <td><asp:CheckBox ID="chkInvTipoAlmacenOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvTipoAlmacenSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvTipoAlmacenDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Movimientos:</td>
                                                    <td><asp:CheckBox ID="chkInvMovimientoOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvMovimientoSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvMovimientoDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Tipo de movimiento:</td>
                                                    <td><asp:CheckBox ID="chkInvTipoMovimientoOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvTipoMovimientoSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvTipoMovimientoDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td >
                                    <asp:Panel ID="pnlArticulo" runat="server" GroupingText="Artículo:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblArticulo" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Artículo:</td>
                                                    <td><asp:CheckBox ID="chkInvArticuloOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvArticuloSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvArticuloDelete" runat="server" /></td>
                                                </tr>
                                                <tr>
                                                    <td style="width:147px;" >Unidades de medida:</td>
                                                    <td><asp:CheckBox ID="chkInvUnidadMedidaOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvUnidadMedidaSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvUnidadMedidaDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td>
                                    <asp:Panel ID="pnlTransferencia" runat="server" GroupingText="Transferencias:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblTransferencias" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Crear/modificar:</td>
                                                    <td><asp:CheckBox ID="chkInvTransferenciaOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvTransferenciaSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvTransferenciaDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Aprobar:</td>
                                                    <td><asp:CheckBox ID="chkInvAprobarTransferenciaOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvAprobarTransferenciaSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvAprobarTransferenciaDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td>
                                    <asp:Panel ID="pnlAjuste" runat="server" GroupingText="Ajustes:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblAjustes" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Crear/modificar:</td>
                                                    <td><asp:CheckBox ID="chkInvAjusteOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvAjusteSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvAjusteDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Aprobar:</td>
                                                    <td><asp:CheckBox ID="chkInvAprobarAjusteOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvAprobarAjusteSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvAprobarAjusteDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td>
                                    <asp:Panel ID="pnlCartonesBolsas" runat="server" GroupingText="Cartones y bolsas:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblCartonesBolsas" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Asociar productos:</td>
                                                    <td><asp:CheckBox ID="chkInvProductoCartonBolsaOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvProductoCartonBolsaSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvProductoCartonBolsaDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Requisición:</td>
                                                    <td><asp:CheckBox ID="chkInvRequisicionOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvRequisicionSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvRequisicionDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Existencia:</td>
                                                    <td><asp:CheckBox ID="chkInvExistenciaOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvExistenciaSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvExistenciaDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Panel ID="pnlMateriaPrima" runat="server" GroupingText="Materia prima:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblMateriaPrima" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Asociar articulos:</td>
                                                    <td><asp:CheckBox ID="chkInvArticuloTipoMateriaPrimaOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvArticuloTipoMateriaPrimaSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvArticuloTipoMateriaPrimaDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Requisición:</td>
                                                    <td><asp:CheckBox ID="chkInvMateriaPrimaRequisicionOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvMateriaPrimaRequisicionSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvMateriaPrimaRequisicionDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Traslados:</td>
                                                    <td><asp:CheckBox ID="chkInvMateriaPrimaTrasladosOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvMateriaPrimaTrasladosSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvMateriaPrimaTrasladosDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Recepcion:</td>
                                                    <td><asp:CheckBox ID="chkInvMateriaPrimaRecepcionOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvMateriaPrimaRecepcionSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvMateriaPrimaRecepcionDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td>
                                    <asp:Panel ID="pnlProductoTerminado" runat="server" GroupingText="Producto terminado:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblProductoTerminado" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Estructura:</td>
                                                    <td><asp:CheckBox ID="chkInvProductoTerminadoEstructuraOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvProductoTerminadoEstructuraSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvProductoTerminadoEstructuraDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Movimiento:</td>
                                                    <td><asp:CheckBox ID="chkInvProductoTerminadoMovimientoOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvProductoTerminadoMovimientoSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvProductoTerminadoMovimientoDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Existencia:</td>
                                                    <td><asp:CheckBox ID="chkInvProductoTerminadoExistenciaOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvProductoTerminadoExistenciaSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkInvProductoTerminadoExistenciaDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </Content>
            </ajax:AccordionPane>
            <ajax:AccordionPane ID="acoSHAyCalidad" runat="server" >
                <Header><div style="text-align:center;" >SHA y Calidad</div></Header>
                <Content>
                    <asp:Panel ID="pnlSHAyCalidad" runat="server" BackColor="AliceBlue" Font-Size="11px" >
                        <table >
                            <tr style="vertical-align:top;">
                                <td >
                                    <asp:Panel ID="pnlSGC" runat="server" GroupingText="SGC:" Width="190px" >
                                        <div style="height:208px; ">
                                            <table id="tblSGC" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >SGC:</td>
                                                    <td><asp:CheckBox ID="chkSGCOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Estado de acción:</td>
                                                    <td><asp:CheckBox ID="chkSGCEstadoAccionOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCEstadoAccionSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCEstadoAccionDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Tipo de acción:</td>
                                                    <td><asp:CheckBox ID="chkSGCTipoAccionOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCTipoAccionSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCTipoAccionDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Via de detección:</td>
                                                    <td><asp:CheckBox ID="chkSGCViaDeteccionOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCViaDeteccionSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCViaDeteccionDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Proceso:</td>
                                                    <td><asp:CheckBox ID="chkSGCProcesoOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCProcesoSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCProcesoDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Área de impacto:</td>
                                                    <td><asp:CheckBox ID="chkSGCAreaImpactoOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCAreaImpactoSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCAreaImpactoDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Tipo de PNC:</td>
                                                    <td><asp:CheckBox ID="chkSGCTipoPNCOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCTipoPNCSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCTipoPNCDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Usuario proceso:</td>
                                                    <td><asp:CheckBox ID="chkSGCUsuarioProcesoOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCUsuarioProcesoSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCUsuarioProcesoDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Indicadores:</td>
                                                    <td><asp:CheckBox ID="chkSGCIndicadorOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCIndicadorSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCIndicadorDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td >
                                    <asp:Panel ID="pnlAccion" runat="server" GroupingText="Acciones:" Width="190px" >
                                        <div style="height:208px; ">
                                            <table id="tblAccion" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Acción:</td>
                                                    <td><asp:CheckBox ID="chkSGCAccionOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCAccionSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCAccionDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Seguimiento de acción:</td>
                                                    <td><asp:CheckBox ID="chkSGCSeguimientoAccionOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCSeguimientoAccionSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCSeguimientoAccionDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Cerrar acción:</td>
                                                    <td><asp:CheckBox ID="chkSGCCerrarAccionOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCCerrarAccionSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCCerrarAccionDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Avance acción:</td>
                                                    <td><asp:CheckBox ID="chkSGCAvanceAccionOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCAvanceAccionSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCAvanceAccionDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Acciones para comité:</td>
                                                    <td><asp:CheckBox ID="chkSGCAccionesParaComiteOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCAccionesParaComiteSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCAccionesParaComiteDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td >
                                    <asp:Panel ID="pnlAtributosDeCalidad" runat="server" GroupingText="Atributos de calidad:" Width="190px" >
                                        <div style="height:208px; ">
                                            <table id="tblAtributosDeCalidad" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Registrar:</td>
                                                    <td><asp:CheckBox ID="chkSGCAtributosDeCalidadOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCAtributosDeCalidadSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCAtributosDeCalidadDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Analisis:</td>
                                                    <td><asp:CheckBox ID="chkSGCAnalisisDeAtributosOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCAnalisisDeAtributosSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSGCAnalisisDeAtributosDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </Content>
            </ajax:AccordionPane>
            <ajax:AccordionPane ID="acoRRHH" runat="server" >
                <Header><div style="text-align:center;" >RRHH</div></Header>
                <Content>
                    <asp:Panel ID="pnlRRHH" runat="server" BackColor="AliceBlue" Font-Size="11px" >
                        <table >
                            <tr style="vertical-align:top;">
                                <td >
                                    <asp:Panel ID="pnlAusenciasRRHH" runat="server" GroupingText="Ausencias:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblAusenciasRRHH" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Registro de ausencias:</td>
                                                    <td><asp:CheckBox ID="chkAusenciasRRHHOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkAusenciasRRHHSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkAusenciasRRHHDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Reportes:</td>
                                                    <td><asp:CheckBox ID="chkRRHHReporteOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHReporteSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHReporteDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Horas nocturnas:</td>
                                                    <td><asp:CheckBox ID="chkRRHHHorasNocturnasOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHHorasNocturnasSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHHorasNocturnasDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td >
                                    <asp:Panel ID="pnlTrabajadorRRHH" runat="server" GroupingText="Trabajador:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblTrabajadorRRHH" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Trabajadores:</td>
                                                    <td><asp:CheckBox ID="chkTrabajadorRRHHOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkTrabajadorRRHHSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkTrabajadorRRHHDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Asignar horario:</td>
                                                    <td><asp:CheckBox ID="chkRRHHAsignarHorarioOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHAsignarHorarioSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHAsignarHorarioDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td >
                                    <asp:Panel ID="pnlEvaluacion" runat="server" GroupingText="Evaluacion:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblEvaluacion" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Evaluacion:</td>
                                                    <td><asp:CheckBox ID="chkRRHHEvaluacionOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHEvaluacionSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHEvaluacionDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Nivel:</td>
                                                    <td><asp:CheckBox ID="chkRRHHNivelOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHNivelSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHNivelDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Factor:</td>
                                                    <td><asp:CheckBox ID="chkRRHHFactorOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHFactorSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHFactorDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Periodo:</td>
                                                    <td><asp:CheckBox ID="chkRRHHPeriodoOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHPeriodoSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHPeriodoDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Rango:</td>
                                                    <td><asp:CheckBox ID="chkRRHHRangoOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHRangoSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHRangoDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Cargo:</td>
                                                    <td><asp:CheckBox ID="chkRRHHCargoOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHCargoSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHCargoDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Matriz ideal:</td>
                                                    <td><asp:CheckBox ID="chkRRHHMatrizIdealOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHMatrizIdealSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHMatrizIdealDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                                <td >
                                    <asp:Panel ID="pnlFormacion" runat="server" GroupingText="Formación:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblFormacion" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Formación:</td>
                                                    <td><asp:CheckBox ID="chkRRHHFormacionOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHFormacionSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHFormacionDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Configuración:</td>
                                                    <td><asp:CheckBox ID="chkRRHHFormacionConfiguracionOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHFormacionConfiguracionSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkRRHHFormacionConfiguracionDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </Content>
            </ajax:AccordionPane>
            <ajax:AccordionPane ID="acoMtto" runat="server" >
                <Header><div style="text-align:center;" >Mantenimiento</div></Header>
                <Content>
                    <asp:Panel ID="pnlMantenimiento" runat="server" GroupingText="Mantenimiento:" BackColor="AliceBlue" Font-Size="11px" >
                        <table >
                            <tr style="vertical-align:top;">
                                <td >
                                    <asp:Panel ID="pnlAusenciasMtto" runat="server" GroupingText="Ausencias:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblAusenciasMtto" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Ausencias:</td>
                                                    <td><asp:CheckBox ID="chkAusenciasMttoOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkAusenciasMttoSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkAusenciasMttoDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </Content>
            </ajax:AccordionPane>
            <ajax:AccordionPane ID="acoAdm" runat="server" >
                <Header><div style="text-align:center;" >Administración</div></Header>
                <Content>
                    <asp:Panel ID="pnlAdministracion" runat="server" BackColor="AliceBlue" Font-Size="11px" >
                        <table >
                            <tr style="vertical-align:top;">
                                <td >
                                    <asp:Panel ID="pnlBanco" runat="server" GroupingText="Bancos:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblBanco" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Banco:</td>
                                                    <td><asp:CheckBox ID="chkAdmBancoOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkAdmBancoSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkAdmBancoDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Disponibilidad:</td>
                                                    <td><asp:CheckBox ID="chkAdmDisponibilidadOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkAdmDisponibilidadSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkAdmDisponibilidadDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </Content>
            </ajax:AccordionPane>
            <ajax:AccordionPane ID="acoSistemas" runat="server" >
                <Header><div style="text-align:center;" >Sistemas</div></Header>
                <Content>
                    <asp:Panel ID="pnlSistemas" runat="server" BackColor="AliceBlue" Font-Size="11px" >
                        <table >
                            <tr style="vertical-align:top;">
                                <td >
                                    <asp:Panel ID="pnlSolicitud" runat="server" GroupingText="Solicitudes:" Width="190px" >
                                        <div style="height:188px; ">
                                            <table id="tblSolicitud" runat="server" style="width:178px; border-spacing:0px" >
                                                <tr style="font-weight: bold">
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" >Módulo</td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Open16x16.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Save.ico" alt="Entrar" /></td>
                                                    <td style="border-bottom-width: 1px; border-bottom-style: groove; border-bottom-color: black;" ><img src="../Images/Delete16x16.ico" alt="Entrar" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Solicitud:</td>
                                                    <td><asp:CheckBox ID="chkSisSolicitudOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSisSolicitudSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSisSolicitudDelete" runat="server" /></td>
                                                </tr>
                                                <tr >
                                                    <td style="width:147px;" >Revisión:</td>
                                                    <td><asp:CheckBox ID="chkSisRevisionDeSolicitudOpen" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSisRevisionDeSolicitudSave" runat="server" /></td>
                                                    <td><asp:CheckBox ID="chkSisRevisionDeSolicitudDelete" runat="server" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </Content>
            </ajax:AccordionPane>
        </Panes>
    </ajax:Accordion>
    <table>
        <tr>
            <td >
                
            </td>
        </tr>
        <tr>
            <td>
                
            </td>
        </tr>
        <tr>
            <td>
                
            </td>
        </tr>
        <tr>
            <td>
                
            </td>
        </tr>
        <tr>
            <td>
                
            </td>
        </tr>
        <tr>
            <td>
                
            </td>
        </tr>
        <tr>
            <td>
                
            </td>
        </tr>
    </table>
</asp:Content>

