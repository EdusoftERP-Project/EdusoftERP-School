<%@ Page Title="" Language="C#" MasterPageFile="~/TeachersLogin/TeacherMaster.master" AutoEventWireup="true" CodeFile="StudentAttendance.aspx.cs" Inherits="TeachersLogin_StudentAttendance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
     <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../js/bootstrap-datepicker.js" type="text/javascript"></script>
    <script src="../js/jquery.datepick.min.js" type="text/javascript"></script>
    <script src="../js/dateInputmask.js" type="text/javascript"></script>
    <script src="../js/Javascript/dateInputmask.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5" media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <style type="text/css">
        .footer {
   position: fixed;
   left: 0;
   bottom: 0;
   width: 70%;
   color: white;
   text-align: center;
}
        .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
           
         a
        {
            color: FloralWhite;
        }
        a:hover
        {
  
            text-decoration: none;
        }
    </style>
    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            debugger;
            $('#wait').hide();
            $('#wait1').hide();
            $('#Div1').hide();
            $('#btnSave')[0].value = "Submit";
            $('#btnSave').attr('disabled', 'disabled');
            $('#txtdate')[0].value = fngetDate();
            // onBlurDate($('#txtdate')[0].value);
            // onBlurDate($('#txtday')[0].value);
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            //  $('#ddlmonth').prop('disabled', true);
            $('#btnsubmit').prop('disabled', null);
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            $("#txtdate").datepicker({ dateFormat: 'dd/mm/yy',
                onSelect: function (dateText) { debugger; onBlurDate(this); }


            });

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
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddldivision').bind('change', function () {
                debugger;
                if ($(this).val() != "0") {
                    fngetteacher($('#ddldivision option:selected').text(), $('#ddlclass option:selected').text());


                }
            });

            $('#semester').focusin(function () {
                debugger;
                if ($('#txtdate')[0].value != "" && $('#txtdate')[0].value != "dd/mm/yyyy") {
                    var arr = $('#txtdate')[0].value.split('/');
                    if (arr.length > 0) {
                        var day = fnGetWeekDay(arr[1] + "/" + arr[0] + "/" + arr[2])
                        var date = parseInt(arr[1]);
                        $('#ddlmonth')[0].value = date;
                        $('#txtday')[0].value = day;

                        if (date == 6 || date == 7 || date == 8) {
                            $('#s1').show(); $('#s2').hide(); $('#s3').hide(); $('#s4').hide();
                        } else if (date == 9 || date == 10 || date == 11) {
                            $('#s2').show(); $('#s1').hide(); $('#s3').hide(); $('#s4').hide();
                        } else if (date == 12 || date == 1 || date == 2) {
                            $('#s3').show(); $('#s1').hide(); $('#s2').hide(); $('#s4').hide();
                        } else if (date == 3 || date == 4 || date == 5) {
                            $('#s4').show(); $('#s1').hide(); $('#s3').hide(); $('#s2').hide();
                        }
                        // $("#txtboard").append("<option>" + item.Board + "</option>");
                    }
                }
                //                if ($("#ddlmonth")[0].value != "") {
                //                    if ($("#ddlmonth").val() > 5 && $("#ddlmonth").val() < 12) {
                //                        $('#s1').show(); $('#s2').show(); $('#s3').hide(); $('#s4').hide();
                //                    }
                //                    else {
                //                        $('#s3').show(); $('#s4').show(); $('#s1').hide(); $('#s2').hide();
                //                    }
                //                }
            });

            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value == "") {
                    jAlert('Please Enter date', 'Enter Date', function (r) {
                        $("#txtdate").focus();
                    });
                }
                else {
                    return validateDate($("#txtdate")[0].value, $("#txtdate"));
                }
            });
            $("#txtdate").blur(function () {
                $('#ddldays').focus();
            });
            $('#ddldays').blur(function () {
                $('#semester').focus();
            });
            //            $('#semester').blur(function () {
            //                if ($('#txtdate')[0].value != "" && $('#txtdate')[0].value != "dd/mm/yyyy") {
            //                    var arr = $('#txtdate')[0].value.split('/');
            //                    if (arr.length > 0) {
            //                        var day = fnGetWeekDay(arr[1] + "/" + arr[0] + "/" + arr[2])
            //                        var date = parseInt(arr[1]);
            //                        if ($('#semester option:selected').val() == "1" || $('#semester option:selected').val() == "3") {
            //                            if (date < 6 || date == 12) {
            //                                jAlert('Please enter month between Jun to Nov', 'Information Message', function (r) {
            //                                    $('#txtdate').focus();
            //                                });
            //                                return;
            //                            }
            //                        }
            //                        else {
            //                            if (date > 5 && date < 12) {
            //                                jAlert('Please enter month between Dec to May', 'Information Message', function (r) {
            //                                    $('#txtdate').focus();
            //                                });
            //                                return;
            //                            }
            //                        }
            //                    }
            //                }
            //            });
            $('#ddlclass').bind("change", function () {
                debugger;
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#ddldivision').bind("change", function () {
                if ($(this).val() != "0") {
                    getlastupdateddate($('#ddlbatch option:selected').text());
                }
            });
            $("#txtdate").focus();
            check();

        });

        function fngetteacher(division, standard) {
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "../TeachersLogin/StudentAttendance.aspx/Getteacher",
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


        function fngetdatecon(division, standard, date) {
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "StudentAttendance.aspx/getdatecondition",
                data: "{division:'" + division + "',standard:'" + standard + "',date:'" + date + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "0") {
                        jAlert('Not a Valid Date Selection', 'Information Message', function (r) {
                            $('#btnsubmit').attr('disabled', 'disabled');

                        });
                        return;

                    }

                },
                error: function (msg) {
                    jAlert("Error Occured", "Error Message", function (r) {
                    });
                }

            });
        }

        function fnchkforvaliddate(date) {
            debugger;
            $.ajax
            ({
                type: "POST",
                url: "StudentAttendance.aspx/chkvaliddate",
                data: "{date:'" + date + "',pdate:'" + $("#txtpreDate")[0].innerHTML + "',radio:'" + $('input[name=radiobutton]:checked').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "0") {
                        debugger;
                        // $('#txtchk')[0].value = "0";
                        jAlert('Not a Valid Date Selection', 'Information Message', function (r) {
                            $('#btnsubmit').attr('disabled', 'disabled');
                            //

                        });
                        return;

                    }
                    else if (msg.d == "-1") {
                        debugger;
                        // $('#txtchk')[0].value = "0";
                        jAlert('Already Entered Attendence For This Date', 'Information Message', function (r) {
                            $('#btnsubmit').attr('disabled', 'disabled');
                            //

                        });
                        return;

                    }

                    else {
                        fngetdatecon($('#ddldivision option:selected').text(), $('#ddlclass option:selected').text(), $('#txtdate')[0].value);
                    }

                },
                error: function (msg) {
                    jAlert("Error Occured", "Error Message", function (r) {
                    });
                }
            });
        }

        function AssignvalueTextBoxes(item) {
            debugger;
            $('#txtteacher')[0].value = item.strClass;

        }
        function fngetbatchcode(radio) {
            debugger;
            $.ajax({
                type: "POST",
                url: "StudentAttendance.aspx/GetBatchcodemaster",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (parseInt(radio) == "1") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            $("#ddlbatch").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "2") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatchcode').children('option').remove();
                            $("#ddlbatchcode").append('<option value="0">Select</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                            }
                        }
                    }
                    else if (parseInt(radio) == "3") {
                        if (msg.d.length > 0 || msg.d[0] != "") {
                            $('#ddlbatch').children('option').remove();
                            $("#ddlbatch").append('<option value="0">Select</option>');
                            $("#ddlbatch").append('<option value="1">YYY</option>');
                            for (var i = 0; i < msg.d.length; i++) {
                                $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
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
        function check() {
            debugger;
            $.ajax({
                type: "POST",
                url: "StudentAttendance.aspx/check",
                data: "",
                dataType: "json",
                contentType: "application/json;charset=utf-8",
                success: function (msg) {
                    debugger;
                    if (msg.d == "") {

                        jAlert('Please confirm before selecting <br>daily attendence type because it will block monthly type attendence.', 'Alert Message');

                    }
                    else if (msg.d == "10") {

                        // $('#rbtdaily').attr("checked", true);
                        //$('#rbtdaily').attr("checked", "checked");
                        // $('#rbtmonthly').attr("checked", false);
                        //                        if ($('input[name=menu]:checked').val() == 9) {
                        //                            window.location.href = "StudentAttendance.aspx";
                        //                        }

                    }
                    else if (msg.d == "9") {
                        //  $('#rbtdaily').attr('disabled', 'disabled');

                        // $('#rbtdaily').attr("checked", false);
                        // $('#rbtmonthly').attr("checked", "checked");
                        //                        if ($('input[name=menu]:checked').val() == 9) {
                        //                            window.location.href="studentattendancemontly.aspx";
                        //                        }
                    }


                },
                error: function (msg) { }

            });

        }

        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
        function calmonth() {

        }
        function getlastupdateddate(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "StudentAttendance.aspx/GetPreviousDate",
                data: "{Date:'" + $('#txtdate')[0].value + "',batch_id:'" + $('#ddlbatch option:selected').text() + "',subjectCode:'" + 0 + "',semester:" + $('#semester option:selected').val() + ",Class:'" + $('#ddlclass option:selected')[0].text + "',division:'" + $('#ddldivision option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#txtpreDate')[0].innerHTML = msg.d[0].Date;
                    var Dates = msg.d[0].Date;
                    if ($('#txtdate')[0].value == Dates) {
                        if ($('input[name=radiobutton]:checked').val() == "2") {
                            $('#btnsubmit').attr('disabled', null);
                        } else {
                            $('#btnsubmit').attr('disabled', 'disabled');
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        //                        control.focus();
                    });
                    return;
                }
            });
        }
        //get studetn batchwise
        function GetStudentDetail() {
            $('#Div1').show();
            $('#btnSave').attr('disabled', 'disabled');
            //  fngetdatecon($('#ddldivision option:selected').text(), $('#ddlclass option:selected').text(), $('#txtdate')[0].value);
            debugger;
            //            fnchkforvaliddate($('#txtdate')[0].value);
            //            if ( $('#txtchk')[0].value== "0") {
            //                debugger;
            //                jAlert('Not a Valid Date Selection', 'Information Message', function (r) {
            //                    $('#btnsubmit').attr('disabled', 'disabled');
            //                  

            //                });

            //            }
            //            else {
            debugger;
            if ($('#txtdate')[0].value == "") {
                jAlert('Please enter date', 'Information Message', function (r) {
                    $('#txtdate').focus();
                });
                return;
            }
            if ($('#txtday')[0].value == "" || $('#txtday')[0].value == null) {
                jAlert('Please enter day While Select a date', 'Information Message', function (r) {
                    $('#txtdate').focus();
                });
                return;
            }
            if ($('#ddlbatch option:selected').text() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#ddlbatch').focus();
                });
                return;
            }
            if ($('#ddlclass option:selected').text() == "0" || $('#ddlclass option:selected').text() == "Select") {
                jAlert('Please select class', 'Information Message', function (r) {
                    $('#ddlclass').focus();
                });
                return;
            }
            if ($('#ddldivision option:selected').text() == "0" || $('#ddldivision option:selected').text() == "Select") {
                jAlert('Please select division', 'Information Message', function (r) {
                    $('#ddldivision').focus();
                });
                return;
            }

            if ($("#txtpreDate")[0].innerHTML == "") {
                $("#txtpreDate")[0].innerHTML = 0;
            }
            $('#btnsubmit').attr('disabled', 'disabled');
            deleteRow('AttendenceTable');
            $.ajax({
                type: "POST",
                url: "StudentAttendance.aspx/GetStudentDetails",
                data: "{BatchID:'" + $('#ddlbatch option:selected').text() + "',date:'" + $("#txtdate")[0].value + "',Isupdate:" + $('input[name=radiobutton]:checked').val() + ",day_status:" + $('#ddldays option:selected').val() + ",lastupdtdDate:'" + $("#txtpreDate")[0].innerHTML + "',Class:'" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "',semester:" + $('#semester option:selected').val() + "}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != null) {

                        //                    $('#txtprevDate')[0].innerHTML = msg.d.Date;
                        if (msg.d.length > 0) {
                            if (msg.d[0].Present != "false") {
                                $('#Div1').hide();
                                addTableRow($('#AttendenceTable'), msg);
                                $('#Div1').hide();
                                $('#btnSave').attr('disabled', null);
                                //jAlert('Monthly Type StudentAttendance Block', 'Information Message');
                                $('#rbtmonthly').attr('disabled', 'disabled');
                             
                            }
                            else {
                                jAlert('Please Enter The Pending Attendence  From ' + msg.d[0].Date, 'Information Message', function (r) {
                                    $('#txtBatchCode').focus();
                                    $('#Div1').hide();
                                    $('#btnSave').attr('disabled', 'disabled');
                                });
                            }
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#txtBatchCode').focus();
                                $('#Div1').hide();
                                $('#btnSave').attr('disabled', 'disabled');
                            });
                        }
                    } else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#txtBatchCode').focus();
                            $('#Div1').hide();
                            $('#btnSave').attr('disabled', 'disabled');
                        });
                    }
                },
                error: function () {
                    alert('Error occured load.')
                    $('#Div1').hide();
                }
            });
            //            }





        }
        function addTableRow(jQtable, msg) {
            $('#Div1').hide();
            $('#btnaddmobile').css('display', 'inline');
            $('#btnaddemail').css('display', 'inline');
            var totalas = "";
            var totalbs = "";
            jQtable.each(function () {
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                for (var z = 0; z < msg.d.length; z++) {
                    //                     var count = $table.rows.length;
                    var tds;
                    if (((z + 1) % 2) === 0)
                        tds = "<tr class='odd' style='color: black;'>";
                    else
                        tds = "<tr class='even' style='color: black;'>";

                    for (var i = 0; i < n; i++) {
                        //                        for(var j = 1;j < msg.d.length;j++)
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + parseInt(z + 1) + " id='chk_" + parseInt(z + 1) + "' value='' /> ";
                                tds += "<input type='hidden' id='hiddenphn_" + parseInt(z + 1) + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                                tds += "<input type='hidden' id='hiddeemail_" + parseInt(z + 1) + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                tds += "<input type='hidden' id='hiddestudentcode_" + parseInt(z + 1) + "' value='" + msg.d[z].StudentCode + "' enableviewstate='true' />"
                                tds += "<input type='hidden' id='hidderollnumber_" + parseInt(z + 1) + "' value='" + msg.d[z].RollNumber + "' enableviewstate='true' />"
                                tds += "</td>";
                                tds += "<td style='width:10%;'align='center'name='studentcode'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='center' name='RollNumber'>";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:25%;'align='left' name='Name' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left'>";
                                if ($('input[name=radiobutton]:checked').val() == "1") {
                                    tds += "<input name='internal' id='txtattendence_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Present + "_" + parseInt(z + 1) + "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur1(this);' class='inputText' style='width:35px;'  maxlength='1' value='" + msg.d[z].Present + "'/></td>";

                                }
                                else {
                                    //                                        if ( msg.d[z].DayStatus!="1"){
                                    //                                          tds += "<input name='internal' id='txtattendence_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_"+msg.d[z].Present+"' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' style='width:35px;'  maxlength='1' value='" + msg.d[z].Present + " 'disabled='disabled'/></td>";
                                    //                                        }
                                    //                                        else{

                                    tds += "<input name='internal' id='txtattendence_" + msg.d[z].StudentCode + "_" + msg.d[z].RollNumber + "_" + msg.d[z].Present + "_" + parseInt(z + 1) + "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur1(this);' class='inputText' style='width:35px;'  maxlength='1' value='" + msg.d[z].Present + " '/></td>";
                                    //                                 }
                                    $('#ddldays')[0].value = msg.d[z].DayStatus;
                                }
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
                }

            });
            $('#AttendenceTable input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress1(textbox);
                // fnkeydown(textbox);
            });

        }

        function DoBlur1(control) {
            debugger;
            var splitValue = control.id.split('_');
            if (control.value != "") {
                debugger;
                //id='chk_" + parseInt(z + 1) + "'
                //    name=checkbox" + parseInt(z + 1) + " 
                // $('#tdCheckBox' + exam + 'Max')
                $('#chk_' + splitValue[4] + '').prop('checked', 'checked');
                fninsertmarks11(splitValue[1], splitValue[2], control.value, control);
                // $('#rbtnew').prop('checked', null);
            }

        }


        function keypress1(control) {
            debugger;
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if (key != 13) {
                    if
				    (
					    (key == 65) || (key == 80) || (key == 72) || (key == 85)) {
                        return true;
                    }
                    else if (key != 9) {
                        return false;
                    }
                }
                if (key == 9) {
                    focusNextInputField();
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
            } catch (e) {
                alert(e);
            }
        }
        function OnRadioClick(ratio) {
            $('#hiddenBatchID')[0].value = "";
            $('#ddlbatch').val("0");
            $('#btnSave').attr('disabled', null);
            $('#txtpreDate')[0].innerHTML = "";
            $('#ddldays')[0].value = "1";
            $('#ddldivision').val("0");
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            $('#btnsubmit').prop('disabled', null);
            // $('#semester')[0].value = "0";
            $('#table1 input:text,checkbox').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";

            });

            //            $('#txtbatchfor')[0].innerHTML = "";
            deleteRow('AttendenceTable');
            $('#btnsubmit').prop('disabled', null);
            $("#txtdate")[0].value = fngetDate();
            if (ratio.value == "2") {
                $('#rbtexisting').prop('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#ddldivision').val("0");

                $('#btnSave').prop('disabled', 'disabled');
                $('#btnSave')[0].value = "Update";
            }
            else {
                $('#btnSave')[0].value = "Submit";
                $('#rbtnew').prop('checked', 'checked');
                $('#ddldivision').val("0");
                $('#btnSave').prop('disabled', 'disabled');
                $('#rbtexisting').prop('checked', null);

            }
            $('#ddlbatch').focus();
        }

        function press(control) {

            var splitValue = control.id.split('_');
            if (control.value != "") {
                debugger;
                fninsertmarks(splitValue[1], splitValue[2], control.value, control);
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
                        debugger;
                        // fninsertmarks(splitValue[1], splitValue[2], control.value, control);
                        fninsertmarks11(splitValue[1], splitValue[2], control.value, control);
                        //$('#' + control.id).focusNextInputField();
                        //return false;
                    }
                }
            });
        }

        function fninsertmarks11(studentcode, RollNumber, Present, control) {
            debugger;
            if ($('#txtdate')[0].value == "") {
                jAlert('Please enter date', 'Information Message', function (r) {
                    $('#txtdate').focus();
                });
                return;
            }
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#txtbatchCode').focus();
                });
                return;
            }
            var ListDetails = [
                $('#ddlbatch option:selected').text(),
                studentcode,
                RollNumber,
                Present,
                $('#txtdate')[0].value,
                $('input[name=radiobutton]:checked').val(),
                $('#ddldays option:selected').val(),
                $('#ddlclass option:selected').text(),
                $('#ddldivision option:selected').text(),
                $('#semester option:selected').val(),
                $('#ddlmonth option:selected').text(),
                $('input[name=menu]:checked').val()
                ];
            //  $('#btnSave').attr('disabled', 'disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "StudentAttendance.aspx/InsertupdateAttendanceDetailssms",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    $('#' + control.id).focusNextInputField();
                                }
                                if (msg.d == "100") {
                                    //                                                   jAlert('Your Message has been sended to Absent student only.', 'Information Message', function (r) {
                                    //                                                    });
                                }
                                else {
                                    debugger;
                                    switch ($('input[name=radiobutton]:checked').val()) {

                                        case "1":

                                            break;
                                        case "2":

                                            //                                                jAlert('Your Admission Message has been sent.', 'Information Message', function (r) {
                                            //                                                });

                                            break;
                                        default:

                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Your Message has been sended to Absent student only.', 'Information Message', function (r) {
                                });
                            }
                        }
                        else {
                            jAlert('Your Message has been sended to Absent student only.', 'Information Message', function (r) {
                            });
                        }

                    }
                    else {
                        jAlert('Your Message has been sended to Absent student only.', 'Information Message', function (r) {
                        });
                    }

                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        //ClearForm();
                    });
                    return;
                }
            });
        }

        function keypress(control) {
            debugger;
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
        function fninsertmarks(studentcode, RollNumber, Present, control) {
            debugger;
            if ($('#txtdate')[0].value == "") {
                jAlert('Please enter date', 'Information Message', function (r) {
                    $('#txtdate').focus();
                });
                return;
            }
            if ($('#ddlbatch option:selected').val() == "0") {
                jAlert('Please select Section', 'Information Message', function (r) {
                    $('#txtbatchCode').focus();
                });
                return;
            }
            var ListDetails = [
                $('#ddlbatch option:selected').text(),
                studentcode,
                RollNumber,
                Present,
                $('#txtdate')[0].value,
                $('input[name=radiobutton]:checked').val(),
                $('#ddldays option:selected').val(),
                $('#ddlclass option:selected').text(),
                $('#ddldivision option:selected').text(),
                $('#semester option:selected').val(),
                $('#ddlmonth option:selected').text(),
                $('input[name=menu]:checked').val()
                ];
            $('#btnSave').attr('disabled', 'disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });

            //call ajax methode tom update
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "StudentAttendance.aspx/InsertupdateAttendanceDetails",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d == "-2") {
                                    $('#' + control.id).focusNextInputField();
                                }
                                if (msg.d == "-3") {
                                    jAlert('Course master for created for selected Section.', 'Information Message', function (r) {
                                        //  $('#btnsubmit').attr('disabled', null);
                                        $(control).focus();
                                        //$('#' + control.id).focusNextInputField();
                                    });
                                }
                                else {
                                    debugger;
                                    switch ($('input[name=radiobutton]:checked').val()) {

                                        case "1":
                                            // jAlert('Attendence details inserted.','Information Message', function (r) {
                                            //$('#txtcode')[0].value = msg.d;
                                            //   $('#' + control.id).focusNextInputField();
                                            //                                                jAlert('Your Admission Message has been sent.', 'Information Message', function (r) {
                                            //                                                });
                                            // fnsendMessageforStudentAboutFeePaid(msg.d);

                                            //  });
                                            break;
                                        case "2":
                                            // jAlert('Attendence details updated.', 'Information Message', function (r) {
                                            //   $('#' + control.id).focusNextInputField(); //$('#txtcode').focus();
                                            //                                                jAlert('Your Admission Message has been sent.', 'Information Message', function (r) {
                                            //                                                });
                                            // fnsendMessageforStudentAboutFeePaid(msg.d);
                                            //  });
                                            break;
                                        default:
                                            jAlert('Attendence  not updated.', 'Information Message', function (r) {
                                                // $('#' + control.id).focusNextInputField();//$('#txtcode').focus();
                                                // fnsendMessageforStudentAboutFeePaid(msg.d);
                                            });
                                            break;
                                    }
                                }
                            }
                            else {
                                jAlert('Error occured while inserting mark details', 'Error Message', function (r) {
                                    //$('#txtbatchcode').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting mark details', 'Error Message', function (r) {
                                // $('#txtbatchcode').focus();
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

                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        //ClearForm();
                    });
                    return;
                }
            });
        }
        function onBlurDate(fld) {
            debugger;
            if ($('#txtdate')[0].value != "" && $('#txtdate')[0].value != "dd/mm/yyyy") {
                var arr = $('#txtdate')[0].value.split('/');
                if (arr.length > 0) {
                    var day = fnGetWeekDay(arr[1] + "/" + arr[0] + "/" + arr[2])
                    var date = parseInt(arr[1]);
                    $('#ddlmonth')[0].value = date;
                    $('#txtday')[0].value = day;
                    $('#ddlmonth').prop('disabled', 'disabled');
                    $('#txtdate1')[0].value = $('#txtdate')[0].value;

                    fnchkforvaliddate($('#txtdate')[0].value);
                    //fngetdatecon($('#ddldivision option:selected').text(), $('#ddlclass option:selected').text(), $('#txtdate')[0].value);

                }
            }

        }

        function fnsavrecords() {
            debugger;
            $('#wait').show();
            $('#Div1').hide();
            $('#wait1').show();
            fnSaveRecords();
            // window.location.href = "Attendence.aspx";
        }
        function fnSaveRecords() {
            debugger;
            var counter = 0;

            $('#wait').show();
            $('#Div1').hide();
            $('#wait1').show();
            var table = document.getElementById('AttendenceTable');
            var count = table.rows.length

            var countc = table.rows.length - 1;
            var counter1 = countc;
            if ($('#ddlbatch option:selected').text() == "0") {
                jAlert('Please select Section.', ' Message', function (r) {
                });
                return;
            }
            var result;
            var rows = $('#AttendenceTable tr:gt(0)');
            rows.each(function (index) {

                var date = "", Present = "";
                $(this).children("td").each(function () {
                    if (this.childNodes.length > 0) {
                        if (this.childNodes[0].type == "text") {
                            if (this.childNodes[0].name == "internal") {
                                Present = this.childNodes[0].value;
                                var splitValue = this.childNodes[0].id.split('_');
                                if (Present == "") {
                                    jAlert('Please enter attendance details properly:', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                                studentcode = splitValue[1];
                                RollNumber = splitValue[2];
                            }
                        }
                    }
                });

                var add = 0;
                var ListDetails = [
                $('#ddlbatch option:selected').text(),
                studentcode,
                RollNumber,
                Present, //3
                $('#txtdate')[0].value,
                $('input[name=radiobutton]:checked').val(),
                $('#ddldays option:selected').val(), //6
                $('#ddlclass option:selected').text(),
                $('#semester option:selected').val(),
                $('#ddldivision option:selected').text(), //9
                $('#ddlmonth option:selected').text(),
                $('input[name=menu]:checked').val()
                ];
                $('#btnSave').prop('disabled', 'disabled');
                $('#btnsubmit').prop('disabled', 'disabled');
                var jsonText = JSON.stringify({ ilist: ListDetails });
                $.ajax({
                    type: "POST",
                    data: jsonText,
                    url: "StudentAttendance.aspx/InsertupdateAttendanceDetails",

                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    //                    async: false,
                    success: function (msg) {
                        debugger;
                        result = msg.d; add++; counter++;
                        if (result == 0) {
                            fngetCount();
                            jAlert('Records already exists', 'Information Message', function (r) {
                                $('#wait').hide();
                                $('#Div1').hide();
                                $('#wait1').hide();
                            });
                            return;
                        }
                        else if (result == 100) {


                            if (count == count) {
                                fngetCount();
                                if (counter == counter1) {
                                    jAlert('Attendance details inserted', 'Information Message', function (r) {
                                        $('#wait').hide();
                                        $('#wait1').hide();
                                    });
                                    //return;
                                }
                            }
                        }
                        else if (result == 50) {
                            jAlert('Error occured while inserting', 'Information Message', function (r) {
                            });
                            return;
                        }
                        else if (result == 150) {
                            if (count == count) {
                                fngetCount();
                                if (counter == counter1) {
                                    jAlert('Attendance details updated', 'Information Message', function (r) {
                                        $('#wait').hide();
                                        $('#wait1').hide();
                                    });
                                    //return;
                                }
                            }
                        }
                    },
                    error: function (msg) {
                        jAlert('Error Description:', 'Error Message', function (r) {
                            $('#wait').hide();
                            $('#wait1').hide();
                        });
                        return;
                    }
                });

            });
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
            debugger;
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
                            var studentcode = "#hiddestudentcode_" + array[1];
                            var phoneno = $(phnid)[0].value;
                            if (phn == "")
                                phn = phoneno;
                            else {
                                if (phoneno != "0")
                                    phn = phn + "," + phoneno;
                            }
                        }
                    }
                }
                if (phn == "" || phn == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "StudentAttendance.aspx/addTOSessionMobile",
                        data: "{data:'" + phn + "',studentcode:'" + studentcode + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100")
                                jAlert('PLEASE SELECT VALID Phone', 'ERROR MESSAGE', function (r) {
                                });
                            else
                                fnGetPage();
                        },
                        error: function () {
                            debugger;
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                }

            } catch (e) {
                alert(e);
            }
        }

        function fnsendMessageforStudentAboutFeePaid() {
            debugger;
            $.ajax({
                type: "POST",
                url: "StudentAttendance.aspx/newaddTOSessionMobile",
                data: "{AdmissionFormNo:'" + $('#txtformnumber')[0].value + "'}",
                // data: "{MobileNumber:'" + $('#txtContactNo')[0].value + "',PaidAmount: '" + $('#txtamounttopay')[0].value + "' }",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "101") {
                        jAlert('PLEASE SELECT VALID PHONE..!', 'Error  Message', function (r) {
                        });
                    }
                    if (msg.d == "100") {
                        jAlert('Your Admission Message has been sent.', 'Information Message', function (r) {
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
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
                        }
                    }
                }
                email = LTrim(RTrim(email));
                if (email == "" || email == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "StudentAttendance.aspx/addTOSession",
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
                        },
                        error: function () {
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                }

            } catch (e) {
                alert(e);
            }
        }


        function fngetCount() {
            debugger;
            var ListDetails = [
                $('#ddlbatch option:selected').text(),
                $('#txtdate')[0].value,
                $('input[name=radiobutton]:checked').val(),
                $('#ddldays option:selected').val(),
                $('#ddlclass option:selected').text(),
                $('#ddldivision option:selected').text(),
                $('#semester option:selected').val(),
                $('#ddlmonth option:selected').text(),
                $('input[name=menu]:checked').val()
                ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            debugger;
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "StudentAttendance.aspx/Gettotalstudents",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "[]") {
                        $("#total").html(JSON.parse(msg.d)[0].Total);
                        $("#present").html(JSON.parse(msg.d)[0].Present);
                        $("#absent").html(JSON.parse(msg.d)[0].Absent);
                    }
                },
                error: function (r) {
                }
            });
        }
            


    </script>
   <input type="hidden" id="hiddendate" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />
        <input type="hidden" id="totalAA" enableviewstate="true" />
            <input type="hidden" id="totalPP" enableviewstate="true" />
    <input type="hidden" id="hiddenProfessorId" enableviewstate="true" />
    <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../Entry/SMSforAttendance.aspx"></a>
        <a  id="myfancymail"
            style="display: none;" href="../Email/Single_MAIL.aspx">
        </a>

    <%--<div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">--%>
     <form name="aspnetForm" method="post" action="StudentAttendance.aspx" id="aspnetForm" style="width: 100%;position: absolute;top: 177%;">
      <div class="header" style="background-color:#D6E5F;color:FloralWhite;">

                
                        <input type="radio" value="9" id="rbtdaily" checked="checked" class="inputRadio" name="menu" 
                        onclick="window.open('StudentAttendance.aspx','_self');" />&nbsp;&nbsp;Daily Attendence
             &nbsp;&nbsp;
             
          
          
                        <input type="radio" value="10" id="rbtmonthly"  class="inputRadio" name="menu" 
                        onclick="window.open('studentattendancemontly.aspx','_self');" disabled="disabled" />&nbsp;&nbsp;Monthly Attendence
                &nbsp;&nbsp;
              
          
                </div>
    <div class="header" style="background-color: #060613; color: FloralWhite;">
        <td align="center" class="pageheader" colspan="5" valign="middle" style="width: 268435424px">
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                name="radiobutton" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2"
                    id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATION
        </td>
    </div>

        <table cellpadding="1" cellspacing="1" width="90%" id="table1" class="table table-striped table-condensed data-table">
          
            <tr>
                <td class="col-sm-2" align="right" style="width: 31%; height: 30px;color: black;">
                    Semester
                </td>
                <td style="width: 150px;">
                    <select class="form-control input-sm" id="semester" style="width: 145px;">
                        <option id="s1" value="3">First Unit Test</option>
                        <option id="s2" value="1">First Semester</option>
                        <option id="s3" value="4">Second Unit Test</option>
                        <option id="s4" value="2">Second Semester</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="color: black;">
                    Month&nbsp;
                </td>
                <td>
                    <select class="form-control input-sm" id="ddlmonth" style="width: 130px;">
                        <option id="dt6" value="6">June</option>
                        <option id="dt7" value="7">July</option>
                        <option id="dt8" value="8">August</option>
                        <option id="dt9" value="9">September</option>
                        <option id="dt10" value="10">October</option>
                        <option id="dt11" value="11">November</option>
                        <option id="dt12" value="12">December</option>
                        <option id="dt1" value="1">January</option>
                        <option id="dt2" value="2">February</option>
                        <option id="dt3" value="3">March</option>
                        <option id="dt4" value="4">April</option>
                        <option id="dt5" value="5">May</option>
                    </select>
                </td>
                <td style="color: black;">I Semester= Sep + Nov</td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 31%;color: black;">
                    Section
                </td>
                <td style="width: 150px;">
                    <select id="ddlbatch" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="color: black;">
                    Standard
                </td>
                <td>
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td style="color: black;">II Unit= Dec + Feb</td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="height: 28px; width: 31%;color: black;">
                    Division
                </td>
                <td style="width: 150px;">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
                 <td class="col-sm-2" align="right" style="width: 30%;color: black;">
                    Class Teacher&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="" >
                     <input id="txtteacher"  style="width: 200px" class="form-control input-sm"/>
                </td>

                 <td class="Label" align="left" style="display:none;" >
                     <input id="txtdate1"  style="width: 200px" class="form-control input-sm"/>
                </td>

               <td style="color: black;">II Semester= Mar + May</td>
            </tr>
              <tr>
                <td class="col-sm-2" align="right" style="width: 31%; height: 30px;color: black;">
                    Date
                </td>
                <td style="width: 150px;">
                    <div class="form-group input-group">
                        <input id="txtdate" class="form-control input-sm" style="width: 145px" />
                        
                        <%--<span class="input-group-addon"></span>--%>
                    </div>
                </td>
                <td class="col-sm-2" align="left">
                 <table>
                 <tr>
                 <td> <input id="txtday" class="form-control input-sm" style="width: 145px;    margin-right: 24%;" placeholder="Day"/></td>
                 <td style="width: 1%;color: black;">Day</td>
                 </tr>
                 </table>
                 
                  

                </td>
                <td  style="width: 289px;">
                    <select class="form-control input-sm" id="ddldays" style="width: 165px;">
                        <option value="1">WORKING DAY</option>
                        <option value="2">HOLIDAY</option>
                        <option value="3">UN-INSTRUCTIONAL DAY</option>
                    </select>
                </td>
                <td style="width: 28%;color: black;"><br />I Unit= Jun + Aug</td>
            </tr>

            <tr>
             <td class="col-sm-2" align="right">
                   &nbsp;
                </td>  <td></td>    <td align="right" style="color: black;"> LAST ENTERED DATE</td>  
                &emsp;&emsp;
                <td id="txtpreDate" class="Label" align="left" >
                </td>
              <td></td>
              
            </tr>
            <tr>
                <td colspan="6" align="center">
                    <input class="btn btn-primary" id="btnsubmit" value="Get Students" type="button" onclick="GetStudentDetail();" />
                    <input class="btn btn-info" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="btn btn-warning" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    <input class="btn btn-success" id="btnSave" value="Save" type="button" onclick=" fnsavrecords();" />
                  
                </td>
            </tr>
        </table>
        <div align="center" id="Div1">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 55%; left: 45%;right: 45%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="Div2" runat="server">
            <img src="../img/loading_wait.gif"  width="295" height="200" alt="Processing" />

        </div>
    </div>
        <table class="table table-condensed table-bordered data-table" id="AttendenceTable" style="width: 70%;" align="center">
            <tr>
            <td style="width: 5%; height: 32px;">
                    <input id="chkselectall" type="checkbox" />
                </td>
                <td class="Label" style="width: 5%; height: 32px;color:#2A11CB ;">
                   <b> Sr.No</b>
                </td>
                <td class="Label" style="width: 10%; height: 32px;color:#2A11CB ;">
                   <b>  Roll Number</b>
                </td>
                <td class="Label" align="center" style="width: 20%; height: 32px;color:#2A11CB ;">
                   <b>  Student Name</b>
                </td>
                <td class="Label" id="tdinternal" style="width: 10%; height: 32px;color:#2A11CB ;">
                   <b>  Present (A/P)</b>
                </td>
            </tr>
        </table>
   
    </form>

    <div style="float: center;margin-left: 189px;width: 100%;z-index: 9;"  class="footer">
        <table style="width: 70%;" border="1">
            <%--<tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('AttendenceTable',1);" />
                </td>
                <td>&nbsp;&nbsp;
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('AttendenceTable',1);" />
                </td>
            </tr>--%>

             <tr style="background-color:Gray;">
                    <td style="width: 15%;">Total Students:</td>
                    <td style="width: 10%;    text-align: center;" ><label id='total'>0</label></td>

                    <td style="width: 15%;" >Present Students:</td>
                    <td  style="width: 10%;    text-align: center;"><label id='present'>0</label></td>
                  
                    <td style="width: 15%;">Absent Students:</td>
                    <td  style="width: 10%;    text-align: center;"><label id='absent'>0</label></td>

                </tr>




        </table>
    </div>

        <div style=" text-align: center;width: 70px;vertical-align: middle;height: 16px;font-family: Verdana;
            color: #000000;position: absolute;top: 301%;left: 43%;right: 63%;margin-left: -82px;font-size: small;" 
            id="dvProgress" runat="server">
            <span id="wait1" style="left: 29px;font-size: 53px;position: absolute;color: darkblue;top:1123%;">Processing...</span>
            <img src="../Images/runing.gif"  id="wait" alt="Processing"/>
            

        </div>


</asp:Content>


