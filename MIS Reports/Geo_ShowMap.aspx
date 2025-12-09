<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Geo_ShowMap.aspx.cs" Inherits="MasterFiles_Geo_ShowMap"
    EnableEventValidation="false" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, shrink-to-fit=no" />
    <title>Tagged Doctors</title>
    <link rel="icon" href="../Images/favicon.ico" />
    <link href="../css/bootstrap-4.3.1-dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="../css/jquery.dataTables.min.css" rel="stylesheet" />
    <link href="../css/Font-Awesome-4.7.0/css/font-awesome.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://unpkg.com/leaflet@1.6.0/dist/leaflet.css" integrity="sha512-xwE/Az9zrjBIphAcBb3F6JVqxf46+CDLwfLMHloNu6KEQCAWi6HcDUbeOfBIptF7tcCzusKFjFw2yuvEpDL9wQ==" crossorigin="" />
    <style>
        html,
        body,
        .full-height {
            height: 100% !important;
        }

        body {
            padding: 0;
            margin: 0;
            overflow: hidden;
        }

        .grdHeader {
            display: none !important;
        }
    </style>
</head>
<body>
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
    <form id="form1" runat="server" class="full-height">
        <div class="container-fluid p-0 h-100">
            <div class="row h-100">
                <div class="col-lg-8 h-100">
                    <div id="dvMap" class="full-height w-100"></div>
                </div>
                <div class="col-lg-4 p-0">
                    <br />
                    <div class="row">
                        <div class="col-lg-12">
                            <asp:Label ID="lblFF" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="row">
                        <br />
                        <div class="col-lg-12">
                            <asp:Label ID="lblMode" runat="server"></asp:Label>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-lg-11">
                            <table id="grdDoctors" class="table table-bordered tbSSBFS" width="100%" runat="server"></table>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div style="display: none">
            <asp:GridView ID="GVMap" runat="server" Width="0px" Height="0px" HorizontalAlign="Center"
                BorderWidth="1" CellPadding="2" EmptyDataText="No Data found for View" AutoGenerateColumns="false">
                <HeaderStyle Font-Bold="False" />
                <SelectedRowStyle BackColor="BurlyWood" />
                <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                <HeaderStyle BorderWidth="1" />
                <Columns>
                    <asp:TemplateField HeaderText="S.No" HeaderStyle-BorderWidth="1" HeaderStyle-Font-Size="8pt"
                        ItemStyle-BorderWidth="1" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:Label ID="lblSNo" runat="server" Font-Size="9pt" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Doctor name" HeaderStyle-BorderWidth="1" HeaderStyle-Font-Size="8pt"
                        ItemStyle-BorderWidth="1" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="txtQty" runat="server" Font-Size="9pt" Text='<%#Eval("listeddr_Name")%>'></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="lat" HeaderStyle-BorderWidth="1" HeaderStyle-Font-Size="8pt"
                        ItemStyle-BorderWidth="1" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="lat" runat="server" Font-Size="9pt" Text='<%#Eval("lat")%>'></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Address" ItemStyle-Width="70" HeaderStyle-BorderWidth="1"
                        HeaderStyle-Font-Size="8pt" ItemStyle-BorderWidth="1" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="GeoAddrs" runat="server" Font-Size="9pt" Text='<%#Eval("listeddr_address1")%>'></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="long" HeaderStyle-BorderWidth="1" HeaderStyle-Font-Size="8pt"
                        ItemStyle-BorderWidth="1" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="long" runat="server" Font-Size="9pt" Text='<%#Eval("long")%>'></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Date" HeaderStyle-BorderWidth="1" HeaderStyle-Font-Size="8pt"
                        ItemStyle-BorderWidth="1" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="Activity_Date" runat="server" Font-Size="9pt" Text='<%#Eval("ListedDr_Created_Date", "{0:dd/MM/yyyy}")%>'></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="test" HeaderStyle-BorderWidth="1" HeaderStyle-Font-Size="8pt"
                        ItemStyle-BorderWidth="1" ItemStyle-HorizontalAlign="Center">
                        <ItemTemplate>
                            <asp:TextBox ID="Activity_Date1" runat="server" Font-Size="9pt" Text="test"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                    BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                    VerticalAlign="Middle" />
            </asp:GridView>
        </div>
    </form>
    <script src="../JsFiles/jquery-3.4.1.js"></script>
    <script src="../JsFiles/jquery-ui.js"></script>
    <script src="../assets/js/popper.min.js"></script>
    <script src="../css/bootstrap-4.3.1-dist/js/bootstrap.min.js"></script>
    <script src="../JsFiles/jquery.dataTables.min.js"></script>
    <script type="text/javascript" src="../JsFiles/moment.min.js"></script>
    <script src="https://unpkg.com/leaflet@1.6.0/dist/leaflet.js" integrity="sha512-gZwIG9x3wUXg2hdXF6+rVkLF/0Vi9U8D2Ntg4Ga5I5BZpVkVxlJWbSQtXPSiUTtC0TjtGOmxa1AJPuV0CPthew==" crossorigin=""></script>
    <script type="text/javascript">
        var rows = [];
        var map;

        window.onload = function () {
            rows = [];
            rows = $("#GVMap > tbody > tr").map(function () {
                var row = $(this);
                return [$(this).map(function () {
                    var doc = row.find('input:eq(0)').val();
                    var lat = row.find('input:eq(1)').val();
                    var long = row.find('input:eq(3)').val();
                    var add = row.find('input:eq(2)').val();
                    return [doc, lat, long, add];
                }).get()];
            }).get();

            map = L.map('dvMap', {
                attributionControl: false,
                zoom: 18,
                minZoom: 7,
                maxZoom: 22,
                zoomControl: true
            }).setView([rows[0][1], rows[0][2]], 13);

            mapLink =
            '<a href="http://openstreetmap.org">OpenStreetMap</a>';
            L.tileLayer(
          'http://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
              attribution: '&copy; ' + mapLink + ' Contributors',
              maxZoom: 22,
              maxNativeZoom: 19
          }).addTo(map);

            L.Control.Watermark = L.Control.extend({
                onAdd: function (map) {
                    var img = L.DomUtil.create('img');

                    img.src = '../Images/logo.png';
                    img.style.width = '200px';

                    return img;
                },

                onRemove: function (map) {
                    // Nothing to do here
                }
            });

            L.control.watermark = function (opts) {
                return new L.Control.Watermark(opts);
            }

            L.control.watermark({ position: 'bottomleft' }).addTo(map);
        }

        $(document).ready(function () {

            $(document).ajaxStart(function () {
                $('#loader').css("display", "block")
            })['ajaxStop'](function () {
                $('#loader').css("display", "none")
            });

            rows = rows.sort();

            $('#grdDoctors').empty();
            $('#grdDoctors').append("<thead class='grdHeader'><tr style='background-color:White;'><th scope='col'>S.No</th><th class='grdHeader' scope='col'>latlong</th><th scope='col'>Doctors</th><th scope='col'>View</th><tbody>");
            for (var i = 0; i < rows.length; i++) {
                var sno = i + 1;
                $('#grdDoctors').append("<tr><td><span id='lblSNo_" + i + "'>" + sno + "</span></td>"
                + " <td class='grdHeader'><span id='latlong' class='latlong_" + i + "'>" + rows[i][1] + ', ' + rows[i][2] + "</span></td> "
                + " <td class='grdHeader'><span id='drName_" + i + "'>" + rows[i][0] + "</span></td> "
                + " <td><a class='view' title='View' href='#'>" + rows[i][0] + " <i class=\"fa fa-map-marker\"></i></a></td></tr> ");
            }

            $('#grdDoctors').append("</tbody>");

            $('#grdDoctors').DataTable({
                //"destroy": true,
                //"paging": false,
                //"ordering": false,
                //"info": false,
                //"searching": false,
                //"scrollY": "500px",
                //"scrollCollapse": true,
                dom: 'Bfrtip',
                destroy: true,
                ordering: false,
                info: false,
                searching: false,
                deferRender: true,
                scrollY: '500',
                scrollX: true,
                paging: false
            });

            for (var i = 0; i < rows.length; i++) {
                var doc = rows[i][0];
                var url = "//nominatim.openstreetmap.org/reverse?format=json&lon=" + rows[i][2] + '&lat=' + rows[i][1] + "";

                $.ajax({
                    url: url,
                    async: false,
                    dataType: 'json',
                    success: function (data) {
                        L.marker([rows[i][1], rows[i][2]]).addTo(map).bindPopup("Doctor Name : " + rows[i][0] + "<br /> Address  : " + data.display_name).openPopup();
                    }
                });
            }
        });

        $(document).on('click', '.view', function (e) {
            var row = $(this).closest("tr");
            var latlng = row.find('span:eq(1)').text();
            var doc = row.find('span:eq(2)').text();

            var coordinates = latlng.split(", ");
            coordinates[0] = parseFloat(coordinates[0]);
            coordinates[1] = parseFloat(coordinates[1]);
            console.log(coordinates)

            var marker;

            var url = "//nominatim.openstreetmap.org/reverse?format=json&lon=" + coordinates[1] + '&lat=' + coordinates[0] + "";
            $.ajax({
                url: url,
                async: false,
                dataType: 'json',
                success: function (data) {
                    marker = new L.Marker(coordinates);
                    map.addLayer(marker);
                    marker.bindPopup("Name : " + doc + "<br /> Address  : " + data.display_name).openPopup();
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
