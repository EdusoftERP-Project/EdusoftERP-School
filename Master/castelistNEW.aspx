<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="castelistNEW.aspx.cs" Inherits="Master_castelistNEW" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <input type="hidden" id="value" enableviewstate="true" />
    <input type="hidden" id="count" enableviewstate="true" />
    <span style="color: Maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Documents >> CASTEWISE REPORT</span>
    <table width="100%" id="table1" class="data-table">
        <tr>
            <td class="Label" align="right">
                <label>
                    Section&nbsp;&nbsp;
                </label>
            </td>
            <td>
                <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                    <option value="0">Select</option>
                </select>
            </td>
            <td class="Label" align="right">
                <label>
                    Standard&nbsp;&nbsp;
                </label>
            </td>
            <td class="Label" align="left">
                <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                    <option value="0">Select</option>
                </select>
            </td>
        </tr>
        <tr>
            <td class="Label" align="right">
                <label>
                    Division&nbsp;&nbsp;
                </label>
            </td>
            <td class="Label" align="left">
                <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                    <option value="0">Select</option>
                </select>
            </td>
            <td style="height: 5px;" align="right" colspan="1">
                <label>
                    Acadmic Year
                </label>
            </td>
            <td align="left">
                <select id="ddlyear" style="width: 140px;" class="form-control input-sm">
                    <option value="0">Select</option>
                </select>
            </td>
        </tr>
        <tr>
            <td colspan="4">
            </td>
        </tr>
    </table>
    <div id="spcbutton" style="float: left; margin-top: -5px; margin-left: 30px; width: 100%;
        z-index: 9;">
        <table style="width: 100%;" colspan="2">
            <tr>
                <td class="Label" align="center" style="width: 40%;">
                    <input class="button" id="Button1" value="Submit" type="button" onclick="getdetails(this)" />
                    <input class="button" id="Button2" value="Display File" type="button"style="background-color:orange" onclick="download(this)" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
    <div>
        <table width="100%" id="table2" class="data-table" style="display: none;">
            <tr>
                <td align="center"style="color:#2A11CB ;">
                    <label>
                        Section</label>
                </td>
                <td align="center"style="color:#2A11CB ;">
                    <label>
                        Standard</label>
                </td>
                <td align="center"style="color:#2A11CB ;">
                    <label>
                        Division</label>
                </td>
                <td align="center"style="color:#2A11CB ;">
                    <label>
                        OPEN</label>
                </td>
                <td align="center"style="color:#2A11CB ;">
                    <label>
                        OBC</label>
                </td>
                   <td align="center"style="color:#2A11CB ;">
                    <label>
                        NT</label>
                </td>
                   <td align="center"style="color:#2A11CB ;">
                    <label>
                        ST</label>
                </td>
                   <td align="center"style="color:#2A11CB ;">
                    <label>
                        SC</label>
                </td>
                <td align="center"style="color:#2A11CB ;">
                    <label>
                        Total</label>
                </td>
             <%--   <td align="center" style="color:#2A11CB ;">
                    <label>
                        Total Students</label>
                </td>--%>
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

    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#wait').hide();
            $('#ddlbatch').focus();
            fngetbatchcode("3");
            $('#ddlbatch').bind('change', function () {
                debugger;
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());

                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            getyeardetails();
        });

        function getyeardetails() {
            debugger;
            $.ajax({
                type: "POST",
                url: "castelistNEW.aspx/getyear",
                dataType: "json",
                contentType: "application/json;charset=utf-8",
                data: "{}",
                success: function (msg) {
                    $('#ddlyear').empty().append('<option selected value="0">Select</option>')
                    $.each(msg.d, function (key, value) {
                        $('#ddlyear').append("<option value='" + value.Year + "'>" + value.Acadmicyear + "</option>")
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Information', function (r) {

                    });
                    return;
                }
            });
        }

        function getdetails() {
            $('#wait').show();
            deleteRow('table2');
            $('#table2').hide();
            debugger;
            var ListDetails = [
            $('#ddlbatch option:selected').val(),
            $('#ddlclass option:selected').val(),
            $('#ddldivision option:selected').text(),
            $('#ddlyear').val()
            ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                url: "castelistNEW.aspx/getstudentdetails",
                data: jsonText,
                dataType: "json",
                contentType: "application/json;charset=utf-8",
                success: function (msg) {
                    if (msg != "") {
                        if (msg.d.length > 0) {
                            $('#table2').show();
                            addTableRow('#table2', msg);
                            $('#wait').hide();
                        }
                    }
                    else {
                        $('#wait').hide();
                        jAlert('Record is not there.', 'Information Message', function (r) {

                        });
                        return;
                    }
                },
                error: function (msg) {
                    $('#wait').hide();
                    jAlert('Error Description:' + msg.d, 'Error Information', function (r) {

                    });
                    return;
                }
            });
        }
        function addTableRow(jQtable, msg) {
            debugger;
            var value = 0, val1 = 0, count = 0;
            $('#value')[0].value = 0;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var c = 0;
                    var TotalStud = 0;
                    var male = 0;
                    var girl = 0;
                    var total = 0;
                    var totalstudent = 0;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr Class='odd'>";
                    else
                        tds = "<tr Class='even'>";

                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].BatchCode;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].Classname;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].Division;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].ChildCount; ;
                                tds += "</td>"
                                break;
                            case 4:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].UserCount;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].Phone;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].Fax;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].SrNo;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].Total1;
                                tds += "</td>";
                                break;
//                            case 9:
//                                if (z != msg.d.length - 1) {
//                                    if (msg.d[z].RollNumber == msg.d[z + 1].RollNumber) {
//                                        //                                    $('#value')[0].value = 0;
//                                        val1 = parseInt($('#value')[0].value);
//                                        $('#value')[0].value = 0;
//                                        value = parseInt(val1 + msg.d[z].Total2);
//                                        $('#value')[0].value = parseInt(value);
//                                        count++;
//                                    }
//                                    else {

//                                        if (msg.d[z].RollNumber != msg.d[z + 1].RollNumber && count == parseInt($('#count')[0].value) + 1) {
//                                            $('#value')[0].value = 0;
//                                        }

//                                        var val2 = parseInt(parseInt($('#value')[0].value) + msg.d[z].Total2);
//                                        $('#value')[0].value = 0;
//                                        tds += "<td style='width:5%;' align='center' colspan=''>";
//                                        tds += val2;
//                                        tds += "</td>"
//                                        $('#count')[0].value = parseInt(count);
//                                    }
//                                }
//                                else {
//                                    var val2 = parseInt(parseInt($('#value')[0].value) + msg.d[z].Total2);
//                                    $('#value')[0].value = 0;
//                                    tds += "<td style='width:5%;' align='center' colspan=''>";
//                                    tds += val2;
//                                    tds += "</td>"
//                                }
//                                //                                tds += "<td style='width:5%;' align='center' colspan=''>";
//                                //                                tds += msg.d[z].Total2; ;
//                                //                                tds += "</td>"
//                                break;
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
                debugger;
                var child = 0;
                var user = 0;
                var total = 0;
                var NT = 0; var ST = 0; var SC = 0;
                var total1 = 0; var Fulltotal1 = 0;
                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 2:
                                tds += "<td colspan='3' align='center' style='font-weight:bold'>Total";
                                tds += "</td>";
                                break;
                            case 3:
                                child += msg.d[z].ChildCount;
                                tds += "<td align='center' style='font-weight:bold'>";
                                tds += "<b>" + child + "</b>";
                                tds += "</td>";
                                break;
                            case 4:
                                user += msg.d[z].UserCount;
                                tds += "<td align='center' style='font-weight:bold'>";
                                tds += "<b>" + user + "</b>";
                                tds += "</td>";
                                break;
                            case 5:
                                NT += msg.d[z].Phone;
                                tds += "<td align='center' style='font-weight:bold'>";
                                tds += "<b>" + NT + "</b>";
                                tds += "</td>";
                                break;
                            case 6:
                                ST += msg.d[z].Fax;
                                tds += "<td align='center' style='font-weight:bold'>";
                                tds += "<b>" + ST + "</b>";
                                tds += "</td>";
                                break;
                            case 7:
                                SC += msg.d[z].SrNo;
                                tds += "<td align='center' style='font-weight:bold'>";
                                tds += "<b>" + SC + "</b>";
                                tds += "</td>";
                                break;
                            case 8:
                                Fulltotal1 += msg.d[z].Total1;
                                tds += "<td align='center' style='font-weight:bold'>";
                                tds += "<b>" + Fulltotal1 + "</b>";
                                tds += "</td>";
                                break;
                        }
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
        function ClearForm() {
            deleteRow('table2');
            $('#table2').hide();
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#ddlyear').val("0");
        }
        function download() {
            $('#wait').show();
            debugger;
            $.ajax({
                type: "POST",
                url: "castelistNEW.aspx/viewstudentdetails",
                dataType: "json",
                contentType: "application/json;charset=utf-8",
                data: "{}",
                success: function (msg) {
                    window.open('../reports/ReportViewer.aspx?FileName=TotalStudent.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function (msg) {
                    $('#wait').hide();
                    jAlert('Error Description:' + msg.d, 'Error Information', function (r) {

                    });
                    return;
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
       
    </script>
</asp:Content>

