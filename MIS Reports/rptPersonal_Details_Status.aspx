<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rptPersonal_Details_Status.aspx.cs"
    Inherits="MIS_Reports_rptPersonal_Details_Status" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">

    <link type="text/css" rel="stylesheet" href="../../css/repstyle.css" />
    <script src="../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <script src="../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>


    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <title runat="server">Employee Personal Detail Status</title>
    <meta name="description" content="" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="shortcut icon" type="image/png" href="../assets/images/logo.png" />
    <link href="https://fonts.googleapis.com/css?family=Roboto:300,400,500,700,900&display=swap"
        rel="stylesheet" />
    <link rel="stylesheet" href="../../assets/css/font-awesome.min.css" />
    <link rel="stylesheet" href="../../assets/css/nice-select.css" />
    <link rel="stylesheet" href="../../assets/css/bootstrap.min.css" />
    <link rel="stylesheet" href="../../assets/css/style.css" />
    <link rel="stylesheet" href="../../assets/css/responsive.css" />
    <!--[if IE]><script src="http://html5shiv.googlecode.com/svn/trunk/html5.js"></script><![endif]-->

    <script src="../../assets/js/jQuery.min.js"></script>
    <script src="../../assets/js/popper.min.js"></script>
    <script src="../../assets/js/bootstrap.min.js"></script>
    <script src="../../assets/js/jquery.nice-select.min.js"></script>
    <script src="../../assets/js/main.js"></script>





    <script language="Javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>
    <script type="text/javascript">
        $(function () {
            $('#btnExcel').click(function () {
                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnl').html())
                location.href = url
                return false
            })
        })
    </script>
    <style type="text/css">
        .rptCellBorder {
            border: 1px solid;
            border-color: #999999;
        }

        .remove {
            text-decoration: none;
        }

        .box {
            background: #F3F6ED;
            border: 3px solid #7E8D29;
            border-radius: 8px;
        }

        .box1 {
            border: 2px solid #d1e2ea;
            border-radius: 8px;
            padding: 20px;
        }

        /*.label {
            width: 200px;
            display: inline-block;
            text-align: left;
            color: #f46b42;
        }*/

        .textbox1 {
            width: 200px;
            display: inline-block;
            text-align: left;
        }

        .break {
            height: 10px;
        }

        .mGrid {
            width: 100%;
            background-color: white;
            margin: 5px 0 10px 0;
            border: solid 1px black;
            border-collapse: collapse;
        }

            .mGrid td {
                padding: 2px;
                border: solid 1px black;
                color: black;
                border-color: black;
                border-left: solid 1px black;
            }

            .mGrid th {
                padding: 4px 2px;
                color: White;
                background-color: #0097AC;
                border-color: black;
                border-left: solid 1px black;
                font-weight: bold;
                font-size: 11px;
                font-family: Calibri;
            }

            .mGrid .pgr {
                background: white;
            }

                .mGrid .pgr table {
                    margin: 5px 0;
                }

                .mGrid .pgr td {
                    border-width: 0;
                    padding: 0 6px;
                    border-left: solid 1px black;
                    font-weight: bold;
                    color: black;
                    line-height: 12px;
                }

                .mGrid .pgr a {
                    color: black;
                    text-decoration: none;
                }

                    .mGrid .pgr a:hover {
                        color: #000;
                        text-decoration: none;
                    }

        .normal {
            background-color: white;
        }

        .highlight {
            background-color: white;
        }

        .div_fixed {
            position: fixed;
            top: 400px;
            right: 5px;
        }

        .grdDoc_View_Column {
            color: White;
            height: 20px;
        }

        .grdDoc_View_Row {
            padding-left: 2pt;
            border: 1px solid;
            border-color: #999999;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Panel ID="pnl" runat="server">
                <center>
                    <br />
                    <table width="100%">
                        <tr>
                            <td></td>

                            <td align="right">
                                <table>
                                    <tr>
                                        <td style="padding-right: 40px">
                                            <asp:LinkButton ID="btnPrint" ToolTip="Print" runat="server" OnClick="btnPrint_Click">
                                                <asp:Image ID="Image1" runat="server" ImageUrl="../../assets/images/Printer.png" ToolTip="Print" Width="35px" Style="border-width: 0px;" />
                                            </asp:LinkButton>
                                            <asp:Label ID="Label1" runat="server" Text="Print" CssClass="label" Font-Size="14px"></asp:Label>
                                            <%-- <asp:Button ID="btnPrint" runat="server" Text="Print" Font-Names="Verdana" Font-Size="10px"
                                            BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                            OnClick="btnPrint_Click" />--%>
                                        </td>
                                        <td style="padding-right: 25px">
                                            <asp:LinkButton ID="btnExcel" ToolTip="Excel" runat="server">
                                                <asp:Image ID="Image2" runat="server" ImageUrl="../../assets/images/Excel.png" ToolTip="Excel" Width="35px" Style="border-width: 0px;" />
                                            </asp:LinkButton>
                                            <asp:Label ID="Label2" runat="server" Text="Excel" CssClass="label" Font-Size="14px"></asp:Label>
                                            <%--  <asp:Button ID="btnExcel" runat="server" Text="Excel" Font-Names="Verdana" Font-Size="10px"
                                            BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px" />--%>
                                        </td>
                                        <td style="padding-right: 50px">
                                            <asp:LinkButton ID="btnClose" ToolTip="Close" runat="server" OnClientClick="RefreshParent();" OnClick="btnClose_Click">
                                                <asp:Image ID="Image4" runat="server" ImageUrl="../../assets/images/Close.png" ToolTip="Close" Width="35px" Style="border-width: 0px;" />
                                            </asp:LinkButton>
                                            <asp:Label ID="Label4" runat="server" Text="Close" CssClass="label" Font-Size="14px"></asp:Label>
                                            <%-- <asp:Button ID="btnClose" runat="server" Text="Close" Font-Names="Verdana" Font-Size="10px"
                                            BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                            OnClientClick="RefreshParent();" OnClick="btnClose_Click" />--%>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                    <br />

                    <div class="container home-section-main-body position-relative clearfix" style="max-width: 1350px;">
                        <div class="row justify-content-center">
                            <div class="col-lg-12">

                                <asp:Label ID="lblHead" Text="Employee Personal Detail Status" CssClass="reportheader"
                                    runat="server"></asp:Label>
                                <br />
                                <br />
                                <asp:Label ID="lblIdRegionName" Text="Filed Force Name :" runat="server" CssClass="reportheader" ForeColor="#696D6E"></asp:Label>
                                <asp:Label ID="lblRegionName" runat="server" CssClass="reportheader" ForeColor="#696D6E"></asp:Label>

                                <br />
                                <br />
                                <center>

                                    <asp:Label ID="lblnorecord" Text="No Personal Detail" runat="server" ForeColor="Red" Font-Bold="true" Visible="false"></asp:Label>
                                </center>
                                <br />

                                <div class="row justify-content-center ">
                                    <div class="col-lg-6 ">


                                        <asp:Panel ID="pnl2" runat="server" CssClass="box1">
                                            <div class="col-lg-1">
                                            </div>
                                            <div class="col-lg-11 ">
                                                <div class="designation-area clearfix" align="left">
                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="Label5" runat="server" CssClass="label" Font-Size="16px" Font-Underline="true" Font-Bold="true" Text="PERSONAL DETAILS"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblEmpl_name" runat="server" CssClass="label" Text="Employee Name" Font-Size="14px">
                                                                </asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtEmpl_name" CssClass="label" runat="server" ForeColor="Red" Font-Size="14px">  </asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblDOJ" runat="server" CssClass="label" Font-Size="14px" Text="DOJ">
                                                                </asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtDOJ" runat="server" CssClass="label" ForeColor="Red" Font-Size="14px"> </asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lablHQ" runat="server" CssClass="label" Font-Size="14px" Text="HQ">
                                                                </asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtHq" runat="server" CssClass="label" ForeColor="Red" Font-Size="14px"> </asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lbldesig" runat="server" CssClass="label" Font-Size="14px" Text="Designation">
                                                                </asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtdesig" runat="server" CssClass="label" ForeColor="Red" Font-Size="14px"> </asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblemp_code" runat="server" CssClass="label" Font-Size="14px" Text="Employee Id">
                                                                </asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtemp_code" runat="server" CssClass="label" ForeColor="Red" Font-Size="14px"> </asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblstate" runat="server" CssClass="label" Font-Size="14px" Text="State">
                                                                </asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtstate" runat="server" CssClass="label" ForeColor="Red" Font-Size="14px"> </asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblperm_addr" runat="server" CssClass="label" Font-Size="14px" Text="Permanent Address">
                                                                </asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtperm_addr" runat="server" CssClass="label" ForeColor="Red" Font-Size="14px">  </asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblpres_addr" runat="server" CssClass="label" Font-Size="14px" Text="Present Address">
                                                                </asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtpres_addr" runat="server" CssClass="label" ForeColor="Red" Font-Size="14px">  </asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblDOB" runat="server" CssClass="label" Font-Size="14px" Text="DOB"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtDOB" runat="server" CssClass="label" ForeColor="Red" Font-Size="14px"> </asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <%--  <div class="single-des clearfix">
                                                    <div class="row ">
                                                        <div class="col-lg-5">
                                                           <asp:Label ID="lblDOW" runat="server" CssClass="label" Text="DOW :"></asp:Label>
                                                        </div>
                                                        <div class="col-lg-2" style="font-size: 14px">
                                                        </div>
                                                        <div class="col-lg-6">
                                                           <asp:Label ID="txtDOW" runat="server" CssClass="textbox1"> </asp:Label>
                                                        </div>
                                                    </div>
                                                </div>--%>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblemail" runat="server" CssClass="label" Font-Size="14px" Text="Email ID"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtemail" runat="server" TabIndex="5" CssClass="label" ForeColor="Red" Font-Size="14px"
                                                                    ToolTip="Enter Email ID"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblmob_no" runat="server" CssClass="label" Font-Size="14px" Text="Mobile No"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtmob_no" runat="server" TabIndex="6" CssClass="label" ForeColor="Red" Font-Size="14px"
                                                                    ToolTip="Enter Mobile No"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblResi_No" runat="server" CssClass="label" Font-Size="14px" Text="Residential No"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtResi_No" TabIndex="7" ToolTip="Enter Residential No" CssClass="label" ForeColor="Red" Font-Size="14px"
                                                                    runat="server"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblemerg_contact" runat="server" CssClass="label" Font-Size="14px" Text="Emergency Contact No"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtemerg_contact" runat="server" TabIndex="8" ToolTip="Enter Emergency Contact No"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                     <%-----------------------------------------------------------------------%>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblpanno" runat="server" CssClass="label" Font-Size="14px" Text="Pancard No"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtpanno" runat="server" TabIndex="8" ToolTip="Enter Pancard No"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblaadharno" runat="server" CssClass="label" Font-Size="14px" Text="Aadhar Card No"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtaadharno" runat="server" TabIndex="8" ToolTip="Enter Aadhar No"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblbankacno" runat="server" CssClass="label" Font-Size="14px" Text="Bank Account No"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtbankacno" runat="server" TabIndex="8" ToolTip="Enter Current Bank Account No"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblbankname" runat="server" CssClass="label" Font-Size="14px" Text="Bank Name"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtbankname" runat="server" TabIndex="8" ToolTip="Enter Bank Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblifsccode" runat="server" CssClass="label" Font-Size="14px" Text="IFSC Code"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtifsccode" runat="server" TabIndex="8" ToolTip="Enter IFSC Code"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblbranchname" runat="server" CssClass="label" Font-Size="14px" Text="Name of the Branch"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtbranchname" runat="server" TabIndex="8" ToolTip="Enter Name of the Branch"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblgender" runat="server" CssClass="label" Font-Size="14px" Text="Gender"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtgender" runat="server" TabIndex="8" ToolTip="Enter Gender"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblReligion" runat="server" CssClass="label" Font-Size="14px" Text="Religion"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtReligion" runat="server" TabIndex="8" ToolTip="Enter Religion"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblMaritalStatus" runat="server" CssClass="label" Font-Size="14px" Text="Marital Status"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtMaritalStatus" runat="server" TabIndex="8" ToolTip="Enter Marital Status"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblBloodgroup" runat="server" CssClass="label" Font-Size="14px" Text="Blood Group"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtbloodgroup" runat="server" TabIndex="8" ToolTip="Enter Blood Group"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblmothertongue" runat="server" CssClass="label" Font-Size="14px" Text="Mother Tongue"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtmothertongue" runat="server" TabIndex="8" ToolTip="Enter Mother Tongue"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                      <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblLangKnown" runat="server" CssClass="label" Font-Size="14px" Text="Languages Known"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtLangKnown1" runat="server" TabIndex="8" ToolTip="Enter Languages Known1"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                                <br />
                                                                 <asp:Label ID="txtLangKnown2" runat="server" TabIndex="8" ToolTip="Enter Languages Known1"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                                <br />
                                                                  <asp:Label ID="txtLangKnown3" runat="server" TabIndex="8" ToolTip="Enter Languages Known"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <br />
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="Label3" runat="server" CssClass="label" Font-Size="16px" Font-Underline="true" Font-Bold="true" Text="FAMILY DETAILS"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                   
                                                    <%--------------------------------------------------------------------------%>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblfathersname" runat="server" CssClass="label" Font-Size="14px" Text="Father's Name"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtfathersname" runat="server" TabIndex="8" ToolTip="Enter Father's Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblfathersage" runat="server" CssClass="label" Font-Size="14px" Text="Father's Age"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtfathersage" runat="server" TabIndex="8" ToolTip="Enter Father's Age"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblfathersdob" runat="server" CssClass="label" Font-Size="14px" Text="Father's DOB"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtfathersdob" runat="server" TabIndex="8" ToolTip="Enter Father's DOB"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblfathersoccupation" runat="server" CssClass="label" Font-Size="14px" Text="Father's Occupation"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtfathersoccupation" runat="server" TabIndex="8" ToolTip="Enter Father's Occupation"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblMothersname" runat="server" CssClass="label" Font-Size="14px" Text="Mother's Name"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtMothersname" runat="server" TabIndex="8" ToolTip="Enter Mother's Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblMothersage" runat="server" CssClass="label" Font-Size="14px" Text="Mother's Age"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtmothersage" runat="server" TabIndex="8" ToolTip="Enter Mother's Age"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblmothersdob" runat="server" CssClass="label" Font-Size="14px" Text="Mother's DOB"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtmothersdob" runat="server" TabIndex="8" ToolTip="Enter Mother's DOB"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblmothersoccu" runat="server" CssClass="label" Font-Size="14px" Text="Mother's Occupation"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtmothersoccu" runat="server" TabIndex="8" ToolTip="Enter Mother's Occupation"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <%--///////////////////--%>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblSpousename" runat="server" CssClass="label" Font-Size="14px" Text="Spouse Name"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtSpousename" runat="server" TabIndex="8" ToolTip="Enter Spouse Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblSpouseage" runat="server" CssClass="label" Font-Size="14px" Text="Spouse Age"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtSpouseage" runat="server" TabIndex="8" ToolTip="Enter Spouse Age"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblSpousedob" runat="server" CssClass="label" Font-Size="14px" Text="Spouse DOB"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtSpousedob" runat="server" TabIndex="8" ToolTip="Enter Spouse DOB"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblSpouseoccu" runat="server" CssClass="label" Font-Size="14px" Text="Spouse Occupation"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtSpouseocc" runat="server" TabIndex="8" ToolTip="Enter Spouse Occupation"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <%--//////////////////--%>
                                                     
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblchild1name" runat="server" CssClass="label" Font-Size="14px" Text="Child: 1 Name"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtchild1name" runat="server" TabIndex="8" ToolTip="Enter Child: 1 Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblchild1age" runat="server" CssClass="label" Font-Size="14px" Text="Child: 1 Age"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtchild1age" runat="server" TabIndex="8" ToolTip="Enter Child: 1 Age"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblchild1dob" runat="server" CssClass="label" Font-Size="14px" Text="Child: 1 DOB"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtchild1dob" runat="server" TabIndex="8" ToolTip="Enter Child: 1 DOB"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblchild1occu" runat="server" CssClass="label" Font-Size="14px" Text="Child: 1 Occupation"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtchild1occu" runat="server" TabIndex="8" ToolTip="Enter Child: 1 Occupation"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <%--//////////////////--%>
                                                      
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblchild2name" runat="server" CssClass="label" Font-Size="14px" Text="Child: 2 Name"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtchild2name" runat="server" TabIndex="8" ToolTip="Enter Child: 2 Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblchild2age" runat="server" CssClass="label" Font-Size="14px" Text="Child: 2 Age"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtchild2age" runat="server" TabIndex="8" ToolTip="Enter Child: 2 Age"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblchild2dob" runat="server" CssClass="label" Font-Size="14px" Text="Child: 2 DOB"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtchild2dob" runat="server" TabIndex="8" ToolTip="Enter Child: 2 DOB"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblchild2occu" runat="server" CssClass="label" Font-Size="14px" Text="Child: 2 Occupation"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtchild2occu" runat="server" TabIndex="8" ToolTip="Enter Child: 2 Occupation"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <%--//////////////////--%>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblfathersaddress" runat="server" CssClass="label" Font-Size="14px" Text=" Address"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtfathersaddress" runat="server" TabIndex="8" ToolTip="Enter Address"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                      <%--//////////////////--%>
                                                     
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblbroname1" runat="server" CssClass="label" Font-Size="14px" Text="Brother: 1 Name"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtbroname1" runat="server" TabIndex="8" ToolTip="Enter Brother: 1 Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblbroage1" runat="server" CssClass="label" Font-Size="14px" Text="Brother: 1 Age"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtbroage1" runat="server" TabIndex="8" ToolTip="Enter Brother: 1 Age"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblbrodob1" runat="server" CssClass="label" Font-Size="14px" Text="Brother: 1 DOB"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtbrodob1" runat="server" TabIndex="8" ToolTip="Enter Brother: 1 DOB"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblbrooccu1" runat="server" CssClass="label" Font-Size="14px" Text="Brother: 1 Occupation"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtbrooccu1" runat="server" TabIndex="8" ToolTip="Enter Brother: 1 Occupation"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                  
                                                    <%--//////////////////--%>
                                                      
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblbro2name" runat="server" CssClass="label" Font-Size="14px" Text="Brother: 2 Name"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtbro2name" runat="server" TabIndex="8" ToolTip="Enter Brother: 2 Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblbro2age" runat="server" CssClass="label" Font-Size="14px" Text="Brother: 2 Age"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtbro2age" runat="server" TabIndex="8" ToolTip="Enter Brother: 2 Age"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblbro2dob" runat="server" CssClass="label" Font-Size="14px" Text="Brother: 2 DOB"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtbro2dob" runat="server" TabIndex="8" ToolTip="Enter Brother: 2 DOB"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblbro2occu" runat="server" CssClass="label" Font-Size="14px" Text="Brother: 2 Occupation"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtbro2occu" runat="server" TabIndex="8" ToolTip="Enter Brother: 2 Occupation"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <%--//////////////////--%>
                                                        <%--//////////////////--%>
                                                     
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblsys1name" runat="server" CssClass="label" Font-Size="14px" Text="Sister: 1 Name"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtsys1name" runat="server" TabIndex="8" ToolTip="Enter Sister: 1 Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblsys1age" runat="server" CssClass="label" Font-Size="14px" Text="Sister: 1 Age"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtsys1age" runat="server" TabIndex="8" ToolTip="Enter Sister: 1 Age"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblsys1dob" runat="server" CssClass="label" Font-Size="14px" Text="Sister: 1 DOB"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtsys1dob" runat="server" TabIndex="8" ToolTip="Enter Sister: 1 DOB"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblsys1occu" runat="server" CssClass="label" Font-Size="14px" Text="Sister: 1 Occupation"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtsys1occu" runat="server" TabIndex="8" ToolTip="Enter Sister: 1 Occupation"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                  
                                                    <%--//////////////////--%>
                                                      
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblsys2name" runat="server" CssClass="label" Font-Size="14px" Text="Sister: 2 Name"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtsys2name" runat="server" TabIndex="8" ToolTip="Enter Sister: 2 Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblsys2age" runat="server" CssClass="label" Font-Size="14px" Text="Sister: 2 Age"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtsys2age" runat="server" TabIndex="8" ToolTip="Enter Sister: 2 Age"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblsys2dob" runat="server" CssClass="label" Font-Size="14px" Text="Sister: 2 DOB"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtsys2dob" runat="server" TabIndex="8" ToolTip="Enter Sister: 2 DOB"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblsys2occu" runat="server" CssClass="label" Font-Size="14px" Text="Sister: 2 Occupation"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtsys2occu" runat="server" TabIndex="8" ToolTip="Enter Sister: 2 Occupation"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lbladdressbro2" runat="server" CssClass="label" Font-Size="14px" Text=" Address"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtaddressbro2" runat="server" TabIndex="8" ToolTip="Enter Address"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                  <%---------- --------------%>
                                                     <%--//////////////////--%>
                                                    <br />
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="Label66" runat="server" CssClass="label" Font-Size="16px" Font-Underline="true" Font-Bold="true" Text="EDUCATIONAL DETAILS"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <br />
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="Label77" runat="server" CssClass="label" Font-Size="12px" Font-Underline="true" Font-Bold="true" Text="X STANDARD"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblinstitution" runat="server" CssClass="label" Font-Size="14px" Text="Name of Institution"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtinstitution" runat="server" TabIndex="8" ToolTip="Enter Institution Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblboard" runat="server" CssClass="label" Font-Size="14px" Text="Board / University"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtboard" runat="server" TabIndex="8" ToolTip="Enter Board / University Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="Label8" runat="server" CssClass="label" Font-Size="14px" Text="Year attended"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtyratndFrom" runat="server" TabIndex="8" ToolTip="Enter Year attended"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                                <br />
                                                                <asp:Label ID="txtyratndto" runat="server" TabIndex="8" ToolTip="Enter Year attended"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblmedium" runat="server" CssClass="label" Font-Size="14px" Text="Medium"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtmedium" runat="server" TabIndex="8" ToolTip="Enter Medium"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblareaofspecial" runat="server" CssClass="label" Font-Size="14px" Text="Area of specialization"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtareaofspecial" runat="server" TabIndex="8" ToolTip="Enter Area of specialization"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                  
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblmarks" runat="server" CssClass="label" Font-Size="14px" Text="Marks(% / CGPA)"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtmarks" runat="server" TabIndex="8" ToolTip="Enter Marks(% / CGPA)"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <%--//////////////////--%>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="Label9" runat="server" CssClass="label" Font-Size="12px" Font-Underline="true" Font-Bold="true" Text="INTERMEDIATE"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblinterinsti" runat="server" CssClass="label" Font-Size="14px" Text="Name of Institution"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtinterinsti" runat="server" TabIndex="8" ToolTip="Enter Institution Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblinterboard" runat="server" CssClass="label" Font-Size="14px" Text="Board / University"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtinterboard" runat="server" TabIndex="8" ToolTip="Enter Board / University Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblinteryrattend" runat="server" CssClass="label" Font-Size="14px" Text="Year attended"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtinterfrom" runat="server" TabIndex="8" ToolTip="Enter Year attended"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                                <br />
                                                                <asp:Label ID="txtinterto" runat="server" TabIndex="8" ToolTip="Enter Year attended"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblintermedium" runat="server" CssClass="label" Font-Size="14px" Text="Medium"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtintermedium" runat="server" TabIndex="8" ToolTip="Enter Medium"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblinterspecial" runat="server" CssClass="label" Font-Size="14px" Text="Area of specialization"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtinterspecial" runat="server" TabIndex="8" ToolTip="Enter Area of specialization"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblintermarks" runat="server" CssClass="label" Font-Size="14px" Text="Marks(% / CGPA)"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtintermarks" runat="server" TabIndex="8" ToolTip="Enter Marks(% / CGPA)"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <%--////////////////////////////////////--%>
                                                    <br />
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="Label7" runat="server" CssClass="label" Font-Size="12px" Font-Underline="true" Font-Bold="true" Text="GRADUATION"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblgraduinstitution" runat="server" CssClass="label" Font-Size="14px" Text="Name of Institution"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtgradinstitution" runat="server" TabIndex="8" ToolTip="Enter Institution Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblgradboard" runat="server" CssClass="label" Font-Size="14px" Text="Board / University"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtgradboard" runat="server" TabIndex="8" ToolTip="Enter Board / University Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="Label88" runat="server" CssClass="label" Font-Size="14px" Text="Year attended"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtgradyratndFrom" runat="server" TabIndex="8" ToolTip="Enter Year attended"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                                <br />
                                                                <asp:Label ID="txtgradyratndto" runat="server" TabIndex="8" ToolTip="Enter Year attended"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblgradmedium" runat="server" CssClass="label" Font-Size="14px" Text="Medium"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtgradmedium" runat="server" TabIndex="8" ToolTip="Enter Medium"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblgradareaofspecial" runat="server" CssClass="label" Font-Size="14px" Text="Area of specialization"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtgradareaofspecial" runat="server" TabIndex="8" ToolTip="Enter Area of specialization"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>

                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblgradmarks" runat="server" CssClass="label" Font-Size="14px" Text="Marks(% / CGPA)"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtgradmarks" runat="server" TabIndex="8" ToolTip="Enter Marks(% / CGPA)"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="Label19" runat="server" CssClass="label" Font-Size="12px" Font-Underline="true" Font-Bold="true" Text="POST-GRADUATION"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblpostgrrinsti" runat="server" CssClass="label" Font-Size="14px" Text="Name of Institution"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtpostgrinsti" runat="server" TabIndex="8" ToolTip="Enter Institution Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblpostgrboard" runat="server" CssClass="label" Font-Size="14px" Text="Board / University"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtpostgrboard" runat="server" TabIndex="8" ToolTip="Enter Board / University Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblpostgryrattend" runat="server" CssClass="label" Font-Size="14px" Text="Year attended"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtpostgrrfrom" runat="server" TabIndex="8" ToolTip="Enter Year attended"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                                <br />
                                                                <asp:Label ID="txtpostgrto" runat="server" TabIndex="8" ToolTip="Enter Year attended"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblpostgrmedium" runat="server" CssClass="label" Font-Size="14px" Text="Medium"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtpostgrmedium" runat="server" TabIndex="8" ToolTip="Enter Medium"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblpostgrspecial" runat="server" CssClass="label" Font-Size="14px" Text="Area of specialization"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtpostgrspecial" runat="server" TabIndex="8" ToolTip="Enter Area of specialization"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblpostgrmarks" runat="server" CssClass="label" Font-Size="14px" Text="Marks(% / CGPA)"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtpostgrmarks" runat="server" TabIndex="8" ToolTip="Enter Marks(% / CGPA)"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <%--  --%>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="Label6" runat="server" CssClass="label" Font-Size="12px" Font-Underline="true" Font-Bold="true" Text="OTHERS"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblotherinstiname" runat="server" CssClass="label" Font-Size="14px" Text="Name of Institution"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtotherinstiname" runat="server" TabIndex="8" ToolTip="Enter Institution Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblotherboard" runat="server" CssClass="label" Font-Size="14px" Text="Board / University"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtotherboard" runat="server" TabIndex="8" ToolTip="Enter Board / University Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblotheryratnd" runat="server" CssClass="label" Font-Size="14px" Text="Year attended"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtotheryratndfrom" runat="server" TabIndex="8" ToolTip="Enter Year attended"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                                <br />
                                                                <asp:Label ID="txtotheryratndto" runat="server" TabIndex="8" ToolTip="Enter Year attended"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblothermedium" runat="server" CssClass="label" Font-Size="14px" Text="Medium"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtothermedium" runat="server" TabIndex="8" ToolTip="Enter Medium"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblotherspecial" runat="server" CssClass="label" Font-Size="14px" Text="Area of specialization"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtotherspecial" runat="server" TabIndex="8" ToolTip="Enter Area of specialization"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblothermarks" runat="server" CssClass="label" Font-Size="14px" Text="Marks(% / CGPA)"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtothermarks" runat="server" TabIndex="8" ToolTip="Enter Marks(% / CGPA)"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <%----------------------------------%>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="Label11" runat="server" CssClass="label" Font-Size="12px" Font-Underline="true" Font-Bold="true" Text="EDUCATIONAL COURSES THAT CURRENTLY PURSUING"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblcoursename" runat="server" CssClass="label" Font-Size="14px" Text="Course Name"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtcoursename" runat="server" TabIndex="8" ToolTip="Enter Course Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblcourseuniversity" runat="server" CssClass="label" Font-Size="14px" Text="Board / University"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtcourseuniversity" runat="server" TabIndex="8" ToolTip="Enter Board / University Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblduration" runat="server" CssClass="label" Font-Size="14px" Text="Duration"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtduration" runat="server" TabIndex="8" ToolTip="Enter Duration"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                                <br />
                                                              
                                                            </div>
                                                        </div>
                                                    </div>
                                                      
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblmodeofcourse" runat="server" CssClass="label" Font-Size="14px" Text="Mode of the Course"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtmodeofcourse" runat="server" TabIndex="8" ToolTip="Enter Mode of the Course"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                     
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblexpyrofcompletion" runat="server" CssClass="label" Font-Size="14px" Text="Expected Year of Completion"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtexpyrofcompletion" runat="server" TabIndex="8" ToolTip="Enter Expected Year of Completion"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                 
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblacademicachivements" runat="server" CssClass="label" Font-Size="14px" Text="Academic Achivements"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtacademicachivements" runat="server" TabIndex="8" ToolTip="Academic achivements"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                   
                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblextracurricularactivities" runat="server" CssClass="label" Font-Size="14px" Text="Extra Curricular Activities"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtextracurricularactivities" runat="server" TabIndex="8" ToolTip="Extra Curricular Activities"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <%---------------------------------%>
                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="Label10" runat="server" CssClass="label" Font-Size="16px" Font-Underline="true" Font-Bold="true" Text="WORK EXPERIENCE"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblorg" runat="server" CssClass="label" Font-Size="14px" Text="Organization"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtorg" runat="server" TabIndex="8" ToolTip="Enter Organization"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblPeriod" runat="server" CssClass="label" Font-Size="14px" Text="Period"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtprdfrom" runat="server" TabIndex="8" ToolTip="Enter Period"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                                <asp:Label ID="txtprdto" runat="server" TabIndex="8" ToolTip="Enter Period"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                                <asp:Label ID="txtprdDuration" runat="server" TabIndex="8" ToolTip="Enter Period"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    
                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblfullpartcontract" runat="server" CssClass="label" Font-Size="14px" Text="FullTime / PartTime Contract"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtfullpartcontract" runat="server" TabIndex="8" ToolTip="Enter Contract Type"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lbldesg" runat="server" CssClass="label" Font-Size="14px" Text="Designation"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtdesg" runat="server" TabIndex="8" ToolTip="Enter Designation"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                   
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblreasonforleaving" runat="server" CssClass="label" Font-Size="14px" Text="Reason For Leaving"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtreasonforleaving" runat="server" TabIndex="8" ToolTip="Enter Reason For Leaving"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lbllastdrawnsal" runat="server" CssClass="label" Font-Size="14px" Text="Last Drown salary(Per Month)"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtlastdrownsal" runat="server" TabIndex="8" ToolTip="Enter Last Drown salary(Per Month)"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                     
                                                   
                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblorg2" runat="server" CssClass="label" Font-Size="14px" Text="Organization"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtorg2" runat="server" TabIndex="8" ToolTip="Enter Organization"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblperiod2" runat="server" CssClass="label" Font-Size="14px" Text="Period"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtperiod2from" runat="server" TabIndex="8" ToolTip="Enter Period"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                                <asp:Label ID="txtperiod2to" runat="server" TabIndex="8" ToolTip="Enter Period"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                                <asp:Label ID="txtperiod2duration" runat="server" TabIndex="8" ToolTip="Enter Period"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblfullpartcontract2" runat="server" CssClass="label" Font-Size="14px" Text="FullTime / PartTime Contract"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtfullpartcontract2" runat="server" TabIndex="8" ToolTip="Enter Contract Type"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lbldesg2" runat="server" CssClass="label" Font-Size="14px" Text="Designation"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtdesg2" runat="server" TabIndex="8" ToolTip="Enter Designation"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblreasonforlvng2" runat="server" CssClass="label" Font-Size="14px" Text="Reason For Leaving"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtreasonforlvng2" runat="server" TabIndex="8" ToolTip="Enter Reason For Leaving"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lbllastdrawnsal2" runat="server" CssClass="label" Font-Size="14px" Text="Last Drown salary(Per Month)"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtlastdrawnsal2" runat="server" TabIndex="8" ToolTip="Enter Last Drown salary(Per Month)"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblorg3" runat="server" CssClass="label" Font-Size="14px" Text="Organization"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtorg3" runat="server" TabIndex="8" ToolTip="Enter Organization"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblperiod3" runat="server" CssClass="label" Font-Size="14px" Text="Period"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtperiodfrom3" runat="server" TabIndex="8" ToolTip="Enter Period"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                                <asp:Label ID="txtperiodto3" runat="server" TabIndex="8" ToolTip="Enter Period"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                                <asp:Label ID="txtperiodduration3" runat="server" TabIndex="8" ToolTip="Enter Period"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblfullpartcontract3" runat="server" CssClass="label" Font-Size="14px" Text="FullTime / PartTime Contract"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtfullpartcontract3" runat="server" TabIndex="8" ToolTip="Enter Contract Type"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lbldesig3" runat="server" CssClass="label" Font-Size="14px" Text="Designation"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtdesig3" runat="server" TabIndex="8" ToolTip="Enter Designation"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblreasonforleaving3" runat="server" CssClass="label" Font-Size="14px" Text="Reason For Leaving"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtreasonforleaving3" runat="server" TabIndex="8" ToolTip="Enter Reason For Leaving"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lbllastdrawnsal3" runat="server" CssClass="label" Font-Size="14px" Text="Last Drown salary(Per Month)"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtlastdrawnsal3" runat="server" TabIndex="8" ToolTip="Enter Last Drown salary(Per Month)"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="Label12" runat="server" CssClass="label" Font-Size="16px" Font-Underline="true" Font-Bold="true" Text="NOMINATION"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    
                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblnomineename" runat="server" CssClass="label" Font-Size="14px" Text="Name"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtnomineename" runat="server" TabIndex="8" ToolTip="Enter Name"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                   
                                                     <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblnomineeRelationship" runat="server" CssClass="label" Font-Size="14px" Text="Relationship"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtnomineeRelationship" runat="server" TabIndex="8" ToolTip="Enter Relationship"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>
                                                     
                                                      <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblnomineecontactno" runat="server" CssClass="label" Font-Size="14px" Text="Contact No"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtnomineecontactno" runat="server" TabIndex="8" ToolTip="Enter Relationship"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="single-des clearfix">
                                                        <div class="row ">
                                                            <div class="col-lg-4">
                                                                <asp:Label ID="lblnomineeaddress" runat="server" CssClass="label" Font-Size="14px" Text="Address"></asp:Label>
                                                            </div>
                                                            <div class="col-lg-2" style="font-size: 14px">
                                                                :
                                                            </div>
                                                            <div class="col-lg-6">
                                                                <asp:Label ID="txtnomineeadress" runat="server" TabIndex="8" ToolTip="Enter Address"
                                                                    CssClass="label" ForeColor="Red" Font-Size="14px"></asp:Label>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <%--//////////////////--%>
                                                    <%--------------------------------------------------------------------------%>
                                                    <%-- <div class="single-des clearfix">
                                                    <div class="row ">
                                                        <div class="col-lg-5">
                                                            <asp:Label ID="lblpan_no" runat="server" CssClass="label" Text="PAN Card No :"></asp:Label>
                                                        </div>
                                                        <div class="col-lg-2" style="font-size: 14px">
                                                        </div>
                                                        <div class="col-lg-6">
                                                            <asp:Label ID="txtpan_no" Width="254px" SkinID="MandTxtBox" TabIndex="9" ToolTip="Enter PAN Card No" CssClass="textbox1"
                                                                runat="server"></asp:Label>
                                                        </div>
                                                    </div>
                                                </div>--%>

                                                    <%--   <div class="single-des clearfix">
                                                    <div class="row ">
                                                        <div class="col-lg-5">
                                                            <asp:Label ID="lblaadhar" runat="server" CssClass="label" Text="Aadhar No :"></asp:Label>
                                                        </div>
                                                        <div class="col-lg-2" style="font-size: 14px">
                                                        </div>
                                                        <div class="col-lg-6">
                                                            <asp:Label ID="txtaadhar" Width="154px" runat="server" SkinID="MandTxtBox" TabIndex="10"
                                                                ToolTip="Enter Aadhar No" CssClass="textbox1"></asp:Label>
                                                        </div>
                                                    </div>
                                                </div>--%>
                                                </div>
                                            </div>

                                        </asp:Panel>

                                    </div>
                                </div>

                                <div class="display-table clearfix ">
                                    <div class="table-responsive" style="scrollbar-width: thin;">
                                        <asp:GridView ID="grdPersonal" runat="server" Width="100%" HorizontalAlign="Center" EmptyDataText="No Records Found" Visible="false"
                                            AutoGenerateColumns="false" GridLines="None"
                                            CssClass="table" AlternatingRowStyle-CssClass="alt" AllowSorting="True">
                                            <HeaderStyle Font-Bold="False" />
                                            <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                            <Columns>
                                                <asp:TemplateField HeaderText="#">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="EMP CODE" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblemp_id" runat="server" Text='<%#Eval("sf_emp_id")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="FILEDFORCE NAME" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblforce" runat="server" Text='<%#Eval("sf_name")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="DESIGNATION" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldesig" runat="server" Text='<%#Eval("sf_Designation_Short_Name")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="HQ" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblhq" runat="server" Text='<%#Eval("sf_HQ")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="REPORTING TO" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblreporting" runat="server" Text='<%#Eval("Reporting_To")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Date of Joining" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldatejoin" runat="server" Text='<%#Eval("sf_joining_date")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="STATE" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblstate" runat="server" Text='<%#Eval("state")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="MOB.NO" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblmob" runat="server" Text='<%#Eval("Mob_No")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="POSTAL / RESIDENCIAL / PERMENT ADDRESS" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbladress" runat="server" Text='<%#Eval("address")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="EMAIL ID" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblemail" runat="server" Text='<%#Eval("sf_email")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="DOB" ItemStyle-HorizontalAlign="Left" HeaderStyle-Wrap="false" ItemStyle-Wrap="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbldob" runat="server" Text='<%#Eval("SF_DOB")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Color" Visible="false">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBackColor" runat="server" Font-Size="10px" Font-Names="sans-serif" ForeColor="#483d8b" Text='<%# Bind("Desig_Color") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>


                                            </Columns>
                                            <EmptyDataRowStyle CssClass="no-result-area" />
                                        </asp:GridView>
                                    </div>
                                </div>


                            </div>
                        </div>
                    </div>

                </center>

            </asp:Panel>
            <br />
            <br />
        </div>
    </form>
</body>
</html>
