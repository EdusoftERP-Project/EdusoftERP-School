<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BusStudentListReport.aspx.cs" Inherits="Reports_BusStudentListReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        $('#wait').hide();
        $('#txtstartdate')[0].value = fngetDate();
        $('#txtstartdate').mask("99 / 99 / 9999", { placeholer: 'dd/mm/yyyy' });
        fngetbus('<%=Session["Year"]%>');
    });
//    $('#txtstartdate').change(function () {
//        GetMonth();
//    });


//    function GetMonth() {
//        deleteRow('BusTable');
//        $('#wait').show();
//        debugger;

//        $.ajax({
//            type: "POST",
//            data: "{date:'" + $('#txtstartdate').val() + "'}",
//            url: "BusStudentListReport.aspx/getmonth",
//            contentType: "application/json;charset=utf-8",
//            dataType: "json",
//            success: function (msg) {
//                debugger;
//                $('#ddlmonth').append)
//            }, error: function (msg) { jAlert('Loading Error', 'Error Message', function (r) { }); return; }
//        });
//    }

    function getstudentlist() {
        deleteRow('BusTable');
        $('#wait').show();
        debugger;

        $.ajax({
            type: "POST",
            data: "{Serialno:'" + $('#ddlserialno option:selected').val() + "', month:'" + $('#ddlmonth option:selected').val() + "' }",
            url: "BusStudentListReport.aspx/getlist",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            //  deleteRow('BusTable');
                            $('#BusTable').show();

                            addTableRow('#BusTable', msg);
                            $('#btnview').prop('disabled', null);
                          //  $('#btndownload').prop('disabled', null);
                            $('#wait').hide();
                        }
                        else {
                            $('#btnview').attr('disabled', 'disabled');
                            $('#wait').hide();
                            jAlert('Record is not there.', 'Information Message', function (r) {
                                $('#ddlserialno').focus();
                            });
                        }
                    }
                    else {

                        $('#btnview').attr('disabled', 'disabled');
                        $('#wait').hide();
                        jAlert('Record is not there.', 'Information Message', function (r) {
                            $('#ddlserialno').focus();
                        });
                    }
                }
            }, error: function (msg) { jAlert('Loading Error', 'Error Message', function (r) { }); return; }
        });
    }

function addTableRow(jQtable, msg, item) {
        debugger;
//            $('#btnaddemail').show(); BUS REGISTRATION REPORT
//            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            var a = 0;var total = 0;
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                var l=$('tr:last td',this).length+1;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < 9; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center' >";
                                a += 1;
                                tds += a;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:4%;  ' align='left'>";
                                tds += msg.d[z].Applicant;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:4%; 'align='left' >";
                                tds += msg.d[z].Classname;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:30%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;padding:1px;'align='left' >";
                                tds += msg.d[z].ContactNo;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:20%;padding:1px;'align='left' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:20%;' align='left'>";
                                tds += msg.d[z].BusNo;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:20%;' align='left'>";
                                tds += msg.d[z].DDO;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:20%;' align='left'>";
                                tds += msg.d[z].FeeType;
                                total += parseInt(msg.d[z].FeeType); 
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
                    switch (i) {
                        case 1:

                            tds += "<td colspan='8' align='center'>TOTAL";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;' align='right' >";

                            tds += total;
                            tds += "</td>";
                            break;
                     
                    }
                }
                tds += '</tr>';
                //total
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });
        }

        function fngetbus(year) {
            debugger;
            $.ajax({
                type: "POST",
                url: "StudentregistrationforBus_Dayboarding.aspx/getbus",
                data: "{year:'" + year + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlserialno').children('option').remove();
                         $("#ddlserialno").append('<option value="0">YYY</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlserialno").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                        }

                    } else {
                        $('#ddlserialno').get(0).options.length = 1
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });
        }
        function ShowmodaldialogueBox() {
            $.ajax({
                type: "POST",
                url: "BusStudentListReport.aspx/ViewFile",
                data: "{busno:" + $('#ddlserialno option:selected').val() + "}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=Studentbusregister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:1024px;dialogHide:true;help:no;scroll:no');
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function deleteRow(tableID) {
            debugger;
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 2; i < rowCount; i++) {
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
</script>
<%--<span style="color:Maroon;font-family:Book Antiqua;font-size:medium;"id="SpanTitle">
Transport >> Month Wise Bus Student List</span>--%>
<div class="form">
<table class="data-table" style="width:100%" id="table1">
        <tr>
        <td class="Label" align="right"  style="width: 20%;" >
                  Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 150px;" onblur="DoBlur(this);" class="form-control input-sm" disabled="disabled"/>
                </td>
                <td class="Label" align="right" style="width: 13%;">
                  Bus Serial No.&nbsp;&nbsp;
                </td>
                <td align="left">
                <select id="ddlserialno" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                 <td class="Label" align="right" style="width: 13%;">
                  Month&nbsp;&nbsp;
                </td>
                <td align="left">
                <select id="ddlmonth" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">SELECT</option>
                        <option value="1">APRIL</option>
                        <option value="2">MAY</option>
                        <option value="3">JUN</option>
                        <option value="4">JULY</option>
                        <option value="5">AUGUST</option>
                        <option value="6">SEPTEMBER</option>
                        <option value="7">OCTOBER</option>
                        <option value="8">NOVEMBER</option>
                        <option value="9">DECEMBER</option>
                        <option value="10">JANUARY</option>
                        <option value="11">FEBRUARY</option>
                        <option value="12">MARCH</option>
                    </select>
                </td>

                </tr>
                 <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="getstudentlist()" />
                   <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input type="button" value="Clear" class="button" id="btnclear" onclick="location.reload();" />
                   
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
                <div align="center" id="wait" style="display:none;">
        <div style="text-align:center;width:2px; vertical-align:middle; height:5px; font-family:Verdana;color:#000000; position:absolute; top:54%; left:40%; right:40%; margin-left:88px; font-size:small; background-color:#3C8DBC;" id="dvProgress" runat="server" >
        <img src="../img/loading_wait.gif" width="400" height="200" alt="Processing" />
        </div>
        </div>
</table>
      <table id="BusTable" align="center" class="data-table" style="width: 100%;display:none;">
           <tr>
<td colspan="15" style="text-align: center;font-size: 14pt;"><span>BUS STUDENT LIST</span></td>
</tr>
<tr>

<td style="width:5%; color:Blue;padding:1px;" align="center"><b>SR No.</b></td>
<td style="width:5%; color:Blue;padding:1px;" align="center"><b>STUDENT CODE</b></td>
<td style="width:10%; color:Blue;padding:1px;" align="center"><b>STD/DIV/RN</b></td>
<td style="width:29%; color:Blue;" text-align="left"><b>STUDENT'S NAME</b></td>
<td style="width:20%; color:Blue;padding:1px;" align="center"><b>CONTACT DETAILS</b></td>
<td style="width:40%; color:Blue;padding:1px;" align="center"><b>STOP NAME</b></td>
<td style="width:5%; color:Blue;padding:1px;" align="center"><b>BUS SERIAL NO.</b></td>
<td style="width:5%; color:Blue; " align="center"><b>Distance From School</b></td>
<td style="width:5%; color:Blue;padding:1px;" align="center"><b>Monthly Fees</b></td>


</tr>
        </table>

</div>

</asp:Content>

