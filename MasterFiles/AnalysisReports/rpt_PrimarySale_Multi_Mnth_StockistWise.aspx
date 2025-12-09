<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rpt_PrimarySale_Multi_Mnth_StockistWise.aspx.cs" Inherits="MasterFiles_AnalysisReports_rpt_PrimarySale_Multi_Mnth_StockistWise" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="description" content="" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="https://fonts.googleapis.com/css?family=Roboto:300,400,500,700,900&display=swap"
        rel="stylesheet" />
    <link rel="stylesheet" href="../../assets/css/font-awesome.min.css" />
    <link rel="stylesheet" href="../../assets/css/bootstrap.min.css" />
    <link rel="stylesheet" href="../../assets/css/style.css" />
    <script src="../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        
        }
    </script>
    <script type="text/javascript">
        $(function () {
            $('#btnExcel').click(function () {
                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                location.href = url
                return false
            })
        })
    </script>
    <script type="text/javascript">
        var oldgridcolor;
        function SetMouseOver(element) {
            oldgridcolor = element.style.backgroundColor;
            element.style.backgroundColor = '#ffeb95';
            element.style.cursor = 'pointer';

        }
        function SetMouseOut(element) {
            element.style.backgroundColor = oldgridcolor;
            element.style.textDecoration = 'none';

        }
    </script>
    <script type="text/javascript" language="Javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>
    <style type="text/css">
        .display-table3rowspan {
            line-height: 8px !important;
        }

        /* Ensure the sticky headers work properly */
.table {
    border-collapse: collapse;
}
.forceName {
    display: inline-block;
    position: relative;
    top: -25px; /* Move Field Force Name up */
    font-weight: bold;
    color: magenta;
    font-size: 16px;
}
.reportheader {
    font-size: 18px;
    font-weight: bold;
    color: #000;
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
             <div align="center">
    <asp:Label ID="lblHead" runat="server" Text="Target View from " CssClass="reportheader"></asp:Label>
    <br />
    <br />
    <asp:Label ID="LblForceName" runat="server" CssClass="forceName" Font-Size="16px" ForeColor="#696d6e"></asp:Label>
    <br />
    <asp:Label ID="lblstock" runat="server" ForeColor="Pink" CssClass="reportheader" Font-Size="16px"></asp:Label>
</div>

             <div class="display-table3rowspan clearfix">
                            <div class="table-responsive" style="scrollbar-width: thin; max-height: 700px;">
                                <asp:Panel ID="Panel1" runat="server">
                                    <asp:GridView ID="GrdFixation" runat="server" AlternatingRowStyle-CssClass="alt"
                                        AutoGenerateColumns="true" CssClass="table" EmptyDataText="No Records Found"
                                        GridLines="None" HorizontalAlign="Center" OnRowCreated="GrdFixation_RowCreated"
                                        ShowHeader="False" Width="70%" OnRowDataBound="GrdFixation_RowDataBound">
                                 
                                        <Columns>
                                        </Columns>
                                        <EmptyDataRowStyle CssClass="no-result-area" />
                                    </asp:GridView>
                                </asp:Panel>
                            </div>
                        </div>
        </div>
    </form>
</body>
</html>
