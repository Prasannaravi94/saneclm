<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="DDProductBrand_Detail.aspx.cs"
    Inherits="MasterFiles_DDProductBrand_Detail" EnableEventValidation="false" EnableViewState="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/UserControl/MenuUserControl_TP.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%--<link type="text/css" rel="stylesheet" href="../../css/style.css" />--%>
    <link href="//maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css" rel="stylesheet" />
    <link href="//cdn.datatables.net/1.10.16/css/dataTables.bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <link href="/assets/css/select2.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
   
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div id="Divid" runat="server">
    </div>
    <asp:ScriptManager ID="ScriptManager1" runat="server" LoadScriptsBeforeUI="true"   EnablePageMethods="true">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="upSaleBifurcation" runat="server">
        <ContentTemplate>
            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">
                        <h2 class="text-center">Brandwise analysis</h2>
                        <center>
                            <table>
                                <tr>
                                    <td align="center" style="color: #8A2EE6; font-family: Verdana; font-weight: bold; text-transform: capitalize; font-size: 14px; text-align: center;">
                                        <asp:Label ID="lblHead" runat="server" Text="" Font-Underline="True" Font-Bold="True"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                            <br />
                        </center>
                        <center>
                            <%--<table>
                                <tr>
                                    <td align="left">
                                        <asp:Label ID="lblFieldForceName" runat="server" Text="FieldForce Name " SkinID="lblMand"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlFieldForce" runat="server" CssClass="selectpicker" data-live-search="true">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" class="stylespc">
                                        <asp:Label ID="lblFMonth" runat="server" SkinID="lblMand" Text="Month"></asp:Label>
                                    </td>
                                    <td align="left">
                                        <asp:DropDownList ID="ddlFMonth" runat="server" SkinID="ddlRequired" CssClass="ddl">
                                            <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
                                            <asp:ListItem Value="1" Text="Jan"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="Feb"></asp:ListItem>
                                            <asp:ListItem Value="3" Text="Mar"></asp:ListItem>
                                            <asp:ListItem Value="4" Text="Apr"></asp:ListItem>
                                            <asp:ListItem Value="5" Text="May"></asp:ListItem>
                                            <asp:ListItem Value="6" Text="Jun"></asp:ListItem>
                                            <asp:ListItem Value="7" Text="Jul"></asp:ListItem>
                                            <asp:ListItem Value="8" Text="Aug"></asp:ListItem>
                                            <asp:ListItem Value="9" Text="Sep"></asp:ListItem>
                                            <asp:ListItem Value="10" Text="Oct"></asp:ListItem>
                                            <asp:ListItem Value="11" Text="Nov"></asp:ListItem>
                                            <asp:ListItem Value="12" Text="Dec"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:Label ID="lblFYear" runat="server" SkinID="lblMand" Text="Year" Width="60"></asp:Label>
                                        <asp:DropDownList ID="ddlFYear" runat="server" SkinID="ddlRequired" CssClass="ddl"
                                            Width="60">
                                            <asp:ListItem Selected="True" Value="0" Text="---Select---"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <br />
                                    </td>
                                </tr>
                                <tr style="display: none">
                                    <td align="left" class="stylespc">
                                        <asp:Label ID="lblBasedOn" runat="server" Text="Based-On:"></asp:Label>
                                    </td>
                                    <td align="left">
                                        <asp:RadioButtonList ID="rblBasedOn" Style="font-size: 18px;" runat="server" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="1" Text="Product-wise &nbsp;&nbsp;&nbsp;"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="Brand-wise" Selected="True"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4" align="center">
                                        <asp:Button ID="btnGo" runat="server" Text="Go" Width="30px" Height="25px" CssClass="BUTTON" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <br />
                                    </td>
                                </tr>
                            </table>--%>
                            <div class="designation-area clearfix">
                                <div class="single-des clearfix">
                                    <asp:Label ID="lblFilter" runat="server" Text="Filed Force Name" CssClass="label"></asp:Label>
                                    <asp:DropDownList ID="ddlFieldForce" runat="server" CssClass="custom-select2 nice-select" Width="100%"
                                       >
                                    </asp:DropDownList>
                                    <asp:DropDownList ID="ddlSF" runat="server" Visible="false" CssClass="nice-select"></asp:DropDownList>
                                    <img src="../../Images/loading/loading19.gif" style="display: none;" id="loaderSearch" />
                                    <span id="SPl"
                                        style="color: Red; font-weight: bold; display: none; width: 200px">Please Wait....</span>
                                </div>
                           
                                <div class="single-des clearfix">
                                    <div style="float: left; width: 45%">
                                        <asp:Label ID="lblFrmMoth" runat="server" Text="Month" CssClass="label"></asp:Label>
                                        <asp:DropDownList ID="ddlFMonth" runat="server" CssClass="nice-select">
                                            <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
                                            <asp:ListItem Value="1" Text="Jan"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="Feb"></asp:ListItem>
                                            <asp:ListItem Value="3" Text="Mar"></asp:ListItem>
                                            <asp:ListItem Value="4" Text="Apr"></asp:ListItem>
                                            <asp:ListItem Value="5" Text="May"></asp:ListItem>
                                            <asp:ListItem Value="6" Text="Jun"></asp:ListItem>
                                            <asp:ListItem Value="7" Text="Jul"></asp:ListItem>
                                            <asp:ListItem Value="8" Text="Aug"></asp:ListItem>
                                            <asp:ListItem Value="9" Text="Sep"></asp:ListItem>
                                            <asp:ListItem Value="10" Text="Oct"></asp:ListItem>
                                            <asp:ListItem Value="11" Text="Nov"></asp:ListItem>
                                            <asp:ListItem Value="12" Text="Dec"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                    <div style="float: right; width: 45%">
                                        <asp:Label ID="Label2" runat="server" CssClass="label" Text="Year"></asp:Label>
                                        <asp:DropDownList ID="ddlFYear" runat="server" CssClass="nice-select">
                                            <asp:ListItem Selected="True" Value="0" Text="---Select---"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RadioButtonList ID="rblBasedOn" Style="font-size: 18px;" runat="server" RepeatDirection="Horizontal" visible="false">
                                            <asp:ListItem Value="1" Text="Product-wise &nbsp;&nbsp;&nbsp;"></asp:ListItem>
                                            <asp:ListItem Value="2" Text="Brand-wise" Selected="True"></asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                            </div>
                        </center>
                        <div class="w-100 designation-submit-button text-center clearfix">
                        <br />
                        <asp:Button ID="btnGo" runat="server" Text="View" CssClass="savebutton"/>
                    </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnGo" />
        </Triggers>
    </asp:UpdatePanel>
    <script type="text/javascript" src="//code.jquery.com/jquery-1.12.4.js"></script>
    <script type="text/javascript" src="//cdn.datatables.net/1.10.16/js/jquery.dataTables.min.js"></script>
    <script type="text/javascript" src="//cdn.datatables.net/1.10.16/js/dataTables.bootstrap.min.js"></script>
    <script type="text/javascript" src="//maxcdn.bootstrapcdn.com/bootstrap/3.3.2/js/bootstrap.min.js"></script>
    <script type="text/javascript" src="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/js/bootstrap-select.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#<%=btnGo.ClientID %>').click(function () {
                var sf_Code = $('#<%=ddlFieldForce.ClientID%> :selected').val();
                var sf_Name = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                var FYear = $('#<%=ddlFYear.ClientID%> :selected').text();
                var FMonth = $('#<%=ddlFMonth.ClientID%> :selected').text();

                var Year1 = $('#<%=ddlFYear.ClientID%> :selected').val();
                var Month1 = $('#<%=ddlFMonth.ClientID%> :selected').val();

                var mode = $('#<%=rblBasedOn.ClientID%> :checked').val();

                if (sf_Name == "--Select--") { alert("Select FieldForce Name"); $('#ddlFieldForce').focus(); return false; }
                if (FMonth == "---Select---") { alert("Select From Month."); $('#ddlFrmMonth').focus(); return false; }
                if (FYear == "---Select---") { alert("Select From Year."); $('#ddlFrmYear').focus(); return false; }

                showModalPopUp(sf_Code, sf_Name, Month1, Year1, mode);
            });
        });

        var popUpObj;
        function showModalPopUp(hdnSf_Code, hdnSf_Name, fmon, fyr, mode) {
            popUpObj = window.open("rptDDProductBrand_Detail.aspx?Sf_Code=" + hdnSf_Code + "&Sf_Name=" + hdnSf_Name + "&Frm_Month=" + fmon + "&Frm_year=" + fyr + "&mode=" + mode
                       //"ModalPopUp",
                       //"toolbar=no," +
                       //"scrollbars=yes," +
                       //"location=no," +
                       //"statusbar=no," +
                       //"menubar=no," +
                       //"addressbar=no," +
                       //"resizable=yes," +
                       //"width=800," +
                       //"height=600," +
                       //"left = 0," +
                       //"top=0"
                       );
            popUpObj.focus();

            $(popUpObj.document.body).ready(function () {
                var ImgSrc = "https://zippy.gfycat.com/GlitteringUnfitIndianhare.gif"
                $(popUpObj.document.body).append('<div><p style="color:blue;margin-top:10%;margin-left:40%;">Loading Please Wait....</p></div><div class="preload"> <img src="' + ImgSrc + '"  style="width:310px;height:300px;position:fixed;top:20%;left:30%;"  alt="" /></div>');
            });
        }
    </script>
    <script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
     <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
</asp:Content>

