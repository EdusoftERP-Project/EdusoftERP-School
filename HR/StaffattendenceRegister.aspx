<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffattendenceRegister.aspx.cs" Inherits="HR_StaffattendenceRegister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#wait').hide();
            $('#st').hide();
            $('#st').prop('disabled', 'disabled');
            $('#btnview').show();
            getpostdetials();
            $("#txtstartdate").datepicker({ dateFormat: 'dd/mm/yy' });
            $("#txtenddate").datepicker({ dateFormat: 'dd/mm/yy' });
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('input:radio[name="radiobuttonType"]').change(function () {
                fngetdata();
            });
            $("#txtstartdate").blur(function () {
                return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
            });


            $('#drppost').bind('change', function () {
                getstaffname(this);
            });

            $("#txtenddate").blur(function () {
                if ($("#txtenddate")[0].value != "") {
                    if ($("#txtstartdate")[0].value == "") {
                        jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                            $("#txtstartdate").focus();
                        });
                    }
                    else {
                        return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
                    }
                }
            });
            var offset = 220;
            var duration = 500;
            jQuery(window).scroll(function () {
                if (jQuery(this).scrollTop() > offset) {
                    jQuery('.back-to-top').fadeIn(duration);
                } else {
                    jQuery('.back-to-top').fadeOut(duration);
                }
            });
            jQuery('.back-to-top').click(function (event) {
                event.preventDefault();
                jQuery('html, body').animate({ scrollTop: 0 }, duration);
                return false;
            });
            var offset1 = 220
            var duration1 = 500;

            var scrollBottom = $("#test").position();
            jQuery(window).scroll(function () {
                if (jQuery(this).scrollTop() > offset1) {
                    jQuery('.goto-to-bottom').fadeIn(duration1);
                } else {
                    jQuery('.goto-to-bottom').fadeOut(duration1);
                }
            });

            jQuery('.goto-to-bottom').click(function (event) {
                event.preventDefault();
                var scrollBottom = $("#test").position();
                jQuery('html, body').animate({ scrollTop: scrollBottom.top }, duration1);
                return false;
            });
            $('#txtstartdate').focus();
        });




        function getstaffname(name) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{group:'" + $('#drppost option:selected').text() + "'}",
                url: "StaffattendenceRegister.aspx/getstaffname",
                contentType: "application/json;charset=utf-8",
                datatype: "json",
                success: function (msg) {
                    debugger;
                    //                    $("#drsatff").empty().append('<option selected value="0">YYY</option>');
                    $("#drsatff").empty().append('<option selected value="0">Present</option>');
                    $.each(msg.d, function (index, obj) {
                        $("#drsatff").append("<option value='" + obj._Stdand + "'>" + obj._Stdand + "</option>")
                    });
                },
                error: function (msg) {
                }
            });
        }


        var TP = 0, TW = 0;
        function setArrayList(jQtable, item) {
            var item;
            $.ajax({
                type: "POST",
                data: "{Type:'" + $('#drppost option:selected').text() + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                url: "StaffattendenceRegister.aspx/GetDate",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d.length > 0) {
                            debugger;
                            $('#autocompleteTable').show();
                            $('#autocompleteTable').html('');
                            $('#autocompleteTable').append("<tr><td class='Label'>SR NO</td><td class='Label' align='center'>Name</td></tr>");
                            for (var z = 0; z < msg.d.length; z++) {
                                count = msg.d.length;
                                $('#datecount')[0].value = count;
                                $('#autocompleteTable tr:first ').append("<td class='Label' style='width:2%;'>(" + msg.d[z].DayStatus + ")" + msg.d[z].Day + "</td>");
                            }
                            $('#autocompleteTable tr:first ').append("<td class='Label' style='width:2%;'>TP/TW</td>");
                            $('#autocompleteTable tr:first ').append("<td class='Label' style='width:2%;'>Attendance(%)</td>");
                            addTableRow(jQtable, item, msg.d);
                            $('#btnview').attr('disabled', null);
                            $('#btndownload').attr('disabled', null);
                        }
                    }
                },
                error: function (msg) {
                }
            });
        }
//        function addTableRow(jQtable, msg, item) {
//            debugger;
//            deleteRow('autocompleteTable', 0);
//            var table = document.getElementById(jQtable.replace('#', ''));
//            array = fnGetstudent();
//            jQtable = $(jQtable);
//            for (var z = 0; z < array.length; z++) {
//                debugger;
//                var count = table.rows.length;
//                jQtable.each(function () {
//                    debugger;
//                    var $table = $(this);
//                    var n = $('tr:last td', this).length + 1;
//                    var tds;
//                    if (((count) % 2) === 0)
//                        tds = "<tr class='odd'>";
//                    else
//                        tds = "<tr class='even'>";
//                    for (var i = 0; i < n; i++) {
//                        debugger;
//                        if (i == 0) {
//                            tds += "<td style='width:5%; display:none;'align='center'>";
//                            // tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
//                            tds += "</td>";
//                            tds += "<td style='width:1%;'align='left' >";
//                            tds += count;
//                            tds += "</td>";
//                        }
//                        else if (i == 1) {
//                            tds += "<td style='width:5%;' >";
//                            tds += array[z].DueDate;
//                            tds += "</td>";
//                         }
//                        else if (i == 2) {
//                            tds += "<td style='width:5%;' >";
//                            tds += array[z].Name;
//                            tds += "</td>";
//                        }
//                        else {
//                            var isDone = false;
//                            for (var t = (i - 3); t < item.length; t++) {
//                                debugger;
//                                for (var y = 0; y < msg.d.length; y++) {
//                                    debugger;
//                                    if (item[t].Date == msg.d[y].Date && array[z].StudentCode == msg.d[y].StudentCode) {
//                                        if (i == (t + 3)) {
//                                            tds += "<td style='width:5%;' >";
//                                            tds += msg.d[y].Present;
//                                            if (msg.d[y].Present == "p" || msg.d[y].Present == "P") {
//                                                TP = TP + 1;
//                                                TW = TW + 1;
//                                            }
//                                            else if (msg.d[y].Present == "H") {
//                                                //  TP = TP + 1;
//                                                TW = TW + 1;
//                                            }
//                                            else if (msg.d[y].Present == "U") {
//                                                TW = TW + 1;
//                                            }
//                                            tds += "</td>";
//                                            isDone = true;
//                                            break;
//                                        }
//                                    }
//                                }
//                                if (i == (t + 3)) {
//                                    if (isDone == false) {
//                                        tds += "<td style='width:5%;' >";
//                                        tds += "-";
//                                        tds += "</td>";
//                                    }
//                                    break;
//                                }
//                            }
//                        }
//                    }
//                    tds += "<td style='width:1%;'align='left' >";
//                    tds += TP + "/" + TW;
//                    tds += "</td>";
//                    tds += "<td style='width:1%;'align='left' >";
//                    var total = (TP / TW) * 100;
//                    tds += Math.round(total);
//                    tds += "</td>";
//                    TW = 0, TP = 0;
//                    tds += '</tr>';
//                    if ($('tbody', this).length > 0) {
//                        $('tbody', this).append(tds);
//                    }

//                    else {
//                        $(this).append(tds);
//                    }

//                });

//            }

        //        }


        function fnGetstudent() {
            debugger;
            var item;
            $.ajax({
                type: "POST",
                data: "{Type:'" + $('#drppost option:selected').text() + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                url: "StaffattendenceRegister.aspx/GetStaff",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                async: false,
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d.length > 0) {
                            item = msg.d;
                        }
                    }
                },
                error: function (msg) {
                }
            });
            return item;
        }
        function getpostdetials() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "StaffattendenceRegister.aspx/Postdetailsdrop",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //                    $("#drppost").empty().append('<option selected value="0">YYY</option>');
                    $("#drppost").empty().append('<option selected value="0">Present</option>');
                    $.each(msg.d, function (index, obj) {
                        $("#drppost").append("<option value='" + obj.ID + "'>" + obj.Destination + "</option>")
                    });
                },
                error: function (msg) {

                }
            });
        }
        function deleteRow(tableID) {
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
        function ClearForm() {
            deleteRow('autocompleteTable');
            ($('#txtbatchno')[0].value == "");
            //            $('#txtstudent')[0].value = "YYY";
            $('#txtstudent')[0].value = "Present";
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            $('#btnsubmit').attr('disabled', null);
            $('#txtbatchno')[0].value = "";
        }
        $('#drppost option:selected').text()
        function ShowmodaldialogueBox() {
            $.ajax({
                type: "POST",
                url: "StaffattendenceRegister.aspx/ViewFile",
                data: "{Type:'" + $('#drppost option:selected').text() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    if ($('input[name=radiobuttonType]:checked').val() == "1")
                        window.open('../reports/ReportViewer.aspx?FileName=TeacherAttendanceRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name=radiobuttonType]:checked').val() == "2")
                        window.open('../reports/ReportViewer.aspx?FileName=ClerkAttendanceRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name=radiobuttonType]:checked').val() == "3")
                        window.open('../reports/ReportViewer.aspx?FileName=OtherAttendanceRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

                },
                error: function (e) {
                    alert(e);
                    $('#btndownload').attr('disabled', 'disabled');
                }
            });
        }
        function fngetdata() {
            debugger;
            deleteRow('autocompleteTable');
            if ($('#txtstartdate')[0].value == "") {
                jAlert('Please enter date', 'Information Message', function (r) {
                    $('#txtstartdate').focus();
                });
                return;
            }
            if ($('#txtenddate')[0].value == "") {
                jAlert('Please enter date', 'Information Message', function (r) {
                    $('#txtenddate').focus();
                });
                return;
            }
            deleteRow('autocompleteTable');
            $('#wait').show();
            $.ajax({
                type: "POST",
                data: "{Type:'" + $('#drppost option:selected').text() + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtstartdate')[0].value + "',Staff_Name:'" + $('#drsatff')[0].value + "'}",
                url: "StaffattendenceRegister.aspx/GetStudentDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d.length > 0) {
                            deleteRow('autocompleteTable');
                            $('#wait').hide();
                            $('#autocompleteTable').show();
                            addTableRow('#autocompleteTable', msg);
                           // setArrayList('#autocompleteTable', msg);
                            //		                $('#btnsubmit').attr('disabled', true);
                            $('#btndownload').attr('disabled', null);
                        }
                        else {

                            $('#btndownload').attr('disabled', 'disabled');
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#txtstartdate').focus();
                                $('#wait').hide();
                            });
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }



        function addTableRow(jQtable, msg, item) {
            debugger;
            $('#btnaddmobile').css('display', 'inline');
            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (z == 0) {
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";
                    }
                    else {
                        if (msg.d[z].Name != msg.d[z - 1].Name) {
                            debugger;
                            if (((count) % 2) === 0)
                                tds = "<tr class='odd'>";
                            else
                                tds = "<tr class='even'>";
                        }
                    }
                    for (var i = 0; i < 6; i++) {
                        if (z == 0) {
                            if (i == 0) {
                                tds += "<td style='width:2%;text-align: center;' align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                            }
                            else if (i == 1) {
                                tds += "<td style='width:3%;text-align: center;' align='left' >";
                                tds += msg.d[z].DueDate;
                                tds += "</td>";
                            }
                            else if (i == 2) {
                                tds += "<td style='width:15%;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                            }
                            else if (i == 3) {
                                if (msg.d[z].Present == "WORKING DAY/P") {
                                    tds += "<td style='width:5%;text-align: center;color:#0aab59'align='left' >";
                                    tds += "PRESENT";
                                    tds += "</td>";
                                }
                                if (msg.d[z].Present == "WORKING DAY/A") {
                                    tds += "<td style='width:5%;text-align: center;color:RED;'align='left' >";
                                    tds += "ABSENT";
                                    tds += "</td>";
                                }
                                else if (msg.d[z].Present == "HOLIDAY/H") {
                                    tds += "<td style='width:5%;text-align: center;color:#ff0000f0;'align='left' >";
                                    tds += "HOLIDAY";
                                    tds += "</td>";
                                }
                                else if (msg.d[z].Present == "HOLIDAY/P") {
                                    tds += "<td style='width:5%;text-align: center;color:#0aab59;'align='left' >";
                                    tds += "PRESENT";
                                    tds += "</td>";
                                }
                                else if (msg.d[z].Present == "UN-INSTRUCTIONAL DAY/U") {
                                    tds += "<td style='width:5%;text-align: center;color:#ff8000;'align='left' >";
                                    tds += "UN-INSTRUCTIONAL DAY";
                                    tds += "</td>";
                                }
                                else if (msg.d[z].Present == "UN-INSTRUCTIONAL DAY/P") {
                                    tds += "<td style='width:5%;text-align: center;color:#0aab59;'align='left' >";
                                    tds += "PRESENT";
                                    tds += "</td>";
                                }
                                else if (msg.d[z].Present == "SUNDAY/S") {
                                    tds += "<td style='width:5%;text-align: center;color:ORANRGE;'align='left' >";
                                    tds += "SUNDAY";
                                    tds += "</td>";
                                }
                                else if (msg.d[z].Present == "SUNDAY/P") {
                                    tds += "<td style='width:5%;text-align: center;color:#0aab59;'align='left' >";
                                    tds += "PRESENT";
                                    tds += "</td>";
                                }
                                else if (msg.d[z].Present == "ABSENT" || msg.d[z].Present == "Absent") {
                                    tds += "<td style='width:5%;text-align: center;color:RED;'align='left' >";
                                    tds += "ABSENT";
                                    tds += "</td>";
                                }
                                //else {
                                //    tds += "<td style='width:5%;text-align: center;color:red;'align='left' >";
                                //    tds += "ABSENT";
                                //    tds += "</td>";
                                //}
                            }
                            else if (i == 4) {
                                tds += "<td style='width:5%;text-align: center;' align='left' >";
                                tds += msg.d[z].Time;
                                tds += "</td>";
                            }
                            else if (i == 5) {
                                tds += "<td style='width:5%;text-align: center;' align='left' >";
                                tds += msg.d[z].isInOutPaid;
                                tds += "</td>";
                                tds += '</tr>';
                            }
                            
                        }

                        else {
                            debugger;
                            if (msg.d[z].Name != msg.d[z - 1].Name) {
                                if (i == 0) {
                                    tds += "<td style='width:5%;text-align: center;' align='left' >";
                                    tds += msg.d[z].RollNumber;
                                    tds += "</td>";
                                }                              
                                else if (i == 1) {
                                    tds += "<td style='width:7%;text-align: center;' align='left' >";
                                    tds += msg.d[z].DueDate;
                                    tds += "</td>";
                                }
                                else if (i == 2) {
                                    tds += "<td style='width:10%;' align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                }
                                else if (i == 3) {
                                    if (msg.d[z].Present == "WORKING DAY/P") {
                                        tds += "<td style='width:5%;text-align: center;color:#0aab59;'align='left' >";
                                        tds += "PRESENT";
                                        tds += "</td>";
                                    }
                                    if (msg.d[z].Present == "WORKING DAY/A") {
                                        tds += "<td style='width:5%;text-align: center;color:RED;'align='left' >";
                                        tds += "ABSENT";
                                        tds += "</td>";
                                    }
                                    else if (msg.d[z].Present == "HOLIDAY/H") {
                                        tds += "<td style='width:5%;text-align: center;color:#ff0000f0;'align='left' >";
                                        tds += "HOLIDAY";
                                        tds += "</td>";
                                    }
                                    else if (msg.d[z].Present == "HOLIDAY/P") {
                                        tds += "<td style='width:5%;text-align: center;color:#0aab59;'align='left' >";
                                        tds += "PRESENT";
                                        tds += "</td>";
                                    }
                                    else if (msg.d[z].Present == "UN-INSTRUCTIONAL DAY/U") {
                                        tds += "<td style='width:5%;text-align: center;color:#ff8000;'align='left' >";
                                        tds += "UN-INSTRUCTIONAL DAY";
                                        tds += "</td>";
                                    }
                                    else if (msg.d[z].Present == "UN-INSTRUCTIONAL DAY/P") {
                                        tds += "<td style='width:5%;text-align: center;color:#0aab59;'align='left' >";
                                        tds += "PRESENT";
                                        tds += "</td>";
                                    }
                                    else if (msg.d[z].Present == "SUNDAY/S") {
                                        tds += "<td style='width:5%;text-align: center;color:ORANRGE;'align='left' >";
                                        tds += "SUNDAY";
                                        tds += "</td>";
                                    }
                                    else if (msg.d[z].Present == "SUNDAY/P") {
                                        tds += "<td style='width:5%;text-align: center;color:#0aab59;'align='left' >";
                                        tds += "PRESENT";
                                        tds += "</td>";
                                    }
                                    else if (msg.d[z].Present == "ABSENT" || msg.d[z].Present == "Absent") {
                                        tds += "<td style='width:5%;text-align: center;color:RED;'align='left' >";
                                        tds += "ABSENT";
                                        tds += "</td>";
                                    }
                                    //else {
                                    //    tds += "<td style='width:5%;text-align: center;color:red;'align='left' >";
                                    //    tds += "ABSENT";
                                    //    tds += "</td>";
                                    //}
                                }
                                else if (i == 4) {
                                    tds += "<td style='width:5%;text-align: center;' align='left' >";
                                    tds += msg.d[z].Time;
                                    tds += "</td>";
                                }
                                else if (i == 5) {
                                    tds += "<td style='width:5%;text-align: center;' align='left' >";
                                    tds += msg.d[z].isInOutPaid;
                                    tds += "</td>";
                                    tds += '</tr>';
                                }
                            }
                            //else {
                            //    debugger;
                            //    var moti = count - 1;
                            //    $("#time_" + moti + "")[0].innerText = msg.d[z].Time;

                            //}

                        }
                    }

                    //total
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
            }
        }        



        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        $(FieldName).focus();
                    });
                }
            }
        }

        function Getdownload() {
            if ($('input[name=radiobuttonType]:checked').val() == "1")
                window.location = '../Reports/Downloadfile.aspx?Heading=Teacher Attendance Register';
            else if ($('input[name=radiobuttonType]:checked').val() == "2")
                window.location = '../Reports/Downloadfile.aspx?Heading=Clerk Attendance Register';
            else if ($('input[name=radiobuttonType]:checked').val() == "3")
                window.location = '../Reports/Downloadfile.aspx?Heading=Other Attendance Register';
        }
        function fnclear() {
            $('#autocompleteTable').html('');
            $('#autocompleteTable').append("<tr><td style='width: 5%;'><input id='chkselectall' type='checkbox' /></td><td class='Label'>SR NO</td><td class='Label' align='center'>Name</td></tr>");
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            $('#radio1').prop('checked', true);
            $('#btnsubmit').attr('disabled', null);
        }
        function ShowmodaldialogueBox() {
            $.ajax({
                type: "POST",
                url: "StaffattendenceRegister.aspx/ViewPrint",
                dataType: "json",
                contentType:"application/json; charset=utf-8",
                success: function (msg) {
                    window.location = 'StaffAttendanceReport.aspx?Heading=Staff Attendance Report &Name=Staff AttendanceReport';
                },
                error: function (msg) {
                    jAlert('Error Describtion:' + msg.d, 'Error Message', function (r) {

                    });
                }
            });
        }
        function showdownload() {

            $('#wait').show();
            debugger;
            window.location = 'StaffattendenceRegister.aspx?Heading=Staff Attendance Report &Name=Staff Attendance Report';
            $('#btndownload').attr('disabled', 'disabled');
            $('#wait').hide();
        }
        function ShowmodaldialogueBox() {
            $.ajax({
                type: "POST",
                url: "StaffattendenceRegister.aspx/ViewStaffattendencePrint",
                dataType: "json",
                contentType: "application/json; charset=utf-8",
                success: function (msg) {
                    jAlert('File Created.', 'Information Message', function (r) {
                        window.open('../reports/ReportViewer.aspx?FileName=Staffattendence.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    });
                },
                error: function (msg) {
                    jAlert('Error Describtion:' + msg.d, 'Error Message', function (r) {

                    });
                }
            });
        }
    </script>
    <input type="hidden" id="datecount" enableviewstate="true" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
     HR >> Staff Attendance Report </span>--%>
    <div class="RightColumn">
        <div class="header" style=" color: FloralWhite;">
        </div>
      <table class="data-table" width="100%" id="table1">
            
            <tbody><tr>
                <td class="Label" align="right" style="width: 4%">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 4%;" align="left">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText hasDatepicker" style="width: 133px" />
                </td>
                <td class="Label" align="right" style="width: 13%; display:none;">
                    End Date&nbsp;&nbsp;
                </td>
                <td style="width: 77%;display:none;" align="left" colspan="3">
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText hasDatepicker" style="width: 133px" />
                </td>
            </tr>
            <tr style="">
                <td class="Label" align="right" style="width: 34%;height: 30px;display:none;">
                    For Group&nbsp;
                </td>
                <td class="Label" align="right" style="width: 13%;height: 30px;display:none;">
                   <%-- <select class="inputText ddlbox" id="drppost" style="width: 133px;"><option selected="" value="0">YYY</option><option value="1">ADMIN</option><option value="2">PRINCIPAL</option><option value="3">TEACHER</option><option value="4">OTHERS</option></select>--%>
                    <select class="inputText ddlbox" id="drppost" style="width: 133px;"><option selected="" value="0">Present</option><option value="1">ADMIN</option><option value="2">PRINCIPAL</option><option value="3">TEACHER</option><option value="4">OTHERS</option></select>
                </td>

                <td class="Label" align="right" style="width: 10%;height: 30px;display:none;">
                    For Staff&nbsp;
                </td>
                <td class="Label" align="left" style="width: 33%;height: 30px;display:none;">
                    <select class="inputText ddlbox" id="drsatff" style="width: 133px;">
                    <%--<option selected="" value="0">YYY</option>--%>
                    <option selected="" value="0">Present</option>
                    </select>
                </td>
            </tr>
            <tr id="st" style="display: none;">
                <td colspan="6" style="height: 1px; font-size: 14px" align="center" class="Label">
                    Staff
                    <input type="radio" class="Label" checked="checked" name="radiobuttonType" id="radio1" value="1" />&nbsp; Clerk
                    <input type="radio" class="Label" id="radio2" name="radiobuttonType" value="2" />&nbsp;
                    Other
                    <input type="radio" class="Label" id="radio3" name="radiobuttonType" value="3" />
                </td>
            </tr>
            <tr>
                <td colspan="6" align="center">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fngetdata()" />
                     <%--<input class="button" id="btndownload" value="Excel" type="button" onclick="window.location='Downloadfile1.aspx?Heading=Attendance Register&Name=Attendance Register'"
                        disabled="disabled" />--%>
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="showdownload();"
                        disabled="disabled" />                  
                    <input class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </tbody></table>
        <div id="name" style="width: 100%; height: 100%; overflow: scroll;">
            <table class="data-table" id="autocompleteTable" style="font-weight: bold;">
                <tr>
                    <td class="Label" style="font-weight: bold;text-align: center;color:Blue;font-family:Book Antiqua;font-weight:bold;">
                        SR NO
                    </td>
                     <td class="Label" align="left" style="font-weight: bold;text-align: center;color:Blue;font-family:Book Antiqua;font-weight:bold;">
                        Staff ID
                    </td>
                    <td class="Label" align="center" style="font-weight: bold;text-align: center;color:Blue;font-family:Book Antiqua;font-weight:bold;">
                       Staff Name
                    </td>
                     <td class="Label" align="left" style="font-weight: bold;text-align: center;color:Blue;font-family:Book Antiqua;font-weight:bold;">
                        Status
                    </td>
                    <td class="Label" align="left" style="font-weight: bold;text-align: center;color:Blue;font-family:Book Antiqua;font-weight:bold;">
                        In Time
                    </td>
                     <td class="Label" align="left" style="font-weight: bold;text-align: center;color:Blue;font-family:Book Antiqua;font-weight:bold;">
                        Out Time
                    </td>
                </tr>
            </table>
        </div>
        <div id="test">
        </div>
         <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>
    </div>
</asp:Content>
