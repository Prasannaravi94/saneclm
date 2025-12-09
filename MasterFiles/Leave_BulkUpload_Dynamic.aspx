<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Leave_BulkUpload_Dynamic.aspx.cs" Inherits="MasterFiles_Leave_BulkUpload_Dynamic" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Leave Upload</title>
    <style type="text/css">
        td.stylespc {
            padding-bottom: 5px;
            padding-right: 5px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <ucl:Menu ID="menu1" runat="server" />
        <br />

        <div class="container home-section-main-body position-relative clearfix">
            <div class="row justify-content-center">
                <div class="col-lg-5">
                    <br />
                    <h2 class="text-center" id="hHeading" runat="server"></h2>

                    <div class="designation-area clearfix">
                        <div class="single-des clearfix">
                            <asp:Label ID="lblToYear" runat="server" Text="Financial Year" CssClass="label"></asp:Label>
                            <asp:DropDownList ID="ddlYear" runat="server" CssClass="custom-select2">
                                <asp:ListItem Selected="True" Value="0" Text="---Select---"></asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="single-des clearfix">
                            <asp:Label ID="lblExcel" runat="server" CssClass="label">Excel file</asp:Label>
                            <asp:FileUpload ID="FlUploadcsv" runat="server" CssClass="label" />
                        </div>
                        <div class="w-100 designation-submit-button text-center clearfix">
                            <asp:Button ID="Button1" runat="server" CssClass="savebutton"
                                Text="Upload" OnClick="btnUpload_Click" />
                        </div>
                        <div class="single-des clearfix">
                            <asp:Label ID="lblIns" runat="server" Text="Note:" ForeColor="Red" CssClass="label"></asp:Label>
                            <asp:Label ID="Label1" runat="server" CssClass="label"
                                Text=" Sheet Name Must be  'Leave_Upload'"></asp:Label>
                        </div>

                        <div class="single-des clearfix">
                            <asp:Label ID="lblExc" runat="server" Text="Excel Format File" CssClass="label"></asp:Label>
                            <asp:LinkButton ID="lnkDownload" runat="server" ForeColor="Blue"
                                Text="Download Here" OnClick="lnkDownload_Click">  
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <div class="row justify-content-center">
                <div class="col-lg-11">
                    <asp:Panel ID="pnlDr" runat="server" Visible="false">
                        <center>
                            <img src="../../Images/arrowdown1.gif" height="80px" alt="" />
                            <h2 style="color: Red; font-weight: bold; font-size: x-large">Not Uploaded List</h2>
                            <div class="single-des clearfix">
                                <asp:GridView ID="GrdFixation" runat="server" Width="100%"
                                    CssClass="table" HeaderStyle-ForeColor="White" HeaderStyle-BackColor="Teal" PagerStyle-CssClass="gridview1" AlternatingRowStyle-CssClass="alt">
                                    <%-- OnRowDataBound="GrdFixation_RowDataBound"--%>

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
            </div>
        </div>
        <br />
        <br />
    </form>
</body>
</html>
