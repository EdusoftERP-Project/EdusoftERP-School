<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PaymentSummaryReport.aspx.cs" Inherits="PaymentSummaryReport" %>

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
        FunGetPerson();
        FunGetSchoolClg();
        FinalAcadmicYear();
        GetAcadmicyear();
        FnGetSection();
       
        $("#autoTable").hide();

        $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $('#txtstartdate').val(fngetDate());
       


        $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $('#txtenddate').val(fngetDate());
       
        $("#txtstartdate")[0].value = fngetDate();
        $("#txtenddate")[0].value = fngetDate();

    });


    function FunGetSchoolClg() {
        debugger;
        $.ajax({
            type: "post",
            url: "../Enquiry/WeeklyProjectManagementReport.aspx/getschoolandclg",
            data: "",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $('#txtschoolandclg').empty();
                $('#txtschoolandclg').append("<option value='0'>--Select--</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $('#txtschoolandclg').append("<option value='" + obj.CompanyIncome_Code + "'>" + obj.CompanyIncome_Name + "</option>");
                });

            },
            Error: function () {
            }
        });
    }


    function fngetdata() {
       
        $("#btnview").attr("disabled", false);
        deleteRow('autoTable');

        $.ajax({
            type: "POST",
            url: "PaymentSummaryReport.aspx/GetDetails",
            data: "{StartDate: '" + $("#txtstartdate").val() + "', EndDate: '" + $("#txtenddate").val() + "',Product: '" + $('#txtjobofcompany option:selected').text() + "',Acadmicyear: '" + $("#ddlacadmicyear").val() + "',client: '" + $('#txtschoolandclg option:selected').val() + "',AccountHolder : '" + $('#ddlforcollegeschool option:selected').val() + "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                 $("#autoTable").show();
                    addTableRow('#autoTable', msg);
                }
                else {
                    jAlert("No Pending Bills Found", "Information Message", function (r) {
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
        var a, AmountToPay, Paid_Amount, TDS, Concession, Balance_Amount,b=0,c=0,d=0,e=0,f=0,g=0,h=0;
        var table = document.getElementById(jQtable.replace('#', ''));
        var ftotal = 0;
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
                if (a == msg.d[z].ID) {
                    for (var i = 0; i < n; i++) {
                        debugger;
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;'align='center'>";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='left' >";
                            tds += "</td>";
                            break;
                        case 4:

                            tds += "<td style='width:25%;display:none;'align='left' >";
                            tds += "</td>";

                            break;
                        case 5:
                            tds += "<td style='width:25%;'align='left' >";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:8%;'align='CENTER' >";

                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:10%;'align='RIGHT' >";
                            tds += msg.d[z].Date;
                            tds += "</td>";
                            break;
                        case 8:
                            tds += "<td style='width:8%;'align='right' >";
                            tds += msg.d[z].AccountId;
                            tds += "</td>";
                            break;
                        case 9:

                            tds += "<td style='width:25%;'align='left' >";
                            tds += msg.d[z].Expenditure_Type;
                            tds += "</td>";
                            break;
                            break;
                        case 10:
                            tds += "<td style='width:25%;'align='left' >";
                            tds += msg.d[z].FaxNo;
                            b = parseFloat(b) + parseFloat(msg.d[z].FaxNo);
                            Paid_Amount = parseFloat(Paid_Amount) + parseFloat(msg.d[z].FaxNo);
                            
                            tds += "</td>"; 
                            break;
                        case 11:
                            tds += "<td style='width:8%;'align='CENTER' >";
                            tds += msg.d[z].NewAmount + ".00";
                            TDS = parseFloat(TDS) + parseFloat(msg.d[z].NewAmount);
                            d = parseFloat(d) + parseFloat(msg.d[z].NewAmount);
                            tds += "</td>";
                            break;
                        case 12:
                            tds += "<td style='width:10%;'align='RIGHT' >";
                            tds += msg.d[z].NEWAmount + ".00";
                            e = parseFloat(e) + parseFloat(msg.d[z].NEWAmount);
                            Concession = parseFloat(Concession) + parseFloat(msg.d[z].NEWAmount);
                           
                            tds += "</td>";
                            break;
                        case 13:
                             Balance_Amount = parseFloat(AmountToPay) - (parseFloat(Paid_Amount) + parseFloat(TDS) + parseFloat(Concession));
                            if (Balance_Amount <= 0) { tds += "<td style='width:10%;COLOR: green;font-size: 21px;height: 35px;'align='RIGHT' >"; }
                            else { tds += "<td style='width:10%;/*COLOR: RED;*/height: 35px;'align='RIGHT' >";}
                            tds += parseFloat(Balance_Amount).toFixed(2);
                           if (Balance_Amount < 0) { c = parseFloat(c) + (parseFloat(Balance_Amount));}
                           
                            tds += "</td>";
                            break;
                        case 14:
                            tds += "<td style='width:8%;'align='right' >";
                            tds += "</td>";
                            break;
                    }
                 }
                }
                else {
                    AmountToPay=0, Paid_Amount=0, TDS=0, Concession=0, Balance_Amount=0;
                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ID;
                                a = msg.d[z].ID;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Bill_Invoice_No;
                                tds += "</td>";
                                break;
                            case 4:

                                tds += "<td style='width:25%;display:none;'align='left' >";
                                tds += msg.d[z].Particulars;
                                tds += "</td>";

                                break;
                            case 5:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name1;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:8%;'align='CENTER' >";
                                tds += msg.d[z].NativeAddress;
                                AmountToPay = msg.d[z].NativeAddress;
                                h = parseFloat(h) + parseFloat(msg.d[z].NativeAddress);
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:10%;'align='RIGHT' >";
                                tds += msg.d[z].Date;
                              
                                //  ftotal = (parseFloat(ftotal) + parseFloat(msg.d[z].FaxNo)).toString();
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:8%;'align='right' >";
                                tds += msg.d[z].AccountId;
                                tds += "</td>";
                                break;
                            case 9:

                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Expenditure_Type;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].FaxNo;
                                Paid_Amount = msg.d[z].FaxNo;
                                b = parseFloat(b) + parseFloat(msg.d[z].FaxNo);
                               
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:8%;'align='CENTER' >";
                                tds += parseFloat(msg.d[z].NewAmount).toFixed(2);
                                TDS = msg.d[z].NewAmount;
                                d = parseFloat(d) + parseFloat(msg.d[z].NewAmount);
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:10%;'align='RIGHT' >";
                                tds += parseFloat(msg.d[z].NEWAmount).toFixed(2);
                                Concession = msg.d[z].NEWAmount;
                                e = parseFloat(e) + parseFloat(msg.d[z].NEWAmount);
                                //  ftotal = (parseFloat(ftotal) + parseFloat(Balance_Amount)).toString();
                                tds += "</td>";
                                break;
                            case 13:
                                
                                Balance_Amount = parseFloat(AmountToPay) - (parseFloat(Paid_Amount) + parseFloat(TDS) + parseFloat(Concession));
                                if (Balance_Amount <= 0) {
                                    tds += "<td style='width:10%;COLOR: green;font-size: 21px;'align='RIGHT' >";
                                }
                                else { tds += "<td style='width:10%;'align='RIGHT' >";}
                                tds += parseFloat(Balance_Amount).toFixed(2);
                                f = parseFloat(f) + parseFloat(Balance_Amount);
                               if (Balance_Amount < 0) { c = parseFloat(c) + (parseFloat(Balance_Amount)); }
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:8%;'align='right' >";
                                tds += msg.d[z].Acadmicyear;
                                tds += "</td>";
                                break;
                        }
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
                    
                   
                    case 1:
                        
                        tds += "<td colspan='3' align='CENTER' style='COLOR: RED;FONT-SIZE: 14PX;'>TDS :  " + (parseFloat(d)).toFixed(2);
                        tds += "</td>";
                        break;
                      
                    case 2:
                        tds += "<td colspan='3' align='CENTER' style='COLOR: RED;FONT-SIZE: 14PX;'>CONCESSION : " + parseFloat(e).toFixed(2);
                      
                        tds += "</td>";
                        break;
                    
                    case 3:
                        tds += "<td colspan='3' align='CENTER' style='COLOR: RED;FONT-SIZE: 14PX;'>TOTAL AMOUNT : " + parseFloat(h).toFixed(2);
                        tds += "</td>";
                        break;
                    
                    case 4:
                        tds += "<td colspan='3' align='CENTER' style='COLOR: RED;FONT-SIZE: 14PX;'>PAID AMOUNT : " + (parseFloat(b)).toFixed(2);

                     
                        tds += "</td>";
                        break;
                    case 5:
                        tds += "<td colspan='3' align='center' style='COLOR: RED;FONT-SIZE: 14PX;'>BALANCE AMOUNT : " + (parseFloat(h) - (parseFloat(b) + parseFloat(c)+ parseFloat(d) + parseFloat(e))).toFixed(2);
                        tds += "</td>";
                       break
                  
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

    function FunGetPerson() {
        debugger;
        $.ajax({
            type: "post",
            url: "PaymentSummaryReport.aspx/getpersons",
            data: "",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $('#txtjobofcompany').empty();
                $('#txtjobofcompany').append("<option value='0'>--Select--</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $('#txtjobofcompany').append("<option value='" + obj.Id + "'>" + obj.Class_Name + "</option>");
                });

            },
            Error: function () {
            }
        });

    }
    function ShowmodaldialogueBox() {
        debugger;
        //window.showModalDialog('../reports/ReportViewer.aspx?FileName=Greensheet.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
        getExcelFile(0);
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
        var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=DailyBalanceReport.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
        frameWindow.document.open();
        frameWindow.document.write(content);
        frameWindow.document.close();
    }


    function FnGetSection() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "PaymentSummaryReport.aspx/Getsection",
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

 




     function GetAcadmicyear() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "PaymentSummaryReport.aspx/GetAcadmicyear",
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
        

        function fngetdataexcel() {
    $('#wait').show();
    debugger;

            window.location = 'BillPaidandUnpaid.aspx?Heading=Daily Balance Reportr&Name=DailyBalanceReport'; // For ALL Batches
        $('#wait').hide();
    
}



</script>

<%--===================================================================HTML==========================================================================--%>

<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
              Sales >> Payment Summary Report </span>
    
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

       <tr >
                <td class="Label" align="right" style="width: 25%;">
                   Account Holder&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlforcollegeschool" class="form-control input-sm normalfld" style="width: 50%;">
                        <option value="0">YYY</option>
                    </select>
                   
                </td>
           <td align="right" class="Label" style="width: 11%">
                    Academic Year
                </td>
                <td style="width: 15%">
                    <select id="ddlacadmicyear" style="width: 134px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>

                 <td class="Label" align="right" style="width: 20%;display:none;">
                   Status&nbsp;&nbsp;
                </td>
                <td style="display:none;">
                    <select id="ddlpaidunpaid" class="form-control input-sm normalfld" onchange='GetDayName();' style="width: 50%;">
                        <option value="0">YYY</option>
                        <option value="1">PAID</option>
                        <option value="2">UNPAID</option>
                    </select>
                   
                </td>
            </tr>
            <tr style="display:none;">
           <td align="right"> 
                    School & College Name: <span style="color:Red;"></span>
                </td>
                <td>
                    <select id="txtschoolandclg" class="form-control input-sm" style="width: 140px;"></select>
                </td>
                 <td class="Label" align="right" style="width: 26%; font-family:Book Antiqua">
                    Products &nbsp;&nbsp;
                </td>
                <td align="left">
                    <select id="txtjobofcompany" style="width: 140px;" name="D1">
                        <option value="0">--select--</option>
                    </select>
                </td>
                </tr>

       <tr>
            <td colspan="4" align="center">
                <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                <input class="button" id="btnview" value="DownLoad File" style="display:none;" type="button" disabled="disabled" onclick="ShowmodaldialogueBox();" />
                 <input class="button" id="btndownload" value="Excel" style="display:none;" type="button" onclick="fngetdataexcel();"/>
                <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="window.location.reload()" />&nbsp;
               
                <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
            </td>
        </tr>
    </table>
    

    <table id="autoTable" class="data-table" style="width: 100%;font-size: 14px;">
                <tr style="color:Blue;font-weight:bold;">
                    <td>Sr No</td>
                    <td>Bill No</td>
                     <td>Client Name</td>
                    <td>Sale/Invoice NO</td>
                    <td style="display:none;">Product_Service</td>
                    <td>Income Type</td>
                    <td>AmountToPay</td>
                    <td>Date</td>
                    <td>Pay No</td>
                    <td>Pay mode</td>
                    <td>PayAmount</td>
                    <td>TDS</td>
                    <td>Concession</td>
                    <td>Balance Amount</td>
                    <td>Financial Year</td>
                    
                </tr>
        </table>

</asp:Content>

