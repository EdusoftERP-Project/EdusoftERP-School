<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Dailycollection.aspx.cs" Inherits="Reports_Dailycollection" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
            //MOTI            
            $('#misc').hide();
            //END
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
            var data = "";
            var url = "";
            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                data = "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}";
                url = "Dailycollection.aspx/ViewFile1";
            }
            else {
                data = "{}";
                   url="Dailycollection.aspx/ViewFile";
            }
            $.ajax({
                type: "POST",
                url: url,
                data:data,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=DailyCollectionReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "' , Division:'" + $('#ddldivision option:selected').text() + "',Paymentmode:'" + $('#ddlPaymentmode option:selected').val()  + "'}",
                url: "Dailycollection.aspx/GetDailyCollection",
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
                                    GetMISC();
                                    final();
                                    $('#tabletotal').hide();
                                    $('#btnview').prop('disabled', null);
                                    $('#btndownload').prop('disabled', null);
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
        function fngetdataofRefund() {
            debugger;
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:6%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:20%;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;' align='center' >";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10%;'align='left' >";
                                if (msg.d[z].Remarks == "Admission")
                                    tds += msg.d[z].Destination + "-" + msg.d[z].Remarks;
                                else
                                    tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;

                            case 8:
                                tds += "<td style='width:10%;' align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;
                            case 9:
                                debugger;
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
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
                        case 0:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount) + ".00";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount) + ".00";
                            tds += "</td>";
                            break;
                        
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>DD&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>UPI&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>ONLINE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandBus) + ".00";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee) + ".00";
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:6%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10px;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            //case 5:
                            //    tds += "<td style='width:5%;' align='center' >";
                            //    tds += msg.d[z].GRNumber;
                            //    tds += "</td>";
                            //    break;
                            case 6:
                                tds += "<td style='width:10%;'align='left' >";
                                if (msg.d[z].Remarks == "Admission")
                                    tds += msg.d[z].Destination + "-" + msg.d[z].Remarks;
                                else
                                    tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                           
                            case 7:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:10%;' align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;
                         
                            case 9:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Source;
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount) + ".00";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount) + ".00";
                            tds += "</td>";
                            break;
                        
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>DD&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>UPI&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>ONLINE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandBus) + ".00";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee) + ".00";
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:6%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10px;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            //case 5:
                            //    tds += "<td style='width:5%;' align='center' >";
                            //    tds += msg.d[z].GRNumber;
                            //    tds += "</td>";
                            //    break;
                            case 6:
                                tds += "<td style='width:10%;'align='left' >";
                                if (msg.d[z].Remarks == "Admission")
                                    tds += msg.d[z].Destination + "-" + msg.d[z].Remarks;
                                else
                                    tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;

                            case 7:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:10%;' align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;
                            
                            case 9:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Source;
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount) + ".00";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount) + ".00";
                            tds += "</td>";
                            break;
                        
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>DD&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>UPI&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>ONLINE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandBus) + ".00";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee) + ".00";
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:6%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10px;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            //case 5:
                            //    tds += "<td style='width:5%;' align='center' >";
                            //    tds += msg.d[z].GRNumber;
                            //    tds += "</td>";
                            //    break;
                            case 6:
                                tds += "<td style='width:10%;'align='left' >";
                                if (msg.d[z].Remarks == "Admission")
                                    tds += msg.d[z].Destination + "-" + msg.d[z].Remarks;
                                else
                                    tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                          
                            case 7:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;

                            case 8:
                                tds += "<td style='width:10%;' align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Source;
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount) + ".00";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount) + ".00";
                            tds += "</td>";
                            break;
                        
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>DD&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>UPI&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>ONLINE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandBus) + ".00";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee) + ".00";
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:6%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10px;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            //case 5:
                            //    tds += "<td style='width:5%;' align='center' >";
                            //    tds += msg.d[z].GRNumber;
                            //    tds += "</td>";
                            //    break;
                            case 6:
                                tds += "<td style='width:10%;'align='left' >";
                                if (msg.d[z].Remarks == "Admission")
                                    tds += msg.d[z].Destination + "-" + msg.d[z].Remarks;
                                else
                                    tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                   
                            case 7:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;

                            case 8:
                                tds += "<td style='width:10%;' align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Source;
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
                        case 0:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount) + ".00";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount) + ".00";
                            tds += "</td>";
                            break;
                        
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>DD&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>UPI&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>ONLINE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandBus) + ".00";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee) + ".00";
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
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',Paymentmode:'" + $('#ddlPaymentmode option:selected').val() + "'}",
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
                url: "Dailycollection.aspx/GetDailyCollection",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "' , Division:'" + $('#ddldivision option:selected').text() + "',Paymentmode:'" + $('#ddlPaymentmode option:selected').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        //Assignvalue(msg.d[0]);
                        
                        $('#tdcash')[0].innerHTML = (msg.d[msg.d.length - 1].NewAmount) + ".00";

                        $('#tdcheque')[0].innerHTML = (msg.d[msg.d.length - 1].NEWAmount) + ".00";
                        $('#td1')[0].innerHTML = (msg.d[msg.d.length - 1].GrandBus) + ".00";
                        $('#td2')[0].innerHTML = (msg.d[msg.d.length - 1].GrandExam) + ".00";
                        $('#td3')[0].innerHTML = (msg.d[msg.d.length - 1].GrandDance) + ".00";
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
        function GetMISC() {
            debugger;

            $.ajax({
                type: "POST",
                url: "Dailycollection.aspx/getMISC",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        deleteRow('misc');
                        addTableRowmisc('#misc', msg);
                        $('#autocompleteTable').hide();
                        $('#misc').show();                       
                    }
                    else {

                    }
                },
                error: function (msg) {
                    deleteRow('preprimary');
                }
            });
        }
        function addTableRowmisc(jQtable, msg) {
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10px;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                                debugger;
                            case 3:
                                tds += "<td style='width:20%;' align='left' >";                               
                                tds += msg.d[z].Name;                               
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:15%;'align='left' >";                                
                                tds += msg.d[z].strClass;                                                      
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            //case 5:
                            //    tds += "<td style='width:5%;' align='center' >";
                            //    tds += msg.d[z].GRNumber;
                            //    tds += "</td>";
                            //    break;
                            case 6:
                                tds += "<td style='width:10%;'align='left' >";
                                if (msg.d[z].Remarks == "Admission")
                                    tds += msg.d[z].Destination + "-" + msg.d[z].Remarks;
                                else
                                    tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;

                            case 7:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;

                            case 8:
                                tds += "<td style='width:10%;' align='right' >";
                                tds += msg.d[z].PaidFee + ".00";
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:10%;'align='left' >";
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount) + ".00";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount) + ".00";
                            tds += "</td>";
                            break;

                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>DD&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>UPI&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>ONLINE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandBus) + ".00";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee) + ".00";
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

        function primary(chk) {
   
            $.ajax({
                type: "POST",
                url: "Dailycollection.aspx/getprimary",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',Paymentmode:'" + $('#ddlPaymentmode option:selected').val() + "'}",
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
                url: "Dailycollection.aspx/getsecondary",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',Paymentmode:'" + $('#ddlPaymentmode option:selected').val()  + "'}",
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
                url: "Dailycollection.aspx/getjrcollge",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',Paymentmode:'" + $('#ddlPaymentmode option:selected').val() + "'}",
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
                url: "Dailycollection.aspx/getkinder",
                data: "{batchcode:'" + chk + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',Paymentmode:'" + $('#ddlPaymentmode option:selected').val() + "'}",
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10px;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;' align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;' align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                         
                            case 6:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:10%;'align='left' >";
                                if (msg.d[z].Remarks == "Admission")
                                    tds += msg.d[z].Destination + "-" + msg.d[z].Remarks;
                                else
                                    tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                         
                            case 8:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Mother_Office_Address;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:10%;' align='right' >";
                                tds += msg.d[z].Address; // +".00";
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:10%;' align='right' >";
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NewAmount) + ".00";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].NEWAmount) + ".00";
                            tds += "</td>";
                            break;
                        
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>DD&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>UPI&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>ONLINE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandBus) + ".00";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFee) + ".00";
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
        function fngetdataexcel() {
            $('#wait').show();
            debugger;

            var User = '<%=Session["UserName"]%>';
            if (User == "") {
                debugger;
                window.location = '../frmlogin.aspx';
            }
            else {
                if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                    window.location = 'Dailycollection.aspx?Heading=Daily Collection Register&Name=Daily Collection Register For ALL Batches'; // For ALL Batches
                    $('#wait').hide();
                }
                else
                    window.location = 'Dailycollection.aspx?Heading=Daily Collection Register&Name=Daily Collection Register';
                $('#wait').hide();
            }
        }

    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Reports >>  Section Wise Daily Collection Report </span>--%>
<%--    <div   class="header" style="background-color: #060613;padding-left:5%; color: FloralWhite;" >
       <input type="radio" value="2" id="Radio4" class="inputRadio"  onclick="window.open('DailyCollectionSectionWise.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; 
        Receipt Wise Daily Collection 
  <input type="radio"  value="1" id="rbtnew"  class="inputRadio" checked="checked" onclick="window.open('Dailycollection.aspx','_self');"name="Chknewupdate" />&nbsp;&nbsp;Daily Collection&nbsp;&nbsp;
 <input type="radio" value="2"
                id="rbtexisting" class="inputRadio"  onclick="window.open('Monthly.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; Monthly Collection

<input type="radio" value="2"
                id="Radio1" class="inputRadio"  onclick="window.open('DailyCollectionAudit.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; Daily Collection Audit 
                <input type="radio" value="2"
                id="Radio2" class="inputRadio"  onclick="window.open('Datewisedailycollection.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; 
        Date Wise Daily Collection 

         <input type="radio" value="2"
                id="Radio3" class="inputRadio"  onclick="window.open('Dailyuserwise.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; 
        User wise Daily Collection 
     
        </div>--%>

               <div   class="header" style="padding-left:1%; color: FloralWhite;" >
    <center> 
       <input type="radio" value="2" id="Radio4" class="inputRadio"    onclick="window.open('DailyCollectionSectionWise.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; 
        Daily Collection 
          &nbsp;&nbsp;
   <input type="radio" value="2" id="Radio3" class="inputRadio"   onclick="window.open('Dailyuserwise.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; 
        User Wise Daily Collection &nbsp;&nbsp;
         <input type="radio"  value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="window.open('Dailycollection.aspx','_self');"name="Chknewupdate" />&nbsp;&nbsp;
   Section Wise Daily Collection
        </center>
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
                 <td align="right" class="Label" style="width: 30%; display:none;">
                   Mode of Payment
                </td>
                <td>
                    <select id="ddlPaymentmode" style="width: 140px; display:none;" class="form-control input-sm">
                        <option value="0">YYY</option>
                         <option value="1">CASH</option>
                          <option value="2">CHEQUE</option>
                           <option value="3">ONLINE</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
               
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="fngetdataexcel();"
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
       <%-- <p style="padding-left: 85px; font-weight: bold;">
            TU/CM/T-II/EX/IN = Tuition/Computer/Term-II/Exam/Installment</p>--%>
        <table id="autocompleteTable" align="center" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                  <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Student Code</b>
                </td>
                <td style="width: 20%; text-align: center;color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                   <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Standard/Div</b>
                </td>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
               <%-- <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>GR No</b>
                </td>--%>
                    <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Receipt No</b>
                </td>
                
                  <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Amount</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Payment Mode</b>
                </td>
              <%--     <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Month</b>
                </td>
                 <td style="color:#2A11CB ;width: 5px;" align="center">
                    <b>Term Fee </b>
                </td>--%>
            
                
                 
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
                <td style="width: 5%;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                     <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Student Code</b>
                </td>
                <td style="width: 25%;color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                    <td style="width: 10px;color:#2A11CB ;">
                    <b>Standard/Div</b>
                </td>
                <td style="width: 5px;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
            <%-- <td style="width: 5px;color:#2A11CB ;">
                    <b>GR No</b>
                </td>--%>
                <td style="width: 8%;color:#2A11CB ;">
                    <b>Receipt No</b>
                </td>
                <td style="width: 10px;color:#2A11CB ;">
                    <b>Fee Type</b>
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
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9; display:none;">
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
                   <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Student Code</b>
                </td>
                <td style="width: 25%; text-align: center;color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                  <td style="width: 10px; text-align: center;color:#2A11CB ;">
                    <b>Standard/Div</b>
                </td>
                <td style="width: 5px; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
               <%-- <td style="width: 5px; text-align: center;color:#2A11CB ;">
                    <b>GR No</b>
                </td>--%>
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
        <table id="preprimary" class="data-table" align="center" style="width: 100%; margin-top: -30px">
            <tr>
                <td align="center" colspan="11" style="background-color: #D6E5F5;">
                    <strong>PRE-PRIMARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                   <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Student Code</b>
                </td>
                <td style="width: 20%; text-align: left;color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                  <td style="width: 15%; text-align: left;color:#2A11CB ;">
                    <b>Standard/Div</b>
                </td>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
                <%--<td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>GR No</b>
                </td>--%>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>
              
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Receipt No</b>
                </td>
                
                 <td style="width: 10%;text-align: center;color:#2A11CB ;">
                    <b>Amount</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Payment Mode</b>
                </td>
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
        <br />
        <table id="primary" class="data-table" align="center" style="width: 100%;margin-top: -19px">
            <tr>
                <td align="center" colspan="11" style="background-color: #D6E5F5;">
                    <strong>PRIMARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                      <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Student Code</b>
                </td>
                <td style="width: 20%; text-align: left;color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                    <td style="width: 15%; text-align: left;color:#2A11CB ;">
                    <b>Standard/Div</b>
                </td>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
               <%-- <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>GR No</b>
                </td>--%>
                 <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Receipt No</b>
                </td>
           
          
              <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Amount</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Payment Mode</b>
                </td>
              <%--       <td style="color:#2A11CB ;width: 8px; text-align: center;">
                    <b>Month</b>
                </td>
                 <td style="color:#2A11CB ;width: 5px;" align="center">
                    <b>Term Fee </b>
                </td>--%>
            
            </tr>
        </table>
                <br />
        <table id="misc" class="data-table" align="center" style="width: 100%;margin-top: -19px">           
            <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                      <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Student Code</b>
                </td>
                <td style="width: 20%; text-align: left;color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                    <td style="width: 15%; text-align: left;color:#2A11CB ;">
                    <b>Standard/Div</b>
                </td>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
               <%-- <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>GR No</b>
                </td>--%>
                 <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Receipt No</b>
                </td>
           
          
              <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Amount</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Payment Mode</b>
                </td>
              <%--       <td style="color:#2A11CB ;width: 8px; text-align: center;">
                    <b>Month</b>
                </td>
                 <td style="color:#2A11CB ;width: 5px;" align="center">
                    <b>Term Fee </b>
                </td>--%>
            
            </tr>
        </table>
                <br />
        <table id="secondary" class="data-table" align="center" style="width: 100%;margin-top: -19px">
            <tr>
                <td align="center" colspan="11" style="background-color: #D6E5F5;">
                    <strong>SECONDARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                 <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Student Code</b>
                </td>
                <td style="width: 20%; text-align: left;color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                      <td style="width: 15%; text-align: left;color:#2A11CB ;">
                    <b>Standard/Div</b>
                </td>
                <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
               <%-- <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>GR No</b>
                </td>--%>
                   <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Fee Type</b>
                </td>
          
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Receipt No</b>
                </td>
             
               <td style="width: 10%; text-align: center; color:#2A11CB ;">
                    <b>Amount</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Payment Mode</b>
                </td>
          <%--        <td style="width: 8px; text-align: center;color:#2A11CB ;">
                    <b>Month</b>
                </td>
                 <td style=" color:#2A11CB ;width: 5px;" align="center">
                    <b>Term Fee </b>
                </td>--%>
                
            </tr>
        </table>

          <table id="jrcollege" class="data-table" align="center" style="width: 100%;/*margin-top: -19px*/">
            <tr>
                <td align="center" colspan="11" style="background-color: #D6E5F5;">
                    <strong>JRCOLLEGE</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 5%; color:#2A11CB ; text-align: center;">
                    <b>Sr No</b>
                </td>
                     <td style="width: 5%; text-align: center;color:#2A11CB ;">
                    <b>Date</b>
                </td>
                <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Student Code</b>
                </td>
                <td style="width: 20%; color:#2A11CB ; text-align: left;">
                    <b>Student Name</b>
                </td>
                        <td style="width: 15%; color:#2A11CB ; text-align: left;">
                    <b>Standard/Div</b>
                </td>
                <td style="width: 5%; color:#2A11CB ; text-align: center;">
                    <b>Roll No</b>
                </td>
               <%-- <td style="width: 5%; color:#2A11CB ; text-align: center;">
                    <b>GR No</b>
                </td>--%>
                  <td style="width: 10%; color:#2A11CB ; text-align: center;">
                    <b>Fee Type</b>
                </td>
        
                <td style="width: 10%; color:#2A11CB ; text-align: center;">
                    <b>Receipt No</b>
                </td>
                 <td style="width: 10%; text-align: center;color:#2A11CB ;">
                    <b>Amount</b>
                </td>
           
                <td style="width: 10%; color:#2A11CB ; text-align: center;">
                    <b>Payment Mode</b>
                </td>
                <%--  <td style="width: 8px;color:#2A11CB ; text-align: center;">
                    <b>Month</b>
                </td>
                 <td style="color:#2A11CB ;width: 5px;"  align="center">
                    <b>Term Fee </b>--%>
             <%--   </td>--%>
             
            </tr>
        </table>

         <table id="total" class="data-table" align="center" style="width: 100%;margin-top: -4px">
            <tr>
                <td align="center" colspan="12" style="background-color: #D6E5F5; color:Red;">
                    <strong>TOTAL</strong>
                </td>
            </tr>
      <tr>
      <td colspan="1" align="right" style='font-weight:bold;  color:Red;'>CASH</td><td colspan="1" id="tdcash" align="left"  style='font-weight:bold; color:Red;'></td>
      <td colspan="1" align="right" style='font-weight:bold;  color:Red;'>CHEQUE</td><td colspan="1" id="tdcheque" align="left"  style='font-weight:bold; color:Red;'></td>
      
      <td colspan="1" align="right" style='font-weight:bold;  color:Red;'>DD</td><td colspan="1" id="td2" align="left"  style='font-weight:bold; color:Red;'></td>
      <td colspan="1" align="right" style='font-weight:bold;  color:Red;'>UPI</td><td colspan="1" id="td3" align="left"  style='font-weight:bold; color:Red;'></td>
      <td colspan="1" align="right" style='font-weight:bold;  color:Red;'>ONLINE</td><td colspan="1" id="td1" align="left"  style='font-weight:bold; color:Red;'></td>
      <td colspan="1" align="right" style='font-weight:bold;  color:Red;'>TOTAL</td><td colspan="1" id="tdtotal" align="left" style='font-weight:bold; color:Red;'></td>
      </tr>
        </table>

             
    </div>
       <div align="center" id="wait" style="display: none;">
       <%-- <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>--%>
            <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>

</asp:Content>