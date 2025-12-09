

//$(document).ready(function () {

    $("[id*=cblGridColumnList] input[type=checkbox]").live("click", function () {
        var table = $(this).closest("table");
        if (table.next().length > 0 && table.next()[0].tagName == "DIV") {
            //Is Parent CheckBox
            var childDiv = table.next();
            var isChecked = $(this).is(":checked");
            $("input[type=checkbox]", childDiv).each(function () {
                if (isChecked) {
                    $(this).attr("checked", "checked");
                } else {
                    $(this).removeAttr("checked");
                }
            });
        } else {
            //Is Child CheckBox
            var parentDIV = $(this).closest("DIV");
            if ($("input[type=checkbox]", parentDIV).length == $("input[type=checkbox]:checked", parentDIV).length) {
                $("input[type=checkbox]", parentDIV.prev()).attr("checked", "checked");

            } else {
                $("input[type=checkbox]", parentDIV.prev()).removeAttr("checked");
            }
            //console.log($("input[type=checkbox]", parentDIV.prev()).siblings('span').text() + "#" + $("input[type=checkbox]", parentDIV.prev()).siblings('span').attr('title'));
        }
    });
//});

function ModalHide() {
    $find("ModalPopupExtender1").hide();
}

function hideColumn() {

    var selected = "";
    //Reference the TreeView.
    var tree = document.getElementById("cblGridColumnList");

    //Reference the CheckBoxes in TreeView.
    var checkboxes = tree.getElementsByTagName("INPUT");

    var ShowColspan = [];
    var AllCol = [];
    var LimitColHead = [];
    var HeadCol = [];
    //Loop through the CheckBoxes.
    for (var i = 0; i < checkboxes.length; i++) {

        var GetSpan = checkboxes[i].closest('div').previousSibling.getElementsByTagName('span')[0];
        //If CheckBox is checked.
        //Fetch the Text from the adjacent SPAN element.
        var text = checkboxes[i].nextSibling.innerHTML;

        //Fetch the Value from the Title(ToolTip) of CheckBox.
        var value = checkboxes[i].title;

        if (checkboxes[i].checked) {
            if (GetSpan != undefined) {
                LimitColHead.push(GetSpan.textContent + "#" + GetSpan.title);
            }

            ShowColspan.push(text + "#" + value);
            
        }
        else {
            if (GetSpan != undefined) {
                HeadCol.push(GetSpan.textContent + "#" + GetSpan.title);
            }

            selected += text + "#" + value + "~~";
            
        }

        AllCol.push(text + "#" + value);
        
    }

    console.log(AllCol);

    var selectedSplit = selected.split('~~');

    //when selected, Hide column 
    for (var k = 0; k < selectedSplit.length; k++) {
        var lenGridview = $("#GrdFixationMode > tbody > tr:nth-child(n)");
        for (var j = 0; j <= lenGridview.length; j++) {
            $("#GrdFixationMode > tbody > tr:nth-child(" + j + ") [data-title|='" + selectedSplit[k] + "']").css("display", "none");
        }
    }

    //heading title hide colspan dynamic 
    var count = {};
    HeadCol.forEach(function (i) { count[i] = (count[i] || 0) + 1; });

    var Limitcount = {};
    LimitColHead.forEach(function (i) { Limitcount[i] = (Limitcount[i] || 0) + 1; });

    for (var p = 0; p < Object.entries(Limitcount).length; p++) {
        $("#GrdFixationMode > tbody > tr:nth-child(1) [data-title|='" + Object.entries(Limitcount)[p][0] + "']").attr("colspan", Object.entries(Limitcount)[p][1]);
        $("#GrdFixationMode > tbody > tr:nth-child(1) [data-title|='" + Object.entries(Limitcount)[p][0] + "']").css("display", "revert");
    }

    //when not selected, show column
    for (var k = 0; k < ShowColspan.length; k++) {
        var lenGridview = $("#GrdFixationMode > tbody > tr:nth-child(n)");
        for (var j = 0; j <= lenGridview.length; j++) {
            $("#GrdFixationMode > tbody > tr:nth-child(" + j + ") [data-title|='" + ShowColspan[k] + "']").css("display", "revert");
        }
    }
    $find("ModalPopupExtender1").hide();
    return false;
};


$(document).ready(function () {
    //Make the DIV element draggagle:
    dragElement(document.getElementById("Panel2"));
    dragElement(document.getElementById("Panel3"));
});
function dragElement(elmnt) {
    var pos1 = 0, pos2 = 0, pos3 = 0, pos4 = 0;
    if (document.getElementById(elmnt.id + "header")) {
        /* if present, the header is where you move the DIV from:*/
        document.getElementById(elmnt.id + "header").onmousedown = dragMouseDown;
    } else {
        /* otherwise, move the DIV from anywhere inside the DIV:*/
        elmnt.onmousedown = dragMouseDown;
    }

    function dragMouseDown(e) {
        e = e || window.event;
        e.preventDefault();
        // get the mouse cursor position at startup:
        pos3 = e.clientX;
        pos4 = e.clientY;
        document.onmouseup = closeDragElement;
        // call a function whenever the cursor moves:
        document.onmousemove = elementDrag;
    }

    function elementDrag(e) {
        e = e || window.event;
        e.preventDefault();
        // calculate the new cursor position:
        pos1 = pos3 - e.clientX;
        pos2 = pos4 - e.clientY;
        pos3 = e.clientX;
        pos4 = e.clientY;
        // set the element's new position:
        elmnt.style.top = (elmnt.offsetTop - pos2) + "px";
        elmnt.style.left = (elmnt.offsetLeft - pos1) + "px";
    }

    function closeDragElement() {
        /* stop moving when mouse button is released:*/
        document.onmouseup = null;
        document.onmousemove = null;
    }
}
