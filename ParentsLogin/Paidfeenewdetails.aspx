<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true"
    CodeFile="Paidfeenewdetails.aspx.cs" Inherits="ParentsLogin_Paidfeenewdetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .downloadButtonHiddent { display: none; }
        
        /* Modern Assessment Styles matching SAssment.aspx */
        .assessment-wrapper {
            padding: 24px;
            max-width: 1400px;
            margin: 0 auto;
        }

        .assessment-card {
            background: #fff;
            border-radius: 20px;
            box-shadow: 0 10px 30px rgba(0, 0, 0, 0.05);
            padding: 30px;
            border: 1px solid #f0f0f0;
            margin-bottom: 30px;
        }

        .assessment-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 25px;
            flex-wrap: wrap;
            gap: 20px;
        }

        .header-title { margin: 0; }

        .header-title h1 {
            font-size: 1.6rem;
            color: #1a1a1a;
            font-weight: 700;
            margin: 0;
            display: flex;
            align-items: center;
            gap: 12px;
        }

        .header-title h1 i { color: #2979FF; }

        .section-title {
            font-size: 1.15rem;
            color: #344054;
            font-weight: 700;
            margin: 10px 0 15px 0;
            display: flex;
            align-items: center;
            gap: 10px;
        }
        
        .section-title i { color: #2979FF; }

        /* Table Styling */
        .table-resp-container {
            overflow-x: auto;
            border-radius: 15px;
            border: 1px solid #edf2f7;
            background: #fff;
            position: relative;
            margin-bottom: 25px;
        }

        .data-table {
            width: 100%;
            border-collapse: separate;
            border-spacing: 0;
            font-size: 0.9rem;
        }

        .data-table th, 
        .data-table td {
            padding: 14px 12px;
            text-align: center;
            border-bottom: 1px solid #f1f3f5;
            border-right: 1px solid #f1f3f5;
            color: #4a5568;
        }

        .data-table tr:first-child td,
        .data-table th {
            background: #f8faff !important;
            color: #475467 !important;
            font-weight: 600 !important;
            text-transform: uppercase;
            font-size: 0.75rem;
            letter-spacing: 0.05em;
            border-bottom: 1px solid #edf2f7;
        }

        .data-table tr:hover td { background-color: #fcfdff; }

        .data-table tr:last-child td { border-bottom: none; }
        .data-table td:last-child { border-right: none; }
        
        /* Modernized elegant Receipt Button */
        .btn-receipt {
            display: inline-flex;
            align-items: center;
            justify-content: center;
            gap: 6px;
            background: #eff6ff;
            color: #2563eb;
            padding: 6px 12px;
            border-radius: 6px;
            font-weight: 600;
            font-size: 0.8rem;
            text-decoration: none;
            transition: all 0.2s;
            border: 1px solid #bfdbfe;
            white-space: nowrap;
        }
        
        .btn-receipt:hover {
            background: #2563eb;
            color: #fff;
            transform: translateY(-2px);
            box-shadow: 0 4px 12px rgba(37, 99, 235, 0.25);
            text-decoration: none;
        }
        
        /* Total row fix */
        .data-table tr td[colspan] {
            background: #f8faff !important;
            color: #1e293b;
            font-weight: 700;
        }
        .data-table tr td strong {
            color: #1e293b;
        }
    </style>
    <script language="javascript" type="text/javascript">

        $(document).ready(function () {
            getFeeDetails();
          
        });     
        
        function getFeeDetails() {
           
            $.ajax({
                type: "POST",
                url: "Paidfeenewdetails.aspx/FeeDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != "null") {
                            if (msg.d.length > 0) {
                                $('#btnDownload').show();
                                addTableRow('#autocompleteTable', msg);
                                //                                $('#btnautocompleteTable').show();
                                $('#btnDownloadServer').hide();
                                $('#btnDownload').hide();
                                $('#fee').show();
                                AdditionalFees();
                                document.body.style.cursor = "default";
                            }
                            else {
                                $('#fee').hide();
                                $('#Message').show();
                                $('#Message')[0].innerHTML = "Record not found.";
                                $('#btnDownload').hide();
                                document.body.style.cursor = "default";
                            }
                        }
                        else {
                            $('#fee').hide();
                            $('#Message').show();
                            $('#Message')[0].innerHTML = "Record not found.";
                            $('#btnDownload').hide();
                            document.body.style.cursor = "default";
                        }
                    }
                    else {
                        $('#fee').hide();
                        $('#Message').show();
                        $('#Message')[0].innerHTML = "Record not found.";
                        $('#btnDownload').hide();
                        document.body.style.cursor = "default";
                        //$('#btnDownload').attr('disabled', 'disabled');
                    }
                },
                error: function () {
                    $('#fee').hide();
                    $('#Message').show();
                    $('#btnDownload').hide();
                    $('#Message')[0].innerHTML = "Record not found.";
                    //$('#btnDownload').attr('disabled', 'disabled');
                    document.body.style.cursor = "default";
                }
            });
        }        
        function AdditionalFees() {           
            $.ajax({
                type: "POST",
                url: "Paidfeenewdetails.aspx/AdditionalFeeDetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != "null") {
                            if (msg.d.length > 0) {
                                $('#additional').show();
                                addTableRow2('#autocompleteTable2', msg);
                                document.body.style.cursor = "default";
                                $('#btnDownload').prop('disabled', null);
                                $('#btnDownload').focus();
                            }
                            else {
                                $('#fee').show();
                                $('#additional').hide();
//                                $('#Message').show();
//                                $('#Message')[0].innerHTML = "Record not found.";
                                //  $('#btnDownload').hide();
                                document.body.style.cursor = "default";
                                //$('#btnDownload').attr('disabled', 'disabled');
                            }
                        }
                        else {
                            $('#fee').hide();
                            $('#Message').show();
                            $('#Message')[0].innerHTML = "Record not found.";
                            $('#btnDownload').hide();
                            document.body.style.cursor = "default";
                            //$('#btnDownload').attr('disabled', 'disabled');
                        }
                    }
                    else {
                        $('#fee').hide();
                        $('#Message').show();
                        $('#Message')[0].innerHTML = "Record not found.";
                        $('#btnDownload').hide();
                        document.body.style.cursor = "default";
                        //$('#btnDownload').attr('disabled', 'disabled');
                    }
                },
                error: function () {
                    $('#fee').hide();
                    $('#Message').show();
                    $('#btnDownload').hide();
                    $('#Message')[0].innerHTML = "Record not found.";
                    //$('#btnDownload').attr('disabled', 'disabled');
                    document.body.style.cursor = "default";
                }
            });
        }
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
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
                            case 0:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='left' class='Label'>";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:8%;' class='Label'>";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:25%;'align='left' class='Label'>";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:25%;'align='left' class='Label'>";
                                tds += msg.d[z].TotalFeeNEW == "0.0" ? "-" : msg.d[z].TotalFeeNEW;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].DiscountFee == "0.0" ? "-" : msg.d[z].DiscountFee;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].Amount == "0.0" ? "-" : msg.d[z].Amount;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].PaidFee;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                var res = msg.d[z].Category.length < 14 ? msg.d[z].Category : msg.d[z].Category.substring(0, 14);
                                if (res == "CHEQUE BOUNCED") {
                                    tds += "<p style='color:red'>" + msg.d[z].Category + "</p>";
                                }
                                else
                                    tds += msg.d[z].Category;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' class='Label'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='left' class='Label'>";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 12:
                                if (msg.d[z].Remarks.toLowerCase() == "rte")
                                    tds += "<td style='width:5%;color:red;font-weight:bold;' align='center' class='Label'>";
                                else
                                    tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                            case 13:
                                debugger;
                                if (msg.d[z].PaidFee.toFixed(2) != "0.00") {
                                    tds += "<td style='width:7%;' align='center'>";
                                    tds += "<a href='#' onclick=\"getReceipt(" + msg.d[z].ReceiptNo + ",'" + msg.d[z].Remarks + "'); return false;\" class='btn-receipt'><i class='fa-solid fa-download'></i> Receipt</a>";
                                }
                                else {
                                    tds += "<td align='center'>";
                                    tds += "<font style='font-family: Verdana; color: Blue;'></font>";
                                }
                                tds += "</td>";
//                            case 13:
//                                tds += "<td style='width:10%;'align='left' style='color:navy;' class='Label'>";
//                                tds += msg.d[z].Remark1;
//                                tds += "</td>";
//                                break;
//                            case 14:
//                                tds += "<td style='width:10%;'align='left' style='color:navy;' class='Label'>";
//                                tds += msg.d[z].BalanceFee;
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
            var count = msg.d.length - 1;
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
                        case 5:
                            tds += "<td colspan='8' style='font-weight:bold; font-family:verdana;font-size:14px; text-align:center;'>TOTAL FEES</td>";
                            break;

                        case 6:
                            tds += "<td style='width:2%; font-family:verdana; font-size:14px;'align='center' ><strong>";
                            tds += msg.d[count].TotalFee;
                            tds += "</strong></td>";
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
        function addTableRow2(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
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
                        debugger;
                        switch (i) {                           
                            case 0:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='left' class='Label'>";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;       
                            case 3:
                                tds += "<td style='width:10%;' class='Label'>";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:25%;'align='left' class='Label'>";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;        
                            case 5:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].PaidFee;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='left' class='Label'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='left' class='Label'>";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' class='Label'>";
                                tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                            case 10:
                                debugger;
                                if (msg.d[z].PaidFee.toFixed(2) != "0.00") {
                                    tds += "<td style='width:5%;' align='center'>";
                                    tds += "<a href='#' onclick=\"getReceiptOther(" + msg.d[z].ReceiptNo + ",'" + msg.d[z].Remarks + "'); return false;\" class='btn-receipt'><i class='fa-solid fa-download'></i> Receipt</a>";
                                }
                                else {
                                    tds += "<td align='center'>";
                                    tds += "<font style='font-family: Verdana; color: Blue;'></font>";
                                }
                                tds += "</td>";
//                            case 9:
//                                tds += "<td style='width:5%;'align='center' class='Label'>";
//                                tds += msg.d[z].Remarks;
//                                tds += "</td>";
//                                break;
//                            case 10:
//                                tds += "<td style='width:10%;'align='left' style='color:navy;' class='Label'>";
//                                tds += msg.d[z].Remark1;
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
            var count = msg.d.length - 1;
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
                        case 5:
                            tds += "<td colspan='5' style='font-weight:bold; font-family:verdana;font-size:14px; text-align:center;'>TOTAL FEES</td>";
                            break;

                        case 6:
                            tds += "<td style='width:2%; font-family:verdana; font-size:14px;'align='center' ><strong>";
                            tds += msg.d[count].TotalFee;
                            //tds += msg.d[msg.d.length-1].GrandTermI;
                            tds += "</strong></td>";
                            break;
                        //                    case 7:             
                        //                        tds += "<td style='width:2%;'align='center' >";             
                        //                        tds += totpendingbal;             
                        //                        //tds += msg.d[msg.d.length-1].GrandTermI;             
                        //                        tds += "</td>";             
                        //                        break;             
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
        function setvalfn(objstr) {
            ViewAcadmicyeardetails(objstr);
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
        function fnDownloadDetails() {
            debugger;
            document.body.style.cursor = "wait";
            $.ajax
            ({
                type: "POST",
                url: "StudentDetails.aspx/CreateStudentListinHtml",
                data: "{}",

                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    debugger;
                    Type = 2;
                    getExcelFile(0);
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                    });
                    document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
                }
            });
        }
        function getExcelFilep(FileId) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId1");
            fileName.value = 0;
            var frm = frmWindow.document.getElementById("frmFile1");
            frm.submit();
        }
        function getExcelFilep(FileId, DocName) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId1");
            var docName = frmWindow.document.getElementById("docName1");

            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);
            var frm = frmWindow.document.getElementById("frmFile1");
            frm.submit();
        }


        function getExcelFile(FileId) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            fileName.value = 0;
            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");

            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);
            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getIFrameWindow() {
            debugger;
            var ifr = document.getElementById("fileFrame");
            ifr = "";
            if (!ifr) {
                createFrame();
            }
            var wnd = window.frames["fileFrame"];
            return wnd;
        }
        function createFrame() {
            debugger;
            var frame = document.createElement("iframe");
            frame.name = "fileFrame";
            frame.id = "fileFrame";

            document.body.appendChild(frame);
            generateIFrameContent();
            frame.style.width = "0px";
            frame.style.height = "0px";
            frame.style.border = "0px";
        }
        function generateIFrameContent() {
            debugger;
            var frameWindow = window.frames["fileFrame"];
            var content = "";
            if (Type == "2")
                content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=StudentRecordDetails.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            else if (Type == "1")
                content = "<form id='frmFile1' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=StudentPersonalDetails.html'><input type='text' id='fileId1' name='fileId1' /><input type='text' id='docName1' name='docName1' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }       
        function getReceipt(ReceiptNo, abc) {
            $.ajax({
                type: "POST",
                url: "Paidfeenewdetails.aspx/ViewFile",
                data: "{ReceiptNo:'" + ReceiptNo + "',tpy:'" + abc + "',Year:'" + $('#hdyear')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../Retrieval/ReceiptViewer.aspx?FileName=otherfeereceipt.txt', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');

                }
            });
        }
        function getReceiptOther(ReceiptNo, abc) {
            $.ajax({
                type: "POST",
                url: "Paidfeenewdetails.aspx/ViewFile1",
                data: "{ReceiptNo:'" + ReceiptNo + "',type:'" + abc + "',Year:'" + $('#hdyear')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../Retrieval/ReceiptViewer.aspx?FileName=FeeReceipt.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');

                }
            });
        }        
    </script>
    <form id="form1" runat="server">
    <input type="hidden" id="hiddenreceipt" runat="server" />
    <input type="hidden" id="hiddenyear" runat="server" />
    <input id="hdreceipt" type="hidden" />
         <input id="hdyear" type="hidden" value="<%= Session["year"] %>" />
    <input id="hdstudentcode" type="hidden" value="<%= Session["studentcode"] %>" />
    <div class="assessment-wrapper" id="divdetails">
        <div class="assessment-card">
            
            <div class="assessment-header">
                <div class="header-title">
                    <h1><i class="fa-solid fa-receipt"></i> Paid Fee Details</h1>
                </div>
            </div>

            <div id="fee" style="display:none;">
                <h3 class="section-title"><i class="fa-solid fa-file-invoice-dollar"></i> Student Fee Details</h3>
                <div class="table-resp-container">
                    <table id="autocompleteTable" class="data-table">
                        <tr>
                            <td style="width: 5%;" class="Label">Sr No</td>
                            <td style="width: 5%;" class="Label">Standard</td>
                            <td style="width: 5%;" class="Label">Roll No</td>
                            <td style="width: 8%;" class="Label">Student Code</td>
                            <td style="width: 25%;" class="Label">Student Name</td>
                            <td style="width: 10%;" class="Label">Total Yearly Amount</td>
                            <td style="width: 10%;" class="Label">Concession Amount</td>
                            <td style="width: 10%;" class="Label">Total Amount</td>
                            <td style="width: 10%;" class="Label">Received Amount</td>
                            <td style="width: 10%;" class="Label">Payment Mode</td>
                            <td style="width: 5%;" class="Label">Date</td>
                            <td style="width: 15%;" class="Label">Receipt No</td>
                            <td style="width: 5%;" class="Label">Type</td>
                            <td style="width: 7%;" class="Label">Receipt</td>
                        </tr>
                    </table>
                </div>
            </div>
            
            <div id="Message" class="header" style="display: none; text-align: center; padding: 30px; font-weight: bold; color:red; background: #fff5f5; border-radius: 12px; margin: 20px 0;">
                <i class="fa-solid fa-circle-exclamation"></i> Record not Found
            </div>

            <div id="additional" style="display:none;">
                <h3 class="section-title"><i class="fa-solid fa-money-check-dollar"></i> Additional Fee Details</h3>
                <div class="table-resp-container">
                    <table id="autocompleteTable2" class="data-table">
                        <tr>
                            <td style="width: 5%;" class="Label">Sr No</td>
                            <td style="width: 5%;" class="Label">Std</td>
                            <td style="width: 5%;" class="Label">Roll No</td>
                            <td style="width: 10%;" class="Label">Student Code</td>
                            <td style="width: 25%;" class="Label">Student Name</td>
                            <td style="width: 10%;" class="Label">Received Amount</td>
                            <td style="width: 5%;" class="Label">Date</td>
                            <td style="width: 15%;" class="Label">Receipt No</td>
                            <td style="width: 5%;" class="Label">Type</td>
                            <td style="width: 5%;" class="Label">Receipt</td>
                        </tr>
                    </table>
                </div>
            </div>
            
        </div>
    </div>
    </form>
</asp:Content>
