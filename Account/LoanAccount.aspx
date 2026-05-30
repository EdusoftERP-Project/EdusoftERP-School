<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LoanAccount.aspx.cs" Inherits="Account_LoanAccount" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>
    <!-- <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script>   -->
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jquery.maskedinput/1.4.1/jquery.maskedinput.js"></script>

    <style>
        .data-table {
            font-family: Book Antiqua;
        }

        .table table-condensed {
            font-family: Book Antiqua;
        }

        .disabled-field {
            background-color: #f5f5f5;
            cursor: not-allowed;
        }
    </style>

    <script type="text/javascript" language="javascript">

        window.BankOpeningBalance = 0;

        window.IsBankSelected = false;

        window.HasLoanPayment = false;

        window.OriginalLoanAmount = 0;

        window.OriginalInterestAmount = 0;

        $(document).ready(function () {

            FnGetSection();
            $('#txtdate')[0].value = fngetDate();
            $('#txtdate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $('#txtloandate')[0].value = fngetDate();
            $('#txtloandate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $('#txtpaymentdate').val(fngetDate());
            $('#txtpaymentdate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });


            $("#tblDisplayAccount").hide();
            $('#tblActionButtons').show();


            //$('#txtbankname').keyup(function () {
            //    if (this.value.length >= 1) {
            //        fngetBankNameOnKeyPress1(this);
            //    }
            //});

            // Only alphabets (name fields)
            //fnAlphavalidation('#txtname');

            $('#txtbankname').autocomplete({
                minLength: 1,
                delay: 200,
                source: function (request, response) {
                    $.ajax({
                        type: "POST",
                        url: "LoanAccount.aspx/GetBank_NamewithDetails",
                        data: JSON.stringify({ Bank_Name: request.term }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            response(msg.d);
                        }
                    });
                },
                focus: function (event, ui) {
                    event.preventDefault(); // prevents value overwrite on arrow
                    $('#txtbankname').val(ui.item.value.split('|')[1]);
                },
                select: function (event, ui) {
                    event.preventDefault();

                    var arr = ui.item.value.split('|');

                    window.Bank_Code = arr[0];
                    window.IsBankSelected = true;
                    $('#txtbankname').val($.trim(arr[1]));
                    $('#txtbranch').val($.trim(arr[2]));
                    $('#txtAccount').val($.trim(arr[3]));

                    // Fetch opening balance
                    refreshBankOpeningBalance(function () {
                        validateBankBalance();
                    });

                }
            });

            $('#txtbankname').on('keydown', function (e) {

                // Only reset when user starts typing letters/numbers
                if (
                    (e.keyCode >= 48 && e.keyCode <= 90) ||   // A–Z, 0–9
                    (e.keyCode >= 96 && e.keyCode <= 105)     // Numpad
                ) {
                    window.IsBankSelected = false;
                    window.Bank_Code = "0";
                }
            });


            $('#txtbankname').on('blur', function () {

                // If bank code already exists, DO NOT reset
                if (window.Bank_Code && window.Bank_Code !== "0") {
                    window.IsBankSelected = true;
                    return;
                }

                // Otherwise invalidate
                window.IsBankSelected = false;
                window.Bank_Code = "0";
            });


            //$('#txtamount').on('keyup change blur', function () {
            //    validateBankBalance();
            //});

            $('#txtamount, #txtInterestAmount').on('keyup input', function () {
                calculateTotalLoan();   // smooth typing
            });

            $('#txtamount, #txtInterestAmount').on('blur change paste', function () {
                calculateTotalLoan();   // ensure final calc
                validateBankBalance(); // ⚠️ safe moment
            });

            $(document).on('keydown', '#txtInterestAmount', function (e) {

                var key = e.which || e.keyCode;
                var value = this.value;

                // Allow control keys
                var allowedKeys = [8, 9, 13, 27, 37, 38, 39, 40, 46]; // backspace, tab, arrows, delete
                if ($.inArray(key, allowedKeys) !== -1) {
                    return;
                }

                // Allow numbers (0–9)
                var isNumber = (key >= 48 && key <= 57) || (key >= 96 && key <= 105);

                // Allow decimal point (only once)
                var isDecimal = (key === 190 || key === 110);

                if (isDecimal && value.indexOf('.') !== -1) {
                    e.preventDefault();
                    return;
                }

                if (!isNumber && !isDecimal) {
                    e.preventDefault();
                    return;
                }
            });

        });

        function addTableRow(jQtable, msg) {
            debugger;
            var Access = '<%= Session["Access"] %>';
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

                                tds += "<td style='width:8%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='text-transform: UPPERCASE;width:19%;'align='LEFT' >";
                                tds += msg.d[z].LocalAddress;
                                tds += "</td>";
                                break;



                            case 2:
                                tds += "<td style='text-transform: UPPERCASE;width:10%;'align='LEFT' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;


                            case 3:
                                tds += "<td style='text-transform: UPPERCASE;width:15%;'align='LEFT' >";
                                tds += msg.d[z].Address;
                                tds += "</td>";
                                break;



                            case 4:
                                tds += "<td style='text-transform: UPPERCASE;width:10%;'align='LEFT' >";
                                tds += msg.d[z].ContactNo;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='text-transform: UPPERCASE;width:15%;'align='LEFT' >";
                                tds += msg.d[z].Amount.toFixed(2);
                                tds += "</td>";
                                break;

                            case 6:
                                debugger;
                                tds += "<td style='width:5%;' align='center'>";
                                tds += "<a href='#'  onclick='ConfirmDelete1(" + msg.d[z].LocalAddress + ")' class='btn btn-info btn-xs'><b>Update</b>&emsp;<span class='btn btn-default'></span></a>"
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

                $('#displaydetail input:text').each(function (index) {
                    var textbox = $(this)[0];
                    fnkeydown(textbox);
                });
            }

        }

        function ConfirmDelete1(Id) {
            debugger;
            jConfirm('Edit Account?', 'Confirm Action', function (r) {
                if (r) {
                    EditAccount2(Id);

                }
            });
        }

        function EditAccount2(Id) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{Id: '" + Id + "'}",
                url: "LoanAccount.aspx/EditAccount2",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    $("#table1").show();
                    $("#table2").show();   // ✅ SHOW ONLY ON EDIT
                    $("#tblDisplayAccount").hide();
                    $('#tblActionButtons').show(); // ✅ show buttons only while editing
                    $('#btnsubmit')[0].value = "Update";
                    $("#txtdate").val(JSON.parse(msg.d)[0].Date);
                    $("#txtloanno").val(JSON.parse(msg.d)[0].LoanAcountNo);
                    $("#txtname").val(JSON.parse(msg.d)[0].Name);
                    $("#txtcontact").val(JSON.parse(msg.d)[0].ContactNo);
                    $("#txtDescription").val(JSON.parse(msg.d)[0].Address);
                    $("#txtemail").val(JSON.parse(msg.d)[0].EmailId);
                    $("#txtloandate").val(JSON.parse(msg.d)[0].Loandate);
                    $("#txtamount").val(JSON.parse(msg.d)[0].LoanAmount.toFixed(2));
                    window.OldLoanAmount = parseFloat(JSON.parse(msg.d)[0].LoanAmount) || 0;

                    //$("#ddlsection").empty();
                    //$("#ddlsection").append("<option value=" + item.NoteBookName + ">" + item.AccountType + "</option>");

                    $("#txtInterestAmount").val(JSON.parse(msg.d)[0].InterestAmount);
                    $("#txtTotalLoanAmount").val(JSON.parse(msg.d)[0].TotalLoanAmount);

                    // === PAYMENT DETAILS (ADD THIS) ===

                    var data = JSON.parse(msg.d)[0];

                    // 🔴 Payment flag from backend
                    window.HasLoanPayment = data.HasPayment === 1;

                    // 🔴 Lock original values (VERY IMPORTANT)
                    window.OriginalLoanAmount = parseAmount($('#txtamount').val());
                    window.OriginalInterestAmount = parseAmount($('#txtInterestAmount').val());

                    // 🔴 Remove old handlers to avoid double popup
                    $('#txtamount, #txtInterestAmount').off('focus');

                    // 🔴 Attach popup ONLY in edit mode
                    $('#txtamount, #txtInterestAmount').on('focus', function () {

                        if (window.HasLoanPayment) {
                            jAlert(
                                "Payment already exists for this loan.\nLoan Amount and Interest cannot be modified.",
                                "Update Restricted",
                                function () {
                                    $('#txtamount').val(window.OriginalLoanAmount.toFixed(2));
                                    $('#txtInterestAmount').val(window.OriginalInterestAmount.toFixed(2));
                                    $('#txtamount').blur();
                                    $('#txtInterestAmount').blur();
                                }
                            );
                        }
                    });


                    // set payment mode first
                    if (data.PaymentMode) {
                        $('input[name="rdCashCheque"][value="' + data.PaymentMode + '"]').prop('checked', true);
                        OnRadioClick12({ value: data.PaymentMode });
                    }


                    // now populate values
                    $("#txtbankname").val(data.BankName);
                    $("#txtbranch").val(data.BankBranch);
                    $("#txtAccount").val(data.BankAccountNo);
                    $("#txtchequeno_transactionid").val(data.ChequeNo_Transaction);
                    $("#txtpaymentdate").val(data.PaymentDate);

                    // restore bank id for save
                    window.Bank_Code = data.BankId;
                    window.IsBankSelected = true;
                    refreshBankOpeningBalance();

                    // 🔐 LOCK PAYMENT FIELDS IF PAYMENT EXISTS
                    if (window.HasLoanPayment) {

                        lockPaymentFields();

                        var mode = data.PaymentMode; // "3" = Cheque, "5" = UPI

                        if (mode === "3") {
                            $('#ChangePaymentName').text('Cheque No (Locked)');
                        }

                        if (mode === "5") {
                            $('#ChangePaymentName').text('Transaction ID (Locked)');
                        }

                        $('input[name="rdCashCheque"]').prop('disabled', true);
                    }

                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function FnGetSection() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "IncomeMaster.aspx/Getsection",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $("#ddlsection").empty();
                    $("#ddlsection").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        debugger;
                        //                        $("#ddlsection").append("<option value='" + obj.ID + "'>" + obj.PettyCashType + "</option>");
                        $("#ddlsection").append("<option value='" + obj.AccountHolderName + "'>" + obj.PettyCashType + "</option>");


                    });
                },
                error: function (msg) {
                    jAlert('Section cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }

        function validateBankBalance() {

            // Bank not selected → skip
            if (!window.Bank_Code || window.Bank_Code === "0") {
                return true;
            }

            var newAmt = parseAmount($('#txtamount').val());
            if (isNaN(newAmt) || newAmt <= 0) {
                return true;
            }

            var mode = $('input[name="radiobutton"]:checked').val(); // 1 = ADD, 2 = UPDATE
            var oldAmt = window.OldLoanAmount || 0;

            var delta = (mode === "2") ? (newAmt - oldAmt) : newAmt;

            // Only block if EXTRA money is required
            if (delta > 0 && delta > window.BankOpeningBalance) {

                jAlert(
                    "Insufficient bank balance.\n\n" +
                    "Available Balance : " + window.BankOpeningBalance.toFixed(2) + "\n" +
                    "Required Amount   : " + delta.toFixed(2),
                    "Insufficient Balance"
                );

                $('#btnsubmit').prop('disabled', true);
                return false;
            }

            $('#btnsubmit').prop('disabled', false);
            return true;
        }

        function fngetdata() {
            debugger;

            //var loanAmount = parseFloat($('#txtamount').val()) || 0;

            // strict comparison (even 0.000001 fails)
            // 🚨 FINAL FRONTEND GATE (cannot bypass)
            if (!validateBankBalance()) {
                return false;
            }


            if ($("#txtname").val().trim() === "") {
                return showErrorAndFocus("Please Enter Name", "#txtname");
            }

            if ($("#txtcontact").val().trim() === "") {
                return showErrorAndFocus("Please Enter Contact Number", "#txtcontact");
            }

            if ($("#txtemail").val().trim() === "") {
                return showErrorAndFocus("Please Enter Email", "#txtemail");
            }

            if ($("#txtamount").val().trim() === "") {
                return showErrorAndFocus("Please Enter Loan Amount", "#txtamount");
            }

            if ($("#txtInterestAmount").val().trim() === "") {
                return showErrorAndFocus("Please Enter Interest Amount", "#txtInterestAmount");
            }

            if ($("#ddlsection").val() === "0") {
                return showErrorAndFocus("Please Select Account Holder", "#ddlsection");
            }

            // ===== PAYMENT VALIDATION =====
            var paymentMode = $('input[name="rdCashCheque"]:checked').val();

            if (!paymentMode) {
                jAlert("Please select payment mode (Cheque / UPI)", "Information", function () {
                    $('input[name="rdCashCheque"]').first().focus();
                });
                return false;
            }


            // Bank mandatory for both Cheque & UPI
            if (!window.Bank_Code || window.Bank_Code === "0") {
                return showErrorAndFocus(
                    "Please select Bank Name from the list using Down Arrow and Enter key",
                    "#txtbankname"
                );
            }


            if ($('#txtpaymentdate').val().trim() === "") {
                return showErrorAndFocus("Please enter Payment Date", "#txtpaymentdate");
            }

            var ref = $('#txtchequeno_transactionid').val().trim();

            // Cheque
            if (paymentMode === "3") {
                if (ref === "") {
                    return showErrorAndFocus("Please enter Cheque Number", "#txtchequeno_transactionid");
                }
                if (!/^\d{6}$/.test(ref)) {
                    return showErrorAndFocus("Cheque Number must be exactly 6 digits", "#txtchequeno_transactionid");
                }
            }

            // UPI / ECS
            if (paymentMode === "5") {
                if (ref === "") {
                    return showErrorAndFocus("Please enter Transaction ID", "#txtchequeno_transactionid");
                }
                if (ref.length < 12 || ref.length > 16) {
                    return showErrorAndFocus("Transaction ID must be between 12 to 16 characters", "#txtchequeno_transactionid");
                }
            }



            var obj = {
                Date: $('#txtdate').val(),
                Name: $('#txtname').val(),
                ContactNo: $('#txtcontact').val(),
                Description: $('#txtDescription').val(),
                EmailId: $('#txtemail').val(),
                LoanDate: $('#txtloandate').val(),
                LoanAmount: $('#txtamount').val(),
                InterestAmount: $('#txtInterestAmount').val(),
                TotalLoanAmount: $('#txtTotalLoanAmount').val(),

                PaymentMode: paymentMode,
                BankId: window.Bank_Code || "0",
                BankName: $('#txtbankname').val(),
                BankBranch: $('#txtbranch').val(),
                BankAccountNo: $('#txtAccount').val(),
                ChequeNo_Transaction: $('#txtchequeno_transactionid').val(),
                PaymentDate: $('#txtpaymentdate').val(),

                radiobutton: $('input[name="radiobutton"]:checked').val(),
                LoanAccountNno: $('#txtloanno').val(),
                AccountHolder: $('#ddlsection option:selected').val()
            };

            $.ajax({
                type: "POST",
                url: "LoanAccount.aspx/InsertLoanAcount",
                data: JSON.stringify({ obj: obj }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    if (!msg || !msg.d) {
                        jAlert("Unexpected server response", "Error");
                        return;
                    }

                    // ===== UPDATE SUCCESS =====
                    if (msg.d === "200") {
                        jAlert("Loan details updated successfully", "Message", function () {

                            refreshBankOpeningBalance(); // 🔁 ALWAYS refresh

                            clearLoanFields();
                            clearPaymentFields();
                            // Reset UI after update
                            $('#table2').hide();              // ✅ hide payment
                            $('#table1').hide();
                            $('#tblDisplayAccount').show();   // ✅ go back to list
                            $('#tblActionButtons').hide();
                            DisplayAccountInformation();
                        });
                        return;
                    }

                    // ===== Payment Already Done 
                    if (msg.d === "-400") {
                        jAlert(
                            "Payment already exists for this loan.\nLoan Amount and Interest cannot be modified.",
                            "Update Not Allowed"
                        );
                        return;
                    }

                    // ===== Opening Balance is Not Proper 
                    if (msg.d === "-300") {
                        jAlert("Insufficient bank balance. Loan cannot be created.", "Error");
                        return;
                    }


                    // ===== UPDATE FAILED =====
                    if (msg.d === "-200") {
                        jAlert("Error occurred while updating loan", "Error");
                        return;
                    }

                    // ===== ADD FAILED (DUPLICATE) =====
                    if (msg.d === "-100") {
                        jAlert("Loan Account already exists", "Error");
                        return;
                    }

                    // ===== ADD SUCCESS =====
                    // msg.d now contains LoanAcountNo
                    jAlert("Loan created successfully. Loan A/C No: " + msg.d, "Message", function () {

                        $('#txtloanno').val(msg.d);

                        // IMPORTANT RULE:



                        clearLoanFields();
                        clearPaymentFields();

                        // Stay on ADD screen
                        $('#table1').show();
                    });
                },
                error: function (xhr) {
                    console.log(xhr.responseText);
                    jAlert("Server error. Please try again.", "Error");
                }
            });
        }

        function DisplayAccountInformation() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "LoanAccount.aspx/DisplayAccountInformation",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#tblDisplayAccount tbody').remove();
                    $('#tblDisplayAccount').append('<tbody></tbody>');

                    $('#tblDisplayAccount').show();
                    addTableRow('#tblDisplayAccount', msg);

                    //    addTableRow('#tableUpdate', msg);

                    //                    $("#tblDisplayAccount").find("tbody").empty();

                    //                    var data = JSON.parse(msg.d);
                    //                    $.each(data, function (index, obj) {
                    //                        debugger;

                    //                        $("#tblDisplayAccount").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td style=' text-align:left;'>" + (index + 1) + "</td><td style=' text-align:left;'>" + obj.BankName + "</td> <td style=' text-align:left;'>" + obj.Branch + " </td><td style=' text-align:left;'>" + obj.AccountNo + "</td><td style=' text-align:left;'>" + obj.AccountType + "</td><td style=' text-align:left;'>" + obj.accountholdername + "</td> <td style=' text-align:right;'>" + obj.OpeningBalance.toFixed(2) + "</td><td style=' text-align:right;'> <a href='javascript:void(0);' style='text-decoration: none;background-color:red;'onclick=PromptAlert('" + obj.Id + "')>Delete<span  class='glyphicon glyphicon-trash'></a>&nbsp; </td><td style=' text-align:right;'><a href='javascript:void(0);' style='text-decoration: none;background-color:yellow;' onclick=EditAccount('" + obj.Id + "')>Edit<span  class='glyphicon glyphicon-edit'></a></td></tr>");

                    //                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }

        function Clear() {
            clearPaymentFields();
            clearLoanFields();
        }

        function OnRadioClick(radio) {

            var val = radio.value;   // ✅ extract value properly

            // 🔴 FULL RESET of edit-only flags
            window.HasLoanPayment = false;
            window.OriginalLoanAmount = 0;
            window.OriginalInterestAmount = 0;

            // 🔴 REMOVE EDIT-ONLY HANDLERS
            $('#txtamount, #txtInterestAmount').off('focus');

            clearLoanFields();
            clearPaymentFields();

            if (val === "1") { // ADD
                $('#table1').show();
                $('#tblDisplayAccount').hide();
                $('#table2').show();
                $('#tblActionButtons').show(); // ✅ SHOW buttons
                // reset update state
                $('#btnsubmit').val('Submit');
                $('#txtloanno').val('');
            }
            else { // UPDATE LIST
                $('#table1').hide();
                $('#tblDisplayAccount').show();
                $('#table2').hide();
                $('#tblActionButtons').hide(); // ❌ HIDE buttons
                DisplayAccountInformation();
            }
        }

        function calculateTotalLoan() {

            var loan = parseAmount($('#txtamount').val());
            var interest = parseAmount($('#txtInterestAmount').val());

            var total = loan + interest;
            $('#txtTotalLoanAmount').val(total.toFixed(2));
        }

        function OnRadioClick12(radio) {

            $('#txtchequeno_transactionid').val('');
            $('#txtbankname').val('');
            $('#txtbranch').val('');
            $('#txtAccount').val('');
            window.Bank_Code = "0";

            if (radio.value === "3") { // CHEQUE
                $('#ChangePaymentName').text('Cheque No');
                $('#txtchequeno_transactionid')
                    .attr('placeholder', 'Enter 6-digit Cheque No');
            }
            else if (radio.value === "5") { // UPI
                $('#ChangePaymentName').text('Transaction ID');
                $('#txtchequeno_transactionid')
                    .attr('placeholder', 'Enter 12–16 digit Transaction ID');
            }
            window.BankOpeningBalance = 0;
            $('#btnsubmit').prop('disabled', false);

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
                    url: "LoanAccount.aspx/GetBank_NamewithDetails",
                    data: "{Bank_Name:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({
                            source: msg.d,
                            minLength: 1,
                            delay: 100,
                            selectFirst: true,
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

        function clearPaymentFields() {
            $('#txtbankname').val('');
            $('#txtbranch').val('');
            $('#txtAccount').val('');
            $('#txtchequeno_transactionid').val('');
            $('#txtpaymentdate').val(fngetDate());

            $('input[name="rdCashCheque"]').prop('checked', false);
            $('input[name="rdCashCheque"][value="3"]').prop('checked', true); // default CHEQUE

            $('#ChangePaymentName').text('Cheque No');
            window.Bank_Code = "0";
            window.BankOpeningBalance = 0;
            $('#btnsubmit').prop('disabled', false);
            $('#txtbankname, #txtbranch, #txtAccount, #txtchequeno_transactionid, #txtpaymentdate')
                .prop('disabled', false)
                .removeClass('disabled-field');

            $('input[name="rdCashCheque"]').prop('disabled', false);
        }

        function clearLoanFields() {

            // Dates
            $('#txtdate').val(fngetDate());
            $('#txtloandate').val(fngetDate());

            // Loan identifiers
            $('#txtloanno').val('');

            // Basic details
            $('#txtname').val('');
            $('#txtcontact').val('');
            $('#txtemail').val('');
            $('#txtDescription').val('');

            // Amounts
            $('#txtamount').val('0.00');
            $('#txtInterestAmount').val('0.00');
            $('#txtTotalLoanAmount').val('0.00');

            window.OldLoanAmount = 0;

            window.BankOpeningBalance = 0;

            window.IsBankSelected = false;

            window.HasLoanPayment = false;

            window.OriginalLoanAmount = 0;

            window.OriginalInterestAmount = 0;

            // Reset submit button
            $('#btnsubmit').val('Submit');
        }

        //$(document).on('keypress', '#txtchequeno_transactionid', function (e) {
        //    var charCode = e.which ? e.which : e.keyCode;
        //    if (charCode < 48 || charCode > 57) {
        //        e.preventDefault();
        //    }
        //});

        $('#txtchequeno_transactionid').blur(function () {
            var mode = $('input[name="rdCashCheque"]:checked').val();
            var val = $(this).val().trim();

            if (mode === "3" && val && !/^\d{6}$/.test(val)) {
                jAlert("Cheque Number must be exactly 6 digits", "Information");
                $(this).focus();
            }

            if (mode === "5" && val && (val.length < 12 || val.length > 16)) {
                jAlert("Transaction ID must be between 12 to 16 characters", "Information");
                $(this).focus();
            }
        });

        $(document).on('keydown', '#txtchequeno_transactionid', function (e) {

            var mode = $('input[name="rdCashCheque"]:checked').val();
            var val = this.value;

            // Allow control/navigation keys
            var allowedKeys = [8, 9, 13, 27, 37, 38, 39, 40, 46];
            if ($.inArray(e.keyCode, allowedKeys) !== -1) {
                return;
            }

            // ================= CHEQUE =================
            if (mode === "3") {

                var isNumber =
                    (e.keyCode >= 48 && e.keyCode <= 57) ||   // 0–9
                    (e.keyCode >= 96 && e.keyCode <= 105);    // numpad

                if (!isNumber) {
                    e.preventDefault();
                    return;
                }

                if (val.length >= 6) {
                    e.preventDefault();
                    return;
                }
            }

            // ================= TRANSFER =================
            if (mode === "5") {

                var isAlphaNumeric =
                    (e.keyCode >= 48 && e.keyCode <= 57) ||   // 0–9
                    (e.keyCode >= 65 && e.keyCode <= 90) ||   // A–Z
                    (e.keyCode >= 97 && e.keyCode <= 122);    // a–z

                if (!isAlphaNumeric) {
                    e.preventDefault();
                    return;
                }

                if (val.length >= 16) {
                    e.preventDefault();
                    return;
                }
            }
        });


        function parseAmount(val) {
            if (!val) return 0;
            return parseFloat(val.toString().replace(/,/g, '').trim()) || 0;
        }

        $(document).on('keydown', '#txtname', function (e) {

            var key = e.keyCode;

            // Allow: backspace, tab, space, arrows, delete
            if (
                key === 8 || key === 9 || key === 32 ||
                key === 37 || key === 38 || key === 39 || key === 40 ||
                key === 46
            ) {
                return;
            }

            // Allow A-Z
            if (key >= 65 && key <= 90) {
                return;
            }

            // Block everything else
            e.preventDefault();
        });

        $('#txtamount, #txtInterestAmount').on('blur', function () {

            var val = parseAmount($(this).val());
            $(this).val(val.toFixed(2));

            calculateTotalLoan();
        });

        function refreshBankOpeningBalance(callback) {

            // No bank selected → reset & exit
            if (!window.Bank_Code || window.Bank_Code === "0") {
                window.BankOpeningBalance = 0;
                if (typeof callback === "function") callback();
                return;
            }

            $.ajax({
                type: "POST",
                url: "LoanAccount.aspx/GetBankOpeningBalance",
                data: JSON.stringify({ BankId: window.Bank_Code }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (res) {
                    window.BankOpeningBalance = parseFloat(res.d) || 0;

                    // Optional callback (used after update)
                    if (typeof callback === "function") {
                        callback();
                    }
                },
                error: function () {
                    // fail-safe
                    window.BankOpeningBalance = 0;
                    if (typeof callback === "function") callback();
                }
            });
        }

        function showErrorAndFocus(message, selector) {
            jAlert(message, "Information", function () {
                $(selector).focus();
            });
            return false;
        }

        function lockPaymentFields() {

            // Bank details
            $('#txtbankname').prop('disabled', true).addClass('disabled-field');
            $('#txtbranch').prop('disabled', true).addClass('disabled-field');
            $('#txtAccount').prop('disabled', true).addClass('disabled-field');

            // Cheque / Transaction
            $('#txtchequeno_transactionid').prop('disabled', true).addClass('disabled-field');

            // Payment date
            $('#txtpaymentdate').prop('disabled', true).addClass('disabled-field');
        }

    </script>

    <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />
    <input type="hidden" value="Master" class="pageHead" />
    <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">Account >>Loan Account </span>


    <table class="data-table">

        <tr>
            <td style="color: black" align="center" class="" colspan="3" valign="middle">
                <input type="radio" value="3" id="Radio1" checked="checked" class="inputRadio1" name="radiobutton1"
                    onclick="window.location='../Account/LoanAccount.aspx'" />&nbsp;&nbsp;<span style="font-family: Book Antiqua; text-transform: capitalize;">Loan & Liability(Expense)</span>&nbsp&nbsp<input type="radio"
                        value="4" id="Radio2" class="inputRadio1" name="radiobutton2" onclick="window.location='../Account/LoanAndAdvanceIncome.aspx'" />&nbsp;&nbsp;<span style="font-family: Book Antiqua; text-transform: capitalize;">Loan & Advances(income(Asset))</span>
            </td>
        </tr>
    </table>
    <table class="data-table">
        <tr>
            <td style="color: black" align="center" class="" colspan="5" valign="middle">
                <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style="font-family: Book Antiqua; text-transform: capitalize;">ADD</span>&nbsp&nbsp<input type="radio"
                        value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style="font-family: Book Antiqua; text-transform: capitalize;"> UPDATE</span>
            </td>
        </tr>
    </table>


    <table class="data-table" id="table1">
        <tr>
            <td colspan="4" class="pagedivheader" align="center" style="text-transform: capitalize;">Loan & Liability
            </td>
        </tr>

        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 25%; text-transform: capitalize;">Date
            </td>
            <td>
                <input type="text" placeholder="DD/MM/YYYY" class="form-control input-sm dateInput" style="width: 150px;" id="txtdate" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform: capitalize;">Loan A/C No.
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtloanno" disabled="disabled" />
            </td>
        </tr>



        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 25%; text-transform: capitalize;">Name
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 200px; text-transform: uppercase;"
                    id="txtname" autocomplete="off" spellcheck="false" autocorrect="off" autocapitalize="off" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform: capitalize;">Contact no.
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px; text-transform: uppercase;"
                    id="txtcontact" maxlength="10" onkeydown="fnNumericvalidation(this);" autocomplete="off" spellcheck="false" autocorrect="off" autocapitalize="off" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%;">EmailId
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 200px; text-transform: lowercase;"
                    id="txtemail" autocomplete="off" spellcheck="false" autocorrect="off" autocapitalize="off" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform: capitalize;">Loan Date
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtloandate" autocomplete="off" spellcheck="false" autocorrect="off" autocapitalize="off" />
            </td>

        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform: capitalize;">Loan Amount
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtamount" placeholder="0.00" onkeydown="fnNumericvalidation1(this);" onkeyup="calculateTotalLoan();" autocomplete="off" spellcheck="false" autocorrect="off" autocapitalize="off" />
            </td>


            <%-- <td class="style1" style="width:10%;">
                Account Holder
            </td>
            <td>
                <select class="form-control input-sm" id="ddlsection" style="width: 150px; text-transform: capitalize;">
                    <option value="0">Select</option>
                </select>
            </td>--%>
        </tr>
        <tr>
            <td align="right">Interest Amount</td>
            <td>
                <input type="text"
                    id="txtInterestAmount"
                    class="form-control input-sm"
                    placeholder="0.00"
                    style="width: 200px;"
                    autocomplete="off" spellcheck="false" autocorrect="off" autocapitalize="off"
                    onkeyup="calculateTotalLoan();" />
            </td>

            <td align="right">Total Loan Amount</td>
            <td>
                <input type="text"
                    id="txtTotalLoanAmount"
                    style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform: capitalize;"
                    class="form-control input-sm"
                    autocomplete="off" spellcheck="false" autocorrect="off" autocapitalize="off"
                    readonly />
            </td>
        </tr>
        <%-- <tr>

                  <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Transaction Mode
            </td>

            <td>
                <select class="form-control input-sm" id="ddlTransactionMode" style="width: 150px; text-transform:capitalize; font-family:Book Antiqua;">
                    <option value="0">--SELECT--</option>
                    <option value="2">Cheque/DD</option>
                    <option value="3" id="idd">Online</option>
                </select>
            </td>

            </tr>--%>

        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform: capitalize;">Description
            </td>
            <td colspan="3">
                <textarea class="form-control input-sm" style="width: 250px;" rows="3" id="txtDescription"></textarea>
            </td>
        </tr>
        <%--<tr>
            <td align="center" colspan="4">
                <input class="btn btn-success" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-info" id="btnclear" value="Clear" type="button" onclick="Clear()" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-warning" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                <input class="btn btn-yellow" id="btndisplay" value="Generate" type="button" onclick="ShowmodaldialogueBox();" style="display: none;" />
            </td>
        </tr>--%>
    </table>
    <br />
    <table class="data-table" id="table2" style="width: 90%;">
        <tr>
            <td colspan="4" align="center" class="pagedivheader">
                <input type="radio" value="3" name="rdCashCheque" checked onclick="OnRadioClick12(this);" />
                CHEQUE
            &nbsp;&nbsp;
            <input type="radio" value="5" name="rdCashCheque" onclick="OnRadioClick12(this);" autocomplete="off" spellcheck="false" autocorrect="off" autocapitalize="off" />
                TRANSFER
            </td>
        </tr>

        <tr>
            <td align="right">Bank Name</td>
            <td>
                <input id="txtbankname" class="form-control input-sm" autocomplete="off" spellcheck="false" autocorrect="off" autocapitalize="off" />
            </td>
        </tr>

        <tr>
            <td align="right">Branch</td>
            <td>
                <input id="txtbranch" class="form-control input-sm" readonly />
            </td>
        </tr>

        <tr>
            <td align="right">Account No</td>
            <td>
                <input id="txtAccount" class="form-control input-sm" readonly />
            </td>
        </tr>

        <tr>
            <td align="right">Payment Date</td>
            <td>
                <input id="txtpaymentdate" class="form-control input-sm" autocomplete="off" spellcheck="false" autocorrect="off" autocapitalize="off" />
            </td>
        </tr>

        <tr>
            <td align="right">
                <span id="ChangePaymentName">Cheque No</span>
            </td>
            <td>
                <input id="txtchequeno_transactionid" class="form-control input-sm" autocomplete="off" spellcheck="false" autocorrect="off" autocapitalize="off" />
            </td>
        </tr>
    </table>

    <br />
    <table class="data-table" id="tblActionButtons" style="width: 90%;" align="center">
        <tr>
            <td align="center">
                <input class="btn btn-success" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                &nbsp;&nbsp;&nbsp;
            <input class="btn btn-info" id="btnclear" value="Clear" type="button" onclick="Clear()" />
                &nbsp;&nbsp;&nbsp;
            <input class="btn btn-warning" id="btnexit" value="Exit" type="button"
                onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>

    <table class="data-table table-striped" style="width: 85%;" align="center" id="tblDisplayAccount">
        <thead>
            <tr style="width: 70%; color: Blue;">
                <td style="text-transform: capitalize; font-family: Book Antiqua; text-align: left;">Sr.No
                </td>
                <td style="text-transform: capitalize; font-family: Book Antiqua; text-align: center; width: 90px">Loan A/C No
                </td>
                <td style="text-transform: capitalize; font-family: Book Antiqua; text-align: center; width: 380px">Name
                </td>
                <td style="text-transform: capitalize; font-family: Book Antiqua; text-align: center; width: 120px">Discription
                </td>
                <td style="text-transform: capitalize; font-family: Book Antiqua; text-align: center; width: 90px">Contact No
                </td>

                <td style="text-transform: capitalize; font-family: Book Antiqua; text-align: center; width: 100px">Amount   
                </td>
                <td style="text-transform: capitalize; font-family: Book Antiqua; text-align: center;">Edit
                </td>

            </tr>
        </thead>
    </table>

</asp:Content>

