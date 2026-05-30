<%@ Page Title="Currency Reports" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="CurrencyDetailsReport.aspx.cs" Inherits="Reports_CurrencyDetailsReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script type="text/javascript" src="../Javascript/jquery.alerts.js"></script>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            //            
            $('#wait').hide();
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#preprimary').hide();
            $('#primary').hide();
            $('#total').hide();
            $('#tdcash').empty();
            $('#tdcheque').empty();
            $('#tdtotal').empty();
            $('#secondary').hide();
            $('#kindergarden').hide();
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            fngetbatchcode("4");
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $("#txtstartdate").blur(function () {
                if ($("#txtstartdate")[0].value == "") {
                    jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                        $("#txtstartdate").focus();
                    });
                }
                else {
                    return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
                }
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
            $("#txtstartdate").focus();
        });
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
        function ClearForm() {
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#txtstartdate')[0].value = fngetDate();
            $('#txtenddate')[0].value = fngetDate();
            deleteRow('autocompleteTable');
            //deleteRow('Table2');
            $('#btnaddmobile').hide();
            $('#btnaddemail').hide();
            //deleteRow('Table3');
            //$('#Table2').hide();
            //$('#Table3').hide();
            $('#tabletotal').hide();
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
        }
        function ShowmodaldialogueBox() {
            $('#wait').show();
            debugger;
            var data = "";
            var url = "";
            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                data = "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}";
                url = "CurrencyDetailsReport.aspx/ViewFile1";
            }
            else {
                data = "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}";
                url = "CurrencyDetailsReport.aspx/ViewFile1";
            }
            $.ajax({
                type: "POST",
                url: url,
                data: data,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=CurrencyDetailsReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function () {
                    // alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }
        function fngetdata() {
            $('#wait').show();
            debugger;


            deleteRow('autocompleteTable');
            $('#tabletotal').show();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "' , Division:'" + $('#ddldivision option:selected').text() + "'}",
                url: "CurrencyDetailsReport.aspx/GetCurrencyDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                                $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee + ".00";

                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);
                                $('#wait').hide();


                            } else {

                                $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML = "";

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                                jAlert('Record is not there.', 'Information Message', function (r) {
                                    $('#txtstartdate').focus();
                                   
                                });
                            }
                        }
                        else {

                            $('#tabletotal').hide();
                            $('#tdamount')[0].innerHTML = "";

                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            $('#wait').hide();
                            jAlert('Record is not there.', 'Information Message', function (r) {
                                $('#txtstartdate').focus();
                              
                            });
                        }
                    }
                },

                error: function (msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });

        }
        
        function addTableRow(jQtable, msg) {
            //            $('#btnaddmobile').css('display', 'inline');
            //            $('#btnaddemail').css('display', 'inline');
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
                                tds += "<td style='width:5px;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:15%;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                     
                            case 3:
                                tds += "<td style='width:8%;'align='center' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:4%;' align='center' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:4%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:8%;'align='center' >";
                                if (msg.d[z].Remarks == "Admission")
                                    tds += msg.d[z].Destination + "-" + msg.d[z].Remarks;
                                else
                                    tds += msg.d[z].Remarks;//fee type
                                tds += "</td>";
                                break;
                            
//                            case 7:
//                                tds += "<td style='width:10px;'align='left' >";
//                                tds += msg.d[z].Source;
//                                tds += "</td>";
//                                break;
                            case 7:
                                tds += "<td style='width:5%;' align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:10%;text-transform: uppercase;' align='left' >";
                                tds += msg.d[z].Currency;//description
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
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";
                for (var i = 0; i < n; i++) {
                    switch (i) {
//                        case 0:
//                            tds += "<td style='font-weight:bold;' colspan='4' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount);
//                            tds += "</td>";
//                            break;
//                        case 0:
//                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount);
//                            tds += "</td>";
                        //                            break; 
                        case 0:
                            tds += "<td style='font-weight:bold;' colspan='7' align='right'>TOTAL"
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;'  align='right'>" + (msg.d[msg.d.length - 1].TotalFee) + ".00";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='font-weight:bold;'  align='right'>"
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

        //fngetdataofRefund
        //addTableRowpreprimary
        //addTableRowprimary
        //addTableRowsecondary
        //addTableRowkindergarden

        //preprimary
        //primary
        //secondary
        //kindergarden
        
        function final() {
            debugger;
            $.ajax({
                type: "POST",
                url: "CurrencyDetailsReport.aspx/GetCurrencyDetails",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "' , Division:'" + $('#ddldivision option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        //Assignvalue(msg.d[0]);

                        $('#tdcash')[0].innerHTML = (msg.d[msg.d.length - 1].NewAmount);
                        $('#tdcheque')[0].innerHTML = (msg.d[msg.d.length - 1].NEWAmount);
                        $('#tdtotal')[0].innerHTML = (msg.d[msg.d.length - 1].TotalFee);

                    }
                    else {

                    }
                },
                error: function (msg) {
                    deleteRow('preprimary');
                }
            });
        }

        function fngetdataexcel() {
            $('#wait').show();
            debugger;
            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                window.location = 'CurrencyDetailsReport.aspx?Heading=Currency Details Report&Name=Currency Details Report For ALL Batches';
                $('#wait').hide();
            }
            else
                window.location = 'CurrencyDetailsReport.aspx?Heading=Currency Details Report&Name=Currency Details Report';
            $('#wait').hide();
        }
    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
 <%--   <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> Currency Details Report</span>--%>

    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr style="display:none;">
                <td class="Label" align="right" style="width: 30%;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td align="left">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 30%;">
                    Division&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="fngetdataexcel();"
                        disabled="disabled" />
                    <%--<input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
      
        <table id="autocompleteTable" align="center" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 3%; text-align: center; color:#2A11CB; font-weight:bold;">
                    <b>Sr No</b>
                </td>
                  <td style="width: 5%; text-align: center; color:#2A11CB; font-weight:bold;">
                    <b>Date</b>
                </td>

              <%--  <td style="width: 30px; text-align: RIGHT;padding-left: 5%; color:#2A11CB; font-weight:bold;">
                    <b>Student Name</b>
                </td>--%>
                <td style="width: 15%; text-align: left; color:#2A11CB; font-weight:bold;">
                    <b>Student Name</b>
                </td>
               
                <td style="width: 5%; text-align: center; color:#2A11CB; font-weight:bold;">
                    <b>Standard/Div</b>
                </td>
                 <td style="width: 4%; text-align: center; color:#2A11CB; font-weight:bold;">
                    <b>Roll No</b>
                </td>
                <td style="width: 4%; text-align: center; color:#2A11CB; font-weight:bold;">
                    <b>Receipt No</b>
                </td>
                <td style="width: 5%; text-align: center; color:#2A11CB; font-weight:bold;">
                    <b>Fee Type</b>
                </td>
              
                <%--<td style="width: 10px; text-align: center;">
                    <b>Payment Mode</b>
                </td>--%>
                <td style="width: 8%; text-align: right; color:#2A11CB; font-weight:bold;">
                    <b>Amount</b>
                </td>
                <td style="width: 8%; text-align: left; color:#2A11CB; font-weight:bold;">
                    <b>Currency Details</b>
                </td>
            </tr>
        </table>
        <table style="display: none; float: right;" id="tabletotal">
            <tr>
                <td style="padding-right: 0.5cm; font-weight: bold;" class="Label">
                    TOTAL AMOUNT :-
                </td>
                <td style="padding-right: 2cm; font-weight: bold" class="Label" id="tdamount">
                </td>
            </tr>
        </table>

       <%--table id="Table2
        table id="Table--%>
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
    <div>
    <%--    table id="kindergarden"
            table id="preprimary"
            table id="primary"
            table id="secondary'--%>

         <table id="total" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="10" style="background-color: #D6E5F5;">
                    <strong>TOTAL</strong>
                </td>
            </tr>
      <tr>
    <%--  <td colspan="1" align="right" style='font-weight:bold;'>CASH</td><td colspan="2" id="tdcash" align="left"  style='font-weight:bold;'></td>
      <td colspan="1" align="right" style='font-weight:bold;'>CHEQUE</td><td colspan="2" id="tdcheque" align="left"  style='font-weight:bold;'></td>--%>
      <td colspan="1" align="right" style='font-weight:bold;'>TOTAL</td><td colspan="2" id="tdtotal" align="left" style='font-weight:bold;'></td>
      </tr>
        </table>
    
    </div>

       <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>
</asp:Content>

