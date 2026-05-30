<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="OldBillPaymentEntry.aspx.cs" Inherits="Account_OldBillPaymentEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />


     <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/sweetalert/2.1.2/sweetalert.min.js"> </script>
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

    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            

            $('#txtchequeamount').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
            });

            $('#txtPreviousPaidAmount').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
            });


            $('#txtcashamount').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
            });


            BindAcadmicyear();

         
            $('#txtbilldate').prop('disabled', 'disabled');
            $('#txtcompanyname').prop('disabled', 'disabled');
            $('#txtparticulars').prop('disabled', 'disabled');
            $('#txtbillamount').prop('disabled', 'disabled');
            $('#btndisplayandprint').prop('disabled', 'disabled');
            $("#txtbillno").focus();
            // fngetBatchCode($('#txtbatchcode'));
            $('#txtbillinvoiceno').bind('keyup', function (e) {
                debugger;

                if ($('#txtbillinvoiceno')[0].value != "") {
                    if ($('#txtbillinvoiceno')[0].value.length >= 1) {
                        if ($('input[name=radiobutton]:checked').val() == "1") {
                            $("#lblbillserialno").show();
                            $("#txtbillno").show();
                            fngetBill_Invoice_NoOnKeyPress1($('#txtbillinvoiceno'));
                        }
                        else if ($('input[name=radiobutton]:checked').val() == "2") {
                            //       fngetBill_Invoice_NoOnKeyPress2($('#txtbillinvoiceno'));
                            fngetBill_Invoice_NoOnKeyPress1($('#txtbillinvoiceno'));
                        }
                        else {
                            fngetBill_Invoice_NoOnKeyPress3($('#txtbillinvoiceno'));
                        }
                    }
                }
            });

            $('#txtbillno').bind('keyup', function (e) {

                if ($('#txtbillno')[0].value != "") {
                    if ($('#txtbillno')[0].value.length >= 1) {
                        if ($('input[name=radiobutton]:checked').val() == "1" || $('input[name=radiobutton]:checked').val() == "2") {
                            fngetBill_NoOnKeyPress($('#txtbillno'));
                        }
                    }
                }
            });
            if ($('input[name=radiobutton]:checked').val() == "1") {
                //          $("#lblbillserialno").hide();
                //          $("#txtbillno").hide();
                $("#txtbillno").focus();
            }

            $("#txtexpendituretype").focus();
            // fngetBatchCode($('#txtbatchcode'));
            $('#txtexpendituretype').bind('keyup', function (e) {
                if ($('#txtexpendituretype')[0].value != "") {
                    if ($('#txtexpendituretype')[0].value.length >= 1) {
                        fngetExpenditureTypeOnKeyPress1($('#txtexpendituretype'));
                    }
                }
            });
            $("#txtbankname").focus();
            // fngetBatchCode($('#txtbatchcode'));
            $('#txtbankname').bind('keyup', function (e) {
                if ($('#txtbankname')[0].value != "") {
                    if ($('#txtbankname')[0].value.length >= 1) {
                        fngetBankNameOnKeyPress1($('#txtbankname'));
                    }
                }
            });
            $("#txtecsbankname").focus();
            // fngetBatchCode($('#txtbatchcode'));
            $('#txtecsbankname').bind('keyup', function (e) {
                if ($('#txtecsbankname')[0].value != "") {
                    if ($('#txtecsbankname')[0].value.length >= 1) {
                        fngetEcsBankNameOnKeyPress1($('#txtecsbankname'));
                    }
                }
            });
            $('#txtecsbankname').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtecsbankname')[0].value != "") {
                        var loc_array = $('#txtecsbankname')[0].value.split('|');
                        $('#txtecsbankname')[0].value = LTrim(RTrim(loc_array[0]));
                        if ($('input[name=radiobutton]:checked').val() == "1") {
                            //fnGetExistingBankDetails();
                        }
                    }
                }
            });
            $('#txtbillinvoiceno').bind('keydown', function (e) {
                debugger;
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbillinvoiceno')[0].value != "") {
                        var loc_array = $('#txtbillinvoiceno')[0].value.split('|');
                        $('#txtbillinvoiceno')[0].value = LTrim(RTrim(loc_array[0]));
                        if ($('input[name=radiobutton]:checked').val() == "1") {
                            //fnGetExistingBillEntryDetails();
                        }
                    }
                }
            });
            $('#txtbankname').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtbankname')[0].value != "") {
                        var loc_array = $('#txtbankname')[0].value.split('|');
                        $('#txtbankname')[0].value = LTrim(RTrim(loc_array[0]));
                        if ($('input[name=radiobutton]:checked').val() == "1") {
                            //fnGetExistingBankDetails();
                        }
                    }
                }
            });

            $('#txtchequeamount').blur(function () {
                checkStartPrice();
            });

            $('#txtecsamount').blur(function () {
                checkStartPrice1();
            });
            document.getElementById("Radio3").checked = true;
            $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtcashdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtecsdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtchequedate')[0].value = fngetDate();
            $('#txtcashdate')[0].value = fngetDate();
            $("#txtbillno").focus();

        });

        var Company_Code = 0;
        var Bank_Code = 0;
        var Bill_Id = 0;
        var billEntry = 0;
        function fnGetExistingPaymentEntryDetails() {
            $('#table1').show();
            $('tableexit').hide();
            $('#autocompleteTable').show();
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "OldBillPaymentEntry.aspx/GetExistingBillPaymentDetailsforaddtable",
                data: "{Bill_Invoice_No:'" + $('#txtbillinvoiceno')[0].value + "',Bill_No:'" + $('#hiddenBillId')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#table1').show();
                        $('#autocompleteTable').show();
                        addTableRow('#autocompleteTable', msg);
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtbillno').focus(); });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { });
                }
            });
        }
        function fngetBill_Invoice_NoOnKeyPress1(control) {
            debugger;
            if (control.value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    control.focus();
                });
                return;
            }
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "OldBillPaymentEntry.aspx/GetBill_Invoice_NowithDetails1",
                    data: "{Bill_Invoice_No:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                //alert("ab"+loc_array[1]);
                                $(control)[0].value = loc_array[0];
                                $("#hiddenCompanyExpenseCode")[0].value = LTrim(RTrim(loc_array[1]));
                                $("#hiddenBillId")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#txtbillno")[0].value = LTrim(RTrim(loc_array[3]));


                                if (loc_array[9] == 1) {

                                    Swal.fire({
                                        icon: 'warning',
                                        title: 'Information Message',
                                        text: 'Bill has been Paid with this Invoice Number',
                                        showCancelButton: false,
                                        confirmButtonText: 'OK'
                                    }).then(() => {
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                        //alert("Bill has been Paid with this Invoice Number");
                                        $('#txtbillinvoiceno').prop('disabled', 'disabled');
                                        Bill_Id = loc_array[3];
                                        $("#txtbillno")[0].value = LTrim(RTrim(loc_array[3]));
                                        $("#txtbilldate")[0].value = LTrim(RTrim(loc_array[4]));
                                        $("#txtcompanyname")[0].value = LTrim(RTrim(loc_array[2]));
                                        Company_Code = LTrim(RTrim(loc_array[1]));
                                        $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[6]));
                                        $("#txtbillamount")[0].value = LTrim(RTrim(loc_array[10]));
                                        $("#txttotalamount")[0].innerHTML = LTrim(RTrim(loc_array[7]));

                                        $("#txtPreviousPaidAmount")[0].innerHTML = (parseFloat(loc_array[7]) - parseFloat(loc_array[10])); //LTrim(RTrim(loc_array[11]));

                                    });                                                                       
                                }
                                else {
                                    $('#txtbillinvoiceno').prop('disabled', 'disabled');
                                    Bill_Id = loc_array[0];
                                    $("#txtbilldate")[0].value = LTrim(RTrim(loc_array[4]));
                                    $("#txtcompanyname")[0].value = LTrim(RTrim(loc_array[2]));
                                    Company_Code = LTrim(RTrim(loc_array[1]))

                                    $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[6]));
                                    $("#txtbillamount")[0].value = LTrim(RTrim(loc_array[10]));
                                    $("#txttotalamount")[0].innerHTML = LTrim(RTrim(loc_array[7]));
                                    $("#txtPreviousPaidAmount")[0].innerHTML = (parseFloat(loc_array[7]) - parseFloat(loc_array[10]));
                                    //$("#txtPreviousPaidAmount")[0].innerHTML = LTrim(RTrim(loc_array[11]));
                                }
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
            //$('#txtbillinvoiceno').prop('disabled', 'disabled');
            $('#txtbilldate').prop('disabled', 'disabled');
            $('#txtcompanyname').prop('disabled', 'disabled');
            $('#txtparticulars').prop('disabled', 'disabled');
            $('#txtbillamount').prop('disabled', 'disabled');
        }

      
        document.addEventListener('click', function (event) {
            const suggestionBox = document.getElementById('bankSuggestions');
            const txtbankname = document.getElementById('txtbankname');

            
            if (!suggestionBox.contains(event.target) && event.target !== txtbankname) {
                suggestionBox.style.display = 'none';
            }

        });
       


        function fngetBill_NoOnKeyPress1(control) {
            debugger;
            if ($('#txtbillno')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtbillno').focus();
                });
                return;
            }
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "OldBillPaymentEntry.aspx/GetBill_NowithDetails",
                    data: "{Bill_No:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                //alert("ab"+loc_array[1]);
                                $(control)[0].value = loc_array[0];
                                $("#hiddenBillId")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#txtbillno")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[3]));
                                $("#hiddenCompanyExpenseCode")[0].value = LTrim(RTrim(loc_array[1]));
                                $('#txtbillinvoiceno').prop('disabled', 'disabled');
                                Bill_Id = loc_array[0];
                                $("#txtbilldate")[0].value = LTrim(RTrim(loc_array[4]));
                                $("#txtcompanyname")[0].value = LTrim(RTrim(loc_array[2]));
                                Company_Code = LTrim(RTrim(loc_array[1]))

                                $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[6]));
                                $("#txtbillamount")[0].value = LTrim(RTrim(loc_array[10]));
                                $("#txttotalamount")[0].innerHTML = LTrim(RTrim(loc_array[7]));
                                $("#txtPreviousPaidAmount")[0].innerHTML = (parseFloat(loc_array[7]) - parseFloat(loc_array[10]));
                                //$("#txtPreviousPaidAmount")[0].innerHTML = LTrim(RTrim(loc_array[11]));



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
            $('#txtbillinvoiceno').prop('disabled', 'disabled');
            $('#txtbilldate').prop('disabled', 'disabled');
            $('#txtcompanyname').prop('disabled', 'disabled');
            $('#txtparticulars').prop('disabled', 'disabled');
            $('#txtbillamount').prop('disabled', 'disabled');
        }

        function fngetBill_NoOnKeyPress(control) {
            debugger;
            if ($('#txtbillno')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtbillno').focus();
                });
                return;
            }
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "OldBillPaymentEntry.aspx/GetBill_NowithDetails",
                    data: "{Bill_No:'" + $(control)[0].value + "',Year:'" + $("#ddlyear option:selected").val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                //alert("ab"+loc_array[1]);
                                $(control)[0].value = loc_array[0];
                                $("#hiddenBillId")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#txtbillno")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#ddlyear").attr("disabled", true);


                                if (loc_array[9] == 1) {

                                    Swal.fire({
                                        icon: 'warning',
                                        title: 'Information Message',
                                        text: 'Bill has been Paid with this Invoice Number',
                                        showCancelButton: false,
                                        confirmButtonText: 'OK'
                                    }).then(() => {                                        
                                        $('#btnsubmit').prop('disabled', 'disabled');
                                        //alert("Bill has been Paid with this Invoice Number");
                                        $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[3]));
                                        $("#hiddenCompanyExpenseCode")[0].value = LTrim(RTrim(loc_array[1]));
                                        $('#txtbillinvoiceno').prop('disabled', 'disabled');
                                        Bill_Id = loc_array[0];
                                        $("#txtbilldate")[0].value = LTrim(RTrim(loc_array[4]));
                                        $("#txtcompanyname")[0].value = LTrim(RTrim(loc_array[2]));
                                        Company_Code = LTrim(RTrim(loc_array[1]))

                                        $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[6]));
                                        $("#txtbillamount")[0].value = LTrim(RTrim(loc_array[10]));
                                        $("#txttotalamount")[0].innerHTML = LTrim(RTrim(loc_array[7]));
                                        $("#txtPreviousPaidAmount")[0].innerHTML = (parseFloat(loc_array[7]) - parseFloat(loc_array[10]));
                                    //$("#txtPreviousPaidAmount")[0].innerHTML = LTrim(RTrim(loc_array[11]));
                                    });
                                    
                                }
                
                                else {
                                    $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[3]));
                                    $("#hiddenCompanyExpenseCode")[0].value = LTrim(RTrim(loc_array[1]));
                                    $('#txtbillinvoiceno').prop('disabled', 'disabled');
                                    Bill_Id = loc_array[0];
                                    $("#txtbilldate")[0].value = LTrim(RTrim(loc_array[4]));
                                    $("#txtcompanyname")[0].value = LTrim(RTrim(loc_array[2]));
                                    Company_Code = LTrim(RTrim(loc_array[1]))

                                    $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[6]));
                                    $("#txtbillamount")[0].value = LTrim(RTrim(loc_array[10]));
                                    $("#txttotalamount")[0].innerHTML = LTrim(RTrim(loc_array[7]));
                                    $("#txtPreviousPaidAmount")[0].innerHTML = (parseFloat(loc_array[7]) - parseFloat(loc_array[10]));



                                }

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
            $('#txtbillinvoiceno').prop('disabled', 'disabled');
            $('#txtbilldate').prop('disabled', 'disabled');
            $('#txtcompanyname').prop('disabled', 'disabled');
            $('#txtparticulars').prop('disabled', 'disabled');
            $('#txtbillamount').prop('disabled', 'disabled');
        }

        function fngetBill_Invoice_NoOnKeyPress2(control) {
            debugger;
            if (control.value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    control.focus();
                });
                return;
            }
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "OldBillPaymentEntry.aspx/GetBill_Invoice_NowithDetails2",
                    data: "{Bill_Invoice_No:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                //alert("ab"+loc_array[1]);
                                $(control)[0].value = loc_array[3];
                                $("#hiddenBillId")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#txtbillno")[0].value = LTrim(RTrim(loc_array[0]));
                                $("#txtbillinvoiceno")[0].value = LTrim(RTrim(loc_array[3]));
                                $("#hiddenCompanyExpenseCode")[0].value = LTrim(RTrim(loc_array[1]));
                                //$('#txtbillinvoiceno').prop('disabled', 'disabled');
                                Bill_Id = loc_array[0];
                                $("#txtbilldate")[0].value = LTrim(RTrim(loc_array[4]));
                                $("#txtcompanyname")[0].value = LTrim(RTrim(loc_array[2]));
                                Company_Code = LTrim(RTrim(loc_array[1]))

                                $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[6]));
                                $("#txtbillamount")[0].value = LTrim(RTrim(loc_array[10]));
                                $("#txttotalamount")[0].innerHTML = LTrim(RTrim(loc_array[7]));
                                $("#txtPreviousPaidAmount")[0].innerHTML = (parseFloat(loc_array[7]) - parseFloat(loc_array[10]));
                                //$("#txtPreviousPaidAmount")[0].innerHTML = LTrim(RTrim(loc_array[11]));
                                //add
                                fnGetExistingPaymentEntryDetails();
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
            //$('#txtbillno').prop('disabled', 'disabled');
            $('#txtbilldate').prop('disabled', 'disabled');
            $('#txtcompanyname').prop('disabled', 'disabled');
            $('#txtparticulars').prop('disabled', 'disabled');
            $('#txtbillamount').prop('disabled', 'disabled');
        }

        function fngetBill_Invoice_NoOnKeyPress3(control) {

            debugger;
            if (control.value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    control.focus();
                });
                return;
            }
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "OldBillPaymentEntry.aspx/GetBill_Invoice_NowithDetails3",
                    data: "{Bill_Invoice_No:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                //alert("ab"+loc_array[1]);
                                $(control)[0].value = loc_array[2];



                                //                                 if ($('input[name=radiobutton]:checked').val() == "2")
                                //                                 {
                                //                                     if ($('input[id=Radio3]:checked').val() == "3")
                                //                                     {
                                if (loc_array[13] == "3") {
                                    document.getElementById("Radio3").checked = true;
                                    document.getElementById("Radio4").checked = false;
                                    document.getElementById("Radio5").checked = false;
                                    $("#tblcheque").show();
                                    $("#tblcash").hide();
                                    $("#tblecs").hide();
                                    Bill_Id = loc_array[0];
                                    Company_Code = loc_array[1];
                                    Bank_Code = loc_array[3];
                                    billEntry = loc_array[8];

                                    //$('#txtbillinvoiceno')[0].value = loc_array[2];
                                    $("#hiddenCompanyExpenseCode")[0].value = loc_array[1];
                                    $('#hiddenBillId')[0].value = LTrim(RTrim(loc_array[0]));
                                    $("#hiddenBillEntryNo")[0].value = loc_array[0];
                                    $("#txtbilldate")[0].value = LTrim(RTrim(loc_array[4]));
                                    $("#txtcompanyname")[0].value = LTrim(RTrim(loc_array[5]));
                                    $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[6]));
                                    $("#txtbillamount")[0].value = LTrim(RTrim(loc_array[7]));
                                    $("#txtbankname")[0].value = LTrim(RTrim(loc_array[8]));
                                    $("#txtbranch")[0].value = LTrim(RTrim(loc_array[9]));
                                    $("#txtchequedate")[0].value = LTrim(RTrim(loc_array[10]));
                                    $("#txtchequeno")[0].value = LTrim(RTrim(loc_array[11]));
                                    $("#txtchequeamount")[0].value = LTrim(RTrim(loc_array[12]));
                                    $("#hiddenPaymentId")[0].value = LTrim(RTrim(loc_array[23]));
                                }
                                else if (loc_array[13] == "4") {
                                    document.getElementById("Radio3").checked = false;
                                    document.getElementById("Radio4").checked = true;
                                    document.getElementById("Radio5").checked = false;
                                    $("#tblcheque").hide();
                                    $("#tblcash").show();
                                    $("#tblecs").hide();
                                    Bill_Id = loc_array[0];
                                    // $("#hiddenCompanyExpenseCode")[0].value = loc_array[1];

                                    Company_Code = loc_array[1];
                                    Bank_Code = loc_array[3];
                                    billEntry = loc_array[8];
                                    $('#hiddenBillId')[0].value = LTrim(RTrim(loc_array[0]));
                                    $("#hiddenCompanyExpenseCode")[0].value = loc_array[1];
                                    $("#hiddenBillEntryNo")[0].value = loc_array[0];
                                    $("#txtbilldate")[0].value = LTrim(RTrim(loc_array[4]));
                                    $('#txtbillinvoiceno')[0].value = loc_array[2];
                                    $("#txtcompanyname")[0].value = LTrim(RTrim(loc_array[5]));
                                    $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[6]));
                                    $("#txtbillamount")[0].value = LTrim(RTrim(loc_array[7]));






                                    $("#txtvoucherno")[0].value = LTrim(RTrim(loc_array[14]));
                                    $("#txtname")[0].value = LTrim(RTrim(loc_array[15]));
                                    $("#txtidname")[0].value = LTrim(RTrim(loc_array[16]));
                                    $("#txtidno")[0].value = LTrim(RTrim(loc_array[17]));
                                    $("#txtcashdate")[0].value = LTrim(RTrim(loc_array[18]));
                                    $("#txtcashamount")[0].value = LTrim(RTrim(loc_array[19]));
                                    $("#hiddenPaymentId")[0].value = LTrim(RTrim(loc_array[23]));
                                    //$("#txtchequeamount")[0].value = LTrim(RTrim(loc_array[13]));

                                }
                                else {
                                    document.getElementById("Radio3").checked = true;
                                    document.getElementById("Radio4").checked = false;
                                    document.getElementById("Radio5").checked = false;
                                    $("#tblcheque").hide();
                                    $("#tblcash").show();
                                    $("#tblecs").hide();
                                    Bill_Id = loc_array[0];
                                    Company_Code = loc_array[1];
                                    Bank_Code = loc_array[3];
                                    billEntry = loc_array[8];

                                    $("#hiddenBillEntryNo")[0].value = loc_array[0];
                                    // $('#txtbillinvoiceno')[0].value = loc_array[2];
                                    $("#hiddenCompanyExpenseCode")[0].value = loc_array[1];
                                    $('#hiddenBillId')[0].value = LTrim(RTrim(loc_array[0]));
                                    $("#hiddenBillEntryNo")[0].value = loc_array[0];
                                    $("#txtbilldate")[0].value = LTrim(RTrim(loc_array[4]));
                                    $("#txtcompanyname")[0].value = LTrim(RTrim(loc_array[5]));
                                    $("#txtparticulars")[0].value = LTrim(RTrim(loc_array[6]));
                                    $("#txtbillamount")[0].value = LTrim(RTrim(loc_array[7]));
                                    $("#txtecsbankname")[0].value = LTrim(RTrim(loc_array[8]));
                                    $("#txtecsaccountno")[0].value = LTrim(RTrim(loc_array[20]));
                                    //$("#txtecstype")[0].value = LTrim(RTrim(loc_array[21]));
                                    //$("#txtecsdescription")[0].value = LTrim(RTrim(loc_array[22]));
                                    $("#txtecsdate")[0].value = LTrim(RTrim(loc_array[21]));
                                    $("#txtecsamount")[0].value = LTrim(RTrim(loc_array[22]));
                                    $("#hiddenPaymentId")[0].value = LTrim(RTrim(loc_array[23]));
                                }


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
            $('#txtbilldate').prop('disabled', 'disabled');
            $('#txtcompanyname').prop('disabled', 'disabled');
            $('#txtparticulars').prop('disabled', 'disabled');
            $('#txtbillamount').prop('disabled', 'disabled');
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
                    url: "OldBillPaymentEntry.aspx/GetBank_NamewithDetails",
                    data: "{Bank_Name:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                //alert("ab"+loc_array[1]);
                                $(control)[0].value = loc_array[1];
                                Bank_Code = loc_array[0];
                                $("#txtbankname")[0].value = LTrim(RTrim(loc_array[1]));
                                $("#txtbranch")[0].value = LTrim(RTrim(loc_array[2]));
                                $("#Td2")[0].value = LTrim(RTrim(loc_array[3]));

                                //$("#txtecsaccountno")[0].value = LTrim(RTrim(loc_array[4]));
                               // $("#hiddenBankId")[0].value = loc_array[0];

                                //                                $('#txtpreDate')[0].innerHTML = msg.d[0].Date;
                                // hiddenBankId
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
        function fngetEcsBankNameOnKeyPress1(control) {
            if (control.value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    control.focus();
                });
                return;
            }
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "OldBillPaymentEntry.aspx/GetEcsBank_NamewithDetails",
                    data: "{Bank_Name:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                //alert("ab"+loc_array[1]);
                                $(control)[0].value = loc_array[1];
                                Bank_Code = loc_array[0];
                                $("#txtecsbankname")[0].value = LTrim(RTrim(loc_array[1]));
                                $("#txtecsaccountno")[0].value = LTrim(RTrim(loc_array[2]));
                                $("#hiddenBankId")[0].value = loc_array[0];
                                // hiddenBankId
                              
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
        function OnRadioClick(ratio) {

            debugger;

            $('#txtbillinvoiceno').prop('disabled', null);
            $('#hiddenCompanyExpenseCode')[0].value = "";
            $('#table1 input:text').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";

            });
            $('#table1 input:text').each(function (index) {
                var textbox = $(this)[0];
                textbox.value = "";

            });
            $('#table1').show();
            $('#autocompleteTable').hide();
            $('#tableexit').show();
            $('#btnsubmit').prop('disabled', null);
            //            if (ratio.value == "1") 
            //            {
            //                $('#txtbillno').hide(); 
            //            }
            if (ratio.value == "2") {
                $('#btnsubmit').prop('disabled', null);
                $("#lblbillserialno").show();
                $("#txtbillno").show();
                $('#tableexit').show();
                //fngetBatchCode($('#txtbatchno'));
                if ($('#txtbillinvoiceno')[0].value != "") {
                    if ($('#txtbillinvoiceno')[0].value.length > 1) {
                        // fngetCompany_NameOnKeyPress2($('#txtbillinvoiceno'));
                    }
                }
                $("#tblcheque").hide();
                $("#table2").hide();
                $("#tblcash").hide();
                $("#tblecs").hide();
                $('#autocompleteTable').hide();
            }
            //$('#hiddenCompanyExpenseCode')[0].value = "";
            $('#btnsubmit').prop('disabled', null);
            //            deleteRow('CodeTable', 0);
            //            $('#table1 input:text,textarea').each(function(index) {
            //                var textbox = $(this)[0];
            //                textbox.value = "";
            //$('#ddlsemester').val("0");
            $('#btnsubmit').prop('disabled', null);
            //$('#tdbatchfor')[0].innerHTML = "";
            //$('#tdclassdivision')[0].innerHTML = "";
            if (ratio.value == "3") {
                if ($('#txtbillinvoiceno')[0].value != "") {
                    if ($('#txtbillinvoiceno')[0].value.length > 1) {
                    }
                }
            }
            $('#btnsubmit').prop('disabled', null);
            if (ratio.value == "3") {
                $('#rbtdelete').attr('checked', 'checked');
                $('#rbtnew1').prop('checked', null);
                $('#rbtexisting').prop('checked', null);
                $('#btnsubmit')[0].value = "DELETE";
                $('#btndisplayandprint').prop('disabled', 'disabled');
            }
            else if (ratio.value == "2") {
                //                $('#rbtexisting').attr('checked', 'checked');
                //                $('#rbtnew1').prop('checked', null);
                $('#btnsubmit')[0].value = "UPDATE";
                $('#btnsubmit').prop('disabled', null);
                $("#tblcheque").hide();
                $("#table2").hide();
                $("#tblcash").hide();
                $("#tblecs").hide();
                $('#tableexit').hide();
                //$('#autocompleteTable').show();
            }
            else {
                $('#btnsubmit')[0].value = "SUBMIT";
                $('#rbtnew1').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#txtbillinvoiceno').attr('disabled', null);
                $('#txtbillno').show();
                $('#lblbillserialno').show();
                $('#tableexit').show();
                $('#Radio3').attr('checked', 'checked');
                $('#autocompleteTable').hide();
                $("#table2").show();
                $("#tblcheque").show();
                $('#tblcash').hide();
            }

            $('#txtbillinvoiceno')[0].value = "";
            $('#txtbilldate')[0].value = fngetDate();
            $('#txtcompanyname')[0].value = "";
            $('#txtparticulars')[0].value = "";
            $('#txtbillamount')[0].value = "";
            $('#txtbankname')[0].value = "";
            $('#txtbranch')[0].value = "";
            $('#txtchequeno')[0].value = "";
            $('#txtchequeamount')[0].value = "";
            $('#txtvoucherno')[0].value = "";
            $('#txtname')[0].value = "";
            $('#txtidname')[0].value = "";
            $('#txtidno')[0].value = "";
            $('#txtcashamount')[0].value = "";
            $("#hiddenCompanyExpenseCode")[0].value = "";
            $('#txtecsbankname')[0].value = "";
            $('#txtecsaccountno')[0].value = "";
            $('#txtecsamount')[0].value = "";
            $('#txttotalamount').text('');
            $('#txtPreviousPaidAmount').text('');
            $('#txtbillno').focus();
            $('#tableexit').show();
            
            $('#txtchequedate')[0].value = fngetDate();
            $('#txtcashdate')[0].value = fngetDate();
            $('#txtecsdate')[0].value = fngetDate();
            //      $("#lblbillserialno").show();
            //      $("#txtbillno").show();
        }

        function checkStartPrice() {
            debugger;
            if (parseInt($('#txtchequeamount')[0].value) > parseInt($('#txtbillamount')[0].value) || parseInt($('#txtchequeamount')[0].value) <= "0") {

                jAlert('Please enter proper cheque amount.', 'Warning Message', function (r) {
                    $('#txtchequeamount').focus();
                    $('#txtchequeamount')[0].value = "";
                });
            }
        }

        function checkStartPrice1() {
            debugger;
            if (parseInt($('#txtecsamount')[0].value) > parseInt($('#txtbillamount')[0].value) || parseInt($('#txtecsamount')[0].value) <= "0") {

                jAlert('Please enter proper cheque amount.', 'Warning Message', function (r) {
                    $('#txtecsamount').focus();
                    $('#txtecsamount')[0].value = "";
                });
                //            $('#btnsubmit').prop('disabled', 'disabled');
                //             OnRadioClick("1");
            }
        }

        function DoCalculationBlurCheque(control) {
            var b = "false";
            if (control.value != "") {
                if (control.selector == "#txtchequeamount") {
                    if (parseInt($('#txtchequeamount')[0].value) > parseInt($('#txtbillamount')[0].value)) {
                        jAlert('Please enter proper amount.', 'Warning Message', function (r) {
                            $('#txtchequeamount').focus();
                        });
                        $('#btnsubmit').prop('disabled', 'disabled');
                        OnRadioClick("1");
                    }
                    else
                        b = "true";
                }
            }
            return b;
        }
        function DoCalculationBlurCash(control) {
            var b = "false";
            if (control.value != "") {
                if (control.selector == "#txtcashamount") {
                    if (parseInt($('#txtcashamount')[0].value) > parseInt($('#txtbillamount')[0].value) || parseInt($('#txtcashamount')[0].value) <= "0") {
                        jAlert('Please enter proper amount.', 'Warning Message', function (r) {
                            $('#txtcashamount').focus();
                        });
                        $('#btnsubmit').prop('disabled', 'disabled');
                        OnRadioClick("1");
                    }
                    else
                        b = "true";
                }
            }
            return b;
        }
        function DoCalculationBlurEcs(control) {
            var b = "false";
            if (control.value != "") {
                if (control.selector == "#txtecsamount") {
                    if (parseInt($('#txtecsamount')[0].value) > parseInt($('#txtbillamount')[0].value)) {
                        jAlert('Please enter proper amount.', 'Warning Message', function (r) {
                            $('#txtecsamount').focus();
                        });
                        $('#btnsubmit').prop('disabled', 'disabled');
                        OnRadioClick("1");
                    }
                    else
                        b = "true";
                }
            }
            return b;
        }

        function fninsertOldBillPaymentEntrydetails() {
            debugger;
            
            
            if ($('input[name=rdCashCheque]:checked').val() == "3") {

                if ($('#txtbankname').val() == "" || $('#txtbankname').val() == "0" || $('#txtbankname').val() == null) {
                    if ($('#txtbankname').val() == "0" || $('#txtbankname').val() == 0) {
                        jAlert('Please Enter Bank Name ', 'Alert!!!', function (r) {
                            $('#txtbankname').focus();
                        });
                        return;
                    }
                }
                if ($('#txtbranch').val() == "" || $('#txtbranch').val() == "0" || $('#txtbranch').val() == null) {
                    if ($("#txtbranch").val() == "") {
                        jAlert('Please Enter Branch Name ', 'Alert!!!', function (r) {
                            $('#txtbranch').focus();
                        });
                        return;
                    }
                }
                if ($('#Td2').val() == "" || $('#Td2').val() == "0" || $('#Td2').val() == null) {
                    if ($("#Td2").val() == "") {
                        jAlert('Enter Account No.', 'Alert!!!', function (r) {
                            $('#Td2').focus();
                        });
                        return;
                    }
                }


                if ($('#txtchequeno').val() == "" || $('#txtchequeno').val() == "0" || $('#txtchequeno').val() == null) {
                    if ($("#txtchequeno").val() == "") {
                        jAlert('Enter Cheque No', 'Alert!!!', function (r) {
                            $('#txtchequeno').focus();
                        });
                        return;
                    }
                }
            }
            else {

                if ($('#txtecsbankname').val() == "" || $('#txtecsbankname').val() == "0" || $('#txtecsbankname').val() == null) {
                    if ($('#txtecsbankname').val() == "0" || $('#txtecsbankname').val() == 0) {
                        jAlert('Please Enter Bank Name ', 'Alert!!!', function (r) {
                            $('#txtecsbankname').focus();
                        });
                        return;
                    }
                }
                //if ($('#txtbranch').val() == "" || $('#txtbranch').val() == "0" || $('#txtbranch').val() == null) {
                //    if ($("#txtbranch").val() == "") {
                //        jAlert('Please Enter Branch Name ', 'Alert!!!', function (r) {
                //            $('#txtbranch').focus();
                //        });
                //        return;
                //    }
                //}
                if ($('#txtecsaccountno').val() == "" || $('#txtecsaccountno').val() == "0" || $('#txtecsaccountno').val() == null) {
                    if ($("#txtecsaccountno").val() == "") {
                        jAlert('Enter Account No.', 'Alert!!!', function (r) {
                            $('#txtecsaccountno').focus();
                        });
                        return;
                    }
                }
                if ($('#txtchequeno1').val() == "" || $('#txtchequeno').val() == "0" || $('#txtchequeno').val() == null) {
                    if ($("#txtchequeno1").val() == "") {
                        jAlert('Enter Transaction ID', 'Alert!!!', function (r) {
                            $('#txtchequeno1').focus();
                        });
                        return;
                    }
                }

            }






            $('#btndisplayandprint').prop('disabled', null);
            //       var check = DoCalculationBlurCheque($('#txtchequeamount'));
            var check = DoCalculationBlurCash($('#txtcashamount'));
            //       var check2= DoCalculationBlurEcs($('#txtecsamount'));
            if (check == "true") {
                var ListDetails = [
                //$('#txtcompanyexpensecode')[0].value,
               $('#txtbillinvoiceno')[0].value, //0
               $('#txtbilldate')[0].value, //1
                  $('#txtcompanyname')[0].value, //2
                   $('#txtparticulars')[0].value, //3
                    $('#txtbillamount')[0].value, //4
                     $('#txtbankname')[0].value, //5
                     $('#txtbranch')[0].value, //6
                     $('#txtchequedate')[0].value, //7
                     $('#txtchequeno')[0].value, //8
                     $('#txtchequeamount')[0].value, //9
                     $('#txtvoucherno')[0].value, //10
                     $('#txtname')[0].value,
                      $('#txtcashdate')[0].value,
                       $('#txtcashamount')[0].value,
                       $('input[name=radiobutton]:checked').val(),
               $("#hiddenCompanyExpenseCode")[0].value, //15
               billEntry,
               $("#hiddenBillId")[0].value,
               $("#hiddenBankId")[0].value,
               $('input[name=rdCashCheque]:checked').val(),
                      $('#txtidname')[0].value, //20
                      $('#txtidno')[0].value,
                //$('#txtecstype')[0].value,
                //$('#txtecsdescription')[0].value,
                      $('#txtecsdate')[0].value,
                      $('#txtecsamount')[0].value,
                      $("#hiddenPaymentId")[0].value,
                      $('#txtbillno')[0].value,      //25
                      $("#ddlyear option:selected").val(),//26
                    $('#Td2')[0].value,//27
                    $('#txtecsaccountno')[0].value, //28
                    $('#txtecsbankname')[0].value,//29
                    $('#txtchequeno1')[0].value//30
               ];
                var jsonText = JSON.stringify({ ilist: ListDetails });
                $.ajax({
                    type: "POST",
                    data: jsonText,
                    url: "OldBillPaymentEntry.aspx/InsertupdateBillPaymenEntryDetails",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d != "") {
                            if (msg.d != "Error") {
                                switch (msg.d) {
                                    case "150":
                                        jAlert('Bill Payment Entry details already exists.', 'Information Message', function (r) {
                                        });
                                        break;
                                    case "100":
                                        jAlert('Bill Payment Entry details inserted.', 'Information Message', function (r) {
                                            $('#btnsubmit').prop('disabled', 'disabled');
                                        });
                                        break;
                                    case "50":
                                        jAlert('Bill Payment Entry details updated.', 'Information Message', function (r) {
                                        });
                                        break;
                                    case "30":
                                        jAlert('Bill Payment Entry details deleted.', 'Information Message', function (r) {
                                        });
                                        break;
                                    default:
                                        jAlert('Bill Payment Entry details not updated.', 'Information Message', function (r) {
                                        });
                                        break;
                                }
                            }
                            else {
                                jAlert('Error occured while inserting Bill Payment Entry details', 'Error Message', function (r) {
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
                    }
                });
                $('#btnsubmit').prop('disabled', 'disabled');
            }
        }
        function Update(Bill_Id) {
            $.ajax({
                type: "POST",
                url: "OldBillPaymentEntry.aspx/GetBill_Invoice_NoForUpdate",
                data: "{Bill_No:'" + Bill_Id + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#table1').show();
                        $('#autocompleteTable').hide();
                        AssignvalueTextBoxes(msg.d[0]);
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#txtbillinvoiceno').focus();
                        });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtname').focus(); });
                }
            });
        }

        function AssignvalueTextBoxes(item) {
            if (item.isbounced == "3") {
                $('#tblcheque').show();
                $('#tblcash').hide();
                $('#tblecs').hide();
                $('#txtbankname')[0].value = item.BankName;
                $('#txtbranch')[0].value = item.BranchName;
                $('#txtchequedate')[0].value = item.ChequeDate;
                $('#txtchequeno')[0].value = item.ChequeNo;
                $('#txtchequeamount')[0].value = item.Amount;
            }
            else if (item.isbounced == "4") {
                $('#tblcheque').hide();
                $('#tblcash').show();
                $('#tblecs').hide();
                $('#txtvoucherno')[0].value = item.VoucherNo;
                $('#txtname')[0].value = item.Name;
                $('#txtidno')[0].value = item.ID;
                $('#txtcashdate')[0].value = item.Datenew;
                $('#txtcashamount')[0].value = item.AmountToPay;
            }
            else {
                $('#tblcheque').hide();
                $('#tblcash').hide();
                $('#tblecs').show();
                $('#txtecsbankname')[0].value = item.BankName;
                $('#txtecsaccountno')[0].value = item.MM;
                $('#txtecsdate')[0].value = item.DueDate;
                $('#txtecsamount')[0].value = item.DiscountFee;
               
            }
            $('#tableexit').show();
            $('#btnsubmit')[0].value = "UPDATE";

            $('#hiddenCompanyExpenseCode')[0].value = item.Company_Expense_Code;
            $('#hiddenBillEntryNo')[0].value = item.Bill_No;
            $('#hiddenBankId')[0].value = item.BatchCode;
            $('#hiddenPaymentId')[0].value = item.Is_BillPaid_UnPaid1;
            $('#hiddenExpenditureCode')[0].value = item.Expenditure_Code;
        }





        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "OldBillPaymentEntry.aspx/ViewFile",
                data: "{Bill_EntryNo:'" + $('#hiddenBillId')[0].value + "',CompanyCode:'" + $("#hiddenCompanyExpenseCode")[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (data) {
                    debugger;
                    window.open('../Reports/ReportViewer.aspx?FileName=Receipt.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                },
                error: function (msg) {
                    debugger;
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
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
                                tds += "<td style='width:5%;font-weight:bold; color:Navy' align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;font-weight:bold; color:Navy' align='center'>";
                                tds += msg.d[z].Bill_Invoice_No;
                                tds += "</td>";
                                break;
                            case 2:
                                if (msg.d[z].isInOutPaid == "3") {
                                    tds += "<td style='width:30%;font-weight:bold; color:Navy' align='center'>";
                                    tds += msg.d[z].ChequeDate;
                                    tds += "</td>";
                                }
                                else if (msg.d[z].isInOutPaid == "4") {
                                    tds += "<td style='width:30%;font-weight:bold; color:Navy' align='center'>";
                                    tds += msg.d[z].Datenew;
                                    tds += "</td>";
                                }
                                else {
                                    tds += "<td style='width:30%;font-weight:bold; color:Navy' align='center'>";
                                    tds += msg.d[z].Date;
                                    tds += "</td>";
                                }
                                break;
                            case 3:
                                tds += "<td style='width:20%;font-weight:bold; color:Navy' align='center'>";
                                tds += msg.d[z].BankName;
                                tds += "</td>";
                                break;
                            case 4:
                                if (msg.d[z].isInOutPaid == "3") {
                                    tds += "<td style='width:30%;font-weight:bold; color:Navy' align='center'>";
                                    tds += msg.d[z].ChequeNo;
                                    tds += "</td>";
                                }
                                else if (msg.d[z].isInOutPaid == "4") {
                                    tds += "<td style='width:30%;font-weight:bold; color:Navy' align='center'>";
                                    tds += msg.d[z].Colnum;
                                    tds += "</td>";
                                }
                                else {
                                    tds += "<td style='width:30%;font-weight:bold; color:Navy' align='center'>";
                                    tds += msg.d[z].NO;
                                    tds += "</td>";
                                }
                                break;
                            case 5:
                                if (msg.d[z].isInOutPaid == "3") {
                                    tds += "<td style='width:30%;font-weight:bold; color:Navy' align='center'>";
                                    tds += "Cheque";
                                    tds += "</td>";
                                }
                                else if (msg.d[z].isInOutPaid == "4") {
                                    tds += "<td style='width:30%;font-weight:bold; color:Navy' align='center'>";
                                    tds += "Cash";
                                    tds += "</td>";
                                }
                                else {
                                    tds += "<td style='width:30%;font-weight:bold; color:Navy' align='center'>";
                                    tds += "ECS";
                                    tds += "</td>";
                                }
                                break;
                            case 6:
                                tds += "<td style='width:5%; 'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                tds += "<a href='#' onclick='Update(" + msg.d[z].Bill_No + ")' class='table-edit'></a>"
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

            // TOTAL DETAIL ROW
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
                        case 2:
                            tds += "<td colspan='4' align='right'>TOTAL";
                            //tds += msg.d[(z - 1)].TotalFee;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[(z - 1)].TotalFee;
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += "</td>";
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


        function OnRadioClick_Add() {
            document.getElementById("rbtnew1").checked = true;
        }
        function OnRadioClick12(ratio) {
            if (ratio.value == "4") {
                $("#tblcash").show();
                $("#tblcheque").hide();
                $("#tblecs").hide();
                $('#txtchequedate')[0].value = fngetDate();
                $('#txtcashdate')[0].value = fngetDate();
                $('#txtecsdate')[0].value = fngetDate();
            }
            else if (ratio.value == "3") {
                $("#tblcash").hide();
                $("#tblecs").hide();
                $("#tblcheque").show();
                $('#txtchequedate')[0].value = fngetDate();
                $('#txtcashdate')[0].value = fngetDate();
                $('#txtecsdate')[0].value = fngetDate();
            }
            else {
                $("#tblcash").hide();
                $("#tblecs").show();
                $("#tblcheque").hide();
                $('#txtchequedate')[0].value = fngetDate();
                $('#txtcashdate')[0].value = fngetDate();
                $('#txtecsdate')[0].value = fngetDate();
            }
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
            debugger;
            var frameWindow = window.frames["fileFrame"];
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=Billpaymentreceipt.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }

        function BindAcadmicyear() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BillEntry.aspx/GetAcadmicYear",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#ddlyear').get(0).options.length = 0;
                                var selectedyear = "";
                                $.each(msg.d, function (index, item) {
                                    if (item.Isselected) {
                                        selectedyear = item.ID;
                                    }
                                    $('#ddlyear').get(0).options[$('#ddlyear').get(0).options.length] = new Option(item.Acadmicyear, item.ID);

                                });

                                $("#ddlyear")[0].value = selectedyear;
                            }
                            GetVoucherNO();
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Discription:' + msg.d, 'Error Message', function (r) {
                        $('#ddlyear').focus();
                    });
                    return;
                }
            });
        }


        function fnCheckDate() {
            var date = "";

            if ($("input[name=rdCashCheque]:checked").val() == "3") {
                date = $("#txtchequedate")[0].value;
            }
            else if ($("input[name=rdCashCheque]:checked").val() == "4") {
                date = $("#txtcashdate")[0].value;
            }
            else {
                date = $("#txtecsdate")[0].value;
            }

            $.ajax({
                type: "POST",
                url: "OldBillPaymentEntry.aspx/ValidateDate",
                data: "{Date:'" + date + "',Year:'" + $("#ddlyear option:selected").val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "-100") {
                        jAlert("Please Select Proper Financial Year", "Warning Message", function (r) {
                            $("#txtbilldate").focus();
                        });
                    }
                    else {
                        fninsertOldBillPaymentEntrydetails();
                    }
                },
                error: function (msg) {
                }
            });

        }

        function GetVoucherNO() {
            $.ajax({
                type: "POST",
                url: "OldBillPaymentEntry.aspx/GetVoucherNO",
                data: "{Year:'" + $("#ddlyear option:selected").val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#txtvoucherno")[0].value = msg.d;
                },
                error: function (msg) {
                }
            });
        }

    </script>


    <input type="hidden" id="hiddenCompanyExpenseCode" enableviewstate="true" />
    <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />
    <input type="hidden" id="hiddenBillEntryNo" enableviewstate="true" />
    <input type="hidden" id="hiddenBankId" enableviewstate="true" />
    <input type="hidden" id="hiddenBillId" enableviewstate="true" />
    <input type="hidden" id="hiddenPaymentId" enableviewstate="true" />
   <input type="hidden" value="Account" class="pageHead" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Purchase >>Payment Paid Entry </span>
    <div>

    
              <table class="data-table" style ="display:none">
            <tr>
                <td align="center" class="pageheader" colspan="3" valign="middle">
                 <input type="radio" value="3" id="Radio1" checked="checked"  class="inputRadio1" name="radiobutton1"
                 onclick="window.location='../Account/OldBillPaymentEntry.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Bills Payment Entry</span>&nbsp&nbsp<input type="radio"
                   value="4" id="Radio2"  class="inputRadio1" name="radiobutton2"  onclick="window.location='../Account/SalesPaymentEntry.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Sales Payment Entry</span>
                </td>
            </tr>
        </table>



        <table class="data-table" style="width: 100%;">
            <tr>
                <td style="color: black;" align="center" class="pageheader" valign="middle">
                    <input type="radio" value="1" id="rbtnew1" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua;">ADD</span>&nbsp&nbsp<input type="radio"
                            value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua;">UPDATE</span>&nbsp&nbsp
                    <input type="radio" value="3" id="rbtdelete" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" style=" display:none;" />&nbsp;&nbsp;<%--<span style=" font-family:Book Antiqua;">DELETION</span>--%>
                </td>
            </tr>
        </table>
        <table class="data-table" id="table1" style="width: 100%;margin-bottom: 0px;">
            <tr>
                <td class="pagedivheader" colspan="2">
                    Bill Payment Details
                </td>
            </tr>
             <tr>
                <td style="width: 18%; padding-left: 8%" id="Td1">
                    Acadmic Year&nbsp;&nbsp;
                </td>
                <td>
                    <select class="form-control input-sm" id="ddlyear" style="width: 30%;" onchange="GetVoucherNO();"; >
                        <option>Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td style="width: 18%; padding-left: 8%" id="lblbillserialno">
                    Bill Serial No&nbsp;&nbsp;
                </td>
                <td style="width: 40%;">
                    <input id="txtbillno" onfocus="DoFocus(this);" onblur="DoBlur(this);" onkeydown="fnNumericvalidation1(this);" class="form-control input-sm"
                        style="width: 30%;" autocomplete="off"/>
                </td>
            </tr>
            <tr>
                <td style="width: 18%; padding-left: 8%">
                    Bill/Invoice No&nbsp;<label id="lblstar" style="color: Red">
                        *</label>&nbsp;
                </td>
                <td>
                    <input id="txtbillinvoiceno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 30%;" />
                </td>
            </tr>
            <tr>
                <td style="width: 18%; padding-left: 8%">
                    Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbilldate" onfocus="DoFocus(this);" placeholder="DD/MM/YYYY" onblur="DoBlur(this);" class="form-control input-sm nalinee dateInput"
                        style="width: 30%;" />
                </td>
            </tr>
            <tr>
                <td class="pagedivheader" colspan="2">
                    Bill Details
                </td>
            </tr>
            <tr>
                <td style="width: 18%; padding-left: 8%">
                    Vendor Name&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtcompanyname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 90%;" />
                </td>
            </tr>
            <tr>
                <td style="width: 18%; padding-left: 8%">
                    Particulars&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtparticulars" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 90%; height: 100px; text-transform: uppercase" />
                </td>
            </tr>
            <tr>
                <td style="width: 18%; padding-left: 8%">
                    Total Amount&nbsp;&nbsp;
                </td>
                <td id="txttotalamount">
                </td>
            </tr>
            <tr>
                <td style="width: 18%; padding-left: 8%">
                    Previous<br/>
                    Paid Total Amount&nbsp;&nbsp;
                </td>
                <td id="txtPreviousPaidAmount">
                </td>
            </tr>
            <tr>
                <td style="width: 18%; padding-left: 8%">
                    Balance Amount Rs &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbillamount" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td class="pagedivheader" colspan="2">
                    Payment Details
                </td>
            </tr>
            <table class="data-table" id="table2" style="width: 100%; margin:0px">
                <tr>
                    <td align="center" class="pageheader" valign="middle">
                        <input type="radio" value="3" id="Radio3" checked="checked" class="inputRadio" name="rdCashCheque"
                            onclick="OnRadioClick12(this);" />&nbsp;&nbsp;CHEQUE&nbsp&nbsp<input type="radio"
                                value="4" id="Radio4" class="inputRadio" name="rdCashCheque" onclick="OnRadioClick12(this);" style="display:none;"/><%--&nbsp;&nbsp;CASH&nbsp&nbsp--%><input
                                    type="radio" value="5" id="Radio5" class="inputRadio" name="rdCashCheque" onclick="OnRadioClick12(this);" />&nbsp;&nbsp;TRANSFER
                    </td>
                </tr>
            </table>
            <table style="width: 100%;" class="data-table" id="tblcheque">
                <tr>
                    <td class="pagedivheader" colspan="2">
                        FOR CHEQUE
                    </td>
                </tr>
                <tr>
                    <td  style="width: 18%; padding-left: 8%">
                        Bank Name &nbsp;&nbsp;
                    </td>
                    <td style="width: 40%;"> 
                        <input id="txtbankname" onfocus="DoFocus(this);" oninput="getBankSuggestions(this.value)" onblur="DoBlur(this);" class="form-control input-sm"
                            style="width: 60%; text-transform: capitalize;" autocomplete="off" />
                          <div id="bankSuggestions" style="display: none;"></div>
                    </td>
                </tr>
                <tr>
                    <td  style="width: 18%; padding-left: 8%">
                        Branch &nbsp;&nbsp;
                    </td>
                    <td>
                        <input id="txtbranch" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                            style="width: 60%; text-transform: capitalize;" />
                    </td>
                </tr>
                <tr>
                    <td  style="width: 18%; padding-left: 8%">
                        Account No. &nbsp;&nbsp;
                    </td>
                    <td>
                     <input id="Td2" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" disabled="disabled"
                            style="width: 60%; text-transform: capitalize;"  />
                </td>
                </tr>



                <tr>
                    <td  style="width: 18%; padding-left: 8%">
                        Date&nbsp;&nbsp;
                    </td>
                    <td>
                        <input id="txtchequedate" style="width: 20%; text-transform: capitalize;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                    </td>
                </tr>
                <tr>
                    <td  style="width: 18%; padding-left: 8%">
                        Cheque No &nbsp;&nbsp;
                    </td>
                    <td>
                        <input id="txtchequeno" onfocus="DoFocus(this);" style="width: 60%; text-transform: capitalize;" onblur="DoBlur(this);" onkeydown="fnNumericvalidation1(this);" class="form-control input-sm" maxlength="6" autocomplete="off"/>
                    </td>
                </tr>
                <tr>
                    <td  style="width: 18%; padding-left: 8%">
                        Cheque Amount Rs&nbsp;&nbsp;
                    </td>
                    <td>
                        <input id="txtchequeamount" onfocus="DoFocus(this);" onkeydown="fnNumericvalidation1(this);" style="width: 60%; text-transform: capitalize;"class="form-control input-sm" autocomplete="off"/>
                    </td>
                </tr>
            </table>
        </table>
        <table style="width: 100%; display: none" class="data-table" id="tblcash">
            <tr>
                <td class="pagedivheader" colspan="2">
                    FOR CASH
                </td>
            </tr>
            <tr>
                <td style="width: 18%; padding-left: 8%;">
                    Voucher No &nbsp;&nbsp;
                </td>
                <td  style="width: 40%;">
                    <input id="txtvoucherno" onfocus="DoFocus(this);" style="width: 60%; text-transform: capitalize;" onblur="DoBlur(this);" class="form-control input-sm" disabled="disabled"/>
                </td>
            </tr>
            <tr>
                <td  style="width: 18%; padding-left: 8%">
                    Name &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 60%; text-transform: capitalize;" />
                </td>
            </tr>
            <tr>
                <td  style="width: 18%; padding-left: 8%">
                    ID Name &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtidname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 60%; text-transform: capitalize;" />
                </td>
            </tr>
            <tr>
                <td  style="width: 18%; padding-left: 8%">
                    ID No &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtidno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 60%; text-transform: capitalize;" />
                </td>
            </tr>
            <tr>
                <td  style="width: 18%; padding-left: 8%">
                    Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtcashdate" onfocus="DoFocus(this);" style="width: 20%; text-transform: capitalize;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td  style="width: 18%; padding-left: 8%">
                    Cash Amount Rs&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtcashamount" style="width: 60%; text-transform: capitalize;" onfocus="DoFocus(this);" class="form-control input-sm"  onkeydown="fnNumericvalidation1(this);"/>
                </td>
            </tr>
        </table>
        <table style="width: 100%; display: none" class="data-table" id="tblecs">
            <tr>
                <td class="pagedivheader" colspan="2">
                    FOR TRANSFER
                </td>
            </tr>
            <tr>
                <td style="width: 18%; padding-left: 8%;">
                    Bank Name &nbsp;&nbsp;
                </td>
                <td  style="width: 40%;">
                    <input id="txtecsbankname" onfocus="DoFocus(this);" onblur="DoBlur(this);"  class="form-control input-sm"
                        style="width: 60%; text-transform: capitalize;" autocomplete="off" />
                </td>
            </tr>
            <tr>
                <td  style="width: 18%; padding-left: 8%">
                    Account No &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtecsaccountno" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 60%; text-transform: capitalize;" />
                </td>
            </tr>
        
            <tr>
                <td  style="width: 18%; padding-left: 8%">
                    Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtecsdate" style="width: 20%; text-transform: capitalize;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                    <td  style="width: 18%; padding-left: 8%">
                        Transaction ID &nbsp;&nbsp;
                    </td>
                    <td>
                        <input id="txtchequeno1" onfocus="DoFocus(this);" style="width: 60%; text-transform: capitalize;" onblur="DoBlur(this);" class="form-control input-sm" maxlength="16" autocomplete="off"/>
                    </td>
                </tr>
            <tr>
                <td  style="width: 18%; padding-left: 8%">
                    Amount Rs&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtecsamount" style="width: 60%; text-transform: capitalize;" onfocus="DoFocus(this);" class="form-control input-sm" onkeydown="fnNumericvalidation1(this);" autocomplete="off"/>
                </td>
            </tr>
        </table>
        <table class="data-table" id="tableexit" style="width: 100%;">
            <tr>
                <td align="center">
                    &nbsp&nbsp&nbsp
                    <%--<input class="btn btn-github"  id="btnsubmit" value="SUBMIT" type="button" name="BtnSubmit" onclick="fninsertOldBillPaymentEntrydetails();" />&nbsp&nbsp&nbsp&nbsp&nbsp--%>
                    <input class="btn btn-github"  id="btnsubmit" value="SUBMIT" type="button" name="BtnSubmit" onclick="fnCheckDate();" />
                    <input class="btn btn-github"  id="btndisplayandprint" style=" display:none;" value="DISPLAY & PRINT" type="button" onclick="ShowmodaldialogueBox()" />
                    <input class="btn btn-github"  id="btnclear" value="CLEAR" type="button" onclick="window.location.reload();"/>
                    <input class="btn btn-github"  id="btnexit" value="EXIT" type="button" onclick="window.location='../Home/HomeDashboard'"/>
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
            <tr>
                <td style="width: 5%;" align="center">
                    Sr No
                </td>
                <td style="width: 5%;" align="center">
                    Bill/InvoiceNo
                </td>
                <td style="width: 30%;" align="center">
                    Date
                </td>
                <td style="width: 15%;" align="center">
                    Bank Name
                </td>
                <td style="width: 15%;" align="center">
                    Paid Amount
                </td>
                <td style="width: 15%;" align="center">
                    Payment Mode
                </td>
                <td style="width: 10%;" align="center">
                    Update
                </td>
                <%--<td style="width: 10%;" align="center">
                    Delete
                </td>--%>
            </tr>
        </table>
    </div>

</asp:Content>

