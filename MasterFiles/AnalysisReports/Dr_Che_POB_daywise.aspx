<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Dr_Che_POB_daywise.aspx.cs" Inherits="MasterFiles_AnalysisReports_Mgr_Coverage" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Rx/POB Details</title>
    <style type="text/css">
        .padding {
            padding: 3px;
        }

        .chkboxLocation label {
            padding-left: 5px;
        }

        td.stylespc {
            padding-bottom: 5px;
            padding-right: 5px;
        }
    </style>
    <script type="text/javascript">
        var popUpObj;

        function showModalPopUp(sfcode, fmon, fyr, sf_name, prdvalue, prdname, vacant, mode) {
            //popUpObj = window.open("MissedCallReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
            popUpObj = window.open("rpt_Dr_Che_POB_Daywise.aspx?sf_code=" + sfcode + "&Frm_Month=" + fmon + "&Frm_year=" + fyr + " &sf_name=" + sf_name + " &prdvalue=" + prdvalue + " &prdname=" + prdname + " &vacant=" + vacant + " &mode=" + mode,
                "ModalPopUp",
                "toolbar=no," +
                "scrollbars=yes," +
                "location=no," +
                "statusbar=no," +
                "menubar=no," +
                "addressbar=no," +
                "resizable=yes," +
                "width=800," +
                "height=600," +
                "left = 0," +
                "top=0"
            );
            popUpObj.focus();
            $(popUpObj.document.body).ready(function () {

                //  var ImgSrc = "../E-Report_DotNet/Images/loading/loading47.gif";
                //  var ImgSrc = "http://i.imgur.com/KUJoe.gif";
                var ImgSrc = "http://s11.postimg.org/47q6jab8j/konlang.gif"
                $(popUpObj.document.body).append('<div><p style="color:red;">Loading Please Wait ....</p></div><div class="preload"> <img src="' + ImgSrc + '"  style=" width:500px; height: 300px;position: fixed;top: 20%;left: 30%;"  alt="" /></div>');
                // $(popUpObj.document.body).append('<div><p>Loading Please Wait ....</p></div><div class="preload"> <img src="http://i.imgur.com/KUJoe.gif" style=" width: 100px; height: 100px;position: fixed;top: 50%;left: 50%;"></div>');
            });
        }
    </script>

    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript">
        function linkrefer(alpha) {
            debugger
            //var eles = [];
            var CHK = document.getElementById("<%=chksample.ClientID%>");
        var inputs = CHK.getElementsByTagName("input");
        var label = CHK.getElementsByTagName("label");
        for (var i = 0; i < inputs.length; i++) {
            if (label[i].innerHTML.indexOf(alpha) == 0) {
                if (inputs[i].checked == true) {
                    inputs[i].checked = false;
                }
                else {
                    inputs[i].checked = true;
                }
                //eles.push(inputs[i]);
            }
        }

        var count = 0;
        var CH = document.getElementById("<%=chksample.ClientID%>");
            var chkboxes = CH.getElementsByTagName("input");
            var labl = CH.getElementsByTagName("label");
            for (var i = 0; i < chkboxes.length; i++) {
                if (chkboxes[i].checked == true) {
                    count += 1;
                }
            }
            document.getElementById('length').innerHTML = 'Selected Products - ' + count;
            document.getElementById('length').style = 'color:Red';

            //for (var i = 0; i < checkbox.length; i++) {
            //    if (checkbox[i].checked) {
            //        prdname += label[i].innerHTML + ",";
            //    }
            //}
            //checkboxes[i].checked = true;

            //var eles = $(":input[name^='" + alpha + "']");
        }
        $(document).ready(function () {
            //   $('input:text:first').focus();

            $('input:text').bind("keydown", function (e) {
                var n = $("input:text").length;
                if (e.which == 13) { //Enter key
                    e.preventDefault(); //to skip default behavior of the enter key
                    var curIndex = $('input:text').index(this);
                    if ($('input:text')[curIndex].attributes['onfocus'].value != "this.style.backgroundColor='LavenderBlush'" && ($('input:text')[curIndex].value == '')) {
                        $('input:text')[curIndex].focus();
                    }
                    else {
                        var nextIndex = $('input:text').index(this) + 1;

                        if (nextIndex < n) {
                            e.preventDefault();
                            $('input:text')[nextIndex].focus();
                        }
                        else {
                            $('input:text')[nextIndex - 1].blur();
                            $('#btnSubmit').focus();
                        }
                    }
                }
            });
            $("input:text").on("keypress", function (e) {
                if (e.which === 32 && !this.value.length)
                    e.preventDefault();
            });

            $('#chkAll').click(function () {
                debugger
                var CHK = document.getElementById("<%=chksample.ClientID%>");
            var checkboxes = CHK.getElementsByTagName("input");
            //var eles = $(":input[name^='q1_']");
            var label = CHK.getElementsByTagName("label");
            if (chkAll.checked) {
                for (var i = 0; i < checkboxes.length; i++) {
                    checkboxes[i].checked = true;
                }
            } else {
                for (var i = 0; i < checkboxes.length; i++) {
                    checkboxes[i].checked = false;
                }
            }

            var count = 0;
            var CH = document.getElementById("<%=chksample.ClientID%>");
            var chkboxes = CH.getElementsByTagName("input");
            var labl = CH.getElementsByTagName("label");
            for (var i = 0; i < chkboxes.length; i++) {
                if (chkboxes[i].checked == true) {
                    count += 1;
                }
            }
            document.getElementById('length').innerHTML = 'Selected Products - ' + count;
            document.getElementById('length').style = 'color:Red';
        })
        $('#chksample').click(function () {
            var count = 0;
            var CH = document.getElementById("<%=chksample.ClientID%>");
            var chkboxes = CH.getElementsByTagName("input");
            var labl = CH.getElementsByTagName("label");
            for (var i = 0; i < chkboxes.length; i++) {
                if (chkboxes[i].checked == true) {
                    count += 1;
                }
                else {
                    $("#chkAll").prop('checked', false);
                }
            }
            document.getElementById('length').innerHTML = 'Selected Products - ' + count;
            document.getElementById('length').style = 'color:Red';
        })

        $('#btnSubmit').click(function () {

            var Name = $('#<%=ddlFieldForce.ClientID%> :selected').text();
            if (Name == "---Select---") { alert("Select Fieldforce Name."); $('#ddlFieldForce').focus(); return false; }
            var FYear = $('#<%=ddlFrmYear.ClientID%> :selected').text();
            if (FYear == "---Select---") { alert("Select From Year."); $('#ddlFrmYear').focus(); return false; }
            var FMonth = $('#<%=ddlFrmMonth.ClientID%> :selected').text();
            if (FMonth == "---Select---") { alert("Select From Month."); $('#ddlFrmMonth').focus(); return false; }
            var mode = $('#<%=ddlmode.ClientID%> :selected').text();
            if (mode == "---Select---") { alert("Select Mode"); $('#ddlmode').focus(); return false; }

            var sf_Code = document.getElementById('<%=ddlFieldForce.ClientID%>').value;
            var Year1 = $('#<%=ddlFrmYear.ClientID%> :selected').text();
            var Month1 = $('#ddlFrmMonth').find(":selected").index();
            var Fmode = document.getElementById('<%=ddlmode.ClientID%>').value;

            var mnth = Month1, yr = parseInt(Year1), validate = '', tmp = '';

            if (Fmode == "1") {
                var prdname = "";
                var prdvalue = "";
                //brand checkbox
                if ($('#chksample input:checked').length <= 0) {
                    alert("Select atleast one Speciality");
                    return false;
                }
                if (chkAll.checked) {
                    //prdvalue = 0;
                    //prdname = 'All';

                    var CHK = document.getElementById("<%=chksample.ClientID%>");
                    var checkbox = CHK.getElementsByTagName("input");
                    var label = CHK.getElementsByTagName("label");

                    for (var i = 0; i < checkbox.length; i++) {
                        if (checkbox[i].checked) {
                            prdname += label[i].innerHTML + ",";
                        }
                    }
                    var checked_checkboxes = $("[id*=chksample] input:checked");
                    checked_checkboxes.each(function () {
                        //var a = cbValue;
                        prdvalue += $(this).parent().attr('cbValue') + ",";
                    });
                }
                else {
                    var CHK = document.getElementById("<%=chksample.ClientID%>");
                    var checkbox = CHK.getElementsByTagName("input");
                    var label = CHK.getElementsByTagName("label");

                    for (var i = 0; i < checkbox.length; i++) {
                        if (checkbox[i].checked) {
                            prdname += label[i].innerHTML + ",";
                        }
                    }
                    var checked_checkboxes = $("[id*=chksample] input:checked");
                    checked_checkboxes.each(function () {
                        //var a = cbValue;
                        prdvalue += $(this).parent().attr('cbValue') + ",";
                    });
                }



                //to check if above 200 is selected
                var count = 0;
                var CH = document.getElementById("<%=chksample.ClientID%>");
                var chkboxes = CH.getElementsByTagName("input");
                var labl = CH.getElementsByTagName("label");
                for (var i = 0; i < chkboxes.length; i++) {
                    if (chkboxes[i].checked == true) {
                        count += 1;
                    }
                }
                if (count > 200) {
                    alert("Select Max of 200 Products");
                    return false;
                }
                //to clear checkbox
                var CHK = document.getElementById("<%=chksample.ClientID%>");
                    var checkboxes = CHK.getElementsByTagName("input");
                    var label = CHK.getElementsByTagName("label");
                    for (var i = 0; i < checkboxes.length; i++) {
                        checkboxes[i].checked = false;
                    }
                    chkAll.checked = false;
                }

                else {
                    var prdname = "0";
                    var prdvalue = "0";
                }
                if (chkDetail.checked) {
                    var vacant = 0;
                }
                else {
                    vacant = 1;
                }

                showModalPopUp(sf_Code, Month1, Year1, Name, prdvalue, prdname, vacant, Fmode);
                //if ((Month1 <= Month2 && parseInt(Year1) === parseInt(Year2)) || (parseInt(Year1) < parseInt(Year2) && (Month1 <= Month2 || Month1 >= Month2))) {
                //    if (mode == "1" || mode == "2") {
                //        showModalPopUp(sf_Code, Month1, Year1, Name, mode);
                //    }
                //}
                //else {
                //    alert("Select Valid Month & Year...");
                //    return false;
                //}
            });
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <div id="Divid" runat="server">
            </div>
            <br />

                <div class="container home-section-main-body position-relative clearfix">

                    <div class="row justify-content-center">
                        <div class="col-lg-5">

                                <h2 class="text-center">Listed Dr/Chemist (Date Wise) </h2>
                            <div class="designation-area clearfix">
                                <div class="single-des clearfix">
                                    <asp:Label ID="lblFilter" runat="server" Text="Field Force Name" SkinID="lblMand"></asp:Label>
                                    <asp:DropDownList ID="ddlFieldForce" runat="server" SkinID="ddlRequired" style="text-align: left;">
                                    </asp:DropDownList>
                                    <asp:DropDownList ID="ddlSF" runat="server" Visible="false" SkinID="ddlRequired">
                                    </asp:DropDownList>
                                </div>

                                <div class="single-des clearfix">
                                    <div style="float: left; width: 45%;">
                                        <asp:Label ID="lblFrmMoth" runat="server" Text="From Month" CssClass="label" ></asp:Label>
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
                                    </div>
                                    <div style="float: right; width: 45%;">
                                        <asp:Label ID="Label6" runat="server" CssClass="label" Text="From Year"></asp:Label>
                                        <asp:DropDownList ID="ddlFrmYear" runat="server" CssClass="nice-select">
                                            <asp:ListItem Selected="True" Value="0" Text="---Select---"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="single-des clearfix">
                                    <asp:CheckBox ID="chkDetail" runat="server" Checked="true" Text="Without Vacant" />
                                </div>

                                <div class="single-des clearfix">
                                    <asp:Label ID="Label3" runat="server" Text="Mode" SkinID="lblMand" ></asp:Label>
                                    <asp:DropDownList ID="ddlmode" runat="server" SkinID="ddlRequired" AutoPostBack="true" OnSelectedIndexChanged="ddlmode_SelectedIndexChanged">
                                        <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
                                        <asp:ListItem Value="1" Text="Productwise"></asp:ListItem>
                                        <asp:ListItem Value="2" Text="Datewise"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div class="single-des clearfix">
                                    <asp:Label ID="Label2" runat="server" Text="Month" SkinID="lblMand" Visible="false"></asp:Label>
                                    <asp:Label ID="Label5" runat="server" Text="" SkinID="lblMand"></asp:Label>
                                </div>
                                <div class="single-des clearfix">
                                    <asp:Label ID="Label4" runat="server" Text="Month" SkinID="lblMand" Visible="false"></asp:Label>
                                    <asp:DataList ID="dlAlpha" RepeatDirection="Horizontal" OnItemCommand="dlAlpha_ItemCommand"
                                        runat="server" HorizontalAlign="Center" AlternatingItemStyle-ForeColor="Red">
                                        <SeparatorTemplate>
                                        </SeparatorTemplate>
                                        <ItemTemplate>
                                            &nbsp
                                        <asp:LinkButton ID="lnkbtnAlpha" ForeColor="Black" Font-Names="Calibri" Font-Size="14px"
                                            runat="server" CommandArgument='<%#bind("val") %>' Text='<%#bind("Product_Detail_Name") %>'>
                                        </asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:DataList>
                                </div>
                                <div class="single-des clearfix">
                                    <asp:Label ID="lblmode" runat="server" SkinID="lblMand"></asp:Label>
                                    <asp:CheckBox ID="chkAll" runat="server" Text="Select/Deselect All" />
                                </div>
                                <div class="single-des clearfix">
                                    <asp:CheckBoxList ID="chksample" CssClass="chkboxLocation" CellPadding="10" RepeatColumns="4" Font-Bold="true" Font-Names="Verdana" Font-Size="11px" RepeatDirection="vertical" runat="server">
                                    </asp:CheckBoxList>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <br />
            <center>
                                <div class="single-des clearfix">
                    <asp:Button ID="btnSubmit" runat="server" Width="70px" Height="25px" Text="View"
                        BackColor="LightBlue" />
                </div>
            </center>

                <%--     &nbsp
            <asp:Button ID="btnClear" runat="server" Width="70px" Height="25px" Text="Clear"
                CssClass="btnnew" OnClick="btnClear_Click" />--%>
    

        </div>
    </form>
</body>
</html>
