<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BillBalanceReport.aspx.cs" Inherits="Account_BillBalanceReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
<script src="../Javascript/json2.js" type="text/javascript"></script>
<script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
<script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
<script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
<script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
<script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
<link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
<link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
<link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
 
    <style>
      .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }
        </style>

<%--===================================================================JavaScript==========================================================================--%>

<script type="text/javascript">

    $(document).ready(function () {
        $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $('#txtstartdate')[0].value = fngetDate(); 
        $('#txtenddate')[0].value = fngetDate();
      
    
    });

    function fngetdata() {
        //$("#btnsubmit").attr("disabled", true);        
        deleteRow('autoTable');

        $.ajax({
            type: "POST",
            url: "BillBalanceReport.aspx/GetDetails",
            data: "{StartDate: '" + $("#txtstartdate").val() + "', EndDate: '" + $("#txtenddate").val() + "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                    addTableRow('#autoTable', msg);
                    $("#btnview").attr("disabled", false);
                    $("#btndownload").attr("disabled", false);
                }
                else {
                    jAlert("No Pending Bills Found", "Error Message", function (r) {
                    });
                }
            },
            error: function (msg) {
                jAlert("Error Occured.Please Try Again", "Error Message", function (r) {
                });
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


    function addTableRow(jQtable, msg) {
        debugger;
        var table = document.getElementById(jQtable.replace('#', ''));
        var ftotal = 0,fpaid=0,fbal=0;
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
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ID;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Bill_Invoice_No;
                                tds += "</td>";
                                break;
                            case 5:
                                var ranjeet = msg.d[z].Expenditure_Type.split(',');
                                tds += "<td style='width:5%;'align='center' >";
                                for (var j = 0; j < ranjeet.length; j++) {
                                    tds += ranjeet[j] + "<br/>";
                                }
                                tds += "</td>";

                                break;
                            case 6:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].Particulars;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:8%;'align='right' >";
                                tds += msg.d[z].TotalFee.toFixed(2);
                                ftotal += msg.d[z].TotalFee;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:8%;'align='right' >";
                                tds += msg.d[z].PaidFee.toFixed(2);
                                fpaid += msg.d[z].PaidFee;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:8%;'align='right' >";
                                tds += msg.d[z].BalanceFee.toFixed(2);
                                fbal += msg.d[z].BalanceFee;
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
                        case 6:
                            tds += "<td colspan='7' align='right'>TOTAL";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += ftotal.toFixed(2);
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += fpaid.toFixed(2);
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += fbal.toFixed(2);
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


        function ShowmodaldialogueBox() {
            //window.showModalDialog('../reports/ReportViewer.aspx?FileName=Greensheet.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            getExcelFile(0);
        }

        function getExcelFile(FileId) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");

            fileName.value = 0;

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");
            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getIFrameWindow() {
            var ifr = document.getElementById("fileFrame");
            if (!ifr) {
                createFrame();
            }
            var wnd = window.frames["fileFrame"];
            return wnd;
        }
        function createFrame() {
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
            var frameWindow = window.frames["fileFrame"];
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=BalanceReport.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }

    function fnBatchDisplay() {
        $.ajax({
            type: "POST",
            url: "BillBalanceReport.aspx/createhtml",
            data: JSON.stringify({ dtsb: $('#autoTable').html(), FileName: 'BillBalanceReport', HearderName: 'Bill Balance Report' }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function () {
                window.open('../reports/ReportViewer.aspx?FileName=BillBalanceReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            },
            error: function (xhr, status, error) {
                console.error("Error:", error);
                console.log("Response:", xhr.responseText);
                $('#btndownload').attr('disabled', 'disabled');
                $('#btnview').attr('disabled', 'disabled');
            }
        });
    }
    function fnBatchExcel() {
        $.ajax({
            type: "POST",
            url: "BillBalanceReport.aspx/createExcel",
            data: JSON.stringify({ dtsb: $('#autoTable').html(), FileName: 'BillBalanceReport', HearderName: 'Bill Balance Report' }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function () { window.open('../reportfiles/BillBalanceReport.xls', '_blank'); },
            error: function (xhr, status, error) {
                console.error("Error:", error);
                console.log("Response:", xhr.responseText);
                $('#btndownload').attr('disabled', 'disabled');
                $('#btnview').attr('disabled', 'disabled');
                $('#btnsubmit').attr('disabled', 'disabled');
            }
        });
    }
</script>

<%--===================================================================HTML==========================================================================--%>

<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
              Account >> Balance Payment Report </span>
    
    <table style="width: 90%;" class="data-table" id="table" align="center" border="0">   
          <tr>
                <td class="Label" align="right" style="width: 38%;">
                   Start Date
                </td>
                <td style="width: 10%;">
                     <input id="txtstartdate" onfocus="DoFocus(this);"  placeholder="DD/MM/YYYY" onblur="DoBlur(this);" class="form-control input-sm  dateInput" style="width: 20%;" />
                </td>
                <td class="Label" align="right" style="width: 6%;">
                    End Date
                </td>
                <td align="left" style="width: 50%;">
                   <input id="txtenddate" onfocus="DoFocus(this);" placeholder="DD/MM/YYYY" onblur="DoBlur(this);" class="form-control input-sm  dateInput" style="width: 20%;" />
                </td>
            </tr>
       <tr>
            <td colspan="12" align="center">
                <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
               <input class="btn btn-primary" id="btnview" value="Display Records" type="button" disabled="disabled" onclick="fnBatchDisplay();"/>                  
                    <input class="btn btn-primary" id="btndownload" value="Download File" type="button" onclick="fnBatchExcel();" disabled="disabled"/>                                        
                <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="window.location.reload()" />&nbsp;
                <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    

    <table id="autoTable" class="data-table" style="width: 100%;">
                <tr style="color:Blue;font-weight:bold;">
                    <td>Sr No</td>
                    <td>Bill Serial No</td>
                    <td>Bill Date</td>
                    <td>Vendor Name</td>
                    <td>Bill/Invoice NO</td>
                    <td>Expenditure's Type</td>
                    <td>Particular</td>
                    <td>Bill Amount</td>
                    <td>Paid Amount</td>
                    <td>Balance Amount</td>
                </tr>
        </table>

</asp:Content>

