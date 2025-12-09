<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Primary_Sale_at_a_Glance_Home.aspx.cs" Inherits="Primary_Sale_at_a_Glance_Home" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .tableStyle1 {
            font-family: "Trebuchet MS", Arial, Helvetica, sans-serif;
            border-collapse: collapse;
            width: 300px;
        }
            /*Style for Table Head - TH*/
            .tableStyle1 th {
                text-align: left;
                background-color: #006699;
                color: #fff;
                text-align: left;
                padding: 25px;
            }
            /*TD and TH Style*/
            .tableStyle1 td, .tableStyle1 th {
                border: 1px solid #dedede; /*Border color*/
                padding: 15px;
            }
                /*Table Even Columns Styles*/
                .tableStyle1 td:nth-child(even) {
                    background-color: #afafaf;
                }
                /*Table ODD Columns Styles*/
                .tableStyle1 td:nth-child(odd) {
                    background-color: #cfcfcf;
                }
                /*Table Column(Data) HOver Style*/
                .tableStyle1 td:hover {
                    background-color: #e5423f;
                }
        /* Table14 */

        .tableStyle14 {
            font-family: "Trebuchet MS", Arial, Helvetica, sans-serif;
            border-collapse: collapse;
            width: 300px;
        }
            /*Style for Table Head - TH*/
            .tableStyle14 th {
                text-align: left;
                background-color: #008B8B;
                color: #fff;
                text-align: left;
                padding: 25px;
            }
            /*TD and TH Style*/
            .tableStyle14 td, .tableStyle14 th {
                border: 1px solid #dedede; /*Border color*/
                padding: 15px;
            }
                /*Table Even Columns Styles*/
                .tableStyle14 td:nth-child(even) {
                    background-color: #afafaf;
                }
                /*Table ODD Columns Styles*/
                .tableStyle14 td:nth-child(odd) {
                    background-color: #cfcfcf;
                }
                /*Table Column(Data) HOver Style*/
                .tableStyle14 td:hover {
                    background-color: #e5423f;
                }
        /* Table15 */
        .aclass {
            border: 1px solid lighgray;
        }

        .aclass {
            width: 50%;
        }

            .aclass tr td {
                background: White;
                font-weight: bold;
                color: Black;
                border: 1px solid black;
                border-collapse: collapse;
            }

            .aclass th {
                border: 1px solid black;
                border-collapse: collapse;
                background: LightBlue;
            }

        .lbl {
            color: Red;
        }


        .space {
            padding: 3px 3px;
        }

        .sp {
            padding-left: 11px;
        }

        .style6 {
            padding: 3px 3px;
            height: 28px;
        }

        .marRight {
            margin-right: 35px;
        }

        .boxshadow {
            -moz-box-shadow: 3px 3px 5px #535353;
            -webkit-box-shadow: 3px 3px 5px #535353;
            box-shadow: 3px 3px 5px #535353;
        }

        .roundbox {
            -moz-border-radius: 6px 6px 6px 6px;
            -webkit-border-radius: 6px;
            border-radius: 6px 6px 6px 6px;
        }

        .grd {
            border: 1;
            border-color: Black;
        }

        .roundbox-top {
            -moz-border-radius: 6px 6px 0 0;
            -webkit-border-radius: 6px 6px 0 0;
            border-radius: 6px 6px 0 0;
        }

        .roundbox-bottom {
            -moz-border-radius: 0 0 6px 6px;
            -webkit-border-radius: 0 0 6px 6px;
            border-radius: 0 0 6px 6px;
        }

        .gridheader, .gridheaderbig, .gridheaderleft, .gridheaderright {
            padding: 6px 6px 6px 6px;
            background: #003399 url(images/vertgradient.png) repeat-x;
            text-align: center;
            font-weight: bold;
            text-decoration: none;
            color: khaki;
        }

        .gridheaderleft {
            text-align: left;
        }

        .gridheaderright {
            text-align: right;
        }

        .gridheaderbig {
            font-size: 135%;
        }

    </style>
<style type="text/css">
.accordionContent {
background-color: #D3DEEF;
border-color: -moz-use-text-color #2F4F4F #2F4F4F;
border-right: 1px dashed #2F4F4F;
border-style: none dashed dashed;
border-width: medium 1px 1px;
padding: 10px 5px 5px;
width:90%;
}
.accordionHeaderSelected {
background-color: #5078B3;
border: 1px solid #2F4F4F;
color: white;
cursor: pointer;
font-family: Arial,Sans-Serif;
font-size: 15px;
text-align:left;
font-weight: bold;
margin-top: 5px;
padding: 5px;
width:90%;
}
.accordionHeader {
background-color: #2E4D7B;
border: 1px solid #2F4F4F;
color: white;
cursor: pointer;
font-family: Arial,Sans-Serif;
font-size: 15px;
text-align:left;
font-weight: bold;
margin-top: 5px;
padding: 5px;
width:90%;
}
.href
{
color:White; 
font-weight:bold;
text-decoration:none;
}
</style>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js" type="text/javascript"></script>
  

</head>
<body>
    <form id="form1" runat="server">
       <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        
          <div style="margin-left:90%">
    <asp:ImageButton ID="btnBack" ImageUrl="~/Images/back3.jpg" runat="server" OnClick="btnBack_Click" /> 

     </div>    
        <div>
             <center>
                <h2 style="color: Blue; font-weight: bold">Primary Sales At a Glance</h2>
            </center>
            <br />
            <center>
                <div class="roundbox boxshadow" style="width: 90%; border: solid 2px steelblue;">
                    <div class="gridheaderleft">
                        <asp:Label ID="LblUser" runat="server"> </asp:Label>
                        <center>
                        <asp:Label ID="lblsf" runat="server" CssClass="label">Field Force</asp:Label>
                                <asp:DropDownList ID="ddlFieldForce" runat="server" Width="300px" SkinID="ddlRequired">
                            </asp:DropDownList>
                            &nbsp;&nbsp;
                           <asp:Label ID="lblFrmMoth" runat="server" Text="Month-Year" CssClass="label"></asp:Label>
                                    <asp:DropDownList ID="ddlFrmMonth" runat="server" CssClass="nice-select">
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
                         
                                    <asp:DropDownList ID="ddlFrmYear" runat="server" CssClass="nice-select">
                                        <asp:ListItem Selected="True" Value="0" Text="---Select---"></asp:ListItem>
                                    </asp:DropDownList> &nbsp;&nbsp;
                           <%-- <button id="submit_btn" style="background-color: Teal; color: White">Go</button>--%>
                            <asp:Button ID="btnGo" runat="server" Text="Go" Width="25px" OnClick="btnGo_Click" style="background-color: Teal; color: White" />
                        </center>
                    </div>
                    <div class="boxcontenttext" style="background: White;">
                        <div id="pnlPreviewSurveyData">
                            <br />
                           
           <asp:Accordion ID="UserAccordion" runat="server" SelectedIndex="0" HeaderCssClass="accordionHeader"
HeaderSelectedCssClass="accordionHeaderSelected" ContentCssClass="accordionContent" FadeTransitions="true" SuppressHeaderPostbacks="true" TransitionDuration="250" FramesPerSecond="40" RequireOpenedPane="false" AutoSize="None" Width="90%">
<Panes>
                    <asp:AccordionPane ID="AccordionPane1" runat="server">  
                      <Header><a href="#" class="href">Stockistwise</a></Header>
       
                            <Content>
                            <asp:GridView ID="GrdStock" runat="server" AlternatingRowStyle-CssClass="alt"
                                                    AutoGenerateColumns="true" CssClass="table" EmptyDataText="No Records Found"
                                                    GridLines="Both" HorizontalAlign="Center" 
                                             ShowHeader="False"  OnRowCreated="GrdStock_RowCreated" OnRowDataBound="GrdStock_RowDataBound"
                                                     Width="80%" HeaderStyle-BackColor="#2E4D7B" HeaderStyle-ForeColor="White" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Medium" RowStyle-BackColor="White" RowStyle-Font-Size="Small" >
                                                   
                                                    <Columns>
                                                    </Columns>
                                                    <EmptyDataRowStyle CssClass="no-result-area" />
                                                </asp:GridView>
                            </Content>
                       
                    </asp:AccordionPane>  
                    <asp:AccordionPane ID="AccordionPane2" runat="server">  
                        <Header><a href="#" class="href">Productwise</a></Header>  
                       
                     <Content>
                               <asp:GridView ID="GrdProd" runat="server" AlternatingRowStyle-CssClass="alt"
                                                    AutoGenerateColumns="true" CssClass="table" EmptyDataText="No Records Found"
                                                    GridLines="Both" HorizontalAlign="Center" 
                                             OnRowCreated="GrdProd_RowCreated" OnRowDataBound="GrdProd_RowDataBound"
                                                    ShowHeader="False"  Width="80%" HeaderStyle-BackColor="#2E4D7B" HeaderStyle-ForeColor="White" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Medium" RowStyle-BackColor="White" RowStyle-Font-Size="Small" >
                                                   
                                                    <Columns>
                                                    </Columns>
                                                    <EmptyDataRowStyle CssClass="no-result-area" />
                                                </asp:GridView>
                            </Content>
                    </asp:AccordionPane>  
     <asp:AccordionPane ID="AccordionPane3" runat="server">  
                        <Header><a href="#" class="href">HQ wise</a></Header>  
                       
                     <Content>
                             <asp:GridView ID="GrdHQwise" runat="server" AlternatingRowStyle-CssClass="alt"
                                                    AutoGenerateColumns="true" CssClass="table" EmptyDataText="No Records Found"
                                                    GridLines="Both" HorizontalAlign="Center" 
                                             OnRowCreated="GrdHQwise_RowCreated"  OnRowDataBound="GrdHQwise_RowDataBound"
                                                    ShowHeader="False"  Width="80%" HeaderStyle-BackColor="#2E4D7B" HeaderStyle-ForeColor="White" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Medium" RowStyle-BackColor="White" RowStyle-Font-Size="Small" >
                                                   
                                                    <Columns>
                                                    </Columns>
                                                    <EmptyDataRowStyle CssClass="no-result-area" />
                                                </asp:GridView>
                         </Content>
         </asp:AccordionPane>
    <asp:AccordionPane ID="AccordionPane4" runat="server">  
                        <Header><a href="#" class="href">State wise</a></Header>  
                       
                     <Content>
                           <asp:GridView ID="GrdSt" runat="server" AlternatingRowStyle-CssClass="alt"
                                                    AutoGenerateColumns="true" CssClass="table" EmptyDataText="No Records Found"
                                                    GridLines="Both" HorizontalAlign="Center" 
                                             OnRowCreated="GrdSt_RowCreated" OnRowDataBound="GrdSt_RowDataBound"
                                                    ShowHeader="False"  Width="80%" HeaderStyle-BackColor="#2E4D7B" HeaderStyle-ForeColor="White" HeaderStyle-Font-Bold="true" HeaderStyle-Font-Size="Medium" RowStyle-BackColor="White" RowStyle-Font-Size="Small" >
                                                   
                                                    <Columns>
                                                    </Columns>
                                                    <EmptyDataRowStyle CssClass="no-result-area" />
                                                </asp:GridView>
                         </Content>
         </asp:AccordionPane>
                </Panes>  
            </asp:Accordion>  
   
                        </div>
                    </div>
                </div>
            </center>
            <br />
        </div>
            
    </form>
</body>
</html>
