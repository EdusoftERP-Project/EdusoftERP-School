<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="NGO_Gift_Amount_Entry.aspx.cs" Inherits="Account_NGO_Gift_Amount_Entry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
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
         $('#txtaddress').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
         $('#txtaddress')[0].value = fngetDate();
         $('#txtdatecheque').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
         $('#txtdatecheque')[0].value = fngetDate();
         $('#trcheque').hide();
         $('#table1').show();
         $('#autocompleteTable').hide();
     });
     function OnRadioClick(radio) {
         if (radio.value == 1) {
             $('#table1').show();
             $('#autocompleteTable').hide();
         }
         else {
             $('#table1').hide();
             $('#autocompleteTable').show();
             getexistingdetails();
         }
     }
     function OnRadioPayment(radio) {
         if (radio.value == 6) {
             $('#trcheque').show();
             $('#autocompleteTable').hide();
         }
         else {
             $('#trcheque').hide();
             $('#autocompleteTable').hide();
             $('#txtbankname')[0].value = "";
             $('#txtchequebrach')[0].value = "";
             $('#txtdatecheque')[0].value = fngetDate();
             $('#txtchequeno')[0].value = "";
             $('#hiddenbank2')[0].value = "";
         }
     }
     $('#txtbankname').bind('keyup', function (e) {
         if ($('#txtbankname')[0].value != "") {
             if ($('#txtbankname')[0].value.length >= 1) {
                 fnexistingbankdetails($('#txtbankname'));
             }
         }
     });
     function fnexistingbankdetails(control) {
         $.ajax({
             type: "Post",
             url: "NGO_Gift_Amount_Entry.aspx/GetBankName1",
             data: "{BankName:'" + $('#txtbankname')[0].value + "'}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 $('#txtbankname').autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {

                            var loc_array = ui.item.value.split('|');
                            $('#hiddenbank2')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtbankname')[0].value = LTrim(RTrim(loc_array[1]));
                            $('#txtchequebrach')[0].value = LTrim(RTrim(loc_array[2]));
                            //$('#Text1')[0].value = $('#txtcompanyname')[0].value;
                            return false;
                        }
                    });
             },
             error: function (r) {
                 jAlert('Error Describtion:' + r.d, 'Error Message')
             }
         });
     }

     function fninsertCompanyExpensedetails() {
         debugger;
         var ListDetails = [
            $('#txtaddress')[0].value, //0
            $('#txtcompanyname')[0].value, //1
            $('#txtcompanyaddress')[0].value, //2
            $('#txtcontact')[0].value, //3
            $('#txtemail')[0].value, //4
            $('#txtAmount')[0].value, //5
            $('#txtbankname')[0].value, //6
            $('#txtchequebrach')[0].value, //7
            $('#txtdatecheque')[0].value, //8
            $('#txtchequeno')[0].value, //9
            $('input[name=radiobutton]:checked').val(), //10
            $('input[name=radiobuttonpayment]:checked').val(), //11
            $('#hiddenbank2')[0].value, //12
            $('#hiddendetailsId')[0].value
            ];
         var jsonText = JSON.stringify({ ilist: ListDetails });
         $.ajax({
             type: "POST",
             url: "NGO_Gift_Amount_Entry.aspx/InsertDetialeUpdate",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             data: jsonText,
             success: function (msg) {
                 if (msg.d.length > 0) {
                     if (msg.d == "100") {
                         jAlert('Record Inserted', 'Information Message', function (r) {
                         });
                     }
                     if (msg.d == "150") {
                         jAlert('Record not Inserted', 'Information Message', function (r) {
                         });
                     }
                     if (msg.d == "50") {
                         jAlert('Record Updated', 'Information Message', function (r) {
                         });
                     }
                     if (msg.d == "200") {
                         jAlert('Record not Inserted', 'Information Message', function (r) {
                         });
                     }
                 }
             },
             error: function (r) {
                 jAlert('Error Describtion:' + r.d, 'Error Message')
             }
         });
     }
     function getexistingdetails() {
         $.ajax({
             type: "POST",
             url: "NGO_Gift_Amount_Entry.aspx/getexistingdetails",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             data: "{}",
             success: function (msg) {
                 if (msg.d.length > 0) {
                     debugger;
                     $('#autocompleteTable').find("tr:gt(0)").remove();
                     $.each(msg.d, function (index, item) {
                         debugger;
                         $('#autocompleteTable').show();
                         $('#autocompleteTable').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='left'>" + (item.Name).toUpperCase() + "</td><td align='center'>" + item.Date + "</td><td align='center'>" + item.Amount + ".00</td><td align='left'>" + (item.Arrival_AMPM).toUpperCase() + "</td><td align='center'>" + item.BankName + "</td><td align='center'>" + item.Departure_AMPM + "</td><td align='center'><button type='button' Id='download' class='btn btn-primary' onclick=updatedetailsid('" + encodeURI(item.ID) + "');>Edit</button></td></tr>");
                         //                        $('#autocompleteTable').append"<tr><td>"+item.+"</tr></td>");
                     });
                 }
                 else {
                     jAlert('Record not found', 'Information Message')
                     $('#autocompleteTable').hide();
                 }
             },
             error: function (msg) {
                 jAlert('Error Describtion:' + msg.d, 'Error Message', function (r) {
                 });
             }
         });
     }
     function ShowmodaldialogueBox() {
         $('#wait').show();
         debugger;
         $.ajax({
             type: "POST",
             url: "NGO_Gift_Amount_Entry.aspx/ViewFile",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function () {
                 $('#wait').hide();
                 window.open('../Reports/ReportViewer.aspx?FileName=NGO_Gift_Amount_Receipt.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

             },
             error: function () {

                 $('#btndownload').attr('disabled', 'disabled');
                 //$('#btnview').attr('disabled', 'disabled');
                 $('#wait').hide();
             }
         });
     }
     function updatedetailsid(code) {
         $('#hiddendetailsId')[0].value = code;
         $.ajax({
             type: "POST",
             url: "NGO_Gift_Amount_Entry.aspx/getexistingdetailsbyId",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             data: "{ID:'" + code + "'}",
             success: function (msg) {
                 if (msg.d.length > 0) {
                     debugger;
                     $('#table1').show();
                     $('#autocompleteTable').hide();
                     $('#txtaddress')[0].value = msg.d[0].Date;
                     $('#txtcompanyname')[0].value = msg.d[0].Name;
                     $('#txtcompanyaddress')[0].value = msg.d[0].Address;
                     $('#txtcontact')[0].value = msg.d[0].ContactNo;
                     $('#txtemail')[0].value = msg.d[0].Email;
                     $('#txtAmount')[0].value = msg.d[0].Amount;
                     $('#btnsubmit')[0].value = "Update";

                     if (msg.d[0].Arrival_AMPM == "6") {
                         $('#chequeradio').prop('checked', true);
                         $('#trcheque').show();
                         $('#txtbankname')[0].value = msg.d[0].BankName;
                         $('#txtchequebrach')[0].value = msg.d[0].BranchName;
                         $('#txtdatecheque')[0].value = msg.d[0].ChequeDate;
                         $('#txtchequeno')[0].value = msg.d[0].Departure_AMPM;
                         $('#hiddenbank2')[0].value = msg.d[0].ID;
                     }
                     else {
                         $('#cashradio').prop('checked', true);
                     }


                 }
             },
             error: function (msg) {
                 jAlert('Error Describtion:' + msg.d, 'Error Message', function (r) {
                 });
             }
         });
     }

    </script>
<input type="hidden" id="hiddenbank2" enableviewstate="true" />
    <input type="hidden" id="hiddendetailsId" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account Entry >>NGO/Gift Amount Entry </span>
    <div class="header" style="background-color: #060613; color: FloralWhite;">
        <label class="rbtnew">
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                name="radiobutton" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua;">ADDITION</span></label>&nbsp;&nbsp;
        <label class="rbtexisting">
            <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
                name="radiobutton" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua;">UPDATION</span></label>&nbsp;&nbsp;
    </div>
    <table class="table table-striped table-condensed" id="table1" style="width: 100%">
        <tr>
            <td class="col-sm-2" align="right" style="width: 25%;">
                Date
            </td>
            <td>
                <input id="txtaddress" style="width: 13%;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                    class="form-control input-sm" />
            </td>
        </tr>
        <tr>
            <td class="col-sm-2" align="right" style="width: 25%;">
               Client Name
            </td>
            <td>
                <input id="txtcompanyname" style="width: 40%;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                    class="form-control input-sm" />
            </td>
        </tr>
        <tr>
            <td class="col-sm-2" align="right" style="width: 25%;">
              Client Address
            </td>
            <td>
                <input id="txtcompanyaddress" class="form-control input-sm" style="width: 80%; text-transform: uppercase;" />
            </td>
        </tr>
        <tr>
            <td style="width: 25%;" align="right">
               Client Contact No&nbsp;
            </td>
            <td>
                <input id="txtcontact" style="width: 13%;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                    class="form-control input-sm text-right" maxlength="10" onkeydown="fnNumericvalidation(this);" />
            </td>
        </tr>
        <tr>
            <td style="width: 40%;" align="right">
                Email Id&nbsp;
            </td>
            <td>
                <input id="txtemail" style="width: 30%;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                    class="form-control input-sm " />
            </td>
        </tr>
        <tr>
            <td class="col-sm-2" align="right" style="width: 25%;">
               Donate Amount&nbsp;
            </td>
            <td>
                <input id="txtAmount" style="width: 11%;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                    class="form-control input-sm text-right" value="0.00" />
            </td>
        </tr>
        <tr>
            <td colspan='2'>
                <div class="header" <%--style="background-color: #D6E5F5; color: #050D14;"--%>>
                    <b>PAYMENT MODE</b>
                </div>
            </td>
        </tr>
        <tr id="trpayment">
            <td align="center" colspan="2"  style=" padding-right: 211px;">
                <label class="cash">
                    <input type="radio" value="5" id="cashradio" checked="checked" class="inputRadio"
                        onclick="OnRadioPayment(this);" name="radiobuttonpayment" />&nbsp;&nbsp;CASH</label>&nbsp;&nbsp;
                <label class="Departure_AMPM">
                    <input type="radio" value="6" id="chequeradio" class="inputRadio" onclick="OnRadioPayment(this);"
                        name="radiobuttonpayment" />&nbsp;&nbsp;CHEQUE</label>&nbsp;&nbsp;
            </td>
        </tr>
        <tr id="trcheque">
            <td colspan='2'>
                <table class="table table-striped table-condensed" id="tablecheque" style="width: 100%;">
                    <tr>
                        <td colspan='4'>
                            <div class="header" <%--style="background-color: #D6E5F5; color: #050D14;--%>">
                                <b>FOR CHEQUE</b>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 25%;" align="right">
                            Bank Name&nbsp;
                        </td>
                        <td>
                            <input id="txtbankname" style="width: 90%;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                                class="form-control input-sm " align="right" />
                        </td>
<%--                    </tr>
                    <tr>--%>
                        <td style="width: 25%;" align="right">
                            Brach&nbsp;
                        </td>
                        <td>
                            <input id="txtchequebrach" style="width: 90%;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                                class="form-control input-sm " align="left" />
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 25%;" align="right">
                            Date&nbsp;
                        </td>
                        <td>
                            <input id="txtdatecheque" style="width: 40%;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                                class="form-control input-sm" align="left"/>
                        </td>
<%--                    </tr>
                    <tr>--%>
                        <td style="width: 25%;" align="right">
                            Cheque No&nbsp;
                        </td>
                        <td>
                            <input id="txtchequeno" style="width: 40%;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                                class="form-control input-sm text-right" maxlength="6" onkeydown="fnNumericvalidation(this);" align="left"/>
                        </td>
                        
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td align="center" colspan="4"  style="padding-right: 163px;">
                <input class="button" id="del" value="Delete" type="button" onclick="EditAccount();"
                    style="display: none;" />

                <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertCompanyExpensedetails();" />
                <input type="button" value="Receipt" class="btn btn-info" id="btnView"  onclick="ShowmodaldialogueBox();"  />
                <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="window.location='../Account/NGO_Gift_Amount_Entry.aspx'" />
                <input class="button" id="Button1" value="Exit" type="button"style="background-color:lightgrey" onclick="window.location='../Home/HomPg.aspx'" />
            </td>
        </tr>
    </table>
    <table id="autocompleteTable" class="data-table" align="center" style="width: 100%;">
        <tr style="width: 70%; color:Blue;">
            <td style="width: 7%;" align="center">
                <b>Sr No.</b>
            </td>
            <td style="width: 15%;" align="center">
                <b>NAME</b>
            </td>
            <td style="width: 7%" align="center">
                <b>DATE</b>
            </td>
            <td style="width: 10%;" align="center">
                <b>AMOUNT</b>
            </td>
            <td style="width: 10%;" align="center">
                <b>PAYMENT MODE</b>
            </td>
            <td style="width: 20%;" align="center">
                <b>BANK NAME</b>
            </td>
            <td style="width: 10%;" align="center">
                <b>CHEQUE</b>
            </td>
            <td style="width: 10%;" align="center">
                <%--<b>Amount Date</b>--%>
            </td>
        </tr>
    </table>
   
</asp:Content>

