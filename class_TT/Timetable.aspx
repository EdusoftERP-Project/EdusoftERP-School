<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Timetable.aspx.cs" Inherits="Master_Timetable" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
        <style type="text/css">
            .fancybox-custom .fancybox-skin {
                box-shadow: 0 0 50px #222;
            }
        </style>
        <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
        <script src="../fancyapps/source/jquery.fancybox.js" type="text/javascript"></script>
        <link href="../fancyapps/source/jquery.fancybox.css" rel="stylesheet" type="text/css" />
        <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5" media="screen" />
        <script language="javascript" type="text/javascript">
            $(document).ready(function () {
                var $ = jQuery.noConflict();
                $('#ddlbatch').val("0");
                $('#TimeTable').show();
                $('#AddRemoveRows').hide();
                //fngetbatchcode(1);
                //            $("#trsem").hide();
                //            $('#txtbatchno').bind('keyup', function(e) 
                //			{
                //                if ($('#ddlbatch option:selected').text()!= "") {
                //                    if ($('#txtbatchno')[0].value.length >= 1) {
                //                        fngetBatchCodeOnKeyPress($('#txtbatchno'));
                //                    }
                //                }
                //            });            
                var sona = $("#jaanu_my").val();
                if (sona != "NOReload") {
                    debugger;
                    fngetbatchcode(1);
                    $('#ddlbatch').bind("change", function () {
                        // if ($(this).val() != "0") {
                        fngetStandard($('#ddlbatch option:selected').text());
                        //  }
                    });
                    $('#ddlclass').bind("change", function () {
                        if ($(this).val() != "0") {
                            fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                        }
                    });
                }

                $('.fancybox').fancybox();
                $(".fancybox-effects-a").fancybox({
                    helpers: {
                        title: {
                            type: 'outside'
                        },
                        overlay: {
                            speedOut: 0
                        }
                    }
                });
            });
            function AnotherFunction(data1) {
                var loc_array1 = data1.split('|');
                $.ajax({
                    type: "POST",
                    url: "Timetable.aspx/fngetBatchDetails",
                    data: "{batchid:'" + loc_array1[0] + "',division:'" + loc_array1[2] + "',classid:'" + loc_array1[1] + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d != "null") {
                            if (msg.d.length > 0) {

                                $('#ddlbatch').append('<option value="' + loc_array1[0] + '"> ' + loc_array1[0] + '</option>');
                                $('#ddlbatch option:selected').text(loc_array1[0]);
                                $('#ddlsemester')[0].value = loc_array1[3];
                                $('#ddlclass').children('option').remove();

                                $("#ddlclass").append('<option value="' + loc_array1[1] + '">' + loc_array1[1] + '</option>');
                                $('#ddldivision').children('option').remove();
                                $("#ddldivision").append('<option value="' + loc_array1[2] + '">' + loc_array1[2] + '</option>');
                                //					    fngetStandard(loc_array1[0]);
                                //					    $('#ddldivision option:selected').text() = loc_array1[2];
                                fnGetExistingDetails();
                            }
                        }
                        else {
                            //					$('#ddlbatch option:selected').text()= loc_array1[0];
                            //					$('#ddlsemester')[0].value = loc_array1[3];
                            //					$('#ddlclass')[0].value = loc_array1[1];
                            //					$('#ddldivision')[0].value = loc_array1[2];
                            //					fnGetExistingDetails();
                        }
                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) { del('TimeTable'); $('#txtgroupname').focus(); });
                    }
                });
            }
            function fngetBatchCodeOnKeyPress(control) {
                if (control != "") {
                    $.ajax
                        ({
                            type: "POST",
                            url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnter",
                            data: "{BatchCode:'" + $(control)[0].value + "'}",
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (msg) {
                                $('#txtbatchno').autocomplete
                                    ({
                                        source: msg.d,
                                        selectFirst: true,
                                        select: function (event, ui) {
                                            var loc_array = $('#txtbatchno')[0].value.split('|');
                                            $('#ddlbatch option:selected').text() = loc_array[0];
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
            function fnGetExistingDetails() {
                del('TimeTable');
                $.ajax({
                    type: "POST",
                    url: "Timetable.aspx/GetExistingTimeTableDetails",
                    data: "{batchid:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0) {
                            addTableRowwithvalue('#TimeTable', msg);
                            $('#TimeTable').show();
                            $('#AddRemoveRows').show();

                        } else {
                            fnAddBlankRows('#TimeTable', 0)
                            //jAlert('Record not found', 'Information Message', function (r) { $('#txtgroupname').focus(); });
                        }
                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) { del('TimeTable'); $('#txtgroupname').focus(); });
                    }
                });
            }
            function del(tableID) {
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
            function addTableRowwithvalue(jQtable, msg) {
                debugger;
                del('TimeTable');
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);
                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length + 1;
                    jQtable.each(function () {
                        var $table = $(this);
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd1'>";
                        else
                            tds = "<tr class='even1'>";
                        for (var i = 1; i < n; i++) {
                            switch (i) {
                                case 0:
                                    break;
                                case 1:
                                    tds += "<td style=' width:10%;'align='center'>";
                                    tds += "<a href='../Class_TT/TimeEntry.aspx?batchid=" + $('#ddlbatch option:selected').text() + "&ClassID=" + $('#ddlclass option:selected').val() + "&Division=" + $('#ddldivision option:selected').text() + "&starttime=" + msg.d[z].StartTime + "&endtime=" + msg.d[z].EndTime + "&semester=" + $('#ddlsemester option:selected').val() + "' class='fancybox' data-fancybox-type='iframe'>";
                                    tds += "<input type='text' Style='width:95px; text-align:center;' id='txtstarttime_" + count + "' value='" + msg.d[z].StartTime + "' readonly>";
                                    tds += "<br/>";
                                    tds += "<input type='text' Style='width:95px; text-align:center;' id='txtendtime_" + count + "' value='" + msg.d[z].EndTime + "' readonly>";
                                    tds += "</a>"
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:15%;' align='left' >";
                                    var professor = "";
                                    var loc_array = msg.d[z].Monday.split('|');
                                    if (loc_array[2] != " " || loc_array[2] != " ") {
                                        professor = "(" + loc_array[2] + ")";
                                    }
                                    tds += "<a  href='../Class_TT/New.aspx?id=" + loc_array[1] + "&day=" + 1 + "&batchid=" + $('#ddlbatch option:selected').text() + "&ClassID=" + $('#ddlclass option:selected').val() + "&Division=" + $('#ddldivision option:selected').text() + "&semester=" + $('#ddlsemester option:selected').val() + "' class='fancybox' data-fancybox-type='iframe' style='text-decoration:none' ><div style='background-color:Transparent;text-decoration:none;  height:70px;color:#000000;text-align:center;Font-size:12px;font-family: Verdana;'>" + loc_array[0] + "<br/>" + professor + "</div></a>";
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td style='width:15%;'align='left' >";
                                    var professor = "";
                                    var loc_array = msg.d[z].Tuesday.split('|');
                                    if (loc_array[2] != " " || loc_array[2] != " ") {
                                        professor = "(" + loc_array[2] + ")";
                                    }
                                    tds += "<a  href='../Class_TT/New.aspx?id=" + loc_array[1] + "&day=" + 1 + "&batchid=" + $('#ddlbatch option:selected').text() + "&ClassID=" + $('#ddlclass option:selected').val() + "&Division=" + $('#ddldivision option:selected').text() + "&semester=" + $('#ddlsemester option:selected').val() + "' class='fancybox' data-fancybox-type='iframe' style='text-decoration:none'><div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "<br/>" + professor + "</div></a>";
                                    tds += "</td>";
                                    break;
                                case 4:
                                    tds += "<td style='width:10%;'align='left' >";
                                    var professor = "";
                                    var loc_array = msg.d[z].Wednesday.split('|');
                                    if (loc_array[2] != " " || loc_array[2] != " ") {
                                        professor = "(" + loc_array[2] + ")";
                                    }
                                    tds += "<a  href='../Class_TT/New.aspx?id=" + loc_array[1] + "&day=" + 1 + "&batchid=" + $('#ddlbatch option:selected').text() + "&ClassID=" + $('#ddlclass option:selected').val() + "&Division=" + $('#ddldivision option:selected').text() + "&semester=" + $('#ddlsemester option:selected').val() + "' class='fancybox' data-fancybox-type='iframe' style='text-decoration:none'><div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "<br/>" + professor + "</div></a>";
                                    tds += "</td>";
                                    break;
                                case 5:
                                    tds += "<td style='width:10%;'align='left' >";
                                    var professor = "";
                                    var loc_array = msg.d[z].Thursday.split('|');
                                    if (loc_array[2] != " " || loc_array[2] != " ") {
                                        professor = "(" + loc_array[2] + ")";
                                    }
                                    tds += "<a  href='../Class_TT/New.aspx?id=" + loc_array[1] + "&day=" + 1 + "&batchid=" + $('#ddlbatch option:selected').text() + "&ClassID=" + $('#ddlclass option:selected').val() + "&Division=" + $('#ddldivision option:selected').text() + "&semester=" + $('#ddlsemester option:selected').val() + "' class='fancybox' data-fancybox-type='iframe' style='text-decoration:none'><div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "<br/>" + professor + "</div></a>";
                                    tds += "</td>";
                                    break;
                                case 6:
                                    tds += "<td style='width:10%;'align='left' >";
                                    var professor = "";
                                    var loc_array = msg.d[z].Friday.split('|');
                                    if (loc_array[2] != " " || loc_array[2] != " ") {
                                        professor = "(" + loc_array[2] + ")";
                                    }
                                    tds += "<a  href='../Class_TT/New.aspx?id=" + loc_array[1] + "&day=" + 1 + "&batchid=" + $('#ddlbatch option:selected').text() + "&ClassID=" + $('#ddlclass option:selected').val() + "&Division=" + $('#ddldivision option:selected').text() + "&semester=" + $('#ddlsemester option:selected').val() + "' class='fancybox' data-fancybox-type='iframe' style='text-decoration:none' ><div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "<br/>" + professor + "</div></a>";
                                    tds += "</td>";
                                    break;
                                case 7:
                                    tds += "<td style='width:10%;'align='left' >";
                                    var professor = "";
                                    var loc_array = msg.d[z].Saturday.split('|');
                                    if (loc_array[2] != " " || loc_array[2] != " ") {
                                        professor = "(" + loc_array[2] + ")";
                                    }
                                    tds += "<a  href='../Class_TT/New.aspx?id=" + loc_array[1] + "&day=" + 1 + "&batchid=" + $('#ddlbatch option:selected').text() + "&ClassID=" + $('#ddlclass option:selected').val() + "&Division=" + $('#ddldivision option:selected').text() + "&semester=" + $('#ddlsemester option:selected').val() + "' class='fancybox' data-fancybox-type='iframe' style='text-decoration:none'><div style='background-color:Transparent; height:70px;color:#000000;text-align:center;text-decoration:none;font-family: Verdana;Font-size:12px'>" + loc_array[0] + "<br/>" + professor + "</div></a>";
                                    tds += "</td>";
                                    break;
                                case 8:
                                    tds += "<td style='width:10%;' align='center' >";
                                    tds += "&nbsp; <a href='#' id='delete_" + count + "' onclick='PromptAlert(this)' class='glyphicon glyphicon-trash' style='text-decoration:none;' ></a>";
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
            }
            function PromptAlert(control) {
                debugger;
                var array = control.id.split("_");
                var cnt = array[1];
                var srttime = $("#txtstarttime_" + cnt + "")[0].value;
                var endtime = $("#txtendtime_" + cnt + "")[0].value;
                var ListDetails1 = [
                    $('#ddlbatch option:selected').val(),
                    srttime,
                    endtime,
                    $('#ddlsemester')[0].value,
                    $('#ddlclass option:selected').val(),
                    $('#ddldivision option:selected').text()
                ];
                var jsonText1 = JSON.stringify({ ilist: ListDetails1 });
                $.ajax({
                    type: "POST",
                    url: "Timetable.aspx/deleteRows",
                    data: jsonText1,
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "0") {
                            del('TimeTable');
                            fnGetExistingDetails();
                        }
                        else
                            fnGetExistingDetails();
                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) { del('TimeTable'); $('#txtgroupname').focus(); });
                    }
                });
            }
            function fnDeleteRows(jQtable, count) {

            }
            function fnAddBlankRows(jQtable, count) {
                if ($('#ddlbatch option:selected').val != "0") {

                    $.ajax({
                        type: "POST",
                        url: "Timetable.aspx/addNewBlankRows",
                        data: "{batchid:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            fnGetExistingDetails();
                        },
                        error: function (e) {
                            jAlert('Loading Error' + e, 'Error Message', function (r) { del('TimeTable'); $('#txtgroupname').focus(); });
                        }
                    });

                }
                else {
                    jAlert('Please enter Section', 'Information Message', function (r) {
                        $('#ddlbatch').focus();
                    });
                }
            }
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
                    CheckCellValue(tableID);
                }
                catch (e) {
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
            function fnClearForm() {
                $('#ddlbatch option:selected').text() = "";
                $('#txtbatchno').focus();
                $('#ddlclass').val("0");
                $('#ddldivision').val("0");
                $('#ddlsemester')[0].value = "";
                del('TimeTable');
            }
            function fngetdata() {
                debugger;
                if ($('#ddlbatch option:selected').text() == "" || $('#ddlbatch option:selected').val() == "0" || $('#ddlbatch option:selected').val() == "Select") {
                    jAlert('Please select Section ', 'Information Message', function (r) {
                        $('#ddlbatch').focus();
                    });
                    return;
                }
                if ($('#ddlclass option:selected').val() == "0" || $('#ddlclass option:selected').val() == "Select") {
                    jAlert('Please select Standard ', 'Information Message', function (r) {
                        $('#ddlclass').focus();
                    });
                    return;
                }
                if ($('#ddldivision option:selected').val() == "0" || $('#ddldivision option:selected').val() == "Select") {
                    jAlert('Please select Division ', 'Information Message', function (r) {
                        $('#ddldivision').focus();
                    });
                    return;
                }
                else
                    fnGetExistingDetails();
            }

        </script>
        <%--<input type="hidden" id="jaanu_my" value="<%= Session[" Reload"]%>" />--%>
            <input type="hidden" id="jaanu_my" runat="server" />
            <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
                Class TT >> Create Class Time Table </span>--%>
                <%-- <div class="header" style="background-color: #060613; font-family:Book Antiqua5 ">
                    </div>--%>
                    <div style="float: left; margin-top: -5px; margin-left: -5px; width: 30px; z-index: 9;">
                    </div>
                    <div class="form">
                        <table class="table table-striped table-condensed" id="table1"
                            style="width: 100%; font-family:Book Antiqua">
                            <tr>
                                <td align="right" class="col-sm-2" style="width: 43%;">
                                    Section
                                </td>
                                <td>
                                    <select id="ddlbatch" class="form-control input-sm" style="width: 150px;">
                                        <option value="0">Select</option>
                                    </select>
                                    <%--<input id="txtbatchno" class="form-control input-sm"
                                        onKeyPress="return ValidateAlpha(event);" style="width:150px" />--%>
                                </td>
                            </tr>
                            <tr>
                                <td class="col-sm-2" style="width: 43%;" align="right">
                                    Standard
                                </td>
                                <td class="Label" align="left" colspan="3">
                                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                                        <option value="0">Select</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td class="col-sm-2" style="width: 43%;" align="right">
                                    Division
                                </td>
                                <td class="Label" align="left">
                                    <%-- <select id="ddldivision" style="width: 150px;" class="form-control input-sm"
                                        onchange="fnAddBlankRows('#TimeTable',0);">
                                        <option value="0">Select</option>
                                        </select>--%>
                                        <select id="ddldivision" style="width: 150px;" class="form-control input-sm">
                                            <option value="0">Select</option>
                                        </select>
                                </td>
                            </tr>
                            <tr id="trsem" style="display: none;">
                                <td class="col-sm-2" style="width: 43%;" align="right">
                                    Semester
                                </td>
                                <td>
                                    <select id="ddlsemester" style="width: 150px;" class="form-control input-sm">
                                        <option value="">SELECT</option>
                                        <option value="1">First Semester</option>
                                        <option value="2">Second Semester</option>
                                        <option value="3">First Unit</option>
                                        <option value="4">Second Unit</option>
                                    </select>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="9" align="center">
                                    <input type="button" value="Submit" class="button" id="btnsubmit"
                                        onclick="fngetdata()" />
                                    <input type="button" value="Clear" class="button btn-danger" id="btnclear"
                                        onclick="window.location='../CLASS_TT/Timetable'" />
                                    <input type="button" value="Exit" id="btnexit" class="button"
                                        onclick="window.location='../Home/HomeDashboard'" />
                                </td>
                            </tr>
                        </table>
                    </div>
                    <div align="center" style="margin-left: 30px;">
                        <table id="AddRemoveRows" align="left">
                            <tr>
                                <td colspan="4" class="Label" align="left">
                                    <input id="plus" type="button" value="+&nbsp;"
                                        onclick="fnAddBlankRows('#TimeTable',0)"
                                        style="height: 22px; width: 50px; text-align: center;" title='Add Group details'
                                        onmouseover='this.tiltle' />
                                </td>
                                <td colspan="4" style="height: 5px;">
                                </td>
                            </tr>
                        </table>
                        &nbsp;
                        <table id="TimeTable" style=" font-family:Book Antiqua">
                            <tr class="alt">
                                <td style="width: 10%;" align="center">
                                    TIME
                                </td>
                                <td style="width: 15%;" align="center">
                                    MONDAY
                                </td>
                                <td style="width: 15%;" align="center">
                                    TUESDAY
                                </td>
                                <td style="width: 15%;" align="center">
                                    WEDNESDAY
                                </td>
                                <td style="width: 15%;" align="center">
                                    THURSDAY
                                </td>
                                <td style="width: 15%;" align="center">
                                    FRIDAY
                                </td>
                                <td style="width: 15%;" align="center">
                                    SATURDAY
                                </td>
                                <td style="width: 15%;" align="center">
                                    DELETE
                                </td>
                            </tr>
                        </table>
                    </div>
    </asp:Content>