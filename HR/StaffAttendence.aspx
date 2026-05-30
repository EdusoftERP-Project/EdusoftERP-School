<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="StaffAttendence.aspx.cs" Inherits="HR_StaffAttendence"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <!-- Aru -->
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script>
    <script src="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js"></script>
    <link rel="stylesheet" href="https://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/base/jquery-ui.css">
    <script src="../Javascript/jquery.maskedinput.min.js"></script>

    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            debugger;
            getpostdetials();
            $('#txtpreDate')[0].innerHTML = "";
            $('#rd').hide();
            $('#rd').prop('disabled', 'disabled');
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdate").datepicker({
                dateFormat: 'dd/mm/yy', changeMonth: true,
                changeYear: true, yearRange: "2000:9999",
                onSelect: function (dateText) {
                    onBlurDate(this);
                    getlastupdateddate();
                }
            });
            debugger;
            function getDate() {
                debugger;
                var todaydate = new Date();
                var hourtime2 = todaydate.getHours();
                var hourtime1 = todaydate.getMinutes();
                var hourtime3 = todaydate.getSeconds();
                var hourtime = hourtime2 + ":" + hourtime1 + ":" + hourtime3;
                document.getElementById("InTime").value = hourtime;
            }
            getDate();
            $("#txtdate")[0].value = fngetDate();
         //   $('#ddlmonth').prop('disabled', 'disabled');



            //            $('input:radio[name="radiobuttonType"]').change(function() 
            //	        {
            ////	            fngetdataforAttendence();
            //	        });
            if (this.childNodes[0].name == "present") {
                this.childNodes[0].value = "";
            }
            $('#ddlmonth').bind("change", function () {
                getlastupdateddate();
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value == "") {
                    //                    jAlert('Please Enter date', 'Enter Date', function(r) {
                    //                        $("#txtdate").focus();
                    //                    });
                }
                else {
                    return validateDate($("#txtdate")[0].value, $("#txtdate"));
                }
            });
            $("#txtdate").focus();

        });

        function getpostdetials() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "StaffAttendence.aspx/Postdetailsdrop",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#drppost").empty().append('<option selected value="0">YYY</option>');
                    $.each(msg.d, function (index, obj) {
                        $("#drppost").append("<option value='" + obj.ID + "'>" + obj.Destination + "</option>")
                    });
                },
                error: function (msg) {

                }
            });
        }

        function getlastupdateddate() {
            debugger;
            $.ajax({
                type: "POST",
                url: "StaffAttendence.aspx/GetPreviousDate",
                data: "{Month:'" + $('#ddlmonth option:selected').text() + "',ratio:'" + $('#drppost option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtpreDate')[0].innerHTML = msg.d[0].Date;
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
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
                        $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
        function fngetdataforAttendence() {
            debugger;
            var actualdate = "";
            if ($('#txtdate')[0].value == "") {
                jAlert('Please enter date', 'Information Message', function (r) {
                    $('#txtdate').focus();
                });
                return;
            }
            deleteRow('AttendenceTable');
            if ($("#txtpreDate")[0].innerHTML == "") {
                $("#txtpreDate")[0].innerHTML = 0;
            }
            $.ajax({

                type: "POST",

                url: "StaffAttendence.aspx/GetStaffDetails",

                data: "{Date:'" + $('#txtdate')[0].value + "',Month:'" + $('#ddlmonth option:selected').val() + "',Isupdate:" + $('input[name=radiobutton]:checked').val() + ",Status:" + $('#ddldays option:selected').val() + ",Type:'" + $('#drppost option:selected').text() + "',lastupdtdDate:'" + $("#txtpreDate")[0].innerHTML + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != null) {
                        if (msg.d.length > 0) {
                            if (msg.d[0].Present != "false") {
                                addTableRow('#AttendenceTable', msg);
                            }
                            else {
                                jAlert('Please Enter The Pending Attendence From ' + msg.d[0].Date, 'Information Message', function (r) {
                                    $('#txtdate').focus();
                                });
                            }
                        }
                        else {
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#txtdate').focus();
                            });
                        }


                    } else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#txtdate').focus();
                        });
                    }
                },
                error: function () {
                    alert('Error occured load.')
                }
            });
        }
        function addTableRow(jQtable, msg) {

            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var $table = $(this);
                var count = table.rows.length;
                jQtable.each(function () {

                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:3%;'align='center'name='studentcode'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:25%;'align='left' name='Name' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10%;'align='left'>";
                                if ($('input[name=radiobutton]:checked').val() == "1") {
                                    tds += "<input name='internal' id='txtattendence_" + msg.d[z].ID + "_" + msg.d[z].Present + "'  style='width:35px;'  maxlength='1' value='" + msg.d[z].Present + "'/></td>";

                                }
                                else {
                                    tds += "<input name='internal' id='txtattendence_" + msg.d[z].ID + "_" + msg.d[z].Present + "'  style='width:35px;'  maxlength='1' value='" + msg.d[z].Present + " '/></td>";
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
                });
            }

            $('#AttendenceTable input:text').each(function (index) {
                var textbox = $(this)[0];
                keypress(textbox);
            });
        }

        function keypress(control) {
            $(control).bind('keydown', function (e) {
                var key = e.which;
                if (key != 13) {
                    if
				    (key == 85 || key == 65 || key == 80 || key == 72 || key==83) {
                        return true;
                    }
                    else {
                        return false;
                    }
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
            $('#txtdate')[0].value = "";
            $('#btnsave').attr('disabled', null);
            $('#txtpreDate')[0].innerHTML = "";
            $('#ddldays')[0].value = "1";
            $('#btnsubmit').attr('disabled', null);
            $('#btnsave').attr('disabled', null);
            $('#ddlmonth').val("6");
            //getlastupdateddate();
            $('#table1 input:text,checkbox').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";

            });
            deleteRow('AttendenceTable');
            $('#btnsubmit').attr('disabled', null);
            $("#txtdate")[0].value = fngetDate();
            if (ratio.value == "2") {
                $('#rbtexisting').prop('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#intt')[0].value = "OutTime";
            }
            else {
                $('#rbtnew').prop('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#intt')[0].value = "InTime";
            }
            $('#txtdate').focus();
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
        function onBlurDate(fld) {
            if ($('#txtdate')[0].value != "" && $('#txtdate')[0].value != "dd/mm/yyyy") {
                var arr = $('#txtdate')[0].value.split('/');
                if (arr.length > 0) {
                    var day = fnGetWeekDay(arr[1] + "/" + arr[0] + "/" + arr[2])
                    var date = parseInt(arr[1]);
                    $('#ddlmonth')[0].value = date;
                    //                $('#ddlmonth option:selected').val(date);
                }
            }
        }
        function fnSaveRecords() {
            debugger;
            var table = document.getElementById('AttendenceTable');
            var count = table.rows.length;
            if ($('#txtdate').val() == "") {
                jAlert('Please enter date.', 'Information Message', function (r) {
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
                                    jAlert('PLEASE ENTER ATTENDANCE DETAILS PROPERLY:', 'Information Message', function (r) {
                                        this.childNodes[0].focus();
                                    });
                                    return;
                                }
                                studentcode = splitValue[1];
                            }
                        }
                    }
                });
                var ListDetails = [
			studentcode,
			Present, //1
			$('#txtdate')[0].value,
			$('input[name=radiobutton]:checked').val(),
			$('#ddldays option:selected').val(), //4
			$('#ddlmonth option:selected').text(),
                //			$('input[name=radiobuttonType]:checked').val()
            $('#drppost option:selected').text()
			];
                $('#btnsave').attr('disabled', 'disabled');
                $('#btnsubmit').attr('disabled', 'disabled');
                var jsonText = JSON.stringify({ ilist: ListDetails });
                $.ajax({
                    type: "POST",
                    data: jsonText,
                    url: "StaffAttendence.aspx/Insertupdateattendence",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        result = msg.d;
                        if (result == 300) {
                            jAlert('Records already exists', ' Message', function (r) {
                            });
                            return;
                        }
                        else if (result == 100) {
                            jAlert('ATTENDANCE DETAILS INSERTED', 'Message', function (r) {
                                window.location.reload();
                            });
                            return;
                        }
                        else if (result == 200) {
                            jAlert('ATTENDANCE DETAILS UPDATED', ' Message', function (r) {
                                window.location.reload();
                            });
                            return;
                        }
                        else if (result == "Jaishreeram") {
                            jAlert('OUT-TIME ATTENDANCE ONLY FOR WORKING-DAY', ' Message', function (r) {
                                window.location.reload();
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        jAlert('Sorry Technical Issue,please inform administrator', ' Message', function (r) {
                        });
                        return;
                    }
                });

            });
        }
    </script>
    <input type="hidden" id="hiddenstaffID" enableviewstate="true" />
    <div id="breadcrumb">
        <ul class="crumbs">
          <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
                HR >> <b>Staff Attendance</b> </span>--%>
        </ul>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: -5px; width: 30px; z-index: 9; font-family:Book Antiqua">
    </div>
    <div style="z-index: 9;">
        <div class="header" style=" color: FloralWhite;padding-left:0px;">
        <center><table><tr>
            <td colspan="5" valign="middle" >
                <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                    name="radiobutton" />&nbsp;&nbsp;IN-TIME&nbsp;&nbsp;<input type="radio" value="2"
                        id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;OUT-TIME
            </td></tr></table></center>
        </div>
        <table cellpadding="1" cellspacing="1" width="100%" id="table1" class="data-table" style=" font-family:Book Antiqua">
            <tr>
                <td class="Label" align="right" style="width: 22%; height: 30px;">
                    Date&nbsp;&nbsp;
                </td>
                <td class="Label" align="right" style="width: 18%; height: 30px;">
                    <input id="txtdate" onfocus="DoFocus(this);" class="form-control input-sm" onblur="onBlurDate(this);"
                        style="width: 142px" />
                </td>
                <td class="Label" align="right" style="height: 30px; width: 282px;">
                    Day
                </td>
                <td align="left" colspan="3" style="height: 30px">
                    <select class="form-control input-sm" id="ddldays" style="width: 220px;">
                        <option value="1">WORKING DAY</option>
                        <option value="2">HOLIDAY</option>
                        <option value="3">UN-INSTRUCTIONAL DAY</option>
                        <option value="4">SUNDAY</option>
                    </select>
                </td>
            </tr>
            <tr>
                 <td class="Label" align="right" style="width: 22%; height: 30px;">
                    For Staff&nbsp;
                </td>
                <td class="Label" align="right" style="width: 18%; height: 30px;">
                    <select class="form-control input-sm" id="drppost" style="width: 142px;" onchange="getlastupdateddate()">
                        <%--<option value="1">Teacher</option>
                        <option value="2">Clerk</option>
                        <option value="3">YYY</option>--%>
                    </select>
                </td>
                <td class="Label" align="right" style="height: 30px; width: 282px;">
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    Last Attendence Date
                </td>
                <td id="txtpreDate" align="left">
                 
                </td>

            </tr>
            <tr>
              <td class="col-sm-4" align="right">
                   <input class="form-control input-sm" style="width: 92px;" id="intt" value="InTime" disabled="disabled"/>
                </td>                 
                <td > <input type="textbox" name="InTime" id="InTime" value="0" class="form-control input-sm" style="width: 145px;    margin-right: 24%;"  disabled="disabled"></td>   
            </tr>
            <tr id="rd">

            <td class="Label" align="right" style="width: 22%; height: 30px;">
                    Month&nbsp;
                </td>
                <td class="Label" align="right" style="width: 18%; height: 30px;">
                    <select class="inputText" id="ddlmonth" style="width: 142px;">
                        <option value="6">June</option>
                        <option value="7">July</option>
                        <option value="8">August</option>
                        <option value="9">September</option>
                        <option value="10">October</option>
                        <option value="11">November</option>
                        <option value="12">December</option>
                        <option value="1">January</option>
                        <option value="2">February</option>
                        <option value="3">March</option>
                        <option value="4">April</option>
                        <option value="5">May</option>
                    </select>
                </td>

                <td colspan="4" style="height: 1px; font-size: 14px" align="center" class="Label">
                    Staff
                    <input type="radio" class="Label" checked="checked" name="radiobuttonType" id="radio1"
                        value="1" />&nbsp; Clerk
                    <input type="radio" class="Label" id="radio2" name="radiobuttonType" value="2" />&nbsp;
                    Other
                    <input type="radio" class="Label" id="radio3" name="radiobuttonType" value="3" />
                </td>
            </tr>
        </table>
        <table style="width: 100%">
            <tr>
                <td align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdataforAttendence();" />
                   <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="button btn-success" id="btnsave" value="Save" type="button" onclick="fnSaveRecords();" />
                </td>
            </tr>
        </table>
        <table class="data-table" id="AttendenceTable">
            <tr>
                <td class="Label" style="font-weight:bold; color:blue; width:3%;  font-family:Book Antiqua" align="center">
                    Sr.No
                </td>
                <td class="Label" style="font-weight:bold; color:blue; font-family:Book Antiqua">
                    Name
                </td>
                <%--<td class="Label">
                     In-Time
                </td>
                <td class="Label">
                     Out-Time
                </td>--%>
                <td class="Label" style="font-weight:bold; color:blue; width:10%; font-family:Book Antiqua">
                    Present (P/A)
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
