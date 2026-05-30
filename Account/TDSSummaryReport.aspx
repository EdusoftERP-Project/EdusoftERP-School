<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
    AutoEventWireup="true" CodeFile="TDSSummaryReport.aspx.cs"
    Inherits="Account_TDSSummaryReport" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/jquery.alerts.js"></script>
    <script src="../Javascript/dateInputmask.js"></script>

    <style>
        /* FORCE override black header */
        #tblTDS thead th {
            background-color: #e6f0ff !important;
            color: #000 !important;
            font-weight: bold;
            border: 1px solid #000;
            padding: 5px;
            text-align: center;
        }

        /* Normal cells */
        #tblTDS td {
            border: 1px solid #000;
            padding: 5px;
            font-family: Book Antiqua;
            font-size: 14px;
        }

        /* Summary row */
        .summary-row {
            font-weight: bold;
            color: red;
            background-color: #f2f2f2 !important;
            font-size: 14px;
        }
    </style>

    <script type="text/javascript">
        $(document).ready(function () {

            $("#txtFromDate,#txtToDate").mask("99/99/9999", { placeholder: "dd/mm/yyyy" });
            $("#txtFromDate").val(fngetDate());
            $("#txtToDate").val(fngetDate());

            GetAcademicYear();
            $("#tblTDS").hide();
            $("#btnExcel, #btnPrint").prop("disabled", true);
        });

        function GetAcademicYear() {
            $.ajax({
                type: "POST",
                url: "TDSSummaryReport.aspx/GetAcademicYear",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlAcademicYear").empty();
                    $("#ddlAcademicYear").append("<option value='0'>YYY</option>");
                    $.each(JSON.parse(msg.d), function (i, obj) {
                        $("#ddlAcademicYear").append(
                            "<option value='" + obj.CompanyCode + "'>" + obj.acadmicyear + "</option>"
                        );
                    });
                }
            });
        }

        function isValidDateFormat(dateStr) {
            // dd/MM/yyyy
            var regex = /^(0[1-9]|[12][0-9]|3[01])\/(0[1-9]|1[0-2])\/\d{4}$/;
            return regex.test(dateStr);
        }

        function GetTDSData() {

            var fromDate = $("#txtFromDate").val().trim();
            var toDate = $("#txtToDate").val().trim();

            // 🔴 EMPTY CHECK
            if (fromDate === "") {
                jAlert("Please select Start Date", "Validation", function () {
                    $("#txtFromDate").focus();
                });
                return;
            }

            if (toDate === "") {
                jAlert("Please select End Date", "Validation", function () {
                    $("#txtToDate").focus();
                });
                return;
            }

            // 🔴 FORMAT CHECK
            if (!isValidDateFormat(fromDate)) {
                jAlert("Start Date format should be DD/MM/YYYY", "Validation", function () {
                    $("#txtFromDate").focus();
                });
                return;
            }

            if (!isValidDateFormat(toDate)) {
                jAlert("End Date format should be DD/MM/YYYY", "Validation", function () {
                    $("#txtToDate").focus();
                });
                return;
            }

            // 🔴 FROM > TO CHECK
            var f = fromDate.split("/");
            var t = toDate.split("/");

            var fromDt = new Date(f[2], f[1] - 1, f[0]);
            var toDt = new Date(t[2], t[1] - 1, t[0]);

            if (fromDt > toDt) {
                jAlert("Start Date cannot be greater than End Date", "Validation", function () {
                    $("#txtFromDate").focus();
                });
                return;
            }

            // ✅ RESET UI
            $("#tblTDS tbody").empty();
            $("#tblTDS").hide();

            // Disable Excel & Print until success
            $("#btnExcel, #btnPrint").prop("disabled", true);

            // ✅ AJAX
            $.ajax({
                type: "POST",
                url: "TDSSummaryReport.aspx/GetTDSSummary",
                data: JSON.stringify({
                    FromDate: fromDate,
                    ToDate: toDate,
                    AcademicYear: $("#ddlAcademicYear").val()
                }),
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (msg.d.length === 0) {
                        jAlert("No TDS data found");
                        return;
                    }

                    $("#tblTDS").show();
                    BindTDSTable(msg.d);

                    // ✅ ENABLE buttons ONLY after data
                    $("#btnExcel, #btnPrint").prop("disabled", false);
                },
                error: function () {
                    jAlert("Error occurred while fetching data");
                }
            });
        }


        function BindTDSTable(data) {
            debugger;
            var sr = 1;
            var totalSale = 0;
            var totalPaid = 0;
            var totalTDS = 0;

            $.each(data, function (i, obj) {

                // ✅ SAFE numeric calculations
                totalSale += parseFloat(obj.SaleAmount || 0);
                totalPaid += parseFloat(obj.PaidAmount || 0);
                totalTDS += parseFloat(obj.TDSAmount || 0);

                var tr = "<tr>";
                tr += "<td align='center'>" + sr++ + "</td>";
                tr += "<td>" + obj.BillNo + "</td>";
                tr += "<td>" + obj.ClientName + "</td>";
                tr += "<td>" + obj.InvoiceNo + "</td>";
                tr += "<td>" + obj.IncomeType + "</td>";
                tr += "<td align='right'>" + parseFloat(obj.SaleAmount || 0).toFixed(2) + "</td>";
                tr += "<td align='center'>" + obj.InvoiceDate + "</td>";
                //tr += "<td align='center'>" + obj.PayNo + "</td>";
                //tr += "<td align='center'>" + obj.PaymentMode + "</td>";
                //tr += "<td align='right'>" + parseFloat(obj.PaidAmount || 0).toFixed(2) + "</td>";
                tr += "<td align='right'>" + parseFloat(obj.TDSAmount || 0).toFixed(2) + "</td>";
                tr += "<td align='center'>" + obj.AcademicYear + "</td>";
                tr += "</tr>";

                $("#tblTDS tbody").append(tr);
            });

            // ✅ SUMMARY ROW (SAFE)
            //var summary = "<tr class='summary-row'>";
            //summary += "<td colspan='5' align='center'>TDS : " + totalTDS.toFixed(2) + "</td>";
            //summary += "<td colspan='3' align='center'>TOTAL AMOUNT : " + totalSale.toFixed(2) + "</td>";
            //summary += "<td colspan='2' align='center'>PAID AMOUNT : " + totalPaid.toFixed(2) + "</td>";
            ////summary += "<td colspan='2'></td>";
            //summary += "</tr>";
            var summary = "<tr class='summary-row'>";

            // Columns 1–5 (empty)
            summary += "<td></td>"; // Sr No
            summary += "<td></td>"; // Bill No
            summary += "<td></td>"; // Client Name
            summary += "<td></td>"; // Invoice No
            summary += "<td></td>"; // Income Type

            // Column 6 → TOTAL AMOUNT
            summary += "<td align='right'>TOTAL AMOUNT : " + totalSale.toFixed(2) + "</td>";

            // Column 7 → Date (empty)
            summary += "<td></td>";

            // Column 8 → TDS (NO inner table needed now)
            summary += "<td align='right'>TDS : " + totalTDS.toFixed(2) + "</td>";

            // Column 9 → Financial Year (empty)
            summary += "<td></td>";

            summary += "</tr>";

            $("#tblTDS tbody").append(summary);

        }

        function fnTDSExcel() {

            if ($("#tblTDS tbody tr").length === 0) {
                jAlert("No data to export");
                return;
            }

            $.ajax({
                type: "POST",
                url: "TDSSummaryReport.aspx/CreateTDSExcel",
                data: JSON.stringify({
                    tableHtml: $("#tblTDS").html(),
                    fileName: "Sales_TDS_Summary_Report",
                    headerTitle: "Sales TDS Summary Report"
                }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reportfiles/Sales_TDS_Summary_Report.xls', '_blank');
                },
                error: function () {
                    jAlert("Error while generating Excel");
                }
            });
        }



        function PrintReport() {

            if ($("#tblTDS tbody tr").length === 0) {
                jAlert("No data to print");
                return;
            }

            var printWindow = window.open('', '', 'height=600,width=900');
            printWindow.document.write('<html><head><title>TDS Summary Report For Sales</title>');
            printWindow.document.write('<style>');
            printWindow.document.write('table{width:100%;border-collapse:collapse;font-family:Book Antiqua;font-size:14px;}');
            printWindow.document.write('th,td{border:1px solid #000;padding:5px;text-align:center;}');
            printWindow.document.write('th{background:#e6f0ff;color:#000;}');
            printWindow.document.write('.summary-row{color:red;font-weight:bold;}');
            printWindow.document.write('</style>');
            printWindow.document.write('</head><body>');
            printWindow.document.write('<h3 style="text-align:center;">TDS Summary Report</h3>');
            printWindow.document.write($("#tblTDS")[0].outerHTML);
            printWindow.document.write('</body></html>');

            printWindow.document.close();
            printWindow.print();
        }

    </script>

    <table class="table table-bordered" style="width: 90%;" align="center">
        <tr>
            <td align="right">Start Date</td>
            <td>
                <input type="text" id="txtFromDate" class="form-control input-sm" autocomplete="off" spellcheck="false" autocorrect="off" autocapitalize="off" /></td>
            <td align="right">End Date</td>
            <td>
                <input type="text" id="txtToDate" class="form-control input-sm" autocomplete="off" spellcheck="false" autocorrect="off" autocapitalize="off" /></td>
        </tr>
        <tr>
            <td align="right">Academic Year</td>
            <td>
                <select id="ddlAcademicYear" class="form-control input-sm"></select>
            </td>
            <td colspan="2"></td>
        </tr>
        <tr>
            <td colspan="4" align="center">
                <input type="button" value="Submit" class="button" onclick="GetTDSData();" />
                <input type="button" id="btnExcel" value="Excel" class="button btn-success" onclick="fnTDSExcel();" disabled="disabled" />
                <input type="button" id="btnPrint" value="Print" class="button btn-info" onclick="PrintReport();" disabled="disabled" />
                <input type="button" value="Refresh" class="button" onclick="window.location.reload();" />
                <input type="button" value="Exit" class="button btn-danger" onclick="window.location='../Home/HomPg.aspx';" />
            </td>
        </tr>
    </table>

    <table id="tblTDS" class="data-table">
        <thead>
            <tr>
                <th>Sr No</th>
                <th>Bill No</th>
                <th>Client Name</th>
                <th>Sale/Invoice No</th>
                <th>Income Type</th>
                <th>Amount To Pay</th>
                <th>Date</th>
                <!--<th>Pay No</th>
            <th>Pay Mode</th>
            <th>Pay Amount</th> -->
                <th>TDS</th>
                <th>Financial Year</th>
            </tr>
        </thead>
        <tbody></tbody>
    </table>

</asp:Content>
