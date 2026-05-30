<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="AttendanceRegister.aspx.cs" Inherits="Reports_AttendanceRegister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
    </style>
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            $('#wait').hide();
            fngetbatchcode("1");
            $('#chkselectall').bind('change', function (e) {
                var a;
                var cnt = $('input[class="checkbox1"]:checked').length;
                if ($("#chkselectall").is(':checked')) {
                    $('input[class="checkbox1"]').attr("checked", "checked");

                }
                else {
                    $('input[class="checkbox1"]').attr("checked", false);
                }
            });
            $('#btnview').hide();

            $('#ddldivision').bind('change', function () {
                debugger;
                if ($(this).val() != "0") {
                    fngetteacher($('#ddldivision option:selected').text(), $('#ddlclass option:selected').text());
                }
            });


            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            //            $("#txtstartdate").datepicker({ dateFormat: 'dd/mm/yy' });
            //            $("#txtenddate").datepicker({ dateFormat: 'dd/mm/yy' });
            $('#txtstudent').bind('keyup', function (e) {
                debugger;
                if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                    if ($('#txtstudent')[0].value.length >= 1) {
                        fngetStudentCode($('#txtstudent')[0].value);
                    }
                }
            });

            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                    getlastupdateddate($('#ddlbatch option:selected').text());
                }
            });
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            //            $('#txtbatchno')[0].value = "YYY";
            //$('#txtcorsecode')[0].value = "YYY";
            //$('#txtprofessorname')[0].value = "YYY";

            $("#txtstartdate").blur(function () {
                return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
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
            //            $("#txtstartdate").focus();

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


            $('#txtstudent').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtstudent')[0].value != "" && $('#txtstudent')[0].value.toLowerCase() != "yyy") {
                        fngetStudentCodeOnEnter($('#txtstudent'));
                    }
                }
            });
            $('#ddlbatch').focus();
        });

        function fngetteacher(division, standard) {
            debugger;
             $.ajax
            ({
                type: "POST",
                url: "../Reports/AttendanceRegister.aspx/Getteacher",
                data: "{division:'" + division + "',standard:'" + standard + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
               success: function (msg) {
                    debugger;
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        AssignvalueTextBoxes(msg.d[0]);
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
        }



        function AssignvalueTextBoxes(item) {
            debugger;
            $('#txtteacher')[0].value = item.strClass;
          
        }
        function fngetBatchCodeOnKeyPress(control) {
            if (control != "") {
                $.ajax
                ({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                    data: "{BatchCode:'" + control + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $('#txtbatchno').autocomplete
                        ({
                            source: msg.d,
                            selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $('#txtbatchno')[0].value = LTrim(RTrim(loc_array[0]));
                                fngetStandard($('#txtbatchno')[0].value);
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


        function fngetStudentCode(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClass",
                data: "{surname:'" + $(control)[0].value + "',Class:'13,14,15'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[2])) + ' ' + LTrim(RTrim(loc_array[3])) + ' ' + LTrim(RTrim(loc_array[1]));
//                            $('#txtbatchno')[0].value = LTrim(RTrim(loc_array[4]));
                            $('#hiddenbatchid')[0].value = LTrim(RTrim(loc_array[5]));
//                            $('#tdbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[6]));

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

        var TP = 0, TW = 0;

        function fnGetstudent() {
            var item;
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',studentCode:'" + $('#txtstudent')[0].value + "',Class:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                url: "AttendanceRegister.aspx/GetStudents",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                async: false,
                success: function (msg) {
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


        function fngetStudentCodeOnEnter(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetstudentCodeByClassOnEnter",
                data: "{surname:'" + $(control)[0].value + "',Class:'13,14,15'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null)
                        if (msg.d != "" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $(control)[0].value = msg.d[0].StudentCode;
                                $('#txtname')[0].innerHTML = msg.d[0].Name + ' ' + msg.d[0].FatherName + ' ' + msg.d[0].SurName;
//                                $('#txtbatchno')[0].value = msg.d[0].BatchCode;
                                $('#hiddenbatchid')[0].value = msg.d[0].BatchID;
                                //                            $('#txtbatchfor')[0].innerHTML = msg.d[0].BatchFor;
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



        function fnGetExistingDetails() {
            if ($('#txtprofessorname')[0].value == "") {
                jAlert('Please enter value', 'Information Message', function (r) {
                    $('#txtprofessorname').focus();
                });
                return;
            }
            $.ajax
            ({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetExistingProfessorDetails",
                data: "{Professor_Name:'" + $('#txtprofessorname')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#txtprofessorname').autocomplete
                        ({
                            source: msg.d,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $('#txtprofessorname')[0].value = LTrim(RTrim(loc_array[1]));
                                $('#hiddenProfessorId')[0].value = LTrim(RTrim(loc_array[0]));
                                return false;
                            }
                        });
                    }
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtprofessorname').focus(); });
                }
            });
        }
        //}

        function getlastupdateddate(control) {

            $.ajax({
                type: "POST",
                url: "AttendanceRegister.aspx/GetPreviousDate",
                //                data: "{batch_id:'" + $('#ddlbatch option:selected').text() + "',semester:" + $('#semester option:selected').val() + ",Class:'" + $('#ddlclass option:selected').text() + "'}",
                data: "{batch_id:'" + $('#ddlbatch option:selected').text() + "',semester:" + $('#semester option:selected').val() + ",Class:'" + $('#ddlclass option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtpreDate')[0].innerHTML = msg.d[0].Date;


                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        //                        control.focus();
                    });
                    return;
                }
            });


        }


        function setArrayList(jQtable, item) {
            var item;
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',studentCode:'" + $('#txtstudent')[0].value + "',Class:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                url: "AttendanceRegister.aspx/GetDate",
                contentType: "application/json;charset=utf-8",
                dataType: "json",

                success: function (msg) {
                    if (msg != "null" && msg != null) {

                        if (msg.d.length > 0) {
                            $('#autocompleteTable').show();
                            $('#autocompleteTable').html('');
                            $('#autocompleteTable').append(" <tr style='color:Blue; font-weight:bold;'><td style='width: 5%;'><input id='chkselectall' type='checkbox' /></td><td class='Label'>Sr No</td><td class='Label'>Roll Number</td><td class='Label' align='center'>Student Name</td></tr>");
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



        function addTableRow(jQtable, msg, item) {
            $('#btnaddmobile').css('display', 'inline');
            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            array = fnGetstudent();
            jQtable = $(jQtable);
            //for(var t=0;t<item.length;t++){
            for (var z = 0; z < array.length; z++) {
                var count = table.rows.length;
                //if(msg.d[z].Date==item[t].Date){
                jQtable.each(function () {
                    var $table = $(this);
                    // Number of td's in the last table row   

                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        if (i == 0) {
                            tds += "<td style='width:5%;'align='center'>";
                            tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                            tds += "</td>";
                            tds += "<td style='width:1%;'align='left' >";
                            tds += count;
                            tds += "</td>";
                        }
                        else if (i == 1) {
                            tds += "<td style='width:1%;'align='left' >";
                            tds += array[z].RollNumber;
                            tds += "</td>";
                        }
                        else if (i == 2) {
                            tds += "<td style='width:5%;' >";
                            tds += array[z].Name;
                            tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                            tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                            tds += "</td>";
                        }
                        else {
                            //loop on data column
                            var isDone = false;
                            for (var t = (i - 3); t < item.length; t++) {
                                for (var y = 0; y < msg.d.length; y++) {
                                    if (item[t].Date == msg.d[y].Date && array[z].StudentCode == msg.d[y].StudentCode) {
                                        if (i == (t + 3)) {
                                            tds += "<td style='width:5%;' >";
                                            tds += msg.d[y].Present;
                                            if (msg.d[y].Present == "p" || msg.d[y].Present == "P") {
                                                TP = TP + 1;
                                                TW = TW + 1;
                                            }
                                            else if (msg.d[y].Present != "H" && msg.d[y].Present != "U") {
                                                TW = TW + 1;
                                            }
                                            tds += "</td>";
                                            isDone = true;
                                            break;
                                        }
                                    }
                                }
                                if (i == (t + 3)) {
                                    if (isDone == false) {
                                        tds += "<td style='width:5%;' >";
                                        tds += "-";
                                        tds += "</td>";
                                    }
                                    break;
                                }
                            }
                        }

                    }



                    tds += "<td style='width:1%;'align='left' >";
                    tds += TP + "/" + TW;
                    tds += "</td>";

                    tds += "<td style='width:1%;'align='left' >";
                    var total = (TP / TW) * 100;
                    //                               tds += total.toPrecision(2);
                    tds += Math.round(total);
                    tds += "</td>";

                    //                                tds="</td>"
                    TW = 0, TP = 0;
                    tds += '</tr>';
                    //total
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
                //}
            }
            //}     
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
            } catch (e) {
                alert(e);
            }
        }

        function press(control) {

            var splitValue = control.id.split('_');
            if (control.value != "") {
                fninsertmarks(splitValue[1], splitValue[2], control.value, control);
                //$('#' + control.id).focusNextInputField();
                //return false;
            }

        }
        function fnkeydown(control) {
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if (key != 13) {
                    if ((key == 65 || key == 80 || key == 72 || key == 8)) {
                        //                      
                        //                  press(this); 

                        return true;
                    }
                    else {
                        return false;
                    }
                }
                if (key == 13) {
                    var splitValue = control.id.split('_');
                    //alert(splitValue[0]+','+splitValue[1]+','+splitValue[2]+','+splitValue[3]);
                    if (control.value != "") {
                        fninsertmarks(splitValue[1], splitValue[2], control.value, control);
                        //$('#' + control.id).focusNextInputField();
                        //return false;
                    }
                }
            });
        }

        function onBlurDate(fld) {

//            $('#txtbatchno')[0].value = "";
            $('#txtpreDate')[0].innerHTML = "";

            fld.className = 'normalfld';
            if ($('#txtdate')[0].value != "" && $('#txtdate')[0].value != "dd/mm/yyyy") {
                var arr = $('#txtdate')[0].value.split('/');
                if (arr.length > 0) {
                    var day = fnGetWeekDay(arr[1] + "/" + arr[0] + "/" + arr[2])
                    //                    if (day.toLowerCase() == "sunday") {
                    //                        alert('This day is sunday, please change the date.');
                    //                        fld.className = 'focusfld';
                    //                        $('#txtdate').focus();
                    //                    }

                }
            }
        }

        function keypress(control) {
            // if (event.keyCode == 13) {
            $(control).bind('keyup', function (e) {
                var key = e.which;
                if (key == 13) {
                    var splitValue = control.id.split('_');
                    // alert(aa[0]+','+aa[1]+','+aa[2]+','+aa[3]);
                    if (control.value != "") {
                        fninsertmarks(splitValue[1], splitValue[2], splitValue[3], control.value, control);
                        //$('#' + control.id).focusNextInputField();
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

        function ShowmodaldialogueBoxMod() {
            $('#wait').show();
       
            window.location = "../Reports/attendncecrystal.aspx";
            $('#wait').hide();
        }

        function ClearForm() {
            $('#chkselectall').prop('checked', false);
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            deleteRow('autocompleteTable');
            $('#ddlbatch').val("0");
            $('#txtstudent')[0].value = "YYY";
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            //            $('#autocompleteTable').hide();
            $('#btnsubmit').attr('disabled', null);

            //            for (var z = 3; z <= $('#datecount')[0].value.length + 3; z++) {

            //                $('#autocompleteTable').find('td:eq(z),tr:eq(z)').remove();
            //            }

        }

        function ShowmodaldialogueBox() {
            //window.showModalDialog('../reports/ReportViewer.aspx?FileName=attendenceRegister.xls', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
            $.ajax({
                type: "POST",
                url: "AttendanceRegister.aspx/ViewFile",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.showModalDialog('../reports/ReportViewer.aspx?FileName=AttendanceRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (e) {
                    alert(e);
                    $('#btndownload').attr('disabled', 'disabled');
                    //$('#btnview').attr('disabled', 'disabled');
                }
            });
        }

        function fngetdata() {
            $('#wait').show();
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
            if ($('#ddlbatch option:selected').text().toLowerCase() == "select" || $('#ddlbatch option:selected').val() =="0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }


            //            if ($("#txtstartDate")[0].innerHTML == "") {
            //                $("#txtstartDate")[0].innerHTML = 0;
            //            }
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{studentCode:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',Class:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                url: "AttendanceRegister.aspx/GetStudentDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg != "null" && msg != null) {
                        if (msg.d.length > 0) {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').show();
                            setArrayList('#autocompleteTable', msg);
                            $('#btnsubmit').attr('disabled', true);
                            $('#btndownload').attr('disabled', null);
                            // $('#btnview').attr('disabled', null);
                            $('#wait').hide();
                        } else {

                            $('#btndownload').attr('disabled', 'disabled');
                            // $('#btnview').attr('disabled', 'disabled');
                            $('#wait').hide();
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#txtstartdate').focus();
                                
                            });
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    // $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }

        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        // $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
        function fnclear() {
            $('#chkselectall').prop('checked', false);
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            $('#autocompleteTable').html('');
            $('#autocompleteTable').append(" <tr><td style='width: 5%;'><input id='chkselectall' type='checkbox' /></td><td class='Label'>SR NO</td><td class='Label'>Roll Number</td><td class='Label' align='center'>Student Name</td></tr>");
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            $('#radio1').prop('checked', true);
            $('#btnsubmit').attr('disabled', null);
            deleteRow('autocompleteTable');
            $('#ddlbatch').val("0");
            $('#semester').val("0");
            $('#txtstudent')[0].value = "YYY";
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
        }

        function fnGetPage() {
            myfunction($("#myfancy"));
        }
        function fnGetMailPage() {
            myfunction($("#myfancymail"));
        }
        function myfunction(me) {
            // $(me)[0].click();
            $(me).fancybox({
                'autoScale': false,
                'width': '1000',
                'transitionIn': 'elastic',
                'transitionOut': 'elastic',
                'speedIn': 500,
                'speedOut': 300,
                'autoDimensions': true,
                'centerOnScroll': true // remove the trailing comma!!
            }).click();
        }

        function addmobile(tableID, isCheck) {
            try {
                debugger;
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                var phn = "";
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            var array = chkbox.id.split("_");
                            var phnid = "#hiddenphn_" + array[1];
                            var phoneno = $(phnid)[0].value;
                            if (phn == "")
                                phn = phoneno;
                            else {
                                if (phoneno != "0")
                                    phn = phn + "," + phoneno;
                            }
                            //  phn=phn+"|"+
                            //  table.addmobile(i);
                            // rowCount--;
                            // i--;
                        }
                    }
                    //else {
                    //    table.addmobile(i);
                    //rowCount--;
                    //  i--;
                    // }
                }
                if (phn == "" || phn == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "AttendanceRegister.aspx/addTOSessionMobile",
                        data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100")
                                jAlert('PLEASE SELECT VALID Phone', 'ERROR MESSAGE', function (r) {
                                });
                            else
                                fnGetPage();

                            //window.open("../SMS/Send_SMS.aspx");
                        },
                        error: function () {
                            debugger;
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                    //replace text
                    // CheckCellValue(tableID);
                }

            } catch (e) {
                alert(e);
            }
        }
        function addemail(tableID, isCheck) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;
                var email = "";
                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            var array = chkbox.id.split("_");
                            var eid = "#hiddeemail_" + array[1];
                            var eno = $(eid)[0].value;
                            if (eno.length > 5) {
                                if (email == "")
                                    email = eno;
                                else {

                                    email = email + "," + eno;
                                }
                            }
                            //  phn=phn+"|"+
                            //  table.addmobile(i);
                            // rowCount--;
                            // i--;
                        }
                    }
                    //else {
                    //    table.addmobile(i);
                    //rowCount--;
                    //  i--;
                    // }
                }
                email = LTrim(RTrim(email));
                if (email == "" || email == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "AttendanceRegister.aspx/addTOSession",
                        data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100") {
                                jAlert('PLEASE SELECT VALID EMAIL', 'ERROR MESSAGE', function (r) {
                                });
                            }
                            else
                                fnGetMailPage();
                            //window.open("../EMAIL/Send_MAIL.aspx");

                        },
                        error: function () {
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                    //replace text
                    // CheckCellValue(tableID);
                }

            } catch (e) {
                alert(e);
            }
        }  
    </script>
    <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a><a id="myfancymail" style="display: none;" href="../Email/Single_MAIL.aspx">
        </a>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />
    <input type="hidden" id="hiddenProfessorId" enableviewstate="true" />
    <input type="hidden" id="datecount" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> Student Daily Attendance Report </span>
    <div class="RightColumn">
        <div class="header" style=" color: FloralWhite;padding-left:0px;">
        <center>
     <%--   <input type="radio" value="1" id="rbtnew"  class="inputRadio" onclick="window.open('AttendanceRegister.aspx','_self');"
            name="Chknewupdate" />&nbsp;&nbsp;Daily Attendence&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" checked="checked" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp; Monthly Attendence--%>
                 <%--  <input type="radio" value="1" id="rbtnew"  class="inputRadio" checked="checked"  onclick="window.open('AttendanceRegister.aspx','_self');"
            name="Chknewupdate" />&nbsp;&nbsp;Daily Attendence&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio"  name="Chknewupdate"  onclick="window.open('monthlyattendacerepot.aspx','_self');" disabled/>&nbsp;&nbsp; Monthly Attendence
                &nbsp;&nbsp;<input type="radio" value="3"
                id="Radio1" class="inputRadio"  name="Chknewupdate"  onclick="window.open('RFIDAttendenceRegister.aspx','_self');" disabled/>RFID Daily Attendence</center>--%>
        </div>
        <table class="data-table" width="100%" id="table1">
            <tr>
                <td class="col-sm-2" align="right" style="width: 30%;">
                    Start Date&nbsp;
                </td>
                <td style="width: 10%;" align="left">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 145px">
                </td>
                <td class="Label" align="right" style="">
                    End Date&nbsp;&nbsp;
                </td>
                <td style="" align="left" colspan="3">
                    <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 145px" class="form-control input-sm">
                </td>
            </tr>
            <tr style=" display:none;">
                <td class="col-sm-2" align="right" style="width: 30%;">
                    Semester&nbsp;
                </td>
                <td class="Label" align="left" style="">
                    <select id="semester" name="D1" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                        <option value="3">First Unit</option>
                        <option value="1">First Semester</option>
                        <option value="4">Second Unit</option>
                        <option value="2">Second Semester</option>
                    </select>
                </td>
                <td class="Label" align="right" style="">
                    &nbsp;
                </td>
                <td id="txtpreDate" align="left" style="" colspan="">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 30%;">
                    Section &nbsp;
                </td>
                <td class="Label" align="left" style="">
                    <%--<input id="txtbatchno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="width: 145px"/>--%>
                    <select id="ddlbatch" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="">
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 30%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="" >
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                 <td class="col-sm-2" align="right" style="width: 30%;">
                    Class Teacher&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="" >
                     <input id="txtteacher"  style="width: 200px" class="form-control input-sm">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 30%;">
                    Student Code&nbsp;
                </td>
                <td class="Label" align="left" style="" class="form-control input-sm">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" style="width: 145px"/>
                </td>
                <td class="Label" id="txtname" colspan="4">
                </td>
            </tr>
            <tr>
                <td colspan="6" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata()" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="window.location='Downloadfile.aspx?Heading=Attendance Register&Name=Attendance Register'"
                        disabled="disabled" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="fnclear();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="6">
                </td>
            </tr>
        </table>
        <div id="name" style="width: 100%; height: 100%; overflow: scroll;">
            <table class="data-table" id="autocompleteTable" style="width: 100%;">
                <tr style=" color:Blue; font-weight:bold;">
                    <td style="width: 5%;">
                        <input id="chkselectall" type="checkbox" />
                    </td>
                    <td class="Label" style="color:#2A11CB; font-weight:bold; ">
                        Sr. No
                    </td>
                    <td class="Label"  style="color:#2A11CB; font-weight:bold;">
                        Roll Number
                    </td>
                    <td class="Label" align="center"  style="color:#2A11CB; font-weight:bold;">
                        Student Name
                    </td>
                    <%-- <td class="Label" id="tdinternal"">
                    Present (Y/N)
                </td>--%>
                    <%--     <td class="Label" id="tdprsntdtails">
                    &nbsp;
                    TP/TW 
                </td>
                 <td class="Label" id="td1">
                   ATTENDANCE(%)
                </td>--%>
                </tr>
            </table>
        </div>
        <div id="test">
        </div>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>
                    &nbsp;&nbsp;
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
        </table>
    </div>
       <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>
