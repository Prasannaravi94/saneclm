
var DocSelected = []

function BindDivision_DDL() {
    $.ajax({
        type: "POST",
        contentType: "application/json; charset=utf-8",
        url: "../MR/webservice/EDetailingWebService.asmx/GetFieldForce",
        data: "{}",
        dataType: "json",
        success: function (e) {
            DD_DivCode = $("#DD_DivCode").val(), ($("#ddlFF").empty(), $("#ddlFF").append("<option value='0'>---Select---</option>"), $.each(e.d, function () {
                $("#ddlFF").append($("<option/>").val(this.sf_code).text(this.sf_Name))
            }), $("#ddlFF option[value=" + DD_DivCode + "]").attr("selected", "selected"), $("#ddlFF").selectpicker("refresh")) 
        },
        error: function (e) { }
    })
}
function BindDoctor_DDL(ef) { 
    $.ajax({
        type: "POST",
        contentType: "application/json; charset=utf-8",
        url: "../MR/webservice/EDetailingWebService.asmx/GetDoctor",
        data: "{objSelectedFFCode:'" + ef + "'}",
        dataType: "json",
        async:false,
        success: function (e) {

            DD_DivCode = $("#DD_DivCode").val(), ($("#ddlDoc").empty(), $("#ddlDoc").append("<option value='0'>---Select---</option>"), $.each(e.d, function () {
                $("#ddlDoc").append($("<option/>").val(this.Doc_code).text(this.Doc_Name))
            }), $("#ddlDoc option[value=" + DD_DivCode + "]").attr("selected", "selected"), $("#ddlDoc").selectpicker("refresh")) 
        },
        error: function (e) { }
    })
}
function BindSpecBrd_DDL(e) {  
    $.ajax({
        type: "POST",
        contentType: "application/json; charset=utf-8",
        url: "../MR/webservice/EDetailingWebService.asmx/GetSpecBrd",
        data: "{objSubBrnd:" + e + "}",
        dataType: "json",
        success: function (e) {
            DD_DivCode = $("#DD_DivCode").val(), ($("#ddlspecBrd").empty(), $("#ddlspecBrd").append("<option value='0'>---Select---</option>"), $.each(e.d, function () {
                $("#ddlspecBrd").append($("<option/>").val(this.Spec_Brd_Code).text(this.Spec_Brd_Name))
            }), $("#ddlspecBrd option[value=" + DD_DivCode + "]").attr("selected", "selected"), $("#ddlspecBrd").selectpicker("refresh"))
        },
        error: function (e) { }
    })
}
function BindTherapyBrd_DDL(e) {
    $.ajax({
        type: "POST",
        contentType: "application/json; charset=utf-8",
        url: "../MR/webservice/EDetailingWebService.asmx/GetTherapycBrd",
        data: "{objSubBrnd:" + e + "}",
        dataType: "json",
        success: function (e) {
            DD_DivCode = $("#DD_DivCode").val(), ($("#ddlTherapyBrd").empty(), $("#ddlTherapyBrd").append("<option value='0'>---Select---</option>"), $.each(e.d, function () {
                $("#ddlTherapyBrd").append($("<option/>").val(this.Therapy_Brd_Code).text(this.Therapy_Brd_Name))
            }), $("#ddlTherapyBrd option[value=" + DD_DivCode + "]").attr("selected", "selected"), $("#ddlTherapyBrd").selectpicker("refresh"))
        },
        error: function (e) { }
    })
}
function BindBrand_DDL() { 
    $.ajax({
        type: "POST",
        contentType: "application/json; charset=utf-8",
        url: "../MR/webservice/EDetailingWebService.asmx/GetBrand",
        data: "{}",
        dataType: "json",
        success: function (e) {
            DD_DivCode = $("#DD_DivCode").val(), ($("#ddlbrand").empty(), $("#ddlbrand").append("<option value='0'>---Select---</option>"), $.each(e.d, function () {
                $("#ddlbrand").append($("<option/>").val(this.Brand_Code).text(this.Brand_Name))
            }), $("#ddlbrand option[value=" + DD_DivCode + "]").attr("selected", "selected"), $("#ddlbrand").selectpicker("refresh")) 
             
        },
        error: function (e) { }
    })
}
function BindSpec_DDL() {
    $.ajax({
        type: "POST",
        contentType: "application/json; charset=utf-8",
        url: "../MR/webservice/EDetailingWebService.asmx/GetSpecGroup",
        data: "{}",
        dataType: "json",
        success: function (e) {
            DD_DivCode = $("#DD_DivCode").val(), ($("#ddlspec").empty(), $("#ddlspec").append("<option value='0'>---Select---</option>"), $.each(e.d, function () {
                $("#ddlspec").append($("<option/>").val(this.Spec_Code).text(this.Spec_Name))
            }), $("#ddlspec option[value=" + DD_DivCode + "]").attr("selected", "selected"), $("#ddlspec").selectpicker("refresh"))
        },
        error: function (e) { }
    })
}
function BindTherapy_DDL() {
    $.ajax({
        type: "POST",
        contentType: "application/json; charset=utf-8",
        url: "../MR/webservice/EDetailingWebService.asmx/GetTherapyGroup",
        data: "{}",
        dataType: "json",
        success: function (e) {
            DD_DivCode = $("#DD_DivCode").val(), ($("#ddlTherapy").empty(), $("#ddlTherapy").append("<option value='0'>---Select---</option>"), $.each(e.d, function () {
                $("#ddlTherapy").append($("<option/>").val(this.Therapy_Code).text(this.Therapy_Name))
            }), $("#ddlTherapy option[value=" + DD_DivCode + "]").attr("selected", "selected"), $("#ddlTherapy").selectpicker("refresh"))
        },
        error: function (e) { }
    })
}
function BindDoctorBrd_DDL(ef) {
    var efArray = ef.split(',');
     
    var firstValue = efArray[1];   
    var secondValue = efArray[0]; 
    $.ajax({
        type: "POST",
        contentType: "application/json; charset=utf-8",
        url: "../MR/webservice/EDetailingWebService.asmx/GetDoctorProductBrd",
        //data: "{objSelectedFFCode:'" + ef + "'}",
        data: JSON.stringify({
            objSelectedFFCode: firstValue,
            objSelectedDoctorCode: secondValue
        }),
        dataType: "json",
        async: false,
        success: function (e) {

            DD_DivCode = $("#DD_DivCode").val(), ($("#ddlDocBrd").empty(), $("#ddlDocBrd").append("<option value='0'>---Select---</option>"), $.each(e.d, function () {
                $("#ddlDocBrd").append($("<option/>").val(this.DocProductBrd_code).text(this.DocProductBrd_Name))
            }), $("#ddlDocBrd option[value=" + DD_DivCode + "]").attr("selected", "selected"), $("#ddlDocBrd").selectpicker("refresh"))
        },
        error: function (e) { }
    })
}
$(document).on("click", "#rdBrandP", function () {
    BindDivision_DDL();
    $("#lblDoc").show(); $("#ddlDoc").selectpicker("show"); $("#lblFFName").text("Field Force Name :");
    $("#lblFFName").show(), $("#ddlFF").empty(), $("#ddlFF").selectpicker("show");
    $("#lblbrand").hide(), $("#ddlbrand").selectpicker("hide");
    $('#slider').hide(); 
    $("#lblspec").hide(), $("#ddlspec").empty(), $("#ddlspec").selectpicker("hide"); 
    $("#lblSpecBrd").hide(), $("#ddlspecBrd").empty(), $("#ddlspecBrd").selectpicker("hide"); 
    $("#lblther").hide(), $("#ddlTherapy").empty(), $("#ddlTherapy").selectpicker("hide"); 
    $("#ddlTherapyBrd").empty(), $("#ddlTherapyBrd").selectpicker("hide");
    $("#lblDocBrd").hide(), $("#ddlDocBrd").empty(), $("#ddlDocBrd").selectpicker("hide"); 
    //$("#btnSView").show();
    $('#slider').hide();
}); 
$(document).on("click", "#rdSpecialityP", function () {
    BindSpec_DDL();
    $("#ddlspec").selectpicker("show"); 
    $("#lblFFName").hide(), $("#ddlFF").hide(), $("#ddlFF").selectpicker("hide"); 
    $("#lblbrand").hide(), $("#ddlbrand").selectpicker("hide");
    $("#lblspec").show(), $("#ddlspec").empty(), $("#ddlspec").selectpicker("show");
    $("#lblSpecBrd").show(), $("#ddlspecBrd").empty(), $("#ddlspecBrd").selectpicker("show"); 
    $("#lblDoc").hide(), $("#ddlDoc").empty(), $("#ddlDoc").selectpicker("hide");
    $("#lblther").hide(), $("#ddlTherapy").empty(), $("#ddlTherapy").selectpicker("hide"); 
    $("#lblDocBrd").hide(), $("#ddlDocBrd").empty(), $("#ddlDocBrd").selectpicker("hide"); 
    $('#slider').hide();
    //$("#btnSView").hide();
});
$(document).on("click", "#rdTherapyP", function () {
    BindTherapy_DDL();
    $("#ddlTherapy").selectpicker("show");
    $("#lblther").show(), $("#ddlTherapy").empty(), $("#ddlTherapy").selectpicker("show");  
    $("#ddlTherapyBrd").empty(), $("#ddlTherapyBrd").selectpicker("show");
    $("#ddlspec").selectpicker("hide");
    $("#lblFFName").hide(), $("#ddlFF").hide(), $("#ddlFF").selectpicker("hide");
    $("#lblbrand").hide(), $("#ddlbrand").selectpicker("hide");
    $("#lblspec").hide(), $("#ddlspec").empty(), $("#ddlspec").selectpicker("hide");
    $("#lblSpecBrd").show(), $("#ddlspecBrd").empty(), $("#ddlspecBrd").selectpicker("hide");
    $("#lblDoc").hide(), $("#ddlDoc").empty(), $("#ddlDoc").selectpicker("hide");
    $("#lblDocBrd").hide(), $("#ddlDocBrd").empty(), $("#ddlDocBrd").selectpicker("hide"); 
    $('#slider').hide();
    //$("#btnSView").hide();
});
$(document).on("click", "#rdProductP", function () {
    $("#lblDoc").hide(), $("#ddlDoc").empty(), $("#ddlDoc").selectpicker("hide");
    $("#lblFFName").hide(), $("#ddlFF").empty(), $("#ddlFF").selectpicker("hide"); 
    $("#lblbrand").show(), $("#ddlbrand").selectpicker("show");
    $("#lblspec").hide(), $("#ddlspec").empty(), $("#ddlspec").selectpicker("hide");
    $("#lblSpecBrd").hide(), $("#ddlspecBrd").empty(), $("#ddlspecBrd").selectpicker("hide"); 
    $("#lblther").hide(), $("#ddlTherapy").empty(), $("#ddlTherapy").selectpicker("hide"); 
    //$("#btnSView").hide();
    $("#lblDocBrd").hide(), $("#ddlDocBrd").empty(), $("#ddlDocBrd").selectpicker("hide"); 
    BindBrand_DDL();
});
$("#ddlspecBrd").change(function () {
    var DRORFF = "";
    $(function () {
        'use strict';

        var slider = $('#slider'),
            sliderList = $('<ul></ul>'),
            bulletList = $('<ul></ul'),

            //var e = $("#ddlbrand option:selected");
            //selectedSubDivision = [], $(e).each(function (e, d) {
            //    selectedSubDivision.push([$(this).val()])
            //});
            //(arrSubBrnd = []).push(selectedSubDivision.join(",")) 
            //    CustomNameSelected = $("#ddlbrand option:selected");
            //CustomNameSelectedCusVal = [], $(CustomNameSelected).each(function (e, d) { CustomNameSelectedCusVal.push([$(this).val()]) }),

            DRORFF = $("#ddlspecBrd option:selected").text();

        // boolDRFF = $('#lblDRFF').text() == "Field Force Name" ? $('#lblDRFFtext').text("Field Force Name : " + DRORFF) : $('#lblDRFFtext').text("Doctor Name : " + DRORFF);
        var selectedValue = $("#ddlspec").val();
        var selectedBrdValue = $("#ddlspecBrd").val();
        var sliderJSON = [];
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "../MR/webservice/EDetailingWebService.asmx/GetSlideSpecBrandName",
            //data: "{objSelectedCustom:" + JSON.stringify(selectedValue) + "," + JSON.stringify(selectedBrdValue) + "}",
            data: JSON.stringify({
                objSelectedBrd: selectedBrdValue,
                objSelectedSpec: selectedValue  // Send selectedValue as the value of objSelectedCustom
                 // Send selectedBrdValue as the value of objSelectedCustomBrd
            }),
            dataType: "json",
            success: function (e) {
                $.each(e.d, function (index) {
                    sliderJSON.push({
                        imagePath: this.IMGCustom_Name,
                        order: index + 1,
                        url: '#',
                        slideText: this.IMGCustom_Nameimg,
                        priority: this.IMGPrioity,
                        brand: this.IMGBrandName
                    });
                })
                sliderJSON.sort(function (a, b) {
                    return a.order - b.order;
                });
                $.each(sliderJSON, function (index, element) {
                    //boolDRFF = $('#lblDRFF').text() == "Field Force Name" ? "<span style='font-weight: 600;'> Field Force Name : </span>" + DRORFF : "<span style='font-weight: 600;'>Doctor Name : </span>" + DRORFF;

                    sliderList.append("<li><a href='" + element.url + "'><img src='" + element.imagePath + "' alt=''></a>" +
                        "<div class='content row'>" +
                        //"<div class='col-md-6 col-sm-6'><asp:Label ID='lblDRFFtext_" + index + " runat='server'>" + boolDRFF + "</div>" +
                        "<div class='col-md-6 col-sm-6'><asp:Label ID='lblBrand_" + index + " runat='server'><span style='font-weight: 600;'>Brand:</span>" + element.brand + "</asp:Label></div>" +
                        "<div class='col-md-6 col-sm-6'><asp:Label ID='lblSlideName_" + index + " runat='server'><span style='font-weight: 600;'>Slide Name:</span> " + element.slideText + "</asp:Label></div>" +
                        "<div class='col-md-6 col-sm-6'><asp:Label ID='lblPriority_" + index + " runat='server'><span style='font-weight: 600;'>Priority:</span> " + element.priority + "</asp:Label></div></div></li>");


                    bulletList.append("<li id='bullet_" + (index + 1) + "'></li>");
                    //$('#lblPriority').text('Priority : ' + (element.priority)), $('#lblSlideName').text('Slide Name :' + element.slideText), $('#lblBrand').text('Brand :' + element.brand)
                });

                sliderList.addClass('sliderList');
                bulletList.addClass('bulletList');
                slider.append(sliderList);
                slider.append(bulletList);

                bulletList.find("li:first-child").addClass('bulletActive');

                var firstSlide = sliderList.find("li:first-child"),
                    lastSlide = sliderList.find("li:last-child"),
                    buttonPrev = $(".button-prev"),
                    buttonNext = $(".button-next"),
                    sliderCount = sliderList.children().length,
                    sliderWidth = 100.0 / sliderCount,
                    slideIndex = 0, intervalID;
                //$('#lblPriority').text('Priority : ' + slideIndex);

                lastSlide.clone().prependTo(sliderList);
                firstSlide.clone().appendTo(sliderList);

                sliderList.css({ "width": (100 * sliderCount) + "%" });
                sliderList.css({ "margin-left": "-100%" });

                sliderList.find("li").each(function (index) {
                    var leftPercent = (sliderWidth * index) + "%";
                    $(this).css({ "left": leftPercent });
                    $(this).css({ "width": sliderWidth + "%" });
                });

                buttonPrev.on('click', function () {
                    slide(slideIndex - 1);
                });
                buttonNext.on('click', function () {
                    slide(slideIndex + 1);
                });
                $('.bulletList li').on('click', function () {
                    var id = ($(this).attr('id').split('_')[1]) - 1;
                    slide(id);

                });

                //startTimer();
                //slider.on('mouseenter mouseleave', function (e) {
                //    var onMouEnt = (e.type === 'mouseenter') ?
                //    clearInterval(intervalID) : startTimer();
                //});

                function slide(newSlideIndex) {

                    var marginLeft = (newSlideIndex * (-100) - 100) + "%";
                    sliderList.animate({ "margin-left": marginLeft }, 400, function () {
                        if (newSlideIndex < 0) {
                            $(".bulletActive").removeClass('bulletActive');
                            bulletList.find("li:last-child").addClass("bulletActive");
                            sliderList.css({ "margin-left": ((sliderCount) * (-100)) + "%" });
                            newSlideIndex = sliderCount - 1;
                            slideIndex = newSlideIndex;
                            return;
                        } else if (newSlideIndex >= sliderCount) {
                            $(".bulletActive").removeClass('bulletActive');
                            bulletList.find("li:first-child").addClass("bulletActive");
                            sliderList.css({ "margin-left": "-100%" });
                            newSlideIndex = 0;
                            slideIndex = newSlideIndex;
                            return;
                        }
                        $(".bulletActive").removeClass('bulletActive');
                        bulletList.find('li:nth-child(' + (newSlideIndex + 1) + ')').addClass('bulletActive');
                        slideIndex = newSlideIndex;
                        //$('#lblPriority').text('Priority : ' + slideIndex);
                    });
                };
            },
            error: function (e) { }
        })
        //function startTimer() {
        //    intervalID = setInterval(function () { buttonNext.click(); }, 5000);
        //    return intervalID;
        //};
    });
    $('#slider').show()
})
$("#ddlbrand").change(function () {
    var DRORFF = "";
    $(function () {
        'use strict';

        var slider = $('#slider'),
            sliderList = $('<ul></ul>'),
            bulletList = $('<ul></ul'),

        //var e = $("#ddlbrand option:selected");
        //selectedSubDivision = [], $(e).each(function (e, d) {
        //    selectedSubDivision.push([$(this).val()])
        //});
        //(arrSubBrnd = []).push(selectedSubDivision.join(",")) 
        //    CustomNameSelected = $("#ddlbrand option:selected");
        //CustomNameSelectedCusVal = [], $(CustomNameSelected).each(function (e, d) { CustomNameSelectedCusVal.push([$(this).val()]) }),

            DRORFF = $("#ddlbrand option:selected").text();

       // boolDRFF = $('#lblDRFF').text() == "Field Force Name" ? $('#lblDRFFtext').text("Field Force Name : " + DRORFF) : $('#lblDRFFtext').text("Doctor Name : " + DRORFF);
        var selectedValue = $("#ddlbrand").val();
        var sliderJSON = [];
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "../MR/webservice/EDetailingWebService.asmx/GetSlideBrandName",
            data: "{objSelectedCustom:" + JSON.stringify(selectedValue) + "}",
            dataType: "json",
            success: function (e) {
                $.each(e.d, function (index) {
                    sliderJSON.push({
                        imagePath: this.IMGCustom_Name,
                        order: index + 1,
                        url: '#',
                        slideText: this.IMGCustom_Nameimg,
                        priority: this.IMGPrioity,
                        brand: this.IMGBrandName
                    });
                })
                sliderJSON.sort(function (a, b) {
                    return a.order - b.order;
                });
                $.each(sliderJSON, function (index, element) {
                    //boolDRFF = $('#lblDRFF').text() == "Field Force Name" ? "<span style='font-weight: 600;'> Field Force Name : </span>" + DRORFF : "<span style='font-weight: 600;'>Doctor Name : </span>" + DRORFF;

                    sliderList.append("<li><a href='" + element.url + "'><img src='" + element.imagePath + "' alt=''></a>" +
                        "<div class='content row'>" +
                        //"<div class='col-md-6 col-sm-6'><asp:Label ID='lblDRFFtext_" + index + " runat='server'>" + boolDRFF + "</div>" +
                        "<div class='col-md-6 col-sm-6'><asp:Label ID='lblBrand_" + index + " runat='server'><span style='font-weight: 600;'>Brand:</span>" + element.brand + "</asp:Label></div>" +
                        "<div class='col-md-6 col-sm-6'><asp:Label ID='lblSlideName_" + index + " runat='server'><span style='font-weight: 600;'>Slide Name:</span> " + element.slideText + "</asp:Label></div>" +
                        "<div class='col-md-6 col-sm-6'><asp:Label ID='lblPriority_" + index + " runat='server'><span style='font-weight: 600;'>Priority:</span> " + element.priority + "</asp:Label></div></div></li>");


                    bulletList.append("<li id='bullet_" + (index + 1) + "'></li>");
                    //$('#lblPriority').text('Priority : ' + (element.priority)), $('#lblSlideName').text('Slide Name :' + element.slideText), $('#lblBrand').text('Brand :' + element.brand)
                });

                sliderList.addClass('sliderList');
                bulletList.addClass('bulletList');
                slider.append(sliderList);
                slider.append(bulletList);

                bulletList.find("li:first-child").addClass('bulletActive');

                var firstSlide = sliderList.find("li:first-child"),
                    lastSlide = sliderList.find("li:last-child"),
                    buttonPrev = $(".button-prev"),
                    buttonNext = $(".button-next"),
                    sliderCount = sliderList.children().length,
                    sliderWidth = 100.0 / sliderCount,
                    slideIndex = 0, intervalID;
                //$('#lblPriority').text('Priority : ' + slideIndex);

                lastSlide.clone().prependTo(sliderList);
                firstSlide.clone().appendTo(sliderList);

                sliderList.css({ "width": (100 * sliderCount) + "%" });
                sliderList.css({ "margin-left": "-100%" });

                sliderList.find("li").each(function (index) {
                    var leftPercent = (sliderWidth * index) + "%";
                    $(this).css({ "left": leftPercent });
                    $(this).css({ "width": sliderWidth + "%" });
                });

                buttonPrev.on('click', function () {
                    slide(slideIndex - 1);
                });
                buttonNext.on('click', function () {
                    slide(slideIndex + 1);
                });
                $('.bulletList li').on('click', function () {
                    var id = ($(this).attr('id').split('_')[1]) - 1;
                    slide(id);

                });

                //startTimer();
                //slider.on('mouseenter mouseleave', function (e) {
                //    var onMouEnt = (e.type === 'mouseenter') ?
                //    clearInterval(intervalID) : startTimer();
                //});

                function slide(newSlideIndex) {

                    var marginLeft = (newSlideIndex * (-100) - 100) + "%";
                    sliderList.animate({ "margin-left": marginLeft }, 400, function () {
                        if (newSlideIndex < 0) {
                            $(".bulletActive").removeClass('bulletActive');
                            bulletList.find("li:last-child").addClass("bulletActive");
                            sliderList.css({ "margin-left": ((sliderCount) * (-100)) + "%" });
                            newSlideIndex = sliderCount - 1;
                            slideIndex = newSlideIndex;
                            return;
                        } else if (newSlideIndex >= sliderCount) {
                            $(".bulletActive").removeClass('bulletActive');
                            bulletList.find("li:first-child").addClass("bulletActive");
                            sliderList.css({ "margin-left": "-100%" });
                            newSlideIndex = 0;
                            slideIndex = newSlideIndex;
                            return;
                        }
                        $(".bulletActive").removeClass('bulletActive');
                        bulletList.find('li:nth-child(' + (newSlideIndex + 1) + ')').addClass('bulletActive');
                        slideIndex = newSlideIndex;
                        //$('#lblPriority').text('Priority : ' + slideIndex);
                    });
                };
            },
            error: function (e) { }
        })
        //function startTimer() {
        //    intervalID = setInterval(function () { buttonNext.click(); }, 5000);
        //    return intervalID;
        //};
    });
    $('#slider').show()
})
$("#ddlTherapyBrd").change(function () {
    var DRORFF = "";
    $(function () {
        'use strict';

        var slider = $('#slider'),
            sliderList = $('<ul></ul>'),
            bulletList = $('<ul></ul'),

            //var e = $("#ddlbrand option:selected");
            //selectedSubDivision = [], $(e).each(function (e, d) {
            //    selectedSubDivision.push([$(this).val()])
            //});
            //(arrSubBrnd = []).push(selectedSubDivision.join(",")) 
            //    CustomNameSelected = $("#ddlbrand option:selected");
            //CustomNameSelectedCusVal = [], $(CustomNameSelected).each(function (e, d) { CustomNameSelectedCusVal.push([$(this).val()]) }),

            DRORFF = $("#ddlTherapyBrd option:selected").text();

        // boolDRFF = $('#lblDRFF').text() == "Field Force Name" ? $('#lblDRFFtext').text("Field Force Name : " + DRORFF) : $('#lblDRFFtext').text("Doctor Name : " + DRORFF);
        var selectedValue = $("#ddlTherapy").val();
        var selectedTherapyBrdValue = $("#ddlTherapyBrd").val();
        var sliderJSON = [];
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "../MR/webservice/EDetailingWebService.asmx/GetSlideTherapyBrandName",
            //data: "{objSelectedCustom:" + JSON.stringify(selectedValue) + "," + JSON.stringify(selectedBrdValue) + "}",
            data: JSON.stringify({
                objSelectedTherapyBrd: selectedTherapyBrdValue,
                objSelectedTherapy: selectedValue  // Send selectedValue as the value of objSelectedCustom
                // Send selectedBrdValue as the value of objSelectedCustomBrd
            }),
            dataType: "json",
            success: function (e) {
                $.each(e.d, function (index) {
                    sliderJSON.push({
                        imagePath: this.IMGCustom_Name,
                        order: index + 1,
                        url: '#',
                        slideText: this.IMGCustom_Nameimg,
                        priority: this.IMGPrioity,
                        brand: this.IMGBrandName
                    });
                })
                sliderJSON.sort(function (a, b) {
                    return a.order - b.order;
                });
                $.each(sliderJSON, function (index, element) {
                    //boolDRFF = $('#lblDRFF').text() == "Field Force Name" ? "<span style='font-weight: 600;'> Field Force Name : </span>" + DRORFF : "<span style='font-weight: 600;'>Doctor Name : </span>" + DRORFF;

                    sliderList.append("<li><a href='" + element.url + "'><img src='" + element.imagePath + "' alt=''></a>" +
                        "<div class='content row'>" +
                        //"<div class='col-md-6 col-sm-6'><asp:Label ID='lblDRFFtext_" + index + " runat='server'>" + boolDRFF + "</div>" +
                        "<div class='col-md-6 col-sm-6'><asp:Label ID='lblBrand_" + index + " runat='server'><span style='font-weight: 600;'>Brand:</span>" + element.brand + "</asp:Label></div>" +
                        "<div class='col-md-6 col-sm-6'><asp:Label ID='lblSlideName_" + index + " runat='server'><span style='font-weight: 600;'>Slide Name:</span> " + element.slideText + "</asp:Label></div>" +
                        "<div class='col-md-6 col-sm-6'><asp:Label ID='lblPriority_" + index + " runat='server'><span style='font-weight: 600;'>Priority:</span> " + element.priority + "</asp:Label></div></div></li>");


                    bulletList.append("<li id='bullet_" + (index + 1) + "'></li>");
                    //$('#lblPriority').text('Priority : ' + (element.priority)), $('#lblSlideName').text('Slide Name :' + element.slideText), $('#lblBrand').text('Brand :' + element.brand)
                });

                sliderList.addClass('sliderList');
                bulletList.addClass('bulletList');
                slider.append(sliderList);
                slider.append(bulletList);

                bulletList.find("li:first-child").addClass('bulletActive');

                var firstSlide = sliderList.find("li:first-child"),
                    lastSlide = sliderList.find("li:last-child"),
                    buttonPrev = $(".button-prev"),
                    buttonNext = $(".button-next"),
                    sliderCount = sliderList.children().length,
                    sliderWidth = 100.0 / sliderCount,
                    slideIndex = 0, intervalID;
                //$('#lblPriority').text('Priority : ' + slideIndex);

                lastSlide.clone().prependTo(sliderList);
                firstSlide.clone().appendTo(sliderList);

                sliderList.css({ "width": (100 * sliderCount) + "%" });
                sliderList.css({ "margin-left": "-100%" });

                sliderList.find("li").each(function (index) {
                    var leftPercent = (sliderWidth * index) + "%";
                    $(this).css({ "left": leftPercent });
                    $(this).css({ "width": sliderWidth + "%" });
                });

                buttonPrev.on('click', function () {
                    slide(slideIndex - 1);
                });
                buttonNext.on('click', function () {
                    slide(slideIndex + 1);
                });
                $('.bulletList li').on('click', function () {
                    var id = ($(this).attr('id').split('_')[1]) - 1;
                    slide(id);

                });

                //startTimer();
                //slider.on('mouseenter mouseleave', function (e) {
                //    var onMouEnt = (e.type === 'mouseenter') ?
                //    clearInterval(intervalID) : startTimer();
                //});

                function slide(newSlideIndex) {

                    var marginLeft = (newSlideIndex * (-100) - 100) + "%";
                    sliderList.animate({ "margin-left": marginLeft }, 400, function () {
                        if (newSlideIndex < 0) {
                            $(".bulletActive").removeClass('bulletActive');
                            bulletList.find("li:last-child").addClass("bulletActive");
                            sliderList.css({ "margin-left": ((sliderCount) * (-100)) + "%" });
                            newSlideIndex = sliderCount - 1;
                            slideIndex = newSlideIndex;
                            return;
                        } else if (newSlideIndex >= sliderCount) {
                            $(".bulletActive").removeClass('bulletActive');
                            bulletList.find("li:first-child").addClass("bulletActive");
                            sliderList.css({ "margin-left": "-100%" });
                            newSlideIndex = 0;
                            slideIndex = newSlideIndex;
                            return;
                        }
                        $(".bulletActive").removeClass('bulletActive');
                        bulletList.find('li:nth-child(' + (newSlideIndex + 1) + ')').addClass('bulletActive');
                        slideIndex = newSlideIndex;
                        //$('#lblPriority').text('Priority : ' + slideIndex);
                    });
                };
            },
            error: function (e) { }
        })
        //function startTimer() {
        //    intervalID = setInterval(function () { buttonNext.click(); }, 5000);
        //    return intervalID;
        //};
    });
    $('#slider').show()
})
$("#ddlDocBrd").change(function () {
    var DRORFF = "";
    $(function () {
        'use strict';

        var slider = $('#slider'),
            sliderList = $('<ul></ul>'),
            bulletList = $('<ul></ul'),

            //var e = $("#ddlbrand option:selected");
            //selectedSubDivision = [], $(e).each(function (e, d) {
            //    selectedSubDivision.push([$(this).val()])
            //});
            //(arrSubBrnd = []).push(selectedSubDivision.join(",")) 
            //    CustomNameSelected = $("#ddlbrand option:selected");
            //CustomNameSelectedCusVal = [], $(CustomNameSelected).each(function (e, d) { CustomNameSelectedCusVal.push([$(this).val()]) }),

            DRORFF = $("#ddlDocBrd option:selected").text();

        // boolDRFF = $('#lblDRFF').text() == "Field Force Name" ? $('#lblDRFFtext').text("Field Force Name : " + DRORFF) : $('#lblDRFFtext').text("Doctor Name : " + DRORFF);
        var selectedValue = $("#ddlFF").val();
        var selectedDocValue = $("#ddlDoc").val();
        var selectedDocBrdValue = $("#ddlDocBrd").val();
        var sliderJSON = [];
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            url: "../MR/webservice/EDetailingWebService.asmx/GetSlideDoctorBrandName",
            //data: "{objSelectedCustom:" + JSON.stringify(selectedValue) + "," + JSON.stringify(selectedBrdValue) + "}",
            data: JSON.stringify({
                objSelectedDocBrd: selectedDocBrdValue,
                objSelectedDoc: selectedDocValue,
                objSelectedFF: selectedValue
                // Send selectedValue as the value of objSelectedCustom
                // Send selectedBrdValue as the value of objSelectedCustomBrd
            }),
            dataType: "json",
            success: function (e) {
                $.each(e.d, function (index) {
                    sliderJSON.push({
                        imagePath: this.IMGCustom_Name,
                        order: index + 1,
                        url: '#',
                        slideText: this.IMGCustom_Nameimg,
                        priority: this.IMGPrioity,
                        brand: this.IMGBrandName
                    });
                })
                sliderJSON.sort(function (a, b) {
                    return a.order - b.order;
                });
                $.each(sliderJSON, function (index, element) {
                    //boolDRFF = $('#lblDRFF').text() == "Field Force Name" ? "<span style='font-weight: 600;'> Field Force Name : </span>" + DRORFF : "<span style='font-weight: 600;'>Doctor Name : </span>" + DRORFF;

                    sliderList.append("<li><a href='" + element.url + "'><img src='" + element.imagePath + "' alt=''></a>" +
                        "<div class='content row'>" +
                        //"<div class='col-md-6 col-sm-6'><asp:Label ID='lblDRFFtext_" + index + " runat='server'>" + boolDRFF + "</div>" +
                        "<div class='col-md-6 col-sm-6'><asp:Label ID='lblBrand_" + index + " runat='server'><span style='font-weight: 600;'>Brand:</span>" + element.brand + "</asp:Label></div>" +
                        "<div class='col-md-6 col-sm-6'><asp:Label ID='lblSlideName_" + index + " runat='server'><span style='font-weight: 600;'>Slide Name:</span> " + element.slideText + "</asp:Label></div>" +
                        "<div class='col-md-6 col-sm-6'><asp:Label ID='lblPriority_" + index + " runat='server'><span style='font-weight: 600;'>Priority:</span> " + element.priority + "</asp:Label></div></div></li>");


                    bulletList.append("<li id='bullet_" + (index + 1) + "'></li>");
                    //$('#lblPriority').text('Priority : ' + (element.priority)), $('#lblSlideName').text('Slide Name :' + element.slideText), $('#lblBrand').text('Brand :' + element.brand)
                });

                sliderList.addClass('sliderList');
                bulletList.addClass('bulletList');
                slider.append(sliderList);
                slider.append(bulletList);

                bulletList.find("li:first-child").addClass('bulletActive');

                var firstSlide = sliderList.find("li:first-child"),
                    lastSlide = sliderList.find("li:last-child"),
                    buttonPrev = $(".button-prev"),
                    buttonNext = $(".button-next"),
                    sliderCount = sliderList.children().length,
                    sliderWidth = 100.0 / sliderCount,
                    slideIndex = 0, intervalID;
                //$('#lblPriority').text('Priority : ' + slideIndex);

                lastSlide.clone().prependTo(sliderList);
                firstSlide.clone().appendTo(sliderList);

                sliderList.css({ "width": (100 * sliderCount) + "%" });
                sliderList.css({ "margin-left": "-100%" });

                sliderList.find("li").each(function (index) {
                    var leftPercent = (sliderWidth * index) + "%";
                    $(this).css({ "left": leftPercent });
                    $(this).css({ "width": sliderWidth + "%" });
                });

                buttonPrev.on('click', function () {
                    slide(slideIndex - 1);
                });
                buttonNext.on('click', function () {
                    slide(slideIndex + 1);
                });
                $('.bulletList li').on('click', function () {
                    var id = ($(this).attr('id').split('_')[1]) - 1;
                    slide(id);

                });

                //startTimer();
                //slider.on('mouseenter mouseleave', function (e) {
                //    var onMouEnt = (e.type === 'mouseenter') ?
                //    clearInterval(intervalID) : startTimer();
                //});

                function slide(newSlideIndex) {

                    var marginLeft = (newSlideIndex * (-100) - 100) + "%";
                    sliderList.animate({ "margin-left": marginLeft }, 400, function () {
                        if (newSlideIndex < 0) {
                            $(".bulletActive").removeClass('bulletActive');
                            bulletList.find("li:last-child").addClass("bulletActive");
                            sliderList.css({ "margin-left": ((sliderCount) * (-100)) + "%" });
                            newSlideIndex = sliderCount - 1;
                            slideIndex = newSlideIndex;
                            return;
                        } else if (newSlideIndex >= sliderCount) {
                            $(".bulletActive").removeClass('bulletActive');
                            bulletList.find("li:first-child").addClass("bulletActive");
                            sliderList.css({ "margin-left": "-100%" });
                            newSlideIndex = 0;
                            slideIndex = newSlideIndex;
                            return;
                        }
                        $(".bulletActive").removeClass('bulletActive');
                        bulletList.find('li:nth-child(' + (newSlideIndex + 1) + ')').addClass('bulletActive');
                        slideIndex = newSlideIndex;
                        //$('#lblPriority').text('Priority : ' + slideIndex);
                    });
                };
            },
            error: function (e) { }
        })
        //function startTimer() {
        //    intervalID = setInterval(function () { buttonNext.click(); }, 5000);
        //    return intervalID;
        //};
    });
    $('#slider').show()
})
$(document).ready(function () {
    $('input[name="Priority"]').first().prop('checked', true);
    $("#lblbrand").hide(), $("#ddlbrand").empty(), $("#ddlbrand").selectpicker("hide");
    $("#lblspec").hide(), $("#ddlspec").empty(), $("#ddlspec").selectpicker("hide");
    $("#lblSpecBrd").hide(), $("#ddlspecBrd").empty(), $("#ddlspecBrd").selectpicker("hide");
    $("#lblther").hide(), $("#ddlTherapy").empty(), $("#ddlTherapy").selectpicker("hide");
    $("#ddlTherapyBrd").empty(), $("#ddlTherapyBrd").selectpicker("hide");
    BindDivision_DDL();
    $(document).ajaxStart(function () {
        $("#loader").css("display", "block")
    }).ajaxStop(function () {
        $("#loader").css("display", "none")
    })

}), $("#ddlFF").change(function () {
    var e = $("#ddlFF option:selected").val();
    selectedSubDivision = [], $(e).each(function (e, d) {
        selectedSubDivision.push([$(this).val()])
    });
    (arrSubBrnd = []).push(selectedSubDivision.join(",")), BindDoctor_DDL(e)

}),
    $("#ddlspec").change(function () {
        var e = $("#ddlspec option:selected");
        selectedSubDivision = [], $(e).each(function (e, d) {
            selectedSubDivision.push([$(this).val()])
        });
        (arrSubBrnd = []).push(selectedSubDivision.join(",")), BindSpecBrd_DDL(arrSubBrnd.join("^"))

    }),
    $("#ddlTherapy").change(function () {
        var e = $("#ddlTherapy option:selected");
        selectedSubDivision = [], $(e).each(function (e, d) {
            selectedSubDivision.push([$(this).val()])
        });
        (arrSubBrnd = []).push(selectedSubDivision.join(",")), BindTherapyBrd_DDL(arrSubBrnd.join("^"))

    }),
    $("#ddlDoc").change(function () {
        var e = $("#ddlDoc option:selected");
        var selectedOtherValue = $("#ddlFF").val();
        selectedSubDivision = [], $(e).each(function (e, d) {
            selectedSubDivision.push([$(this).val()])
        });
        (arrSubBrnd = []).push(selectedSubDivision.join(",") + "," + selectedOtherValue), BindDoctorBrd_DDL(arrSubBrnd.join("^"))

    });
   