<%@ Page Language="C#" AutoEventWireup="true" CodeFile="StockandSalesStatement.aspx.cs" Inherits="MasterFiles_Reports_StockandSalesStatement" %>

<%@ Register Src="~/UserControl/pnlMenu.ascx" TagName="Menu3" TagPrefix="ucl" %>
<%@ Register Src ="~/UserControl/MenuUserControl.ascx" TagName ="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <script src="../../JsFiles/common_form_1.js" type="text/javascript"></script>
    <link type="text/css" rel="stylesheet" href="../../css/common_form_1.css" />
    <title>SS Entry - Stockistwise</title>
      
    </style>
    <link href="../../assets/css/select2.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
</head>
<body style="overflow-x:scroll">
    <form id="form1" runat="server">
        <div>
             <div id="Divid" runat="server"></div>
            <div class="home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-10">
                        <br />
                        <h2 class="text-center" id="hHeading" runat="server"></h2>

                        <div class="designation-area clearfix">
                          
                           
                            <div class="single-des clearfix">
                                <div style="float: left; width: 31%">
                                    <asp:Label ID="lblFF" runat="server" CssClass="label">FieldForce Name</asp:Label>
                                    <asp:DropDownList ID="ddlFieldForce" runat="server" CssClass="custom-select2 nice-select" AutoPostBack="True"
                                                      OnSelectedIndexChanged="ddlFieldForce_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    <asp:DropDownList ID="ddlSF" runat="server" CssClass="custom-select2 nice-select" Visible="false"></asp:DropDownList>
                                    <asp:HiddenField ID="hdiv" runat="server" />
                                    <asp:HiddenField ID="hsf" runat="server" />
                                    <asp:HiddenField ID="hsf_name" runat="server" />
                                </div>
                                    <div style="float: left; width: 32%">
                                        <asp:Label ID="lblstk" runat="server" CssClass="label">Stockist Name</asp:Label>
                                        <asp:DropDownList ID="ddlstk" runat="server" CssClass="custom-select2 nice-select">
                                        </asp:DropDownList>
                                    </div>
                                    <div style="float: left; width: 18%">
                                        <asp:Label ID="lblFMonth" runat="server" CssClass="label" Text="From Month"></asp:Label>
                                        <asp:DropDownList ID="ddlFMonth" runat="server" CssClass="nice-select">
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
                                    <div style="float: right; width: 18%">
                                        <asp:Label ID="lblFYear" runat="server" CssClass="label" Text="From Year"></asp:Label>
                                        <asp:DropDownList ID="ddlFYear" runat="server" CssClass="nice-select">
                                        </asp:DropDownList>
                                    </div>
                                <div>&nbsp;</div>
                                </div>
                            <div class="w-100 designation-submit-button text-center clearfix">
                                <asp:label id="lbldsp" runat="server" forecolor="red"></asp:label><br />
                                <asp:Button ID="btnGo" runat="server" Text="View" CssClass="savebutton" OnClientClick="return showresult()" />
                                <asp:Button ID="btnclear" runat="server" Text="Clear" CssClass="savebutton" OnClick="btnclear_OnClick" />
                              
                            </div>
                        </div>
                    </div>
                </div>
                
        
            <script language="javascript">
                function showresult() {
                var fld = document.getElementById('<%=ddlFieldForce.ClientID%>').value;
                if (fld == '' || fld == '0' || fld == '-1')
                {
                    alert('Select the fieldforce Name')
                    document.getElementById('<%=ddlFieldForce.ClientID%>').focus();
                    return false;
                }
                var stk = document.getElementById('<%=ddlstk.ClientID%>').value;
                if (stk == '' || stk == '0' || stk == '-1') {
                    alert('Select the Stockist Name')
                    document.getElementById('<%=ddlstk.ClientID%>').focus();
                    return false;
                    }
                var mon = document.getElementById('<%=ddlFMonth.ClientID%>').value;
                if (mon == '' || mon == '0' || mon == '-1') {
                    alert('Select the Month')
                    document.getElementById('<%=ddlFMonth.ClientID%>').focus();
                    return false;
                }
                var yr = document.getElementById('<%=ddlFYear.ClientID%>').value;
                if (yr == '' || yr == '0' || yr == '-1') {
                    alert('Select the Year')
                    document.getElementById('<%=ddlFYear.ClientID%>').focus();
                    return false;
                    }
                
                var tURL = 'StockandSalesStatementView.aspx?fld=' + fld + '&stk=' + stk + '&mon=' + mon + '&yr=' + yr
                var x = screen.width;
                var y = screen.height;
                x = x - 250;
                y = y - 200;
                newsarticle = eval('window.open (tURL,"Result","location=no,memubar=no,Height=' + y + ',Width=' + x + ',resizable=no,scrollbars=yes,titlebar=no,toolbar=no,Left=0,top=0")');
                newsarticle.focus();
                return false;
            }
</script>
       
    </form>
</body>
</html>
