<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="HostelFeeEntry.aspx.cs" Inherits="Hostel_HostelFeeEntry" %>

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
    <style type="text/css">
        .style1
        {
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
            width: 10%;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
        }
        
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
    </style>
 <%--=====================================================================JavaScript================================================================================--%>
 <script type="text/javascript">
     $(document).ready(function () {
         $("#PaymentEntryRow").hide();
         $("#PaymentRow").hide();
         $("#txtapplicant").focus();


         $('#txtDate')[0].value = fngetDate();
         $("#txtDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });


         $("#txtChequeDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

         $("#txtapplicant").bind("keyup", function () {
             getAutoStudent();
         });

         $("#txtPaidFee").bind("keyup", function (e) {
             debugger;
             var key = e.which;
             if (key == "13") {
                 CalculateFee();
             }
         });


         $("#txtReceipt").bind("keyup", function (e) {
             debugger;
             var key = e.which;
             if (key == "13") {
                 GetReceipt();
             }
         });


     });

     //     change page

     function fnRedirect() {
         if ($("#radioHostel").is(':checked')) {
             window.location = '../Hostel/HostelFeeEntry.aspx';
         }
         else if ($("#radioMess").is(':checked')) {
             window.location = '../Hostel/MessFeeEntry.aspx'
         }
     }


     function getAutoStudent() {
         $.ajax({
             type: "POST",
             data: "{ID:'" + $('#txtapplicant')[0].value + "',RadioVal:'" + $('input[name=CheckType]:checked').val() + "'}",
             url: "HostelFeeEntry.aspx/GetDetailsOnStudentCode",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 $("#txtapplicant").autocomplete
                     ({
                         source: msg.d,
                         select: function (event, ui) {
                             var loc_array = ui.item.value.split('|');
                             debugger;
                             $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[0]));
                             $('#txtsurname')[0].value = LTrim(RTrim(loc_array[1]));
                             $('#txtname')[0].value = LTrim(RTrim(loc_array[2]));
                             $('#txtfathername')[0].value = LTrim(RTrim(loc_array[3]));
                             $("#hiddenbatchId")[0].value = LTrim(RTrim(loc_array[4]));
                             $("#txtbatch")[0].value = LTrim(RTrim(loc_array[4]));
                             $("#txtclass")[0].value = LTrim(RTrim(loc_array[5]));
                             $("#txtdivision")[0].value = LTrim(RTrim(loc_array[6]));
                             $("#txtTotalFee")[0].value = LTrim(RTrim(loc_array[7]));
                             $("#txtroom")[0].value = LTrim(RTrim(loc_array[8]));

                             getTotalPaid();
                             CalculateFee();
                             return false;
                         }
                     });
             },
             error: function (msg) {
             }
         });
     }


     function getTotalPaid() {
         $.ajax({
             type: "POST",
             data: "{ID:'" + $('#txtapplicant')[0].value + "',RadioVal:'" + $('input[name=CheckType]:checked').val() + "'}",
             url: "HostelFeeEntry.aspx/GetTotalPaid",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 //$("#txtPreviousPaid")[0].value = a;

                 $("#txtPreviousPaid").val(JSON.parse(msg.d)[0].TotalReceipt);
                 $("#hiddenPrevious").val(JSON.parse(msg.d)[0].TotalPaid);

                 CalculateFee();
             },
             error: function (msg) {
             }
         });
     }


     function CalculateFee() {
         debugger;
         //var TotalPaid = parseFloat($("#txtPreviousPaid")[0].value); 
         var TotalPaid = parseFloat($("#hiddenPrevious")[0].value);
         var totalFee = parseFloat($("#txtTotalFee")[0].value);
         var concession = parseFloat($("#txtConcession")[0].value);


         $("#txtNetfee")[0].value = totalFee - (TotalPaid + concession);

         var NetFee = parseFloat($("#txtNetfee")[0].value);
         var NewPaid = parseFloat($("#txtPaidFee")[0].value);


         $("#txtBalance")[0].value = NetFee - NewPaid;
         if ($("#txtBalance")[0].value < 0) {
             jAlert("Please Check Amount", "Message", function () {
                 $("#txtPaidFee").focus();
             });
         }

         //$("#txtNetfee")[0].value = parseFloat($("#txtTotalFee")[0].value) - parseFloat($("#txtConcession")[0].value);
     }

     function fnInsert() {
         $("#btnSubmit").attr("disabled", true);
         var TotalPaid = parseFloat($('#txtConcession')[0].value) + parseFloat($('#txtPaidFee')[0].value);

         var ListDetails = [
             $('input[name=CheckType]:checked').val(),  //0
             $('input[name=Chknewupdate]:checked').val(),
             $('#txtapplicant')[0].value,
             $('#hiddenbatchId')[0].value,
             $('#txtConcession')[0].value,
             $('#txtNetfee')[0].value,      //5
             $('#txtPreviousPaid')[0].value,
             $('#txtPaidFee')[0].value,
             TotalPaid,
             $('#txtBank')[0].value,
             $('#txtBranch')[0].value,      //10
             $('#txtNo')[0].value,
             $('#txtChequeDate')[0].value,
             $('input[name=Paymode]:checked').val(),
             $("#txtReceipt")[0].value,
             $("#txtBalance")[0].value,  //15
             $("#txtclass")[0].value,
             $("#txtdivision")[0].value,
             $("#txtbatch")[0].value,
             $("#txtroom")[0].value //19
         ];

         var jsonText = JSON.stringify({ ilist: ListDetails });

         $.ajax({
             type: "POST",
             //data: "{ID:'" + $('#txtapplicant')[0].value + "',RadioVal:'" + $('input[name=CheckType]:checked').val() + "'}",
             data: jsonText,
             url: "HostelFeeEntry.aspx/InsertUpdateHostel",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 if (msg.d == "200") {
                     jAlert('Receipt Details Updated', 'Message', function () {
                     });
                 }
                 else if (msg.d == "-200") {
                     jAlert('Error Occured While updating receipt', 'Message', function () {
                     });
                 }
                 else if (msg.d != "-100") {
                     jAlert('Fee inserted Successfully with receipt No ' + msg.d + '', 'Message', function () {
                         $("#txtReceipt")[0].value = msg.d;
                     });
                 }
                 else {
                     jAlert('Error Occured.Please try Again', 'Message', function () {
                     });
                 }
             },
             error: function (msg) {
                 jAlert('Error Occured.Please try Again', 'Message', function () {
                 });
             }
         });
     }


     function GetReceipt() {
         $.ajax({
             type: "POST",
             data: "{ReceiptNo:'" + $('#txtReceipt')[0].value + "',RadioVal:'" + $('input[name=CheckType]:checked').val() + "'}",
             url: "HostelFeeEntry.aspx/GetHostelReceipt",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 if (msg.d == "[]") {
                     jAlert('Receord Not Found', 'Message', function () {
                     });
                 }
                 else {
                     $("#txtapplicant").val(JSON.parse(msg.d)[0].StudentCode);
                     $("#txtsurname").val(JSON.parse(msg.d)[0].Surname);
                     $("#txtname").val(JSON.parse(msg.d)[0].Name);
                     $("#txtfathername").val(JSON.parse(msg.d)[0].FatherName);

                     $("#txtTotalFee").val(JSON.parse(msg.d)[0].TotalFees);
                     $("#txtConcession").val(JSON.parse(msg.d)[0].Concession);
                     $("#txtNetfee").val(JSON.parse(msg.d)[0].NetFee);
                     $("#txtPaidFee").val(JSON.parse(msg.d)[0].ReceiptAmount);

                     $("#txtbatch").val(JSON.parse(msg.d)[0].batch);
                     $("#txtclass").val(JSON.parse(msg.d)[0].class_name);
                     $("#txtdivision").val(JSON.parse(msg.d)[0].division);

                     //getTotalPaid();
                     getPreviousPaidUpdate();

                     if (JSON.parse(msg.d)[0].PayMode != "1") {
                         $("#txtBank").val(JSON.parse(msg.d)[0].BankName);
                         $("#txtBranch").val(JSON.parse(msg.d)[0].BranchName);
                         $("#txtNo").val(JSON.parse(msg.d)[0].ChequeDDNO);
                         $("#txtChequeDate").val(JSON.parse(msg.d)[0].ChequeDate);

                         if (JSON.parse(msg.d)[0].PayMode == "2") {
                             $("#rbtCheque").attr("checked", true);
                         }
                         else if (JSON.parse(msg.d)[0].PayMode == "3") {
                             $("#rbtDD").attr("checked", true);
                         }
                         else if (JSON.parse(msg.d)[0].PayMode == "4") {
                             $("#rbtCard").attr("checked", true);
                         }

                         TogglePayment(JSON.parse(msg.d)[0].PayMode);
                     }
                 }
             },
             error: function (msg) {
                 jAlert('Error Occured.Please try Again', 'Message', function () {
                 });
             }
         });
     }

     function getPreviousPaidUpdate() {
         $.ajax({
             type: "POST",
             data: "{ID:'" + $('#txtapplicant')[0].value + "',RadioVal:'" + $('input[name=CheckType]:checked').val() + "',ReceiptNo:'" + $('#txtReceipt')[0].value + "'}",
             url: "HostelFeeEntry.aspx/GetTotalPaidForUpdate",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 //$("#txtPreviousPaid")[0].value = a;

                 $("#txtPreviousPaid").val(JSON.parse(msg.d)[0].TotalReceipt);
                 $("#hiddenPrevious").val(JSON.parse(msg.d)[0].TotalPaid);

                 CalculateFee();
             },
             error: function (msg) {
             }
         });
     }

     function TogglePayment(control) {
         debugger;
         //var a = control.value;
         //alert(a);
         if (control == "1") {
             $("#PaymentEntryRow").hide();
             $("#PaymentRow").hide();
         }
         else if (control == "2") {
             $("#PaymentEntryRow").show();
             $("#PaymentRow").show();

             $("#textcheque").html('CHEQUE NO');
             $("#textdate").html('CHEQUE DATE');
         }
         else if (control == "3") {
             $("#PaymentEntryRow").show();
             $("#PaymentRow").show();


             $("#textcheque").html('DD NO');
             $("#textdate").html('DD DATE');
         }
         else if (control == "4") {
             $("#PaymentEntryRow").show();
             $("#PaymentRow").show();


             $("#textcheque").html('CARD NO');
             $("#textdate").html('CARD DATE');
         }
     }

     //     function TogglePayment(control) {
     //         debugger;
     //         var a = control.value;
     //         //alert(a);
     //         if (a == "1") {
     //             $("#PaymentEntryRow").hide();
     //             $("#PaymentRow").hide();
     //         }
     //         else if (a == "2") {
     //             $("#PaymentEntryRow").show();
     //             $("#PaymentRow").show();

     //             $("#textcheque").html('CHEQUE NO');
     //             $("#textdate").html('CHEQUE DATE');
     //         }
     //         else if (a == "3") {
     //             $("#PaymentEntryRow").show();
     //             $("#PaymentRow").show();


     //             $("#textcheque").html('DD NO');
     //             $("#textdate").html('DD DATE');
     //         }
     //         else if (a == "4") {
     //             $("#PaymentEntryRow").show();
     //             $("#PaymentRow").show();


     //             $("#textcheque").html('CARD NO');
     //             $("#textdate").html('CARD DATE');
     //         }
     //     }


     function ToggelUpdate(control) {
         var a = control.value;
         if (a == "1") {
             $("#txtReceipt").attr('disabled', true);
             $("#txtapplicant").attr('disabled', false);
             $("#btnSubmit")[0].value = 'SUBMIT';
         }
         else if (a == "2") {

             $("#txtReceipt").attr('disabled', false);
             $("#txtReceipt").focus();
             $("#txtConcession").attr('disabled', true);
             $("#txtapplicant").attr('disabled', true);
             $("#btnSubmit")[0].value = 'UPDATE';
         }
     }

     function displayfile() {
         window.open('../reports/ReportViewer.aspx?FileName=HostelFeeReceipt.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
     }

     function ShowmodaldialogueBox() {
         $.ajax({
             type: "POST",
             data: "{ReceiptNo:'" + $('#txtReceipt')[0].value + "'}",
             url: "HostelFeeEntry.aspx/ViewFile",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 displayfile();
             },
             error: function (msg) {
                 jAlert("Error Occured.Please Try Again Later", "Message", function () {
                 });
             }
         });
     }


 </script>

 <%--=====================================================================HTML=======================================================================================--%>
    <input type="hidden" id='hiddenPrevious' value='0'/>
    <input type="hidden" id='hiddenbatchId' />
    <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Fee Collection >> <b> Hostel Fee </b></span>--%>

<div class="header"style="padding-left:0px;color:White;"> 
<center><table>
<tr>
        <td colspan='6' >
            <input type="radio" value="1" id="radioHostel" checked="checked" class="inputRadio" name="CheckType"  onclick='fnRedirect();' /> <span style=" font-family:Book Antiqua;">HOSTEL</span>
            <input type="radio" value="2" id="radioMess"  class="inputRadio" name="CheckType" onclick='fnRedirect();' /> <span style=" font-family:Book Antiqua;">MESS</span>
        </td>
        </tr>
</table></center>
</div>

<div class="header" style="background-color:#D6E5F5;padding-left:0px;color:White;">
<center>
<table>
 <tr>
        <td colspan='6' >
            <input type="radio" value="1" id="radioAdd" class="inputRadio" name="Chknewupdate" checked="checked" onclick='ToggelUpdate(this);' /> <span style=" font-family:Book Antiqua;">Add</span>
            <input type="radio" value="2" id="radioUpdate"  class="inputRadio" name="Chknewupdate" onclick='ToggelUpdate(this);'/> <span style=" font-family:Book Antiqua;">Update</span>
        </td>
        </tr>
</table>
</center>
</div>

    <table style="width:100%; padding: 1px 5px 4px 8px; font-family:Book Antiqua;" class="data-table" id="tableAddition"
        align="center" border="0">
        
       
        <tr>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
                Date
            </td>
            <td style="vertical-align: middle; text-align: right;">
                <input type="text" class="form-control input-sm" id="txtDate" />
            </td>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
                Receipt No
            </td>
            <td style="vertical-align: middle; text-align: right;">
                <input type="text" class="form-control input-sm" id="txtReceipt" disabled="disabled" />
            </td>
            <td colspan='2'></td>
        </tr>
        <tr>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
                Student Code
            </td>
            <td class="style2">
                <input id="txtapplicant" class="form-control input-sm" />
            </td>
            <td>
                <input id="txtsurname" style="min-width: 200px; " class="form-control input-sm"
                    disabled="disabled" />
            </td>
            <td>
                <input id="txtname" style="min-width: 200px; " class="form-control input-sm"
                    disabled="disabled" />
            </td>
            <td>
                <input id="txtfathername" style="min-width: 200px; " class="form-control input-sm"
                    disabled="disabled" />
            </td>
            <td></td>
        </tr>
        <tr>
             <td style="vertical-align: middle; text-align: right; width: 35%;">
                Room No
            </td>
            <td style="vertical-align: middle; text-align: right;">
                <input type="text"  class="form-control input-sm" id="txtroom" disabled="disabled" style="width:200px" />
            </td>
            <td align="center">
                SurName
            </td>
            <td align="center">
                Student Name
            </td>
            <td align="center">
                Father Name
            </td>
            <td>
            </td>
        </tr>
           <tr>
         <td style="vertical-align: middle; text-align: right; width: 35%;">
               Section
            </td>
            <td style="vertical-align: middle; text-align: right;">
                <input type="text" class="form-control input-sm" id="txtbatch" disabled="disabled" />
            </td>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
                Standard
            </td>
            <td style="vertical-align: middle; text-align: right;">
                <input type="text" class="form-control input-sm" id="txtclass" disabled="disabled" />
            </td>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
               Division
            </td>
            <td style="vertical-align: middle; text-align: right;">
                <input type="text" class="form-control input-sm" id="txtdivision" disabled="disabled"  />
            </td>
        </tr>
        <tr>
         <td style="vertical-align: middle; text-align: right; width: 35%;">
                Total Fee
            </td>
            <td style="vertical-align: middle; text-align: right;">
                <input type="text" class="form-control input-sm" id="txtTotalFee" disabled="disabled" value='0'/>
            </td>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
                Concession Amount
            </td>
            <td style="vertical-align: middle; text-align: right;">
                <input type="text" class="form-control input-sm" id="txtConcession" value='0' onblur='CalculateFee();' />
            </td>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
                Net Payble
            </td>
            <td style="vertical-align: middle; text-align: right;">
                <input type="text"  class="form-control input-sm" id="txtNetfee" disabled="disabled" value='0' />
            </td>
        </tr>
         <tr>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
                Total Paid
            </td>
            <td style="vertical-align: middle; text-align: right;">
                <input type="text" class="form-control input-sm" id="txtPreviousPaid" disabled="disabled" value='0'/>
            </td>

            <td style="vertical-align: middle; text-align: right; width: 35%;">
                Fee Paid
            </td>
            <td style="vertical-align: middle; text-align: right;">
                <input type="text" class="form-control input-sm" id="txtPaidFee" value='0' onblur='CalculateFee();'/>
            </td>
            <td style="vertical-align: middle; text-align: right; width: 35%;">
                Balance
            </td>
            <td style="vertical-align: middle; text-align: right; ">
                <input type="text" class="form-control input-sm" id="txtBalance" disabled="disabled" value='0' style="width:150px" />
            </td>
        </tr>
       
        <tr>
            <td colspan='6' align="center">
                <input type="radio" value="1" id="rbtCash" onclick='TogglePayment(1);' class="inputRadio" name="Paymode" checked="checked" /> CASH &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtCheque" onclick='TogglePayment(2);' class="inputRadio" name="Paymode" /> CHEQUE &nbsp;&nbsp;&nbsp;
                <input type="radio" value="3" id="rbtDD" onclick='TogglePayment(3);'  class="inputRadio" name="Paymode" style="display:none;" /><span style="display:none;" >DEMAND DRAFT(DD) &nbsp;&nbsp;&nbsp;</span> 
                <input type="radio" value="4" id="rbtCard" onclick='TogglePayment(4);' class="inputRadio" name="Paymode" /> ONLINE
            </td>
        </tr>
        <tr id='PaymentRow'>
            <td style="vertical-align: middle; text-align: center; width: 10%;"></td>
            <td style="vertical-align: middle; text-align: center; width: 20%;">BANK NAME</td>
            <td style="vertical-align: middle; text-align: center; width: 20%;">BRANCH NAME</td>
            <td style="vertical-align: middle; text-align: center; width: 20%;" id='textcheque' >CHEQUE NO</td>
            <td style="vertical-align: middle; text-align: center; width: 20%;" id='textdate'>CHEQUE DATE</td>
            <td style="vertical-align: middle; text-align: center; width: 10%;"></td>
        </tr>
        <tr id='PaymentEntryRow'>
            <td style="vertical-align: middle; text-align: right; width: 10%;"></td>
            <td style="vertical-align: middle; text-align: right; width: 20%;">
                <input type="text" class="form-control input-sm" id="txtBank" />
            </td>
            <td style="vertical-align: middle; text-align: right; width: 20%;">
                <input type="text" class="form-control input-sm" id="txtBranch" />
            </td>
            <td style="vertical-align: middle; text-align: right; width: 20%;">
                <input type="text" class="form-control input-sm" id="txtNo" />
            </td>
            <td style="vertical-align: middle; text-align: right; width: 20%;">
                <input type="text" class="form-control input-sm" id="txtChequeDate" placeholder='DD/MM/YYYY' />
            </td>
            <td style="vertical-align: middle; text-align: right; width: 10%;"></td>
        </tr>
        <tr>
            <td colspan="6" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" onclick='fnInsert();'/>
                <input type="button" class="btn btn-warning btn-sm" id="btnprint" value="PRINT" onclick="ShowmodaldialogueBox();" />
                <input type="button" class="btn btn-danger btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn btn-primary btn-sm" style="background-color:Gray;" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>

    </table>

</asp:Content>

