<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="TopicEntry.aspx.cs" Inherits="Entry_TopicEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
     <link href="../bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet" type="text/css" />
    <script src="../bower_components/jquery/jquery.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
     <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5" media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
      <link href="../App_Themes/navmenu.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
   <link rel="stylesheet" type="text/css" href="../App_Themes/jquery-ui-1.8.9.custom.css" />
    <link href="../App_Themes/jquery.alerts.css" rel="stylesheet" type="text/css" />
    <link rel="SHORTCUT ICON" href="../signumlogo.ico" />
  <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>

    <title></title>
         <style type="text/css">
        .form_label
        {
            text-transform: capitalize;
            text-align: right;
            color: #3773AF;
            font-family: Verdana;
            font-size: 0.95em;
            font-weight:bold;
        }
        .form_value
        {
            text-transform: uppercase;
            font-family: Verdana;
            font-size: 0.95em;
            color: black;
        }
        .table_value
        {
            text-transform: capitalize;
            text-align: center;
            font-family: Verdana;
            font-size: 0.95em;
            font-weight:bold;
            color: black;
        }
        .table_label
        {
            text-transform: uppercase;
            font-family: Verdana;
            font-size: 0.95em;
        }
        table
        {
            border-collapse: collapse;
        }
    </style>

<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        fngetbatchcodes("2");

        $('#txtdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $('#txtdate')[0].value = fngetDate();
        $('#autocompleteTable').hide();
        GetDayName();
        $('#txtbatch').focus();
        $('#Table1').hide();

        $('#txtbatch').bind('keyup', function (e) {
            //debugger;
            if ($('#txtbatch')[0].value != "") {
                if ($('#txtbatch')[0].value.length >= 1) {
                    fngetBatchCode($('#txtbatch'));
                }
            }
        });

        $('#ddlbatch').bind('change', function () {
            debugger;
            if ($(this).val() != "0") {
                if ($(this).val() == "PRIMARY" || $(this).val() == "SECONDARY" || $(this).val() == "PRE-PRIMARY") {
                   // $("#sanketsemestervalue").show();
//$("#sanketsemester").show();
                }
                else {
                    $("#sanketsemestervalue").hide();
                    $("#sanketsemester").hide();

                }

                fngetStandard($('#ddlbatch option:selected').text());
                if ($(this).val() == "PRIMARY" || $(this).val() == "SECONDARY") {
                    $("#ddlsem").empty();
                    $("#ddlsem").append("<option>SELECT SEMESTER</option>");
                    $("#ddlsem").append("<option value='3'>FIRST UNIT TEST</option>");
                    $("#ddlsem").append("<option value='1'>FIRST SEMESTER</option>");
                    $("#ddlsem").append("<option value='4'>SECOND UNIT TEST</option>");
                    $("#ddlsem").append("<option value='2'>SECOND SEMESTER</option>");

                }
                else {
                    $("#ddlsem").empty();
                    $("#ddlsem").append("<option value='3'>FIRST UNIT TEST</option>");
                    $("#ddlsem").append("<option value='1'>SECOND UNIT TEST</option>");
                }

            }
        });

        $('#ddlbatch1').bind('change', function () {
            debugger;
            if ($(this).val() != "0") {
                //                if ($(this).val() == "PRIMARY" || $(this).val() == "SECONDARY") {
                //                    $("#sanketsemestervalue").show();
                //                    $("#sanketsemester").show();
                //                }
                //                else {
                //                    $("#sanketsemestervalue").hide();
                //                    $("#sanketsemester").hide();
                //                }

                fngetStandard1($('#ddlbatch1 option:selected').text());
                if ($(this).val() == "PRIMARY" || $(this).val() == "SECONDARY") {
                    $("#ddlsem1").empty();
                    $("#ddlsem1").append("<option>SELECT SEMESTER</option>");
                    $("#ddlsem1").append("<option value='3'>FIRST UNIT TEST</option>");
                    $("#ddlsem1").append("<option value='1'>FIRST SEMESTER</option>");
                    $("#ddlsem1").append("<option value='4'>SECOND UNIT TEST</option>");
                    $("#ddlsem1").append("<option value='2'>SECOND SEMESTER</option>");

                }
                else {
                    $("#ddlsem1").empty();
                    $("#ddlsem1").append("<option value='3'>FIRST UNIT TEST</option>");
                    $("#ddlsem1").append("<option value='1'>SECOND UNIT TEST</option>");
                }

            }
        });
        $('#ddlbatch').bind('change', function () {
            debugger;
            if ($(this).val() != "0") {
                if ($(this).val() == "PRIMARY" || $(this).val() == "SECONDARY") {
                    $("#ddlsem1").empty();
                    $("#ddlsem1").append("<option>SELECT SEMESTER</option>");
                    $("#ddlsem1").append("<option value='3'>FIRST UNIT TEST</option>");
                    $("#ddlsem1").append("<option value='1'>FIRST SEMESTER</option>");
                    $("#ddlsem1").append("<option value='4'>SECOND UNIT TEST</option>");
                    $("#ddlsem1").append("<option value='2'>SECOND SEMESTER</option>");

                }
                else {
                    $("#ddlsem1").empty();
                    $("#ddlsem1").append("<option value='3'>FIRST UNIT TEST</option>");
                    $("#ddlsem1").append("<option value='1'>SECOND UNIT TEST</option>");
                }

            }
        });


        $('#Text5').bind('keyup', function (e) {
            debugger;
            if ($('#Text5')[0].value != "") {
                if ($('#Text5')[0].value.length >= 1) {
                    fngetBatchCodeUpdation($('#Text5'));
                }
            }
        });



        $('#txtSub').bind('keyup', function (e) {
            debugger;
            if ($('#txtSub')[0].value != "") {
                if ($('#txtSub')[0].value.length >= 1) {
                    //fngetSubCode($('#txtSub'));
                }
            }
        });

        $("#ddlclass").on("change", function () {
            $.ajax({
                type: "POST",
                data: "{BankId: '" + $("#ddlbatch").val() + "', BatchCode:'" + $("#ddlclass")[0].value + "',semester:'" + $("#ddlsem")[0].value + "'}",
                url: "TopicEntry.aspx/GetSubjectCodewithbatchidsemester",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtSub").find("option").empty();
                    $("#txtSub").find("option").append("<option value='0'>SELECT SUBJECT</option>");
                    //                    var branch = JSON.parse(msg.d);
                    //                    $.each(branch, function (index, obj) {
                    for (var i = 0; i < msg.d.length; i++) {
                        $("#txtSub").append("<option value='" + msg.d[i] + "'>" + msg.d[i] + "</option>");
                    }

                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        });

        $("#ddlclass").on("change", function () {
            if ($("#ddlbatch").val() == "JR.COLLEGE") {
                $.ajax({
                    type: "POST",
                    data: "{BankId: '" + $("#ddlbatch").val() + "', BatchCode:'" + $("#ddlclass")[0].value + "',semester:'" + $("#ddlsem")[0].value + "'}",
                    url: "TopicEntry.aspx/GetSubjectCodewithbatchidsemester",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#txtSub").find("option").empty();
                        $("#txtSub").find("option").append("<option value='0'>SELECT SUBJECT</option>");
                        //                    var branch = JSON.parse(msg.d);
                        //                    $.each(branch, function (index, obj) {
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#txtSub").append("<option value='" + msg.d[i] + "'>" + msg.d[i] + "</option>");
                        }

                    },
                    error: function (msg) {
                        console.log(msg);
                    }

                });
            }
        });


        $("#ddlclass1").on("change", function () {
            $.ajax({
                type: "POST",
                data: "{BankId: '" + $("#ddlbatch1").val() + "', BatchCode:'" + $("#ddlclass1")[0].value + "',semester:'" + $("#ddlsem1")[0].value + "'}",
                url: "TopicEntry.aspx/GetSubjectCodewithbatchidsemester1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#txtSub1").find("option").empty();
                    $("#txtSub1").find("option").append("<option value='0'>YYY</option>");
                    //                    var branch = JSON.parse(msg.d);
                    //                    $.each(branch, function (index, obj) {
                    for (var i = 0; i < msg.d.length; i++) {
                        $("#txtSub1").append("<option value='" + msg.d[i] + "'>" + msg.d[i] + "</option>");
                    }

                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        });


        $("#Select1").on("change", function () {
            $.ajax({
                type: "POST",
                data: "{BankId: '" + $("#Select1").val() + "', BatchCode:'" + $("#Text5")[0].value + "'}",
                url: "TopicEntry.aspx/GetBranchList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#Select2").find("option").empty();
                    $("#Select2").find("option").append("<option value='0'>YYY</option>");
                    var branch = JSON.parse(msg.d);
                    $.each(branch, function (index, obj) {
                        $("#Select2").append("<option value='" + obj.Title + "'>" + obj.Title + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        });

    });

    function fngetbatchcodes(cnt) {
        $.ajax({
            type: "POST",
            url: "TopicEntry.aspx/GetBatchcodemastercourse",
            data: "{ID: '" + cnt + "' }",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0 || msg.d[0] != "") {
                    $('#ddlbatch').children('option').remove();
                    //                        $("#ddlbatch").append('<option value="0">Select</option>');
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

    function fngetStandard(BatchCode) {
        debugger;
        $.ajax({
            type: "POST",
            url: "TopicEntry.aspx/GetStandard",
            data: "{BatchCode:'" + BatchCode + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0 || msg.d[0] != "") {
                    $('#ddlclass').children('option').remove();
                    $("#ddlclass").append('<option value="0">Select</option>');
                    for (var i = 0; i < msg.d.length; i++) {
                        $("#ddlclass").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                    }
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text)
                }
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                });
                return;
            }
        });
    }

    function fngetStandard1(BatchCode) {
        debugger;
        $.ajax({
            type: "POST",
            url: "TopicEntry.aspx/GetStandard1",
            data: "{BatchCode:'" + BatchCode + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0 || msg.d[0] != "") {
                    $('#ddlclass1').children('option').remove();
                    $("#ddlclass1").append('<option value="0">YYY</option>');
                    for (var i = 0; i < msg.d.length; i++) {
                        $("#ddlclass1").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                    }
                    fngetDivison($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text)
                }
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                });
                return;
            }
        });
    }




    function fngetbatchcodes1(cnt) {
        $.ajax({
            type: "POST",
            url: "TopicEntry.aspx/GetBatchcodemastercourse1",
            data: "{ID: '" + cnt + "' }",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0 || msg.d[0] != "") {
                    $('#ddlbatch1').children('option').remove();
                    $("#ddlbatch1").append('<option value="0">YYY</option>');
                    for (var i = 0; i < msg.d.length; i++) {
                        $("#ddlbatch1").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                    }
                    fngetStandard1(msg.d[0].BatchCode);
                }
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                });
                return;
            }
        });

    }

    function fngetStandardclass(BatchCode, ratio) {
        $.ajax({
            type: "POST",
            url: "TopicEntry.aspx/GetStandard",
            data: "{BatchCode:'" + BatchCode + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (ratio == "3" || ratio == "4") {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlclass_notebook').children('option').remove();
                        $("#ddlclass_notebook").append('<option value="0">----Select----</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlclass_notebook").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                        }
                    }
                }
                else if (ratio == "7" || ratio == "8") {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlclass_other').children('option').remove();
                        $("#ddlclass_other").append('<option value="0">----Select----</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlclass_other").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                        }
                    }
                }
                else {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlclass_order').children('option').remove();
                        $("#ddlclass_order").append('<option value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlclass_order").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                            
                        }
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


    function fngetBatchCode(control) {
        //debugger;
        $.ajax({
            type: "POST",
            url: "TopicEntry.aspx/GetBatchCodeOnKeyEnter",
            data: "{BatchCode:'" + $(control)[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $('#txtbatch').autocomplete({ source: msg.d,
                    select: function (event, ui) {
                        var loc_array = ui.item.value.split('|');
                        if (loc_array.length > 0) {
                            $('#txtbatch')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtbatch')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                            $('#hiddenBatchId')[0].value = LTrim(RTrim(loc_array[4]));
                            $('#txtSub').focus();

                            if (LTrim(RTrim(loc_array[2])) == "13" || LTrim(RTrim(loc_array[2])) == "14" || LTrim(RTrim(loc_array[2])) == "15") {
                                $('#sanketsemester').show();
                                $('#sanketsemestervalue').show();
                                findsemester();
                            }
                            else {
                                $('#sanketsemester').hide();
                                $('#sanketsemestervalue').hide();
                                getsubwithoutsem(LTrim(RTrim(loc_array[2])));
                            }
                        }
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

    function fngetBatchCodeUpdation(control) {
        debugger;
        $.ajax({
            type: "POST",
            url: "TopicEntry.aspx/GetBatchCodeOnKeyEnterUpdation",
            data: "{BatchCode:'" + $(control)[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $('#Text5').autocomplete({ source: msg.d,
                    select: function (event, ui) {
                        var loc_array = ui.item.value.split('|');
                        if (loc_array.length > 0) {
                            $('#Text5')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#Text5')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                            $('#hiddenBatchId')[0].value = LTrim(RTrim(loc_array[4]));
                            $('#Select2').focus();
                            if (LTrim(RTrim(loc_array[2])) == "11" || LTrim(RTrim(loc_array[2])) == "12") {
                                $('#Select1').attr('disabled', 'disabled')
                                getsubwithoutsem1(LTrim(RTrim(loc_array[2])));
                            }
                            else {
                                debugger;
                                $('#Select1').attr('disabled', null)
                                if (LTrim(RTrim(loc_array[2])) == "13") {
                                    // $("#Select1").append("<option value='0'>YYY</option>");
                                    $("#Select1").append("<option value='1'>FIRST SEMESTER</option>");
                                    $("#Select1").append("<option value='2'>SECOND SEMESTER</option>");
                                }
                                else if (LTrim(RTrim(loc_array[2])) == "14") {
                                    $("#Select1").append("<option value='3'>THIRD SEMESTER</option>");
                                    $("#Select1").append("<option value='4'>FOURTH SEMESTER</option>");
                                }
                                else if (LTrim(RTrim(loc_array[2])) == "15") {
                                    $("#Select1").append("<option value='5'>FIFTH SEMESTER</option>");
                                    $("#Select1").append("<option value='6'>SIXTH SEMESTER</option>");
                                }
                            }
                        }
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

    function findsemester() {
        debugger;
        $.ajax({
            type: "POST",
            url: "TopicEntry.aspx/Getsem",
            data: "{Date:'" + $("#txtdate")[0].value + "', BatchCode:'" + $('#txtbatch')[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#ddlsem").find("option").empty();
                //$("#ddlsem").find("option").append("<option value='0'>--SELECT--</option>");
                var branch = JSON.parse(msg.d);
                $.each(branch, function (index, obj) {
                    $("#ddlsem").append("<option value='" + obj.semesterint + "'>" + obj.semestertext + "</option>");
                });

                findsubject();
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    control.focus();
                });
                return;
            }
        });
    }

    function findsemester1() {
        debugger;
        $.ajax({
            type: "POST",
            url: "TopicEntry.aspx/Getsem1",
            data: "{Date:'" + $("#txtdate")[0].value + "', BatchCode:'" + $('#Text5')[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#Select1").find("option").empty();
                $("#Select1").find("option").append("<option value='0'>YYY</option>");
                var branch = JSON.parse(msg.d);
                $.each(branch, function (index, obj) {
                    $("#Select1").append("<option value='" + obj.semestertext + "'>" + obj.semestertext + "</option>");
                });

                findsubject1();
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    control.focus();
                });
                return;
            }
        });
    }


    function findsubject() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{BankId: '" + $("#ddlsem").val() + "', BatchCode:'" + $("#txtbatch")[0].value + "'}",
            url: "TopicEntry.aspx/GetBranchList",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {

                $("#txtSub").find("option").empty();
                $("#txtSub").find("option").append("<option value='0'>--SELECT--</option>");
                var branch = JSON.parse(msg.d);
                $.each(branch, function (index, obj) {
                    $("#txtSub").append("<option value='" + obj.Title + "'>" + obj.Title + "</option>");
                });
            },
            error: function (msg) {
                console.log(msg);
            }
        });
    }

  



  



 

    
    function fnUploadFile(file) {
        debugger;
        if ($("#txtbatch")[0].value == "") {
            jAlert("Please Enter Batch Name", "Eror Message", function () {
            });
            return false;
        }
        if ($("#txtSub")[0].value == "") {
            jAlert("Please Enter Subject Name", "Eror Message", function () {
            });
            return false;
        }

        var fileUpload = $("#" + file.id).get(0);
        var imgpath = fileUpload;

        var files = fileUpload.files;
        var imags = files[0].name;
        var fileextension = imags.split('.');
        debugger;
        if (fileextension[1].toString() != "pdf" && fileextension[1].toString() != "txt" && fileextension[1].toString() != "html" && fileextension[1].toString() != "png" && fileextension[1].toString() != "jpeg" && fileextension[1].toString() != "jpg") {
            jAlert("Only pdf Files are allowed", "Warning Message", function () {
                window.location.reload();
            });
            return false;
        }

        var data = new FormData();
        for (var i = 0; i < files.length; i++) {
            data.append(files[i].name, files[i]);
        }
        $.ajax({
            url: "PdfHandler.ashx",
            type: "POST",
            data: data,
            contentType: false,
            processData: false,
            success: function (file, response) {
                debugger;
                if (response != "Error") {
                    $('#hiddenNotesPath')[0].value = "../TeacherAssigment/" + imags;
                    $("#hiddenFileName")[0].value = imags;
                    //fnInsertNotes();
                }
            },
            error: function (err) {
                alert(err.statusText)
            }
        });
    }

    function assigndetail() {
        $.ajax({
            type: "POST",
            url: "TopicEntry.aspx/InsertNotes",
            data: "{Section:'" + $('#ddlbatch')[0].value + "',standard:'" + $('#ddlclass option:selected').val() + "',Semester:'" + $('#ddlsem option:selected').text() + "',Subject:'" + $("#txtSub")[0].value + "', topic:'" + $("#txthomework")[0].value + "', radio:'" + $('input[name=rd]:checked').val() + "', ID:'" + $("#Text1")[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d == "100") {
                    jAlert("Record Saved successfully ", "Information Message", function () {
                        window.location.reload();
                        return false;
                    });
                }
                else if (msg.d == "-100") {
                    jAlert("Topic already in use!", "Information Message", function () {
                        window.location.reload();
                        return false;
                    });
                }
                else if (msg.d == "-120") {
                    jAlert("Something Went Wrong", "Information Message", function () {
                        window.location.reload();
                        return false;
                    });
                }
                else if (msg.d == "50") {
                    jAlert("Record Updated Successfully ", "Information Message", function () {
                        window.location.reload();
                        return false;
                    });
                }
            },
            error: function (msg) {
                jAlert("Error Occured.Please try again", "Error Message", function () {
                    window.location.reload();
                    return false;
                });
            }
        });
    }

    function GetDayName() {
        debugger;
        $.ajax({
            type: "POST",
            contentType: "application/json; charset=utf-8",
            data: "{Date:'" + $("#txtdate")[0].value + "'}",
            url: "TopicEntry.aspx/GetDayName",
            success: function (msg) {
                $("#txttodayday")[0].value = msg.d;
            },
            error: function (msg) {
            }
        })
    }

    function rdoclick(ratio) {
        debugger;
        if (ratio.value == "1") {
            window.location.reload();
            $("#inputTbl").show();
            $("#autocompleteTable").hide();
            deleteRow('autocompleteTable');
        }
        else {
            debugger;
            $('#Table1').show();
            fngetbatchcodes1("2");
            //$("#autocompleteTable").show();
            $("#inputTbl").hide();
            //existhlydetail("0");
            deleteRow('autocompleteTable');

        }
    }

    function deleteRow(tableID) {
        debugger;
        try {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;

            for (var i = 1; i < rowCount; i++) {
                var row = table.rows[i];

                table.deleteRow(i);
                rowCount--;
                i--;
            }
        }
        catch (e) {
            alert(e);
        }
    }

    function existhlydetail() {
        $('#wait').show();
        debugger;
        $.ajax({
            type: "POST",
            data: "{Section:'" + $('#ddlbatch1')[0].value + "',standard:'" + $('#ddlclass1 option:selected').val() + "',Semester:'" + $('#ddlsem1 option:selected').text() + "',Subject:'" + $("#txtSub1 option:selected").text()+ "', radio:'" + $('input[name=rd]:checked').val() + "'}",
            url: "TopicEntry.aspx/existholydetail",
            contentType: "application/json; charset=utf-8",
            datatype: "json",
            success: function (msg) {

                if (msg.d.length > 0) {
                    deleteRow("autocompleteTable");
                    $('#autocompleteTable').show();
                    addTableRowDetails('#autocompleteTable', msg);
                    $('#wait').hide();
                }
            },
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgid').focus(); });
                $('#wait').hide();
            }
        });
    }

    function existhlydetail1(id) {
        debugger;
        $.ajax({
            type: "POST",
            data: "{ID:'" + id + "'}",
            url: "TopicEntry.aspx/existholydetail1",
            contentType: "application/json; charset=utf-8",
            datatype: "json",
            success: function (msg) {

                if (msg.d.length > 0) {
                    deleteRow("autocompleteTable");
                    $('#autocompleteTable').hide();
                    AssignvalueTextBoxes(msg.d[0]);
                }
            },
            // 
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgid').focus(); });
            }
        });
    }

    function AssignvalueTextBoxes(item) {
        debugger;
        $('#Table1').hide();
        $('#inputTbl').show();
        $("#Text1")[0].value = item.Class;
        $("#ddlbatch")[0].value = item.BatchFor;
        $('#ddlclass')[0].value = item.Access;
        $('#ddlsem')[0].value = item.MotherMail;
        $("#txtSub")[0].value = item.ClassGroup;
        $("#txthomework")[0].value = item.Name;

        if ($("#ddlsem")[0].value = item.MotherMail == "") {
            $("#sanketsemestervalue").hide();
            $("#sanketsemester").hide();
        }

        else {
            $("#ddlsem").empty();
            $("#ddlsem").append("<option value='NA'>" + item.MotherMail + "</option>").attr("selected", "selected");
        }

        $("#txtSub").empty();
        $("#txtSub").append("<option value='NA'>" + item.ClassGroup + "</option>").attr("selected", "selected");
        $("#ddlbatch").empty();
        $("#ddlbatch").append("<option value='NA'>" + item.BatchFor + "</option>").attr("selected", "selected");
        $("#ddlclass").empty();
        $("#ddlclass").append("<option value='NA'>" + item.Access + "</option>").attr("selected", "selected");
        //        $("#txtSub")[0].value = item.ClassGroup;
        $("#ddlbatch").attr("disabled", true);
        $("#ddlclass").attr("disabled", true);
        $("#txtbatch").attr("disabled", true);
        $("#ddlsem").attr("disabled", true);
        $("#txtSub").attr("disabled", true);
        $('#Submit1')[0].value = "Update";
    }

    function addTableRowDetails(jQtable, msg) {
        debugger;
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);
        //            var Access = '<%= Session["Access"] %>';
        var viku = 0;
        for (var z = 0; z < msg.d.length; z++) {
            var count = table.rows.length;
            jQtable.each(function () {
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
                            debugger;
                            tds += "<td style='width:5%;' align='center'>";
                          
                                tds += count;
                            
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%; display:none;' align='center'>";
                            tds += msg.d[z].Class;
                            tds += "</td>";
                            break;
                        //                        case 2:    
                        //                            tds += "<td style='width:5%; display:none;' align='center' >";    
                        //                            tds += msg.d[z].BatchFor;    
                        //                            tds += "</td>";    
                        //                            break;    
                        //                        case 3:    
                        //                            tds += "<td style='width:5%; display:none;' align='center' >";    
                        //                            tds += msg.d[z].Access;    
                        //                            tds += "</td>";    
                        //                            break;    
                        case 2:
                            tds += "<td style='width:7%;' align='center' >";
                            //tds += msg.d[z].FatherMail
                            tds += msg.d[z].BatchFor;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;' align='center' >";
                            // tds += msg.d[z].MotherMail;
                           
                                tds += msg.d[z].Access;
                          
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:10%; display:none;' align='left' >";
                            // tds += msg.d[z].ClassGroup;
                         
                                tds += msg.d[z].MotherMail;
                           
                                   
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:12%;' align='left' >";
                
                                tds += msg.d[z].ClassGroup;
                           
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:12%;' align='left' >";
                    
                                tds += msg.d[z].Name;
                            
                            tds += "</td>";
                            break;
                        case 7:
                            debugger;
                            tds += "<td style='width:5%;' align='center'>";
                            if (msg.d[z].Name == "") {
                                tds += "";
                            }
                            else {
                                tds += "<a href='#'  onclick='existhlydetail1(" + msg.d[z].Class + ")' class='btn btn-success'><b> </b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                            }
                            tds += "</td>";
                            break;

                        case 8:
                            debugger;
                            tds += "<td style='width:5%;' align='center'>";
                            if (msg.d[z].Name == "") {
                                tds += "";
                            }
                            else {
                                //                      var Access = '<%= Session["Access"] %>';
                                //                    if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                tds += "<a href='#'  onclick='ConfirmDelete(" + msg.d[z].Class + ")' class='btn btn-danger'><b> </b>&emsp;<span class='glyphicon glyphicon-delete'></span></a>"
                            }
                            tds += "</td>";
                            break;

                    }
                }
                tds += '</tr>';
                if ($('tbody', this).length > 0)
                    $('tbody', this).append(tds);
                else
                    $(this).append(tds);
            });
        }
        $('#autocompleteTable input:text').each(function (index) {
            var textbox = $(this)[0];
        });
    }

    function ConfirmDelete(control) {
        jConfirm("Are you sure you want to delete?", "Warning", function (r) {
            if (r) {
                fnDelete(control);
            }
        });
    }

    function fnDelete(control) {
        debugger;

        $.ajax({
            type: "POST",
            data: "{ID:" + control + "}",
            url: "TopicEntry.aspx/DeleteMssg",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d == "100") {
                    jAlert("Record deleted Successfully", "Message", function () {
                        window.location.reload();
                        //getexistingnews();
                    });
                }
                else {
                    jAlert("Error Occured.Please try again", "Message", function () {
                        //getexistingnews();
                    });
                }
            },
            error: function (msg) {
                jAlert("Error Occured", "Message", function () {
                });
            }
        });
    }

</script>

<%--=================================================================HTML=================================================================================--%>
<input type="hidden" id="hiddenBatchId" enableviewstate="true" />  
<input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />  
<input type="hidden" id="hiddenNotesPath" enableviewstate="true" />  
<input type="hidden" id="hiddenFileName" enableviewstate="true" />  
<br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Mobile App >>  Topic Entry</span>
<div class="header" style="color:White;padding-left:0px; font-family:Book Antiqua">
<center>    <input id="Radio1" class="radioButton" checked="checked" name="rd" value="1"  type="radio" onclick="rdoclick(this);"/><span style=" font-family:Book Antiqua;">ADD</span>
       <input id="Radio2" class="radioButton" name="rd" value="2" type="radio" onclick="rdoclick(this);"/><span style=" font-family:Book Antiqua;">UPDATE</span></center>
</div>

<table style="width: 90%;color:Black;font-weight:bold;margin-top:25px; font-family:Book Antiqua" class="data-table" id="Table1" align="center"
border="0">
<tr >

<td style="display:none;">ID</td>
<td style="display:none;"><input type="text" class="form-control input-sm" style="width: 250px;" id="Text2" /></td>
<td style="display:none";>
DATE
</td>
<td width="50%" style="display:none";>
<input type="text" class="input-sm form-control inputText" style="width: 140px;"
                    id="Text3" placeholder="DD/MM/YYYY" onblur="GetDayName();" disabled="disabled" />
</td>
<td style="display:none";>
    Day
</td>
<td style="display:none";>
<input id="Text4" class="inputText" type="text" disabled="disabled" />
</td>
</tr>

<tr>
<td style="height: 5px; width:12%" align="right" colspan="1">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select class="form-control input-sm" id="ddlbatch1" style="width: 200px;">
                        <option value="0">YYY</option>
                   
                    </select>
                </td>
                 <td style="height: 5px; width:12%" align="right" colspan="1">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select class="form-control input-sm" id="ddlclass1" style="width: 200px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
                </tr>
                <tr>
<td id="Td1" align="right" style="display:none" >For Semester</td>
<td id="Td2" style="display:none"> 
<select class="form-control input-sm" id="ddlsem1" style="width: 200px" >
         <option value="0" selected>YYY</option>
          <option value="1">First UNIT TEST</option>
            <option value="2">Second UNIT TEST</option>           
</select>
</td>
<td>Subject Name</td>
<td>
<select class="form-control input-sm" id="txtSub1" style="width: 200px" >
            <option value="SELECT SUBJECT" selected>YYY</option>
</select>
</td>
</tr>
<tr>

<td colspan="2"></td>
</tr>

<tr>
 <td colspan="5" align="center">
     <input class="btn btn-primary" id="Button1" type="button" value="Submit"onclick="existhlydetail();" />
    <input class="btn btn-warning" id="Button2" value="Clear" type="button" onclick="window.location='TextStudentAssignmentUpload.aspx'" />
    <input class="btn btn-github" id="Button3" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
 

 </td>
 </tr>
</table>

<table style="width: 90%;color:Black;font-weight:bold;margin-top:25px; font-family:Book Antiqua" class="data-table" id="inputTbl" align="center"
border="0">
<tr >

<td style="display:none;">ID</td>
<td style="display:none;"><input type="text" class="form-control input-sm" style="width: 250px;" id="Text1" /></td>
<td style="display:none";>
DATE
</td>
<td width="50%" style="display:none";>
<input type="text" class="input-sm form-control inputText" style="width: 140px;"
                    id="txtdate" placeholder="DD/MM/YYYY" onblur="GetDayName();" disabled="disabled" />
</td>
<td style="display:none";>
    Day
</td>
<td style="display:none";>
<input id="txttodayday" class="inputText" type="text" disabled="disabled" />
</td>
</tr>

<tr>
<td style="height: 5px; width:12%" align="right" colspan="1">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select class="form-control input-sm" id="ddlbatch" style="width: 200px;">
                        <option value="0">Select</option>
                   
                    </select>
                </td>
                 <td style="height: 5px; width:12%" align="right" colspan="1">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select class="form-control input-sm" id="ddlclass" style="width: 200px;">
                        <option value="0">-----Select-----</option>
                    </select>
                </td>
                </tr>
                <tr>
<td id="sanketsemester" align="right" style="display:none" >For Semester</td>
<td id="sanketsemestervalue"  style="display:none"> 
<select class="form-control input-sm" id="ddlsem" style="width: 200px" >
         <option value="0" selected>Select Semester</option>
          <option value="1">First UNIT TEST</option>
            <option value="2">Second UNIT TEST</option>           
</select>
</td>
<td align=center">Subject Name</td>
<td>
<select class="form-control input-sm" id="txtSub" style="width: 200px" >
            <option value="SELECT SUBJECT" selected>SELECT SUBJECT</option>
</select>
</td>
<%--</tr>--%>
<%--<tr>

<td colspan="2"></td>
</tr>--%>
<%--<tr>--%>
                <td align="right">
                    <label>Topic&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</label>
                </td>
                <td style="width: 227px" colspan="1">
                <input id="txthomework" class="form-control input-sm" type="text" />
                 </td>
                 <%--<td colspan="2"></td>--%>
                 </tr>
<tr>
 <td colspan="5" align="center">
     <input class="btn btn-primary" id="Submit1" type="button" value="Submit"onclick="assigndetail();" />
    <input class="btn btn-warning" id="Submit2" value="Clear" type="button" onclick="window.location='TextStudentAssignmentUpload.aspx'" />
    <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
 

 </td>
 </tr>

</table>

<table  align="center" class="table table-condensed table-bordered data-table" style="width: 100%; font-family:Book Antiqua" id="autocompleteTable">
<tr>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
SR.No.
</td>
<td style="width:5%;color:Blue; font-weight:bold; display:none;" align="center">
ID
</td>
<td style="width:5%;color:Blue; font-weight:bold; display:none;" align="center">
DATE
</td>
<td style="width:5%;color:Blue; font-weight:bold; display:none;" align="center">
DAY
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
SECTION
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
STANDARD
</td>

<td style="width:5%;color:Blue; font-weight:bold;" align="center">
SUBJECT
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
UPDATE
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
TOPIC
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
DELETE
</td>
</tr>
</table>

 <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: blue;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: transparent" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>
    </div>


</asp:Content>

