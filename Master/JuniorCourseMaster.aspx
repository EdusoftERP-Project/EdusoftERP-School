<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="JuniorCourseMaster.aspx.cs" Inherits="Master_JuniorCourseMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <style>
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
        .style1
        {
            width: 64px;
        }
        .style2
        {
            width: 102px;
        }
        .style3
        {
            font-size: 0.9em;
            color: #000000;
            font-family: Verdana;
            font-style: normal;
            line-height: normal;
            font-variant: normal;
            text-transform: none;
            width: 162px;
        }
        .style4
        {
            font-size: 0.9em;
            color: #000000;
            font-family: Verdana;
            font-style: normal;
            line-height: normal;
            font-variant: normal;
            text-transform: none;
            width: 224px;
        }
        .style5
        {
            width: 62px;
        }
    </style>

<%--============================================================JavaScript==================================================================================================--%>
<script type="text/javascript">
    $(document).ready(function () {

        $('#wait').hide();
        $("#ddlsemester").prop("disabled", true);
        fngetbatchcodes("4"); //To Add batches 


        $('#ddlclass').bind('change', function () {
            if ($('#ddlclass').val() != "0") {
                if ($('input[name=radiobutton]:checked').val() == "1") {
                    CheckForNew();
                }
                if ($('input[name=radiobutton]:checked').val() == "2")
                    fnGetExistingDetails();
            }
        });


    });


    function fngetbatchcodes(cnt) {
        $.ajax({
            type: "POST",
            url: "JuniorCourseMaster.aspx/GetBatchcodemastercourse",
            data: "{ID: '" + cnt + "' }",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0 || msg.d[0] != "") {
                    $('#ddlbatch').children('option').remove();
                  $("#ddlbatch").append('<option value="0">Select</option>');
                    for (var i = 0; i < msg.d.length; i++) {
                        $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                    }
                    fngetStandard(msg.d[0].BatchCode);
                }


            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                });
                return;
            }
        });

    }

    function fngetbatchcodes(cnt) {
        $.ajax({
            type: "POST",
            url: "JuniorCourseMaster.aspx/GetBatchcodemastercourse",
            data: "{ID: '" + cnt + "' }",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0 || msg.d[0] != "") {
                    $('#ddlbatch').children('option').remove();
                    //  $("#ddlbatch").append('<option value="0">Select</option>');
                    for (var i = 0; i < msg.d.length; i++) {
                        $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                    }
                    fngetStandard(msg.d[0].BatchCode);
                }


            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                });
                return;
            }
        });

    }


    function fngetStandard(BatchCode) {  //old
        debugger;
        $.ajax({
            type: "POST",
            url: "JuniorCourseMaster.aspx/GetStandard",
            data: "{BatchCode:'" + BatchCode + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0 || msg.d[0] != "") {
                    $('#ddlclass').children('option').remove();
                    $("#ddlclass").append('<option value="0">SELECT</option>');
                    for (var i = 0; i < msg.d.length; i++) {
                        $("#ddlclass").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                    }
                }
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                });
                return;
            }
        });
    }

    //add /del col in table
    function addTableRow(jQtable, count) {
        debugger;
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);

        var count = parseInt(table.rows.length)-1;

        jQtable.each(function () {
            var $table = $(this);
            debugger;
            // Number of td's in the last table row         
            var n = $('tr:last td', this).length + 1;
            var tds;
            if (((count) % 2) === 0)
                tds = "<tr class='odd'>";
            else
                tds = "<tr class='even'>";
            for (var i = 0; i < n; i++) {
                debugger;
                switch (i) {
                    case 0:
                        tds += "<td style='width:5%;'align='center'>";
                        tds += createcheckBox(count, "_" + count);
                        tds += "</td>";
                        break;
                    case 1:
                        tds += "<td style='width:5%;'align='center'>";
                        tds += count;
                        tds += "</td>";
                        break;
                    case 2:
                        tds += "<td style='width:5%;'align='center'>";
                        tds += createTextboxwithvalue(count, "code", "60px", '');
                        tds += "</td>";
                        break;
                    case 3:
                        tds += "<td style='width:10%;'align='center'>";
                        tds += createTextboxwithvalue(count, "title", "200px", '');
                        tds += "</td>";
                        break;

                    case 4:
                        tds += "<td style='width:7%;'align='center' >";
                        //tds += createNumericTextbox(count, "firstunitmin", "50px", 3);
                        tds += createNumericTextbox_checkNA(count, "firstunitmin", "50px", 3);
                        tds += "</td>";
                        break;

                    case 5:
                        tds += "<td style='width:7%;'align='center' >";
                        //tds += createNumericTextbox(count, "firstunitmax", "50px", 3);
                        tds += createNumericTextbox_checkNA(count, "firstunitmax", "50px", 3);
                        tds += "</td>";
                        break;

                    case 6:
                        tds += "<td style='width:7%;'align='center' >";
                        //tds += createNumericTextbox(count, "firstsemestermin", "50px", 3);
                        tds += createNumericTextbox_checkNA(count, "firstsemestermin", "50px", 3);
                        tds += "</td>";
                        break;

                    case 7:
                        tds += "<td style='width:7%;'align='center' >";
                        //tds += createNumericTextbox(count, "firstsemestermax", "50px", 3);
                        tds += createNumericTextbox_checkNA(count, "firstsemestermax", "50px", 3);
                        tds += "</td>";
                        break;

                    case 8:
                        tds += "<td style='width:7%;'align='left' >";
                        tds += createNumericTextbox_checkNA(count, "secondunitmin", "50px", 3);
                        tds += "</td>";
                        break;
                    case 9:
                        tds += "<td style='width:7%;'align='center' >";
                        //tds += createNumericTextbox(count, "secondunitmax", "50px", 3);
                        tds += createNumericTextbox_checkNA(count, "secondunitmax", "50px", 3);
                        tds += "</td>";
                        break;
                    case 10:
                        tds += "<td style='width:7%;'align='center' >";
                        //tds += createNumericTextbox(count, "secondsemestermin", "50px", 3);
                        tds += createNumericTextbox_checkNA(count, "secondsemestermin", "50px", 3);
                        tds += "</td>";
                        break;
                    case 11:
                        tds += "<td style='width:7%;'align='center' >";
                        //tds += createNumericTextbox(count, "secondsemestermax", "50px", 3);
                        tds += createNumericTextbox_checkNA(count, "secondsemestermax", "50px", 3);
                        tds += "</td>";
                        break;
                    case 12:
                        tds += "<td style='width:7%;'align='center' >";
                        // tds += createNumericTextbox(count, "oralpracmin", "50px", 3);
                        tds += createNumericTextbox_checkNA(count, "oralpracmin", "50px", 3);
                        tds += "</td>";
                        break;
                    case 13:
                        tds += "<td style='width:7%;'align='center' >";
                        // tds += createNumericTextbox(count, "oralpracmax", "50px", 3);
                        tds += createNumericTextbox_checkNA(count, "oralpracmax", "50px", 3);
                        tds += "</td>";
                        break;
                    case 14:
                        tds += "<td style='width:7%;'align='center'>";
                        tds += createcheckBoxWithcheck(count, "isrule", false);
                        tds += "</td>";
                        break;
                }
            }

            tds += '</tr>';

            if ($('tbody', this).length > 0) {
                $('tbody', this).append(tds);
            }
            else {
                $(this).append(tds);
            }

        });
        //add keydownenven to textbox
        $('#CodeTable tr:last input:text').each(function (index) {
            var textbox = $(this)[0];
            keypress(textbox);
        });
    }
    


    function keypress(control) {
        // if (event.keyCode == 13) {
        $(control).bind('keydown', function (e) {
            var key = e.which;
            if (control.id.indexOf('txtNumeric') != -1) {
                if (key != 13) {
                    if (
                            (key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
                            (key == 8) || (key == 9) || (key == 12) || (key == 27) ||
                            (key == 37) || (key == 39) || (key == 46) || (key == 65) || (key == 78)) {
                        //e.preventDefault();
                        return true;
                    }
                    else {
                        return false;
                    }
                }
                else if (key == 13) {
                    if (control.value != "") {
                        $('#' + control.id).focusNextInputField();
                    }
                }
            }
            else {
                if (key == 13) {
                    if (control.value != "") {
                        $('#' + control.id).focusNextInputField();
                    }
                }
            }
        });
    }
    $.fn.focusNextInputField = function () {
        return this.each(function () {
            var fields = $(this).parents('form:eq(0),body').find('input');
            var index = fields.index(this);
            if (index > -1 && (index + 1) < fields.length) {
                if (fields.eq(index + 1)[0].disabled == false)
                    fields.eq(index + 1).focus();

            }
            return false;
        });
    };



    function deleteRow(tableID, isCheck) {
        try {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;

            for (var i = 1; i < rowCount; i++) {
                var row = table.rows[i];
                if (isCheck == 1) {
                    var chkbox = row.cells[0].childNodes[0];
                    if (null != chkbox && true == chkbox.checked) {
                        table.deleteRow(i);
                        rowCount--;
                        i--;
                    }
                } else {
                    table.deleteRow(i);
                    rowCount--;
                    i--;
                }
            }

            //replace text
            CheckCellValue(tableID);

        } catch (e) {
            alert(e);
        }
    }

    function CheckCellValue(tableID) {
        var table = document.getElementById(tableID);
        var rowCount = table.rows.length;
        var rowNumber = 0;
        for (var i = 0; i < rowCount; i++) {
            var row = table.rows[i];
            var srno = row.childNodes[1];
            if (null != srno) {
                if (RTrim(LTrim(srno.innerText)) != RTrim(LTrim("Sr No")) && RTrim(LTrim(srno.innerText)) != "") {
                    srno.innerText = parseInt(rowNumber) + 1;
                    rowNumber++;
                }
            }
        }
    }

    function fninsertcourse() {
        debugger;

        $('#wait').show();
        var table = document.getElementById('CodeTable');
        var count = table.rows.length
        if (count == 1) {
            alert('Please add course details.');
            $('#txtbatchcode').focus();
            return;
        }
        var result;
        var rows = $('#CodeTable tr:gt(0)');
        if ($('input[name=radiobutton]:checked').val() == "2") {
           // FunctionDelete();
        }
        if ($('#ddlclass option:selected').val() == "0") {
            jAlert('Please Select Batch code', 'Warning Message', function (r) {
                this.childNodes[0].focus();
            });
            return;
        }
        rows.each(function (index) {
            debugger;
            var code = "", title = "", firstunitmin = "", firstunitmax = "", firstsemestermin = "", firstsemestermax = "", secondunitmin = "", secondunitmax = "", secondsemestermin = "", secondsemestermax = "", practicalmin = "", practicalmax = "", isrule = "", MinMarks = "".result = "";
            $(this).children("td").each(function () {
                debugger;
                if (this.childNodes.length > 0) {
                    debugger;
                    if (this.childNodes[0].type == "text") {
                        debugger;
                        if (this.childNodes[0].name == "code") {
                            code = this.childNodes[0].value;
                            if (code == "") {
                                jAlert('Please enter subject code', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "title") {
                            title = this.childNodes[0].value;
                            if (title == "") {
                                jAlert('Please enter title', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "firstunitmin") {
                            firstunitmin = this.childNodes[0].value;
                            if (firstunitmin == "") {
                                jAlert('Please enter first unit minimum marks', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "firstunitmax") {
                            firstunitmax = this.childNodes[0].value;
                            if (firstunitmax == "") {
                                jAlert('Please enter first unit maximum marks', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "firstsemestermin") {
                            firstsemestermin = this.childNodes[0].value;
                            if (firstsemestermin == "") {
                                jAlert('Please enter first semester minimum marks', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "firstsemestermax") {
                            firstsemestermax = this.childNodes[0].value;
                            if (firstsemestermax == "") {
                                jAlert('Please enter first semester maximum marks', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "secondunitmin") {
                            secondunitmin = this.childNodes[0].value;
                            if (secondunitmin == "") {
                                jAlert('Please enter second unit minimum marks', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "secondunitmax") {
                            secondunitmax = this.childNodes[0].value;
                            if (secondunitmax == "") {
                                jAlert('Please enter second unit maximum marks', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "secondsemestermin") {
                            secondsemestermin = this.childNodes[0].value;
                            if (secondsemestermin == "") {
                                jAlert('Please enter second semester minimum marks', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "secondsemestermax") {
                            secondsemestermax = this.childNodes[0].value;
                            if (secondsemestermax == "") {
                                jAlert('Please enter second semester maximum marks', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "oralpracmin") {
                            practicalmin = this.childNodes[0].value;
                            if (practicalmax == "") {
                                jAlert('Please enter practical maximum marks', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });

                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "oralpracmax") {
                            practicalmax = this.childNodes[0].value;
                            if (practicalmax == "") {
                                jAlert('Please enter practical maximum marks', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });

                                return;
                            }
                        }
                    } //Closing of type text
                    else if (this.childNodes[0].name == "isrule") {
                        if (this.childNodes[0].checked == true)
                            isrule = "1";
                        else
                            isrule = "0";
                    }

                    if (code != "" && title != "" && firstunitmax != "" && firstsemestermax != "" && secondunitmax != "" && secondsemestermax != "" && practicalmax != ""  && isrule != "") {
                        var ListDetails = [
                        // $('#txtbatchcode')[0].value,
                        $('#ddlclass option:selected').text(),  //0
                                    code,
                                    title,
                                    firstunitmin,
                                    firstunitmax,
                                    firstsemestermin,       //5
                                    firstsemestermax,
                                    secondunitmin,
                                    secondunitmax,
                                    secondsemestermin,
                                    secondsemestermax,      //10
                                    practicalmin,
                                    practicalmax,
                                    $('input[name=radiobutton]:checked').val(),//13
                                    isrule];

                        var jsonText = JSON.stringify({ ilist: ListDetails });
                        debugger;
                        $.ajax({
                            type: "POST",
                            data: jsonText,
                            url: "JuniorCourseMaster.aspx/InsertupdateCourseDetails",
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            async: false,
                            success: function (msg) {
                                result = msg.d;
                            },
                            error: function (msg) {

                                $('#wait').hide();
                                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                                });
                                return;
                            }
                        });
                    }
                }
            });
        });
        //message
        if (result != "") {
            if (result != "Error") {
                if (result != "null" && result != null) {
                    if (result == "-2") {

                        $('#wait').hide();
                        jAlert('Course already exists.', 'Information Message', function (r) {
                            $('#btnsubmit').prop('disabled', null);
                            $('#txtcode').focus();
                        });
                    }
                    else if (result == "200") {

                        $('#wait').hide();
                        jAlert('Course details Updated .', 'Information Message', function (r) {
                            $('#btnsubmit').prop('disabled', true);
                            $('#txtcode').focus();
                        });
                    }
                    else if (result == "-200") {

                        $('#wait').hide();
                        jAlert('Course details not Updated .', 'Information Message', function (r) {
                            $('#btnsubmit').prop('disabled', false);
                            $('#txtcode').focus();
                        });
                    }
                    else {
                        switch ($('input[name=radiobutton]:checked').val()) {
                            case "1":

                                $('#wait').hide();
                                jAlert('Course details inserted.', 'Information Message', function (r) {
                                    // $('#txtbatchcode')[0].value = msg.d;
                                });
                                break;
                            case "2":

                                $('#wait').hide();
                                jAlert('Course details updated.', 'Information Message', function (r) {
                                    // $('#txtcode').focus();
                                });
                                break;
                            default:

                                $('#wait').hide();
                                jAlert('Course details  not updated.', 'Information Message', function (r) {
                                    // $('#txtcode').focus();
                                });
                                break;
                        }
                    }
                }
                else {
                    jAlert('Error occured while inserting course details', 'Error Message', function (r) {
                        $('#txtbatchcode').focus();
                    });
                    return;
                }
            }
            else {
                jAlert('Error occured while inserting course details', 'Error Message', function (r) {
                    $('#txtbatchcode').focus();
                });
                return;
            }
        }
        else {
            jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                //ClearForm();
            });
            return;
        }
    }



    function deleteRow1(tableID) {
        debugger;
        try {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            for (var i = 1; i < rowCount; i++) {
                var row = table.rows[i];

                table.deleteRow(i);
                rowCount++;
                i++;
            }
        }
        catch (e) {
            alert(e);
        }
    }

    function fnGetExistingDetails() {
        debugger;

        $('#wait').show();
        if ($('input[name=radiobutton]:checked').val() == "2") {
            $('#ddlclass').focus();

            if ($('#ddlclass option:selected').val() == "0") {
                jAlert('Please select class.', 'Information Message', function (r) {
                });
                return;
            }
           // deleteRow1('CodeTable');
            $.ajax({
                type: "POST",
                url: "JuniorCourseMaster.aspx/GetExistingCourseDetails",
                data: "{strclass:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                            $('#plus').prop('disabled', 'disabled');
                            $('#minus').prop('disabled', 'disabled');

                            $('#wait').hide();
                            addTableRowwithvalue('#CodeTable', msg);

                    } else {
                            //   
                            $('#wait').hide(); deleteRow('CodeTable', 0);
                        jAlert('Record not found', 'Information Message', function (r) {
                        });

                    }
                },
                error: function () {

                    $('#wait').hide();
                    jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                }
            });
        }
    }



    function addTableRowwithvalue(jQtable, msg) {
        debugger;
        //            deleteRow('CodeTable', 0);
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);

        for (var z = 0; z < msg.d.length; z++) {
            debugger;
            var count = table.rows.length;

            jQtable.each(function () {
                debugger;
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;

                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += createcheckBox(count, "_" + count);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += count-1;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += createTextboxwithvalue(count, "code", "50px", msg.d[z].SubjectCode);
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;'align='left' >";
                            tds += createTextboxwithvalue(count, "title", "200px", msg.d[z].Title);
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:7%;'align='center' >";
                            tds += createNumericTextboxwithvalue(count, "firstunitmin", "50px", 3, msg.d[z].FirstUnitMin);
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:7%;'align='center' >";
                            tds += createNumericTextboxwithvalue(count, "firstunitmax", "50px", 3, msg.d[z].FirstUnitMax);
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:7%;'align='center' >";
                            tds += createNumericTextboxwithvalue(count, "firstsemestermin", "50px", 3, msg.d[z].FirstSemesterMin);
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:7%;'align='center' >";
                            tds += createNumericTextboxwithvalue(count, "firstsemestermax", "50px", 3, msg.d[z].FirstSemesterMax);
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:7%;'align='center' >";
                            tds += createNumericTextboxwithvalue(count, "secondunitmin", "50px", 3, msg.d[z].SecondUnitMin);
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:7%;'align='center' >";
                            tds += createNumericTextboxwithvalue(count, "secondunitmax", "50px", 3, msg.d[z].SecondUnitMax);
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td style='width:7%;'align='center' >";
                            tds += createNumericTextboxwithvalue(count, "secondsemestermin", "50px", 3, msg.d[z].SecondSemesterMin);
                            tds += "</td>";
                            break;
                        case 11:
                            tds += "<td style='width:7%;'align='center' >";
                            tds += createNumericTextboxwithvalue(count, "secondsemestermax", "50px", 3, msg.d[z].SecondSemesterMax);
                            tds += "</td>";
                            break;
                        case 12:
                            tds += "<td style='width:7%;'align='center' >";
                            //tds += createNumericTextboxwithvalue(count, "practicalmin", "50px", 3, msg.d[z].PracticalMin);
                            tds += createNumericTextboxwithvalue(count, "oralpracmin", "50px", 3, msg.d[z].PracticalMin);
                            tds += "</td>";
                            break;
                        case 13:
                            tds += "<td style='width:7%;'align='center' >";
                            //tds += createNumericTextboxwithvalue(count, "practicalmax", "50px", 3, msg.d[z].PracticalMax);
                            tds += createNumericTextboxwithvalue(count, "oralpracmax", "50px", 3, msg.d[z].PracticalMax);
                            tds += "</td>";
                            break;
                        case 14:
                            tds += "<td style='width:7%;'align='center'>";
                            tds += createcheckBoxWithcheck(count, "isrule", msg.d[z].Isrule);
                            tds += "</td>";
                            break;    
                    }
                }
                tds += '</tr>';
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });
        }
        $('#CodeTable input:text').each(function (index) {
            var textbox = $(this)[0];
            keypress(textbox);
        });
    }
    function keypress(control) {
        $(control).bind('keydown', function (e) {
            var key = e.which;
            if (control.id.indexOf('txtNumeric') != -1) {
                if (key != 13) {
                    if (
						(key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
						(key == 8) || (key == 9) || (key == 12) || (key == 27) ||
						(key == 37) || (key == 39) || (key == 46) || (key == 65) || (key == 78)) {
                        return true;
                    }
                    else {
                        return false;
                    }
                }
                else if (key == 13) {
                    if (control.value != "") {
                        $('#' + control.id).focusNextInputField();
                    }
                }
            }
            else {
                if (key == 13) {
                    if (control.value != "") {
                        $('#' + control.id).focusNextInputField();
                    }
                }
            }
        });
    }
    $.fn.focusNextInputField = function () {
        return this.each(function () {
            var fields = $(this).parents('form:eq(0),body').find('input');
            var index = fields.index(this);
            if (index > -1 && (index + 1) < fields.length) {
                if (fields.eq(index + 1)[0].disabled == false)
                    fields.eq(index + 1).focus();
                else if (fields.eq(index + 2)[0].disabled == false)
                    fields.eq(index + 2).focus();
            }
            return false;
        });
    };


    function CheckForNew() { 
     $.ajax({
                type: "POST",
                url: "JuniorCourseMaster.aspx/CheckForNew",
                data: "{strclass:'" + $('#ddlclass option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                                if(msg.d=="False")
                                {
                                     $('#plus').prop('disabled', 'disabled');
                                     $('#minus').prop('disabled', 'disabled');
                                     jAlert('Course Master Exists', 'Information Message', function (r) {
                                     return false;
                                     });
                                }
                                else if(msg.d=="True")
                                {
                                     $('#plus').prop('disabled', false);
                                     $('#minus').prop('disabled', false);
                                }
                            },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                }
            });
        }
    //}

</script>

<%--============================================================HTML==================================================================================================--%>

 <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Examination  >> JR.College Subject Master For Result</span>
    <div class="header" style="padding-left: 30%; ">
        <table style="font-size: 16px;">
            <tr id="trpri">
                    <td id="Td1" style="display:none;">
                 <a  href="kindergardencourseMaster.aspx"> <input type="radio"  value="10" id="Radio1"  class="inputRadio"
                    name="menu" onclick="window.open('kindergardencourseMaster.aspx','_self');" />&nbsp;&nbsp;KINDER-GARDEN</a>&nbsp;&nbsp;
            </td>
                <td id="g38" <%--style="display: none;"--%>>
                    <a href="PrePrimaryCourseMaster.aspx">
                        <input type="radio" value="9" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('PrePrimaryCourseMaster.aspx','_self');" />&nbsp;&nbsp;PRE-PRIMARY</a>&nbsp;&nbsp;
                </td>
                <td id="g39" <%--style="display: none;"--%>>
                    <a href="PrimaryCourseMaster.aspx">
                        <input type="radio" value="3"  id="rbtcomputer" class="inputRadio" name="menu" onclick="window.open('PrimaryCourseMaster.aspx','_self');" />&nbsp;&nbsp;PRIMARY</a>&nbsp;&nbsp;
                </td>
                <td id="g40" <%--style="display: none;"--%>>
                    <a href="CourseMaster.aspx">
                        <input type="radio"  value="4"  id="rbtterm" class="inputRadio" name="menu"
                            onclick="window.open('CourseMaster.aspx','_self');" />&nbsp;&nbsp;SECONDARY</a>&nbsp;&nbsp;
                </td>
                    <td id="g41" <%--style="display: none;"--%>>
                    <a href="JuniorCourseMaster.aspx">
                        <input type="radio"  value="5" checked="checked" id="Radio2" class="inputRadio" name="menu"
                            onclick="window.open('JuniorCourseMaster.aspx','_self');" />&nbsp;&nbsp;JR.COLLEGE</a>&nbsp;&nbsp;
                </td>
            </tr>
        </table>
    </div>
    <div class="header" style="background-color: #D6E5F5; color: #050D14;padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;CREATE&nbsp;&nbsp;<input type="radio"
                value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE</center>
    </div>
    <div class="form">
        <table class="data-table" width="100%" id="table1">
            <tr style="display:none;">
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Semester
                </td>
                <td colspan="3">
                    <select class="form-control input-sm" id="ddlsemester" style="width: 150px;" onchange="fnGetExistingDetails();">
                        <option value="1">First Unit Test</option>
                        <option value="2">First Semester</option>
                        <option value="3">Second Unit Test</option>
                        <option value="4">Second Semester</option>
                    </select>
                </td>
            </tr>
            <tr style="display:none;" >
                <td class="col-sm-2" align="right" style="width: 25%;">
                    Section&nbsp;
                </td>
                <td style="width: 8%;">
                    <select style="width: 150px;" class="form-control input-sm">
                        <option value="0">JR.COLLEGE</option>
                    </select>
                </td>
                <td class="Label" id="tdbatchfor" align="left" style="width: 20%;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 46%;">
                    Batch&nbsp;
                </td>
                <td class="Label" align="left" colspan="3">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                       <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
        </table>

        <table class="data-table" style="width: 100%;">
        <tr>
                <td colspan="4" class="Label" align="left">
                    <input id="plus" type="button" value="+&nbsp;" onclick="addTableRow('#CodeTable',1)"
                        style="height: 25px; width: 35px; text-align: center;" title='Add subject details'
                        onmouseover='this.tiltle' />
                    <input id="minus" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow('CodeTable',1)"
                        style="height: 25px; width: 35px; text-align: center;" title='Remove checked enter subject details'
                        onmouseover='this.tiltle' />
                </td>
            </tr>
            </table>
<%--=======================================================================AutoTable========================================================================--%>   

    <table class="data-table" id="CodeTable" style="width: 110%">
                <tr>
                    <td colspan="4">
                    </td>
                    <td colspan="4" align="center" style="font-weight: bold;">
                        Formative Evaluation
                    </td>
                    <td colspan="6" align="center" style="font-weight: bold;">
                        Summative Evaluation
                    </td>
                    <td></td>
                </tr>
                <tr id="subTitle">
                    <td class="" style=" color:Blue; width: 1%;font-weight:bold;" align="center">
                    </td>
                    <td class="" style=" color:Blue;width: 5%;font-weight:bold;" align="center">
                        Sr No<br />
                    </td>
                    <td class="" style=" color:Blue;width: 5%;font-weight:bold;" align="center">
                        Subject Code<br />
                    </td>
                    <td class="" style=" color:Blue;width: 15%;font-weight:bold;" align="center">
                        Subject Title
                    </td>
                    <td class="" style=" color:Blue;width: 7%;font-weight:bold;" align="center">
                        First Unit<br/>(Min)
                    </td>
                    <td class="" style=" color:Blue;width: 7%;font-weight:bold;" align="center">
                        First Unit<br/>(Max)
                        
                    </td>
                    <td class="" style=" color:Blue;width: 7%;font-weight:bold;" align="center">
                        First Semester<br/>(Min)
                    </td>
                   <td class="" style=" color:Blue;width: 7%;font-weight:bold;" align="center">
                        First Semester<br/>(Max)
                    </td>
                    <td class="" style=" color:Blue;width: 7%;font-weight:bold;" align="center">
                        Second Unit<br/>(Min)
                    </td>
                    <td class="" style=" color:Blue;width: 7%;font-weight:bold;" align="center">
                        Second Unit<br/>(Max)
                    </td>
                    <td class="" style=" color:Blue;width: 7%;font-weight:bold;" align="center">
                        Second Semester<br/>(Min)
                    </td>
                    <td class="" style=" color:Blue;width: 7%; font-weight: bold;" align="center">
                       Second Semester<br/>(Max)
                    </td> 
                    <td class="" style=" color:Blue;width: 7%; font-weight: bold;" align="center">
                        Oral/Project/<br/>Practical (Min)
                    </td>
                    <td class="" style=" color:Blue;width: 7%; font-weight: bold;" align="center">
                        Oral/Project/<br/>Practical (Max)
                    </td>
                    <td class="Label" style=" color:Blue;width: 7%;font-weight: bold;">
                    <br />
                    Rule Applicable
                    </td>
                </tr>
            </table>

            <table class="data-table" style="width: 100%">
            <tr>
                <td align="center">
                    <input class="button" id="btnsubmit" tabindex="-1" value="Submit" type="button" onclick="fninsertcourse();" />
                    <input class="button" tabindex="-1" id="btndownload" value="DownLoad File" type="button" style="display:none;"
                        disabled="disabled" onclick="fnDownloadFile()" />
                    <%--<input class="button" tabindex="-1" id="btnclear" value="Clear" type="button" onclick="window.location='../Master/CourseMaster.aspx'" />--%>
                    <input class="button btn-danger" tabindex="-1" id="btnclear" value="Clear" type="button" onclick="window.location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>

              <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>

