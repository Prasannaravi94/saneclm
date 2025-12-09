<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BlockSFList.aspx.cs" Inherits="MasterFiles_BlockSFList" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Blocked - Fieldforce List</title>

    <style type="text/css">
        .Max-width {
            width: max-content;
            display: block;
        }

        .blink_me {
            -webkit-animation-name: blinker;
            -webkit-animation-duration: 1s;
            -webkit-animation-timing-function: linear;
            -webkit-animation-iteration-count: infinite;
            -moz-animation-name: blinker;
            -moz-animation-duration: 1s;
            -moz-animation-timing-function: linear;
            -moz-animation-iteration-count: infinite;
            animation-name: blinker;
            animation-duration: 1s;
            animation-timing-function: linear;
            animation-iteration-count: infinite;
        }

        @-moz-keyframes blinker {
            0% {
                opacity: 1.0;
            }

            50% {
                opacity: 0.0;
            }

            100% {
                opacity: 1.0;
            }
        }

        @-webkit-keyframes blinker {
            0% {
                opacity: 1.0;
            }

            50% {
                opacity: 0.0;
            }

            100% {
                opacity: 1.0;
            }
        }

        @keyframes blinker {
            0% {
                opacity: 1.0;
            }

            50% {
                opacity: 0.0;
            }

            100% {
                opacity: 1.0;
            }
        }

        .blink {
            animation: blink-animation 1s steps(5, start) infinite;
            -webkit-animation: blink-animation 1s steps(5, start) infinite;
        }

        @keyframes blink-animation {
            to {
                visibility: hidden;
            }
        }

        @-webkit-keyframes blink-animation {
            to {
                visibility: hidden;
            }
        }
    </style>
     <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
 <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <link href="../../assets/css/select2.min.css" rel="stylesheet" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <ucl:Menu ID="menu1" runat="server" />

            <div class="container home-section-main-body position-relative clearfix">
                <br />
                <div class="row justify-content-center ">
                    <div class="col-lg-11">
                        <h2 class="text-center">Blocked - Fieldforce List</h2>
                        <div class="designation-reactivation-table-area clearfix">
                            <div class="display-name-heading clearfix">
                                <div class="row clearfix">
                                    <div class="col-lg-3">
                                        <asp:Label ID="SearchBy" runat="server" Text="SearchBy" CssClass="label"></asp:Label>
                                        <asp:DropDownList ID="ddlFields" runat="server" CssClass="custom-select2 nice-select"
                                            AutoPostBack="true" OnSelectedIndexChanged="ddlFields_SelectedIndexChanged">
                                            <asp:ListItem Selected="true" Value="">---Select---</asp:ListItem>
                                            <asp:ListItem Value="UsrDfd_UserName">User Name</asp:ListItem>
                                            <asp:ListItem Value="Sf_Name">FieldForce Name</asp:ListItem>
                                            <asp:ListItem Value="Sf_HQ">HQ</asp:ListItem>
                                            <asp:ListItem Value="sf_emp_id">Employee Id</asp:ListItem>
                                            <%--<asp:ListItem Value="StateName">State</asp:ListItem>--%>
                                            <asp:ListItem Value="Designation_Name">Designation</asp:ListItem>
                                        </asp:DropDownList>

                                    </div>

                                    <div class="col-lg-2">
                                        <div class="single-des clearfix" style="padding-top: 19px;">
                                            <asp:TextBox ID="txtsearch" runat="server" Width="100%" CssClass="input"></asp:TextBox>
                                        </div>
                                        <div style="margin-top: -20px;">
                                            <asp:DropDownList ID="ddlSrc" runat="server" Visible="false" OnSelectedIndexChanged="ddlSrc_SelectedIndexChanged"
                                                CssClass="nice-select" TabIndex="4">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-lg-1" style="padding-top: 19px; padding-left: 0px">
                                        <asp:Button ID="btnSearch" OnClick="btnSearch_Click" runat="server" Text="Go" Width="50px"
                                            CssClass="savebutton" Visible="false"></asp:Button>
                                    </div>
                                    <%--    <div class="col-lg-1">
                                    </div>
                                    <div class="col-lg-4">
                                      <asp:Label ID="lblFieldForceType" runat="server" Text="Filter by" CssClass="label"></asp:Label>
                                        <asp:DropDownList ID="ddlFieldForceType" runat="server"
                                            TabIndex="1" CssClass="nice-select"
                                            Font-Bold="False">   
                                            <asp:ListItem Text="Vacant Id's" Value="R"></asp:ListItem>
                                            <asp:ListItem Text="Hold Id's" Value="H"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="col-lg-1" style="padding-top: 19px; padding-left: 0px">
                                       <asp:Button ID="Button1" OnClick="btnSearch_Click" TabIndex="2" runat="server"
                                            Text="Go" Width="50px" CssClass="savebutton"></asp:Button>
                                    </div>--%>
                                </div>
                            </div>

                        </div>

                        <br />
                        <br />
                        <table width="100%" align="center">
                            <tbody>
                                <tr>
                                    <%--<td style="width: 20%" />--%>
                                    <td colspan="2" align="center">
                                        <asp:DataList ID="dlAlpha" RepeatDirection="Horizontal" OnItemCommand="dlAlpha_ItemCommand"
                                            runat="server"  HorizontalAlign="center">
                                            <SeparatorTemplate>
                                            </SeparatorTemplate>
                                            <ItemTemplate>
                                                  <asp:LinkButton ID="lnkbtnAlpha" runat="server"  Font-Size="15px"  CommandArgument='<%#bind("sf_name") %>'
                                                    Text='<%#bind("sf_name") %>'>
                                                </asp:LinkButton>
                                              
                                            </ItemTemplate>
                                        </asp:DataList>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                        <br />
                        <div class="display-table clearfix">
                            <div class="table-responsive" style="scrollbar-width: thin;">
                                <asp:GridView ID="grdSalesForce" runat="server" Width="100%" HorizontalAlign="Center" EmptyDataText="No Records Found"
                                    AutoGenerateColumns="false" AllowPaging="True" PageSize="15" OnRowCommand="grdSalesForce_RowCommand"
                                    OnPageIndexChanging="grdSalesForce_PageIndexChanging" GridLines="None" CssClass="table"
                                    PagerStyle-CssClass="gridview1">
                                    <Columns>
                                        <asp:TemplateField HeaderText="#">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sf_Code" Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSF_Code" runat="server" Text='<%#   Bind("SF_Code") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="FieldForce Name" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblsfName" runat="server" Text='<%# Bind("Sf_Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="HQ" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblHq" runat="server" Text='<%# Bind("Sf_HQ") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Designation" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDes" runat="server" Text='<%# Bind("sf_Designation_Short_Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="State" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSt" runat="server" Text='<%# Bind("StateName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Reporting To" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblrep" runat="server" Text='<%# Bind("Reporting_To_SF") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Reason for Block" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblReason" runat="server" Text='<%# Bind("sf_BlkReason") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--<asp:TemplateField HeaderText="Activate">
                                <ControlStyle ForeColor="DarkBlue" Font-Size="XX-Small" Font-Names="Verdana" Font-Bold="True"></ControlStyle>
                                <ItemTemplate>
                                    <asp:LinkButton ID="LnkAct" runat="server" CommandArgument='<%# Eval("SF_Code") %>'
                                        CommandName="Activate" OnClientClick="return confirm('Do you want to Activate the Saleforce');">Activate</asp:LinkButton> 
                                </ItemTemplate>
                            </asp:TemplateField>--%>
                                        <asp:HyperLinkField HeaderText="Activate" Text="Activate" DataNavigateUrlFormatString="~/MasterFiles/SalesForce.aspx?sfcode={0}&amp;sfreason={1}"
                                            DataNavigateUrlFields="SF_Code,sf_BlkReason"></asp:HyperLinkField>
                                        <asp:HyperLinkField HeaderText="Vacant" Text="To Vacant" DataNavigateUrlFormatString="~/MasterFiles/SalesForce.aspx?sfcode={0}&amp;Reporting_To_SF={1}" ControlStyle-CssClass="Max-width"
                                            DataNavigateUrlFields="SF_Code,Reporting_To_SF"></asp:HyperLinkField>

                                    </Columns>
                                    <EmptyDataRowStyle CssClass="no-result-area" />
                                </asp:GridView>
                            </div>
                        </div>

                        <div class="display-table clearfix">
                            <div class="table-responsive" style="scrollbar-width: thin;">
                                <asp:GridView ID="GridView1" runat="server" Width="100%" HorizontalAlign="Center" OnRowDataBound="GridView1_Rowdatabound"
                                    AutoGenerateColumns="false" PageSize="10" EmptyDataText="No Records Found"
                                    GridLines="None" CssClass="table" PagerStyle-CssClass="gridview1">
                                    <Columns>
                                        <asp:TemplateField HeaderText="#">

                                            <ItemTemplate>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sf_Code" Visible="false">
                                            <ItemTemplate>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="User Name" Visible="false"
                                            HeaderStyle-ForeColor="white">

                                            <ItemTemplate>
                                                <%--<asp:Label ID="lblUsrName" runat="server" Text='<%# Bind("Sf_UserName") %>'></asp:Label>--%>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="FieldForce Name" HeaderStyle-Width="300px" ItemStyle-ForeColor="Red" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblsfName2" runat="server" CssClass="blink_me" Text='<%# Bind("search") %>'></asp:Label></a>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Designation" HeaderStyle-Width="80px" ItemStyle-ForeColor="Red" ItemStyle-HorizontalAlign="Center">

                                            <%--<ItemTemplate>
                                            <asp:Label ID="lblDesiName2" runat="server" CssClass="blink_me" Text='<%# Bind("search2") %>'></asp:Label>
                                        </ItemTemplate>--%>
                                        
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="HQ" ItemStyle-ForeColor="Red" ItemStyle-HorizontalAlign="Center">

                                            <%--<ItemTemplate>
                                            <asp:Label ID="lblHQ2" runat="server" CssClass="blink_me" Text='<%# Bind("search3") %>'></asp:Label>
                                        </ItemTemplate>--%>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="State" ItemStyle-ForeColor="Red" ItemStyle-HorizontalAlign="Center">
                                            <%--   <ItemTemplate>
                                            <asp:Label ID="lblstateName2" runat="server" CssClass="blink_me" Text='<%# Bind("search4") %>'></asp:Label>
                                        </ItemTemplate>--%>
                                        
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Activate" ItemStyle-ForeColor="Red" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblactivate" runat="server" CssClass="blink_me" Text='<%# Bind("search2") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Vacant" ItemStyle-ForeColor="Red" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:Label ID="lblvacant" runat="server" CssClass="blink_me" Text='<%# Bind("search3") %>'></asp:Label>
                                            </ItemTemplate>

                                        </asp:TemplateField>


                                    </Columns>
                                    <EmptyDataRowStyle CssClass="no-result-area" />
                                </asp:GridView>
                            </div>
                        </div>

                    </div>
                    <asp:Button ID="btnBack" runat="server" CssClass="backbutton" Text="Back" OnClick="btnBack_Click" />
                </div>

            </div>

            <br />
            <br />
            <div class="loading" align="center">
                Loading. Please wait.<br />
                <br />
                <img src="../Images/loader.gif" alt="" />
            </div>
        </div>
        <script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js"></script>
    </form>
</body>
</html>
