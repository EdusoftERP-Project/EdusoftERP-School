<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="CounterCollectionEntry.aspx.cs" Inherits="Account_CounterCollectionEntry" %>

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
         .even{background-color:#E5E4E2}
         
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

    </style>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {

            $('#txtAmount').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
            });

            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });

            $('#ddlBank').on('change', function () {
                GetAccountNumbers();
            });

   

            if ($("#rbtAddition").is(":checked")) {
                $("#btnUpdate").hide();
                $("#btnSubmit").show();
                // $("#txtbankname").focus();
                $("#tableUpdate").hide();
                $("#tableAdd").show();
            }
            else {
                $("#btnUpdate").show();
                $("#btnSubmit").hide();
                $("#tableUpdate").show();
                $("#tableAdd").hide();
            }

            $("#rbtAddition").on("click", function () {

                if ($("#rbtAddition").is(":checked")) {
                    $("#btnUpdate").hide();
                    $("#btnSubmit").show();
                    // $("#txtbankname").focus();
                    $("#hiddendemo").hide();
                    $("#tableUpdate").hide();
                    $("#table1").show();
                }
                else {
                    $("#btnUpdate").show();
                    $("#btnSubmit").hide();
                    // $("#txtbankname").focus();
                    $("#tableUpdate").show();
                    $("#table1").hide();
                }
            });

            $("#rbtUpdation").on("click", function () {
                if ($("#rbtUpdation").is(":checked")) {

                    $("#btnUpdate").show();
                    $("#btnSubmit").hide();
                    $("#tableUpdate").show();
                    $("#table1").hide();
                    DisplayAccountInformation();
                }
                else {
                    $("#btnUpdate").hide();
                    $("#btnSubmit").show();
                    //$("#txtbankname").focus();
                    $("#tableUpdate").hide();
                    $("#table1").show();
                }
            });




            $(".rowRegular").show();
            $("#newname").hide();

            $("#ddlTransactionMode").show();
            $("#ddlTransactionMode2").hide();
            $(".rowChequeInfo").hide();
            $("#tdcheque").hide();
            $("#tdd").hide();
            $("#tdref").hide();
            $("#txtChequeNo").hide();
            $("#tdchequedate").hide();
            $("#tddddate").hide();
            $("#txtChequeDate").hide();
            $("#tdbankname").hide();
            $("#txtBankName").hide();
            $("#tdbranch").hide();
            $("#txtBranchName").hide();
            $("#newname").hide();
            $("#ddslip").hide();
            $("#txtBankVoucher").hide();
            $("#tdIFIScode").hide();
            $("#txtIFIScode").hide();
            $("#tdTransferBank").hide();
            $("#tdTransferBranch").hide();

            $("#lbldescription").hide();
            $("#txtdescription").hide();

            $(".rowChequeInfo").hide();
            $(".rowCashTransfer").hide();

            GetBankList();
            //GetBankList1();
            $("#ddlTransactionType").on("change", function () {
                debugger;
                if ($("#ddlTransactionType").val() == "3") {
                    if ($('input[name=radiobutton]:checked').val() == "1") {

                        $(".rowRegular").hide();
                        $("#lbldescription").show();
                        $("#txtdescription").show();

                        $("#lbltransmode").hide();
                        $("#seltransmode").hide();

                        //                        $(".rowRegular").show();
                        $(".rowChequeInfo").show();
                        $(".rowCashTransfer").show();
                        $("#tdcheque").hide();
                        $("#tdd").hide();
                        $("#tdref").hide();
                        $("#ddslip").hide();
                        $("#txtChequeNo").hide();
                        $("#tdchequedate").hide();
                        $("#tddddate").hide();
                        $("#txtChequeDate").hide();
                        $("#tdbankname").hide();
                        $("#txtBankName").show();
                        $("#tdbranch").hide();
                        $("#txtBranchName").show();
                        $("#txtBankVoucher").hide();
                        $("#tdTransferBank").show();
                        $("#tdTransferBranch").show();
                        $("#tdgivenby").hide();
                        $("#tdtransfertname").show();
                        $("#txtGivenBy").show();
                        $("#txtHandedOverTo").show();
                        $("#tdHandedOver").hide();
                        $("#tdTransferAcctNo").show();
                        $("#tdVoucherNo").hide();
                        $("#txtVoucherNo").hide();
                        $("#tdIFIScode").show();
                        $("#txtIFIScode").show();

                    } else {
                        $(".rowCashTransfer").show();
                        $(".rowRegular").hide();
                    }

                }
                else if ($("#ddlTransactionType").val() == "2") {
                    debugger;
                    if ($('input[name=radiobutton]:checked').val() == "1") {

                        $(".rowCashTransfer").hide();


                        $(".rowChequeInfo").show();
                        $("#tdcheque").hide();
                        $("#tdd").hide();
                        $("#tdref").hide();
                        $("#ddslip").hide();
                        $("#txtChequeNo").hide();
                        $("#tdchequedate").hide();
                        $("#tddddate").hide();
                        $("#txtChequeDate").hide();
                        $("#tdbankname").hide();
                        $("#txtBankName").hide();
                        $("#tdbranch").hide();
                        $("#txtBranchName").hide();
                        $("#txtBankVoucher").hide();
                        $("#tdIFIScode").hide();
                        $("#txtIFIScode").hide();
                        $("#tdTransferBank").hide();
                        $("#tdTransferBranch").hide();

                        $(".rowRegular").hide();
                        $("#lbldescription").show();
                        $("#txtdescription").show();

                        $("#lbltransmode").hide();
                        $("#seltransmode").hide();

                    } else {
                        $(".rowCashTransfer").hide();
                        $(".rowRegular").hide();
                    }

                }
                else if ($("#ddlTransactionType").val() == "1") {
                    if ($('input[name=radiobutton]:checked').val() == "1") {
                        $(".rowCashTransfer").hide();
                        $(".rowRegular").show();

                        $("#lbldescription").hide();
                        $("#txtdescription").hide();
                        $("#lbltransmode").show();
                        $("#seltransmode").show();

                        $(".rowChequeInfo").hide();
                        $("#tdcheque").hide();
                        $("#tdd").hide();
                        $("#tdref").hide();
                        $("#ddslip").hide();
                        $("#txtChequeNo").hide();
                        $("#tdchequedate").hide();
                        $("#txtChequeDate").hide();
                        $("#tdbankname").hide();
                        $("#txtBankName").hide();
                        $("#tdbranch").hide();
                        $("#txtBranchName").hide();
                        $("#txtBankVoucher").hide();
                        $("#tdIFIScode").hide();
                        $("#txtIFIScode").hide();
                        $("#tdTransferBank").hide();
                        $("#tdTransferBranch").hide();

                    } else {
                        $(".rowCashTransfer").hide();
                        $(".rowRegular").hide();
                    }
                }
            });

            $("#ddlTransactionMode").on("change", function () {
                debugger;
                if ($("#ddlTransactionType").val() == "1") {
                    if ($("#ddlTransactionMode").val() == "1") {

                        $("#lbltransmode").show();
                        $("#seltransmode").show();

                        $("#txtdescription").hide();
                        $("#lbldescription").hide();

                        $(".rowChequeInfo").hide();
                        $(".rowCashTransfer").hide();
                        $("#tdcheque").hide();
                        $("#tdd").hide();
                        $("#tdref").hide();
                        $("#ddslip").hide();
                        $("#txtChequeNo").hide();
                        $("#tdchequedate").hide();
                        $("#tddddate").hide();
                        $("#txtChequeDate").hide();
                        $("#tdbankname").hide();
                        $("#txtBankName").hide();
                        $("#tdbranch").hide();
                        $("#txtBranchName").hide();
                        $("#txtBankVoucher").hide();
                        $("#tdIFIScode").hide();
                        $("#txtIFIScode").hide();
                        $("#tdTransferBank").hide();
                        $("#tdTransferBranch").hide();
                    }
                    else if ($("#ddlTransactionMode").val() == "2") {
                        $(".rowChequeInfo").show();
                        $(".rowCashTransfer").hide();
                        $("#tdcheque").show();
                        $("#tdd").hide();
                        $("#tdref").hide();
                        $("#ddslip").hide();
                        $("#txtChequeNo").show();
                        $("#tdchequedate").show();
                        $("#tddddate").hide();
                        $("#txtChequeDate").show();
                        $("#tdbankname").show();
                        $("#txtBankName").show();
                        $("#tdbranch").show();
                        $("#txtBranchName").show();
                        $("#txtBankVoucher").hide();
                        $("#tdIFIScode").hide();
                        $("#txtIFIScode").hide();
                        $("#tdTransferBank").hide();
                        $("#tdTransferBranch").hide();

                    }
                    else if ($("#ddlTransactionMode").val() == "3") {
                        $(".rowChequeInfo").show();
                        $(".rowCashTransfer").hide();
                        $("#tdcheque").hide();
                        $("#tdd").show();
                        $("#tdref").hide();
                        $("#ddslip").hide();
                        $("#txtChequeNo").show();
                        $("#tdchequedate").hide();
                        $("#tddddate").show();
                        $("#txtChequeDate").show();
                        $("#tdbankname").show();
                        $("#txtBankName").show();
                        $("#tdbranch").show();
                        $("#txtBranchName").show();
                        $("#txtBankVoucher").hide();
                        $("#tdIFIScode").hide();
                        $("#txtIFIScode").hide();
                        $("#tdTransferBank").hide();
                        $("#tdTransferBranch").hide();
                    }
                    else if ($("#ddlTransactionMode").val() == "4") {
                        $(".rowChequeInfo").show();
                        $(".rowCashTransfer").hide();
                        $("#tdcheque").hide();
                        $("#tdd").hide();
                        $("#tdref").show();
                        $("#ddslip").hide();
                        $("#txtChequeNo").show();
                        $("#tdchequedate").hide();
                        $("#tddddate").hide();
                        $("#txtChequeDate").hide();
                        $("#tdbankname").show();
                        $("#txtBankName").show();
                        $("#tdbranch").hide();
                        $("#txtBranchName").hide();
                        $("#txtBankVoucher").hide();
                        $("#tdIFIScode").hide();
                        $("#txtIFIScode").hide();
                        $("#tdTransferBank").hide();
                        $("#tdTransferBranch").hide();
                    }
                }

                else if ($("#ddlTransactionType").val() == "2") {
                    debugger;

                    if ($("#ddlTransactionMode").val() == "1") {
                        $(".rowChequeInfo").show();
                        $(".rowCashTransfer").hide();
                        $("#tdcheque").show();
                        $("#tdd").hide();
                        $("#tdref").hide();
                        $("#ddslip").hide();
                        $("#txtChequeNo").show();
                        $("#tdchequedate").hide();
                        $("#tddddate").hide();
                        $("#txtChequeDate").hide();
                        $("#tdbankname").hide();
                        $("#txtBankName").hide();
                        $("#tdbranch").hide();
                        $("#txtBranchName").hide();
                        $("#txtBankVoucher").hide();
                        $("#tdIFIScode").hide();
                        $("#txtIFIScode").hide();
                        $("#tdTransferBank").hide();
                        $("#tdTransferBranch").hide();

                        $("#lbldescription").show();
                        $("#txtdescription").show();

                        $("#lbltransmode").hide();
                        $("#seltransmode").hide();

                    }
                    else if ($("#ddlTransactionMode").val() == "2") {
                        $(".rowChequeInfo").hide();
                        $(".rowCashTransfer").hide();
                        $("#tdcheque").hide();
                        $("#tdd").hide();
                        $("#tdref").hide();
                        $("#ddslip").show();
                        $("#txtChequeNo").hide();
                        $("#tdchequedate").hide();
                        $("#tddddate").hide();
                        $("#txtChequeDate").hide();
                        $("#tdbankname").hide();
                        $("#txtBankName").hide();
                        $("#tdbranch").hide();
                        $("#txtBranchName").hide();
                        $("#txtBankVoucher").show();
                        $("#tdIFIScode").hide();
                        $("#txtIFIScode").hide();
                        $("#tdTransferBank").hide();
                        $("#tdTransferBranch").hide();
                    }
                }

                else if ($("#ddlTransactionType").val() == "3") {
                    debugger;

                    if ($("#ddlTransactionMode").val() == "1") {
                        $(".rowChequeInfo").show();
                        $(".rowCashTransfer").show();

                        $("#tdcheque").show();
                        $("#tdd").hide();
                        $("#tdref").hide();
                        $("#ddslip").hide();
                        $("#txtChequeNo").show();
                        $("#tdchequedate").hide();
                        $("#tddddate").hide();
                        $("#txtChequeDate").hide();
                        $("#tdbankname").hide();
                        $("#txtBankName").show();
                        $("#tdbranch").hide();
                        $("#txtBranchName").show();
                        $("#txtBankVoucher").hide();
                        $("#tdTransferBank").show();
                        $("#tdTransferBranch").show();
                        $("#tdgivenby").hide();
                        $("#tdtransfertname").show();
                        $("#txtGivenBy").show();
                        $("#txtHandedOverTo").show();
                        $("#tdHandedOver").hide();
                        $("#tdTransferAcctNo").show();
                        $("#tdVoucherNo").hide();
                        $("#txtVoucherNo").hide();
                        $("#tdIFIScode").show();
                        $("#txtIFIScode").show();


                    }

                    else if ($("#ddlTransactionMode").val() == "2") {
                        debugger;

                        $(".rowChequeInfo").show();
                        $(".rowCashTransfer").show();
                        $("#tdcheque").hide();
                        $("#tdd").hide();
                        $("#tdref").hide();
                        $("#ddslip").show();
                        $("#txtChequeNo").hide();
                        $("#tdchequedate").hide();
                        $("#tddddate").hide();
                        $("#txtChequeDate").hide();
                        $("#tdbankname").hide();
                        $("#txtBankName").show();
                        $("#tdbranch").hide();
                        $("#txtBranchName").show();
                        $("#txtBankVoucher").show();
                        $("#tdTransferBank").show();
                        $("#tdTransferBranch").show();
                        $("#tdgivenby").hide();
                        $("#tdtransfertname").show();
                        $("#txtGivenBy").show();
                        $("#txtHandedOverTo").show();
                        $("#tdHandedOver").hide();
                        $("#tdTransferAcctNo").show();
                        $("#tdVoucherNo").hide();
                        $("#txtVoucherNo").hide();
                        $("#tdIFIScode").show();
                        $("#txtIFIScode").show();

                    }
                }
            });

            $('#ddlTransactionType').bind("change", function () {
                debugger;
                if ($('#ddlTransactionType  option:selected').text() == "Bank") {
                    $("#ddlTransactionMode").empty();
                    $("#ddlTransactionMode").append("<option  value='1' >Cash</option>");
                    $("#ddlTransactionMode").append("<option   value='2'>Cheque</option>");
                    $("#ddlTransactionMode").append("<option  value='3'>DD</option>");
                }
                if ($('#ddlTransactionType  option:selected').text() == "Petty Cash") {
                    $("#ddlTransactionMode").empty();
                    $("#ddlTransactionMode").append("<option  value='1' >Cheque</option>");

                }
                if ($('#ddlTransactionType  option:selected').text() == "Management") {
                    $("#ddlTransactionMode").empty();
                    $("#ddlTransactionMode").append("<option  value='1' >Cheque</option>");

                }


            });

       
                    function GetAccountNumbers(){
                if ($("#ddlBank").val() != "0") {
                    $.ajax({
                        type: "POST",
                        data: "{BankName: '" + $("#ddlBank").val() + "'}",
                        url: "CounterCollectionEntry.aspx/GetAccountNumbers",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            $("#ddlAccountNumber").find("option").empty();
                            $("#ddlAccountNumber").find("option").append("<option value='0'>--SELECT--</option>");
                            var branch = JSON.parse(msg.d);
                            $.each(branch, function (index, obj) {
                                $("#ddlAccountNumber").append("<option >" + obj.AccountNo + "</option>");
                            });
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
            }

            $("#btnSubmit").click(function () {
                debugger;
                if ($("#ddlTransactionType").val() == "0") {
                    jAlert('Please select transaction type.', 'Error Message', function (r) {
                        $('#ddlTransactionType').focus();
                    });
                    return;
                }
                else {
                    if ($("#ddlTransactionType").val() == "3") {
                        if ($("#txtGivenBy").val() == "") {
                            jAlert('Please enter name of person giving cash', 'Error Message', function (r) {
                                $('#txtGivenBy').focus();
                            });
                            return;
                        }
                        else if ($("#txtHandedOverTo").val() == "") {
                            jAlert('Please enter name of person receiving cash', 'Error Message', function (r) {
                                $('#txtHandedOverTo').focus();
                            });
                            return;
                        }

                        else if ($("#ddlTransactionMode").val() == "0") {
                            jAlert('Please select transaction mode.', 'Error Message', function (r) {
                                $('#ddlTransactionMode').focus();
                            });
                            return;
                        }
                        else if ($("#ddlTransactionMode").val() == "2") {

                            if ($("#txtBankName").val() == "") {
                                jAlert('Please enter bank name.', 'Error Message', function (r) {
                                    $('#txtBankName').focus();
                                });
                                return;
                            }
                            else if ($("#txtBranchName").val() == "") {
                                jAlert('Please enter branch name.', 'Error Message', function (r) {
                                    $('#txtBranchName').focus();
                                });
                                return;
                            }
                            else if ($("#txtAmount").val() == "0" || $("#txtAmount").val() == "") {
                                jAlert('Please enter amount.', 'Error Message', function (r) {
                                    $('#txtAmount').focus();
                                });
                                return;
                            }
                            else {
                                ClearTransfers();
                            }
                        }
                        else {
                            if ($("#txtAmount").val() == "" || $("#txtAmount").val() == "0" || (parseInt($("#txtAmount").val()) < 0)) {
                                jAlert('Please enter amount.', 'Error Message', function (r) {
                                    $('#txtAmount').focus();
                                });
                                return;
                            }
                            else {
                                ClearTransfers();
                            }
                        }
                    }
                    else {
                        if ($("#ddlTransactionType").val() == "1" || $("#ddlTransactionType").val() == "2") {
                            if ($("#ddlTransactionMode").val() == "0") {
                                jAlert('Please select transaction mode.', 'Error Message', function (r) {
                                    $('#ddlTransactionMode').focus();
                                });
                                return;
                            }
                            else if ($("#ddlTransactionMode").val() == "1") {
                                // Cash
                                if ($('input[name=radiobutton]:checked').val() == "2") {
                                    if ($("#ddlBank1").val() == "") {
                                        jAlert('Please select Cash name.', 'Error Message', function (r) {
                                            $('#ddlBank1').focus();
                                        });
                                        return;
                                    }
                                    else if ($("#txtAmount").val() == "" || $("#txtAmount").val() == "0" || (parseInt($("#txtAmount").val()) < 0)) {
                                        jAlert('Invalid/Bad amount entered.', 'Error Message', function (r) {
                                            $('#txtAmount').focus();
                                        });
                                        return;
                                    }
                                    else {
                                        if ($("#ddlTransactionType").val() == "1") {
                                            RegisterDeposits();
                                        }
                                        else if ($("#ddlTransactionType").val() == "2") {
                                            RegisterWithdrawls();
                                        }
                                    }
                                }
                                else if ($('input[name=radiobutton]:checked').val() == "1") {
                                    //                                    if ($("#ddlBank").val() == "0") {
                                    //                                        jAlert('Please select bank name.', 'Error Message', function (r) {
                                    //                                            $('#ddlBank').focus();
                                    //                                        });
                                    //                                        return;
                                    //                                    }
                                    //                                    else if ($("#ddlBranch").val() == "0") {
                                    //                                        jAlert('Please select branch.', 'Error Message', function (r) {
                                    //                                            $('#ddlBranch').focus();
                                    //                                        });
                                    //                                        return;
                                    //                                    }
                                    //                                    else if ($("#ddlAccountNumber").val() == "0") {
                                    //                                        jAlert('Please select account number.', 'Error Message', function (r) {
                                    //                                            $('#ddlAccountNumber').focus();
                                    //                                        });
                                    //                                        return;
                                    //                                    }
                                    if ($("#txtAmount").val() == "" || $("#txtAmount").val() == "0" || (parseInt($("#txtAmount").val()) < 0)) {
                                        jAlert('Invalid/Bad amount entered.', 'Error Message', function (r) {
                                            $('#txtAmount').focus();
                                        });
                                        return;
                                    }
                                    else {
                                        if ($("#ddlTransactionType").val() == "1") {
                                            RegisterDeposits();
                                        }
                                        else if ($("#ddlTransactionType").val() == "2") {
                                            RegisterWithdrawls();
                                        }
                                    }

                                }
                            }
                            else if ($("#ddlTransactionMode").val() == "2" || $("#ddlTransactionMode").val() == "3" || $("#ddlTransactionMode").val() == "4") {
                                // Cheque
                                if ($('input[name=radiobutton]:checked').val() == "1") {
                                    if ($("#ddlBank").val() == "0") {
                                        jAlert('Please select bank name.', 'Error Message', function (r) {
                                            $('#ddlBank').focus();
                                        });
                                        return;
                                    }
                                    else if ($("#ddlBranch").val() == "0") {
                                        jAlert('Please select branch.', 'Error Message', function (r) {
                                            $('#ddlBranch').focus();
                                        });
                                        return;
                                    }
                                    else if ($("#ddlAccountNumber").val() == "0") {
                                        jAlert('Please select account number.', 'Error Message', function (r) {
                                            $('#ddlAccountNumber').focus();
                                        });
                                        return;
                                    }

                                    else if ($("#txtAmount").val() == "" || $("#txtAmount").val() == "0" || (parseInt($("#txtAmount").val()) < 0)) {
                                        jAlert('Invalid/Bad amount entered.', 'Error Message', function (r) {
                                            $('#txtAmount').focus();
                                        });
                                        return;
                                    }

                                    else {
                                        debugger;
                                        if ($("#ddlTransactionType").val() == "1") {
                                            RegisterDeposits();
                                        }
                                        else if ($("#ddlTransactionType").val() == "2") {
                                            RegisterWithdrawls();
                                        }
                                    }
                                }
                                if ($('input[name=radiobutton]:checked').val() == "2") {
                                    if ($("#ddlBank1").val() == "") {
                                        jAlert('Please select Cash name.', 'Error Message', function (r) {
                                            $('#ddlBank1').focus();
                                        });
                                        return;
                                    }
                                    else if ($("#txtAmount").val() == "" || $("#txtAmount").val() == "0" || (parseInt($("#txtAmount").val()) < 0)) {
                                        jAlert('Invalid/Bad amount entered.', 'Error Message', function (r) {
                                            $('#txtAmount').focus();
                                        });
                                        return;
                                    }
                                    else if ($("#txtAmount").val() == "" || $("#txtAmount").val() == "0" || (parseInt($("#txtAmount").val()) < 0)) {
                                        jAlert('Invalid/Bad amount entered.', 'Error Message', function (r) {
                                            $('#txtAmount').focus();
                                        });
                                        return;
                                    }
                                    else if ($("#txtChequeNo").val() == "") {
                                        jAlert('Please enter cheque number.', 'Error Message', function (r) {
                                            $('#txtChequeNo').focus();
                                        });
                                        return;
                                    }
                                    else if ($("#txtChequeDate").val() == "" || $("#txtChequeDate").val().toLowerCase() == "mm/dd/yyyy") {
                                        jAlert('Invalid/Missing Cheque/Draft Date.', 'Error Message', function (r) {
                                            $('#txtChequeDate').focus();
                                        });
                                        return;
                                    }
                                    else if ($("#txtBankName").val() == "") {
                                        jAlert('Please enter bank name.', 'Error Message', function (r) {
                                            $('#txtBankName').focus();
                                        });
                                        return;
                                    }
                                    else if ($("#txtBranchName").val() == "") {
                                        jAlert('Please enter branch name.', 'Error Message', function (r) {
                                            $('#txtBranchName').focus();
                                        });
                                        return;
                                    }
                                    else {
                                        if ($("#ddlTransactionType").val() == "1") {
                                            RegisterDeposits();
                                        }
                                        else if ($("#ddlTransactionType").val() == "2") {
                                            RegisterWithdrawls();
                                        }
                                    }
                                }
                            }
                        }
                        else {
                            // Do nothing ddlBank1
                        }
                    }
                }
            });

        });


//===========================================================
        function DisplayAccountInformation() {

            $.ajax({
                type: "POST",
                data: "{}",
                url: "CounterCollectionEntry.aspx/DisplayAccountInformation",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //    addTableRow('#tableUpdate', msg);

                    $("#tableUpdate").find("tbody").empty();

                    var data = JSON.parse(msg.d);
                    $.each(data, function (index, obj) {
                        debugger;

                        $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td style=' text-align:center;'>" + (index + 1) + "</td><td style=' text-align:center;'>" + obj.TransactionDate + "</td> <td style=' text-align:left;'>" + obj.TransactionType + " </td><td style=' text-align:left;'>" + obj.BankId + "</td><td style=' text-align:left;'>" + obj.AccountId + "</td><td style=' text-align:right;'>" + obj.Amount + "</td> <td style=' text-align:left;'>" + obj.TransactionMode + "</td><td style=' text-align:right;'><a href='javascript:void(0);' style='text-decoration: none;background-color:yellow;' onclick=EditAccount('" + obj.Id + "')>Edit<span  class='glyphicon glyphicon-edit'></a></td></tr>");

                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;

                }
            });
        }





        function EditAccount(Id) {
            debugger;
            jConfirm('Edit Counter Entry?', 'Confirm Action', function (r) {
                if (r) {
                    EditAccount2(Id);
                }
            });
        }

        function EditAccount2(Id) {
            debugger;
            $("#rbtUpdation").attr("checked", true);
            $("#table1").show();
            $("#tableUpdate").hide();
        // $("#ddlBank").attr("disabled", true);
           // $("#ddlBranch").attr("disabled", true);
            $("#btnSubmit").val('Update');
            $("#ddlBank").focus();
            EditAccount3(Id);
        }

        function EditAccount3(Id) {
            debugger;
            $.ajax({
                type: "POST",
                data: "{Id: '" + Id + "'}",
                url: "CounterCollectionEntry.aspx/EditAccount2",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    $("#txtdate").val(JSON.parse(msg.d)[0].TransactionDate);
                    $("#ddlTransactionType").val(JSON.parse(msg.d)[0].TransactionType);
                    $("#ddlBank").val(JSON.parse(msg.d)[0].BankId);
                    $("#txtAmount").val(JSON.parse(msg.d)[0].Amount);
                   // $("#ddlTransactionMode").val(JSON.parse(msg.d)[0].TransactionMode);
                    $("#txtDescription").val(JSON.parse(msg.d)[0].Description);



                    
                    $("#ddlTransactionMode").empty();
                    $("#ddlTransactionMode").append("<option value='NA'>" + (JSON.parse(msg.d)[0].TransactionMode) + "</option>").attr("selected", "selected");

                    $("#ddlAccountNumber").empty();
                    $("#ddlAccountNumber").append("<option value='NA'>" + (JSON.parse(msg.d)[0].AccountId) + "</option>").attr("selected", "selected");
                    GetAccountNumbers();

               

                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }



//==============================================

          // Update Button

            $("#btnUpdate").click(function () {
                debugger;
                $.ajax({
                    type: "POST",
                    data: jsonData,
                    url: "CounterCollectionEntry.aspx/UpdateAccount",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d == "-1") {
                            jAlert('Account already exists', 'Error Message', function (r) {
                                $('#ddlBank').focus();
                            });
                            return;
                        }
                        else {

                            jAlert('Account updated', 'Information Message', function (r) {
                                $('#btnUpdate').prop('disabled', 'disabled');
                                // Clear();
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        jAlert('Account not updated', 'Error Message', function (r) {
                            $('#ddlBank').focus();
                        });
                    }
                });
            });


//====================================================

        function RegisterDeposits() {
            debugger;
            var jsonData;
            if ($("#ddlTransactionType").val() == "1") {
                if ($("#ddlTransactionMode").val() == "1") {
                    jsonData = "{Status: '1', TransDate: '" + $("#txtdate").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "',TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankName: '" + $("#ddlBank").val() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', Chequeno: '" + $("#txtChequeNo").val() + "'}";
                }
                else if ($("#ddlTransactionMode").val() == "2") {
                    jsonData = "{Status: '1', TransDate: '" + $("#txtdate").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "',TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankName: '" + $("#ddlBank").val() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', Chequeno: '" + $("#txtChequeNo").val() + "'}";
                }
                if ($("#ddlTransactionMode").val() == "3") {
                    jsonData = "{Status: '1', TransDate: '" + $("#txtdate").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "',TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankName: '" + $("#ddlBank").val() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', Chequeno: '" + $("#txtChequeNo").val() + "'}";
                }
                
                $.ajax({
                    type: "POST",
                    data: jsonData,
                    url: "CounterCollectionEntry.aspx/RegisterDeposits",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#btnSubmit").attr("disabled", true);
                        if (msg.d != "10") {
                            jAlert('Your transaction is successfully completed.', 'Information Message', function (r) {
                                $('#ddlTransactionType').focus();
                            });
                            return;
                        }
                        else if (msg.d == "10") {
                            jAlert('Your transaction is successfully completed.', 'Information Message', function (r) {
                                $('#ddlTransactionType').focus();
                            });
                            return;
                        }
                        else {
                            jAlert('Error adding transaction.', 'Error Message', function (r) {
                                $('#ddlTransactionType').focus();
                                $("#btnSubmit").attr("disabled", false);
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        debugger;
                        jAlert('Error Occured.', 'Error Message', function (r) {
                            $('#ddlTransactionType').focus();
                            $("#ddlTransactionType").attr("disabled", false);
                        });
                        return;
                    }
                });
            }
        }

        function OnRadioClick(ratio) {
            debugger;
            if (ratio.value == "2") {
                // rowRegularnewname
                $(".rowRegular").hide();
                $("#newname").show();
                $("#idd").hide();
            }
            else {
                // $(".rowRegular").show();
                $("#idd").show();
                $("#newname").hide();
                $(".rowRegular").show();
            }
        }



        function RegisterWithdrawls() {
            debugger;
            var jsonData;
            if ($("#ddlTransactionType").val() == "2") {
                if ($("#ddlTransactionMode").val() == "1") {
                    jsonData = "{Status: '1', TransDate: '" + $("#txtdate").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "',TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankName: '" + $("#ddlBank").val() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "',val:'" + $('input[name=radiobutton]:checked').val() + "'}";
                }
                else if ($("#ddlTransactionMode").val() == "2") {
                    jsonData = "{Status: '2', TransDate: '" + $("#txtdate").val() + "',CashAccount: '" + $("#ddlBank1").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "', TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankName: '" + $("#ddlBank").val() + "', BranchId: '" + $("#ddlBranch").val() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', BankSlip: '" + $("#txtBankVoucher").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', ChequeNo: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtChequeNo").val() : "NA") + "', ChequeDate: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtChequeDate").val() : "NA") + "', ChequeBankName: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtBankName").val() : "NA") + "', ChequeBranchName: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtBranchName").val() : "NA") + "'}";
                }

                $.ajax({
                    type: "POST",
                    data: jsonData,
                    url: "CounterCollectionEntry.aspx/RegisterWithdrawls",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#btnSubmit").attr("disabled", true);
                        if (msg.d != "10") {
                            jAlert('Your transaction is successfully completed.', 'Information Message', function (r) {
                                $('#ddlTransactionType').focus();
                            });
                            return;
                        }
                        else if (msg.d == "10") {
                            jAlert('Your transaction is successfully completed.', 'Information Message', function (r) {
                                $('#ddlTransactionType').focus();
                            });
                            return;
                        }
                        else {
                            jAlert('Error adding transaction.', 'Error Message', function (r) {
                                $('#ddlTransactionType').focus();
                                $("#btnSubmit").attr("disabled", false);
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        debugger;
                        jAlert('Error Occured.', 'Error Message', function (r) {
                            $('#ddlTransactionType').focus();
                            $("#ddlTransactionType").attr("disabled", false);
                        });
                        return;
                    }
                });
            }
        }



        function ClearTransfers() {
            debugger;
            var jsonData;
            if ($("#ddlTransactionType").val() == "3") {
                if ($("#ddlTransactionMode").val() == "1") {
                    // jsonData = "{Status: '1', TransDate: '" + $("#txtdate").val() + "',CashAccount: '" + $("#ddlBank1").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "', TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $("#ddlBranch").val() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', BankSlip: '" + $("#txtBankVoucher").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', ChequeNo: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtChequeNo").val() : "NA") + "', ChequeDate: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtChequeDate").val() : "NA") + "', ChequeBankName: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtBankName").val() : "NA") + "', ChequeBranchName: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtBranchName").val() : "NA") + "'}";
                    jsonData = "{Status: '1', TransDate: '" + $("#txtdate").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "',TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankName: '" + $("#ddlBank").val() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "'}";


                }
                else if ($("#ddlTransactionMode").val() == "2") {
                    //jsonData = "{Status: '2', TransDate: '" + $("#txtdate").val() + "',CashAccount: '" + $("#ddlBank1").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "', TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $("#ddlBranch").val() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', BankSlip: '" + $("#txtBankVoucher").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', ChequeNo: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtChequeNo").val() : "NA") + "', ChequeDate: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtChequeDate").val() : "NA") + "', ChequeBankName: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtBankName").val() : "NA") + "', ChequeBranchName: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtBranchName").val() : "NA") + "'}";

                    jsonData = "{Status: '1', TransDate: '" + $("#txtdate").val() + "',CashAccount: '" + $("#ddlBank1").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "', TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "',BankName: '" + $("#ddlBank").val() + "', BranchId: '" + $("#ddlBranch").val() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', GivenBy: '" + $("#txtGivenBy").val() + "',HandOverTo: '" + $("#txtHandedOverTo").val() + "', IFISCode: '" + $("#txtIFIScode").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', ChequeNo: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtChequeNo").val() : "NA") + "', ChequeBankName: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtBankName").val() : "NA") + "', ChequeBranchName: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtBranchName").val() : "NA") + "'}";

                }


                $.ajax({
                    type: "POST",
                    data: jsonData,
                    url: "CounterCollectionEntry.aspx/InsertCashTransfers",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#btnSubmit").attr("disabled", true);
                        if (msg.d != "10") {
                            jAlert('Your transaction is successfully completed.', 'Information Message', function (r) {
                                $('#ddlTransactionType').focus();
                            });
                            return;
                        }
                        else if (msg.d == "10") {
                            jAlert('Your transaction is successfully completed.', 'Information Message', function (r) {
                                $('#ddlTransactionType').focus();
                            });
                            return;
                        }
                        else {
                            jAlert('Error adding transaction.', 'Error Message', function (r) {
                                $('#ddlTransactionType').focus();
                                $("#btnSubmit").attr("disabled", false);
                            });
                            return;
                        }
                    },
                    error: function (msg) {
                        debugger;
                        jAlert('Error Occured.', 'Error Message', function (r) {
                            $('#ddlTransactionType').focus();
                            $("#ddlTransactionType").attr("disabled", false);
                        });
                        return;
                    }
                });
            }
        }

        function GetBankList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "CounterCollectionEntry.aspx/GetBankList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlBank").find("option").empty();
                    $("#ddlBank").find("option").append("<option value='0'>--SELECT--</option>");
                    var banks = JSON.parse(msg.d);
                    $.each(banks, function (index, obj) {
                        $("#ddlBank").append("<option value='" + obj.BankName + "'>" + obj.BankName + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        };

    </script>


<input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="Account" class="pageHead" />
    <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >> Counter Collection Entry </span>

            <table style="width: 70%;" class="data-table" id="table2" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio"
                    name="Chknewupdate" />
               <span style=" font-family:Book Antiqua; text-transform:capitalize;">Addition</span>  &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" /><span style=" font-family:Book Antiqua;text-transform:capitalize;">Updation</span>
            </td>
        </tr>
    </table>
  <table class="data-table">
            <tr style="display:none;">
                <td align="center" class="pageheader" colspan="6" valign="middle">
                    <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                        onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Bank Account</span>&nbsp&nbsp<input type="radio"
                            value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);"  style= "display:none;"/>&nbsp;&nbsp; <span style=" font-family:Book Antiqua; text-transform:capitalize; display:none;">Cash Account</span>
                </td>
            </tr>
        </table>
    <table style="width: 70%;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Date
            </td>
            <td >
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtdate" />
            </td>

            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Deposited in
            </td>
            <td>
                <select class="form-control input-sm" id="ddlTransactionType" style="width: 150px; text-transform:capitalize; font-family:Book Antiqua;">
                    <option value="0">--SELECT--</option>
                    <option value="1">Bank</option>
                    <option value="2">Petty Cash</option>
                    <option value="3">Management</option>
                </select>
            </td>

        </tr>
        
        <tr class="rowRegular">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Bank Name
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                <select class="form-control input-sm" id="ddlBank" style="width: 150px;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Account Number
            </td>
            <td>
                <select class="form-control input-sm" id="ddlAccountNumber" style="width: 150px; text-transform:capitalize; font-family:Book Antiqua;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
        </tr>
        
        <tr>
            <td id="lblamount" class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Amount (Rs.)
            </td>
            <td id="txtamount" class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtAmount"  placeholder="0.00"/>
            </td>
        
        <td id="lbltransmode" class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Type
            </td>

            <td id="seltransmode">
                <select class="form-control input-sm" id="ddlTransactionMode" style="width: 150px; text-transform:capitalize; font-family:Book Antiqua;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>

            <td id="lbldescription" class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Description
            </td>

            <td id="txtdescription">
                <textarea class="form-control input-sm" style="width: 250px;" rows="4" id="txtDescription"></textarea>
            </td>

        </tr>

        <tr class="rowChequeInfo" id="newcheque">
            <td class="style1" id="tdcheque" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
                Cheque No.
            </td>
            <td class="style1" id="tdd" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize;">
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
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success" value="Submit" id="btnSubmit" />
                  <input type="button" style=" font-family:Book Antiqua;" class="btn btn-success" id="btnUpdate" value="Update" />
                <input type="button" class="btn btn-info" value="Clear" onclick="javascript:window.location.reload();" />
                <input type="button" class="btn btn-warning" value="Exit" onclick="window.location='../Home/HomPg.aspx'"/>
            </td>
        </tr>
    </table>
    <table style="width: 80%;" class="data-table" id="tableUpdate" align="center"
        border="0">
        <thead>
      <tr style="width: 70%; color:Blue;">
                <td style="width: 1%; text-transform:capitalize; text-align:center;">
                    Sr No.
                </td>
                <td style="width: 2%;text-transform:capitalize; text-align:center; ">
                    Date
                </td>
                <td style="width: 2%;text-transform:capitalize; text-align:center;">
                   Deposited
                </td>
                <td style="width: 13%;text-transform:capitalize; text-align:center;">
                    Bank
                </td>
                <td style="width: 2%;text-transform:capitalize; text-align:center;">
                   Account No.
                </td>
                <td style="width: 2%;text-transform:capitalize; text-align:center;">
                   Amount	
                </td>

                <td style="width: 2%;text-transform:capitalize; text-align:right;">
                  Type
                </td>
                <td style="width: 2%;text-transform:capitalize; text-align:right;">
                    Update
                </td>
               
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>



</asp:Content>

