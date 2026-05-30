<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="TeacherTimetable.aspx.cs" Inherits="Master_TeacherTimetable" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

  <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>

    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>

<script type="text/javascript">
    $(document).ready(function () {
        debugger;
        $('#txtdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $('#txtdate')[0].value = fngetDate();

        $('#txtemployee').bind('keyup', function (e) {
            debugger;
            if ($('#txtemployee')[0].value.length >= 1) {
                fngetemployeename($('#txtemployee'));
            }
        });
    });

    function fngetemployeename(value) {
        debugger;
        $.ajax({
            type: "POST",
            url: "TeacherTimetable.aspx/getemployeename",
            data: "{name:'" + $('#txtemployee')[0].value + "'}",
            dataType: "json",
            contentType: "application/json; charset=utf-8",
            success: function (msg) {
                debugger;
                $('#txtemployee').autocomplete({
                    source: msg.d,
                    selectFirst: true,
                    select: function (event, ui) {
                        var loc_arrary = ui.item.value.split('|');
                        $('#txtemployee')[0].value = LTrim(RTrim(loc_arrary[1]));
                        $('#employeeid')[0].value = LTrim(RTrim(loc_arrary[0]));
                        $('#txtemployee').attr('disabled', 'disabled');
                        $('#employeeid').attr('disabled', 'disabled');
                        return false;
                        //$('#txtemployee').attr('disabled','disabled');
                    }
                });

            },
            error: function (msg) { }
        });
    }

    function fninsert() {
        debugger;
        $.ajax({
            type: "POST",
            url: "TeacherTimetable.aspx/getdetails",
            data: "{name:'" + $('#txtemployee')[0].value + "',id:'" + $('#employeeid')[0].value + "'}",
            dataType: "json",
            contentType: "application/json; charset=utf-8",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                    $('#display').attr('disabled', false);
                    deleteRow('table2');
                    addTableRow('#table2', msg);
                }
                else {
                    jAlert('Record not fouund', 'Information Message', function (r) {

                    });
                    return;
                }

            },
            error: function (msg) { }
        });
    }

    function deleteRow(tableID) {
        debugger;
        try {
            var table = document.getElementById(tableID);
            var rowcount = table.rows.length;

            for (var i = 1; i < rowcount; i++) {
                var row = table.rows[i];

                table.deleteRow(i);
                rowcount--;
                i--;
            }
        }
        catch (e) {
            alert(e);
        }
    }

    function addTableRow(jQtable, msg) {
        debugger;
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);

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
                            tds += "<td align='center'>";

                            tds += count;
                            tds += "</td>";
                            break;

                        case 1:
                            tds += "<td align='center' >";
                            if (z == 0) {
                                tds += msg.d[z].Name;
                            }
                            else {
                                tds += "-";
                            }
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td align='center' >";
                            tds += msg.d[z].BatchCode;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td align='center' >";
                            tds += msg.d[z].ClassFor;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td align='center' >";
                            tds += msg.d[z].Division;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td align='center' >";
                            //tds += msg.d[z].Day;   
                            tds += msg.d[z].DayStatus;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td align='center' >";
                            tds += msg.d[z].StartTime + ' TO ' + msg.d[z].EndTime;
                            tds += "</td>";
                            break;
                        //                        case 7: 
                        //                            tds += "<td align='center' >"; 
                        //                            tds += msg.d[z].Semester; 
                        //                            tds += "</td>"; 
                        //                            break; 
                        //                        case 8: 
                        //                            tds += "<td align='center' >"; 
                        //                            tds += msg.d[z].Month; 
                        //                            tds += "</td>"; 
                        //                            break; 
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
  
    </script>

     <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> Teacher Timetable</span>

    <table id="table1" class="table table-bordered table-condensed" style="width: 100%;">
        <tr>
            <td class="Label" align="right" style="width: 40%;">
                Date:
            </td>
            <td>
                <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText form-control input-sm"
                    style="width: 35%;" />
            </td>
        </tr>
        <tr>
            <td class="Label" align="right" style="width: 40%;">
                Employee Name:
            </td>
            <td>
                <input id="txtemployee" class="inputText form-control input-sm" 
                    style="width: 55%;" />
            </td>

        </tr>
        <tr style="display:none;">
        <td class="Label" align="right" style="width: 40%;">
            Employee ID:
        </td>
        <td>
            <input id="employeeid" class="inputText form-control input-sm" style="width: 28%;"
                maxlength="7" />
        </td>
        </tr>
                <tr>
            <td align="center" colspan="2">
                <input class="button btn-primary" id="submit" value="SUBMIT" type="button" onclick="fninsert();" />
                <input class="button" id="display" value="PRINT" type="button" style="background-color:orange"onclick="fndownload();"
                    disabled="disabled" />
                <input class="button btn-danger" id="clear" value="CLEAR" type="button" onclick="location.reload();" />
                <input class="button" id="exit" value="EXIT" type="button" style="background-color:lightgrey"onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table id="table2" class="table table-bordered" style="width: 100%">
        <tr>
            <td style="text-align: center; color:Blue; font-weight:bold;">
                Sr.No.
            </td>
            <td style="text-align: center; color:Blue; font-weight:bold;">
                NAME
            </td>
            <td style="text-align: center; color:Blue; font-weight:bold;">
                BATCH
            </td>
               <td style="text-align: center; color:Blue; font-weight:bold;">
                SANDANRD
            </td>
               <td style="text-align: center; color:Blue; font-weight:bold;">
                DIVISION
            </td>
            <td style="text-align: center; color:Blue; font-weight:bold;">
                DAY
            </td>

            <td style="text-align: center; color:Blue; font-weight:bold;">
                TIME
            </td>

           <%-- <td style="text-align: center; color:Blue; font-weight:bold;">
                SEMESTER
            </td>

            <td style="text-align: center; color:Blue; font-weight:bold;">
                ROOM NO.
            </td>--%>
            
        </tr>
    </table>

</asp:Content>

