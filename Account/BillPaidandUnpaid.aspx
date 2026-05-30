<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BillPaidandUnpaid.aspx.cs" Inherits="BillPaidandUnpaid" %>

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

        FinalAcadmicYear();

        $('#txtstartdate')[0].value = fngetDate();
        $("#txtstartdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        $('#txtenddate')[0].value = fngetDate();
        $("#txtenddate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
        $("#autoTable").hide();

    });

    function fngetdata() {
        //$("#btnsubmit").attr("disabled", true);
  
        deleteRow('autoTable');

        $.ajax({
            type: "POST",
            url: "BillPaidandUnpaid.aspx/GetDetails",
            data: "{StartDate: '" + $("#txtstartdate").val() + "', EndDate: '" + $("#txtenddate").val() + "',AccountHolder: '" + $("#ddlforcollegeschool").val() + "',status: '" + $("#ddlpaidunpaid").val() + "',Acadmicyear: '" + $("#ddlacadmicyear").val() + "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                 $("#autoTable").show();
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
        var ftotal = 0,  fpaid = 0, fbal = 0, a =0,b=0,c=0,d=0,e=0;
        jQtable = $(jQtable);
        for (var z = 0; z < msg.d.length; z++) {
            debugger;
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
                            tds += "<td style='width:15%;'align='left' >";
                            tds += msg.d[z].Expenditure_Type;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:15%;display: none;'align='left' >";
                            tds += msg.d[z].Particulars;
                            tds += "</td>";
                            break;
                            case 7:
                            tds += "<td style='width:8%;'align='right' >";
                            tds += parseFloat(msg.d[z].ContactNo1).toFixed(2);
                            ftotal = (parseFloat(ftotal) + parseFloat(msg.d[z].ContactNo1)).toString();

                            tds += "</td>";
                            break;
                            case 8:
                            tds += "<td style='width:8%;'align='right' >";
                            tds += parseFloat(msg.d[z].ContactNo2).toFixed(2);
                            
                                fpaid = (parseFloat(fpaid) + parseFloat(msg.d[z].ContactNo2)).toString();
                            
                            tds += "</td>";
                            break;
                            case 9:
                            tds += "<td style='width:8%;'align='right' >";
                            tds += parseFloat(msg.d[z].ProjectName).toFixed(2);
                            fbal =  (parseFloat(fbal) + parseFloat(msg.d[z].ProjectName)).toString();
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td style='width:8%;'align='right' >";
                            tds += parseFloat(msg.d[z].MotherName).toFixed(2) ;
                            a = (parseFloat(msg.d[z].MotherName) + parseFloat(msg.d[z].MotherName)).toString();
                            tds += "</td>";
                            break;
                             case 11:
                            tds += "<td style='width:8%;'align='right' >";
                            tds += parseFloat(msg.d[z].Sector_Name).toFixed(2);
                            b =(parseFloat(b) + parseFloat(msg.d[z].Sector_Name)).toString();
                            tds += "</td>";
                            break;
                             case 12:
                            tds += "<td style='width:8%;'align='right' >";
                            tds += parseFloat(msg.d[z].state).toFixed(2);
                            c = (parseFloat(c) + parseFloat(msg.d[z].state)).toString();
                            tds += "</td>";
                            break;
                        case 13:
                            tds += "<td style='width:8%;'align='right' >";
                            tds += parseFloat(msg.d[z].FaxNo).toFixed(2);
                            d = (parseFloat(d) + parseFloat(msg.d[z].FaxNo)).toString();
                            tds += "</td>";
                            break;
                       

                        case 14:
                            tds += "<td style='width:8%;' align='right'>";
                            tds += parseFloat(msg.d[z].FatherMobile).toFixed(2);
                            if (msg.d[z].FatherMobile < 0) { msg.d[z].FatherMobile = 0; }
                            e = (parseFloat(e) + parseFloat(msg.d[z].FatherMobile)).toString();

                            tds += "</td>";
                            break;

                            case 15:
                            tds += "<td style='width:5%;'align='right'>";
                            tds += msg.d[z].Acadmicyear;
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
                tds = "<tr class='even'>";
            else
                tds = "<tr class='odd'>";

            for (var i = 0; i < n; i++) {
                switch (i) {
                    case 6:
                        tds += "<td colspan='6' align='right' style='background: green;'>TOTAL";
                        tds += "</td>";
                        break;
                    case 7:
                        tds += "<td style='width:8%;background: green;'align='right' title='Total Sale' >";
                        tds += parseFloat(ftotal).toFixed(2); 
                        tds += "</td>";
                        break;
                      case 8:
                        tds += "<td style='width:8%;background: green;'align='right'  title='CGST'>";
                      tds += parseFloat(fpaid).toFixed(2);



                        tds += "</td>";
                        break;
                    case 9:
                        tds += "<td style='width:8%;background: green;'align='right'  title='SGST'	>";
                        tds += parseFloat(fbal).toFixed(2);
                        tds += "</td>";
                        break;
                    case 10:
                        tds += "<td style='width:8%;background: green;'align='right' title='Sale Amount'>";
                        tds += parseFloat(a).toFixed(2);
                        tds += "</td>";
                        break;
                    case 11:
                        tds += "<td style='width:8%;background: green;'align='right' title='TDS'>";
                        tds += parseFloat(b).toFixed(2);
                        tds += "</td>";
                        break;
                    case 12:
                        tds += "<td style='width:8%;background: green;'align='right' title='Consesion'>";
                        tds += parseFloat(c).toFixed(2);
                        tds += "</td>";
                        break;
                    case 13:
                        tds += "<td style='width:8%;background: green;' align='right' title='Paid Amount'>";
                        tds += parseFloat(d).toFixed(2);
                        tds += "</td>";
                        break;
                    case 14:
                        tds += "<td style='width:8%;background: red;'align='right' title='Balance Amount'>";
                        tds += parseFloat(e).toFixed(2);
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
    debugger;
        //window.showModalDialog('../reports/ReportViewer.aspx?FileName=Greensheet.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
        getExcelFile(0);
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
        var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=BalanceReport.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
        frameWindow.document.open();
        frameWindow.document.write(content);
        frameWindow.document.close();
    }

    function FnGetSection() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "BillPaidandUnpaid.aspx/Getsection",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#ddlforcollegeschool").empty();
                $("#ddlforcollegeschool").append("<option value='0'>YYY</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    debugger;
                    $("#ddlforcollegeschool").append("<option value='" + obj.id + "'>" + obj.PettyCashType + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Section cannot be added. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }

    FnGetSection();




     function GetAcadmicyear() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BillPaidandUnpaid.aspx/GetAcadmicyear",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlacadmicyear").empty();
                    $("#ddlacadmicyear").append("<option value='0'>YYY</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlacadmicyear").append("<option value='" + obj.CompanyCode + "'>" + obj.acadmicyear + "</option>");
                    });
                },
                
            });
        }
        GetAcadmicyear();

        function fngetdataexcel() {
    $('#wait').show();
    debugger;

    window.location = 'BillPaidandUnpaid.aspx?Heading=SALE BALANCE REPORT Register&Name=SALE BALANCE REPORT'; // For ALL Batches
        $('#wait').hide();
    
}

    function fnBatchDisplay() {
        $.ajax({
            type: "POST",
            url: "BillPaidandUnpaid.aspx/createhtml",
            data: JSON.stringify({ dtsb: ($('#autoTable').html()), FileName: 'BillPaidandUnpaid', HearderName: 'Bill Paid and Unpaid Report' }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function () {
                window.open('../reports/ReportViewer.aspx?FileName=BillPaidandUnpaid.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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
            url: "BillPaidandUnpaid.aspx/createExcel",
            data: JSON.stringify({ dtsb: ($('#autoTable').html()), FileName: 'BillPaidandUnpaid', HearderName: 'Bill Paid and Unpaid Report' }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function () { window.open('../reportfiles/BillPaidandUnpaid.xls', '_blank'); },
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
              Sales >> Sale Paid Unpaid Report </span>
    
    <table style="width: 90%;" class="table table-bordered" id="table" align="center" border="0">
        <tr>
            <td class="Label" align="right" style="width: 20%; font-family:Book Antiqua;">
                Start Date&nbsp;&nbsp;
            </td>
            <td style="width: 30%;">
                <input id="txtstartdate" onfocus="DoFocus(this);" placeholder="DD/MM/YYYY" onblur="DoBlur(this);" class="form-control input-sm dateInput" style="width: 60%;" />
            </td>
            <td class="Label" align="right" style="width: 20%; font-family:Book Antiqua;">
                End Date&nbsp;&nbsp;
            </td>
            <td align="left" style="width: 30%;">
                <input id="txtenddate" onfocus="DoFocus(this);" placeholder="DD/MM/YYYY" onblur="DoBlur(this);" class="form-control input-sm dateInput" style="width: 60%;" />
            </td>
        </tr>

       <tr>
                <td class="Label" align="right" style="width: 25%;">
                   Account Holder&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlforcollegeschool" class="form-control input-sm normalfld" onchange='GetDayName();' style="width: 50%;">
                        <option value="0">YYY</option>
                    </select>
                   
                </td>


                 <td class="Label" align="right" style="width: 20%;">
                   Status&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlpaidunpaid" class="form-control input-sm normalfld" onchange='GetDayName();' style="width: 50%;">
                        <option value="0">YYY</option>
                        <option value="1">PAID</option>
                        <option value="2">UNPAID</option>
                    </select>
                   
                </td>
            </tr>
            <tr>
            <td align="right" class="Label" style="width: 11%">
                    Academic Year
                </td>
                <td style="width: 15%">
                    <select id="ddlacadmicyear" style="width: 134px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                </tr>


       <tr>
            <td colspan="4" align="center">
                <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                
                <input class="btn btn-primary" id="btnview" value="Display" type="button" disabled="disabled" onclick="fnBatchDisplay();"/>                  
                         <input class="btn btn-primary" id="btndownload" value="Excel" type="button" onclick="fnBatchExcel();" disabled="disabled"/> 
                <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="window.location.reload()" />&nbsp;
               
                <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
            </td>
        </tr>
    </table>
    

    <table id="autoTable" class="data-table" style="width: 100%;font-size: 12px;">
                <tr style="color:Blue;font-weight:bold;">
                    <td>Sr No</td>
                    <td>Sale Serial No</td>
                    <td>Sale Date</td>
                    <td>Company Name</td>
                    <td>Sale/Invoice NO</td>
                    <td>Income_Type</td>
                    <td style="display:none;">Product_Service</td>
                    <td>Total Sale</td>
                    <td>CGST</td>
                    <td>SGST</td>
                    <td>Sale Amount</td>
                    <td>TDS</td>
                     <td>Consesion</td>
                    <td>Paid Amount</td>
                    <td>Balance Amount</td>
                    <td>Financial Year</td>
                </tr>
        </table>

</asp:Content>

