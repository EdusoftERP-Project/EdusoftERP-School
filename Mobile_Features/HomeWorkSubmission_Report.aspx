<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="HomeWorkSubmission_Report.aspx.cs" Inherits="Reports_HomeWorkSubmission_Report" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<%--<script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
     <link href="../bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet"
        type="text/css" />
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
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>--%>

    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            $('#txtdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtdate')[0].value = fngetDate();
            $('#txtend').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtend')[0].value = fngetDate();
            $('#ddlbatch1').prop('disabled', 'disabled');
            $('#ddlclass1').prop('disabled', 'disabled');
            $('#ddldivision1').prop('disabled', 'disabled');
            $('#txtteacher1').prop('disabled', 'disabled');
            $('#ddlsem1').prop('disabled', 'disabled');
            $('#txtSub1').prop('disabled', 'disabled');
            $('#txttopic1').prop('disabled', 'disabled');
            $('#txtstudent').prop('disabled', 'disabled');
            $('#wait').hide();
            fngetbatchcodes1('2');
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "") {
                    if ($('#txtstudent')[0].value.length >= 1) {
                        fngetStudentCode($('#txtstudent'));
                    }
                }
            });

            $('#ddlclass1').bind("change", function () {
                if ($(this).val() != "0") {
                    // GetSubject();
                    fngetDivison1($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text);
                }
            });
            $('#ddlbatch1').bind('change', function () {
                if ($(this).val() != "0") {

                    fngetStandard1($('#ddlbatch1 option:selected').text());

                }
            });
            $('#ddldivision1').bind("change", function () {
                debugger;
                if ($(this).val() != "0") {
                    // GetSubject();
                    GetTeacherList1($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text, $('#ddldivision1 option:selected')[0].text);
                }
            });
            $('#ddlclass1').bind("change", function () {
                if ($(this).val() != "0") {
                    // GetSubject();
                    fngetDivison1($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text);
                }
            });

            $('#ddlbatch1').bind('change', function () {
                debugger;
                if ($(this).val() != "0") {
                    if ($(this).val() == "PRIMARY" || $(this).val() == "SECONDARY" || $(this).val() == "PRE-PRIMARY") {
                       // $("#Td1").show();
                       // $("#Td2").show();
                    }
                    else {
                        $("#Td1").hide();
                        $("#Td2").hide();

                    }

                    fngetStandard($('#ddlbatch1 option:selected').text());
                    if ($(this).val() == "PRIMARY" || $(this).val() == "SECONDARY") {
                        $("#ddlsem1").empty();
                        $("#ddlsem1").append("<option>YYY</option>");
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
            $("#txtteacher1").on("change", function () {
                $.ajax({
                    type: "POST",
                    data: "{BankId: '" + $("#ddlbatch1").val() + "', BatchCode:'" + $("#ddlclass1")[0].value + "',semester:'" + $("#ddlsem1")[0].value + "'}",
                    url: "HomeWorkSubmission_Report.aspx/GetSubjectCodewithbatchidsemester",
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
            $("#txtSub1").on("change", function () {
                $.ajax({
                    type: "POST",
                    data: "{BankId: '" + $("#ddlbatch1").val() + "', BatchCode:'" + $("#ddlclass1")[0].value + "',semester:'" + $("#ddlsem1")[0].value + "',Sub:'" + $("#txtSub1")[0].value + "'}",
                    url: "HomeWorkSubmission_Report.aspx/GetTopicName",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#txttopic1").find("option").empty();
                        $("#txttopic1").find("option").append("<option value='0'>YYY</option>");
                        var branch = JSON.parse(msg.d);
                        $.each(branch, function (index, obj) {
                            $("#txttopic1").append("<option value='" + obj.ModuleName + "'>" + obj.ModuleName + "</option>");
                        });
                    },
                    error: function (msg) {
                        console.log(msg);
                    }
                });
            });

            $("#txttopic1").on("change", function () {
                debugger;
                if ($("#txttopic1").val() != "0") {
                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $("#ddlbatch1").val() + "', BatchCode:'" + $("#ddlclass1")[0].value + "',semester:'" + $("#ddlsem1")[0].value + "',Sub:'" + $("#txtSub1")[0].value + "',topic:'" + $("#txttopic1 ")[0].value + "' }",
                        url: "HomeWorkSubmission_Report.aspx/GetBranchList11",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            $("#txtchapter").find("option").empty();
                            $("#txtchapter").find("option").append("<option value='0'>YYY</option>");
                            var branch = JSON.parse(msg.d);
                            $.each(branch, function (index, obj) {
                                $("#txtchapter").append("<option value='" + obj.Chapter_Name + "'>" + obj.Chapter_Name + '|' + obj.Date + '|' + obj.SUBMISSIONDATE + "</option>");
                            });
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
            });

     });

        function fngetbatchcodes1(cnt) {
            $.ajax({
                type: "POST",
                url: "HomeWorkSubmission_Report.aspx/GetBatchcodemastercourse",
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

        function fngetStandard1(BatchCode) {
            debugger;
            $.ajax({
                type: "POST",
                url: "HomeWorkSubmission_Report.aspx/GetStandard",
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
                        fngetDivison1($('#ddlbatch1 option:selected').text(), $('#ddlclass1 option:selected')[0].text)
                       // GetTeacherList1();
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
        }

        function GetTeacherList1(BatchCode, standard) {
            $.ajax({
                type: "POST",
                data: "{batch:'" + BatchCode + "',std:'" + standard + "'}",
                url: "HomeWorkSubmission_Report.aspx/GetTeacherList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#txtteacher1").empty();
                    $("#txtteacher1").append("<option value='0'>YYY</option>");
                    var banks = JSON.parse(msg.d);
                    $.each(banks, function (index, obj) {
                        $("#txtteacher1").append("<option value='" + obj.Teacher_name + "'>" + obj.Teacher_name + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        } 

        function fngetDivison1(batch, standard) {
            debugger;

            $.ajax
            ({
                type: "POST",
                url: "HomeWorkSubmission_Report.aspx/GetDivision",
                data: "{batchcode:'" + batch + "',classname:'" + standard + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length > 0) {
                        $('#ddldivision1').get(0).options.length = 0
                        $('#ddldivision1').get(0).options[0] = new Option("YYY", "0");
                        $.each(msg.d, function (index, item) {
                            $('#ddldivision1').get(0).options[$('#ddldivision1').get(0).options.length] = new Option(item.Division, item.strClass);
                        });


                    }
                },
                error: function (msg) {
                    jAlert('Loading Error', 'Error Message', function (r) {
                        $('#ddldivision1').focus();
                    });
                    return;
                }
            });
        }

        function fngetbatchcodes1(cnt) {
            $.ajax({
                type: "POST",
                url: "HomeWorkSubmission_Report.aspx/GetBatchcodemastercourse",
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

        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                //                url: "../MasterPage/Default.aspx/GetStudentCode",
                //                data: "{isCondition:1}",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:4,surname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[5]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }


        function rdoclick(ratio) {
            debugger;
            if (ratio.value == "1") {
                window.location.reload();
                // $('#txtdate').prop('disabled', 'disabled');
                // $('#txtend').prop('disabled', 'disabled');
                $('#ddlbatch1').prop('disabled', 'disabled');
                $('#ddlclass1').prop('disabled', 'disabled');
                $('#ddldivision1').prop('disabled', 'disabled');
                $('#txtteacher1').prop('disabled', 'disabled');
                $('#ddlsem1').prop('disabled', 'disabled');
                $('#txtSub1').prop('disabled', 'disabled');
                $('#txttopic1').prop('disabled', 'disabled');
                $('#txtstudent').prop('disabled', 'disabled');
                // $("#autocompleteTable").hide();
                deleteRow('autocompleteTable');
            }
            else if (ratio.value == "3") {
                $('#ddlbatch1').prop('disabled',null);
                $('#ddlclass1').prop('disabled', null);
                $('#ddldivision1').prop('disabled', null);
                $('#txtteacher1').prop('disabled', null);
                $('#ddlsem1').prop('disabled', null);
                $('#txtSub1').prop('disabled', null);
                $('#txttopic1').prop('disabled', null);
               // $('#txtstudent').prop('disabled', null);
                $('#autocompleteTable').hide();
                $('#autocompleteTable1').hide();
                $('#txttotal1').hide();
                $('#txtprogress').hide();
                $('#txtstudent').prop('disabled', 'disabled');
                // $("#autocompleteTable").hide();
                deleteRow('autocompleteTable');
            }
            else {
                debugger;
                $('#ddlbatch1').prop('disabled', 'disabled');
                $('#ddlclass1').prop('disabled', 'disabled');
                $('#ddldivision1').prop('disabled', 'disabled');
                $('#txtteacher1').prop('disabled', 'disabled');
                $('#ddlsem1').prop('disabled', 'disabled');
                $('#txtSub1').prop('disabled', 'disabled');
                $('#txttopic1').prop('disabled', 'disabled');
                //$('#txtstudent').prop('disabled', 'disabled');
                $('#txtstudent').prop('disabled', null);
                // $("#autocompleteTable").hide();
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
           
            debugger;
            if ($('input[name=rd]:checked').val() == '2') {
                if ($("#txtstudent")[0].value == "YYY" || $("#txtstudent")[0].value == "") {
                    jAlert('Plaese Enter Student  Code', 'Information Message', function () {
                    });
                    return false;
                }

            }

            if ($('input[name=rd]:checked').val() == '3') {
                if ($('#ddlbatch1 option:selected').text() == "YYY" || $("#txtteacher1")[0].value == ""){
                    jAlert('Plaese Select Section', 'Information Message', function () {
                        $("#ddlbatch1").focus();
                    });
                    return false;
                }
                    if ($('#ddlclass1 option:selected').text() == "YYY" || $("#ddlclass1")[0].value == "") {
                    jAlert('Plaese Select Standard', 'Information Message', function () {
                        $("#ddlclass1").focus();
                    });
                    return false;
                }
                    if ($('#ddldivision1 option:selected').text() == "YYY" || $("#ddldivision1")[0].value == "") {
                    jAlert('Plaese Select division', 'Information Message', function () {
                        $("#ddldivision1").focus();
                    });
                    return false;
                }
             
            }

            $('#wait').show();
            $.ajax({
                type: "POST",
                url: "HomeWorkSubmission_Report.aspx/existholydetail",
                data: "{StartDate:'" + $("#txtdate")[0].value + "',EndDate:'" + $("#txtend")[0].value + "',radio:'" + $('input[name=rd]:checked').val() + "',section:'" + $('#ddlbatch1 option:selected').text() + "',class1:'" + $('#ddlclass1 option:selected').text() + "',div:'" + $('#ddldivision1 option:selected').text() + "', teacher: '" + $('#txtteacher1').val() + "', semestertext: '" + $('#ddlsem1 option:selected').text() + "', sub: '" + $('#txtSub1 option:selected').text() + "',topic: '" + $('#txttopic1 option:selected').text() + "',studentcode:'" + $('#txtstudent')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                datatype: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        deleteRow("autocompleteTable");
                        //$('#Table1').show();
                        if ($('input[name=rd]:checked').val() == "1") {
                            $('#autocompleteTable').show();
                            addTableRowDetails('#autocompleteTable', msg);
                            $('#Table3').show();
                            var vikas = msg.d[msg.d.length - 1].GrandTotalBalanceFee;
                            vikas /= msg.d.length;
                            $('#tdrefundamount')[0].innerHTML = (vikas).toFixed(2);
                        }
                        else if ($('input[name=rd]:checked').val() == "2") {

                            $('#autocompleteTable').hide();
                            $('#autocompleteTable1').show();
                            addTableRowDetails1('#autocompleteTable1', msg);
                            var vikas = notdone;
                            var vikas1 = pending;
                            var vikas2 = done;
                            //---------not done---------------
                            vikas /= msg.d.length;
                            var txt = vikas * 100;
                            var substr = +(txt).toFixed(2);
                            //------------done------------
                            vikas2 /= msg.d.length;
                            var txt1 = vikas2 * 100;
                            var substr1 = +(txt1).toFixed(2);

                            //--------pending--------
                            vikas1 /= msg.d.length;
                            var txt2 = vikas1 * 100;
                            var substr2 = +(txt2).toFixed(2);
                            // var round = Math.Round((txt), 2, MidpointRounding.AwayFromZero);
                            $('#txtprogress').show();
                            $('#Table3').hide();
                            $('#txtnotdone')[0].innerHTML = substr + '%';
                            $('#txtdone')[0].innerHTML = substr1 + '%';
                            $('#txtpending')[0].innerHTML = substr2 + '%';
                        }
                        $('#wait').hide();

                    }
                    else {
                        //if ($('input[name=rd]:checked').val() == "3") {
                        //    $('#txtprogress').hide();
                        //    ShowmodaldialogueBox();
                        //}
                        //$('#autocompleteTable').hide();
                        //$('#autocompleteTable1').hide();
                        //$('#txttotal1').hide();
                        jAlert('Record is not there.', 'Information Message', function (r) {
                            $('#wait').hide();                                   
                        });
                    }
                                                            

                },
                error: function () {
                    jAlert("Error Occured.Please try again", "Error Message", function () {
                        // window.location.reload();
                        $('#wait').hide();
                        return false;
                    });
                }
            });
            $('#wait').show();
        }

        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "HomeWorkSubmission_Report.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=AssignmentReport.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {

                }
            });
        }


        var notdone = 0;
        var pending = 0;
        var done = 0;
        function addTableRowDetails1(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            //            var Access = '<%= Session["Access"] %>';

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;

                    var Access = msg.d[z].Address;
                    // var link =  msg.d[z].Level;
                    var filename = msg.d[z].FilledDate;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;' align='center' >";
                                tds += msg.d[z].MotherMail;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += msg.d[z].BatchFor;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += msg.d[z].Access;
                                tds += "</td>";
                                break;

                            case 4:
                                tds += "<td style='width:5%;' align='center' >";

                                tds += msg.d[z].ClassGroup;


                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:5%; ' align='center' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;


                            //case 6:
                            //    tds += "<td style='width:5%; ' align='center' >";
                            //    tds += msg.d[z].MotherMail;
                            //    tds += "</td>";
                            //    break;

                            case 6:
                                tds += "<td style='width:5%; ' align='center' >";
                                tds += msg.d[z].FatherMail;
                                tds += "</td>";
                                break;


                            //case 8:
                            //    tds += "<td style='width:5%; ' align='center' >";
                            //    tds += msg.d[z].SelfMail;
                            //    tds += "</td>";
                            //    break;

                            case 7:
                                tds += "<td style='width:5%; ' align='center' >";
                                tds += msg.d[z].admissionstd;
                                tds += "</td>";
                                break;

                            case 8:
                                tds += "<td style='width:5%; ' align='center' >";
                                tds += msg.d[z].Subject;
                                tds += "</td>";
                                break;
                            case 9:
                                debugger;
                                var dateFrom = msg.d[z].BatchFor;
                                var dateTo = msg.d[z].Subject;

                                var d1 = dateFrom.split("/");
                                var d2 = dateTo.split("/");

                                var from = new Date(d1[2], parseInt(d1[1]) - 1, d1[0]);  // -1 because months are from 0 to 11
                                var to = new Date(d2[2], parseInt(d2[1]) - 1, d2[0]);
                                tds += "<td style='width:8%;' align='left' >";
                                if (from > to && Access == "") {
                                    tds += "<span  style='color:red'> NOT DONE </span>"
                                    notdone++;
                                }
                                else if (from <= to && Access == "") {
                                    tds += "<span  style='color:BLUE'> PENDING </span>"
                                    pending++;
                                }
                                else {
                                    tds += "<span style='color:green';> " + msg.d[z].Address + " </span>";
                                    done++;
                                }
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%; ' align='center' >";
                                tds += msg.d[z].UserName;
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
        }




        function addTableRowDetails(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            //            var Access = '<%= Session["Access"] %>';
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    var Access = msg.d[z].Name;
                    // var link =  msg.d[z].Level;
                    var filename = msg.d[z].FilledDate;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;' align='center' >";
                                tds += msg.d[z].BatchFor;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += msg.d[z].MotherMail;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += msg.d[z].Access;
                                tds += "</td>";
                                break;

                            case 4:
                                tds += "<td style='width:5%;' align='center' >";

                                tds += msg.d[z].ClassGroup;
                                

                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:5%; ' align='center' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;


                            //case 6:
                            //    tds += "<td style='width:5%; display:none; ' align='center' >";
                            //    tds += msg.d[z].MotherMail;
                            //    tds += "</td>";
                            //    break;

                            case 6:
                                tds += "<td style='width:5%; ' align='center' >";
                                tds += msg.d[z].FatherMail;
                                tds += "</td>";
                                break;


                            //case 8:
                            //    tds += "<td style='width:5%; ' align='center' >";
                            //    tds += msg.d[z].SelfMail;
                            //    tds += "</td>";
                            //    break;

                            case 7:
                                tds += "<td style='width:5%; ' align='center' >";
                                tds += msg.d[z].Subject;
                                tds += "</td>";
                                break;
                          
                            case 8:
                                tds += "<td style='width:5%; ' align='center' >";
                                tds += msg.d[z].LeaveReason;
                                tds += "</td>";
                                break;
                            //case 9:
                            //    tds += "<td style='width:5%; ' align='center' >";
                            //    tds += msg.d[z].LeaveReason;
                            //    tds += "</td>";
                            //    break;
                            case 9:
                                tds += "<td style='width:5%; ' align='center' >";
                                tds += msg.d[z].FilledDate;
                                tds += "</td>";
                                break;

                            case 10:
                                tds += "<td style='width:5%; ' align='center' >";
                                if (msg.d[z].GrandTermI < 90) {
                                    tds += "<span style='color:red'>" + msg.d[z].GrandTermI + ".00%" + "</span>";
                                }
                                else {
                                    tds += msg.d[z].GrandTermI + ".00%";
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
        }




    </script>







<input type="hidden" id="hiddenBatchId" enableviewstate="true" />  
<input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />  
<input type="hidden" id="hiddenNotesPath" enableviewstate="true" />  
<input type="hidden" id="hiddenFileName" enableviewstate="true" /> 

<br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Mobile App >>View HomeWork-Submission - Report  </span>
<div class="header" style="background-color:#060613;color:FloralWhite; font-family:Book Antiqua; display:none;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
    <input id="Radio1" class="radioButton" checked="checked" name="rd" style="display:none"; value="1"  type="radio" onclick="rdoclick(this);"/><span style=" font-family:Book Antiqua;"></span>
       <input id="Radio2" class="radioButton" name="rd" value="2"  style="display:none"; type="radio" onclick="rdoclick(this);"/><span style=" font-family:Book Antiqua;"></span>
</div>

<table style="width: 90%;color:Black;font-weight:bold;margin-top:25px; font-family:Book Antiqua" class="data-table" id="inputTbl" align="center"
border="0">
<tr>

<td style="display:none;">ID</td>
<td style="display:none;"><input type="text" class="form-control input-sm" style="width: 250px;" id="Text3" /></td>
<td style="width:168" align="right">
 Start Date
</td>
<td width="40%">
<input type="text" class="input-sm form-control inputText" style="width: 140px;"
                    id="txtdate" placeholder="DD/MM/YYYY" onblur="GetDayName();"  />
</td>
<td align="right">
  End  Date
</td>
<td>
<input id="txtend"  class="input-sm form-control inputText" placeholder="DD/MM/YYYY" class="inputText" type="text" />
</td>
</tr>
<tr>
               <td style="height: 5px; display:none; width:218px" align="right" colspan="1" >
                    <label id="Label2">
                        Date&nbsp;&nbsp;
                    </label>
                </td>
                  <td style="width: 215px;display:none; ">
                        <input id="Text1" style="width:200px;" onfocus="DoFocus(this);" onblur="GetDayName();" class="form-control input-sm"  disabled="disabled"/>
                    </td>
                 <td style="height: 5px; display:none;" align="right" colspan="1" >
                    <label id="Label3">
                        Day&nbsp;&nbsp;
                    </label>
                </td>
                   <td colspan=2; style="width: 200px;display:none;" >
                   <input  id="Text2" class="form-control input-sm" type="text" style="width:200px" disabled="disabled"/>
           
                    </td>
                    
                 
                </tr>
                <tr>
               <td style="height: 5px; width:218px" align="right" colspan="1">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 403px">
                    <select id="ddlbatch1" class="form-control input-sm" style="width: 200px;">
                        <option value="0">YYY</option>
                   
                    </select>
                </td>
                
               <td style="height: 5px; width:171px" align="right" colspan="1">
                    Standard&nbsp;&nbsp;
                </td>
                <td colspan=2; class="Label" align="left">
                    <select id="ddlclass1" class="form-control input-sm" style="width: 200px;">
                        <option value="0">YYY</option>
                    </select>
                </td>
              
            </tr>
            <tr>
             <td style="height: 5px;" align="right" colspan="1">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" >
                    <select id="ddldivision1" class="form-control input-sm" style="width: 200px;">
                        <option>YYY</option>
                    </select>
                </td>
                <td style="height: 5px; width:332px" align="right" colspan="1">
                    Class Teacher&nbsp;&nbsp;
                </td>
                <td colspan=2; class="Label" align="left" >
                    <select id="txtteacher1" class="form-control input-sm" style="width: 200px;">
                        <option>YYY</option>
                    </select>
                </td>
                </tr>
                <tr>

                 <td id="Td1" align="right" style="display:none" > For Semester </td>
<td id="Td2" style="display:none">
<%--<input id="txtsubjectname" class="form-control input-sm" style="width: 150px;"/>--%>
  <select class="form-control input-sm" id="ddlsem1" style="width: 200px" >
         <option value="0" selected>YYY</option>
          <option value="1">First UNIT TEST</option>
            <option value="2">Second UNIT TEST</option>           
</select>

 </td>
                <td align="right" style="display:none" > Book Name </td>
<td>
<%--<input id="txtsubjectname" class="form-control input-sm" style="width: 150px;"/>--%>
  <select class="form-control input-sm" id="txtSub1" style="width: 200px; display:none" >
                        <option value="0">YYY</option>
                    </select>

 </td>
 <td align="right" style="display:none" >Topic Name </td>
<td >
<%--<input id="txtsubjectname" class="form-control input-sm" style="width: 150px;"/>--%>
  <select class="form-control input-sm" id="txttopic1" style="width: 200px; display:none" >
                        <option value="0">YYY</option>
                    </select>

 </td>

            </tr>
            <tr>
        
            
 <td align="right" >Student Code</td>
<td>
<input type="text" class="form-control input-sm" value="YYY" style="width: 200px;" id="txtstudent" />
</td> 
<td></td><td></td>
            </tr>
           <tr>
<td td colspan="5" align="center">
 <input id="Radio3" class="radioButton" checked="checked" name="rd" value="1"  type="radio" onclick="rdoclick(this);"/><span style=" font-family:Book Antiqua;">FOR ADMIN</span> &nbsp;&nbsp;&nbsp;
       <input id="Radio4" class="radioButton" name="rd" value="2" type="radio" onclick="rdoclick(this);"/><span style=" font-family:Book Antiqua;">FOR PARENTS</span>&nbsp;&nbsp;&nbsp;
       <input id="Radio5" class="radioButton" name="rd" value="3" type="radio" onclick="rdoclick(this);"/><span style=" font-family:Book Antiqua;">FOR  TEACHER</span></td>
       </tr>
           <tr>


 <td colspan="5" align="center">
     <input class="btn btn-primary" id="btnupdtion" type="button" value="Submit" onclick="existhlydetail();" />
   <%-- <input class="btn btn-warning" id="Button2" value="Clear" type="button" onclick="window.location='TextStudentAssignmentUpload.aspx'" />
    <input class="btn btn-github" id="Button3" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />--%>
      <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />                                         
      <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
 

 </td>
 </tr>

</table>
<table  align="center" class="table table-condensed table-bordered data-table" style="width: 100%; display:none; font-family:Book Antiqua" id="autocompleteTable1">
<tr>

<td style="width:5%;color:Blue; font-weight:bold;" align="center">
SR.NO
</td>
<td style="width:7%;color:Blue; font-weight:bold;" align="center">
 HomeWork Date
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Section
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Standard
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Division
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 Teacher Name
</td>
<td style="width:5%;color:Blue; font-weight:bold; display:none;" align="center">
 Semester
</td><td style="width:5%;color:Blue; font-weight:bold;" align="center">
 Subject Name
</td>
<%--<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 Topic Name
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 chapter/Content Name
</td>--%>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Submission Date
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Done/Pending/Not Done
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 Submitted on
</td>
</tr>
</table>
<table  align="center" class="table table-condensed table-bordered data-table" style="width: 100%; font-family:Book Antiqua" id="autocompleteTable">
<tr>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
SR.NO
</td>
<td style="width:7%;color:Blue; font-weight:bold;" align="center">
 HomeWork Date
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Section
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Standard
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Division
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 Teacher Name
</td>
<td style="width:5%;color:Blue; font-weight:bold; display:none;" align="center">
 Semester
</td><td style="width:5%;color:Blue; font-weight:bold;" align="center">
 Subject Name
</td>
<%--<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 Topic Name
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 chapter/Content Name
</td>--%>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Submission Date
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 Total Student
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 Assignment Done
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
 % Done
</td>
</tr>
</table>

<table  align="center" class="table table-condensed table-bordered data-table" style="width: 100%; display:none; font-family:Book Antiqua" id="txttotal1">
<tr>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
SR.NO
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Roll No
</td>
<td style="width:5%;color:Blue; font-weight:bold;" align="center">
Student's
</td>
<td> df</td><br>
<td>
fdasf
</td><br>
<td>vdfa</td>



</tr>
</table>

 <table style="display: none; float: right;" id="Table3">
            <tr>
                <td>
                   Average :-
                </td>
                <td  id="tdrefundamount">
                </td>
            </tr>
        </table>

        <table id="txtprogress" class="data-table" align="center" style="width: 100%; display: none;">
            <tr>
                <td align="center" colspan="18" style="background-color: #D6E5F5;">
                    <strong>PROGRESS RECORD</strong>
                </td>
            </tr>
      <tr>
      <td colspan="2" align="right" style='font-weight:bold;'>DONE</td><td colspan="2" id="txtdone" align="left"  style='font-weight:bold;'></td>
      <td colspan="2" align="right" style='font-weight:bold;'>NOT DONE</td><td colspan="2" id="txtnotdone" align="left"  style='font-weight:bold;'></td>
      <td colspan="2" align="right" style='font-weight:bold;'>PENDING</td><td colspan="2" id="txtpending" align="left"  style='font-weight:bold;'></td>
      </tr>
        </table>


   <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>

</asp:Content>

