<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="DailyCollectionAudit.aspx.cs" Inherits="Reports_DailyCollectionAudit" %>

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
            $('#primary').show();
            $('#total').hide();
            $('#tdcash').empty();
            $('#tdcheque').empty();
            $('#tdtotal').empty();
            $('#autocompleteTable').hide();
            $('#secondary').hide();
            $('#kindergarden').hide();
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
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
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
        }
        function ShowmodaldialogueBox() {
            $('#wait').show();
            debugger;
          
            $.ajax({
                type: "POST",
                url: "DailyCollectionAudit.aspx/ViewFile",
              
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=DailyCollectionAudit.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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
            $('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "' , Division:'" + $('#ddldivision option:selected').text() + "'}",
                url: "DailyCollectionAudit.aspx/GetDailyCollection",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                                    addTableRowpreprimary('#primary', msg);
//                                    preprimary(1);
//                                    primary(2);
//                                    secondary(3);
//                                    kindergarden();
//                                    final();
                                    $('#tabletotal').hide();
                                    $('#btnview').prop('disabled', null);
                                    $('#btndownload').prop('disabled', null);
                                    $('#wait').hide();
                                }
                                else {

                                    addTableRowpreprimary('#primary', msg);
//                                    $('#tabletotal').hide();
//                                    $('#tdamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee + ".00";
//                                    $('#preprimary').hide();
//                                    $('#primary').show();
//                                    $('#secondary').hide();
//                                    $('#kindergarden').hide();
//                                    $('#total').hide();
                                    // fngetdataofRefund();
                                    //enable download button
                                    $('#btndownload').prop('disabled', null);
                                    $('#btnview').prop('disabled', null);
                                    $('#wait').hide();
                                }


                            } else {

                                $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML = "";

                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                                jAlert('Record is not there..', 'Information Message', function (r) {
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
        function fngetdataofRefund() {
            deleteRow('Table2');
            $('#Table2').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                url: "Dailycollection.aspx/GetRefundAmountDetails",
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
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5px;' align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10px;'align='left' >";
                                if (msg.d[z].Remarks == "Admission")
                                    tds += msg.d[z].Destination + "-" + msg.d[z].Remarks;
                                else
                                    tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;

                            case 8:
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
                        case 0:
                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount);
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='10' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee);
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
                                tds += "<td style='width:5px;'align='center'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5px;' align='left' >";
                                tds += msg.d[z].strClass; 
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].Acadmicyear;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10px;'align='left' >";
                                if (msg.d[z].Remarks == "Admission")
                                    tds += msg.d[z].Destination + "-" + msg.d[z].Remarks;
                                else
                                    tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
//                            case 8:
//                                tds += "<td style='width:8px;'align='left' >";
//                                tds += msg.d[z].Source;
//                                tds += "</td>";
//                                break;


                            case 8:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].AdmissionFee;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].monthfee;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].TermFee1;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].TermFee2;
                                tds += "</td>";
                                break;
                         
//                            case 13:
//                                tds += "<td style='width:8px;'align='left' >";
//                                tds += msg.d[z].bookfees;
//                                tds += "</td>";
//                                break;
//                            case 14:
//                                tds += "<td style='width:8px;'align='left' >";
//                                tds += msg.d[z].ExamFee;
//                                tds += "</td>";
//                                break;
//                            case 15:
//                                tds += "<td style='width:8px;'align='left' >";
//                                tds += msg.d[z].ITFee;
//                                tds += "</td>";
//                                break;
                            case 12:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].schoolactivity;
                                tds += "</td>";
                                break;
//                            case 14:
//                                tds += "<td style='width:8px;'align='left' >";
//                                tds += msg.d[z].DiscountFee;
//                                tds += "</td>";
//                                break;
                            case 13:
                                tds += "<td style='width:8px;' align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:8px;' align='right' >";
                                tds += msg.d[z].Source;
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
                            tds += "<td style='font-weight:bold;' colspan='8' align='center'>TOTAL&emsp;&nbsp";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='1' align='left'>" + (msg.d[msg.d.length - 1].Total_Month_Fee);
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='1' align='left'>" + (msg.d[msg.d.length - 1].GrandTuition); 
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='font-weight:bold;' colspan='1' align='left'>" + (msg.d[msg.d.length - 1].GrandTermI); 
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='left'>" + (msg.d[msg.d.length - 1].GrandTermII); 
                            tds += "</td>";
                            break;
                        //                        case 5: 
                        //                            tds += "<td style='font-weight:bold;' colspan='1' align='left'>" + (msg.d[msg.d.length - 1].Grandbookfees); 
                        //                            tds += "</td>"; 
                        //                            break; 
                        //                        case 6: 
                        //                            tds += "<td style='font-weight:bold;' colspan='1' align='left'>" + (msg.d[msg.d.length - 1].GrandBus); 
                        //                            tds += "</td>"; 
                        //                            break; 
                        //                        case 7: 
                        //                            tds += "<td style='font-weight:bold;' colspan='1' align='left'>" + (msg.d[msg.d.length - 1].GrandComputer); 
                        //                            tds += "</td>"; 
                        //                            break; 
                        case 5:
                            tds += "<td style='font-weight:bold;' colspan='1' align='left'>" + (msg.d[msg.d.length - 1].GrandSchoolfund);
                            tds += "</td>";
                            break;
                        //                        case 6: 
                        //                            tds += "<td style='font-weight:bold;' colspan='1' align='left'>" + (msg.d[msg.d.length - 1].GrandDiscount); 
                        //                            tds += "</td>"; 
                        //                            break; 
                        case 6:
                            tds += "<td style='font-weight:bold;' colspan='1' align='left'>" + (msg.d[msg.d.length - 1].GrandTotalPaidFee);
                            tds += "</td>";
                            break;
                        //                        case 7: 
                        //                            tds += "<td style='width:8px;' align='left' >"; 
                        //                            tds += msg.d[z].Source; 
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
                    debugger;
                    switch (i) {
                        case 0:
                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='5' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount);
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='8' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee);
                            tds += "</td>";
                            break;
//                        case 3:
//                            tds += "<td style='font-weight:bold;' colspan='7' align='center'>TOTAL PAID&nbsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandPaid);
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
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5px;' align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break; 
                            case 3:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].Acadmicyear;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10px;'align='left' >";
                                if (msg.d[z].Remarks == "Admission")
                                    tds += msg.d[z].Destination + "-" + msg.d[z].Remarks;
                                else
                                    tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 9:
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
                        case 0:
                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount);
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='11' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee);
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
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5px;' align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break; 
                            case 3:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].Acadmicyear;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:9px;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10px;'align='left' >";
                                if (msg.d[z].Remarks == "Admission")
                                    tds += msg.d[z].Destination + "-" + msg.d[z].Remarks;
                                else
                                    tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 9:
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
                        case 0:
                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount);
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='11' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee);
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
                url: "Dailycollection.aspx/getpreprimary",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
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
                        deleteRow('preprimary');
                        $('#preprimary').hide();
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
                url: "Dailycollection.aspx/GetDailyCollection",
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

        function primary(chk) {
            $.ajax({
                type: "POST",
                url: "Dailycollection.aspx/getprimary",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#primary').show();
                        $('#total').show();
                        $('#autocompleteTable').hide();
                        addTableRowpreprimary('#primary', msg);
                        //deleteRow('primary');
                    }
                    else {
                        $('#primary').show();
                        deleteRow('primary');
                    }
                },
                error: function (msg) {
                    deleteRow('primary');
                }
            });
        }
        function secondary(chk) {
            $.ajax({
                type: "POST",
                url: "Dailycollection.aspx/getsecondary",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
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
                        $('#secondary').hide();
                        deleteRow('secondary');
                    }
                },
                error: function (msg) {
                    deleteRow('secondary');
                }
            });
        }
        function kindergarden(chk) {
            $.ajax({
                type: "POST",
                url: "Dailycollection.aspx/getkinder",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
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
                        $('#kindergarden').hide();
                        deleteRow('kindergarden');
                    }
                },
                error: function (msg) {
                    deleteRow('kindergarden');
                }
            });
        }


        function addTableRowkindergarden(jQtable, msg) {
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
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5px;' align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>"; 
                                break;
                            case 3:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10px;'align='left' >";
                                tds += msg.d[z].Acadmicyear;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10px;'align='left' >";
                                if (msg.d[z].Remarks == "Admission")
                                    tds += msg.d[z].Destination + "-" + msg.d[z].Remarks;
                                else
                                    tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:8px;'align='left' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 9:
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
                        case 0:
                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount);
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='3' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount);
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='11' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee);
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
        function DownloadExcel() {
            $('#wait').show();
            debugger;
            window.location = 'Downloadfile.aspx?Heading=Daily Collection Register Audit&Name=Daily Collection Register Audit';
            $('#wait').hide();
        }

    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> Daily Collection Audit </span>
     <div class="header" style="background-color: #060613; color: FloralWhite; padding-left: 5%;">

      <input type="radio" value="2" id="Radio4" class="inputRadio"    onclick="window.open('DailyCollectionSectionWise.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; 
        Receipt Wise Daily Collection 
  <input type="radio" value="1" id="rbtnew"  class="inputRadio"  onclick="window.open('Dailycollection.aspx','_self');"name="Chknewupdate" />&nbsp;&nbsp;Daily Collection&nbsp;&nbsp;
  <input type="radio" value="2"
                id="rbtexisting" class="inputRadio"  onclick="window.open('Monthly.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; Monthly Collection

<input type="radio" value="2"
                id="Radio1" class="inputRadio" checked="checked" onclick="window.open('DailyCollectionAudit.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; Daily Collection Audit 
                <input type="radio" value="2"
                id="Radio2" class="inputRadio"  onclick="window.open('Datewisedailycollection.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; Date Wise Daily Collection 
 
  <input type="radio" value="2"
                id="Radio3" class="inputRadio"  onclick="window.open('Dailyuserwise.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; User Wise Daily Collection 

 </div>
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
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    Standard
                </td>
                <td align="left">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 30%;">
                    Division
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
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                 <input class="button" id="Button1" value="Download File" type="button" 
                        onclick="DownloadExcel();" style="display:none"/>
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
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
                <td style="width: 5%; text-align: center;">
                    <b>Sr No</b>
                </td>
                <td style="width:20%; text-align: center;">
                    <b>Student Name</b>
                </td>
                <td style="width:7%; text-align: center;">
                    <b>Roll No</b>
                </td>
                <td style="width: 10px; text-align: center;">
                    <b>Standard</b>
                </td>
                <td style="width: 10px; text-align: left;">
                    <b>Year</b>
                </td>
                <td style="width: 8%; text-align: center;">
                    <b>Receipt No</b>
                </td>
                <td style="width: 10px; text-align: center;">
                    <b>Fee Type</b>
                </td>
                <td style="width: 8px; text-align: center;">
                    <b>Date</b>
                </td>
                <td style="width: 10px; text-align: center;">
                    <b>Payment Mode</b>
                </td>
                <td style="width: 10px; text-align: center;">
                    <b>Amount</b>
                </td>
                <%--<td style="width: 10px;">
                    <b>Acadmic Year</b>
                </td>--%>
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
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 22%;">
                    <b>Student Name</b>
                </td>
                <td style="width: 8px;">
                    <b>Roll No</b>
                </td>
                <td style="width: 9px;">
                    <b>Standard</b>
                </td>
                <td style="width: 10px; text-align: left;">
                    <b>Year</b>
                </td>
                <td style="width: 8%;">
                    <b>Receipt No</b>
                </td>
                <td style="width: 10px;">
                    <b>Fee Type</b>
                </td>
                <td style="width: 8px;">
                    <b>Date</b>
                </td>
                <td style="width: 10px; text-align: center;">
                    <b>Payment Mode</b>
                </td>
                <td style="width: 10px;">
                    <b>Amount</b>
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
                <td align="center" colspan="10" style="background-color: #D6E5F5;">
                    <strong>KINDERGARDEN</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                <td style="width: 23%; text-align: center;color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                <td style="width: 5px; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Standard</b>
                </td>
                <td style="width: 10px; text-align: left;color:#2A11CB ;">
                    <b>Year</b>
                </td>
                <td style="width: 8%; text-align: center;color:#2A11CB ;">
                    <b>Receipt No</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>
                <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Payment Mode</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Amount</b>
                </td>
            </tr>
        </table>
        <br />
        <table id="preprimary" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="10" style="background-color: #D6E5F5;">
                    <strong>PRE-PRIMARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                <td style="width: 22%; text-align: center;color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                <td style="width: 5px; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Standard</b>
                </td>
                <td style="width: 10px; text-align: left;color:#2A11CB ;">
                    <b>Year</b>
                </td>
                <td style="width: 8%; text-align: center;color:#2A11CB ;">
                    <b>Receipt No</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>
                <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Payment Mode</b>
                </td>
                <td style="width: 10px;text-align: center;color:#2A11CB ;">
                    <b>Amount</b>
                </td>
                <%--<td style="width: 10px;">
                   <b> Acadmic Year</b>
                </td>--%>
            </tr>
        </table>
        <br />
        <table id="primary" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="16" style="background-color: #D6E5F5;">
                   <%-- <strong>PRIMARY</strong>--%>
                    </td>
            </tr>
            <tr>              
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                <td style="width: 22%; text-align: center;color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                  <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Standard</b>
                </td>
                <td style="width: 7px; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
              
                <td style="width: 10px; text-align: left;color:#2A11CB ;">
                    <b>Year</b>
                </td>
                <td style="width: 8%; text-align: center;color:#2A11CB ;">
                    <b>Receipt No</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>
                <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                <b>Admission</b>
                </td>
                 <td style="width: 10px; text-align: center;color:#2A11CB ;">
                <b>Month </b>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                <b>Term I</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                <b>Term II</b>
                </td>
               
                </td>
                <%--<td style="width: 10px; text-align: center;">
                <b>Book</b>
                </td>
                <td style="width: 10px; text-align: center;">
                <b>Form Fee</b>
                </td>
                <td style="width: 10px; text-align: center;">
                <b>Computer Fee</b>
                </td>--%>
                <td style="width: 7px; text-align: center;color:#2A11CB ;">
                <b>Stationary</b>
                </td>
                <%-- <td style="width: 10px; text-align: center;">
                <b>Discount</b>
                </td>--%>
                <td style="width: 9px; text-align: center;color:#2A11CB ;">
                    <b>Total</b>
                </td>
                 <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Payment Mode</b>
                </td><%--
                <td style="width: 10px; text-align: center;">
                    <b>Paid Fee</b>
                </td>--%>
            </tr>
        </table>
                <br />
        <table id="secondary" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="10" style="background-color: #D6E5F5;">
                    <strong>SECONDARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                <td style="width: 22%; text-align: center;color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                <td style="width:7%; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Standard</b>
                </td>
                <td style="width: 10px; text-align: left;color:#2A11CB ;">
                    <b>Year</b>
                </td>
                <td style="width: 8%; text-align: center;color:#2A11CB ;">
                    <b>Receipt No</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>
                <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Payment Mode</b>
                </td>
                <td style="width: 10px; text-align: center;color:#2A11CB ;" >
                    <b>Amount</b>
                </td>
            </tr>
        </table>

         <table id="total" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="14" style="background-color: #D6E5F5;">
                    <strong>TOTAL</strong>
                </td>
            </tr>
<%--      <tr>
      <td colspan="1" align="right" style='font-weight:bold;'>CASH</td><td colspan="2" id="tdcash" align="left"  style='font-weight:bold;'></td>
      <td colspan="1" align="right" style='font-weight:bold;'>CHEQUE</td><td colspan="2" id="tdcheque" align="left"  style='font-weight:bold;'></td>
      <td colspan="1" align="right" style='font-weight:bold;'>TOTAL</td><td colspan="2" id="tdtotal" align="left" style='font-weight:bold;'></td>
      </tr>--%>
        </table>




                
    </div>

    <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>

