<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Chemist_BulkUpload_Dynamic_BK.aspx.cs" Inherits="MasterFiles_Options_Chemist_BulkUpload_Dynamic_Bk" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Chemists Upload Tool</title>
    <style type="text/css">
        td.stylespc {
            padding-bottom: 5px;
            padding-right: 5px;
        }
    </style>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.12.4/jquery.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {

            $("#btnGen").submit(function (e) {

                e.preventDefault();
                $("#btnGen").attr("disabled", true);
                $("#CblDoctorCode").attr("disabled", true);

                return true;

            });
        });
    </script>
    <script type="text/javascript" language="javascript">
        var isReload = false;
        function DownloadFiles() {
            if (isReload == true) {
                isReload = false;
                window.location.reload();
            }
            else {
                isReload = true;
            }
            window.setTimeout("DownloadFiles()", 1000);
        }
    </script>
    <script type="text/javascript" src="../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript">

        $(document).ready(function () {
            document.getElementById('<%= GrdFixation.ClientID %>').style.display = 'none';
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <ucl:Menu ID="menu1" runat="server" />
            <br />

            <asp:Panel ID="pnlSalesForce" runat="server">
                <center>
                    <table cellpadding="5px" cellspacing="5px" style="border: 1px solid Black; background-color: White; height: 350px" width="80%">
                        <tr>
                            <td>
                                <center>
                                    <table>
                                        <h2 class="text-center" id="hHeading" runat="server"></h2>
                                        <tr>
                                            <td><a href="Territory_Category_Class_Chemist.aspx" target="_new"><font color="red" size="3">Category / Class</font></a></td>
                                            <td width="750"></td>
                                            <td><a href="Video_Help.aspx" target="_new"><font color="red" size="3">? Video Help </font></a></td>
                                        </tr>
                                    </table>
                                </center>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <center>
                                    <table>
                                        <tr>
                                            <td></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblTitle" runat="server" Text="Select the Parameter to Upload" ForeColor="#696d6e" Font-Bold="true"
                                                    TabIndex="6">
                                                </asp:Label></td>

                                        </tr>
                                        <tr>
                                            <td></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <center>

                                                    <asp:CheckBoxList ID="CblChemistCode" runat="server" CellPadding="5"
                                                        RepeatColumns="6" RepeatDirection="Horizontal">
                                                        <asp:ListItem Value="Sl_No" Selected="True" Enabled="false">Sl No</asp:ListItem>
                                                        <asp:ListItem Value="Sf_Code" Selected="True" Enabled="false">User Name</asp:ListItem>
                                                        <asp:ListItem Value="Chemists_Name" Selected="True" Enabled="false">Chemist Name</asp:ListItem>
                                                        <asp:ListItem Value="Territory_Code" Selected="True" Enabled="false">Territory</asp:ListItem>
                                                        <asp:ListItem Value="Cat_Code" >Category</asp:ListItem>
                                                        <asp:ListItem Value="Class_Code" >Class</asp:ListItem>
                                                        <asp:ListItem Value="Chemists_Address1">Address</asp:ListItem>
                                                        <asp:ListItem Value="Chemists_Address2">Address 2</asp:ListItem>
                                                        <asp:ListItem Value="Chemists_address3">City Name</asp:ListItem>
                                                        <asp:ListItem Value="Chemists_PinCode">Pin Code</asp:ListItem>
                                                        <asp:ListItem Value="Chemists_Contact">Contact person</asp:ListItem>
                                                        <asp:ListItem Value="Chemists_Contact_Desg">Contact Person Designation</asp:ListItem>                                                                                                               
                                                        <asp:ListItem Value="Chemists_Mobile">Mobile No</asp:ListItem>
                                                        <asp:ListItem Value="Chemists_Phone">Shop landline No</asp:ListItem>
                                                        <asp:ListItem Value="Chemists_Email">EMail ID</asp:ListItem>
                                                        <asp:ListItem Value="Chemists_Fax">Website</asp:ListItem>
                                                        <asp:ListItem Value="Stockist_ERP_Code">Stockist ERP Code</asp:ListItem>
                                                        <asp:ListItem Value="Chemist_ERP_Code">Chemist ERP Code</asp:ListItem>
                                                        <asp:ListItem Value="State">State</asp:ListItem>
                                                        <asp:ListItem Value="Other1">Others 1</asp:ListItem>
                                                        <asp:ListItem Value="Other2">Others 2</asp:ListItem>
                                                        <asp:ListItem Value="Other3">Others 3</asp:ListItem>
                                                        <asp:ListItem Value="Other4">Others 4</asp:ListItem>
                                                        <asp:ListItem Value="Other5">Others 5</asp:ListItem>
                                                    </asp:CheckBoxList>

                                                </center>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <br />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: center;">
                                                <asp:Button ID="btnGen" runat="server" OnClientClick="DownloadFiles();" CssClass="savebutton" Width="120px" Text="Generate Excel" OnClick="btnGen_Click" />
                                                &nbsp&nbsp<asp:LinkButton ID="lnkDelete" runat="server" Text="Delete and Generate New Excel" OnClick="lnkDelete_Click"> 
                                                </asp:LinkButton>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <br />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: center;">
                                                <asp:Label ID="lblExcel" runat="server" CssClass="label">Excel file</asp:Label>
                                                &nbsp &nbsp
                                    <asp:FileUpload ID="FlUploadcsv" runat="server" CssClass="input" Enabled="False" />
                                                <asp:CheckBox ID="chkDeact" runat="server" ForeColor="Red" Font-Size="12px" Font-Names="Verdana"
                                                    Text="Deactivate Existing Chemist List ( if Yes then Check this Option )"
                                                    OnCheckedChanged="chkDeact_CheckedChanged" /></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <br />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <center>

                                                    <asp:Button ID="btnUpload" runat="server" CssClass="savebutton" Text="Upload" OnClick="btnUpload_Click" /></center>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <div class="single-des clearfix" style="margin-left: 20px">
                                                    <asp:Label ID="lblExc" runat="server" Text="Excel Format File"></asp:Label>
                                                    <asp:LinkButton ID="lnkDownload" runat="server" ForeColor="Blue" Text="Download Here" OnClick="lnkDownload_Click"> 
                                                    </asp:LinkButton>
                                                </div>
                                            </td>
                                        </tr>
                                    </table>
                                </center>
                            </td>
                        </tr>


                    </table>
                </center>
            </asp:Panel>
            <br />
            <br />
            <asp:Panel ID="pnlDr" runat="server" Visible="false">
                <center>
                    <img src="../../Images/arrowdown1.gif" height="80px" alt="" />
                    <h2 style="color: Red; font-weight: bold; font-size: x-large">Not Uploaded List</h2>
                    <div class="single-des clearfix">
                        <asp:GridView ID="GrdFixation" runat="server" Width="100%" OnRowDataBound="GrdFixation_RowDataBound"
                            CssClass="table" HeaderStyle-ForeColor="White" HeaderStyle-BackColor="Teal" PagerStyle-CssClass="gridview1" AlternatingRowStyle-CssClass="alt">

                            <Columns>
                            </Columns>
                            <EmptyDataRowStyle CssClass="no-result-area" />
                        </asp:GridView>

                        <asp:Label ID="Label2" runat="server" Text="Download Not Uploaded List" CssClass="label"></asp:Label>
                        <asp:LinkButton ID="lnlnot" runat="server"
                            Text="Download Here" OnClick="lnlnot_Click"> 
                        </asp:LinkButton>
                    </div>

                </center>
            </asp:Panel>
        </div>
    </form>
</body>
</html>
