<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="NewTimeTableEntry.aspx.cs" Inherits="Entry_NewTimeTableEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            //Get batch_code on form load
            fngetbatchcode("1");


            //Get class_name on batch bind
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });



            //Get Division on class_name bind.
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#txtstarttime').mask("99:99:99 am ", { placeholder: "__:__:__ am" });
            $('#txtendtime').mask("99:99:99 am", { placeholder: "__:__:__ am" });
            $('#txtbreakafter1').mask("99:99:99 am ", { placeholder: "__:__:__ am" });
            $('#txtbreakafter2').mask("99:99:99 am", { placeholder: "__:__:__ am" });
            $('#txtbreakmin1').mask("99:99:99 am", { placeholder: "__:__:__ am" });

            $('#txtbreakmin2').mask("99:99:99 am", { placeholder: "__:__:__ am" });
            $('#txtlecture').mask("99:99:99 am", { placeholder: "__:__:__ am" });
        });


        // convert minutes into hhmmss formate

        //        function convertminutes(x) {
        //            debugger;
        //             x = parseInt($('#txtBreak1Minutes')[0].value);
        //            var min_time = parseInt(timeInMinutes, 10);
        //            var hours = Math.floor(min_time / 3600);
        //            var minutes = Math.floor((min_time - (hours / 3600)) / 60);
        //            var seconds = min_time - (hours * 3600) - (minutes * 60);
        //            if (hours < 10) { hours = "0" + hours; }
        //            if (minutes < 10) { minutes = "0" + minutes; }
        //            if (seconds < 10) { seconds = "0" + seconds; }
        //            var time = hours + ':' + minutes + ':' + seconds;
        //            $('#txtlecture')[0].value = time;
        //            $('#txtlecture').mask("99:99:99 am", { placeholder: "__:__:__ am" });   
        //            generateTimetable();
        //        }
        function convertbreak1minutes(x) {
            debugger;
            x = parseInt($('#txtBreak1Minutes')[0].value);
            var totalmin = new Date(x).getTime() * 60;
            var hours = parseInt(totalmin / 3600) % 24;
            var minutes = parseInt(totalmin / 60) % 60;
            var seconds = totalmin % 60;

            var result1 = (hours < 10 ? "0" + hours : hours) + ":" + (minutes < 10 ? "0" + minutes : minutes) + ":" + (seconds < 10 ? "0" + seconds : seconds);
            $('#txtbreakmin1')[0].value = (result1);

        }

        function convertbreak2minutes(y) {
            debugger;
            y = parseInt($('#txtBreak2Miniutes')[0].value);
            var totalmin = new Date(y).getTime() * 60;
            var hours = parseInt(totalmin / 3600) % 24;
            var minutes = parseInt(totalmin / 60) % 60;
            var seconds = totalmin % 60;
            var result2 = (hours < 10 ? "0" + hours : hours) + ":" + (minutes < 10 ? "0" + minutes : minutes) + ":" + (seconds < 10 ? "0" + seconds : seconds);
            $('#txtbreakmin2')[0].value = (result2);
        }

        function convertlectureminutes(z) {
            debugger;
            z = parseInt($('#txtLectureMinutes')[0].value);
            var totalmin = new Date(z).getTime() * 60;
            var hours = parseInt(totalmin / 3600) % 24;
            var minutes = parseInt(totalmin / 60) % 60;
            var seconds = totalmin % 60;
            var result3 = (hours < 10 ? "0" + hours : hours) + ":" + (minutes < 10 ? "0" + minutes : minutes) + ":" + (seconds < 10 ? "0" + seconds : seconds);
            $('#txtlecture')[0].value = (result3);
        }
        var arrdays = [{ "ID": "0", "Days": "Monday" }, { "ID": "1", "Days": "Tuesday" }, { "ID": "2", "Days": "Wednesday" }, { "ID": "3", "Days": "Thursday" }, { "ID": "4", "Days": "Friday" }, { "ID": "5", "Days": "Saturday" }, { "ID": "6", "Days": "Sunday"}];
        function createfile() {
            debugger;
            if ($('#Bbatch').val() == "0") {
                jAlert('Please Select Section', 'Information Message', function (r) {
                    $('#Bbatch').focus();
                });
                return;
            }
            if ($('#Bclass').val() == "0") {
                jAlert('Please Select Class', 'Information Message', function (r) {
                    $('#Bclass').focus();
                });
                return;
            }
            if ($('#Bdivision').val() == "0") {
                jAlert('Please Select Division', 'Information Message', function (r) {
                    $('#Bdivision').focus();
                });
                return;
            }
            if ($('#Bacadmic').val() == "0") {
                jAlert('Please Select acadmic year', 'Information Message', function (r) {
                    $('#Bacadmic').focus();
                });
                return;
            }
            $.ajax({
                type: "POST",
                url: "NewTimeTableEntry.aspx/fncreatefile",
                contentType: "application/json; charset=utf-8",
                data: "{batch:'" + $('#Bbatch option:selected').text() + "',clas:'" + $('#Bclass option:selected').text() + "',division:'" + $('#Bdivision option:selected').text() + "',acadmi:'" + $('#Bacadmic option:selected').text() + "'}",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null && msg.d != "") {
                            if (msg.d == "Success") {
                                jAlert('File Created.', 'Information Message', function (r) {
                                    window.open('../reports/ReportViewer.aspx?FileName=Timetable.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                                });
                            }
                            else {
                                jAlert('No Record Found', 'Information Message', function (r) {

                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error while creating file', 'Error Message', function (r) {
                        $('#Button1').focus();
                    });
                }
            });
        }

        function pcreatefile() {
            debugger;
            if ($('#dbatch').val() == "0") {
                jAlert('Please Select Section', 'Information Message', function (r) {
                    $('#dbatch').focus();
                });
                return;
            }
            if ($('#dclass').val() == "0") {
                jAlert('Please Select Class', 'Information Message', function (r) {
                    $('#dclass').focus();
                });
                return;
            }
            if ($('#ddivision').val() == "0") {
                jAlert('Please Select Division', 'Information Message', function (r) {
                    $('#ddivision').focus();
                });
                return;
            }
            if ($('#dprofessor').val() == "0") {
                jAlert('Please Select Professor', 'Information Message', function (r) {
                    $('#dprofessor').focus();
                });
                return;
            }
            if ($('#acadmic').val() == "0") {
                jAlert('Please Select acadmic year', 'Information Message', function (r) {
                    $('#acadmic').focus();
                });
                return;
            }
            $.ajax({
                type: "POST",
                url: "NewTimeTableEntry.aspx/profcreatefile",
                contentType: "application/json; charset=utf-8",
                data: "{batch:'" + $('#dbatch option:selected').text() + "',clas:'" + $('#dclass option:selected').text() + "',division:'" + $('#ddivision option:selected').text() + "',acadmi:'" + $('#acadmic option:selected').text() + "',professor:'" + $('#dprofessor option:selected').text() + "'}",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null && msg.d != "") {
                            if (msg.d == "Success") {
                                jAlert('File Created.', 'Information Message', function (r) {
                                    window.open('../reports/ReportViewer.aspx?FileName=Timetable.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                                });
                            }
                            else {
                                jAlert('No Record Found', 'Information Message', function (r) {
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error while creating file', 'Error Message', function (r) {
                        $('#Button1').focus();
                    });
                }
            });
        }



        var arrdays = [{ "ID": "0", "Days": "Monday" }, { "ID": "1", "Days": "Tuesday" }, { "ID": "2", "Days": "Wednesday" }, { "ID": "3", "Days": "Thursday" }, { "ID": "4", "Days": "Friday" }, { "ID": "5", "Days": "Saturday" }, { "ID": "6", "Days": "Sunday"}];
        function generateTimetable() {
            debugger;

            if ($('#ddlbatch').val() == "0") {
                jAlert('Please Select Section', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if ($('#ddlclass').val() == "0") {
                jAlert('Please Select Class', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            if ($('#ddldivision').val() == "0") {
                jAlert('Please Select Division', 'Information Message', function (r) {
                    $('#ddldivision').focus();
                });
                return;
            }
            if ($('#txtschooldays').val() == "0" || $('#txtschooldays').val() == null || $('#txtschooldays').val() == "") {
                jAlert('Please enter day', 'Information Message', function (r) {
                    $('#txtschooldays').focus();
                });
                return;
            }
            if ($('#txtstarttime').val().trim() == "" || $('#txtstarttime').val().trim() == "__:__:__ am" || $('#txtstarttime').val().trim() == "0") {
                jAlert('Please enter starttime', 'Information Message', function (r) {
                    $('#txtstarttime').focus();
                });
                return;
            }
            if ($('#txtstarttime').val().trim() == "12:00:00 am" || $('#txtstarttime').val().trim() == "00:00:00 am") {
                jAlert('Please enter proper time format\n(Hours range(1-12):\nMinutes range(0-59):\n    Seconds range(0-59))', 'Information Message', function (r) {
                    $('#txtstarttime').focus();
                });
                return;
            }
            var x = "^(0[1-9]|[1][0-2])[:]" + "(0[0-9]|[1-5][0-9])[:]" + "(0[0-9]|[1-5][0-9])[ ][A|a|P|p][M|m])$";

            if ($('#txtstarttime').val().trim() == x) {
                jAlert('Please enter proper time format\n(Hours range(1-12):\nMinutes range(0-59):\n    Seconds range(0-59))', 'Information Message', function (r) {
                    $('#txtstarttime').focus();
                });
                return;
            }

            if ($('#txtendtime').val().trim() == "" || $('#txtendtime').val().trim() == "__:__:__ am" || $('#txtendtime').val().trim() == "0") {
                jAlert('Please enter endtime', 'Information Message', function (r) {
                    $('#txtendtime').focus();
                });
                return;
            }
            if ($('#txtendtime').val().trim() == "12:00:00 am" || $('#txtendtime').val().trim() == "00:00:00 am" || $('#txtendtime').val().trim() == "11:59:59 pm") {
                jAlert('Please enter proper time format\n(Hours range(1-12):\nMinutes range(0-59):\n    Seconds range(0-59))', 'Information Message', function (r) {
                    $('#txtendtime').focus();
                });
                return;
            }


            if ($('#txtbreakafter1').val() == " " || $('#txtbreakafter1').val() == null) {
                jAlert('Please enter break1', 'Information Message', function (r) {
                    $('#txtbreakafter1').focus();
                });
                return;
            }
            if ($('#txtbreakafter2').val() == " " || $('#txtbreakafter2').val() == null) {
                jAlert('Please enter break2', 'Information Message', function (r) {
                    $('#txtbreakafter2').focus();
                });
                return;
            }
            if ($('#txtBreak1Minutes').val() == " " || $('#txtBreak1Minutes').val() == null) {
                jAlert('Please enter break schedule 1 in minutes', 'Information Message', function (r) {
                    $('#txtBreak1Minutes').focus();
                });
                return;
            }
            if ($('#txtBreak2Miniutes').val() == " " || $('#txtBreak2Miniutes').val() == null) {
                jAlert('Please enter break schedule 2 in minutes ', 'Information Message', function (r) {
                    $('#txtBreak2Miniutes').focus();
                });
                return;
            }
            if ($('#txtLectureMinutes').val() == " " || $('#txtLectureMinutes').val() == null) {
                jAlert('Please enter lecture schedule in minutes ', 'Information Message', function (r) {
                    $('#txtLectureMinutes').focus();
                });
                return;
            }


            //Start Date
            //            var h = $('#txtstarttime')[0].value;
            //            var str = new Array();
            //            str = h.split(':');
            //            var hh = str[0];
            //            var hm = str[1];
            //            var stemp = new Array();
            //            var hs = str[2].split(' ')[0]; 

            //            var startdate = hh + ":" + hm + ":" + hs;
            //            debugger
            //            //End Date
            //            var e = $('#txtendtime')[0].value;
            //            var estr = new Array();
            //            estr = e.split(':');
            //            var ehh = estr[0];
            //            var ehm = estr[1];
            //            var estemp = new Array();
            //            var ehs = estr[2].split(' ')[0];

            //            var enddate = ehh + ":" + ehm + ":" + ehs;
            //            debugger;
            //            //first break
            //            var f = $('#txtbreakafter1')[0].value;
            //            var fstr = new Array();
            //            fstr = f.split(':');
            //            var fhh = fstr[0];
            //            var fhm = fstr[1];
            //            var fstemp = new Array();
            //            var fhs = fstr[2].split(' ')[0];
            //            var firstbreak = fhh + ":" + fhm + ":" + fhs;
            //            debugger;
            //            //secondbreak
            //            var b1 = $('#txtbreakafter2')[0].value;
            //            var b1str = new Array();
            //            b1str = b1.split(':');
            //            var b1hh = b1str[0];
            //            var b1hm = b1str[1];
            //            var b1hs = b1str[2].split(' ')[0];
            //            var secondbreak = b1hh + ":" + b1hm + ":" + b1hs;

            //            function OnRadioClick(radio) {
            //                debugger;
            //                if (radio.value == "1") {
            //                    $('#ddlbatch').val("0");
            //                    $('#ddlclass').val("0");
            //                    $('#ddldivision').val("0");
            //                    $('#txtschooldays')[0].value = "";
            //                    $('#txtstarttime')[0].value = "";
            //                    $('#txtendtime')[0].value = "";
            //                    $('#txtbreakafter1')[0].value = "";
            //                    $('#txtbreakafter2')[0].value = "";
            //                    $('#txtbreakmin1')[0].value = "";
            //                    $('#txtbreakmin2')[0].value = "";
            //                    $('#txtlecture')[0].value = "";
            //                    $('#txtBreak1Minutes')[0].value = "";
            //                    $('#txtBreak2Miniutes')[0].value = "";
            //                    $('#txtLectureMinutes')[0].value = "";
            //                    $('#table1').show();
            //                    $('#table2').hide();
            //                    $('#table3').hide();
            $.ajax({
                type: "POST",
                url: "NewTimeTableEntry.aspx/GetNoOfschooldays",
                data: "{batch:'" + $('#ddlbatch option:selected').text() + "',clas:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "',days:" + $('#txtschooldays')[0].value + ",startday:'" + $('#txtstarttime')[0].value + "',enddtime:'" + $('#txtendtime')[0].value + "',firstbreak:'" + $('#txtbreakafter1')[0].value + "',secondbreak:'" + $('#txtbreakafter2')[0].value + "',breakschedule1:'" + $('#txtbreakmin1')[0].value + "',breakschedule2:'" + $('#txtbreakmin2')[0].value + "',lecture:'" + $('#txtlecture')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    if (msg != null) {
                        if (msg.d != null && msg.d != "") {
                            jAlert('Records Save Successfully', 'Information Message', function (r) {
                            });
                        }
                        else {
                            jAlert('Records Already exists ', 'Information Message', function (r) {
                            });
                        }
                    }

                },
                error: function () {

                }

            });

            //                    if (radio.value == "2") {
            //                        $('#table1').hide();
            //                        $('#table2').show();
            //                        $('#table3').hide();
            //                        $('#dbatch').val("0");
            //                        $('#dclass').val("0");
            //                        $('#ddivision').val("0");
            //                        $('#dprofessor').val("0");
            //                        $.ajax({
            //                            type: "POST",
            //                            url: "NewTimeTableEntry.aspx/getdetails",
            //                            contentType: "application/json;charset=utf-8",
            //                            data: "{}",
            //                            dataType: "json",
            //                            success: function (msg) {
            //                                if (msg.d.length > 0 || msg.d[0] != "") {
            //                                    $('#dbatch').empty().append('<option selected value="0">YYY</option>');
            //                                    for (var i = 0; i < msg.d.length; i++) {
            //                                        $('#dbatch').append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
            //                                    }
            //                                }
            //                            },
            //                            error: function () {
            //                            }
            //                        });
            //                    }

            //                }
            ////            }
        }


        function OnRadioClick(radio) {
            debugger;
            if (radio.value == "1") {
                $('#ddlbatch').val("0");
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                $('#txtschooldays')[0].value = "";
                $('#txtstarttime')[0].value = "";
                $('#txtendtime')[0].value = "";
                $('#txtbreakafter1')[0].value = "";
                $('#txtbreakafter2')[0].value = "";
                $('#txtbreakmin1')[0].value = "";
                $('#txtbreakmin2')[0].value = "";
                $('#txtlecture')[0].value = "";
                $('#txtBreak1Minutes')[0].value = "";
                $('#txtBreak2Miniutes')[0].value = "";
                $('#txtLectureMinutes')[0].value = "";
                $('#table1').show();
                $('#table2').hide();
                $('#table3').hide();
                generateTimetable();
            }
            if (radio.value == "2") {
                $('#table1').hide();
                $('#table2').show();
                $('#table3').hide();
                $('#dbatch').val("0");
                $('#dclass').val("0");
                $('#ddivision').val("0");
                $('#dprofessor').val("0");
                pacadmi();
                $.ajax({
                    type: "POST",
                    url: "NewTimeTableEntry.aspx/getdetails",
                    contentType: "application/json;charset=utf-8",
                    data: "{}",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#dbatch').empty().append('<option selected value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $('#dbatch').append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    },
                    error: function () {
                    }
                });
            }
            if (radio.value == "3") {
                $('#table1').hide();
                $('#table2').hide();
                $('#table3').show();
                $('#Bbatch').val("0");
                $('#Bclass').val("0");
                $('#Bdivision').val("0");
                $('#Bacadmic').val("0");
                acadmi();
                $.ajax({
                    type: "POST",
                    url: "NewTimeTableEntry.aspx/getdetails",
                    contentType: "application/json;charset=utf-8",
                    data: "{}",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#Bbatch').empty().append('<option selected value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $('#Bbatch').append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    },
                    error: function () {
                    }
                });
            }
        }

        function getcls() {
            debugger;
            $.ajax({
                type: "POST",
                url: "NewTimeTableEntry.aspx/getstandart",
                contentType: "application/json;charset=utf-8",
                data: "{Batch:'" + $('#dbatch option:selected').val() + "'}",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#dclass').empty().append('<option selected value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $('#dclass').append("<option>" + (msg.d[i].Classname).toUpperCase() + "</option>");
                        }
                    }
                },
                error: function () {

                }
            });
        }

        function getdiv() {
            debugger;
            $.ajax({
                type: "POST",
                url: "NewTimeTableEntry.aspx/getdivision",
                contentType: "application/json;charset=utf-8",
                data: "{Batch:'" + $('#dbatch option:selected').val() + "',Class:'" + $('#dclass option:selected').val() + "'}",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddivision').empty().append('<option selected value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $('#ddivision').append("<option>" + (msg.d[i].Division).toUpperCase() + "</option>");
                        }
                    }
                },
                error: function () {

                }
            });
        }

        function getprof() {
            debugger;
            $.ajax({
                type: "POST",
                url: "NewTimeTableEntry.aspx/getprofessor",
                contentType: "application/json;charset=utf-8",
                data: "{Batch:'" + $('#dbatch option:selected').val() + "',Class:'" + $('#dclass option:selected').val() + "',Division:'" + $('#ddivision option:selected').val() + "'}",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#dprofessor').empty().append('<option selected value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $('#dprofessor').append("<option>" + (msg.d[i].Name).toUpperCase() + "</option>");
                        }
                    }
                },
                error: function () {

                }
            });
        }

        function btreset_onclick() {
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#txtschooldays')[0].value = "";
            $('#txtstarttime')[0].value = "";
            $('#txtendtime')[0].value = "";
            $('#txtbreakafter1')[0].value = "";
            $('#txtbreakafter2')[0].value = "";
            $('#txtbreakmin1')[0].value = "";
            $('#txtbreakmin2')[0].value = "";
            $('#txtlecture')[0].value = "";
            $('#txtBreak1Minutes')[0].value = "";
            $('#txtBreak2Miniutes')[0].value = "";
            $('#txtLectureMinutes')[0].value = "";
        }


        function reset() {
            debugger;
            $('#dbatch').val("0");
            $('#dclass').val("0");
            $('#ddivision').val("0");
            $('#dprofessor').val("0");
        }
        function breset() {
            debugger;
            $('#Bbatch').val("0");
            $('#Bclass').val("0");
            $('#Bdivision').val("0");
            $('#Bacadmic').val("0");
        }

        function Bgetcls() {
            debugger;
            $.ajax({
                type: "POST",
                url: "NewTimeTableEntry.aspx/getstandart",
                contentType: "application/json;charset=utf-8",
                data: "{Batch:'" + $('#Bbatch option:selected').val() + "'}",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#Bclass').empty().append('<option selected value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $('#Bclass').append("<option>" + (msg.d[i].Classname).toUpperCase() + "</option>");
                        }
                    }
                },
                error: function () {

                }
            });
        }

        function Bgetdiv() {
            debugger;
            $.ajax({
                type: "POST",
                url: "NewTimeTableEntry.aspx/getdivision",
                contentType: "application/json;charset=utf-8",
                data: "{Batch:'" + $('#Bbatch option:selected').val() + "',Class:'" + $('#Bclass option:selected').val() + "'}",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#Bdivision').empty().append('<option selected value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $('#Bdivision').append("<option>" + (msg.d[i].Division).toUpperCase() + "</option>");
                        }
                    }
                },
                error: function () {

                }
            });
        }

        function acadmi() {
            $.ajax({
                type: "POST",
                url: "NewTimeTableEntry.aspx/getacadmicyears",
                contentType: "application/json;charset=utf-8",
                data: "{}",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#Bacadmic').empty().append('<option selected value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $('#Bacadmic').append("<option>" + (msg.d[i].Name) + "</option>");
                        }
                    }
                },
                error: function () {

                }
            });
        }

        function pacadmi() {
            $.ajax({
                type: "POST",
                url: "NewTimeTableEntry.aspx/getacadmicyears",
                contentType: "application/json;charset=utf-8",
                data: "{}",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#acadmic').empty().append('<option selected value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $('#acadmic').append("<option>" + (msg.d[i].Name) + "</option>");
                        }
                    }
                },
                error: function () {

                }
            });
        }
        
    </script>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        ENTRY >> SCHOOL TIME TABLE </span>
    <div class="header" style="background-color: #060613; color: White;" align="center">
        <label for="rbtnew">
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                onclick="OnRadioClick(this)" />
            Time Table Entry
        </label>
        &emsp;
        <label for="rbtprofessor">
            <input type="radio" value="2" id="rbtprofessor" class="inputRadio" name="radiobutton"
                onclick="OnRadioClick(this)" />
            Professor Wise TimeTable
        </label>
        &emsp;
        <label for="rbtbatch">
            <input type="radio" value="3" id="rbtbatch" class="inputRadio" name="radiobutton"
                onclick="OnRadioClick(this)" />
            Section Wise TimeTable
        </label>
    </div>
    <br />
    <div class="container">
        <table class="table table-bordered data-table text-capitalize col-sm" id="table1">
            <%--<tr>
                <td class="text-right">
                    <label for="fromdate">
                        From-Date
                    </label>
                    &nbsp;&nbsp;
                </td>
                <td>
                    <input type="text" id="fromdate" class="form-control inputText input-sm" />
                </td>
                <td class="text-right">
                    <label for="todate">
                        To-Date
                    </label>
                    &nbsp;&nbsp;
                </td>
                <td>
                    <input type="text" id="todate" class="form-control inputText input-sm" />
                </td>
            </tr>--%>
            <tr>
                <td class="text-right">
                    <label for="ddlbatch">
                        Section</label>
                    &nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlbatch" class="text-uppercase form-control input-sm ddlbox">
                        <option>select</option>
                    </select>
                </td>
                <td class="text-right">
                    <label for="ddlclass">
                        standard&nbsp;&nbsp;</label>
                </td>
                <td>
                    <select id="ddlclass" class="text-upppercase form-control input-sm ddlbox">
                        <option>select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="text-right">
                    <label for="ddldivision">
                        division&nbsp;&nbsp;</label>
                </td>
                <td>
                    <select id="ddldivision" class="text-uppercase form-cotrol input-sm ddlbox">
                        <option>select</option>
                    </select>
                </td>
                <td class="text-right">
                    <label for="txtschooldays">
                        weekly working days</label>
                </td>
                <td>
                    <input type="number" class=" text-right form-control input-sm inputText" id="txtschooldays" />
                </td>
            </tr>
            <tr>
                <td class="text-right">
                    <label for="txtstarttime">
                        start time&nbsp;&nbsp;</label>
                </td>
                <td>
                    <input type="text" id="txtstarttime" placeholder="__:__" class=" text-right form-control input-sm inputText" />
                </td>
                <td class="text-right">
                    <label for="txtendtime">
                        end time&nbsp;&nbsp;</label>
                </td>
                <td>
                    <input type="text" id="txtendtime" placeholder="__:__" class=" text-right form-control input-sm inputText" />
                </td>
            </tr>
            <tr>
                <td class="text-right">
                    <label for="txtbreakafter1">
                        First Break&nbsp;&nbsp;</label>
                </td>
                <td>
                    <input type="text" id="txtbreakafter1" placeholder="__:__" class=" text-right form-control input-sm inputText" />
                </td>
                <td class="text-right">
                    <label for="txtbreakafter2">
                        Second Break&nbsp;&nbsp;</label>
                </td>
                <td>
                    <input type="text" id="txtbreakafter2" placeholder="__:__" class=" text-right form-control input-sm inputText" />
                </td>
            </tr>
            <tr>
                <td class="text-right">
                    <label for="txtbreakmin1">
                        first break duration (minutes)&nbsp;&nbsp;
                    </label>
                </td>
                <td>
                    <input type="text" id="txtbreakmin1" placeholder="__:__" class="text-right form-control input-sm inputText"
                        style="display: none;" />
                    <input type="number" id="txtBreak1Minutes" class="form-control input-sm" style="width: 65px;"
                        onblur="convertbreak1minutes(this)" />
                </td>
                <td class="text-right">
                    <label for="txtbreakmin2">
                        Second Break Duration (Minutes)&nbsp;&nbsp;</label>
                </td>
                <td>
                    <input type="text" id="txtbreakmin2" placeholder="__:__" class="text-right form-control input-sm inputText"
                        style="display: none;" />
                    <input type="number" id="txtBreak2Miniutes" class="form-control input-sm" style="width: 65px;"
                        onblur="convertbreak2minutes(this)" />
                </td>
            </tr>
            <tr>
                <td class="text-right">
                    <label for="lecture">
                        Lecture schedule (Minutes)</label>
                </td>
                <td>
                    <input type="text" id="txtlecture" placeholder="__:__" class="text-right form-control input-small inputText"
                        style="display: none;" />
                    <input type="number" id="txtLectureMinutes" class="form-control input-sm" style="width: 65px;"
                        onblur="convertlectureminutes(this)" />
                </td>
            </tr>
            <tr>
                <td class=" text-center" colspan="4">
                    <button type="button" class="text-uppercase btn btn-primary btn-md" id="btgenerate"
                        onclick="generateTimetable(this);">
                        submit</button>
                    <button type="button" class="text-uppercase btn btn-danger btn-md" id="btreset"
                        onclick="btreset_onclick()">
                        clear</button>
                    <button type="button" style="background-color:lightgrey"class="text-uppercase btn btn-primary btn-md" id="btexit" onclick="window.location='../Home/HomeDashboard'" />
                    exit</button>
                </td>
            </tr>
        </table>
        <table class="table table-condensed table-bordered data-table text-capitalize" id="table2"
            align="center" style="display: none; width: 60%">
            <tr>
                <td class="text-right">
                    <label for="dbatch">
                        Section</label>
                    &nbsp;&nbsp;
                </td>
                <td>
                    <select id="dbatch" class="text-uppercase form-cotrol input-sm ddlbox" onchange="getcls(this)">
                        <option>select</option>
                    </select>
                </td>
                <td class="text-right">
                    <label for="dclass">
                        standard&nbsp;&nbsp;</label>
                </td>
                <td>
                    <select id="dclass" class="text-uppercase form-cotrol input-sm ddlbox" onchange="getdiv(this)">
                        <option>select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="text-right">
                    <label for="ddivision">
                        division&nbsp;&nbsp;</label>
                </td>
                <td>
                    <select id="ddivision" class="text-uppercase form-cotrol input-sm ddlbox" onchange="getprof(this)">
                        <option>select</option>
                    </select>
                </td>
                <td class="text-right">
                    <label for="dprofessor">
                        Professor Name</label>
                </td>
                <td>
                    <select id="dprofessor" class="text-uppercase form-cotrol input-sm ddlbox">
                        <option>select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="text-right">
                    <label for="acadmic">
                        Acadmic Year
                    </label>
                </td>
                <td>
                    <select id="acadmic" class="text-uppercase form-cotrol input-sm ddlbox">
                        <option>select</option>
                    </select>
                </td>
                <td colspan="2">
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <button type="button" class="text-uppercase btn btn-primary btn-md" id="Button1"
                        onclick="pcreatefile();">
                        generate</button>
                    <button type="button" class="text-uppercase btn btn-primary btn-md" id="Button2"
                        onclick="reset();">
                        clear</button>
                    <button type="button" class="text-uppercase btn btn-primary btn-md" id="Button3"
                        onclick="window.location='../Home/HomeDashboard'">
                        exit</button>
                </td>
            </tr>
        </table>
        <table class="table table-condensed table-bordered data-table" id="table3" align="center"
            style="display: none">
            <tr>
                <td class="text-right">
                    <label for="Bbatch">
                        Section</label>
                    &nbsp;&nbsp;
                </td>
                <td>
                    <select id="Bbatch" class="text-uppercase form-cotrol input-sm ddlbox" onchange="Bgetcls(this)">
                        <option>select</option>
                    </select>
                </td>
                <td class="text-right">
                    <label for="Bclass">
                        Standard&nbsp;&nbsp;</label>
                </td>
                <td>
                    <select id="Bclass" class="text-uppercase form-cotrol input-sm ddlbox" onchange="Bgetdiv(this)">
                        <option>select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="text-right">
                    <label for="Bdivision">
                        Division&nbsp;&nbsp;</label>
                </td>
                <td>
                    <select id="Bdivision" class="text-uppercase form-cotrol input-sm ddlbox">
                        <option>select</option>
                    </select>
                </td>
                <td class="text-right">
                    <label for="Bacadmic">
                        Acadmic Year
                    </label>
                </td>
                <td>
                    <select id="Bacadmic" class="text-uppercase form-cotrol input-sm ddlbox">
                        <option>select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <button type="button" class="text-uppercase btn btn-primary btn-md" id="Button4"
                        onclick="createfile();">
                        generate</button>
                    <button type="button" class="text-uppercase btn btn-primary btn-md" id="Button5"
                        onclick="breset();">
                        clear</button>
                    <button type="button" class="text-uppercase btn btn-primary btn-md" id="Button6"
                        onclick="window.location='../Home/HomeDashboard'">
                        exit</button>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
