

function LTrim(value) {
    var re = /\s*((\S+\s*)*)/;
    return value.replace(re, "$1");
}

function RTrim(value) {
    var re = /((\s*\S+)*)\s*/;
    return value.replace(re, "$1");
}
function DoBlur(fld) {
    fld.className = 'form-control input-sm normalfld';
}

function DoFocus(fld) {
    fld.className = 'form-control input-sm focusfld';
}
function validateEmail(sEmail) {
    var filter = /^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$/;
    if (filter.test(sEmail)) {
        return true;
    }
    else {
        return false;
    }
}

//$('#txtaddress')[0].value = 'DHANIV BAUG, NALASOPARA EAST, PALGHAR-401209.';

function fncharactervalidation(control) {
    $(control).bind('keydown', function (e) {
        if (e.shiftKey || e.ctrlKey || e.altKey) {
            e.preventDefault();
        } else {
            var key = e.keyCode;
            if (!((key == 8) || (key == 32) || (key == 46) || (key >= 35 && key <= 40) || (key >= 65 && key <= 90))) {
                e.preventDefault();
            }
        }
    });
}





function Numericvalidation() {
    if (
            (event.keyCode >= 48 && event.keyCode <= 57) || (event.keyCode >= 96 && event.keyCode <= 105) ||
            (event.keyCode == 8) || (event.keyCode == 9) || (event.keyCode == 12) || (event.keyCode == 27) ||
            (event.keyCode == 37) || (event.keyCode == 39) || (event.keyCode == 46)) {
        return true;
    }
    else {
        return false;
    }
}
function fnNumericvalidation(control) {
    $(control).bind('keydown', function (e) {
        var key = e.which;
        if (
                    (key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
                    (key == 8) || (key == 9) || (key == 12) || (key == 27) ||
                    (key == 37) || (key == 39) || (key == 46)) {
            return true;
        }
        else {
            return false;
        }
    });
}
function kkk(control) { }
function presskey(control) {
    $(control).bind('keyup', function (e) {
        var key = e.which;
        if (key == 13) {
            var splitValue = control.id.split('_');
            if (control.value != "") {
                fninsertsecondyearDetails(splitValue[1], splitValue[2], splitValue[3], control.value, control);
            }
        }
    });
}
function autocomplete(control, array) {
    $(control).autocomplete({ source: array, selectFirst: true });
}

$.fn.focusNextInputField = function () {
    return this.each(function () {
        var fields = $(this).parents('form:eq(0),body').find('input', 'textarea');
        var index = fields.index(this);
        if (index > -1 && (index + 1) < fields.length) {
            if (fields.eq(index + 1).disabled == false)
                fields.eq(index + 1).focus();
        }
        return false;
    });
};
function keypress(control) {
    if (event.keyCode == 13) {
        $(control.id).focusNextInputField();
    }
}
$(function () {

    var $inp = $('input:text');
    $(':input:enabled:visible:first').focus();
    $inp.bind('keydown', function (e) {
        var key = e.which;
        if (key == 13) {
            e.preventDefault();
            var nxtIdx = $inp.index(this) + 1;
            if ($(":input:text:eq(" + nxtIdx + ")").length > 0) {
                if ($(":input:text:eq(" + nxtIdx + ")")[0].disabled == false)
                    $(":input:text:eq(" + nxtIdx + ")").focus();
                else {
                    nxtIdx = $inp.index(this) + 2;
                    if ($(":input:text:eq(" + nxtIdx + ")").length > 0) {
                        if ($(":input:text:eq(" + nxtIdx + ")")[0].disabled == false)
                            $(":input:text:eq(" + nxtIdx + ")").focus();
                        else {
                            nxtIdx = $inp.index(this) + 3;
                            if ($(":input:text:eq(" + nxtIdx + ")").length > 0) {
                                if ($(":input:text:eq(" + nxtIdx + ")")[0].disabled == false)
                                    $(":input:text:eq(" + nxtIdx + ")").focus();
                            }
                            else {
                                nxtIdx = $inp.index(this) + 4;
                                if ($(":input:text:eq(" + nxtIdx + ")").length > 0) {
                                    if ($(":input:text:eq(" + nxtIdx + ")")[0].disabled == false)
                                        $(":input:text:eq(" + nxtIdx + ")").focus();
                                }
                            }
                        }
                    }
                }
            }
        }
    });
});

function fngetTodaysDate() {
    var m_names = new Array("January", "February", "March",
                        "April", "May", "June", "July", "August", "September",
                        "October", "November", "December");

    var d = new Date();
    var curr_date = d.getDate();
    var curr_month = d.getMonth();
    var curr_year = d.getFullYear();
    return curr_date + "-" + m_names[curr_month] + "-" + curr_year;
}
function fngetDate() {
    var d = new Date();
    var currentDate = d.getDate();
    var currentMonth = d.getMonth() + 1;
    var currentYear = d.getFullYear();
    if (currentDate <= 9)
        currentDate = '0' + currentDate;
    if (currentMonth <= 9)
        currentMonth = '0' + currentMonth;
    return currentDate + "/" + currentMonth + "/" + currentYear;
}

function fngetDateMMDDYYYY() {
    var d = new Date();
    var currentDate = d.getDate();
    var currentMonth = d.getMonth() + 1;
    var currentYear = d.getFullYear();
    if (currentDate <= 9)
        currentDate = '0' + currentDate;
    if (currentMonth <= 9)
        currentMonth = '0' + currentMonth;
    return currentMonth + "/" + currentDate + "/" + currentYear;
}

function fnGetWeekDay(date) {
    var d = new Date(date);
    var weekday = new Array(7);
    weekday[0] = "Sunday";
    weekday[1] = "Monday";
    weekday[2] = "Tuesday";
    weekday[3] = "Wednesday";
    weekday[4] = "Thursday";
    weekday[5] = "Friday";
    weekday[6] = "Saturday";

    return weekday[d.getDay()];
}
function fnLastRecordNumber(url, data) {
    $.ajax(
             {
                 type: "POST",
                 url: url,
                 data: data,
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 async: false,
                 success: function (msg) {
                     return msg.d;
                 },
                 error: function (msg) {
                     alert('Error Description:' + msg.d);
                 }
             });
}
function AssignTextboxToAllowNumeric(control) {
    $(control).keydown(function (event) { AllowNumericValues(event); });
}
function AllowNumericValues(event) {
    if (event.keyCode == 46 || event.keyCode == 8 || event.keyCode == 9 || event.keyCode == 27 || event.keyCode == 13 ||
               (event.keyCode == 65 && event.ctrlKey === true) || (event.keyCode >= 35 && event.keyCode <= 39)) {
        return;
    }
    else {
        // Ensure that it is a number and stop the keypress
        if (event.shiftKey || (event.keyCode < 48 || event.keyCode > 57) && (event.keyCode < 96 || event.keyCode > 105)) {
            event.preventDefault();
        }
    }
}
function createTextboxwithvalueDisabled(count, fieldName, width, value, Disabled) {
    var textBox = "";
    if (Disabled == 0)
        textBox = "<input type='text' onFocus='DoFocus(this);' class='form-control input-sm' onBlur='DoBlur(this);' name=" + fieldName + " id=txt" + fieldName + "_" + count + " style='width:" + width + ";text-transform:uppercase;'   value='" + value + "' />";
    else
        textBox = "<input type='text' onFocus='DoFocus(this);' class='form-control input-sm' onBlur='DoBlur(this);' name=" + fieldName + " id=txt" + fieldName + "_" + count + " style='width:" + width + ";text-transform:uppercase;'   value='" + value + "' disabled='disabled'/>";
    return textBox;
}
function createTextbox(count, fieldName, width) {
    var textBox = "<input type='text' onFocus='DoFocus(this);' class='form-control input-sm' onBlur='DoBlur(this);' name=" + fieldName + " id=txt" + fieldName + "_" + count + " style='width:" + width + ";text-transform:uppercase;'   value='' />";
    return textBox;
}
function createTextboxwithvalue(count, fieldName, width, value) {
    var textBox = "<input type='text' onFocus='DoFocus(this);' class='form-control input-sm' onBlur='DoBlur(this);' name=" + fieldName + " id=txt" + fieldName + "_" + count + " style='width:" + width + ";text-transform:uppercase;'   value='" + value + "' />";
    return textBox;
}
function createcheckBox(count, fieldName) {
    var checkbox = "<input type='checkbox' name=checkbox" + count + " id='chk" + fieldName + "' value='' /> ";
    return checkbox;
}
function createcheckBoxWithcheck(count, fieldName, checked) {
    var checkbox;
    if (checked)
        checkbox = "<input type='checkbox' name='" + fieldName + "' id='chk" + count + "' value='1' checked='checked' /> ";
    else
        checkbox = "<input type='checkbox' name='" + fieldName + "' id='chk" + count + "' value='0' /> ";

    return checkbox;
}
function createDateTextbox(count, fieldName) {
    var DatePickertextBox = "<input type='text' class='form-control input-sm' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name=" + fieldName + " id=txtDate_" + fieldName + "_" + count + " style='width:150px;'  value='' />";
    return DatePickertextBox;
}
function createDateTextboxwithvalue(count, fieldName, value) {
    var DatePickertextBox = "<input type='text' class='form-control input-sm' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name=" + fieldName + " id=txtDate_" + fieldName + "_" + count + " style='width:150px;'  value=" + value + " />";
    return DatePickertextBox;
}

function createNumericTextboxwithvalue(count, fieldName, width, maxlength, value) {
    var DatePickertextBox = "<input type='text' class='form-control input-sm' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='" + fieldName + "' id='txtNumeric" + fieldName + "_" + count + "' style='width:" + width + "' maxlength='" + maxlength + "'  value='" + value + "' />";
    return DatePickertextBox;
}
function createNumericTextbox(count, fieldName, width, maxlength) {
    var DatePickertextBox = "<input type='text' class='form-control input-sm' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='" + fieldName + "' id='txtNumeric" + fieldName + "_" + count + "' style='width:" + width + "' maxlength='" + maxlength + "'  value='' />";
    return DatePickertextBox;
}
function createDropDown(mySplitValueList, FieldName) {

    var DropDownList = "<select id=ddl" + FieldName + " style='width:150px;' onFocus='DoFocus(this);' onBlur='DoBlur(this);' />";
    DropDownList += "<option value=''>Select</option>";
    for (j = 0; j < mySplitValueList.length; j++) {
        DropDownList += "<option value=''>" + mySplitValueList[j] + "</option>";
    }
    DropDownList += "<option value='99'>All</option>";
    DropDownList += "</select>";
    return DropDownList;
}

function createTextboxdateNK(count, StudentCode, ChequeNo, LCNumber, fieldName, width) {
    debugger;
    //var textBox = "<input type='text'  placeholder='dd/mm/yyyy' class='form-control input-sm'  name=" + fieldName + " id=txtattendence" + fieldName + "_" + count + " style='width:" + width + ";'   value='" + fngetDateNK() + "'  />";
    //var textBox = "<input type='text'  placeholder='dd/mm/yyyy' class='form-control input-sm'  name=" + fieldName + " id=txtattendence" + fieldName + "_" + count + " style='width:" + width + ";'  />";
    var textBox = "<input type='text'  placeholder='dd/mm/yyyy' class='form-control input-sm'  name=" + fieldName + " id='txtattendence_" + StudentCode + "_" + ChequeNo + "_" + LCNumber + "' style='width:" + width + ";'  />";
    return textBox;
}


function createTextboxwithvalueNK(count, StudentCode, ChequeNo, LCNumber, fieldName, width, value) {
    debugger;
    //var textBox = "<input type='text'  class='form-control input-sm'  name=" + fieldName + " id=txtattendence" + fieldName + "_" + count + " style='width:" + width + ";text-transform:uppercase;'   value='" + value + "' />";
    var textBox = "<input type='text'  placeholder='dd/mm/yyyy' class='form-control input-sm'  name=" + fieldName + " id='txtattendence_" + StudentCode + "_" + ChequeNo + "_" + LCNumber + "' style='width:" + width + ";' value='" + value + "' />";
    return textBox;
}




function createLabel(fieldName, FieldLabel) {
    var label = "<label align='left' style='width:150px;' id=" + fieldName + ">" + FieldLabel + "  </label>";
    return label;
}
function createNumericTextbox_checkNA(count, fieldName, width, maxlength) {
    var DatePickertextBox = "<input type='text' class='form-control input-sm' onFocus='DoFocus(this);' onBlur='onblurcheckvalue(this);' name='" + fieldName + "' id='txtNumeric" + fieldName + "_" + count + "' style='width:" + width + "' maxlength='" + maxlength + "'  value='' />";
    return DatePickertextBox;
}

function createTextboxwithvaluehidden(count, fieldName, width, value) {
    var textBox = "<input type='hidden' onFocus='DoFocus(this);' class='form-control input-sm' onBlur='DoBlur(this);' name=" + fieldName + " id=txt" + fieldName + "_" + count + " style='width:" + width + ";text-transform:uppercase;'   value='" + value + "' />";
    return textBox;
}
function fngetBatchCodeOnKeyPress(control) {
    if ($(control)[0].value != "") {
        $.ajax({
            type: "POST",
            url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
            data: "{BatchCode:'" + $(control)[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $(control).autocomplete({ source: msg.d, selectFirst: true,
                    select: function (event, ui) {
                        var loc_array = ui.item.value.split('|');
                        $(control)[0].value = LTrim(RTrim(loc_array[0]));
                        return false;
                    }
                });
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    control.focus();
                });
                return;
            }
        });
    }
}

function GetMenuDetails(ParentMenu) {
    $.ajax({
        type: "POST",
        url: "../MasterPage/Default.aspx/GetMenuAccess",
        data: "{ParentMenu:'" + ParentMenu + "'}",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (msg) {
            if (msg.d.length > 0) {
                setgroupaccess(msg);
            } else {
                jAlert('No menu assign', 'warning Message', function (r) {
                    //window.location = '../frmlogin.aspx';
                });
            }
        },
        error: function () {
            alert('Error occured master.')
        }
    });
}
//hide menu for other users
function setgroupaccess(msg) {
    for (var i = 0; i < msg.d.length; i++) {
        if ($('#' + msg.d[i].MenuID) != null)
            $('#' + msg.d[i].MenuID).show();
    }
}

//professor master validation

function OnBlurEmailValidation(obj) {
    var filter = new RegExp("^[_a-z0-9-]+(\.[_a-z0-9-]+)*@[a-z0-9-]+(\.[a-z0-9-]+)*(\.[a-z]{2,4})$");
    if (filter.test($("#" + obj.id)[0].value)) {
        return true;
    }
    else {
        return false;
    }
}

function fngetProfessor_NameOnKeyPress(control) {
    if ($(control)[0].value != "") {
        $.ajax({
            type: "POST",
            url: "../MasterPage/Default.aspx/Professor_NameOnKeyEnter",
            data: "{Professor_Name:'" + $(control)[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $(control).autocomplete({ source: msg.d, selectFirst: true,
                    select: function (event, ui) {
                        var loc_array = ui.item.value.split('|');
                        $(control)[0].value = LTrim(RTrim(loc_array[0]));
                        return false;
                    }
                });
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    control.focus();
                });
                return;
            }
        });
    }
}




function fngetDateNK() {
    var d = new Date();
    var currentDate = d.getDate();
    var currentMonth = d.getMonth() + 1;
    var currentYear = d.getFullYear();
    if (currentDate <= 9)
        currentDate = '0' + currentDate;
    if (currentMonth <= 9)
        currentMonth = '0' + currentMonth;
    return currentDate + "/" + currentMonth + "/" + currentYear;
}


function getDateNK() {
    $("[id*=txtattendence]").datepicker({
        showOn: 'button',
        buttonImageOnly: true,
        buttonImage: '../Images/8.png', /// <reference path="../../Images/8.png" />
        dateFormat: 'dd/mm/yy'
    });
}


