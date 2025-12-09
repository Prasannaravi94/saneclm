<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CoachingActivity_Preview.aspx.cs" Inherits="MasterFiles_ActivityReports_CoachingActivity_Preview" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    
    <link type="text/css" rel="stylesheet" href="../../css/style.css" />
     <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <script src="//ajax.aspnetcdn.com/ajax/jQuery/jquery-1.7.js" type="text/javascript"></script>
    <script src="//ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/jquery-ui.js" type="text/javascript"></script>
    <link href="//ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/themes/humanity/jquery-ui.css"
        rel="stylesheet" type="text/css" />

  
    
    <script type="text/javascript" language="javascript">
        var today = new Date();
        var lastDate = new Date(today.getFullYear(), today.getMonth(0) - 1, 31);
        var year = today.getFullYear() - 1;


        var dd = today.getDate();
        var mm = today.getMonth() + 01; //January is 0!
        var yyyy = today.getFullYear();

        var j = jQuery.noConflict();
        j(document).ready(function () {
            j('.FDate').datepicker
            ({
               // minDate: dd + '/' + mm + '/' + yyyy,
                //                minDate: new Date(year, 11, 1),
                //                maxDate: new Date(year, 11, 31),

                dateFormat: 'dd/mm/yy'
                //                yearRange: "2010:2017",
            });

            j('.TDate').datepicker
            ({
                //                minDate: new Date(year, 11, 1),
                //                maxDate: new Date(year, 11, 31),

                dateFormat: 'dd/mm/yy'
                //                yearRange: "2010:2017",
            });
        });              
    </script>
</head>
<body style="background:white">
    <form id="form1" runat="server">

    <div>
        <asp:scriptmanager runat="server"></asp:scriptmanager>
        <br />
    <center>
    <asp:Label ID="lblact" runat="server" Text="" Font-Bold="true"  Font-Size="18px" ></asp:Label>
    </center>
<br />
    <center>
        <asp:GridView ID="grdActivity" runat="server" Width="80%" HorizontalAlign="Center" GridLines="None" 
             AutoGenerateColumns="false" CssClass="mGrid" AlternatingRowStyle-CssClass="alt" EmptyDataText="No Records Found" 
           OnRowCreated="grdActivity_RowCreated"
            >
            <HeaderStyle Font-Bold="False" />
            <SelectedRowStyle BackColor="BurlyWood" />
            <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
            <Columns>
               
                <asp:TemplateField HeaderText="S.No" ItemStyle-Width="20" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Names="Verdana" HeaderStyle-Font-Size="Large">
                    <ItemTemplate>
                        <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Create_Id" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblCreate" runat="server" Text='<%#Eval("Creation_Id")%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                 
              <asp:TemplateField HeaderText="Control id"  ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblcont_id" runat="server" Text='<%# Bind("Control_Id") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                   <asp:TemplateField HeaderText="Control" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="150" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Names="Verdana" HeaderStyle-Font-Size="Large">
                    <ItemTemplate>
                        <asp:Label ID="lblMode" runat="server" Text='<%# Bind("Control_Name") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Parameter" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="150" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Names="Verdana" HeaderStyle-Font-Size="Large">
                    <ItemTemplate>
                        <asp:Label ID="lblAct_Name" runat="server" Text='<%# Bind("Control_Para") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                 <asp:TemplateField HeaderText="Caption" ItemStyle-HorizontalAlign="Left" ItemStyle-Font-Bold="true" ItemStyle-Width="200" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Names="Verdana" HeaderStyle-Font-Size="Large">
                    <ItemTemplate>
                        <asp:Label ID="lblCap" runat="server" Text='<%# Bind("Caption_Name") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                  <asp:TemplateField HeaderText="View" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="200" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Names="Verdana" HeaderStyle-Font-Size="Large">
                <ControlStyle Font-Bold="True" Font-Names="Verdana" Font-Size="X-Small" ForeColor="darkblue" />
                <ItemStyle BorderColor="LightGray" BorderStyle="Solid" BorderWidth="1px" Font-Bold="False"
                    ForeColor="darkblue" />
                <ItemTemplate>
                 
                    <asp:Panel ID="pnlView" runat="server">
                    </asp:Panel>
                </ItemTemplate>
            </asp:TemplateField>
                
            </Columns>
                <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black" BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center" VerticalAlign="Middle" />
        </asp:GridView>
      
    </center>
    </div>
    </form>
</body>
</html>
