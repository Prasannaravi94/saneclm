<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Listed_Dr_Ccl_Approval_History.aspx.cs" Inherits="MasterFiles_Options_MR_Listed_Dr_Ccl_Approval_History" %>
 

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <script src="../../../JsFiles/common_form_1.js" type="text/javascript"></script>
    <!--<script src="../../JsFiles/Listed_Dr_Ccl.js" type="text/javascript"></script>-->
    <link type="text/css" rel="stylesheet" href="../../../css/common_form_1.css" />
    <title>Doctor Details</title>

 
    <style>
        .Grid th
        {
            color: #fff;
            background-color: #3AC0F2;
        }
        /* CSS to change the GridLines color */
        .Grid, .Grid th, .Grid td
        {
            border:1px solid #808080;
        }
        .buttonblack {
            width: 100px;
            height: 32px;
            border-radius: 8px;
            /*background-image: linear-gradient(to top, #0077ff 0%, #28b5e0 100%);*/
            background-color:black;
            cursor: pointer;
            border: 0px;
            color: #ffffff;
            font-size: 14px;
            font-weight: 600;
            margin: 0 3px;
            padding: 0px;
            margin-top: 5px;
            margin-bottom: 5px;
        }
       .buttongreen {
        width: 100px;
        height: 32px;
        border-radius: 8px;
        /*background-image: linear-gradient(to top, #0077ff 0%, #28b5e0 100%);*/
        background-color: green;
        cursor: pointer;
        border: 0px;
        color: #ffffff;
        font-size: 14px;
        font-weight: 600;
        margin: 0 3px;
        padding: 0px;
        margin-top: 5px;
        margin-bottom: 5px;
    }
    .buttonorange {
        width: 100px;
        height: 32px;
        border-radius: 8px;
        /*background-image: linear-gradient(to top, #0077ff 0%, #28b5e0 100%);*/
        background-color: orangered;
        cursor: pointer;
        border: 0px;
        color: #ffffff;
        font-size: 14px;
        font-weight: 600;
        margin: 0 3px;
        padding: 0px;
        margin-top: 5px;
        margin-bottom: 5px;
    }
    </style>
    
</head>
<body style="overflow-x:scroll">
    <form id="form1" runat="server">
        <div>
             <div id="Divid" runat="server"></div>
            
                         
                <div  align=center  >
                    <span class="Spn2"><u> Listed Doctor Proposed Details History for <%=pdocnm %></u></span><br /><br />
                   <%-- <table border="1" align="center" style="text-align:center;width:100%;border-collapse:collapse">
                    <tr>
                        <td style="background-color:#3AC0F2" class="Spn2">Listed Doctor Proposed Details History</td>
                    </tr>
                    <tr>
                        <td>--%>

                    <asp:GridView ID="grdproposdochist" runat="server" Width="100%" HorizontalAlign="Center" style="background-color:white"
                    AutoGenerateColumns="false" OnRowDataBound="grdproposdochist_RowDataBound"
                    GridLines="None" CssClass="Grid"  EmptyDataText="No Records Found"
                    AlternatingRowStyle-CssClass="alt" ShowHeader="true">
                    <PagerStyle CssClass="gridview1"></PagerStyle>
                    <RowStyle HorizontalAlign="Center" Height="50px" />
                    <SelectedRowStyle BackColor="BurlyWood" />
                    <AlternatingRowStyle CssClass="alt Spn2"></AlternatingRowStyle>
                    <Columns>
                                            
                          <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Sl No">
                             <ItemTemplate>
                                <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                         </asp:TemplateField>                   
                        <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Modify by">
                            <ItemTemplate>
                                <asp:Label ID="lblmodify" runat="server" CssClass="Spn2" Text='<%# Bind("Sess_Name") %>' ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                            <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Doctor Name">
                            <ItemTemplate>
                                <asp:Label ID="lbldocname" runat="server" CssClass="Spn2" Text='<%# Bind("Doc_Name") %>' ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Address">
                            <ItemTemplate>
                                <asp:Label ID="lbladdress" runat="server" CssClass="Spn2" Text='<%# Bind("Doc_Address") %>' ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Phone No">
                            <ItemTemplate>
                                <asp:Label ID="lblphone" runat="server" CssClass="Spn2" Text='<%# Bind("Doc_Phone") %>' ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Email">
                            <ItemTemplate>
                                <asp:Label ID="lblemail" runat="server" CssClass="Spn2" Text='<%# Bind("Doc_Email") %>' ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="DOB">
                            <ItemTemplate>
                                <asp:Label ID="lbldob" runat="server" CssClass="Spn2" Text='<%# Bind("Doc_DOB_DDMMYYYY") %>' ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="DOW">
                            <ItemTemplate>
                                <asp:Label ID="lbldow" runat="server" CssClass="Spn2" Text='<%# Bind("Doc_DOW_DDMMYYYY") %>' ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Degree / Qualificaton">
                            <ItemTemplate>
                                <asp:Label ID="lblqua" runat="server" CssClass="Spn2" Text='<%# Bind("Doc_QuaName") %>' ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Specliality">
                            <ItemTemplate>
                                <asp:Label ID="lblspec" runat="server" CssClass="Spn2" Text='<%# Bind("Doc_Special_Name") %>' ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                         <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Category">
                            <ItemTemplate>
                                <asp:Label ID="lblcat" runat="server" CssClass="Spn2" Text='<%# Bind("Doc_ClsName") %>' ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Territory">
                            <ItemTemplate>
                                <asp:Label ID="lblterr" runat="server" CssClass="Spn2" Text='<%# Bind("Territory_Name") %>' ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Age Group">
                            <ItemTemplate>
                                <asp:Label ID="lblagegroup" runat="server" CssClass="Spn2" Text='' ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="Spn2" HeaderText="Product(s) Promoted">
                            <ItemTemplate>
                                 <a href="#" id="btnViewPrintLink" onclick="window.open('Listed_Dr_Ccl_Approval_History_Detail.aspx?Doc_Sln_Ccl_No=<%#Eval("Doc_Sln_Ccl_No")%>&sf=<%#Eval("Sess_Id")%>&maxsln=<%#Eval("Row_Max_Sln")%>&typ=1', '', 'width=300, height=250'); return false;"> <%# Eval("Promocnt") %></a>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  ItemStyle-HorizontalAlign="Center" HeaderStyle-CssClass="Spn2" HeaderText="Product Prescribed">
                            <ItemTemplate>
                                 <a href="#" id="btnViewPrintLink" onclick="window.open('Listed_Dr_Ccl_Approval_History_Detail.aspx?Doc_Sln_Ccl_No=<%#Eval("Doc_Sln_Ccl_No")%>&sf=<%#Eval("Sess_Id")%>&maxsln=<%#Eval("Row_Max_Sln")%>&typ=2', '', 'width=300, height=250'); return false;"> <%# Eval("Prescnt") %></a>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Remarks">
                            <ItemTemplate>
                                <asp:Label ID="lblrem" runat="server" CssClass="Spn2" Text='<%# Bind("Remarks") %>' ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Modify Date">
                            <ItemTemplate>
                                <asp:Label ID="lblmodify" runat="server" CssClass="Spn2" Text='<%# Bind("Crdt") %>' ></asp:Label>
                                </ItemTemplate>
                        </asp:TemplateField>
                       
                    </Columns>
                    </asp:GridView>
                    <%--</td>
            </tr>
            </table>--%>
                     
                </div>
                    
    </form>
</body>
</html>