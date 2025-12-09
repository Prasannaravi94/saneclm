<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Order_booking.aspx.cs" Inherits="MasterFiles_Order_booking" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-EVSTQN3/azprG1Anm3QDgpJLIm9Nao0Yz1ztcQTwFspd3yD65VohhpuuCOmLASjC" crossorigin="anonymous">
    <script src="https://cdn.jsdelivr.net/npm/@popperjs/core@2.9.2/dist/umd/popper.min.js" integrity="sha384-IQsoLXl5PILFhosVNubq5LC7Qb9DXgDA9i+tQ8Zj3iwWAwPtgFTxbJ8NT4GN1R8p" crossorigin="anonymous"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/js/bootstrap.min.js" integrity="sha384-cVKIPhGWiC2Al4u+LWgxfKTRIcfu0JTxR+EQDz/bgldoEyl4H0zUF0QKbrJ0EcQF" crossorigin="anonymous"></script>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.7.1/jquery.min.js"></script>
    <link rel="stylesheet" href="../css/Order_booking.css">
    <link rel="stylesheet" href="https://cdn.datatables.net/2.1.8/css/dataTables.dataTables.css" />

    <link href="https://cdn.datatables.net/1.10.19/css/jquery.dataTables.min.css" rel="stylesheet" />
    <title>Order Status</title>
    <style>
        input[type=text] {
            width: 100%;
            box-sizing: border-box;
            border: 2px solid #ccc;
            border-radius: 4px;
            font-size: 15px;
            background-color: white;
            background-image: url('../images/orderbook/searchicon.png');
            background-position: 10px 6px;
            background-repeat: no-repeat;
            padding: 5px 20px 5px 40px;
        }

        .loader-wrapper {
            top: 0;
            left: 0;
            width: 100vw;
            height: 100vh;
            z-index: 99999;
            background-color: rgba(0, 0, 0, 0.3);
            position: absolute;
        }

        .loaders {
            position: fixed;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            z-index: 1000; /* Ensure it's above other elements */
            background-color: rgba(255, 255, 255, 0.8); /* Optional semi-transparent background */
            padding: 20px;
            border-radius: 10px;
            text-align: center;
        }

        #imageModal {
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0, 0, 0, 0.8);
            justify-content: center;
            align-items: center;
            z-index: 1000;
        }

        #modalImage {
            max-width: 90%;
            max-height: 90%;
            border: 2px solid white;
        }

        #closeButton {
            position: absolute;
            top: 20px;
            right: 20px;
            background-color: red;
            color: white;
            border: none;
            padding: 10px;
            cursor: pointer;
            font-size: 16px;
            border-radius: 5px;
        }
    </style>
</head>
<body>
    <div class="container-fluid p-0">
        <header>
            <nav class="navbar navbar-expand-lg navbar-light sw-bg-color pt-1 pb-0 mb-3">
                <div class="container-fluid">
                    <button class="navbar-toggler" type="button" data-bs-toggle="offcanvas" data-bs-target="#navbarSupportedContent" aria-controls="navbarSupportedContent" aria-expanded="false" aria-label="Toggle navigation">
                        <span class="navbar-toggler-icon"></span>
                    </button>
                    <label class="d-block d-sm-none" style="color: blueviolet;">Order Status </label>
                    <buttton class="d-block d-sm-none btn-primary" style="padding: 6px; border-radius: 8px;" onclick="backtohome()">Home</buttton>
                    <div class="collapse navbar-collapse " id="">
                        <ul class="navbar-nav me-auto mb-2 mb-lg-0">
                            <li class="nav-item px-2">
                                <a class="nav-link active" aria-current="page" href="#" onclick="changetab(0)">Order Status</a>
                            </li>
                            <li class="nav-item px-2 pritab">
                                <a class="nav-link" onclick="changetab(1)">Primary Order</a>
                            </li>
                            <li class="nav-item px-2 sectab">
                                <a class="nav-link" onclick="changetab(2)">Secondary Order</a>
                            </li>
                            <li class="nav-item px-2 appr">
                                <a class="nav-link" href="../Masterfiles/Order_Approval.aspx?sfcode=<%=sfcode%>&div_code=<%=divcode%>">Approval</a>
                            </li>
                        </ul>
                    </div>

                    <div class="offcanvas offcanvas-start " id="navbarSupportedContent">
                        <div class="offcanvas-header" style="border-bottom: 1px solid">
                            <h5 class="offcanvas-title" id="offcanvasExampleLabel">Order Managemant</h5>
                            <button type="button" class="btn-close text-reset" data-bs-dismiss="offcanvas" aria-label="Close"></button>
                        </div>
                        <ul class="navbar-nav  mb-2 mb-lg-0">
                            <%--me-auto--%>
                            <li class="nav-item px-3" style="background-color: #754bc7;">
                                <a class="nav-link active" aria-current="page" href="#" style="color: white;" onclick="changetab(0)">Order Status</a>
                            </li>
                            <li class="nav-item px-3 pritab">
                                <a class="nav-link" onclick="changetab(1)">Primary Order</a>
                            </li>
                            <li class="nav-item px-3 sectab">
                                <a class="nav-link" onclick="changetab(2)">Secondary Order</a>
                            </li>
                            <li class="nav-item px-3 appr">
                                <a class="nav-link" href="../Masterfiles/Order_Approval.aspx?sfcode=<%=sfcode%>&div_code=<%=divcode%>">Approval</a>
                            </li>
                        </ul>
                        <div id="loaderwrapper" class="loader-wrapper" style="display: none;">
                            <div class="loaders">
                                <img src="../images/orderbook/loader-Animation.gif" alt="Loading..." style="width: 100px; height: 100px;"><label style="font-weight: bolder;">Loading.....</label>
                            </div>
                        </div>
                    </div>

                </div>
            </nav>
        </header>

        <div class="px-3">
            <div class="mb-3 row" style="margin-left: auto;">
                <div class="col-lg-6 col-sm-6">
                    <input type="text" class="form-control" id="exampleInputEmail1" name="search" placeholder="Search.." style="width: 300px;" onkeyup="filtertable()">
                </div>

                <div class="col-lg-6 col-sm-6">
                    <%--<input type="date" class="form-control" id="exampleInputdate" style="width:300px;">--%>
                    <div id="reportrange" style="background: #fff; cursor: pointer; padding: 5px 10px; border: 1px solid #ccc; width: 300px;">
                        <i class="fa fa-calendar"></i>&nbsp;
                        <span></span><i class="fa fa-caret-down"></i>
                    </div>

                </div>
            </div>

            <div class="card mx-0">
                <div class="card-body">
                    <div class="table-responsive">
                        <table id="example" class="table" style="width: 100%">
                            <thead class="th-bg-color">
                                <tr>
                                    <%-- <th class="d-block d-sm-none"></th>--%>
                                    <th class="all">Customer Name</th>
                                    <th class="all d-none d-sm-block" style="text-align: center">Created Date</th>
                                    <th class="all" style="text-align: center">Status</th>
                                    <th class="all d-sm-block" style="text-align: center">Action</th>
                                    <!--  
                        <th class="none">Created Date</th>
                        <th class="none">Action</th>-->

                                </tr>
                            </thead>
                            <tbody>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>



        <div class="offcanvas offcanvas-end" tabindex="-1" id="offcanvasRight" aria-labelledby="offcanvasRightLabel" style="width: 450px;">
            <div class="offcanvas-header">
                <h5 id="offcanvasRightLabel th-color">ORDER DETAILS</h5>
                <img src="../images/orderbook/share.png" style="width: 25px; margin-right: -210px;" id="shareButton" />
                <button type="button" class="btn-close text-reset" data-bs-dismiss="offcanvas" aria-label="Close"></button>
            </div>
            <div class="br"></div>
            <div class="offcanvas-body" id="orderDetails">
                <div class="card">
                    <div class="card-body opd">
                        <div class="d-sm-flex mb-3">
                            <div class="circle-3">
                                <p class="mb-0 w-color">
                                    <label id="stksrtname"></label>
                                </p>
                            </div>
                            <div class="ps-2">
                                <h5>
                                    <label id="stockiname"></label>
                                </h5>
                                <p class="mb-0 mt-1 ">
                                    <label id="custname"></label>
                                </p>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-4">
                                <div style="display: flex;">
                                    <%--class="d-sm-flex"--%>
                                    <img src="../images/orderbook/date.svg" alt="date" />
                                    <h5 class="ms-2">
                                        <label id="orddate"></label>
                                    </h5>
                                </div>
                            </div>
                            <div class="col-4">
                                <div style="display: flex;">
                                    <%--class="d-sm-flex"--%>
                                    <img src="../images/orderbook/money.png" alt="tick" />
                                    <h5 class="ms-2">
                                        <label id="ordvalue"></label>
                                    </h5>
                                </div>
                            </div>
                            <div class="col-4">
                                <div style="display: flex;">
                                    <%--class="d-sm-flex"--%>
                                    <img src="../images/orderbook/orderid.png" alt="tick" />
                                    <h5 class="ms-2">
                                        <label id="ordid"></label>
                                    </h5>
                                </div>
                            </div>
                            <%-- <div class="col-4">
                                <div style="display: flex; margin-top: 15px;">
                                 
                                    <img src="../images/orderbook/discount.svg" alt="tick" style="width: 25px;" />
                                    <h5 class="ms-2" style="margin-top: 5px;">
                                        <label id="rgssg">5</label>
                                    </h5>
                                </div>
                            </div>
                            <div class="col-4">
                                <div style="display: flex; margin-top: 15px;">
                                  
                                    <img src="../images/orderbook/dollar.svg" alt="tick" style="width: 25px;" />
                                    <h5 class="ms-2" style="margin-top: 5px;">
                                        <label id="sdgsdg">5495</label>
                                    </h5>
                                </div>
                            </div>--%>
                        </div>

                    </div>
                </div>
                <div id="ordprods">
                    <%--<div class="card odl"><div class="card-header"><h5 class="th-color">Rabry 20 Tablets</h5></div>
                <div class="card-body"><div class="row mb-3"><div class="col-6"><div class="row"><div class="col-6">Rate</div><div class="col-6"> <p class="mb-0"><span class="blk-color me-3"> :</span>20</p></div></div></div>
              <div class="col-6"><div class="row"><div class="col-6">Discount</div><div class="col-6"> <p class="mb-0"><span class="blk-color me-3"> :</span>20%</p></div></div></div></div>
              <div class="row"><div class="col-6"><div class="row"><div class="col-6">Order Val</div><div class="col-6"> <p class="mb-0"><span class="blk-color me-3"> :</span>2000</p></div></div></div>
              <div class="col-6"><div class="row"><div class="col-6">Order Oty</div><div class="col-6"> <p class="mb-0"><span class="blk-color me-3"> :</span>1000</p></div></div></div></div></div>
              <div class="card-footer"><h5 class="mb-2">Remarks</h5><p class="mb-0">Representative part or a single item from a larger  whole or group especially when presented for </p></div></div>
                    --%>
                </div>
                <div style="border: 1px solid #ddd; padding: 10px; border-radius: 5px; max-width: 400px; display: none" id="atchdet"></div>
                <div id="imageModal">
                    <button id="closeButton">Close</button>
                    <img id="modalImage" />
                </div>
                <br />
                <div id="totvals" class="card-body opd">
                    <div class="">
                        <div class="row mb-3">
                            <div class="col-1">
                            </div>
                            <div class="col-11">
                                <div class="row">
                                    <div class="col-8">Order Value</div>
                                    <div class="col-4">
                                        <p class="mb-0"><span class="blk-color me-3">:</span><label id="ordval"></label></p>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row mb-3">
                            <div class="col-1">
                            </div>
                            <div class="col-11">
                                <div class="row">
                                    <div class="col-8">Discount (<label id="discper"></label>%)</div>
                                    <div class="col-4">
                                        <p class="mb-0"><span class="blk-color me-3">:</span><label id="discval"></label></p>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row mb-3">
                            <div class="col-1">
                            </div>
                            <div class="col-11">
                                <div class="row">
                                    <div class="col-8">Gross Value</div>
                                    <div class="col-4">
                                        <p class="mb-0"><span class="blk-color me-3">:</span><label id="grossval"></label></p>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>


                </div>


            </div>
            <label id="accessname" style="font-size: 16px; margin-top: 25px; background: #ff9494;"></label>
            <div id="rejection" style="display: none; height: 70px; background: #c9c9c9;">
                Reject Reason :
                <label id="rejectreason" style="font-size: 16px; color: red"></label>
            </div>
        </div>
        <div id="alertbox" class="loader-wrapper" style="display: none;">
            <div class="loaders d-block d-sm-none" style="background-color: #ffffff; padding: 5px 12px 5px 14px;">
                <img src="../images/orderbook/access_denied.png" style="width: 200px; height: 200px;" />
                <label style="font-weight: bolder;" class="alertmsg">Contact Your Admin</label>
                <img src="../images/order book/back button.png" style="width: 120px;" onclick="backtohome()" />
            </div>
            <div class="loaders d-none d-sm-block" style="background-color: #ffffff; padding: 5px 12px 5px 14px; height: 280px; width: 250px;">
                <img src="../images/orderbook/access_denied.png" style="width: 200px; height: 200px;" />
                <label style="font-weight: bolder;" class="alertmsg">Contact Your Admin</label>
                <img src="../images/orderbook/back button.png" style="width: 120px;" onclick="backtohome()" />
            </div>
        </div>
    </div>
    <script src="https://cdn.datatables.net/2.1.8/js/dataTables.js"></script>

    <script src="https://code.jquery.com/jquery-3.3.1.js"></script>
    <script src="https://cdn.datatables.net/1.10.19/js/jquery.dataTables.min.js"></script>
    <script src="https://cdn.datatables.net/responsive/2.2.3/js/dataTables.responsive.min.js"></script>
    <!-- for date range -->
    <script type="text/javascript" src="https://cdn.jsdelivr.net/jquery/latest/jquery.min.js"></script>
    <script type="text/javascript" src="https://cdn.jsdelivr.net/momentjs/latest/moment.min.js"></script>
    <script type="text/javascript" src="https://cdn.jsdelivr.net/npm/daterangepicker/daterangepicker.min.js"></script>
    <link rel="stylesheet" type="text/css" href="https://cdn.jsdelivr.net/npm/daterangepicker/daterangepicker.css" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/html2canvas/1.4.1/html2canvas.min.js"></script>

    <script type="text/javascript">
        $(function () {

            var start = moment().subtract(6, 'days');
            var end = moment();

            function cb(start, end) {
                $('#reportrange span').html(start.format('DD/MM/YYYY') + ' - ' + end.format('DD/MM/YYYY'));
                fdt = start.format('YYYY-MM-DD');
                tdt = end.format('YYYY-MM-DD');
                loadtable();
            }

            $('#reportrange').daterangepicker({
                startDate: start,
                endDate: end,
                ranges: {
                    'Today': [moment(), moment()],
                    'Yesterday': [moment().subtract(1, 'days'), moment().subtract(1, 'days')],
                    'Last 7 Days': [moment().subtract(6, 'days'), moment()],
                    'Last 30 Days': [moment().subtract(29, 'days'), moment()],
                    'This Month': [moment().startOf('month'), moment().endOf('month')],
                    'Last Month': [moment().subtract(1, 'month').startOf('month'), moment().subtract(1, 'month').endOf('month')]
                }
            }, cb);

            cb(start, end);

        });
    </script>
    <script type="text/javascript">
        var Allorders = [], Orders = [], fdt = '', tdt = '';
        const Sf_code = '<%=sfcode%>';
        const Div_code = '<%=divcode%>';
        $(document).ready(function () {
            loadaccess();
            if (Sf_code.startsWith('MGR')) { $('.appr').show(); } else { $('.appr').hide(); }
            var table = $('#example').DataTable({
                responsive: {
                    details: {
                        type: 'column'
                    }
                },
                scrollX: true,
                scrollCollapse: true,
                scrollY: '500px',
                columnDefs: [{
                    className: 'control',
                    orderable: false,
                    targets: 0
                }],
                searching: false,

                order: [1, 'asc']
            });

            $('#btn-show-all-doc').on('click', expandCollapseAll);

            function expandCollapseAll() {
                table.rows('.parent').nodes().to$().find('td:first-child').trigger('click').length ||
                    table.rows(':not(.parent)').nodes().to$().find('td:first-child').trigger('click')
            }



        });
        $('#atchdet').on('click', '#preview', function () {
            attachEventListeners(this);
        });

        // Function to add event listeners and open the modal
        function attachEventListeners(preview) {
            const imageModal = document.getElementById('imageModal');
            const modalImage = document.getElementById('modalImage');
            const closeButton = document.getElementById('closeButton');

            if (preview && modalImage && imageModal) {

                modalImage.src = preview.src;

                imageModal.style.display = 'flex';

                closeButton.addEventListener('click', function () {
                    imageModal.style.display = 'none';
                });

                imageModal.addEventListener('click', function (event) {
                    if (event.target === imageModal) {
                        imageModal.style.display = 'none';
                    }
                });
            }
        }
        function backtohome() {
            var dAY = moment();
            var mon = dAY.format('MM');
            var yer = dAY.format('YYYY');
            const sfcode = '<%=sfcode%>'; // Get the value rendered from the server
            const result = sfcode.startsWith('MR') ? '1' : '2';
            window.location.href = "../MasterFiles/Dashboard_Menu.aspx?sfcode=<%=sfcode%>&cMnth=" + mon + "&cYr=" + yer + "&Div_code=<%=divcode%>&sf_type=" + result + "";
        }
        function changetab(th) {
            $('#loaderwrapper').show();
            if (th == 1) {
                window.location.href = "../Masterfiles/priorder_booking.aspx?sfcode=<%=sfcode%>&div_code=<%=divcode%>";
            } else if (th == 2) {
                window.location.href = "../Masterfiles/secorder_booking.aspx?sfcode=<%=sfcode%>&div_code=<%=divcode%>";
            } else if (th == 0) {
                window.location.href = "../Masterfiles/order_booking.aspx?sfcode=<%=sfcode%>&div_code=<%=divcode%>";
            }
        }
        function filtertable() {
            var input, filter, table, tr, td, i, txtValue;
            input = document.getElementById("exampleInputEmail1");
            filter = input.value.toUpperCase();
            table = document.getElementById("example");
            tr = table.getElementsByTagName("tr");

            for (i = 1; i < tr.length; i++) {
                tr[i].style.display = "none";
                let td1 = tr[i].getElementsByTagName("td")[0];
                let td3 = tr[i].getElementsByTagName("td")[2];
                if (td1 || td3) {
                    let txtValue1 = td1 ? (td1.textContent || td1.innerText) : "";
                    let txtValue3 = td3 ? (td3.textContent || td3.innerText) : "";

                    if (txtValue1.toUpperCase().indexOf(filter) > -1 || txtValue3.toUpperCase().indexOf(filter) > -1) {
                        tr[i].style.display = "";
                    }
                }
            }
        }
        function loadtable() {
            <%--var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }--%>
            $.ajax({
                type: "POST",
                url: "Order_booking.aspx/loadtable",
                async: false,
                data: "{'fdt':'" + fdt + "','tdt':'" + tdt + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    Allorders = JSON.parse(data.d) || [];
                    Orders = Allorders;
                    reloadtable();
                },
                error: function (response) { }
            });
        }
        function loadaccess() {
            <%--var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }--%>
            $.ajax({
                type: "POST",
                url: "Order_booking.aspx/loadaccess",
                async: false,
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var access = JSON.parse(data.d) || [];
                    if (access[0].Order_Needed == 1) {
                        $('#alertbox').show();
                    } else if (access[0].Order_Needed == 0) {
                        if (access[0].Pri_Sec_Needed == 0) {
                            $('.pritab').show();
                            $('.sectab').hide();
                        } else if (access[0].Pri_Sec_Needed == 1) {
                            $('.pritab').hide();
                            $('.sectab').show();
                        } else if (access[0].Pri_Sec_Needed == 2) {
                            $('.pritab').show();
                            $('.sectab').show();
                        }
                        else if (access[0].Pri_Sec_Needed == -1) {
                            $('.pritab').hide();
                            $('.sectab').hide();
                        }
                    }
                },
                error: function (response) { }
            });
        }
        function reloadtable() {
            $('#example tbody').html('');
            var str = '';
            if (Orders.length > 0) {
                for (var i = 0; i < Orders.length; i++) {
                    var staclr = '', stats = '', orderty = '';
                    if (Orders[i].approve_flag == 0 || Orders[i].approve_flag == 1) { staclr = 'y', stats = 'MGR Pending'; }
                    else if (Orders[i].approve_flag == 3) { staclr = 'y', stats = 'Admin Pending'; }
                    else if (Orders[i].approve_flag == 4) { staclr = 'g', stats = 'Approved'; }
                    else if (Orders[i].approve_flag == -1) { staclr = 'r', stats = 'Rejected'; }
                    if (Orders[i].ordertype == 'Primary') { orderty = 'circle-1'; } else { orderty = 'circle-2' }
                    str = '<tr>/*< td class="d-block d-sm-none" ></td>*/<td><div class="d-sm-flex"><div class=' + orderty + '><p class="mb-0 w-color">' + Orders[i].ordertype.substring(0, 1) + '</p></div><div class="ps-2"><h5>' + Orders[i].Stockist_Name + '</h5> ' +
                        '<p class="mb-0 mt-1 ">' + Orders[i].DHP_Name + ' - (' + Orders[i].ordertype + ')</p></div><div class="ps-2 d-block d-sm-none"><h5>' + Orders[i].Order_Date + '</h5></div></div></td><td class="d-none d-sm-block" style="text-align:center">' + Orders[i].Order_Date + '</td><td  style="text-align:center"><span class="badge ' + staclr + '-color blk-color">' + stats + '</span></td> ' +
                        '<td class="d-sm-block" data-bs-toggle="offcanvas" data-bs-target="#offcanvasRight" style="text-align:center" onclick="viewordlist(\'' + Orders[i].Trans_SlNo + '\')"><img src="../images/orderbook/eyeicon.svg"><span class="th-color ms-1 pointer">View</span></td> ' +
                        '<!-- <td class="">22/10/2023</td><td class="" data-bs-toggle="offcanvas" data-bs-target="#offcanvasRight"><img src="../images/orderbook/eyeicon.svg"><span class="th-color ms-1 pointer">View</span></td> --></tr > ';
                    $('#example tbody').append(str);
                }
            }
            else {
                str = '<tr><td colspan="4" style="text-align:center;">No Data Found...</td></tr>';
                $('#example tbody').append(str);
            }

        }
        var ordno = '';
        function viewordlist(Trans_SlNo) {

            ordno = Trans_SlNo;
            <%--var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }--%>
            $.ajax({
                type: "POST",
                url: "Order_booking.aspx/viewordlist",
                async: false,
                data: "{'Trans_SlNo':'" + Trans_SlNo + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var prodlist = JSON.parse(data.d) || [];
                    if (prodlist.length > 0) {
                        $('#stockiname').html(prodlist[0].Stockist_Name);
                        $('#stksrtname').html(prodlist[0].ordertype.substring(0, 1));
                        $('#custname').html(prodlist[0].DHP_Name + '  [' + prodlist[0].ordertype + ']');
                        $('#orddate').html(prodlist[0].order_date);
                        $('#ordid').html(prodlist[0].Trans_SlNo);

                        $('#ordprods').html('');
                        var str = '', totord = 0;
                        for (var j = 0; j < prodlist.length; j++) {
                            str += '<div class="card odl"><div class="card-header"><h5 class="th-color">' + prodlist[j].Product_Name + '</h5></div> ' +
                                '<div class="card-body" ><div class="row mb-3"><div class="col-6"><div class="row"><div class="col-6">Rate</div><div class="col-6"> <p class="mb-0"><span class="blk-color me-3"> :</span>' + prodlist[j].Order_Rate + '</p></div></div></div>' +
                                '<div class="col-6"><div class="row"><div class="col-6">FOC</div><div class="col-6"> <p class="mb-0"><span class="blk-color me-3"> :</span>' + prodlist[j].Order_Free_Qty + '</p></div></div></div></div> ' +
                                '<div class="row"><div class="col-6"><div class="row"><div class="col-6">Value</div><div class="col-6"> <p class="mb-0"><span class="blk-color me-3"> :</span>' + prodlist[j].Order_value + '</p></div></div></div>' +
                                '<div class="col-6"><div class="row"><div class="col-6">Qty</div><div class="col-6"> <p class="mb-0"><span class="blk-color me-3"> :</span>' + prodlist[j].Order_Sal_Qty + '</p></div></div></div></div></div >' +
                                '<div class="card-footer"><h5 class="mb-2">Remarks :</h5><p class="mb-0">' + prodlist[j].Remarks + '</p></div></div>';
                            totord += prodlist[j].Order_value;

                        }
                        var grsval = (prodlist[0].grsval === 0) ? totord : prodlist[0].grsval;
                        $('#ordvalue').html(grsval.toFixed(2));
                        $('#ordprods').append(str);

                        $('#ordval').html(prodlist[0].netval.toFixed(2));
                        $('#discval').html(prodlist[0].disval.toFixed(2));
                        $('#discper').html(prodlist[0].discper.toFixed(2));
                        $('#grossval').html(prodlist[0].grsval.toFixed(2));

                        //if (prodlist[0].approve_flag == '-1') {
                        //    $('#rejectreason').html((prodlist[0].reject_Reason).trim()); $('#rejection').show();
                        //}
                        //else if (prodlist[0].approve_flag == '4') {
                        //    $('#rejection').hide();
                        //}
                        //else {
                        //    $('#rejection').hide();
                        //}

                      

                        if (prodlist[0].approve_flag == '-1') {
                            $('#rejectreason').show(); $('#rejectreason').html((prodlist[0].reject_Reason).trim()); $('#rejection').show(); $('#accessname').show(); $('#accessname').html('Rejected By ' + prodlist[0].access_name);
                        }
                        else if (prodlist[0].approve_flag == '4') {
                            $('#rejection').hide(); $('#accessname').hide();
                        }
                        else {
                            $('#rejectreason').hide(); $('#rejection').hide(); $('#accessname').html('Pending With ' + prodlist[0].access_name); $('#accessname').show();
                        }

                        if (prodlist[0].acces == '<%=sfcode%>') { $('#Approv').prop("disabled", false); $('#reject').prop("disabled", false); $('#accessname').hide(); }
                        else { $('#Approv').prop("disabled", true); $('#reject').prop("disabled", true); }
                        if (prodlist[0].attachname != '') {
                            const { origin } = window.location;
                            $('#atchdet').html('');
                            var str = '<h5>Attachments</h5><div style="display: flex; align-items: center; gap: 10px;"><img id = "preview" src = "' + origin + '/orderbookattach/' + prodlist[0].subfold + '/' + prodlist[0].attachname + ' " style = "width: 100px; height: auto; border-radius: 5px; cursor: pointer;" > ' +
                                '<div><p style="margin: 0; font-weight: bold;">Name: ' + prodlist[0].attachname + '</p> ' +
                                '<button class="d-none d-lg-block" style="text-decoration: none; padding: 5px 10px; background-color: #008CBA; color: white; border: none; border-radius: 5px; cursor: pointer;"  ' +
                                ' onclick=\'downloadImage("' + origin + '/orderbookattach/' + prodlist[0].subfold + '/' + prodlist[0].attachname + '", "' + prodlist[0].attachname + '")\'>Download</button></div></div> ';
                            $('#atchdet').append(str);
                            $('#atchdet').show();

                        } else {
                            $('#atchdet').hide();
                        }
                    } else {
                        $('#ordprods').html('');
                    }

                },
                error: function (response) { }
            });
        }
        document.getElementById('shareButton').addEventListener('click', () => {
            const orderDetails = document.getElementById('orderDetails');

            // Temporarily adjust the `div` to show all content for capturing
            const originalStyle = orderDetails.style.overflow;
            orderDetails.style.overflow = 'visible'; // Make all content visible
            orderDetails.style.height = 'auto'; // Expand the div to its full height

            html2canvas(orderDetails, { scrollY: -window.scrollY, windowWidth: orderDetails.scrollWidth }).then(canvas => {
                // Restore original styles
                orderDetails.style.overflow = originalStyle;

                canvas.toBlob(imageBlob => {
                    const file = new File([imageBlob], 'order-details' + ordno + '.png', { type: 'image/png' });

                    if (navigator.canShare && navigator.canShare({ files: [file] })) {
                        navigator
                            .share({
                                files: [file],
                                title: 'Order Details',
                                text: 'Please find the attached order details.',
                            })
                            .then(() => console.log('Shared successfully!'))
                            .catch(error => console.error('Error sharing:', error));
                    } else {
                        alert('Sharing files is not supported on this device.');
                    }
                }, 'image/png');
            });
        });
        function downloadImage(imageSrc, fileName) {
            fetch(imageSrc, { mode: 'cors' }) // Ensure CORS is enabled for the external resource
                .then(response => {
                    if (!response.ok) {
                        throw new Error('Network response was not ok');
                    }
                    return response.blob(); // Convert the response to a blob
                })
                .then(blob => {
                    const url = URL.createObjectURL(blob); // Create a temporary URL for the blob
                    const a = document.createElement('a'); // Create a download link
                    a.href = url;
                    a.download = fileName; // Set the filename for the download
                    document.body.appendChild(a); // Append the link to the DOM
                    a.click(); // Trigger the download
                    document.body.removeChild(a); // Clean up
                    URL.revokeObjectURL(url); // Release the URL
                })
                .catch(error => {
                    console.error('There was a problem with the fetch operation:', error);
                });
        }

    </script>
</body>
</html>

