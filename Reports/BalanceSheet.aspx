<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BalanceSheet.aspx.cs" Inherits="Reports_BalanceSheet" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#income').hide();

            $('#expense').hide();
            $('#cashtrans').hide();
            $('#bankTrans').hide();
           
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            $('#btnsubmit').attr('disabled', false);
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
                        //$(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
        function ClearForm() {
            $('#btnsubmit').attr('disabled', false);
            $('#txtstartdate')[0].value = fngetDate();

            $('#txtenddate')[0].value = fngetDate();
            deleteRow('income');
            deleteRow('expense');
            deleteRow('cashtrans');
            deleteRow('banktrans');
            $('#income').hide();
            $('#expense').hide();
            $('#cashtrans').hide();
            $('#bankTrans').hide();
            $('#btndownload').attr('disabled', 'disabled');
            $('#btnview').attr('disabled', 'disabled');
            $('#txtstartdate').focus();
        }
        //	function ShowmodaldialogueBox() 
        //	{
        //		window.location = "BalanceSheetReport.aspx";
        //	}
        function ShowmodaldialogueBox() {
            //		window.location = "BalanceSheetReport.aspx";
            $.ajax
            ({
                type: "POST",
                url: "BalanceSheet.aspx/ViewFile",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=BalanceSheetReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                }
            });
        }
        function fngetdata() {
            debugger;
            $('#btnsubmit').attr('disabled', true);
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                url: "BalanceSheet.aspx/GetDailyCollection",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //$('#autocompleteTable').dataTable().fnClearTable();
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#income').show();
                                addTableRow('#income', msg);
                                $('#tabletotal').show();
                                $('#cashtrans').show();
                                $('#tdamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee;
                                fngetExpense(1);
                                getcashstatement();
                                ddlTransDetailsAcc_change();
                                //enable download button
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                            } else {
                                $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML = "";
                                fngetExpense(2);
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#txtstartdate').focus();
                                $('#btnsubmit').attr('disabled', false);
                            }
                        }
                        else {
                            $('#tabletotal').hide();
                            $('#tdamount')[0].innerHTML = "";
                            fngetExpense(2);
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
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

        function getcashstatement() {
            //            deleteRow('cashtrans');
            $.ajax({
                type: "POST",
                url: "BalanceSheet.aspx/getCashTransDetails",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#cashtrans').show();
                        AddCashTransDetailsTable('#cashtrans', msg);
                    }
                    else {
                        jAlert('No Details found', 'Warnning Message', function (r) {
                            deleteRow('cashtrans');
                            $('#cashtrans').hide()
                        });
                        return;
                    }
                },
                error: function () {
                    deleteRow('cashtrans');
                }
            });
        }

        function AddCashTransDetailsTable(jQtable, msg) {
            //            $('#CashTransTable').show()
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            jQtable.each(function () {
                var $table = $(this);
                var n = msg.d.length + 1;
                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length - 1;
                    var tds;
                    if (((z + 1) % 2) === 0)
                        tds = "<tr style='background-color:White;'>";
                    else
                        tds = "<tr style='background-color:White;'>";
                    for (var i = 0; i < n + 1; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:3%;' align='center'>" + msg.d[z].AccountType + "</td>";
                                break;
                            //                            case 3:           
                            //                                tds += "<td style='width:20%;' align='left'>" + msg.d[z].Destination + "</td>";           
                            //                                break;           
                            case 3:
                                tds += "<td style='width:3%;' align='center'>" + msg.d[z].NewAmount + ".00</td>";
                                break;
                            case 4:
                                tds += "<td style='width:3%;' align='center'>" + msg.d[z].Amount + ".00</td>";
                                break;
                            case 5:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].balanceamount;
                                tds += ".00</td>";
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
                }
            });
        }

        function fngetExpense(chk) {
            debugger;
            $('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                url: "BalanceSheet.aspx/GetExpense",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //$('#autocompleteTable').dataTable().fnClearTable();
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#btnsubmit').attr('disabled', true);
                                $('#expense').show();
                                addTableRow1('#expense', msg);
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);

                            } else {

                                $('#tabletotal').hide();
                                $('#tdamount')[0].innerHTML = "";
                                $('#btnsubmit').attr('disabled', false);
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                if (chk == 2)
                                    jAlert('Record not found.', 'Information Message', function (r) {
                                        $('#txtstartdate').focus();
                                    });
                            }
                        }
                        else {
                            $('#tabletotal').hide();
                            $('#tdamount')[0].innerHTML = "";
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            jAlert('Record not found.', 'Information Message', function (r) {
                                $('#txtstartdate').focus();
                            });
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function fngetdataofRefund() {
            $('#Table2').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                url: "BalanceSheet.aspx/GetRefundAmountDetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#Table2').show();
                                addTableRow('#Table2', msg);
                                $('#Table3').show();
                                $('#tdrefundamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee;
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
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var total = 0.00;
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
                                tds += "<td style='width:25%;'align='center' >";
                                tds += msg.d[z].Amount.toFixed(2);
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:25%;'align='center' >";
                                tds += msg.d[z].Fund.toFixed(2);
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10%;'align='center' >";
                                //if(msg.d[z].Exam==2)
                                tds += msg.d[z].balanceamount.toFixed(2);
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
            //            var count = table.rows.length;
            //            jQtable.each(function () {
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
            //                            tds += "<td style='width:5%;'align='left'>";
            //                            tds += "";
            //                            tds += "</td>";
            //                            break;
            //                        case 1:
            //                            tds += "<td style='width:25%;'align='left' >";
            //                            tds += "<b>Total</b>";
            //                            tds += "</td>";
            //                            break;
            //                        case 2:
            //                            tds += "<td style='width:10%;'align='right' >";
            //                            //if(msg.d[z].Exam==2)
            //                            tds += "<b>" + total.toFixed(2) + "</b>";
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
        }
        function addTableRow1(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var total = 0.00;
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
                                tds += "<td style='width:5%;'align='left'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Expenditure_Type;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10%;'align='right' >";
                                //if(msg.d[z].Exam==2)
                                tds += msg.d[z].Address;
                                total = total + parseFloat(msg.d[z].Address);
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
                            tds += "<td style='width:5%;'align='left'>";
                            tds += "";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:25%;'align='left' >";
                            tds += "<b>Total</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;'align='right' >";
                            //if(msg.d[z].Exam==2)
                            tds += "<b>" + total.toFixed(2) + "</b>";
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

        function ddlTransDetailsAcc_change() {
            $.ajax({
                type: "POST",
                url: "BalanceSheet.aspx/getTransDetails",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#bankTrans').show()
                        AddBankTransDetailsTable('#bankTrans', msg);
                    }
                    else {
                        jAlert('No Details found', 'Warnning Message', function (r) {
                            deleteRow('bankTrans');
                            $('#bankTrans').hide()
                        });
                        return;
                    }
                },
                error: function () {
                    deleteRow('bankTrans');
                }
            });
        }
        function AddBankTransDetailsTable(jQtable, msg) {

            //            deleteRow('TransDetailsTable');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            jQtable.each(function () {
                var $table = $(this);
                // Number of td's in the last table row         
                var n = msg.d.length + 1;

                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length - 1;
                    var tds;
                    //                    if (((z + 1) % 2) === 0)
                    //                        tds = "<tr class='odd'>";
                    //                    else
                    //                        tds = "<tr class='even'>";
                    if (((z + 1) % 2) === 0)
                        tds = "<tr style='background-color:White;'>";
                    else
                        tds = "<tr style='background-color:White;'>";
                    for (var i = 0; i < n + 1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                //if (msg.d[z].TransType.toLowerCase() == "withdraw")
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                //                                else
                                //                                    tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;' align='center'>" + msg.d[z].Remark1 + "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:15%;'align='center' >";
                                //if (msg.d[z].TransType.toLowerCase() == "withdraw") {
                                if (msg.d[z].TransMode.toLowerCase() == "cheque") {
                                    tds += "By Cheque " + msg.d[z].ChequeNo + " - " + msg.d[z].BankName;

                                }
                                else
                                    tds += "By Cash ";
                                //}
                                //                                else
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10%;'align='center' >";
                                debugger;
                                if (msg.d[z].TransType.toLowerCase() == "withdraw") {
                                    tds += msg.d[z].ORAL;
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='center' >";
                                debugger;
                                if (msg.d[z].TransType.toLowerCase() == "deposit") {
                                    tds += msg.d[z].ORAL;
                                }
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Occupation;
                                tds += "</td>";
                                break;
//                            case 6:
//                                tds += "<td style='width:5%;'align='center' >";
//                                tds += msg.d[z].closing_balance;
//                                tds += ".00</td>";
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
                }
            });
        }
    </script>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >> Balance Sheet </span>
    <div class="header" style="padding-left: 38%; background-color: #060613">
    </div>
    <table cellpadding="6" cellspacing="6" width="90%" id="table1" class="data-table">
        <tr>
            <td class="Label" align="right">
                Start Date&nbsp;&nbsp;
            </td>
            <td style="width: 10%;">
                <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
            </td>
            <td class="Label" align="right" style="width: 20%;">
                End Date&nbsp;&nbsp;
            </td>
            <td align="left">
                <input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
            </td>
        </tr>
        <tr>
            <td colspan="4" style="height: 10px;">
            </td>
        </tr>
    </table>
    <table align="center">
        <tr>
            <td>
            </td>
            <td colspan="3" align="left">
                <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                <%--<asp:Button class="button" ID="Button1" runat="server" Text="DownLoad File" OnClick="ExportToWord" />--%>
                <input class="button" id="btnview" value="DownLoad File" type="button" disabled="disabled"
                    onclick="ShowmodaldialogueBox();" />
                <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                
                <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table id="income" class="data-table" align="center" style="width: 60%">
        <tr>
            <td colspan="4" align="center" style="background-color: #D6E5F5;">
                <b>INCOME</b>
            </td>
        </tr>
        <tr>
            <td style="width: 5%;">
                <b>Sr. No</b>
            </td>
            <td style="width: 10%;" align="center">
                <b>Cash</b>
            </td>
            <td style="width: 10%;" align="center">
                <b>Cheque</b>
            </td>
            <td align="center">
                <b>Total Amount</b>
            </td>
        </tr>
    </table>
    <br />
    <table id="expense" class="data-table" align="center" style="width: 60%">
        <tr>
            <td colspan="3" align="center" style="background-color: #D6E5F5;">
                <b>EXPENSE</b>
            </td>
        </tr>
        <tr>
            <td style="width: 5%;">
                <b>Sr. No</b>
            </td>
            <td>
                <b>Expense Type</b>
            </td>
            <td style="width: 10%;" align="right">
                <b>Amount</b>
            </td>
        </tr>
    </table>
    <table style="display: none; float: right;" id="tabletotal">
        <tr>
            <td class="Label">
                TOTAL AMOUNT :-
            </td>
            <td class="Label" id="tdamount">
            </td>
        </tr>
    </table>
    <br />
    <table id="cashtrans" class="data-table" align="center" style="width: 60%">
        <tr>
            <td colspan="6" align="center" style="background-color: #D6E5F5;">
                <b>Cash Transaction</b>
            </td>
        </tr>
        <tr>
            <td style="width: 5%;">
                <b>Sr.no</b>
            </td>
            <td style="width: 5%;">
                <b>Date</b>
            </td>
            <td style="width: 5%;">
                <b>Cash To</b>
            </td>
            <td style="width: 5%;">
                <b>Debit</b>
            </td>
            <td style="width: 5%;">
                <b>Credit</b>
            </td>
            <td style="width: 5%;">
                <b>Balance Amount</b>
            </td>
        </tr>
    </table>
    <br />
    <table id="bankTrans" class="data-table" align="center" style="width: 60%">
        <tr>
            <td colspan="7" align="center" style="background-color: #D6E5F5;">
                <b>Bank Transaction</b>
            </td>
        </tr>
        <tr>
            <td style="width: 5%;">
                <b>Sr.no</b>
            </td>
            <td style="width: 5%;">
                <b>Date</b>
            </td>
            <td style="width: 5%;">
                <b>Section</b>
            </td>
            <td style="width: 5%;">
                <b>Particular</b>
            </td>
            <td style="width: 5%;">
                <b>Debit</b>
            </td>
            <td style="width: 5%;">
                <b>Credit</b>
            </td>
            <td style="width: 5%;">
                <b>Closing Amount</b>
            </td>
        </tr>
    </table>
</asp:Content>
