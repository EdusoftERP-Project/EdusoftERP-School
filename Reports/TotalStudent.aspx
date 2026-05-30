<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="TotalStudent.aspx.cs" Inherits="Reports_TotalStudent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <input type="hidden" id="value" enableviewstate="true" />
    <input type="hidden" id="count" enableviewstate="true" />
<%--    <span style="color: Maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> Gender Wise Total Student Report</span>--%>
    <table width="100%" id="table1" class="data-table">
        <tr>
            <td class="Label" align="right" style="width: 36%;">
                <label>
                    Section&nbsp;&nbsp;
                </label>
            </td>
            <td style="width: 2%;">
                <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                    <option value="0">Select</option>
                </select>
            </td>
            <td class="Label" align="right" style="width: 14%;">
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

                   <%-- <input class="button" id="Button2" value="Display File"  type="button" onclick="download(this)" />--%>

                     <input class="button" id="Button2" style=" background:green;" value="Display" type="button" disabled="disabled"  onclick="download(this);" />
                        <input class="button" id="btnbtndownload" value="Excel" type="button" disabled="disabled" onclick="fngetexcel();" />


                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
    <br />
      <br />
    <div>
        <table width="100%" id="table2" class="data-table" style="display: none;">
            <tr style=" color:Blue; font-weight:bold;">
                <td align="center">
                    <label>
                        Sr. No</label>
                </td>
                <td align="center">
                    <label>
                        Section</label>
                </td>
                <td align="center">
                    <label>
                        Standard</label>
                </td>
                <td align="center">
                    <label>
                        Division</label>
                </td>
                <td align="center">
                    <label>
                        Boys</label>
                </td>
                <td align="center">
                    <label>
                        Girls</label>
                </td>       
                <td align="center">
                    <label>
                        Total Students</label>
                </td>
            </tr>
        </table>
    </div>
    <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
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
                url: "TotalStudent.aspx/getyear",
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


        function fngetexcel() {
            debugger;

            window.location = 'TotalStudent.aspx?Heading=TotalStudent&Name=Total Student';

        }   
  



        function getdetails() {
            deleteRow('table2');
            $('#table2').hide();
            debugger;
            $('#wait').show();
            var ListDetails = [
            $('#ddlbatch option:selected').val(),
            $('#ddlclass option:selected').val(),
            $('#ddldivision option:selected').text(),
            $('#ddlyear').val()
            ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                url: "TotalStudent.aspx/getstudentdetails",
                data: jsonText,
                dataType: "json",
                contentType: "application/json;charset=utf-8",
                success: function (msg) {
                    debugger;
                    if (msg != "") {
                        debugger;
                        if (msg.d.length > 0) {
                            debugger;
                            $('#table2').show();
                            addTableRow('#table2', msg);
                            $('#wait').hide();
                            $('#Button2').prop('disabled', null);
                            $('#btnbtndownload').prop('disabled', null);
                        }
                        else
                        {
                            jAlert('Record Not Found', 'Information Message', function (r) {
                                $('#wait').hide();
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Record Not Found', 'Information Message', function (r) {
                            $('#wait').hide();
                        });
                        return;
                    }
                },
                error: function (msg) {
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
                                tds += "<td style='width:2%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].BatchCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].Classname;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].Division;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].ChildCount; ;
                                tds += "</td>"
                                break;
                            case 5:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].UserCount;
                                tds += "</td>";
                                break;
                               break;
                            case 6:
                                if (z != msg.d.length - 1) {
                                    if (msg.d[z].RollNumber == msg.d[z + 1].RollNumber) {
                                        //                                    $('#value')[0].value = 0;
                                        val1 = parseInt($('#value')[0].value);
                                        $('#value')[0].value = 0;
                                        value = parseInt(val1 + msg.d[z].Total2);
                                        $('#value')[0].value = parseInt(value);
                                        tds += "<td style='width:5%;' align='center' colspan=''>";
                                        //  tds += val2;
                                        tds += "-";
                                        count++;
                                    }
                                    else {

                                        if (msg.d[z].RollNumber != msg.d[z + 1].RollNumber && count == parseInt($('#count')[0].value) + 1) {
                                            $('#value')[0].value = 0;
                                        }

                                        var val2 = parseInt(parseInt($('#value')[0].value) + msg.d[z].Total2);
                                        $('#value')[0].value = 0;
                                        tds += "<td style='width:5%;' align='center' colspan=''>";
                                        tds += val2;

                                        tds += "</td>"
                                        $('#count')[0].value = parseInt(count);
                                    }
                                }
                                else {
                                    debugger;
                                    var val2 = parseInt(parseInt($('#value')[0].value) + msg.d[z].Total2);
                                    $('#value')[0].value = 0;
                                    tds += "<td style='width:5%;' align='center' colspan=''>";
                                     tds += val2;
                                 //   tds += "-";
                                    tds += "</td>"
                                }
                                //                                tds += "<td style='width:5%;' align='center' colspan=''>";
                                //                                tds += msg.d[z].Total2; ;
                                //                                tds += "</td>"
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
                debugger;
                var child = 0;
                var user = 0;
                var total = 0;
                var total1 = 0;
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
                                tds += "<td colspan='4' align='right' style='font-weight:bold'>Total";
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
                                total1 += msg.d[z].Total2;
                                tds += "<td align='center' style='font-weight:bold'>";
                                tds += "<b>" + total1 + "</b>";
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
            debugger;
            $.ajax({
                type: "POST",
                url: "TotalStudent.aspx/viewstudentdetails",
                dataType: "json",
                contentType: "application/json;charset=utf-8",
                data: "{}",
                success: function (msg) {
                    window.open('../reports/ReportViewer.aspx?FileName=TotalStudent.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (msg) {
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
