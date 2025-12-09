<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DD_Slide_Upload_View.aspx.cs" Inherits="MasterFiles_DD_Slide_Upload_View"
    EnableEventValidation="false" EnableViewState="true" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Slide Upload View</title>
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link rel="shortcut icon" href="../../Images/favicon.ico" type="image/x-icon" />
    <link rel="stylesheet" href="https://stackpath.bootstrapcdn.com/bootstrap/4.1.3/css/bootstrap.min.css" integrity="sha384-MCw98/SFnGE8fJT3GXwEOngsV7Zt27NXFoaoApmYm81iuXoPkFOJwJ8ERdknLPMO" crossorigin="anonymous" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.19/css/dataTables.bootstrap4.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/buttons/1.5.6/css/buttons.dataTables.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/responsive/2.2.1/css/responsive.dataTables.css" />
    <link href="../../css/Font-Awesome-4.7.0/css/font-awesome.min.css" rel="stylesheet" />
    <link type="text/css" rel="stylesheet" href="https://ajax.googleapis.com/ajax/libs/jqueryui/1.11.4/themes/smoothness/jquery-ui.css" media="screen" />
    <link type="text/css" rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/plupload/2.3.6/jquery.plupload.queue/css/jquery.plupload.queue.css" media="screen" />
    <link type="text/css" href="//fonts.googleapis.com/css?family=Open+Sans:300italic,400italic,600italic,700italic,400,600,700,300|Bree+Serif" rel="stylesheet" />
    <link type="text/css" rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-select@1.13.10/dist/css/bootstrap-select.min.css" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/jquery-confirm/3.3.2/jquery-confirm.min.css" />
    <link href="../../css/EDetailing/DD_Slide_Upload.css" rel="stylesheet" />
    <link href="../../css/EDetailing/DD_Slide_image.css" rel="stylesheet" />
    <link href="//www.jqueryscript.net/css/jquerysctipttop.css" rel="stylesheet" type="text/css">
</head>
     <form id="form1" runat="server">
        <div>
            <ucl:Menu ID="menu1" runat="server" />
        </div>

       <div class="container" style="background-color: white;">
            <div class="row">
                <div class="col-sm-12">
                    <div class="pull-right">
                        <a href="#" class="help" title="Help" data-toggle='modal' data-target='#modelHelp'>Help&nbsp;<i class="fa fa-question-circle"></i></a>
                    </div>
                </div>
            </div>
            <br />
            <center>
                <div class="row">
                    <div class="col-sm-12">                     
                        <div id="divPriority">
                            <div class="form-group form-group-sm">
                                <div class="row">
                                    <%--<div class="col-md-2 col-sm-2">
                                        <asp:Label ID="lblMasPriority" Text="Update Priority for :" runat="server" />
                                    </div>--%>
                                    <div class="col-md-2 col-sm-2">
                                        <div class="custom-control custom-radio custom-control-inline">
                                            <input type="radio" class="custom-control-input" id="rdBrandP" value="0" name="Priority" />
                                            <label class="custom-control-label" for="rdBrandP">
                                                Brand Matrix
                                            </label>
                                        </div>
                                    </div>
                                    <div class="col-md-2 col-sm-2">
                                        <div class="custom-control custom-radio custom-control-inline">
                                            <input type="radio" class="custom-control-input" id="rdProductP" value="1" name="Priority" />
                                            <label class="custom-control-label" for="rdProductP">Brand</label>
                                        </div>
                                    </div>
                                    <div class="col-md-2 col-sm-2">
                                        <div class="custom-control custom-radio custom-control-inline">
                                            <input type="radio" class="custom-control-input" id="rdSpecialityP" value="2" name="Priority" />
                                            <label class="custom-control-label" for="rdSpecialityP">Speciality</label>
                                        </div>
                                    </div>
                                    <div class="col-md-2 col-sm-2">
                                        <div class="custom-control custom-radio custom-control-inline">
                                            <input type="radio" class="custom-control-input" id="rdTherapyP" value="3" name="Priority" />
                                            <label class="custom-control-label" for="rdTherapyP">
                                                Therapeutics
                                            </label>
                                        </div>
                                    </div> 
                                       <div class="col-md-2 col-sm-2">
                                           <asp:LinkButton ID="btnSubmit" runat="server" Font-Size="Medium" Font-Bold="true"
                    Text="Slide Download" OnClick="DownloadLink_Click" />
                                    <%-- <a href="javascript:void(0);" onclick="DownloadLink_Click()" class="custom-control custom-radio custom-control-inline">
                                         Slide Download
                                     </a>--%>
                                 </div>
                                </div>
                                <br />
                                <div class="row prdPriority">
                                    <div class="col-md-2 col-sm-2">
                                        <asp:Label ID="lblFFName" Text="Field Force Name :" runat="server" />
                                        <asp:Label ID="lblbrand" Text="Brand :" runat="server" />
                                        <asp:Label ID="lblspec" Text="Speciality :" runat="server" />
                                         <asp:Label ID="lblther" Text="Therapeutics :" runat="server" />
                                           <asp:Label ID="lblDRFF" runat="server" />
                                    </div>
                                    <div class="col-md-2 col-sm-2">
                                        <asp:DropDownList ID="ddlFF" ClientIDMode="Static" CssClass="selectpicker form-control" runat="server"
                                            data-live-search="true" />
                                        <asp:DropDownList ID="ddlbrand" ClientIDMode="Static" runat="server" CssClass="selectpicker form-control" data-live-search="true"></asp:DropDownList> 
                                         <asp:DropDownList ID="ddlspec" ClientIDMode="Static" runat="server" CssClass="selectpicker form-control" data-live-search="true"></asp:DropDownList> 
                                          <asp:DropDownList ID="ddlTherapy" ClientIDMode="Static" runat="server" CssClass="selectpicker form-control" data-live-search="true"></asp:DropDownList> 
                                    </div>
                                    <div class="col-md-2 col-sm-2">
                                        <asp:Label ID="lblDoc" Text="Doctor Name :" runat="server" />
                                         <asp:Label ID="lblSpecBrd" Text="Brand :" runat="server" />
                                    </div>
                                    <div class="col-md-2 col-sm-2">
                                        <asp:DropDownList ID="ddlDoc" ClientIDMode="Static" CssClass="selectpicker form-control" runat="server"
                                            data-live-search="true" />
                                          <asp:DropDownList ID="ddlspecBrd" ClientIDMode="Static" CssClass="selectpicker form-control" runat="server"
                                            data-live-search="true" />
                                         <asp:DropDownList ID="ddlTherapyBrd" ClientIDMode="Static" CssClass="selectpicker form-control" runat="server"
                                            data-live-search="true" />
                                    </div>
                                    <div class="col-md-2 col-sm-2">
                                         <asp:Label ID="lblDocBrd" Text="Brand :" runat="server" />
                                        </div>
                                    <div class="col-md-2 col-sm-2">
                                         <asp:DropDownList ID="ddlDocBrd" ClientIDMode="Static" CssClass="selectpicker form-control" runat="server"
                                            data-live-search="true" />                                        
                                    </div>
                                </div>
                                <br />
                                 
                                <div class="row">
                                    <div class="slider" id="slider">
                                        <button type="button" class="slidebutton button-prev">
                                            <i class="fa fa-chevron-left" aria-hidden="true"></i>
                                        </button>
                                        <button type="button" class="slidebutton button-next">
                                            <i class="fa fa-chevron-right" aria-hidden="true"></i>
                                        </button>
                                    </div>
                                </div>
                            </div>
                            <script src="//code.jquery.com/jquery-3.1.0.min.js"></script>
                        </div>
                    </div>
                </div>
            </center>
            <br />
            <center>
                <div class="row">
                    <div class="col-sm-12">
                        <div class="form-group form-group-sm">
                        </div>
                    </div>
                </div>
            </center>
        </div>
         </form>
<body>
    <style>
        #divCustom > div > table > tbody > tr > td > div > button {
            width: 180px;
        }

        .ui-button-text-icon-primary .ui-button-text {
            padding: .4em 1em .4em 0.5em !important;
        }

        .plupload_button {
            display: -moz-inline-box;
            width: 75px;
        }
    </style>
      <script type="text/javascript">
        function DownloadLink_Click() {
            // Example: Trigger a file download
            alert('Hi');
            window.location.href = '/path/to/your/file.zip';  // Replace this with your file URL

            // Or you can display a confirmation or alert
            alert('You clicked the "Slide Download" link!');
        }
    </script>
    <script type="text/javascript" src="//code.jquery.com/jquery-1.12.4.min.js"></script>
    <script type="text/javascript" src="//cdnjs.cloudflare.com/ajax/libs/popper.js/1.14.3/umd/popper.min.js" integrity="sha384-ZMP7rVo3mIykV+2+9J3UJ46jBk0WLaUAdn689aCwoqbBJiSnjAK/l8WvCWPIPm49" crossorigin="anonymous"></script>
    <script type="text/javascript" src="//stackpath.bootstrapcdn.com/bootstrap/4.1.3/js/bootstrap.min.js" integrity="sha384-ChfqqxuZUCnJSK3+MXmPNIyE6ZbWh2IMqE241rYiqJxyMiZ6OW/JmZQ5stwEULTy" crossorigin="anonymous"></script>
    <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jqueryui/1.11.4/jquery-ui.js"></script>
    <script type="text/javascript" src="//cdnjs.cloudflare.com/ajax/libs/plupload/2.3.6/plupload.full.min.js" charset="UTF-8"></script>
    <script type="text/javascript" src="//cdnjs.cloudflare.com/ajax/libs/plupload/2.3.6/jquery.plupload.queue/jquery.plupload.queue.min.js" charset="UTF-8"></script>
    <script type="text/javascript" src="//cdn.datatables.net/1.10.19/js/jquery.dataTables.min.js"></script>
    <script type="text/javascript" src="//cdn.datatables.net/1.10.19/js/dataTables.bootstrap4.min.js"></script>
    <script type="text/javascript" src="//cdn.datatables.net/buttons/1.5.6/js/dataTables.buttons.js"></script>
    <script type="text/javascript" src="//cdn.datatables.net/responsive/2.2.1/js/dataTables.responsive.js"></script>
    <script type="text/javascript" src="//cdn.datatables.net/buttons/1.5.6/js/buttons.flash.min.js"></script>
    <script type="text/javascript" src="//cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
    <script type="text/javascript" src="//cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.32/pdfmake.min.js"></script>
    <script type="text/javascript" src="//cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.32/vfs_fonts.js"></script>
    <script type="text/javascript" src="//cdn.datatables.net/buttons/1.5.6/js/buttons.html5.min.js"></script>
    <script type="text/javascript" src="//cdn.datatables.net/buttons/1.5.6/js/buttons.print.min.js"></script>
    <script type="text/javascript" src="//cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.3.0/js/bootstrap-datepicker.js"></script>
    <script type="text/javascript" src="//cdn.jsdelivr.net/npm/bootstrap-select@1.13.10/dist/js/bootstrap-select.min.js"></script>
    <%--<script type="text/javascript" src="../../JScript/Service_CRM/EDetailing/DD_Slide_Upload.js"></script>--%>
    <script type="text/javascript" src="//cdnjs.cloudflare.com/ajax/libs/jquery-confirm/3.3.2/jquery-confirm.min.js"></script>
    <script type="text/javascript" src="../../JScript/Service_CRM/EDetailing/DD_Slide_View.js"></script>

    <script type="text/javascript" src="//rawgit.com/moxiecode/plupload/master/js/jquery.ui.plupload/jquery.ui.plupload.min.js"></script>
    <script type="text/javascript" src="//rawgit.com/moxiecode/plupload/master/js/plupload.full.min.js"></script>
    <link rel="stylesheet" type="text/css" href="//rawgit.com/moxiecode/plupload/master/js/jquery.ui.plupload/css/jquery.ui.plupload.css" />
    <div class="container">
        <div class="row">
            <div id="loader" style="display: none">
                <div class="dot">
                </div>
                <div class="dot">
                </div>
                <div class="dot">
                </div>
                <div class="dot">
                </div>
                <div class="dot">
                </div>
                <div class="dot">
                </div>
                <div class="dot">
                </div>
                <div class="dot">
                </div>
                <div class="lading">
                </div>
            </div>
        </div>
    </div>
</body>
</html>
