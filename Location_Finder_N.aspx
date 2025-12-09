<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Location_Finder_N.aspx.cs" Inherits="Location_Finder_N" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Location Finder</title>
    <!-- HTML5 Shim and Respond.js IE10 support of HTML5 elements and media queries -->
    <!-- WARNING: Respond.js doesn't work if you view the page via file:// -->
    <!--[if lt IE 10]>
    <script src="https://oss.maxcdn.com/libs/html5shiv/3.7.0/html5shiv.js"></script>
    <script src="https://oss.maxcdn.com/libs/respond.js/1.4.2/respond.min.js"></script>
    <![endif]-->
    <!-- Meta -->
    <meta charset="utf-8" />
    <%--<meta name="viewport" content="width=device-width, initial-scale=1.0, user-scalable=0, minimal-ui" />--%>
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="description" content="#" />
    <meta name="keywords" content="Location Finder, Geo Tagging, Geo Location" />
    <meta name="author" content="#" />
    <!-- Favicon icon -->
    <link rel="icon" href="Images\favicon.ico" type="image/x-icon" />
    <!-- Google font-->
    <link href="https://fonts.googleapis.com/css?family=Open+Sans:400,600" rel="stylesheet" />
    <!-- Required Fremwork -->
    <link rel="stylesheet" type="text/css" href="files\bower_components\bootstrap\css\bootstrap.min.css" />
    <!-- themify-icons line icon -->
    <link rel="stylesheet" type="text/css" href="files\assets\icon\themify-icons\themify-icons.css" />
    <!-- Font Awesome -->
    <link rel="stylesheet" type="text/css" href="files\assets\icon\font-awesome\css\font-awesome.min.css" />
    <!-- ico font -->
    <link rel="stylesheet" type="text/css" href="files\assets\icon\icofont\css\icofont.css" />
    <!-- feather Awesome -->
    <link rel="stylesheet" type="text/css" href="files\assets\icon\feather\css\feather.css" />
    <!-- Select 2 css -->
    <%--<link rel="stylesheet" href="files\bower_components\select2\css\select2.min.css" />--%>
    <link rel="stylesheet" type="text/css" href="files\bower_components\bootstrap-select\css\bootstrap-select.min.css" />
    <!-- Multi Select css -->
    <%--<link rel="stylesheet" type="text/css" href="files\bower_components\bootstrap-multiselect\css\bootstrap-multiselect.css" />
    <link rel="stylesheet" type="text/css" href="files\bower_components\multiselect\css\multi-select.css" />--%>
    <!-- Style.css -->
    <link rel="stylesheet" type="text/css" href="files\assets\css\style.css" />
    <link rel="stylesheet" type="text/css" href="files\assets\css\jquery.mCustomScrollbar.css" />
    <%--<link rel="stylesheet" href="files\assets\scss\partials\menu\_pcmenu.htm" />--%>
    <link href="files/bower_components/bootstrap-datepicker-1.9.0-dist/css/bootstrap-datepicker.css" rel="stylesheet" />
    <link rel="stylesheet" href="css/jquery-confirm.min.css" />
    <link rel="stylesheet" href="https://unpkg.com/leaflet@1.6.0/dist/leaflet.css" integrity="sha512-xwE/Az9zrjBIphAcBb3F6JVqxf46+CDLwfLMHloNu6KEQCAWi6HcDUbeOfBIptF7tcCzusKFjFw2yuvEpDL9wQ==" crossorigin="" />
    <style>
        .pcoded .pcoded-navbar .pcoded-navigatio-lavel[menu-title-theme="theme5"] {
            color: #fff !important;
        }

        #map_canvas {
            width: 100%;
            height: 710px;
            padding: 0px;
            margin: 0px;
        }

        .main-body .page-wrapper {
            padding: 0 !important;
        }

        .pcoded-inner-content {
            padding: 0 !important;
        }


        input[type=text] {
            padding: 5px;
            height: 38px;
            position: relative;
            left: 0;
            outline: none;
            border: 1px solid #cdcdcd;
            border-color: rgba(0, 0, 0, .15);
            background-color: white;
            font-size: 16px;
            margin-top: 9px;
            width: 150px;
        }

        .card {
            margin-bottom: 0px !important;
        }

        .leaflet-div-icon {
            background: transparent;
            border: none;
        }

        .leaflet-marker-icon .number {
            position: relative;
            top: -37px;
            font-size: 12px;
            width: 25px;
            text-align: center;
        }

        span.step {
            background: #ff0202;
            border-radius: 0.8em;
            -moz-border-radius: 0.8em;
            -webkit-border-radius: 0.8em;
            color: #ffffff;
            display: inline-block;
            font-weight: bold;
            line-height: 1.6em;
            margin-right: 5px;
            text-align: center;
            width: 1.6em;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <input id="LF_SfCode" type="hidden" runat="server" />
            <input id="LF_SfType" type="hidden" runat="server" />
            <input id="LF_DivCode" type="hidden" runat="server" />
            <!-- Pre-loader start -->
            <div class="theme-loader">
                <div class="ball-scale">
                    <div class='contain'>
                        <div class="ring">
                            <div class="frame"></div>
                        </div>
                        <div class="ring">
                            <div class="frame"></div>
                        </div>
                        <div class="ring">
                            <div class="frame"></div>
                        </div>
                        <div class="ring">
                            <div class="frame"></div>
                        </div>
                        <div class="ring">
                            <div class="frame"></div>
                        </div>
                        <div class="ring">
                            <div class="frame"></div>
                        </div>
                        <div class="ring">
                            <div class="frame"></div>
                        </div>
                        <div class="ring">
                            <div class="frame"></div>
                        </div>
                        <div class="ring">
                            <div class="frame"></div>
                        </div>
                        <div class="ring">
                            <div class="frame"></div>
                        </div>
                    </div>
                </div>
            </div>
            <!-- Pre-loader end -->
            <div id="pcoded" class="pcoded">
                <div class="pcoded-overlay-box"></div>
                <div class="pcoded-container navbar-wrapper">
                    <nav class="navbar header-navbar pcoded-header">
                        <div class="navbar-wrapper">
                            <div class="navbar-logo">
                                <a class="mobile-menu" id="mobile-collapse" href="#!">
                                    <i class="feather icon-menu"></i>
                                </a>
                                <a href="#">
                                    <div class="pcoded-navigatio-lavel">Call Details &nbsp; <span class="pcoded-badge label label-danger callCount">0</span></div>
                                </a>
                                <a class="mobile-options">
                                    <i class="feather icon-more-horizontal"></i>
                                </a>
                            </div>
                            <div class="navbar-container container-fluid">
                                <ul class="nav-left">
                                    <li>
                                        <a href="#!" onclick="javascript:toggleFullScreen()">
                                            <i class="feather icon-maximize full-screen"></i>
                                        </a>
                                    </li>
                                    <li>
                                        <asp:Label ID="lblFieldForce" CssClass="col-form-label-sm" Text="FieldForce" runat="server" />
                                        <asp:DropDownList ID="selSF" CssClass="selectpicker" runat="server"
                                            data-live-search="true">
                                        </asp:DropDownList>
                                    </li>
                                    <li>
                                        <asp:Label ID="lblDate" CssClass="col-form-label-sm" Text="Date" runat="server" />
                                        <%--<div class="input-group">
                                            <div class="input-group-append" data-date-format="yyyy-mm-dd">--%>
                                        <asp:TextBox ID="txtDate" runat="server" name="txtDate" ReadOnly="true" CssClass="advancedSearchTextBox date"></asp:TextBox>
                                        <%--<label class="input-group-text btn" for="txtDate">
                                                    <span class="fa fa-calendar"></span>
                                                </label>--%>
                                        <%--</div>
                                        </div>--%>
                                    </li>
                                    <li>
                                        <button id="btnGO" type="button" class="btn btn-primary btn-sm">Go</button>
                                    </li>
                                    <li>
                                        <div class="time"></div>
                                    </li>
                                </ul>
                                <ul class="nav-right">

                                    <li class="header-notification">
                                        <a href="BasicMaster.aspx" title="Home"><i class="feather icon-home"></i></a>
                                    </li>
                                </ul>
                            </div>
                        </div>
                    </nav>
                    <div class="pcoded-main-container">
                        <div class="pcoded-wrapper">
                            <nav class="pcoded-navbar">
                                <div class="pcoded-inner-navbar main-menu">
                                    <ul class="list-group calls">
                                        <%--<li class="list-group-item">
                                            <div>
                                                <font style="color: darkblue; font: 15px tahoma;">Deewan Singh</font>
                                                <br />
                                                <a style="color: #00303f; font: bold 10px verdana;">12:46:00 PM</a><br />
                                                Visited Place :
                                            <br />
                                                <font style="color: darkgreen;">Dehradun, Uttarakhand, 248001, India</font>
                                            </div>
                                        </li>--%>
                                    </ul>
                                </div>
                            </nav>
                            <div class="pcoded-content">
                                <div class="pcoded-inner-content">
                                    <!-- Main-body start -->
                                    <div class="main-body">
                                        <div class="page-wrapper">
                                            <%--<!-- Page-header start -->
                                            <div class="page-header">
                                                <div class="row align-items-end">
                                                    <div class="col-lg-8">
                                                        <div class="page-header-title">
                                                            <div class="d-inline">
                                                                <h4>
                                                                    <asp:Label ID="lblTitle" runat="server"></asp:Label></h4>
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-lg-4">
                                                        <div class="page-header-breadcrumb">
                                                            <ul class="breadcrumb-title">
                                                                <li class="breadcrumb-item">
                                                                    <a href="#"><i class="feather icon-home"></i></a>
                                                                </li>
                                                            </ul>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>--%>
                                            <!-- Page-header end -->
                                            <div class="page-body">
                                                <div class="row">
                                                    <div class="col-sm-12">
                                                        <div class="card">
                                                            <div id="map_canvas" class="card-block">
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
    <!-- Required Jquery -->
    <script type="text/javascript" src="files\bower_components\jquery\js\jquery.min.js"></script>
    <script type="text/javascript" src="files\bower_components\jquery-ui\js\jquery-ui.min.js"></script>
    <script type="text/javascript" src="files\bower_components\popper.js\js\popper.min.js"></script>
    <script type="text/javascript" src="files\bower_components\bootstrap\js\bootstrap.min.js"></script>
    <!-- jquery slimscroll js -->
    <script type="text/javascript" src="files\bower_components\jquery-slimscroll\js\jquery.slimscroll.js"></script>
    <!-- modernizr js -->
    <script type="text/javascript" src="files\bower_components\modernizr\js\modernizr.js"></script>
    <script type="text/javascript" src="files\bower_components\modernizr\js\css-scrollbars.js"></script>

    <!-- i18next.min.js -->
    <%--<script type="text/javascript" src="files\bower_components\i18next\js\i18next.min.js"></script>
    <script type="text/javascript" src="files\bower_components\i18next-xhr-backend\js\i18nextXHRBackend.min.js"></script>
    <script type="text/javascript" src="files\bower_components\i18next-browser-languagedetector\js\i18nextBrowserLanguageDetector.min.js"></script>
    <script type="text/javascript" src="files\bower_components\jquery-i18next\js\jquery-i18next.min.js"></script>--%>
    <!-- Select 2 js -->
    <%--<script type="text/javascript" src="files\bower_components\select2\js\select2.full.min.js"></script>--%>

    <script type="text/javascript" src="files\bower_components\bootstrap-select\js\bootstrap-select.min.js"></script>
    <!-- Multiselectjs -->
    <%--<script src="files/bower_components/bootstrap-multiselect/js/bootstrap-multiselect.js"></script>
    <script type="text/javascript" src="files\bower_components\multiselect\js\jquery.multi-select.js"></script>
    <script type="text/javascript" src="files\assets\js\jquery.quicksearch.js"></script>--%>
    <!-- Custom js -->
    <%--<script type="text/javascript" src="files\assets\pages\advance-elements\select2-custom.js"></script>--%>
    <script src="files\assets\js\pcoded.min.js"></script>
    <script src="files\assets\js\vartical-layout.min.js"></script>
    <script src="files\assets\js\jquery.mCustomScrollbar.concat.min.js"></script>
    <!-- Custom js -->
    <script type="text/javascript" src="files\assets\js\script.js"></script>
    <script src="files/bower_components/bootstrap-datepicker-1.9.0-dist/js/bootstrap-datepicker.js"></script>
    <script type="text/javascript" src="JsFiles/jquery-confirm.min.js"></script>
    <script src="https://unpkg.com/leaflet@1.6.0/dist/leaflet.js" integrity="sha512-gZwIG9x3wUXg2hdXF6+rVkLF/0Vi9U8D2Ntg4Ga5I5BZpVkVxlJWbSQtXPSiUTtC0TjtGOmxa1AJPuV0CPthew==" crossorigin=""></script>
    <script>
        var param;
        var paramMap;
        var FF = [];
        var rows = [];
        var map;
        var mapLink;
        var osmUrl;
        var osmLayer;
        var ul;
        var li;
        var flag = '';
        var callCount = [];
        var polylinePoints = [];
        var j;

        $(document).ready(function () {
            $(document).ajaxStart(function () {
                $('.theme-loader').css("display", "block")
            })['ajaxStop'](function () {
                $('.theme-loader').css("display", "none")
            });

            param = $('#LF_SfCode').val() + '^' + $('#LF_DivCode').val();

            GetFF(param);

            $('#btnGO').click(function (e) {
                e.preventDefault();

                if ($("#ddlFieldForce").val() != 0) {
                    FillRecords()
                }
                else {
                    $.alert('Select FieldForce!', 'Alert!');
                }
            });
        });

        function FillDate() {
            var today = new Date();
            var dd = today.getDate();
            var mm = today.getMonth() + 1;
            var yyyy = today.getFullYear();
            var start = new Date(yyyy, mm, 1);
            var end = new Date(yyyy, mm, 0);

            if (mm < 10) {
                mm = '0' + mm
            }
            today = yyyy + '-' + mm + '-' + dd;

            $('.date').val(today);

            $(".date").datepicker({
                format: "yyyy-mm-dd",
                todayHighlight: true,
                autoclose: true,
                endDate: '+0d'
            });

            initMap();
        }

        function GetFF(param) {
            $['ajax']({
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                url: 'Location_Finder_N.aspx/GetFF',
                data: '{objFFData:' + JSON.stringify(param) + '}',
                dataType: 'json',
                success: function (response) {
                    if ($.trim(response.d)) {

                        FF = [];
                        FF = $.map(response.d, function (e) {
                            return { "Sf_Code": e.SF_Code, "Sf_Name": e.Sf_Name };
                        });
                        FF = GetUnique(FF);

                        $('#selSF').empty();
                        $.each(response.d, function () {
                            if (this.Sf_Code != 'admin') {
                                $("#selSF").append($("<option/>").val(this.SF_Code).text(this.Sf_Name));
                            }
                        });
                        $("#selSF").prop('selectedIndex', 0);
                        //$("#selSF").trigger("change");
                        $("#selSF").selectpicker("refresh");
                    } else {

                    }
                },
                error: function ajaxError(reponse) { }
            })

            FillDate();
        }

        function GetUnique(inputArray) {
            var outputArray = inputArray.reduce(function (memo, e1) {
                var matches = memo.filter(function (e2) {
                    return e1.Sf_Code == e2.Sf_Code
                })
                if (matches.length == 0)
                    memo.push(e1)
                return memo;
            }, [])

            return outputArray;
        }

        function initMap() {
            document.getElementById('map_canvas').innerHTML = "<div id='map' style='width: 100%; height: 100%;'></div>";
            mapLink = '<a href="http://openstreetmap.org">OpenStreetMap</a>';
            osmUrl = 'http://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png',
                                attribution = '&copy; ' + mapLink + 'Contributors,',
            osmLayer = new L.TileLayer(osmUrl, {
                attributionControl: false,
                zoom: 18,
                minZoom: 7,
                maxZoom: 22,
                zoomControl: true
            });

            //map.setView(new L.LatLng(51.505, -0.09), 13);
            map = new L.Map('map');
            map.setView(new L.LatLng(13.0827, 80.2707), 13);
            map.addLayer(osmLayer);

            L.NumberedDivIcon = L.Icon.extend({
                options: {
                    iconUrl: 'Images/marker_hole.png',
                    number: '',
                    shadowUrl: null,
                    iconSize: new L.Point(25, 41),
                    iconAnchor: new L.Point(13, 41),
                    popupAnchor: new L.Point(0, -33),
                    /*
                    iconAnchor: (Point)
                    popupAnchor: (Point)
                    */
                    className: 'leaflet-div-icon'
                },
                createIcon: function () {
                    var div = document.createElement('div');
                    var img = this._createImg(this.options['iconUrl']);
                    var numdiv = document.createElement('div');
                    numdiv.setAttribute("class", "number");
                    numdiv.innerHTML = this.options['number'] || '';
                    div.appendChild(img);
                    div.appendChild(numdiv);
                    this._setIconStyles(div, 'icon');
                    return div;
                },
                createShadow: function () {
                    return null;
                }
            });

            L.NumberedDivIconOne = L.Icon.extend({
                options: {
                    iconUrl: 'Images/marker_hole_start.png',
                    number: '',
                    shadowUrl: null,
                    iconSize: new L.Point(25, 41),
                    iconAnchor: new L.Point(13, 41),
                    popupAnchor: new L.Point(0, -33),
                    /*
                    iconAnchor: (Point)
                    popupAnchor: (Point)
                    */
                    className: 'leaflet-div-icon'
                },
                createIcon: function () {
                    var div = document.createElement('div');
                    var img = this._createImg(this.options['iconUrl']);
                    var numdiv = document.createElement('div');
                    numdiv.setAttribute("class", "number");
                    numdiv.innerHTML = this.options['number'] || '';
                    div.appendChild(img);
                    div.appendChild(numdiv);
                    this._setIconStyles(div, 'icon');
                    return div;
                },
                createShadow: function () {
                    return null;
                }
            });
        }

        $("#selSF").change(function () {
            $("#selSF").selectpicker("refresh");
        });

        //$(".date").on('change.dp', function (e) {

        //});

        //function FillRecords() {
        //    var url = "/server/db.php?axn=get/track&SF_Code=" + $("#selSF").val() + "&Dt=" + $(".date").val();
        //    rows = [];
        //    rows = function () {
        //        var tmp = null;
        //        $.ajax({
        //            'async': false,
        //            'type': "POST",
        //            'dataType': 'html',
        //            'url': url,
        //            'success': function (data) {
        //                tmp = data;
        //            }
        //        });
        //        return tmp;
        //    }();

        //    rows = JSON.parse(rows);
        //    FillMap(rows)
        //}

        function FillRecords() {
            var Sf_Date = $("#selSF").val() + "^" + $(".date").val();
            rows = [];
            rows = function () {
                var tmp = null;
                $.ajax({
                    async: false,
                    type: 'POST',
                    contentType: 'application/json; charset=utf-8',
                    url: 'Location_Finder_N.aspx/Trans_Detail_Info',
                    data: '{objSf_Date:' + JSON.stringify(Sf_Date) + '}',
                    dataType: 'json',
                    success: function (response) {
                        if ($.trim(response.d)) {
                            tmp = response.d;
                        }
                    }
                });
                return tmp;
            }();

            //rows = JSON.parse(rows);
            if (rows) {
                FillMap(rows)
            }
            else {
                clear();
                $.alert('No Records!', 'Alert!');
            }            
        }

        function FillMap(rows) {
            initMap();

            callCount = $.grep(rows, function (v) {
                return v.Trans_Detail_Name != "";
            });

            if (callCount.length > 0) {
                $('.callCount').text(callCount.length)
            } else {
                $('.callCount').text(0)
            }

            ul = $('.calls');
            ul.empty();
            if (rows.length > 0) {
                j = 0;
                for (var i = 0; i < rows.length; i++) {
                    if (i == 0) {
                        if (rows[i].Trans_Detail_Name == '') {
                            var url1 = "//nominatim.openstreetmap.org/reverse?format=json&lon=" + rows[i].lng + '&lat=' + rows[i].lat + "";
                            add = getAdd(url1)

                            s_dte = new Date(rows[i].DtTime);
                            s_dy = s_dte.getDate();
                            s_mn = s_dte.getMonth() + 1;
                            s_hh = s_dte.getHours();
                            s_mm = s_dte.getMinutes();
                            s_ss = s_dte.getSeconds()
                            s_ddmm = ((s_dy < 10) ? '0' : '') + s_dy + ' / ' + ((s_mn < 10) ? '0' : '') + s_mn + ' / ' + s_dte.getFullYear();
                            s_sHH = ((s_hh > 12) ? s_hh - 12 : s_hh)
                            s_sHH = ((s_sHH < 10) ? '0' : '') + s_sHH;

                            L.marker([rows[i].lat, rows[i].lng], { title: 'Start', icon: new L.NumberedDivIconOne({ number: 'S' }) }).addTo(map).bindPopup("Start" + "<br /> Time: " + s_sHH + ":" + ((s_mm < 10) ? '0' : '') + s_mm + ":" + ((s_ss < 10) ? '0' : '') + s_ss + " " + ((s_hh > 11) ? 'PM' : 'AM') + "<br /> Address: " + add);
                        }
                    }
                    if (i == rows.length - 1) {
                        if (rows[i].Trans_Detail_Name == '') {
                            var url1 = "//nominatim.openstreetmap.org/reverse?format=json&lon=" + rows[i].lng + '&lat=' + rows[i].lat + "";
                            add = getAdd(url1)

                            e_dte = new Date(rows[rows.length - 1].DtTime);
                            e_dy = e_dte.getDate();
                            e_mn = e_dte.getMonth() + 1;
                            e_hh = e_dte.getHours();
                            e_mm = e_dte.getMinutes();
                            e_ss = e_dte.getSeconds()
                            e_ddmm = ((e_dy < 10) ? '0' : '') + e_dy + ' / ' + ((e_mn < 10) ? '0' : '') + e_mn + ' / ' + e_dte.getFullYear();
                            e_sHH = ((e_hh > 12) ? e_hh - 12 : e_hh)
                            e_sHH = ((e_sHH < 10) ? '0' : '') + e_sHH;


                            L.marker([rows[rows.length - 1].lat, rows[rows.length - 1].lng], { title: 'End', icon: new L.NumberedDivIconOne({ number: 'E' }) }).addTo(map).bindPopup("End" + "<br /> Time: " + e_sHH + ":" + ((e_mm < 10) ? '0' : '') + e_mm + ":" + ((e_ss < 10) ? '0' : '') + e_ss + " " + ((e_hh > 11) ? 'PM' : 'AM') + "<br /> Address: " + add);
                        }
                    }
                    if (rows[i].Trans_Detail_Name != '') {
                        j++;
                        var url1 = "//nominatim.openstreetmap.org/reverse?format=json&lon=" + rows[i].lng + '&lat=' + rows[i].lat + "";
                        add = getAdd(url1)


                        dte = new Date(rows[i].DtTime);
                        dy = dte.getDate();
                        mn = dte.getMonth() + 1;
                        hh = dte.getHours();
                        mm = dte.getMinutes();
                        ss = dte.getSeconds()
                        ddmm = ((dy < 10) ? '0' : '') + dy + ' / ' + ((mn < 10) ? '0' : '') + mn + ' / ' + dte.getFullYear();
                        sHH = ((hh > 12) ? hh - 12 : hh)
                        sHH = ((sHH < 10) ? '0' : '') + sHH;

                        ul.append('<li class="list-group-item"><div><span class="step">' + j + '&nbsp;</span><a href="#" class="docLatLng"><font style="color: darkblue; font: 15px tahoma;">' + rows[i].Trans_Detail_Name + '</font></a><span style="display:none;">' + rows[i].lat + ', ' + rows[i].lng + '</span><br /><a style="color: #00303f; font: bold 10px verdana;">'+ rows[i].Trans_Type +' - ' + sHH + ":" + ((mm < 10) ? '0' : '') + mm + ":" + ((ss < 10) ? '0' : '') + ss + " " + ((hh > 11) ? 'PM' : 'AM') + '</a><br />Visited Place :<br /><font style="color: darkgreen;">' + add + '</font></div></li>');

                        L.marker([rows[i].lat, rows[i].lng], { title: rows[i].Trans_Detail_Name, icon: new L.NumberedDivIcon({ number: j }) }).addTo(map).bindPopup("" + rows[i].Trans_Type + " Name: " + rows[i].Trans_Detail_Name + "<br /> Visited Time: " + sHH + ":" + ((mm < 10) ? '0' : '') + mm + ":" + ((ss < 10) ? '0' : '') + ss + " " + ((hh > 11) ? 'PM' : 'AM') + "<br /> Visited Place: " + add);
                    }
                }
                map.setView(new L.LatLng(rows[0].lat, rows[0].lng), 13);

                polylinePoints = [];
                var arr = [];
                $.each(rows, function (i, curr) {
                    arr.push([Number(curr.lat), Number(curr.lng)]);
                });
                polylinePoints.push(arr);
                var polyline = L.polyline(polylinePoints, { color: 'green', weight: 8, opacity: 0.5 }).addTo(map);

                s_dte = new Date(rows[0].DtTime);
                s_dy = s_dte.getDate();
                s_mn = s_dte.getMonth() + 1;
                s_hh = s_dte.getHours();
                s_mm = s_dte.getMinutes();
                s_ss = s_dte.getSeconds()
                s_ddmm = ((s_dy < 10) ? '0' : '') + s_dy + ' / ' + ((s_mn < 10) ? '0' : '') + s_mn + ' / ' + s_dte.getFullYear();
                s_sHH = ((s_hh > 12) ? s_hh - 12 : s_hh)
                s_sHH = ((s_sHH < 10) ? '0' : '') + s_sHH;

                e_dte = new Date(rows[rows.length - 1].DtTime);
                e_dy = e_dte.getDate();
                e_mn = e_dte.getMonth() + 1;
                e_hh = e_dte.getHours();
                e_mm = e_dte.getMinutes();
                e_ss = e_dte.getSeconds()
                e_ddmm = ((e_dy < 10) ? '0' : '') + e_dy + ' / ' + ((e_mn < 10) ? '0' : '') + e_mn + ' / ' + e_dte.getFullYear();
                e_sHH = ((e_hh > 12) ? e_hh - 12 : e_hh)
                e_sHH = ((e_sHH < 10) ? '0' : '') + e_sHH;

                $('.time').empty();
                $('.time').append('<span class="col-form-label-sm">Start-Time:<b>' + s_sHH + ":" + ((s_mm < 10) ? '0' : '') + s_mm + ":" + ((s_ss < 10) ? '0' : '') + s_ss + " " + ((s_hh > 11) ? 'PM' : 'AM') + '</b> End-Time:<b>' + e_sHH + ":" + ((e_mm < 10) ? '0' : '') + e_mm + ":" + ((e_ss < 10) ? '0' : '') + e_ss + " " + ((e_hh > 11) ? 'PM' : 'AM') + '</b></span>')
            }
            else {
                clear();
                $.alert('No Records!', 'Alert!');
            }
        }

        function getAdd(url) {
            var tmp = null;
            $.ajax({
                method: 'POST',
                async: false,
                url: url,
                dataType: 'json',
                success: function (data) {
                    tmp = data.display_name;
                }
            });
            return tmp;
        }

        function clear() {
            initMap();
            $('.time').empty();
            $('.calls').empty();
        }

        $(document).on('click', '.docLatLng', function (e) {
            e.preventDefault();

            var doc = $(this).text();

            $.each(map._layers, function (i, item) {
                if (item.options.title == doc) {
                    this.openPopup();
                    map.panTo(this._latlng);
                }
            });

            map.on('popupopen', function (e) {
                var px = map.project(e.target._popup._latlng); // find the pixel location on the map where the popup anchor is
                px.y -= e.target._popup._container.clientHeight / 2; // find the height of the popup container, divide by 2, subtract from the Y axis of marker location
                map.panTo(map.unproject(px), { animate: true }); // pan to new center
            });
        });
    </script>
</body>
</html>

