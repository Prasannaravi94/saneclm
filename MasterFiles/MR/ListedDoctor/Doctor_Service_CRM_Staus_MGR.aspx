<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Doctor_Service_CRM_Staus_MGR.aspx.cs"
    Inherits="MasterFiles_MR_ListedDoctor_Doctor_Service_CRM_Sttaus_MGR" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>CRM - Status</title>
    
    <script src="../../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <link href="../../../JScript/DateJs/AlertCSS.css" rel="stylesheet" type="text/css" />
    <script src="../../../JScript/DateJs/ValidationAlertJs.js" type="text/javascript"></script>
    <script src="../../../JScript/jquery-1.10.2.js" type="text/javascript"></script>
    <style type="text/css">
        .notIE
        {
            position: relative;
           
        }
        
        select
        {
            display: inline-block;
            height: 28px;
            width: 150px;
            padding: 2px 10px 2px 2px;
            outline: none;
            color: #74646e;
            border: 1px solid #C8BFC4;
            border-radius: 4px;
            box-shadow: inset 1px 1px 2px #ddd8dc;
            background: #fff;
        }
        .nice-select {
    width: 200px;
    color: #414d55;
    font-size: 14px;
}
        /* Select arrow styling */
        .notIE .fancyArrow
        {
            width: 23px;
            height: 28px;
            position: absolute;
            display: inline-block;
            top: 1px;
            right: 3px;
            background: url(../../Images/loading/ArrowIcon3.png) right / 90% no-repeat #fff;
            pointer-events: none;
        }
        /*target Internet Explorer 9 and Internet Explorer 10:*/
        @media screen and (min-width:0\0)
        {
            .notIE .fancyArrow
            {
                display: none;
            }
        }
        
        .lblText
        {
            display: inline-block;
            height: 19px;
            width: 100px;
            font-size: 11px;
            color: black;
            font-family: Verdana;
        }
        .current {
    display: block;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
}
    </style>
    <style type="text/css">
        .btn
        {
            background: #3498db;
            background-image: -webkit-linear-gradient(top, #3498db, #2980b9);
            background-image: -moz-linear-gradient(top, #3498db, #2980b9);
            background-image: -ms-linear-gradient(top, #3498db, #2980b9);
            background-image: -o-linear-gradient(top, #3498db, #2980b9);
            background-image: linear-gradient(to bottom, #3498db, #2980b9); /*  -webkit-border-radius: 28;
            -moz-border-radius: 28;
            border-radius: 28px;*/
            font-family: Verdana;
            color: #ffffff;
            font-size: 13px;
            padding: 3px 6px 3px 6px;
            text-decoration: none;
        }
        
        .btn:hover
        {
            background: #3cb0fd; /* background-image: -webkit-linear-gradient(top, #3cb0fd, #3498db);
            background-image: -moz-linear-gradient(top, #3cb0fd, #3498db);
            background-image: -ms-linear-gradient(top, #3cb0fd, #3498db);
            background-image: -o-linear-gradient(top, #3cb0fd, #3498db);
            background-image: linear-gradient(to bottom, #3cb0fd, #3498db);*/
            text-decoration: none;
            color: Black;
        }
    </style>
   
    <script src="../../../JScript/Service_CRM/Crm_Dr_JS/Doctor_Service_StatusJS_JS.js"
        type="text/javascript"></script>

    <script type="text/javascript">
        var popUpObj;
        function showModalPopUp(sfcode, Sf_Name, fmon, fyr) {
    

            // alert(DrType);
            //rptService_Doctor_Status_MGR

            popUpObj = window.open("rptService_Doctor_Status_CRM.aspx?sf_code=" + sfcode + "&S_Name=" + Sf_Name + "&Month=" + fmon + "&Year=" + fyr,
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

                var ImgSrc = "https://s2.postimg.org/l99kqyrk9/loading_9_k.gif";

                //var ImgSrc = "https://s14.postimg.org/z7zlmgvn5/loading_28_ook.gif";

                // var Text = "http://s9.postimg.org/hyt713i5b/Text_Purple.gif";

                var Text = "";

                $(popUpObj.document.body).append('<div><center><img src="' + Text + '"  alt="" /></center></div><div> <img src="' + ImgSrc + '"  style=" width:150px; height:150px;position: fixed;top: 15%;left:35%;"  alt="" /></div>');

            });
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {

            $("#btnGo").click(function () {
                var ddlFName = $("#ddlFieldForce").val();
                var FieldForce = $("#ddlFieldForce option:selected").text();
                var Year1 = $("#ddlYear").val();
                var Month1 = $("#ddlMonth").val();
                //var Year2 = $("#ddlTYear").val();
                // var Month2 = $("#ddlTMonth").val();

                showModalPopUp(ddlFName, FieldForce, Month1, Year1);

            });
        });
    </script>
    
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
    <link href="../../../assets/css/select2.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div id="Divid" runat="server">
        </div>
        <input id="Session_SfCode" type="hidden" value='<%= Session["sf_code"] %>' />
        <input id="Session_SfType" type="hidden" value='<%= Session["sf_type"] %>' />
        <input id="SS_DivCode" type="hidden" value='<%= Session["div_code"] %>' />
      <div class="container home-section-main-body position-relative clearfix">
            <%--<ucl:Menu ID="menu1" runat="server" />--%>
            <div>
                <center>        <%--   <select id="ddlDivision" class="nice-select">
                                        <option value="0">--Select--</option>
                                    </select> --%>
            <br />
            <table border="0" cellpadding="3" cellspacing="3" align="center">
                
                <tr>
                    <td align="left" class="stylespc" width="100px">
                        <span id="lblFieldForceName" class="lblText" style="width: 100%">
                            Field Force Name </span>
                            <%--<span style="color: Red">*</span>Field Force Name </span>--%>
                    </td>
                    <td align="left">
                        <div class="notIE">
                            <select id="ddlFieldForce"  class="custom-select2 nice-select" style="width:300px;">
                                <option value="0">--Select--</option>
                            </select>
                        </div>

                    </td>
                    <td>
                          <div style="float:left">
                         <img src="../../../Images/ajax_loadinf_3.gif"  id="divLoad" style="display:none" />   
                        </div>     

                    </td>
                </tr>
                
                <tr>
                    <td align="left" class="stylespc">
                        <span id="lblFMonth" class="lblText" style="width: 100px; height: 19px">Month
                        </span>
                    </td>
                    <td align="left" class="stylespc">
                        <div class="notIE">
                            <select id="ddlMonth" style="width: 170px; font-size: 11px">
                                <option value="0">--Select--</option>
                                <option value="1">Jan</option>
                                <option value="2">Feb</option>
                                <option value="3">Mar</option>
                                <option value="4">Apr</option>
                                <option value="5">May</option>                   
                                <option value="6">Jun</option>
                                <option value="7">Jul</option>
                                <option value="8">Aug</option>
                                <option value="9">Sep</option>   
                                <option value="10">Oct</option>
                                <option value="11">Nov</option>
                                <option value="12">Dec</option>
                            </select>   
                        </div>
                        </td>
                       </tr>
                 <tr>
                         <td align="left" class="stylespc">
                             <span id="lblFYear" class="lblText"style="width:100px;height:19px;">Year
                        </span>
                             </td>
                            <td align="left" class="stylespc">
                            <select id="ddlYear" class="nice-select" style="width:100px;height:19px;">
                                <option value="0">--Select--</option>
                                <option value="1">2019</option>
                                <option value="2">2020</option>
                                <option value="3">2022</option>
                                <option value="4">2023</option>
                                <option value="5">2024</option>                   
                                <option value="6" selected="true">2025</option>
                                <option value="7">2026</option>
                                
                            </select>
                       
                                </td>
                </tr>
            </table>
            <br />
            <div>
                <input type="button" id="btnGo" value="View" class="btn" style="width: 100px" />
                <%--&nbsp;
                <input type="button" id="btnClear" value="Clear" class="btn" style="width: 70px" />--%>
            </div>
              </center>
            </div>
        </div>
    </div>
         <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js"></script>
    </form>
</body>
</html>
