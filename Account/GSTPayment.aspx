<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="GSTPayment.aspx.cs" Inherits="Account_GSTPayment" %>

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
        $('#txtstartdate')[0].value = fngetDate();
        $("#txtstartdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        $('#txtenddate')[0].value = fngetDate();
        $("#txtenddate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });


        
        $('#txtdate')[0].value = fngetDate();
        $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
        $("#autoTable").hide();

        $("#txtbankname").focus();
        $('#txtbankname').bind('keyup', function (e) {
            if ($('#txtbankname')[0].value != "") {
                if ($('#txtbankname')[0].value.length >= 1) {
                    fngetBankNameOnKeyPress1($('#txtbankname'));
                }
            }
        });
        $('#txtchequeno_transactionid').on('keydown', function (e) {
            var radioVal = $('input[name="rdCashCheque"]:checked').val();
            if (radioVal != "5") {
                return fnNumericvalidation1(this, e);
                return true;
            }            
        });
        $("#txtstartdate").blur(function () {
            if ($("#txtstartdate")[0].value != "")
                return validateDate($("#txtstartdate")[0].value, "#txtstartdate");
        });
        $("#txtenddate").blur(function () {
            if ($("#txtenddate")[0].value != "")
                return validateDate($("#txtenddate")[0].value, "#txtenddate");
        });
        $("#txtdate").blur(function () {
            if ($("#txtdate")[0].value != "")
                return validateDate($("#txtdate")[0].value, "#txtdate");           
        });
        FnGetSection();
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
    function fngetBankNameOnKeyPress1(control) {
        if (control.value == "") {
            jAlert('Please enter value', 'Warning Message', function (r) {
                control.focus();
            });
            return;
        }
        if ($(control)[0].value != "") {
            $.ajax({
                type: "POST",
                url: "GstPaymentEntry.aspx/GetBank_NamewithDetails",
                data: "{Bank_Name:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({
                        source: msg.d, selectFirst: true,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = loc_array[1];
                            Bank_Code = loc_array[0];
                            $("#txtbankname")[0].value = LTrim(RTrim(loc_array[1]));
                            $("#txtbranch")[0].value = LTrim(RTrim(loc_array[2]));                            
                            $("#txtAccount")[0].value = LTrim(RTrim(loc_array[3]));
                            return false;
                        }
                    });

                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        control.focus();
                    });
                    return;
                }
            });
        }
    }
    function fngetdata() {
        //$("#btnsubmit").attr("disabled", true);
        if ($('#txtstartdate')[0].value == "" || $('#txtstartdate')[0].value == "0" || $('#txtstartdate')[0].value == null) {
            jAlert('Please enter Start Date', 'Warning Message', function (r) {
                $('#txtstartdate').focus();
            });
            return;
        }
        if ($('#txtenddate')[0].value == "" || $('#txtenddate')[0].value == "0" || $('#txtenddate')[0].value == null) {
            jAlert('Please enter end Date', 'Warning Message', function (r) {
                $('#txtenddate').focus();
            });
            return;
        }
        if ($('#ddlforcollegeschool option:selected').val() == "" || $('#ddlforcollegeschool option:selected').val() == "0" || $('#ddlforcollegeschool option:selected').text().toLowerCase() == "select") {
            jAlert('Please select Account Holder', 'Warning Message', function (r) {
                $('#ddlforcollegeschool').focus();
            });
            return;
        }
        deleteRow('autoTable');
        $("#table2").hide()
        $.ajax({
            type: "POST",
            url: "GSTPayment.aspx/GetDetails",
            data: "{StartDate: '" + $("#txtstartdate").val() + "', EndDate: '" + $("#txtenddate").val() + "', AccountHolder : '" + $('#ddlforcollegeschool option:selected').val() + "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                 $("#autoTable").show();
                    addTableRow('#autoTable', msg);
                    $("#btnview").attr("disabled", false);
                    $("#btndownload").attr("disabled", false);
                    
                    $("#table2").show();
                }
                else {
                    jAlert("Oops! No GST record was found.", "Information Message", function (r) {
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
                            tds += "<input type='hidden' id='HiddenBillId_" + count + "' value='" + msg.d[z].ID + "' enableviewstate='true' />"
                            tds += "<td style='width:5%;display: none;'align='left' >";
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
                            tds += parseFloat(msg.d[z].ContactNo2).toFixed(2);
                            ftotal = (parseFloat(ftotal) + parseFloat(msg.d[z].ContactNo2)).toString();

                            tds += "</td>";
                            break;
                            case 8:
                            tds += "<td style='width:8%;'align='right' >";
                            tds += parseFloat(msg.d[z].ProjectName).toFixed(2);
                            
                            fpaid = (parseFloat(fpaid) + parseFloat(msg.d[z].ProjectName)).toString();
                            
                            tds += "</td>";
                            break;
                            case 9:
                            tds += "<td style='width:8%;'align='right' >";
                            tds += parseFloat(msg.d[z].ContactNo1).toFixed(2);
                            fbal = (parseFloat(fbal) + parseFloat(msg.d[z].ContactNo1)).toString();
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td style='width:8%;display:none;'align='right' >";
                            tds += parseFloat(msg.d[z].MotherName).toFixed(2) ;
                            a = (parseFloat(msg.d[z].MotherName) + parseFloat(msg.d[z].MotherName)).toString();
                            tds += "</td>";
                            break;
                             case 11:
                            tds += "<td style='width:8%;display:none;'align='right' >";
                            tds += parseFloat(msg.d[z].Sector_Name).toFixed(2);
                            b =(parseFloat(b) + parseFloat(msg.d[z].Sector_Name)).toString();
                            tds += "</td>";
                            break;
                             case 12:
                            tds += "<td style='width:8%;display:none;'align='right' >";
                            tds += parseFloat(msg.d[z].state).toFixed(2);
                            c = (parseFloat(c) + parseFloat(msg.d[z].state)).toString();
                            tds += "</td>";
                            break;
                        case 13:
                            tds += "<td style='width:8%;display:none;'align='right' >";
                            tds += parseFloat(msg.d[z].FaxNo).toFixed(2);
                            d = (parseFloat(d) + parseFloat(msg.d[z].FaxNo)).toString();
                            tds += "</td>";
                            break;
                       

                        case 14:
                            tds += "<td style='width:8%;display:none;' align='right'>";
                            tds += parseFloat(msg.d[z].FatherMobile).toFixed(2);
                            if (msg.d[z].FatherMobile < 0) { msg.d[z].FatherMobile = 0; }
                            e = (parseFloat(e) + parseFloat(msg.d[z].FatherMobile)).toString();

                            tds += "</td>";
                            break;

                            case 15:
                            tds += "<td style='width:5%;display:none;'align='right'>";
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
                        tds += "<td colspan=5' align='right' style='background: green;'>TOTAL";
                        tds += "</td>";
                        break;
                    case 7:
                        tds += "<input type='hidden' id='HiddenTotalGST' value='" + parseFloat(fbal).toFixed(2) + "' enableviewstate='true' />"
                        tds += "<td style='width:8%;background: green;'align='right' title='CGST' >";
                        tds += parseFloat(ftotal).toFixed(2); 
                        tds += "</td>";
                        break;
                      case 8:
                        tds += "<td style='width:8%;background: green;'align='right'  title='SGST'>";
                      tds += parseFloat(fpaid).toFixed(2);



                        tds += "</td>";
                        break;
                    case 9:
                        tds += "<td style='width:8%;background: green;'align='right'  title='Total'	>";
                        tds += parseFloat(fbal).toFixed(2);
                        tds += "</td>";
                        break;
                    case 10:
                        tds += "<td style='width:8%;background: green;display:none;'align='right' title='Sale Amount'>";
                        tds += parseFloat(a).toFixed(2);
                        tds += "</td>";
                        break;
                    case 11:
                        tds += "<td style='width:8%;background: green;display:none;'align='right' title='TDS'>";
                        tds += parseFloat(b).toFixed(2);
                        tds += "</td>";
                        break;
                    case 12:
                        tds += "<td style='width:8%;background: green;display:none;'align='right' title='Consesion'>";
                        tds += parseFloat(c).toFixed(2);
                        tds += "</td>";
                        break;
                    case 13:
                        tds += "<td style='width:8%;background: green;display:none;' align='right' title='Paid Amount'>";
                        tds += parseFloat(d).toFixed(2);
                        tds += "</td>";
                        break;
                    case 14:
                        tds += "<td style='width:8%;background: red;display:none;'align='right' title='Balance Amount'>";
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


    function fnBatchDisplay() {
        $.ajax({
            type: "POST",
            url: "GSTPayment.aspx/createhtml",
            data: JSON.stringify({ dtsb: ($('#autoTable').html()), FileName: 'GSTPayment', HearderName: 'Bill Paid and Unpaid Report' }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function () {
                window.open('../reports/ReportViewer.aspx?FileName=GSTPayment.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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
            url: "GSTPayment.aspx/createExcel",
            data: JSON.stringify({ dtsb: ($('#autoTable').html()), FileName: 'GSTPayment', HearderName: 'Bill Paid and Unpaid Report' }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function () { window.open('../reportfiles/GSTPayment.xls', '_blank'); },
            error: function (xhr, status, error) {
                console.error("Error:", error);
                console.log("Response:", xhr.responseText);
                $('#btndownload').attr('disabled', 'disabled');
                $('#btnview').attr('disabled', 'disabled');
                $('#btnsubmit').attr('disabled', 'disabled');
            }
        });
    }


    function OnRadioClick12(ratio) {
        var $input = $('#txtchequeno_transactionid');
        $('#txtbankname').val('');
        $('#txtbranch').val('');
        $('#txtAccount').val('');
        $('#txtdate').val('');       
        if (ratio.value === "3") {
            $input.val(''); 
            $('#ChangePaymentName').text('Cheque No');
            $input.attr('maxlength', 6);           
        }
        else {
            $input.val('');
            $('#ChangePaymentName').text('Transaction ID');
            $input.attr('maxlength', 16);
        }
    }


    function sendIdsToServer() {
        if ($('#txtbankname')[0].value == "0" || $('#txtbankname')[0].value == "" || $('#txtbankname')[0].value == null) {
            jAlert('Please enter bank name, then press down button ', 'Warning Message', function (r) {
                $('#ddlBank').focus();
            });
            return;
        }
        if ($('#txtAccount')[0].value == "0" || $('#txtAccount')[0].value == "" || $('#txtAccount')[0].value == null) {
            jAlert('Please enter Account', 'Warning Message', function (r) {
                $('#txtAccount').focus();
            });
            return;
        }
        if ($('#txtdate')[0].value == "0" || $('#txtdate')[0].value == "" || $('#txtdate')[0].value == null) {
            jAlert('Please enter Date ', 'Warning Message', function (r) {
                $('#txtdate').focus();
            });
            return;
        }

        if ($('#txtchequeno_transactionid')[0].value == "0" || $('#txtchequeno_transactionid')[0].value == "" || $('#txtchequeno_transactionid')[0].value == null) {
            jAlert('Please enter chequeno/transactionid ', 'Warning Message', function (r) {
                $('#txtchequeno_transactionid').focus();
            });
            return;
        }

        var idArray = [];
        $('#autoTable input[id^="HiddenBillId_"]').each(function () {
            var id = $(this).val();
            if (id && !isNaN(id)) {
                idArray.push(parseInt(id));
            }
        });
        debugger;      
       // alert(idArray.join(','));
        $.ajax({
            type: "POST",
            url: "GSTPayment.aspx/SaveIds",
            data: JSON.stringify({ ids: idArray, totalGST: $("#HiddenTotalGST")[0].value, BankName: $("#txtbankname")[0].value, AccountNo: $("#txtAccount")[0].value, Branch: $("#txtbranch")[0].value, Date: $("#txtdate")[0].value, ChequeNo_TransactionID: $("#txtchequeno_transactionid")[0].value, PaymentMode: $('input[name="rdCashCheque"]:checked').val() }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d && msg.d.length > 0) {
                    $("#autoTable").hide();
                    $("#table2").hide();
                    jAlert(msg.d, "Information Message");
                }
                else {
                    jAlert("something went wrong please try again", "Warning!");
                }
            }
        });
    }
    function FnGetSection() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "SalesEntry.aspx/Getsection",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#ddlforcollegeschool").empty();
                $("#ddlforcollegeschool").append("<option value='0'>SELECT</option>");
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

  

</script>

<%--===================================================================HTML==========================================================================--%>

<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
              Sales >> Sale Paid Unpaid Report </span>
    
    <table style="width: 90%;" class="table table-bordered" id="table" align="center" border="0">
       <tr>
                <td class="Label" align="right" style="width: 30%;">
                   Start Date
                </td>
                <td style="width: 10%;">
                     <input id="txtstartdate" onfocus="DoFocus(this);"  placeholder="DD/MM/YYYY" onblur="DoBlur(this);" class="form-control input-sm  dateInput" style="width: 20%;" />
                </td>
                <td class="Label" align="right" style="width: 6%;">
                    End Date
                </td>
                <td align="left" style="width: 10%;">
                   <input id="txtenddate" onfocus="DoFocus(this);" placeholder="DD/MM/YYYY" onblur="DoBlur(this);" class="form-control input-sm  dateInput" style="width: 10%;" />
                </td>          
                <td class="Label" align="right" style="width: 10%;">
                   Account Holder&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlforcollegeschool" class="form-control input-sm"   style="width: 40%;">
                        <option value="0">SELECT</option>                            
                    </select>                    
                </td>           
            </tr>

       <tr>
            <td colspan="6" align="center">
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
                    <td style="display:none;">Sale Serial No</td>
                    <td>Date</td>
                    <td>Company Name</td>
                    <td>Sale/Invoice NO</td>
                    <td>Income_Type</td>
                    <td style="display:none;">Product_Service</td>                   
                    <td>CGST</td>
                    <td>SGST</td>
                     <td>Total</td>
                    <td style="display:none;">Sale Amount</td>
                    <td style="display:none;">TDS</td>
                     <td style="display:none;">Consesion</td>
                    <td style="display:none;">Paid Amount</td>
                    <td style="display:none;">Balance Amount</td>
                    <td style="display:none;">Financial Year</td>
                </tr>
        </table>





     <table class="data-table" id="table2" style="width: 90%;display:none;">
                <tr>
                    <td colspan="12" align="center" class="pagedivheader" valign="middle">
                        <input type="radio" value="3" id="Radio3" checked="checked" class="inputRadio" name="rdCashCheque"
                            onclick="OnRadioClick12(this);" />&nbsp;&nbsp;CHEQUE&nbsp&nbsp<input
                                    type="radio" value="5" id="Radio5" class="inputRadio" name="rdCashCheque" onclick="OnRadioClick12(this);" />&nbsp;&nbsp;TRANSFER
                    </td>
                </tr>
          <tr>
                    <td  style="width: 18%; padding-left: 8%">
                        Bank Name &nbsp;&nbsp;
                    </td>
                    <td style="width: 40%;"> 
                        <input id="txtbankname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                            style="width: 60%; text-transform: capitalize;" />
                    </td>
                </tr>
                <tr>
                    <td  style="width: 18%; padding-left: 8%">
                        Account No. &nbsp;&nbsp;
                    </td>
                    <td style="display:none;">
                        <input id="txtbranch" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                            style="width: 60%; text-transform: capitalize;" />
                    </td>
                     <td>
                        <input id="txtAccount" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                            style="width: 60%; text-transform: capitalize;" disabled="disabled"/>
                    </td>
                </tr>
                <tr>
                    <td  style="width: 18%; padding-left: 8%">
                        Date&nbsp;&nbsp;
                    </td>
                    <td>
                        <input id="txtdate" style="width: 20%; text-transform: capitalize;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                    </td>
                </tr>
                <tr>
                    <td  style="width: 18%; padding-left: 8%">
                        <span id="ChangePaymentName">Cheque No </span>
                    </td>
                    <td>
                        <input id="txtchequeno_transactionid" onfocus="DoFocus(this);" style="width: 60%; text-transform: capitalize;" onblur="DoBlur(this);" class="form-control input-sm" maxlength="6"/>
                    </td>
                </tr> 
           <tr>
            <td colspan="4" align="center">
                <input class="button"  value="Save" type="button" onclick="sendIdsToServer();" />                 
            </td>
        </tr>
            </table>

    
   
     
</asp:Content>

