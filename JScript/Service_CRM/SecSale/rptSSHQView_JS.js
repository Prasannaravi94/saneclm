var ArrHQDet = {};
var dataTableSt;
var ColMonth = '';
var ArrSale = {};
var ArrMonth = [];
var Prd_Type = '';
var ArrBrand = [];
var prd_SecSale = '';
var strMsg = '';
var DDl_Opt = '';
var Active_Val = [];
var DeAct_Val = 0;
$(document)['ready'](function () {
    $('.modal')['ajaxStart'](function () {
        $(this)['show']()
    })['ajaxStop'](function () {
        $(this)['hide']()
    });
    //GetHQ_Det();
    GetRecordDet();
    var _0xf5dexd = $('#SS_DivCode')['val']();
    var _0xf5dexe = GetParameterValues('sf_code');
    var _0xf5dexf = GetParameterValues('sf_name');
    var _0xf5dex10 = GetParameterValues('Frm_Month');
    var _0xf5dex11 = GetParameterValues('Frm_year');
    var _0xf5dex12 = GetParameterValues('To_Month');
    var _0xf5dex13 = GetParameterValues('To_year');
    DDl_Opt = '2';

    function _0xf5dex14() {
        var _0xf5dex15 = window['location']['search'];
        var _0xf5dex16 = /([^?&=]*)=([^&]*)/g;
        var _0xf5dex17 = {};
        var _0xf5dex18 = null;
        while (_0xf5dex18 = _0xf5dex16['exec'](_0xf5dex15)) {
            _0xf5dex17[_0xf5dex18[1]] = decodeURIComponent(_0xf5dex18[2])
        };
        return _0xf5dex17
    }
    var _0xf5dex17 = _0xf5dex14();
    try {
        var _0xf5dex19 = JSON['parse'](_0xf5dex17.PrdParam);
        ArrBrand = _0xf5dex19;
        var _0xf5dex1a = [];
        _0xf5dex1a = ArrBrand[0]['split']('^');
        if ($['trim'](_0xf5dex1a[0]) == 'chkBrand') {
            Prd_Type = 'B';
            prd_SecSale = _0xf5dex1a[1];
            strMsg = 'Brand Wise'
        } else {
            if ($['trim'](_0xf5dex1a[0]) == 'chkGroup') {
                Prd_Type = 'G';
                prd_SecSale = _0xf5dex1a[1];
                strMsg = 'Group Wise'
            } else {
                if ($['trim'](_0xf5dex1a[0]) == 'chkCategory') {
                    Prd_Type = 'C';
                    prd_SecSale = _0xf5dex1a[1];
                    strMsg = 'Category Wise'
                }
            }
        }
    } catch (err) { };
    var _0xf5dex1b = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec'];
    var _0xf5dex1c = parseInt(_0xf5dex10 - 1);
    var _0xf5dex1d = parseInt(_0xf5dex12 - 1);
    var _0xf5dex1e = _0xf5dex1b[_0xf5dex1c];
    var _0xf5dex1f = _0xf5dex1b[_0xf5dex1d];
    if (_0xf5dex10 != _0xf5dex12) {
        ColMonth = _0xf5dex1e + '-' + _0xf5dex1f
    } else {
        ColMonth = _0xf5dex1e + '-' + _0xf5dex1f
    };
    var _0xf5dex20 = '' + strMsg + ' SS-HQ Report From ' + _0xf5dex1e + ' ' + _0xf5dex11 + ' to ' + ' ' + _0xf5dex1f + ' ' + ' ' + _0xf5dex13;
    var _0xf5dex21 = '<span style=\'color:#ff28f6\'>Field Force Name :</span><span style=\'color:#c17111\'> ' + _0xf5dexf + '</span>';
    $('#lblStock')['html'](_0xf5dex20);
    $('#lblField')['html'](_0xf5dex21);
    var _0xf5dex22 = (parseInt(_0xf5dex13) - parseInt(_0xf5dex11)) * 12 + parseInt(_0xf5dex12) - parseInt(_0xf5dex10);
    var _0xf5dex23 = parseInt(_0xf5dex10);
    var _0xf5dex24 = parseInt(_0xf5dex11);
    if (_0xf5dex22 >= 0) {
        for (var _0xf5dex25 = 1; _0xf5dex25 <= _0xf5dex22 + 1; _0xf5dex25++) {
            var _0xf5dex1c = parseInt(_0xf5dex23 - 1);
            var _0xf5dex1e = _0xf5dex1b[_0xf5dex1c];
            var _0xf5dex26 = _0xf5dex1e;
            ArrMonth['push'](_0xf5dex26);
            _0xf5dex23 = _0xf5dex23 + 1;
            if (_0xf5dex23 == 13) {
                _0xf5dex23 = 1;
                _0xf5dex24 = _0xf5dex24 + 1
            }
        }
    }
});



function GetRecordDet() {
    var _0xf5dex2b = {};
    var _0xf5dex2c = '';
    $['ajax']({
        type: 'POST',
        contentType: 'application/json; charset=utf-8',
        url: '../MasterFiles/webservice/Stockist_WebService.asmx/Get_Brandwise_Prd_SSHQ',
        data: '{}',
        dataType: 'json',
        success: function (_0xf5dex19) {
            dataTableSt = _0xf5dex19['d']['dtSSHQ'];
            if (dataTableSt['length'] > 0) {

                var _0xf5dex2d = ['Brand_Name', 'Prod_Name', 'Pack', 'Rate'];
                //var _0xf5dex2e = getPivotArray_Test(dataTableSt, _0xf5dex2d, 'VST', 'Value');

                var _0xf5dex30 = '<table id="tblSecsale" class="table table-bordered table-striped" style="min-width:95%;max-width:100%">';
                _0xf5dex30 += '<tr>';
                _0xf5dex30 += '<th rowspan="2" style="background-color: #0097AC;">Sl No</th>';
                _0xf5dex30 += '<th rowspan="2" style="background-color: #0097AC;">Group Name</th>';
                _0xf5dex30 += '<th rowspan="2" style="background-color: #0097AC;">Product Name</th>'
                _0xf5dex30 += '<th rowspan="2" style="background-color: #0097AC;">Pack</th>'
                _0xf5dex30 += '<th rowspan="2" style="background-color: #0097AC;">Rate</th>'

                for (var _0xf5dex33 = 0; _0xf5dex33 < ArrMonth['length']; _0xf5dex33++) {
                    _0xf5dex30 += '<th colspan="2" style="background-color: #0097AC;">' + ArrMonth[_0xf5dex33] + '</th>'
                };
                _0xf5dex30 += '</tr>';
                _0xf5dex30 += '<tr>';
                for (var _0xf5dex33 = 0; _0xf5dex33 < ArrMonth['length']; _0xf5dex33++) {
                    _0xf5dex30 += '<th style="background-color: #0097AC;">Qty</th><th style="background-color: #0097AC;">Value</th>';
                }
                _0xf5dex30 += '</tr>';

                var _0xf5dex55;
                var _0xf5dex56 = 0;
                var _0xf5dex5S = [];
                var _0xf5dexSP = "";
                var IsRowSpan = 0;

                //var clickId = [];
                //$.each(dataTableSt, function (index, value) {
                //    var item = JSON.parse(value);
                //    if (clickId.indexOf(item.Brand_code) === -1) {
                //        clickId.push(item.Brand_code);
                //    }
                //});
                //console.log(clickId);
                for (var RowNum = 0; RowNum < dataTableSt['length']; RowNum++) {
                    _0xf5dex30 += '<tr>';

                    var countBrdRow = 0;
                    IsRowSpan = 0;
                    var filtered = dataTableSt.filter(function (d) {
                        if (_0xf5dex55 == dataTableSt[RowNum].Brand_code) {
                            countBrdRow++;
                            return d.Brand_code === dataTableSt[RowNum].Brand_code;
                        }
                        else { IsRowSpan = 1; }
                    });

                    _0xf5dex55 = RowNum == 0 ? dataTableSt[RowNum].Brand_code : _0xf5dex55;

                    if (_0xf5dex55 == dataTableSt[RowNum].Brand_code) {
                        if (IsRowSpan == 1) {
                            _0xf5dex30 += '<td>' + (RowNum + 1) + '</td><td>' + dataTableSt[RowNum].Brand_name + '</td><td>' + dataTableSt[RowNum].Prod_Name + '</td><td>' + dataTableSt[RowNum].Sale_Unit + '</td><td>' + dataTableSt[RowNum].Rate + '</td>';
                        }
                        else { _0xf5dex30 += '<td>' + (RowNum + 1) + '</td><td></td><td>' + dataTableSt[RowNum].Prod_Name + '</td><td>' + dataTableSt[RowNum].Sale_Unit + '</td><td>' + dataTableSt[RowNum].Rate + '</td>'; }

                    } else {
                        _0xf5dex30 += '<td colspan=5 style=color:#000;font-size:12px;font-weight:bold;background-color:#abf78b;text-align:center>Total</td>';
                    }
                    var _0xf5dex50;
                    var ComTot = 0;
                    if (_0xf5dex55 == dataTableSt[RowNum].Brand_code) {
                        _0xf5dex55 = dataTableSt[RowNum].Brand_code;
                        for (var _0xf5dex33 = 0; _0xf5dex33 < ArrMonth['length']; _0xf5dex33++) {

                            _0xf5dex50 = dataTableSt[RowNum]["Q_" + (_0xf5dex33 + 1) + "_AABT"] == undefined || dataTableSt[RowNum]["Q_" + (_0xf5dex33 + 1) + "_AABT"] == 0 ? ""
                                : dataTableSt[RowNum]["Q_" + (_0xf5dex33 + 1) + "_AABT"]//Qty
                            _0xf5dex51 = dataTableSt[RowNum]["V_" + (_0xf5dex33 + 1) + "_AACT"] == undefined || dataTableSt[RowNum]["Q_" + (_0xf5dex33 + 1) + "_AABT"] == 0 ? ""
                                : dataTableSt[RowNum]["V_" + (_0xf5dex33 + 1) + "_AACT"]//Value

                            //Group product wise sub total
                            _0xf5dex56 = _0xf5dex51 == "" ? 0 : _0xf5dex51;
                            _0xf5dex5S['push']({ Col: _0xf5dex33, Val: _0xf5dex56 })
                            _0xf5dex30 += '<td>' + _0xf5dex50 + '</td><td>' + _0xf5dex51 + '</td>';
                        }
                        _0xf5dex30 += '</tr>';
                    } else {
                        _0xf5dex55 = dataTableSt[RowNum].Brand_code;
                        var countBrdRowSub = 0;
                        ComTot = 1;
                        var _0xf5dex5T = [];
                        for (var _0xf5dex33 = 0; _0xf5dex33 < ArrMonth['length']; _0xf5dex33++) {

                            var filtered = _0xf5dex5S.filter(function (d) {
                                if (d.Col == _0xf5dex33) {
                                    countBrdRowSub += d.Val;
                                    return d.Col === _0xf5dex33;
                                }
                            });

                            _0xf5dex30 += '<td style=color:#000;font-size:12px;font-weight:bold;background-color:#abf78b;></td><td style=color:#000;font-size:12px;font-weight:bold;background-color:#abf78b;>' + countBrdRowSub + '</td>';
                            countBrdRowSub = 0;
                        }
                        _0xf5dex30 += '</tr>';
                    }

                    //
                    if (ComTot == 1) {
                        if (dataTableSt[RowNum].Brand_code != "Grand Total") {
                            _0xf5dex5S = [];
                            _0xf5dex30 += '<tr>';

                            _0xf5dex30 += '<td>' + (RowNum + 1) + '</td><td>' + dataTableSt[RowNum].Brand_name + '</td><td>' + dataTableSt[RowNum].Prod_Name + '</td><td>' + dataTableSt[RowNum].Sale_Unit + '</td><td>' + dataTableSt[RowNum].Rate + '</td>';

                            for (var _0xf5dex33 = 0; _0xf5dex33 < ArrMonth['length']; _0xf5dex33++) {
                                _0xf5dex50 = dataTableSt[RowNum]["Q_" + (_0xf5dex33 + 1) + "_AABT"] == undefined || dataTableSt[RowNum]["Q_" + (_0xf5dex33 + 1) + "_AABT"] == 0 ? ""
                                    : dataTableSt[RowNum]["Q_" + (_0xf5dex33 + 1) + "_AABT"]//Qty
                                _0xf5dex51 = dataTableSt[RowNum]["V_" + (_0xf5dex33 + 1) + "_AACT"] == undefined || dataTableSt[RowNum]["Q_" + (_0xf5dex33 + 1) + "_AABT"] == 0 ? ""
                                    : dataTableSt[RowNum]["V_" + (_0xf5dex33 + 1) + "_AACT"]//Value

                                //Group product wise sub total
                                _0xf5dex56 = _0xf5dex51 == "" ? 0 : _0xf5dex51;
                                _0xf5dex5S['push']({ Col: _0xf5dex33, Val: _0xf5dex56 })
                                _0xf5dex30 += '<td>' + _0xf5dex50 + '</td><td>' + _0xf5dex51 + '</td>';
                            }

                            _0xf5dex30 += '</tr>';
                            ComTot = 0;
                        }
                    }
                }
                _0xf5dex30 += '<tr style="color:#0000CD;font-size:12px;font-weight:bold;font-family:Cambria;background-color:#cecece;"><td colspan=5 style="text-align:center">Grand Total Value</td>';
                for (var _0xf5dex33 = 0; _0xf5dex33 < ArrMonth['length']; _0xf5dex33++) {
                    var GrandRowLast = dataTableSt['length'] - 1;
                    var _0xf5dex5G = dataTableSt[GrandRowLast]["V_" + (_0xf5dex33 + 1) + "_AACT"] == undefined || dataTableSt[GrandRowLast]["Q_" + (_0xf5dex33 + 1) + "_AABT"] == 0 ? ""
                                : dataTableSt[GrandRowLast]["V_" + (_0xf5dex33 + 1) + "_AACT"]//Value
                    _0xf5dex30 += '<td></td><td>' + _0xf5dex5G + '</td>';
                }
                _0xf5dex30 += '</tr>';
                _0xf5dex30 += '</table>';

                $('#divpnl')['append'](_0xf5dex30);
            };
            $('.modal')['hide']()
        },
        error: function (_0xf5dex28) {
            $('.modal')['hide']()
        }
    })
}

function GetParameterValues(_0xf5dex43) {
    var _0xf5dex44 = window['location']['href']['slice'](window['location']['href']['indexOf']('?') + 1)['split']('&');
    for (var _0xf5dex18 = 0; _0xf5dex18 < _0xf5dex44['length']; _0xf5dex18++) {
        var _0xf5dex45 = _0xf5dex44[_0xf5dex18]['split']('=');
        if (_0xf5dex45[0] == _0xf5dex43) {
            return decodeURIComponent(_0xf5dex45[1])
        }
    }
}
