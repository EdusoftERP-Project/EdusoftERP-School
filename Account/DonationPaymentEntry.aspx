<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="DonationPaymentEntry.aspx.cs" Inherits="Account_DonationPaymentEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />   
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script>  
<script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jquery.maskedinput/1.4.1/jquery.maskedinput.js"></script>  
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

 <script type="text/javascript" language="javascript">
     $(document).ready(function () {

         $('#txtAmount').change(function () {
             $(this).val(parseFloat($(this).val()).toFixed(2))
         });
             
         $('#txtChequeNo').attr('maxlength', '6');
         $('#txtChequeNo').off('keydown').on('keydown', function (e) {
             fnNumericvalidation1(this);
         });



         GetExpanditureType();
         GetBankList();
         //$(".rowChequeInfo1").hide();
         $("#ddlBranch").on("change", function () {
             debugger;
             if ($("#ddlBranch").val() != "0") {
                 $.ajax({
                     type: "POST",
                     data: "{BankName: '" + $("#ddlbankname").val() + "', Branch: '" + $("#ddlBranch").val() + "'}",
                     url: "DonationPaymentEntry.aspx/GetAccountNumbers",
                     contentType: "application/json;charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         $("#ddlAccountNumber").find("option").empty();
                         $("#ddlAccountNumber").find("option").append("<option value='0'>--SELECT--</option>");
                         var branch = JSON.parse(msg.d);
                         $.each(branch, function (index, obj) {
                             $("#ddlAccountNumber").append("<option value='" + obj.AccountNo + "'>" + obj.AccountNo + "</option>");
                         });
                     },
                     error: function (msg) {
                         console.log(msg);
                     }
                 });
             }
         });



         $("#ddlbankname").on("change", function () {
             debugger;
             if ($("#ddlbankname").val() != "0") {
                 $.ajax({
                     type: "POST",
                     data: "{BankId: '" + $("#ddlbankname").val() + "'}",
                     url: "DonationPaymentEntry.aspx/GetBranchList1",
                     contentType: "application/json;charset=utf-8",
                     dataType: "json",
                     success: function (msg) {

                         $("#ddlBranch").find("option").empty();
                         $("#ddlBranch").find("option").append("<option value='0'>--SELECT--</option>");
                         var branch = JSON.parse(msg.d);
                         $.each(branch, function (index, obj) {
                             $("#ddlBranch").append("<option value='" + obj.Branch + "'>" + obj.Branch + "</option>");
                         });
                     },
                     error: function (msg) {
                         console.log(msg);
                     }
                 });
             }
         });


         //$(".rowChequeInfo").show();
         $("#rbtAddition").attr("selected", true);
         $("#rbtUpdation").attr("selected", false);
         //$(".rowRegular").hide();
         //$(".rowChequeInfo").show();

         $(".rowRegular").hide();
         $(".rowChequeInfo").show();
         $(".rowChequeInfo1").show();
         $("#tdcheque").show();
         $("#tddd").hide();
         $("#tdref").hide();
         $('#Radio21').attr('checked', 'checked');
         $('#Radio11').prop('checked', null);
         $('#Radio1').prop('checked', null);
         $('#Radio2').prop('checked', null);

         $("#txtChequeDate").click(function () {
             return validateDate($("#txtdate")[0].value, "#txtdate");
         });
         fnGetExistingReceiptDetails();
         // $('#txtexpenditurecode')[0].value = "0";
         $("#txtChequeDate").blur(function () {
             if ($("#txtChequeDate")[0].value != "")
                 return validateDate($("#txtdate")[0].value, "#txtdate");
             else
                 $("#txtChequeDate").focus();
         });
         $('#txtdate')[0].value = fngetDate();
         $('#txtdate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
         $("#txtChequeDate")[0].value = fngetDate();
        // $("#txtChequeDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
         
         $("#txtdate").click(function () {
             return validateDate($("#txtdate")[0].value, "#txtdate");
         });
         $("#txtdate").blur(function () {
             if ($("#txtdate")[0].value != "")
                 return validateDate($("#txtdate")[0].value, "#txtdate");
             else
                 $("#txtdate").focus();
         });

        

         $('#txtexpenditurename').focus();
         $('#txtexpenditurecode').bind('keydown', function (e) {
             if ($('input[name=radiobutton]:checked').val() == "2") {
                 if ($('#txtexpenditurecode')[0].value != "") {

                     fnGetExistingReceiptDetails();

                 }
             }
         });

     });

     function fnGetExistingReceiptAtferSubmit() {
         debugger;
         debugger;
         $.ajax({
             type: "POST",
             data: "{}",
             url: "DonationPaymentEntry.aspx/fnGetExistingReceiptAtferSubmit",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {

                 $("#txtexpenditurecode").find("option").empty();
                 //  $("#txtexpenditurecode").find("option").append("<option value='0'>--SELECT--</option>");
                 var branch = JSON.parse(msg.d);
                 $.each(branch, function (index, obj) {
                     $("#txtexpenditurecode").append("<option value='" + obj.ID + "'>" + obj.ID + "</option>");
                 });
             },
             error: function (msg) {
                 console.log(msg);
             }
         });
     }

     function fnGetExistingReceiptDetails() {
         debugger;
         debugger;
         $.ajax({
             type: "POST",
             data: "{}",
             url: "DonationPaymentEntry.aspx/fnGetExistingReceiptDetails",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {

                 $("#txtexpenditurecode").find("option").empty();
                 //  $("#txtexpenditurecode").find("option").append("<option value='0'>--SELECT--</option>");
                 var branch = JSON.parse(msg.d);
                 $.each(branch, function (index, obj) {
                     // $("#txtexpenditurecode").append("<option value='" + obj.ID + "'>" + obj.ID + "</option>");
                     $("#txtexpenditurecode")[0].value = obj.ID;
                     // $('#txtexpenditurecode')[0].value = "0";
                 });
             },
             error: function (msg) {
                 console.log(msg);
             }
         });
     }

     function GetExpanditureType() {
         debugger;
         $.ajax({
             type: "POST",
             data: "{}",
             url: "DonationPaymentEntry.aspx/GetBranchList",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {

                 $("#ddlBank").find("option").empty();
                 $("#ddlBank").find("option").append("<option value='0'>--SELECT--</option>");
                 var branch = JSON.parse(msg.d);
                 $.each(branch, function (index, obj) {
                     $("#ddlBank").append("<option value='" + obj.Expenditure_code + "'>" + obj.Expenditure_Name + "</option>");
                 });
             },
             error: function (msg) {
                 console.log(msg);
             }
         });
     }

     function GetBankList() {
         $.ajax({
             type: "POST",
             data: "{}",
             url: "DonationPaymentEntry.aspx/GetBankList",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 $("#ddlbankname").find("option").empty();
                 $("#ddlbankname").find("option").append("<option value='0'>--SELECT--</option>");
                 var banks = JSON.parse(msg.d);
                 $.each(banks, function (index, obj) {
                     $("#ddlbankname").append("<option >" + obj.BankName + "</option>");
                 });
             },
             error: function (msg) {
                 console.log(msg);
             }
         });
     };



    
     function OnRadioClick1(ratio) {
         debugger;
         
         if (ratio.value == "1") {
             //                // rowRegularnewname
             $(".rowRegular").hide();
             $(".rowChequeInfo").show();
             $(".rowChequeInfo1").hide();
             $('#Radio11').attr('checked', 'checked');
             $('#Radio21').prop('checked', null);
             $('#Radio1').prop('checked', null);
             $('#Radio2').prop('checked', null);
             //                $(".rowChequeInfo").show();
             //                $(".rowRegular").hide();
             //                $("#idd").show();
         }
         else if (ratio.value == "3") {
             //                // rowRegularnewname
             $(".rowRegular").hide();
             $(".rowChequeInfo").show();
             $(".rowChequeInfo1").show();
             $("#tdcheque").hide();
             $("#tddd").hide();
             $("#tdref").show();
             $('#Radio2').attr('checked', 'checked');
             $('#Radio11').prop('checked', null);
             $('#Radio21').prop('checked', null);
             $('#Radio1').prop('checked', null);
             //                $(".rowChequeInfo").show();
             //                $(".rowRegular").hide();
             //                $("#idd").show();
             
             $('#txtChequeNo').attr('maxlength', '16');
             $('#txtChequeNo').off('keydown'); // REMOVE ALL VALIDATION
             console.log("LETTERS + NUMBERS OK"); // DEBUG
         }
         else if (ratio.value == "4") {
             //                // rowRegularnewname
             $(".rowRegular").hide();
             $(".rowChequeInfo").show();
             $(".rowChequeInfo1").show();
             $("#tdcheque").hide();
             $("#tddd").show();
             $("#tdref").hide();
             $('#Radio1').attr('checked', 'checked');
             $('#Radio11').prop('checked', null);
             $('#Radio21').prop('checked', null);
             $('#Radio2').prop('checked', null);
             //                $(".rowChequeInfo").show();
             //                $(".rowRegular").hide();
             //                $("#idd").show();
            
             $('#txtChequeNo').attr('maxlength', '16');
             $('#txtChequeNo').off('keydown'); // REMOVE ALL VALIDATION
             console.log("LETTERS + NUMBERS OK"); // DEBUG
         }
         else {
             // $(".rowRegular").show();
             //                $("#idd").show();
             //                $("#newname").hide();
             $(".rowRegular").hide();
             $(".rowChequeInfo").show();
             $(".rowChequeInfo1").show();
             $("#tdcheque").show();
             $("#tddd").hide();
             $("#tdref").hide();
             $('#Radio21').attr('checked', 'checked');
             $('#Radio11').prop('checked', null);
             $('#Radio1').prop('checked', null);
             $('#Radio2').prop('checked', null);

             // NEW: Cheque - maxlength=6 + numeric validation           
             $('#txtChequeNo').attr('maxlength', '6');
             $('#txtChequeNo').off('keydown').on('keydown', function (e) {
                 console.log("NUMBERS ONLY"); // DEBUG
                 return fnNumericvalidation1(this);
             });

             
             //                $(".rowRegular").show();
             //                $(".rowChequeInfo").hide();
         }
     }

     function fninsertexpendituredetails() {
         $('#btnsubmit').attr('disabled', 'disabled');
         //$('#btnview').attr('disabled', 'disabled');
         debugger;

         if ($('#ddlBank')[0].value == "") {
             jAlert('Please enter Name ', 'Warning Message', function (r) {
                 $('#txtname').focus();
             });
             return;
         }
          else if ($('#txtAmount')[0].value == "") {
             jAlert('Please enter Amount Type', 'Warning Message', function (r) {
                 $('#txtAmount').focus();
             });
             return;
         }

         var ListDetails = [                         
               $('input[name=radiobutton]:checked').val(),             //0  addtion/up
               $('input[name=radiobutton1]:checked').val(),          //1 cash/cheque
               $('#txtdate')[0].value,                              //2 date
               $('#txtAmount')[0].value,                           //3
               $('#txtDescription')[0].value,                     //4
               $('#ddlbankname')[0].value,                   //5
               $('#ddlBranch')[0].value,                    //6
               $('#ddlAccountNumber')[0].value,            //7
               
                $('#ddlBank')[0].value,                                  //8
                $('#txtexpenditurecode')[0].value, //9
                $('#Text1')[0].value, //10
                $('#txtChequeNo')[0].value
               ];
         var jsonText = JSON.stringify({ ilist: ListDetails });
         $.ajax({
             type: "POST",
             data: jsonText,
             url: "DonationPaymentEntry.aspx/InsertupdateExpenditureDetails",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 if (msg.d != "") {
                     if (msg.d != "Error") {
                         switch (msg.d) {
                             case "150":
                                 jAlert('Donation details already exists.', 'Information Message', function (r) {
                                 });
                                 break;
                             case "100":
                                 jAlert('Donation details inserted.', 'Information Message', function (r) {
                                     $('#btnsubmit').prop('disabled', 'disabled');
                                 });
                                 break;
                             case "50":
                                 jAlert('Donation details updated.', 'Information Message', function (r) {
                                 });
                                 break;
                             default:
                                 jAlert('Donation details not updated.', 'Information Message', function (r) {
                                 });
                                 break;
                         }
                     }
                     else {
                         jAlert('Error occured while inserting Donation details', 'Error Message', function (r) {
                         });
                         return;
                     }
                 }
                 else {
                     jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
                     });
                     return;
                 }
             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                 });
                 return;
                 $('#btnsubmit').attr('disabled', 'disabled');
                 $('#btndisplay').attr('disabled', 'disabled');
             }
         });
         // $('#btnsubmit').prop('disabled', 'disabled');

     }
     function fngetExpenditureName(control) {
         $.ajax({
             type: "POST",
             url: "../MasterPage/Default.aspx/GetExpenditure_NamewithDetails",
             data: "{}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 $(control).autocomplete({ source: msg.d,
                     select: function (event, ui) {
                         var loc_array = ui.item.value.split('|');
                         $(control)[0].value = LTrim(RTrim(loc_array[1]));
                         $("#txtexpenditurecode")[0].value = LTrim(RTrim(loc_array[0]));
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
     function addTableRow(jQtable, msg) {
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
                             tds += "<td style='width:5%;'align='center' >";
                             tds += msg.d[z].FatherName;
                             tds += "</td>";
                             break;

                         case 2:
                             tds += "<td style='width:5%;'align='center' >";
                             if (z == 0)
                                 tds += msg.d[z].Name;
                             else if (msg.d[z].Name != msg.d[z - 1].Name)
                                 tds += msg.d[z].Name;
                             else tds += "-";
                             tds += "</td>";
                             break;
                     
                         case 3:
                             tds += "<td style='width:5%;'align='center' >";
                             tds += msg.d[z].BankName;
                             tds += "</td>";
                             break;
                         case 4:
                             tds += "<td style='width:5%;'align='center' >";
                             tds += msg.d[z].BranchName;
                             tds += "</td>";
                             break;

                         case 5:
                             tds += "<td style='width:5%;'align='center' >";
                             tds += msg.d[z].CreatedDate;
                             tds += "</td>";
                             break;

                         case 6:
                                   tds += "<td style='width:5%;'align='center' >";
                                   tds += msg.d[z].SurName;
                                   tds += "</td>";
                                    break;

                         case 7:
                             tds += "<td style='width:5%;'align='center' >";
                             tds += msg.d[z].FormNumber;
                             tds += "</td>";
                             break;

                         case 8:
                             tds += "<td style='width:5%; 'align='center' >";
                             var Access = '<%= Session["Access"] %>';
                             tds += "<a href='#' onclick='Update(" + msg.d[z].CollgCode + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-Update'></span></a>"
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
     }
     function fnGetExistingExpenditureDetails() {
         debugger;
         $('#autocompleteTable').show();
         //deleteRow('autocompleteTable');
         $.ajax({
             type: "POST",
             url: "DonationPaymentEntry.aspx/GetExistingExpenditureDetailsforAddtable",

             data: "",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 if (msg.d.length > 0) {
                     // $('#div1').hide();
                     $('#autocompleteTable').show();
                     // assignmentvalue(msg.d[0]);
                     deleteRow('autocompleteTable');
                     addTableRow('#autocompleteTable', msg);

                 }
                 else
                     jAlert('There is no record', 'Information Message', function (r) { $('#txtname').focus(); });
             },
             error: function () {
                 jAlert('Loading Error', 'Error Message', function (r) { });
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
     function assignmentvalue(item) {
         debugger;
        // $('#txtexpenditurecode')[0].value = item.CollgCode;
         $('#ddlBank')[0].value = item.Name;                               
         $('#txtdate')[0].value = item.FatherName;                           
         $('#txtAmount')[0].value = item.SurName;
         $('#txtDescription')[0].value = item.GRNumber;

//         $('#ddlbankname')[0].value = item.BankName;
//         
//         $('#ddlBranch')[0].value = item.BranchName;
//         $('#ddlAccountNumber')[0].value = item.CreatedDate;

         $("#ddlbankname").empty();
         $("#ddlbankname").append("<option value='" + (item.BankName) + "'>" + (item.BankName) + "</option>").attr("selected", "selected");

         $("#ddlBranch").empty();
         $("#ddlBranch").append("<option value='" + (item.BranchName) + "'>" + (item.BranchName) + "</option>").attr("selected", "selected");

         $("#ddlAccountNumber").empty();
         $("#ddlAccountNumber").append("<option value='" + (item.CreatedDate) + "'>" + (item.CreatedDate) + "</option>").attr("selected", "selected");

         $('#ddlbankname').attr('disabled', 'disabled');
         $('#ddlBranch').attr('disabled', 'disabled');
         $('#ddlAccountNumber').attr('disabled', 'disabled');
         $('#txtAmount').attr('disabled', 'disabled');



         $('#Text1')[0].value = item.DueDate;
                       
         if (item.FormNumber == 2) {
             $(".rowChequeInfo1").show();
             $("#tdcheque").show();
             $("#tddd").hide();
             $("#tdref").hide();
             $('#txtChequeNo')[0].value = item.ChequeDate;
             $('#Radio21')[0].checked = true;
            
         }

        else if (item.FormNumber == 3) {

            $(".rowChequeInfo1").show();
            $("#tdcheque").hide();
            $("#tddd").hide();
            $("#tdref").show();
            $('#txtChequeNo')[0].value = item.ChequeDate;
             $('#Radio2')[0].checked = true;
             
         }
         else if (item.FormNumber == 4) {
             $(".rowChequeInfo1").show();
             $("#tdcheque").hide();
             $("#tddd").show();
             $("#tdref").hide();
             $('#txtChequeNo')[0].value = item.ChequeDate;
             $('#Radio1')[0].checked = true;
             
         }
         else {
             $(".rowChequeInfo1").hide();
             $('#Radio11')[0].checked = true;
         }
         
     }
     
     function Update(CollgCode) {
         // $('#btnsubmit').attr('disabled', 'disabled');
         $('#btndisplay').attr('disabled', 'disabled');
         debugger;
         $.ajax({
             type: "POST",
             url: "DonationPaymentEntry.aspx/GetExistingExpenditureDetails",
             data: "{ReceptNo:'" + CollgCode + "'}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 if (msg.d.length > 0) {
                     $('#autocompleteTable').hide();
                     $('#table1').show();
                     assignmentvalue(msg.d[0]);

                 }
                 else
                     jAlert('There is no record', 'Information Message', function (r) {
                         $('#txtname').focus();
                     });
             },
             error: function () {
                 jAlert('Loading Error', 'Error Message', function (r) { $('#txtname').focus(); });
             }

         });
     }

     function Clear() {
         location.reload();
     }
     function AssignvalueTextBoxes(item) {
         $('#hiddenExpenditureCode')[0].value = item.ID;
         $('#txtexpenditurecode')[0].value = item.ID;
         $('#txtexpenditurename')[0].value = item.Name;
         $('#chkisselected')[0].value = item.ISBN;
         if (item.ISBN == 1) {
             $('#chkisselected')[0].checked = true;
         }
         else {
             $('#chkisselected')[0].checked = false;
         }
     }
     function OnRadioClick(ratio) {
         debugger;

         if (ratio.value == "2") {
             $('#table1').hide();
             $('#rbtexisting').attr('checked', 'checked');
             $('#rbtnew').prop('checked', null);

             $('#btnsubmit')[0].value = "UPDATE";
             fnGetExistingExpenditureDetails("0");
         }
         else {
             $('#btnsubmit')[0].value = "SUBMIT";
             $('#rbtnew').attr('checked', 'checked');
             $('#rbtexisting').prop('checked', null);

         

             window.location = '../Account/DonationPaymentEntry.aspx'

         }

         $('#txtexpenditurename').focus();
         
     }    
 </script>
    <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />    
    <input type="hidden" value="Master" class="pageHead" /> 
    <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >>Donation Payment Entry </span>
    <div id="div1">
        <table class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="5" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Add</span>&nbsp&nbsp<input type="radio"
                            value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;"> Update</span>
                </td>
            </tr>
        </table>
        <table class="data-table" id="table1">
            <tr>
                <td colspan="4" class="pagedivheader" align="center" style="text-transform:capitalize;"> 
                    Donation Payment Type Details
                </td>
            </tr>
            <td> 
            <input id="txtexpenditurecode" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" style="width: 10%; display:none" value="0" readonly="readonly" />
            </td>
            
            <tr>
                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize;" >
                Date
            </td>
            <td colspan="3">
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtdate" />
            </td>
            </tr>
            <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Given By Name
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 400px;" id="ddlBank" />
            </td>

            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Contact No.
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 200px;" id="Text1" maxlength="10" onkeydown="fnNumericvalidation1(this);" />
            </td>
            </tr>
            

            <tr  class="rowChequeInfo">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Bank Name
            </td>
            <td>
                <select class="form-control input-sm" id="ddlbankname" style="width: 200px;  text-transform:capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Branch
            </td>
            <td>
                <select class="form-control input-sm" id="ddlBranch" style="width: 200px;  text-transform:capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
        </tr>
          <tr class="rowChequeInfo">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Account Number
            </td>
            <td>
                <select class="form-control input-sm" id="ddlAccountNumber" style="width: 200px; text-transform:capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
           
           <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Amount (Rs.)
                 </td>
                <td colspan="3">
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtAmount" placeholder="0.00" onkeydown="fnNumericvalidation1(this);" />
            </td>

        </tr>
             <tr><td style="text-align: right;  text-transform:capitalize;">Payment Type</td>
                <td  style="text-transform:capitalize;">
                    <input type="radio" style="display:none;" value="1" id="Radio11"  class="inputRadio1" name="radiobutton1" 
                        onclick="OnRadioClick1(this);" /><%--Cash--%><input type="radio"
                            value="2" id="Radio21" class="inputRadio2" name="radiobutton1" checked="checked" onclick="OnRadioClick1(this);" />Cheque
                           <input type="radio"
                            value="4" id="Radio1" style="display:none;" class="inputRadio2" name="radiobutton1"  onclick="OnRadioClick1(this);" /><%--DD--%>
                            <input type="radio"
                            value="3" id="Radio2" class="inputRadio2" name="radiobutton1"  onclick="OnRadioClick1(this);" />ONLINE
                </td>

               
           
            </tr>

             
        <tr class="rowChequeInfo1" id="newcheque">
            <td class="style1" id="tdcheque" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Cheque No.
            </td>
            <td class="style1" id="tddd" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                DD No.
            </td>
            <td class="style1" id="tdref" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Reference No.
            </td>
           <td>
    <input type="text" class="form-control input-sm" style="width: 200px;" id="txtChequeNo" />
</td>
            </tr>
       

           <tr>
               <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Description
            </td>
            <td colspan="3">
                <textarea class="form-control input-sm" style="width: 350px;" rows="4" id="txtDescription"></textarea>
            </td>
            </tr>
       
            <tr>
                <td align="center" colspan="4">
                    <input class="btn btn-success" id="btnsubmit" value="Submit" type="button" onclick="fninsertexpendituredetails();" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-info" id="btnclear" value="Clear" type="button" onclick="Clear()" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-warning" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                     <input class="btn btn-yellow" id="btndisplay" value="Generate" type="button" onclick="ShowmodaldialogueBox();" style="display:none"; />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 90%; display: none;">
            <tr style="width: 70%; color:Blue;">
                <td style="width: 5%;  text-transform:capitalize;" align="center">
                    Sr No
                </td>
                <td style="width: 5%;  text-transform:capitalize;" align="center">
                   Date
                </td>
                <td style="width: 5%;  text-transform:capitalize;" align="center">
                Given By Name
                </td>
                <td style="width: 5%;  text-transform:capitalize;" align="center">
                Bank
                </td>
                <td style="width: 5%;  text-transform:capitalize;" align="center">
                Branch
                </td>
                <td style="width: 5%;  text-transform:capitalize;" align="center">
                Account No.
                </td>
                <td style="width: 5%;  text-transform:capitalize;" align="center">
                    Amount
                </td>
                <td style="width: 5%;  text-transform:capitalize;" align="center">
                    Mode
                </td>

                <td style="width: 5%;  text-transform:capitalize;" align="center">
                    Edit
                </td>
            </tr>
        </table>
     </div>
</asp:Content>

