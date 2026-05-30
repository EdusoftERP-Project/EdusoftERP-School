<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="PayReport.aspx.cs" Inherits="Reports_PayReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script type="text/javascript" src="../Javascript/jquery.alerts.js"></script>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            fnGetBankName();
            //            
            $('#wait').hide();
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdipodate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#preprimary').hide();
            $('#jrcollege').hide();
            $('#primary').hide();
            $('#total').hide();
            $('#tdcash').empty();
            $('#tdcheque').empty();
            $('#tdtotal').empty();
            $('#secondary').hide();
            $('#kindergarden').hide();
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            $("#txtdipodate")[0].value = fngetDate();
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
            $("#txtdipodate").blur(function () {
                if ($("#txtdipodate")[0].value == "") {
                    jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                        $("#txtdipodate").focus();
                    });
                }
                else {
                    return validateDate($("#txtdipodate")[0].value, $("#txtdipodate"));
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
            deleteRow('Table2');
            $('#btnaddmobile').hide();
            $('#btnaddemail').hide();
            deleteRow('Table3');
            $('#Table2').hide();
            $('#Table3').hide();
            $('#tabletotal').hide();
           // $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
        }
        function ShowmodaldialogueBox() {
            debugger;
            $('#wait').show();
            var data = "";
            var url = "";
            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "YYY") {
                data = "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}";
                url = "PayReport.aspx/ViewFile1";
            }
            else {
            data = "{date:'" + $('#txtdipodate')[0].value + "'}";
                url = "PayReport.aspx/ViewFile";
            }
            $.ajax({
                type: "POST",
                url: url,
                data: data,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=PayReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function () {
                    // alert(msg.d);
                  //  $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }

        function fnGetBankName() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "PayReport.aspx/getbankname",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //                    $("#ddlstaandard").empty();
                    //                   $("#ddlstaandard").append("<option value='0'>--STANDARD--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlbanknames").append("<option value='" + obj.bankname + "'>" + obj.bankname + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }

        function fngetdata() {
            $('#wait').show();

            debugger;

            deleteRow('autocompleteTable');

            $('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "' , Division:'" + $('#ddldivision option:selected').text() + "', Bank:'" + $('#ddlbankname option:selected').text() + "'}",
                url: "PayReport.aspx/GetDailyCollection",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                                    preprimary(1);
                                    primary(2);
                                    secondary(3);
                                    kindergarden(4);
                                    jrcollege(5);
                                    final();
                                    $('#tabletotal').hide();
                                    $('#btnview').prop('disabled', null);
                                   // $('#btndownload').prop('disabled', null);
                                    $('#wait').hide();
                                }
                                else {

                                    addTableRow('#autocompleteTable', msg);
                                    $('#tabletotal').hide();
                                    $('#tdamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee + ".00";
                                    $('#preprimary').hide();
                                    $('#jrcollege').hide();
                                    $('#primary').hide();
                                    $('#secondary').hide();
                                    $('#kindergarden').hide();
                                    $('#total').hide();
                                    // fngetdataofRefund();
                                    //enable download button
                                  //  $('#btndownload').prop('disabled', null);
                                    $('#btnview').prop('disabled', null);
                                    $('#wait').hide();
                                }


                            } else {

                                $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML = "";

                              //  $('#btndownload').attr('disabled', 'disabled');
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

                           // $('#btndownload').attr('disabled', 'disabled');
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
                  //  $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });

        }
        function fngetdataofRefund() {
            debugger;
            deleteRow('Table2');
            $('#Table2').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                url: "PayReport.aspx/GetRefundAmountDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#Table2').show();
                                addTableRow('#Table2', msg);
                                $('#Table3').hide();
                                $('#tdrefundamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee + ".00";
                            }
                            else {
                                $('#Table2').hide();
                                $('#Table3').hide();
                                $('#tdrefundamount')[0].innerHTML = "";
                            }
                        }
                        else {
                            $('#Table2').hide();
                            $('#Table3').hide();
                            $('#tdrefundamount')[0].innerHTML = "";
                        }
                    }
                    else {
                        $('#Table2').hide();
                        $('#Table3').hide();
                        $('#tdrefundamount')[0].innerHTML = "";
                    }
                },
                error: function () {
                    alert('Error occured while getting refund details');
                    $('#Table2').hide();
                    $('#Table3').hide();
                    $('#tdrefundamount')[0].innerHTML = "";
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
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                           
                          
                            case 4:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].institute;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:8px;' align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;
//                            case 8:
//                                debugger;
//                                tds += "<td style='width:8px;'align='left' >";
//                                tds += msg.d[z].Source;
//                                tds += "</td>";
//                                break;
                            //                            case 8: 
                            //                                debugger; 
                            //                                tds += "<td style='width:8px;'align='left' >"; 
                            //                                tds += msg.d[z].Mother_Office_Address; 
                            //                                tds += "</td>"; 
                            //                                break; 

                            //                            case 9: 
                            //                                tds += "<td style='width:5px;' align='right' >"; 
                            //                                tds += msg.d[z].Address; // +".00"; 
                            //                                tds += "</td>"; 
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
//                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].Amount);
//                            tds += "</td>";
//                            break;
//                        case 1:
//                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount);
//                            tds += "</td>";
//                            break;
//                        case 0:
//                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>PayOrder&emsp;&nbsp;" + (msg.d[msg.d.length - 1].totalbounce);
//                            tds += "</td>";
//                            break;

//                        case 3:
//                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>ONLINE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandBus);
//                            tds += "</td>";
//                            break;
                        case 0:
                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>TOTAL&emsp;&nbsp;";
                            tds += "</td>";
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>" + (msg.d[msg.d.length - 1].TotalFee) + ".00";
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


        //        function addTableRowfinal(jQtable, msg) {
        //            debugger;
        //            //            $('#btnaddmobile').css('display', 'inline');
        //            //            $('#btnaddemail').css('display', 'inline');
        //            var table = document.getElementById(jQtable.replace('#', ''));
        //            jQtable = $(jQtable);

        // 
        //            jQtable.each(function () {
        //                debugger;
        //                var $table = $(this);
        //                var n = $('tr:last td', this).length + 1;
        //                var tds;
        //                if (((count) % 2) === 0)
        //                    tds = "<tr class='odd'>";
        //                else
        //                    tds = "<tr class='even'>";
        //                for (var i = 0; i < n; i++) {
        //                    switch (i) {
        //                        case 0:
        //                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>CASH&emsp;&nbsp;" + (msg.d[0].NewAmount);
        //                            tds += "</td>";
        //                            break;
        //                        case 1:
        //                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[0].NEWAmount);
        //                            tds += "</td>";
        //                            break;
        //                        case 2:
        //                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[0].TotalFee);
        //                            tds += "</td>";
        //                            break;
        //                    }
        //                }
        //                tds += '</tr>';
        //                if ($('tbody', this).length > 0) {
        //                    $('tbody', this).append(tds);
        //                }
        //                else {
        //                    $(this).append(tds);
        //                }
        //            });
        //        }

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

        function addTableRowpreprimary(jQtable, msg) {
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
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5px;'align='center'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;


                            case 4:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].institute;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:8px;' align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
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
                        //                        case 0: 
                        //                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].Amount); 
                        //                            tds += "</td>"; 
                        //                            break; 
                        //                        case 1: 
                        //                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount); 
                        //                            tds += "</td>"; 
                        //                            break; 
                        //                        case 0: 
                        //                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>PayOrder&emsp;&nbsp;" + (msg.d[msg.d.length - 1].totalbounce); 
                        //                            tds += "</td>"; 
                        //                            break; 

                        //                        case 3: 
                        //                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>ONLINE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandBus); 
                        //                            tds += "</td>"; 
                        //                            break; 
                        case 0:
                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>TOTAL&emsp;&nbsp;";
                            tds += "</td>";
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>" + (msg.d[msg.d.length - 1].TotalFee) + ".00";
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

        function addTableRowprimary(jQtable, msg) {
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
                                tds += z + 1;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;


                            case 4:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].institute;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:8px;' align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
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
//                        case 0:
//                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].Amount);
//                            tds += "</td>";
//                            break;
//                        case 1:
//                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount);
//                            tds += "</td>";
//                            break;
//                        case 0:
//                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>PayOrder&emsp;&nbsp;" + (msg.d[msg.d.length - 1].totalbounce);
//                            tds += "</td>";
//                            break;

//                        case 3:
//                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>ONLINE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandBus);
//                            tds += "</td>";
//                            break;
                        case 0:
                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>TOTAL&emsp;&nbsp;";
                            tds += "</td>";
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>" + (msg.d[msg.d.length - 1].TotalFee) + ".00";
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


        function addTableRowjrcollege(jQtable, msg) {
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
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5px;'align='center'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;


                            case 4:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].institute;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:8px;' align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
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
//                        case 0:
//                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].Amount);
//                            tds += "</td>";
//                            break;
//                        case 1:
//                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount);
//                            tds += "</td>";
//                            break;
//                        case 0:
//                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>PayOrder&emsp;&nbsp;" + (msg.d[msg.d.length - 1].totalbounce);
//                            tds += "</td>";
//                            break;

//                        case 3:
//                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>ONLINE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandBus);
//                            tds += "</td>";
//                            break;
                        case 0:
                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>TOTAL&emsp;&nbsp;";
                            tds += "</td>";
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>" + (msg.d[msg.d.length - 1].TotalFee) + ".00";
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


        function addTableRowsecondary(jQtable, msg) {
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
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5px;'align='center'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;


                            case 4:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].institute;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:8px;' align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;
                            //                            case 8: 
                            //                                tds += "<td style='width:8px;'align='left' >"; 
                            //                                tds += msg.d[z].Mother_Office_Address; 
                            //                                tds += "</td>"; 
                            //                                break; 
                            //                            case 9: 
                            //                                tds += "<td style='width:5px;' align='right' >"; 
                            //                                tds += msg.d[z].Address; // +".00"; 
                            //                                tds += "</td>"; 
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
//                        case 0:
//                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].Amount);
//                            tds += "</td>";
//                            break;
//                        case 1:
//                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount);
//                            tds += "</td>";
//                            break;
//                        case 0:
//                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>PayOrder&emsp;&nbsp;" + (msg.d[msg.d.length - 1].totalbounce);
//                            tds += "</td>";
//                            break;

//                        case 3:
//                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>ONLINE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandBus);
//                            tds += "</td>";
//                            break;
                        case 0:
                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>TOTAL&emsp;&nbsp;";
                            tds += "</td>";
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>" + (msg.d[msg.d.length - 1].TotalFee) + ".00";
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


        function preprimary(chk) {

            debugger;
            $.ajax({
                type: "POST",
                url: "PayReport.aspx/getpreprimary",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "', Bank:'" + $('#ddlbankname option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#preprimary').show();
                        $('#autocompleteTable').hide();
                        $('#total').show();
                        addTableRowpreprimary('#preprimary', msg);

                        // deleteRow('preprimary');
                    }
                    else {
                        // deleteRow('preprimary');
                        // $('#preprimary').hide();
                    }
                },
                error: function (msg) {
                    deleteRow('preprimary');
                }
            });
        }



        function final() {
            debugger;

            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "' , Division:'" + $('#ddldivision option:selected').text() + "', Bank:'" + $('#ddlbankname option:selected').text() + "'}",
                url: "PayReport.aspx/GetDailyCollection",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        //Assignvalue(msg.d[0]);

                        //                        $('#tdcash')[0].innerHTML = (msg.d[msg.d.length - 1].NewAmount);
                        //                        $('#tdcheque')[0].innerHTML = (msg.d[msg.d.length - 1].NEWAmount);
                        //                        $('#td1')[0].innerHTML = (msg.d[msg.d.length - 1].GrandBus);
                        $('#tdtotal')[0].innerHTML = (msg.d[msg.d.length - 1].TotalFee) + ".00";

                    }
                    else {

                    }
                },
                error: function (msg) {
                    deleteRow('preprimary');
                }
            });
        }

        function primary(chk) {

            $.ajax({
                type: "POST",
                url: "PayReport.aspx/getprimary",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "', Bank:'" + $('#ddlbankname option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#primary').show();
                        $('#total').show();
                        $('#autocompleteTable').hide();
                        addTableRowprimary('#primary', msg);
                        //deleteRow('primary');
                    }
                    else {
                        // $('#primary').hide();
                        //  deleteRow('primary');
                    }
                },
                error: function (msg) {
                    deleteRow('primary');
                }
            });
        }
        function secondary(chk) {

            debugger;
            $.ajax({
                type: "POST",
                url: "PayReport.aspx/getsecondary",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "', Bank:'" + $('#ddlbankname option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#secondary').show();
                        $('#total').show();
                        $('#autocompleteTable').hide();
                        addTableRowsecondary('#secondary', msg);
                        //deleteRow('secondary');
                    }
                    else {
                        // $('#secondary').hide();
                        //   deleteRow('secondary');
                    }
                },
                error: function (msg) {
                    deleteRow('secondary');
                }
            });
        }

        function jrcollege(chk) {

            debugger;
            $.ajax({
                type: "POST",
                //url: "Dailycollection.aspx/getjrcollege",
                url: "PayReport.aspx/getjrcollge",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "', Bank:'" + $('#ddlbankname option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#jrcollege').show();
                        $('#total').show();
                        $('#autocompleteTable').hide();
                        addTableRowjrcollege('#jrcollege', msg);
                        //deleteRow('secondary');
                    }
                    else {
                        // $('#secondary').hide();
                        //deleteRow('jrcollege');
                    }
                },
                error: function (msg) {
                    deleteRow('jrcollege');
                }
            });
        }

        function kindergarden(chk) {

            debugger;
            $.ajax({
                type: "POST",
                url: "PayReport.aspx/getkinder1",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "', Bank:'" + $('#ddlbankname option:selected').text() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#kindergarden').show();
                        $('#autocompleteTable').hide();
                        $('#total').show();
                        addTableRowkindergarden('#kindergarden', msg);
                        //deleteRow('kindergarden');
                    }
                    else {
                        //  $('#kindergarden').hide();
                        //deleteRow('kindergarden');
                    }
                },
                error: function (msg) {
                    deleteRow('kindergarden');
                }
            });
        }


        function addTableRowkindergarden(jQtable, msg) {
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
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5px;'align='center'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;


                            case 4:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].institute;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:8px;' align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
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
//                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].Amount);
//                            tds += "</td>";
//                            break;
//                        case 1:
//                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount);
//                            tds += "</td>";
//                            break;
//                        case 0:
//                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>PayOrder&emsp;&nbsp;" + (msg.d[msg.d.length - 1].totalbounce);
//                            tds += "</td>";
//                            break;

//                        case 3:
//                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>ONLINE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandBus);
//                            tds += "</td>";
//                            break;
                        case 0:
                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>TOTAL&emsp;&nbsp;";
                            tds += "</td>";
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>" + (msg.d[msg.d.length - 1].TotalFee) + ".00";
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
//        function fngetdataexcel() {
//            $('#wait').show();
//            debugger;
//            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
//                window.location = 'Downloadfile1.aspx?Heading=Daily Collection Register&Name=Daily Collection Register For ALL Batches'; // For ALL Batches
//                $('#wait').hide();
//            }
//            else
//                window.location = 'Downloadfile1.aspx?Heading=Daily Collection Register&Name=Daily Collection Register';
//            $('#wait').hide();
//        }

    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Reports >>Pay Reports Register </span>
  <%--  <div   class="header" style="background-color: #060613;padding-left:5%; color: FloralWhite;  text-align: center;" >

  <input type="radio"  value="1" id="rbtnew"  class="inputRadio" checked="checked" onclick="window.open('Dailycollection.aspx','_self');"name="Chknewupdate" />&nbsp;&nbsp;Daily Collection&nbsp;&nbsp;--%>
<%-- <input type="radio" value="2"
                id="rbtexisting" class="inputRadio"  onclick="window.open('Monthly.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; Monthly Collection--%>
<%--
<input type="radio" value="2"
                id="Radio1" class="inputRadio"  onclick="window.open('DailyCollectionAudit.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; Daily Collection Audit 
                <input type="radio" value="2"
                id="Radio2" class="inputRadio"  onclick="window.open('Datewisedailycollection.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; 
        Date wise Daily Collection --%>

        <%-- <input type="radio" value="2"
                id="Radio3" class="inputRadio"  onclick="window.open('Dailyuserwise.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; 
        User wise Daily Collection --%>
       <%-- <input type="radio" value="2" id="Radio4" class="inputRadio"  onclick="window.open('DailyCollectionSectionWise.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; 
        Section wise Daily Collection --%>
     <%-- </div>--%>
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
                 <td class="Label" align="right" style="width: 20%;">
                    Deposite Date&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtdipodate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
            </tr>

            <tr>
                <td align="right" class="Label" style="width: 30%;">
                    Bank Name
                </td>
                <td>
                    <select id="ddlbankname" style="width: 140px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                        <option value="0">OTHER</option>
                        <option value="0">UNITED BANK OF INDIA</option>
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
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                   <%-- <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="fngetdataexcel();"
                        disabled="disabled" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
       <%-- <p style="padding-left: 85px; font-weight: bold;">
            TU/CM/T-II/EX/IN = Tuition/Computer/Term-II/Exam/Installment</p>--%>
        <table id="autocompleteTable" align="center" class="data-table" style="width: 90%;">
             <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                 <td style="width:140px; text-align: center;color:#2A11CB ;">
                    <b>Pay Order No</b>
                </td>
                   <td style="width: 180px; text-align: center;color:#2A11CB ;">
                    <b> Pay Order Date</b>
                </td>
                
                <td style="width: 30%; text-align: center;color:#2A11CB ;">
                    <b>Bank Name</b>
                </td>
                 
              <%--  <td style="width: 5px; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>--%>
              
                <td style="width: 15%; text-align: center;color:#2A11CB ;">
                    <b>Branch</b>
                </td>
                
                 <td style="width: 260px;text-align: center;color:#2A11CB ;">
                    <b>Amount</b>
                </td>
               <%-- <td>
                </td>--%>
              <%--  <td></td>--%>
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
        <table id="Table2" class="data-table" align="center" style="width: 100%; display: none;">
            <tr>
                <td style="width: 5%;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                    <td style="width: 8px;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 25%;color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                    <td style="width: 10px;color:#2A11CB ;">
                    <b>StudentCode</b>
                </td>
                <td style="width: 5px;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
            <td style="width: 10px;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>
                <td style="width: 8%;color:#2A11CB ;">
                    <b>Receipt No</b>
                </td>
                
             <td style="width: 10px;color:#2A11CB ;">
                    <b>Amount</b>
                </td>
                <td style="width: 10px; text-align: center;">
                    <b>Payment Mode</b>
                </td>
                
               
                <%--<td style="width: 10px;">
                   <b> Acadmic Year</b>
                </td>--%>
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
      <table id="kindergarden" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="11" style="background-color: #D6E5F5;">
                    <strong>KINDERGARDEN</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                   <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 25%; text-align: center;color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                  <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>StudenCode</b>
                </td>
                <td style="width: 5px; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>
                <td style="width: 8%; text-align: center;color:#2A11CB ;">
                    <b>Receipt No</b>
                </td>
              
              <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Amount</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Payment Mode</b>
                </td>
             <%--    <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b>Month</b>
                </td>
                 <td style="color:#2A11CB ;width: 5px;" align="center">
                    <b>Term Fee </b>
                </td>--%>
               
            </tr>
        </table>
        <br />
        <table id="preprimary" class="data-table" align="center" style="width: 90%;">
            <tr>
                <td align="center" colspan="10" style="background-color: #D6E5F5;">
                    <strong>PRE-PRIMARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                 <td style="width:140px; text-align: center;color:#2A11CB ;">
                    <b>Pay Order No</b>
                </td>
                   <td style="width: 180px; text-align: center;color:#2A11CB ;">
                    <b> Pay Order Date</b>
                </td>
                
                <td style="width: 30%; text-align: center;color:#2A11CB ;">
                    <b>Bank Name</b>
                </td>
                 
              <%--  <td style="width: 5px; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>--%>
              
                <td style="width: 15%; text-align: center;color:#2A11CB ;">
                    <b>Branch</b>
                </td>
                
                 <td style="width: 260px;text-align: center;color:#2A11CB ;">
                    <b>Amount</b>
                </td>
               <%-- <td>
                </td>--%>
              <%--  <td></td>--%>
            </tr>
        </table>
        <br />
        <table id="primary" class="data-table" align="center" style="width: 90%;">
            <tr>
                <td align="center" colspan="11" style="background-color: #D6E5F5;">
                    <strong>PRIMARY</strong>
                </td>
            </tr>
          <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                 <td style="width:140px; text-align: center;color:#2A11CB ;">
                    <b>Pay Order No</b>
                </td>
                   <td style="width: 180px; text-align: center;color:#2A11CB ;">
                    <b> Pay Order Date</b>
                </td>
                
                <td style="width: 30%; text-align: center;color:#2A11CB ;">
                    <b>Bank Name</b>
                </td>
                 
              <%--  <td style="width: 5px; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>--%>
              
                <td style="width: 15%; text-align: center;color:#2A11CB ;">
                    <b>Branch</b>
                </td>
                
                 <td style="width: 260px;text-align: center;color:#2A11CB ;">
                    <b>Amount</b>
                </td>
               <%-- <td>
                </td>--%>
              <%--  <td></td>--%>
            </tr>
        </table>
                <br />
        <table id="secondary" class="data-table" align="center" style="width: 90%;">
            <tr>
                <td align="center" colspan="11" style="background-color: #D6E5F5;">
                    <strong>SECONDARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                 <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Pay Order No</b>
                </td>
                   <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b> Pay Order Date</b>
                </td>
                
                <td style="width: 25%; text-align: center;color:#2A11CB ;">
                    <b>Bank Name</b>
                </td>
                 
              <%--  <td style="width: 5px; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>--%>
              
                <td style="width: 8%; text-align: center;color:#2A11CB ;">
                    <b>Branch</b>
                </td>
                
                 <td style="width: 10px;text-align: center;color:#2A11CB ;">
                    <b>Amount</b>
                </td>
              <%--  <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Payment Mode</b>
                </td>--%>
              <%--    <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b>Month</b>
                </td>
                 <td style="color:#2A11CB ;width: 5px;" align="center">
                    <b>Term Fee </b>
                </td>--%>
            
                <%--<td style="width: 10px;">
                   <b> Acadmic Year</b>
                </td>--%>
            </tr>
        </table>

          <table id="jrcollege" class="data-table" align="center" style="width: 90%;">
            <tr>
                <td align="center" colspan="11" style="background-color: #D6E5F5;">
                    <strong>JRCOLLEGE</strong>
                </td>
            </tr>
           <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                 <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Pay Order No</b>
                </td>
                   <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b> Pay Order Date</b>
                </td>
                
                <td style="width: 25%; text-align: center;color:#2A11CB ;">
                    <b>Bank Name</b>
                </td>
                 
              <%--  <td style="width: 5px; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>--%>
              
                <td style="width: 8%; text-align: center;color:#2A11CB ;">
                    <b>Branch</b>
                </td>
                
                 <td style="width: 10px;text-align: center;color:#2A11CB ;">
                    <b>Amount</b>
                </td>
              <%--  <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Payment Mode</b>
                </td>--%>
              <%--    <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b>Month</b>
                </td>
                 <td style="color:#2A11CB ;width: 5px;" align="center">
                    <b>Term Fee </b>
                </td>--%>
            
                <%--<td style="width: 10px;">
                   <b> Acadmic Year</b>
                </td>--%>
            </tr>
        </table>

         <table id="total" class="data-table" align="center" style="width: 90%;">
           <tr>
                <td align="center" colspan="6" style="background-color: #D6E5F5;">
                    <strong>TOTAL</strong>
                </td>
            </tr>
     <tr>
      <%--<td colspan="1" align="right" style='font-weight:bold;'>CASH</td><td colspan="2" id="tdcash" align="left"  style='font-weight:bold;'></td>
      <td colspan="1" align="right" style='font-weight:bold;'>CHEQUE</td><td colspan="2" id="tdcheque" align="left"  style='font-weight:bold;'></td>
      <td colspan="1" align="right" style='font-weight:bold;'>ONLINE</td><td colspan="2" id="td1" align="left"  style='font-weight:bold;'></td>--%>
      <td colspan="5" align="right" style='font-weight:bold;'>TOTAL</td><td colspan="1" id="tdtotal" align="left" style='font-weight:bold;'></td>
      </tr>
        </table>

             
    </div>
       <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>