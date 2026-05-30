<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="FeeRefundReport.aspx.cs" Inherits="Reports_FeeRefundReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">



<script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script type="text/javascript" src="../Javascript/jquery.alerts.js"></script>
    <style>
        .odd .even
        {
            
            color:#09e8f3;
        }
    </style>
    <script type="text/javascript" language="javascript"> 
        $(document).ready(function () {
            $('#wait').hide();
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            GetAcadmicyear();
            fngetbatchcode("3");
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
        function GetAcadmicyear() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "FeeRefundReport.aspx/GetAcadmicyear",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlacadmicyear").empty();
                    ($('#ddlacadmicyear option:selected').text() == "YYY" || $('#ddlacadmicyear option:selected').text() == "Select")
                    $("#ddlacadmicyear").append("<option value='0'>YYY</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlacadmicyear").append("<option value='" + obj.CompanyCode + "'>" + obj.acadmicyear + "</option>");
                    });
                },

            });

        }
        function fngetdata() {
            $('#wait').show();

            debugger;

            deleteRow('Table2');
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "' , Division:'" + $('#ddldivision option:selected').text() + "',acadmicyear:'" + $('#ddlacadmicyear option:selected').val() + "'}",
                url: "FeeRefundReport.aspx/GetRefundAmountDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                //deleteRow('Table2');
                                addTableRow('#Table2', msg);
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                                $('#wait').hide();                                                               
                            }
                            else
                            {                                                               
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                                jAlert('Record is not there.', 'Information Message', function (r) {
                                    $('#txtstartdate').focus();

                                });
                            }
                        }
                        else {                            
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
            debugger;
            //            $('#btnaddmobile').css('display', 'inline');
            //            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    debugger;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr style='background-color:#cf09f31f;'>";
                    else
                        tds = "<tr style='background-color:#daf30940;'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5px;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].BatchCode;
                                tds += "</td>";
                                break;

                            case 6:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;

                            case 7:
                                tds += "<td style='width:8px;' align='right' >";
                                tds += msg.d[z].Division;
                                tds += "</td>";
                                break;

                            case 8:
                                tds += "<td style='width:10px;'align='left' >";                                
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;

                            case 9:
                                debugger;
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].TransMode;
                                tds += "</td>";
                                break;
                            case 10:
                                debugger;
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Caste;
                                tds += "</td>";
                                break;

                            case 11:
                                debugger;
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].UserName;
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
                debugger;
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
                            tds += "<td style='font-weight:bold; color:red' colspan='2' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount) + ".00";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;color:red' colspan='2' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount) + ".00";
                            tds += "</td>";
                            break;

                        case 2:
                            tds += "<td style='font-weight:bold;color:red' colspan='1' align='center'>DD&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='font-weight:bold;color:red' colspan='2' align='center'>UPI&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;color:red' colspan='2' align='center'" + (msg.d[msg.d.length - 1].GrandBus) + ".00";//>ONLINE&emsp;&nbsp;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='font-weight:bold;color:red' colspan='3' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee) + ".00";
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
        function ShowmodaldialogueBox() {
            $.ajax({
                type: "POST",
                url: "FeeRefundReport.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=FeeRefundReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#btnview').attr('disabled', 'disabled');                    
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#btnsubmit').attr('disabled', 'disabled');
                }
            });
        }
        function fngetdataexcel() {
            $('#wait').show();
            debugger;            
            window.location = 'FeeRefundReport.aspx?Heading=FeeRefundReport&Name=Fee Refund Report';
            $('#wait').hide();
        }
    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Reports >>Fee Refund Report </span>--%>
    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr>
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
                    Section
                </td>
                <td style="width: 10%;">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    Standard
                </td>
                <td align="left">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
            </tr>

                       <tr>
                <td align="right" class="Label" style="width: 30%;">
                    Division
                </td>
                <td>
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                           <td align="right" class="Label" style="width: 30%;">
                     Acadmic Year
                </td>
                           <td>
                <select id="ddlacadmicyear" style="width: 134px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                                 </td>
            </tr>                                
            <tr>
            
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" style="display:none;" value="Excel" type="button" onclick="fngetdataexcel();"
                        disabled="disabled" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>             
        <table id="Table2" class="data-table" align="center" style="width: 100%;">
            <tr>
                 <td style="width: 5%; color:#2A11CB ; text-align: center;">
                    <b>SR NO</b>
                </td>
                     <td style="width: 8px; color:#2A11CB ; text-align: center;">
                    <b>DATE</b>
                </td>

                   <td style="width: 8%; color:#2A11CB ; text-align: center;">
                    <b>RECEIPT NO</b>
                </td>

                <td style="width: 96px; color:#2A11CB ; text-align: center;">
                    <b>STUDENT CODE</b>
                </td>
                <td style="width: 20%; color:#2A11CB ; text-align: center;">
                    <b>STUDENT NAME</b>
                </td>
                <td style="width: 10px; color:#2A11CB ; text-align: center;">
                    <b>SECTION</b>
                </td>
                <td style="width: 5px; color:#2a11cb ; text-align: center;">
                    <b>STANDARD</b>
                </td>
             <td style="width: 5px; color:#2a11cb ; text-align: center;">
                    <b>DIVISION</b>
                </td>
                 <td style="width: 97px; text-align: center;color:#2A11CB ;">
                    <b>REFUNDED AMOUNT</b>
                </td>                               
                <td style="width: 112px; color:#2A11CB ; text-align: center;">
                    <b>PAYMENT MODE</b>
                </td>                              
                      <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>REASON</b>
                </td>   
                 <td style="width: 74px; color:#2A11CB ; text-align: center;">
                    <b>REFUND BY</b>
                </td>   
            </tr>
        </table>
        <table style="display: none; float: right;" id="Table3">
            <tr>
                <td style="padding-right: 0.5cm; font-weight: bold;" class="Label">
                    TOTAL REFUNDED AMOUNT :-
                </td>
                <td style="padding-right: 2cm; font-weight: bold" class="Label" id="tdrefundamount">
                </td>
            </tr>
        </table>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;  display:none;">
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
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>
</asp:Content>

