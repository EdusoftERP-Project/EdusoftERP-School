<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
    AutoEventWireup="true" CodeFile="TransactionEntry.aspx.cs" Inherits="Accounts_TransactionEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
           // FnGetSection();
            fngetbatchcode("1");

           // $('#txtAmount')[0].value = '<%=Session["ppAmount"]%>';

            $('#txtamount_').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))

            });


            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });

            $('#txtAmount').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))

            });
            $("#CodeTable").hide();
            $("#plusminus").hide()

            // document.getElementById('#rbtAddition').checked = true;
            //$("#rbtAddition").attr("selected", true);
            // $("#rbtUpdation").attr("selected", false);
            // document.getElementById("rbtAddition").checked
            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
            $("#txtChequeDate")[0].value = fngetDate();
            $("#txtChequeDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            //            $("#txtdate").click(function () {
            //                return validateDate($("#txtdate")[0].value, "#txtdate");
            //            });
            //            $("#txtdate").blur(function () {
            //                if ($("#txtdate")[0].value != "")
            //                    return validateDate($("#txtdate")[0].value, "#txtdate");
            //                else
            //                    $("#txtdate").focus();
            //            });




            $(".rowRegular").show();
            $("#newname").hide();
            $("#txtChequeDate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtChequeDate").blur(function () {
                if ($("#txtChequeDate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtChequeDate").focus();
            });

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


            $(".rowChequeInfo").hide();
            $(".rowCashTransfer").hide();

            debugger;

            GetBankList();
            GetBankList1();

            $('#ddlbatch').on('change', function () {
                //$('#tblshow').show();
                fnGetExistingDetails();
                  fnGetExistingDetailsForTotal();


            });




            $("#ddlTransactionType").on("change", function () {
                if ($("#ddlTransactionType").val() == "3") {
                    debugger;
                    if ($('input[name=radiobutton]:checked').val() == "1") {

                        $(".rowRegular").show();
                        $(".rowChequeInfo").show();
                        $(".rowCashTransfer").show();
                        $("#tdcheque").show();
                        $("#tdd").hide();
                        $("#tdref").hide();
                        $("#ddslip").hide();
                        $("#txtChequeNo").show();
                        $("#txtChequeNo").attr('maxlength', '6');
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
                        $("#IncomeType").hide();
                        $("#ddlincometype").hide();

                    } else {
                        $(".rowCashTransfer").show();
                        $(".rowRegular").hide();
                    }

                }

                else if ($("#ddlTransactionType").val() == "2") {
                    debugger;
                    if ($('input[name=radiobutton]:checked').val() == "1") {

                        $(".rowCashTransfer").hide();
                        $(".rowRegular").show();

                        $(".rowChequeInfo").show();
                        $("#tdcheque").show();
                        $("#tdd").hide();
                        $("#tdref").hide();
                        $("#ddslip").hide();
                        $("#txtChequeNo").show();
                        $("#txtChequeNo").attr('maxlength', '6');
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
                        $("#IncomeType").hide();
                        $("#ddlincometype").hide();

                    } else {
                        $(".rowCashTransfer").hide();
                        $(".rowRegular").hide();
                    }

                }
                else if ($("#ddlTransactionType").val() == "1") {
                    debugger;
                    if ($('input[name=radiobutton]:checked').val() == "1") {
                        $(".rowCashTransfer").hide();
                        $(".rowRegular").show();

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
                        $("#IncomeType").show();
                        $("#ddlincometype").show();

                    } else {
                        $(".rowCashTransfer").hide();
                        $(".rowRegular").hide();
                    }
                }


            });

            
             function fnGetExistingDetailsForTotal() {
                debugger;
                $.ajax({
                    type: "POST",
                    url: "TransactionEntry.aspx/GetExistingCourseDetailsForTotal",
                    data: "{TransDate: '" + $("#txtdate").val() + "',TransactionMode: '" + $('#ddlTransactionMode option:selected').val() + "',Section:'" + $('#ddlbatch option:selected').val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d.length > 0) {

                           $('#txtAmount')[0].value = msg.d;
                         
                          
                        }
                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });

            }


            function fnGetExistingDetails() {
                debugger; $('#txtAmount')[0].value = "0.00";
                $.ajax({
                    type: "POST",
                    url: "TransactionEntry.aspx/GetExistingCourseDetails",
                    data: "{TransDate: '" + $("#txtdate").val() + "',TransactionMode: '" + $('#ddlTransactionMode option:selected').val() + "',Section:'" + $('#ddlbatch option:selected').val() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        if (msg.d.length > 0) {
                            if ($("#ddlTransactionMode").val() != "1") {
                            addTableRow('#CodeTable', msg);
                        }



                            debugger;
                          //  $('#txtAmount')[0].value = '<%=Session["ppAmount"]%>';

                            $('#txtAmount')[0].value = msg.d[msg.d.length - 1].TotalFee.toFixed(2);

                        } else {
                            jAlert('Record not found', 'Information Message', function (r) {
                            });
                        }
                    },
                    error: function () {
                        jAlert('Loading Error', 'Error Message', function (r) { deleteRow('CodeTable', 0); });
                    }
                });

            }






            $("#ddlTransactionMode").on("change", function () {
                debugger;
                if ($("#ddlTransactionType").val() == "1") {
                    if ($("#ddlTransactionMode").val() == "1") {

                        $("#plusminus").hide()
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
                        $(".description").show();
                    }
                    else if ($("#ddlTransactionMode").val() == "2") {
                        debugger;
                        $("#plusminus").show();
                        $(".rowChequeInfo").show();
                        $(".rowCashTransfer").hide();
                        $("#tdcheque").hide();
                        $("#tdd").hide();
                        $("#tdref").hide();
                        $("#ddslip").hide();
                        $("#txtChequeNo").hide();
                        $("#txtChequeNo").attr('maxlength', '6');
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
                        $(".description").hide();

                    }
                    else if ($("#ddlTransactionMode").val() == "3") {
                        debugger;
                        $("#plusminus").hide()
                        $(".rowChequeInfo").show();
                        $(".rowCashTransfer").hide();
                        $("#tdcheque").hide();
                        $("#tdd").hide();
                        $("#tdref").show();
                        $("#ddslip").hide();
                        $("#txtChequeNo").show();
                        $("#txtChequeNo").attr('maxlength', '16');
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
                        $(".description").show();
                    }
                    else if ($("#ddlTransactionMode").val() == "4") {
                        debugger;

                        $("#plusminus").show()
                        $(".rowChequeInfo").show();
                        $(".rowCashTransfer").hide();
                        $("#tdcheque").hide();
                        $("#tdd").hide();
                        $("#tdref").hide();
                        $("#ddslip").hide();
                        $("#txtChequeNo").hide();
                        $("#txtChequeNo").attr('maxlength', '6');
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
                        $(".description").hide();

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
                    }
                    else if ($("#ddlTransactionMode").val() == "2") {
                        debugger;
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
                if ($('#ddlTransactionType  option:selected').text() == "Deposit") {
                    $("#ddlTransactionMode").empty();
                    $("#ddlTransactionMode").append("<option  value='1' >Cash</option>");
                    $("#ddlTransactionMode").append("<option   value='2' >Cheque/DD</option>");
                    //$("#ddlTransactionMode").append("<option  value='4'>DD</option>");
                    $("#ddlTransactionMode").append("<option  value='3'>Online</option>");
                }
                if ($('#ddlTransactionType  option:selected').text() == "Withdraw") {
                    $("#ddlTransactionMode").empty();
                    $("#ddlTransactionMode").append("<option  value='1' >Cheque</option>");
                    $("#ddlTransactionMode").append("<option   value='2'>Withdraw Slip</option>");

                }
                if ($('#ddlTransactionType  option:selected').text() == "Transfer") {
                    $("#ddlTransactionMode").empty();
                    $("#ddlTransactionMode").append("<option  value='1' >Cheque</option>");
                    $("#ddlTransactionMode").append("<option   value='2'>Withdraw Slip</option>");

                }


            });







            $("#ddlBank").on("change", function () {
                if ($("#ddlBank").val() != "0") {
                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $("#ddlBank").val() + "'}",
                        url: "TransactionEntry.aspx/GetBranchList",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {

                            $("#ddlBranch").find("option").empty();
                            $("#ddlBranch").find("option").append("<option value='0'>--SELECT--</option>");
                            var branch = JSON.parse(msg.d);
                            $.each(branch, function (index, obj) {
                                $("#ddlBranch").append("<option value='" + obj.Id + "'>" + obj.Branch + "</option>");
                            });
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
            });



            $("#ddlBranch").on("change", function () {
                if ($("#ddlBranch").val() != "0") {
                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $("#ddlBranch").val() + "'}",
                        url: "TransactionEntry.aspx/GetAccountNumbers",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            $("#ddlAccountNumber").find("option").empty();
                            $("#ddlAccountNumber").find("option").append("<option value='0'>--SELECT--</option>");
                            var branch = JSON.parse(msg.d);
                            $.each(branch, function (index, obj) {
                                $("#ddlAccountNumber").append("<option value='" + obj.Id + "'>" + obj.AccountNo + "</option>");
                            });
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
            });
     

            $("#ddlAccountNumber").on("change", function () {
              if ($("#ddlAccountNumber").val() != "0") {
                 debugger;
                 $.ajax({
                     type: "POST",
                     data: "{AccountNumber: '" + $("#ddlAccountNumber").val() + "'}",
                     url: "TransactionEntry.aspx/Getsection",
                     contentType: "application/json;charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         debugger;
                      //   $("#ddlsection").empty();
                       //  $("#ddlsection").append("<option value='0'>--SELECT--</option>");
                         $.each(JSON.parse(msg.d), function (index, obj) {
                             debugger;
                             $("#ddlsection").append("<option value='" + obj.id + "'>" + obj.AccountHolderName + "</option>");
                         });
                     },
                        error: function (msg) {
                            console.log(msg);
                        }
                 });
          }
            });



            $("#btnSubmit").click(function () {
                debugger;
                if ($("#ddlTransactionMode").val() == "2" || $("#ddlTransactionMode").val() == "4") {
                    fninsertcourse();
                }
                //                if ($("#ddlTransactionMode").val() == "2" || $("#ddlTransactionMode").val() == "4") {
                //                  $("#plusminus").show()
                //                }

                if ($("#ddlsection")[0].value == "0") {
                    jAlert("Please Select Section", "Information Message", function () {
                        $("#ddlsection").focus();
                    });
                    return false;
                }



                if ($("#ddlTransactionType").val() == "1" && $("#ddlTransactionMode").val() == "2") {

                    //                    if ($("#txtChequeNo").val().length < 6) {
                    //                        jAlert('Please enter Valid Cheque number.', 'Error Message', function (r) {
                    //                            $('#txtChequeNo').focus();
                    //                        });
                    //                        return;
                    //                    }
                }
                if ($("#ddlTransactionType").val() == "1" && $("#ddlTransactionMode").val() == "3") {

                    if ($("#txtChequeNo").val().length < 16) {
                        jAlert('Please enter Valid Reference number.', 'Error Message', function (r) {
                            $('#txtChequeNo').focus();
                        });
                        return;
                    }
                }
                if ($("#ddlTransactionType").val() == "1" && $("#ddlTransactionMode").val() == "4") {

                    if ($("#txtChequeNo").val().length > 6) {
                        jAlert('Please enter Valid Pay Order number.', 'Error Message', function (r) {
                            $('#txtChequeNo').focus();
                        });
                        return;
                    }
                }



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
                        //                        else if ($("#txtVoucherNo").val() == "") {
                        //                            jAlert('Please enter voucher no.', 'Error Message', function (r) {
                        //                                $('#txtVoucherNo').focus();
                        //                            });
                        //                            return;
                        //                        }
                        else if ($("#ddlTransactionMode").val() == "0") {
                            jAlert('Please select transaction mode.', 'Error Message', function (r) {
                                $('#ddlTransactionMode').focus();
                            });
                            return;
                        }
                        else if ($("#ddlTransactionMode").val() == "2") {
                            //                            if ($("#txtChequeNo").val() == "") {
                            //                                jAlert('Please enter cheque number.', 'Error Message', function (r) {
                            //                                    $('#txtChequeNo').focus();
                            //                                });
                            //                                return;
                            //                            }
                            //                            else if ($("#txtChequeDate").val() == "" || $("#txtChequeDate").val().toLowerCase() == "mm/dd/yyyy") {
                            //                                jAlert('Invalid/Missing Cheque/Draft Date.', 'Error Message', function (r) {
                            //                                    $('#txtChequeDate').focus();
                            //                                });
                            //                                return;
                            //                            }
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
                                            if ($("#ddlTransactionMode").val() == "1" || $("#ddlTransactionMode").val() == "3") {
                                                RegisterDeposits();

                                            }

                                        }
                                        else if ($("#ddlTransactionType").val() == "2") {
                                            RegisterWithdrawls();
                                        }
                                    }
                                }
                                else if ($('input[name=radiobutton]:checked').val() == "1") {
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
                                    //                                    else if ($("#txtBankVoucher").val() == "") {
                                    //                                        jAlert('Please enter bank voucher no.', 'Error Message', function (r) {
                                    //                                            $('#txtBankVoucher').focus();
                                    //                                        });
                                    //                                        return;
                                    //                                    }
                                    else if ($("#txtAmount").val() == "" || $("#txtAmount").val() == "0" || (parseInt($("#txtAmount").val()) < 0)) {
                                        jAlert('Invalid/Bad amount entered.', 'Error Message', function (r) {
                                            $('#txtAmount').focus();
                                        });
                                        return;
                                    }
                                    else {
                                        if ($("#ddlTransactionType").val() == "1") {


                                            if ($("#ddlTransactionMode").val() == "1" || $("#ddlTransactionMode").val() == "3") {
                                                RegisterDeposits();

                                            }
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
                                    //                                    else if ($("#txtBankVoucher").val() == "") {
                                    //                                        jAlert('Please enter bank voucher no.', 'Error Message', function (r) {
                                    //                                            $('#txtBankVoucher').focus();
                                    //                                        });
                                    //                                        return;
                                    //                                    }
                                    else if ($("#txtAmount").val() == "" || $("#txtAmount").val() == "0" || (parseInt($("#txtAmount").val()) < 0)) {
                                        jAlert('Invalid/Bad amount entered.', 'Error Message', function (r) {
                                            $('#txtAmount').focus();
                                        });
                                        return;
                                    }
                                    //                                    else if ($("#txtChequeNo").val() == "") {
                                    //                                        jAlert('Please enter cheque number.', 'Error Message', function (r) {
                                    //                                            $('#txtChequeNo').focus();
                                    //                                        });
                                    //                                        return;
                                    //                                    }
                                    //                                    else if ($("#txtChequeDate").val() == "" || $("#txtChequeDate").val().toLowerCase() == "mm/dd/yyyy") {
                                    //                                        jAlert('Invalid/Missing Cheque/Draft Date.', 'Error Message', function (r) {
                                    //                                            $('#txtChequeDate').focus();
                                    //                                        });
                                    //                                        return;
                                    //                                    }
                                    //                                    else if ($("#txtBankName").val() == "") {
                                    //                                        jAlert('Please enter bank name.', 'Error Message', function (r) {
                                    //                                            $('#txtBankName').focus();
                                    //                                        });
                                    //                                        return;
                                    //                                    }
                                    //                                    else if ($("#txtBranchName").val() == "") {
                                    //                                        jAlert('Please enter branch name.', 'Error Message', function (r) {
                                    //                                            $('#txtBranchName').focus();
                                    //                                        });
                                    //                                        return;
                                    //                                    }
                                    //                                    else if ($("#txtBankVoucher").val() == "") {
                                    //                                        jAlert('Please enter bank voucher no.', 'Error Message', function (r) {
                                    //                                            $('#txtBankVoucher').focus();
                                    //                                        });
                                    //                                        return;
                                    //                                    }
                                    else {
                                        debugger;
                                        if ($("#ddlTransactionType").val() == "1") {


                                            if ($("#ddlTransactionMode").val() == "1" || $("#ddlTransactionMode").val() == "3") {
                                                RegisterDeposits();
                                            }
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

                                            if ($("#ddlTransactionMode").val() == "1" || $("#ddlTransactionMode").val() == "3") {
                                                RegisterDeposits();

                                            }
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


        
//        //add /del col in table
//        function addTableRow(jQtable, msg) {
//            debugger;
//            $('#CodeTable').show();

//            var table = document.getElementById(jQtable.replace('#', ''));
//            jQtable = $(jQtable);

//            var count = table.rows.length;

//            jQtable.each(function () {
//                debugger;
//                var $table = $(this);
//                // Number of td's in the last table row         
//                var n = $('tr:last td', this).length + 2;
//                var tds;
//                if (((count) % 2) === 0)
//                    tds = "<tr class='odd'>";
//                else
//                    tds = "<tr class='even'>";
//                for (var i = 0; i < 6; i++) {
//                    switch (i) {
//                        case 0:
//                            tds += "<td style='width:5%;'align='center'>";
//                            tds += createcheckBox(count, "_" + count);
//                            tds += "</td>";
//                            break;
//                        case 1:
//                            tds += "<td style='width:5%;'align='center'>";
//                            tds += count;
//                            tds += "</td>";
//                            break;
//                        case 2:
//                            tds += "<td  style='width:5%;'align='center'>";
//                            //  tds += "<input type='text'  name='code'    class='form-control input-sm' maxlength='6'  id='txt_" + count +"'  style='width:65%;' /> ";
//                            tds += "<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='code' id='txt_" + count + "'    value='" + msg.d[i].DD + "' style='width:65%;' />";
//                            tds += "</td>";
//                            break;
//                        case 3:
//                            tds += "<td  style='width:5%;'align='center'>";
//                            tds += "<input type='text'  name='category'class='form-control input-sm'   id='txtdis_" + count + "'  style='width:100%;'   /> ";
//                            tds += "</td>";
//                            break;
//                        case 4:
//                            tds += "<td style='width:5%;'align='center'>";
//                            // tds += "<input class='form-control input-sm' name='title' type='text' id='txtamount_" + count + "' style='width:65%;' /> ";
//                           // tds += "<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='title' id='txtamount_" + count + "'   value='" + msg.d[i].Amount + "' style='width:65%;' />";
//                            tds += "<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='code' id='txt_" + count + "'    value='" + msg.d[i].DD + "' style='width:65%;' />";
//                         
//                            tds += "</td>";
//                            break;

//                    }
//                }

//                tds += '</tr>';

//                if ($('tbody', this).length > 0) {
//                    $('tbody', this).append(tds);
//                }
//                else {
//                    $(this).append(tds);
//                }

//            });
//        }





            function addTableRow(jQtable, msg) {
                debugger;
                $('#CodeTable').show();
                //            deleteRow('CodeTable', 0);
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                for (var z = 0; z < msg.d.length; z++) {
                    var count = table.rows.length;

                    jQtable.each(function () {
                        debugger;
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
                                    tds += "<td style='width:5%; display:none;'align='center'>";
                                    tds += createcheckBox(count, "_" + count);
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += count;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td  style='width:5%;'align='center'>";
                                    //  tds += "<input type='text'  name='code'    class='form-control input-sm' maxlength='6'  id='txt_" + count +"'  style='width:65%;' /> ";
                                    tds += "<input type='text'  onFocus='DoFocus(this);' onBlur='DoBlur(this);' maxlength='6' name='code' id='txt_" + count + "'    value='" + msg.d[z].DD + "' style='width:65%;' />";
                                    tds += "</td>";
                                    break;
                                case 3:
                                    tds += "<td  style='width:5%;'align='center'>";
                                    tds += "<input type='text'  name='category'class='form-control input-sm'   id='txtdis_" + count + "'  style='width:100%;'   /> ";
                                    tds += "</td>";
                                    break;
                                case 4:
                                    tds += "<td style='width:5%;'align='center'>";
                                    // tds += "<input class='form-control input-sm' name='title' type='text' id='txtamount_" + count + "' style='width:65%;' /> ";
                                    // tds += "<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);' name='title' id='txtamount_" + count + "'   value='" + msg.d[i].Amount + "' style='width:65%;' />";
                                    tds += "<input type='text' onFocus='DoFocus(this);' onBlur='DoBlur(this);'  name='title' id='txtamount_" + count + "'    value='" + msg.d[z].Amount.toFixed(2) + "' style='width:65%;text-align: right;' />";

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
                $('#CodeTable input:text').each(function (index) {
                    var textbox = $(this)[0];
                    keypress(textbox);
                });
            }
        

        




            function RegisterDeposits() {
                debugger;
                var jsonData;
                if ($("#ddlTransactionType").val() == "1") {
                    if ($("#ddlTransactionMode").val() == "1") {
                        jsonData = "{Status: '1', TransDate: '" + $("#txtdate").val() + "',CashAccount: '" + $("#ddlBank1").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "',TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $('#ddlBranch option:selected').text() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', BankSlip: '" + $("#txtBankVoucher").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', ChequeNo: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtChequeNo").val() : "NA") + "', ChequeDate: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtChequeDate").val() : "NA") + "', ChequeBankName: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtBankName").val() : "NA") + "', ChequeBranchName: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtBranchName").val() : "NA") + "',Section: '" + $('#ddlsection option:selected').val() + "',IncomeType: '" + $('#ddlincometype option:selected').val() + "',BatchName: '" + $('#ddlbatch option:selected').text() + "'}";
                    }
                    else if ($("#ddlTransactionMode").val() == "2") {
                        jsonData = "{Status: '2', TransDate: '" + $("#txtdate").val() + "',CashAccount: '" + $("#ddlBank1").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "', TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $('#ddlBranch option:selected').text() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', BankSlip: '" + $("#txtBankVoucher").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', ChequeNo: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtChequeNo").val() : "NA") + "', ChequeDate: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtChequeDate").val() : "NA") + "', ChequeBankName: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtBankName").val() : "NA") + "', ChequeBranchName: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtBranchName").val() : "NA") + "',Section: '" + $('#ddlsection option:selected').val() + "',IncomeType: '" + $('#ddlincometype option:selected').val() + "',BatchName: '" + $('#ddlbatch option:selected').text() + "'}";
                    }
                    else if ($("#ddlTransactionMode").val() == "3") {
                        jsonData = "{Status: '3', TransDate: '" + $("#txtdate").val() + "',CashAccount: '" + $("#ddlBank1").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "',TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $('#ddlBranch option:selected').text() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', BankSlip: '" + $("#txtBankVoucher").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', ChequeNo: '" + ($("#ddlTransactionMode").val() == "3" ? $("#txtChequeNo").val() : "NA") + "', ChequeDate: '" + ($("#ddlTransactionMode").val() == "3" ? $("#txtChequeDate").val() : "NA") + "', ChequeBankName: '" + ($("#ddlTransactionMode").val() == "3" ? $("#txtBankName").val() : "NA") + "', ChequeBranchName: '" + ($("#ddlTransactionMode").val() == "3" ? $("#txtBranchName").val() : "NA") + "',Section: '" + $('#ddlsection option:selected').val + "',IncomeType: '" + $('#ddlincometype option:selected').val() + "',BatchName: '" + $('#ddlbatch option:selected').text() + "'}";
                    }
                    else if ($("#ddlTransactionMode").val() == "4") {
                        jsonData = "{Status: '4', TransDate: '" + $("#txtdate").val() + "',CashAccount: '" + $("#ddlBank1").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "', TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $('#ddlBranch option:selected').text() /*$("#ddlBranch").val()*/ + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', BankSlip: '" + $("#txtBankVoucher").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', ChequeNo: '" + ($("#ddlTransactionMode").val() == "4" ? $("#txtChequeNo").val() : "NA") + "', ChequeDate: '" + ($("#ddlTransactionMode").val() == "4" ? $("#txtChequeDate").val() : "NA") + "', ChequeBankName: '" + ($("#ddlTransactionMode").val() == "4" ? $("#txtBankName").val() : "NA") + "', ChequeBranchName: '" + ($("#ddlTransactionMode").val() == "4" ? $("#txtBranchName").val() : "NA") + "',Section: '" + $('#ddlsection option:selected').val() + "'IncomeType: '" + $('#ddlincometype option:selected').val() + "',BatchName: '" + $('#ddlbatch option:selected').text() + "'}";
                    }

                    $.ajax({
                        type: "POST",
                        data: jsonData,
                        url: "TransactionEntry.aspx/RegisterDeposits",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                            $("#btnSubmit").attr("disabled", true);
                            if (msg.d != "10") {
                                jAlert('Bank Transaction added successfully.', 'Information Message', function (r) {
                                    $('#ddlTransactionType').focus();
                                });
                                return;
                            }
                            else if (msg.d == "10") {
                                jAlert('Cash Transaction added successfully.', 'Information Message', function (r) {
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
            if (ratio.value == "2") 
            {
                // rowRegularnewname
                $(".rowRegular").hide();
                $("#newname").show();
                $("#idd").hide();
            }
            else 
            {
                // $(".rowRegular").show();
                $("#idd").show();
                $("#newname").hide();
                $(".rowRegular").show();
            }
        }



        function RegisterWithdrawls() {

            if ($("#ddlTransactionType").val() == "2" && $("#ddlTransactionMode").val() == "1") {

//                if ($("#txtChequeNo").val().length < 6) {
//                    jAlert('Please enter Valid Cheque number.', 'Error Message', function (r) {
//                        $('#txtChequeNo').focus();
//                    });
//                    return;
//                }
            }
            if ($("#ddlTransactionType").val() == "2" && $("#ddlTransactionMode").val() == "2") {

                if ($("#txtChequeNo").val().length < 16) {
                    jAlert('Please enter Valid Withdraw Slip number.', 'Error Message', function (r) {
                        $('#txtChequeNo').focus();
                    });
                    return;
                }
            }

            if ($("#ddlsection")[0].value == "") {
                jAlert("Please Select Section", "Eror Message", function () {
                    $("#txtcontactnuber").focus();
                });
                return false;
            }






            debugger;
            var jsonData;
            if ($("#ddlTransactionType").val() == "2") {
                if ($("#ddlTransactionMode").val() == "1") {
                    jsonData = "{Status: '1', TransDate: '" + $("#txtdate").val() + "',CashAccount: '" + $("#ddlBank1").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "', TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $('#ddlBranch option:selected').text() /*$("#ddlBranch").val()*/ + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', BankSlip: '" + $("#txtBankVoucher").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', ChequeNo: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtChequeNo").val() : "NA") + "', ChequeDate: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtChequeDate").val() : "NA") + "', ChequeBankName: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtBankName").val() : "NA") + "', ChequeBranchName: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtBranchName").val() : "NA") + "',Section: '" + $('#ddlsection option:selected').val() + "',IncomeType: '" + $('#ddlincometype option:selected').val() + "'}";
                }
                else if ($("#ddlTransactionMode").val() == "2") {
                    jsonData = "{Status: '2', TransDate: '" + $("#txtdate").val() + "',CashAccount: '" + $("#ddlBank1").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "', TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $('#ddlBranch option:selected').text() /*$("#ddlBranch").val()*/ + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', BankSlip: '" + $("#txtBankVoucher").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', ChequeNo: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtChequeNo").val() : "NA") + "', ChequeDate: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtChequeDate").val() : "NA") + "', ChequeBankName: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtBankName").val() : "NA") + "', ChequeBranchName: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtBranchName").val() : "NA") + "',Section: '" + $('#ddlsection option:selected').val() + "',IncomeType: '" + $('#ddlincometype option:selected').val() + "'}";
                }

                if ($("#ddlsection")[0].value == "") {
                    jAlert("Please Select Section", "Eror Message", function () {
                        $("#txtcontactnuber").focus();
                    });
                    return false;
                }


                $.ajax({
                    type: "POST",
                    data: jsonData,
                    url: "TransactionEntry.aspx/RegisterWithdrawls",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#btnSubmit").attr("disabled", true);

                        if (msg.d == "") {
                            jAlert(' Your Account Balance Is Insufficient..', 'Information Message', function (r) {
                                $('#ddlTransactionType').focus();
                            });
                            return;
                        }

                       else if (msg.d != "10") {
                            jAlert('Bank withdrawal added successfully.', 'Information Message', function (r) {
                                $('#ddlTransactionType').focus();
                            });
                            return;
                        }
                        else if (msg.d == "10") {
                            jAlert('Cash withdrawal added successfully.', 'Information Message', function (r) {
                                $('#ddlTransactionType').focus();
                            });
                            return;
                        }
                        else {
                            jAlert('Error adding transaction.', 'Error Message', function (r) {
                                $('#ddlTransactionType').focus();
                                $("#btnSubmit").attr("disabled", true);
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

            if ($("#ddlTransactionType").val() == "3" && $("#ddlTransactionMode").val() == "1") {

//                if ($("#txtChequeNo").val().length < 6) {
//                    jAlert('Please enter Valid Cheque number.', 'Error Message', function (r) {
//                        $('#txtChequeNo').focus();
//                    });
//                    return;
//                }
            }
            if ($("#ddlTransactionType").val() == "3" && $("#ddlTransactionMode").val() == "2") {

                if ($("#txtChequeNo").val().length < 16) {
                    jAlert('Please enter Valid Withdraw Slip number.', 'Error Message', function (r) {
                        $('#txtChequeNo').focus();
                    });
                    return;
                }
            }





            debugger;
            var jsonData;
            if ($("#ddlTransactionType").val() == "3") {
                if ($("#ddlTransactionMode").val() == "1") {
                   // jsonData = "{Status: '1', TransDate: '" + $("#txtdate").val() + "',CashAccount: '" + $("#ddlBank1").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "', TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $("#ddlBranch").val() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', BankSlip: '" + $("#txtBankVoucher").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', ChequeNo: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtChequeNo").val() : "NA") + "', ChequeDate: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtChequeDate").val() : "NA") + "', ChequeBankName: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtBankName").val() : "NA") + "', ChequeBranchName: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtBranchName").val() : "NA") + "'}";
                    jsonData = "{Status: '1', TransDate: '" + $("#txtdate").val() + "',CashAccount: '" + $("#ddlBank1").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "', TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "',BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $("#ddlBranch").val() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', GivenBy: '" + $("#txtGivenBy").val() + "',HandOverTo: '" + $("#txtHandedOverTo").val() + "', IFISCode: '" + $("#txtIFIScode").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', ChequeNo: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtChequeNo").val() : "NA") + "', SlipNo: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtBankVoucher").val() : "NA") + "', ChequeBankName: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtBankName").val() : "NA") + "', ChequeBranchName: '" + ($("#ddlTransactionMode").val() == "1" ? $("#txtBranchName").val() : "NA") + "',Section: '" + $('#ddlsection option:selected').text() + "',IncomeType: '" + $('#ddlincometype option:selected').text() + "'}";
                
                
                }
                else if ($("#ddlTransactionMode").val() == "2") {
                    //jsonData = "{Status: '2', TransDate: '" + $("#txtdate").val() + "',CashAccount: '" + $("#ddlBank1").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "', TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "', BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $("#ddlBranch").val() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', BankSlip: '" + $("#txtBankVoucher").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', ChequeNo: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtChequeNo").val() : "NA") + "', ChequeDate: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtChequeDate").val() : "NA") + "', ChequeBankName: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtBankName").val() : "NA") + "', ChequeBranchName: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtBranchName").val() : "NA") + "'}";

                    jsonData = "{Status: '1', TransDate: '" + $("#txtdate").val() + "',CashAccount: '" + $("#ddlBank1").val() + "',Account:'" + $('input[name=radiobutton]:checked').val() + "', TransType: '" + $("#ddlTransactionType").val() + "', TransMode: '" + $("#ddlTransactionMode").val() + "',BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $("#ddlBranch").val() + "', AccountNo: '" + $("#ddlAccountNumber").val() + "', GivenBy: '" + $("#txtGivenBy").val() + "',HandOverTo: '" + $("#txtHandedOverTo").val() + "', IFISCode: '" + $("#txtIFIScode").val() + "', Amount: '" + $("#txtAmount").val() + "', Description: '" + $("#txtDescription").val() + "', ChequeNo: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtChequeNo").val() : "NA") + "',SlipNo: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtBankVoucher").val() : "NA") + "', ChequeBankName: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtBankName").val() : "NA") + "', ChequeBranchName: '" + ($("#ddlTransactionMode").val() == "2" ? $("#txtBranchName").val() : "NA") + "',Section: '" + $('#ddlsection option:selected').text() + "',IncomeType: '" + $('#ddlincometype option:selected').text() + "'}";
                
                }


                $.ajax({
                    type: "POST",
                    data: jsonData,
                    url: "TransactionEntry.aspx/InsertCashTransfers",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        debugger;
                        $("#btnSubmit").attr("disabled", true);

                        if (msg.d == null) {
                            jAlert('Your Account Balance Is Insufficient..', 'Information Message', function (r) {
                                $('#ddlTransactionType').focus();
                            });
                            return;
                        }

                        else if (msg.d != "10") {
                            jAlert('Your transaction is successfully completed.', 'Information Message', function (r) {
                                $('#ddlTransactionType').focus();
                            });
                            return;
                        }
                        else if (msg.d == "10") {
                            jAlert('Cash withdrawal added successfully.', 'Information Message', function (r) {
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

        function GetBankList1() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "TransactionEntry.aspx/GetBankList1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlBank1").empty();
                    $("#ddlBank1").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlBank1").append("<option value='" + obj.ID + "'>" + obj.Cash_Account + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }









        function GetBankList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "TransactionEntry.aspx/GetBankList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlBank").find("option").empty();
                    $("#ddlBank").find("option").append("<option value='0'>--SELECT--</option>");
                    var banks = JSON.parse(msg.d);
                    $.each(banks, function (index, obj) {
                        $("#ddlBank").append("<option value='" + obj.Id + "'>" + obj.BankName + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        };



             












        function deleteRow(tableID, isCheck) {
            try {
                debugger;
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];
                    if (isCheck == 1) {
                        var chkbox = row.cells[0].childNodes[0];
                        if (null != chkbox && true == chkbox.checked) {
                            table.deleteRow(i);
                            rowCount--;
                            i--;
                        }
                    } else {
                        table.deleteRow(i);
                        rowCount--;
                        i--;
                    }
                }

                //replace text
                CheckCellValue(tableID);

            } catch (e) {
                alert(e);
            }
        }







        function CheckCellValue(tableID) {
            var table = document.getElementById(tableID);
            var rowCount = table.rows.length;
            var rowNumber = 0;
            for (var i = 0; i < rowCount; i++) {
                var row = table.rows[i];
                var srno = row.childNodes[1];
                if (null != srno) {
                    if (RTrim(LTrim(srno.innerText)) != RTrim(LTrim("Sr No")) && RTrim(LTrim(srno.innerText)) != "") {
                        srno.innerText = parseInt(rowNumber) + 1;
                        rowNumber++;
                    }
                }
            }
        } 




           function fninsertcourse() {
            debugger;
            var table = document.getElementById('CodeTable');
            var count = table.rows.length
            if (count == 1) {
                alert('Please add course details.');
                $('#txtbatchcode').focus();
                return;
            }
            var result;
            var rows = $('#CodeTable tr:gt(0)');
            if ($('input[name=radiobutton]:checked').val() == "2") {
                FunctionDelete();
            }
            rows.each(function (index) {
                var code = "", title = "", firstunitmin = "", firstunitmax = "", firstsemestermin = "", firstsemestermax = "", secondunitmin = "", secondunitmax = "", secondsemestermin = "", secondsemestermax = "", practicalmin = "", practicalmax = "", isrule = "", MinMarks = "".result = "", shorttitle = "";
                var category = "", countforID = "", ID = "";

                $(this).children("td").each(function () {
                    if (this.childNodes.length > 0) {
                        debugger;
                        if (this.childNodes[0].name == "code") {
                            debugger;
                            code = this.childNodes[0].value;

                            if (code == "") {
                                jAlert('Please enter subject code', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }
                        else if (this.childNodes[0].name == "title") {
                            title = this.childNodes[0].value;
                            if (title == "") {
                                jAlert('Please enter title', 'Warning Message', function (r) {
                                    this.childNodes[0].focus();
                                });
                                return;
                            }
                        }

                        else if (this.childNodes[0].name == "category") {
                            category = this.childNodes[0].value;
//                            if (category == "") {
//                                jAlert('Please enter category', 'Warning Message', function (r) {
//                                    this.childNodes[0].focus();
////                                });
//                                return;
//                            }
                        }

                        var ppp = 0;
                        //countforID = this.childNodes[0].value;
                        debugger;
                        for (var pp = 1; pp < count; pp++) {
                            var ap = parseFloat($('#txtamount_' + pp)[0].value);
                            ppp = parseFloat(ppp) + parseFloat(ap);
                            //'<%= Session["ppp"] %>'==ppp;
                        }
                        debugger;
                        // ppp = ppp + ".00";
                        ppp = ppp.toFixed(2);

                        if (ppp != $('#txtAmount')[0].value) {
                            jAlert('Enter Proper Amount.', 'Information Message', function (r) { });
                            $('#txtAmount').focus();
                            return;
                        }
                        if (code != "" && title != "" ) {
                            debugger;
                            var ListDetails = [
                                   $('#txtdate')[0].value,  //0
                                   $('#txtdate')[0].ddlBank1, //1
                                   $('input[name=radiobutton]:checked').val(), //2
                                   $('#ddlTransactionType')[0].value,  //3
                                   $('#ddlTransactionMode')[0].value,  //4
                                   $('#ddlBank')[0].value,  //5
                                // $('#ddlBranch')[0].value,  //6
                                $('#ddlBranch option:selected').text(), //6
                                   $('#ddlAccountNumber')[0].value,  //7
                                   $('#txtBankVoucher')[0].value,  //8
                                   $('#txtAmount')[0].value,  //9
                                   $('#txtDescription')[0].value,  //10
                                   $('#txtChequeNo')[0].value,  //11
                                   $('#txtBankName')[0].value,  //12
                                /*$('#ddlsection option:selected').text(),  //13*/
                                $('#ddlsection option:selected').val(),  //13
                                   code,  //14
                                   title,  //15
                                /*$('#ddlincometype option:selected').text(), //16*/
                                $('#ddlincometype option:selected').val(), //16
                                 category, //17
                                  $('#ddlbatch option:selected').text() //18
                                    ];

                            var jsonText = JSON.stringify({ ilist: ListDetails });
                            $.ajax({
                                type: "POST",
                                data: jsonText,
                                url: "TransactionEntry.aspx/InsertupdateCourseDetails",
                                contentType: "application/json; charset=utf-8",
                                dataType: "json",
                                async: false,
                                success: function (msg) {
                                    result = msg.d;
                                },
                                error: function (msg) {
                                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                                    });
                                    return;
                                }
                            });
                        }

                    }
                });
            });
            //message
            if (result != "") {
                if (result != "Error") {
                    if (result != "null" && result != null) {
                        if (result == "-2") {
                            jAlert('Subject already exists.', 'Information Message', function (r) {
                                $('#btnSubmit').prop('disabled', null);
                                $('#txtcode').focus();
                            });
                        }
                        else if (result == "Ranjeet") {
                            jAlert('Your data is already inserted.', 'Information Message', function (r) {
                                $('#btnSubmit').prop('disabled', 'disabled');

                            });
                        }
                        else {
                            switch ($('input[name=radiobutton]:checked').val()) {
                                case "1":
                                    jAlert('Bank Transaction added successfully.', 'Information Message', function (r) {
                                        // $('#txtbatchcode')[0].value = msg.d;

                                    });
                                    break;
//                                case "2":
//                                    jAlert('Subject details updated.', 'Information Message', function (r) {
//                                        // $('#txtcode').focus();
//                                    });
//                                    break;
//                                default:
//                                    jAlert('Subject details  not updated.', 'Information Message', function (r) {
//                                        // $('#txtcode').focus();
//                                    });
//                                    break;
                            }
                        }
                    }
                    else {
//                        jAlert('Error occured while inserting course details', 'Error Message', function (r) {
//                            $('#txtbatchcode').focus();
//                        });
//                        return;
                    }
                }
                else {
//                    jAlert('Error occured while inserting course details', 'Error Message', function (r) {
//                        $('#txtbatchcode').focus();
//                    });
//                    return;
                }
            }
            else {
//                jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
//                    //ClearForm();
//                });
//                return;
            }
        }



        function GetIncomeType() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "TransactionEntry.aspx/GetIncomeList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlincometype").find("option").empty();
                    $("#ddlincometype").find("option").append("<option value='0'>--SELECT--</option>");
                    var banks = JSON.parse(msg.d);
                    $.each(banks, function (index, obj) {
                        $("#ddlincometype").append("<option value='" + obj.Expenditure_code + "'>" + obj.Expenditure_Name + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        };


        GetIncomeType();







    </script>
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="Account" class="pageHead" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >> Transaction Entry </span>
  <table class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="3" valign="middle">
                 <input type="radio" value="3"  checked="checked" id="Radio3"  class="inputRadio3" name="radiobutton3"
                 onclick="window.location='../Account/TransactionEntry.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">From Daily Collection</span>&nbsp&nbsp<input type="radio"
                   value="4" id="Radio4"  class="inputRadio4" name="radiobutton4"  onclick="window.location='../Account/IndividualTransactionEntry.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">From Individual</span>
                </td>
            </tr>

               <tr style=" display:none">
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
                Transaction Date
            </td>
            <td colspan="3">
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtdate" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Transaction Type
            </td>
            <td style="width:40%;">
                <select class="form-control input-sm" id="ddlTransactionType" style="width: 150px; text-transform:capitalize; font-family:Book Antiqua;">
                    <option value="0">--SELECT--</option>
                    <option value="1">Deposit</option>
                    <option value="2">Withdraw</option>
                    <option value="3">Transfer</option>
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Transaction Mode
            </td>

            <td>
                <select class="form-control input-sm" id="ddlTransactionMode" style="width: 150px; text-transform:capitalize; font-family:Book Antiqua;">
                    <option value="0">--SELECT--</option>
                   <%-- <option value="1">Cash</option>
                    <option value="2" id="idd">Cheque</option>--%>
                </select>
            </td>
        </tr>
        <tr id="newname">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                New Name
                 <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td style="width: 200px;">
                            <select id="ddlBank1" class="form-control input-sm" style="width: 200px;">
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
                Branch
            </td>
            <td>
                <select class="form-control input-sm" id="ddlBranch" style="width: 150px; text-transform:capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
        </tr>
        <tr class="rowRegular">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Account Number
            </td>
            <td>
                <select class="form-control input-sm" id="ddlAccountNumber" style="width: 150px; text-transform:capitalize; font-family:Book Antiqua;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize ;font-family:Book Antiqua;" >
                <span id="tdcheque" >Cheque No.</span>
              <span id="tdd"> DD No. </span>   
               <span id="tdref"> Reference No.</span>
               <span id="ddslip"> Withdraw Slip No.</span>  
     
            </td>
            <td>
            <input type="text" class="form-control input-sm" style="width: 200px;" id="txtChequeNo"  />

                <input type="text" class="form-control input-sm" style="width: 200px; text-transform: uppercase;" id="txtBankVoucher" />
            </td>
        </tr>

                <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
              Account Holder
            </td>
            <td>
                <select class="form-control input-sm" id="ddlsection" style="width: 150px; text-transform:capitalize; font-family:Book Antiqua;">

                </select>
            </td>

            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;" id="IncomeType">
              Income Type
            </td>
            <td>
                <select class="form-control input-sm" id="ddlincometype" style="width: 150px; text-transform:capitalize; font-family:Book Antiqua;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>

               </tr>



        

        <tr class="rowCashTransfer">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
               <span id="tdgivenby"> Given By</span>
               <span id="tdtransfertname"> Transfer To Name</span>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtGivenBy" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
               <span id="tdHandedOver"> Handed over to</span> 
               <span id="tdTransferAcctNo"> Transfer Account No </span>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtHandedOverTo" />
            </td>
        </tr>
        <tr class="rowCashTransfer">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
               <span id="tdVoucherNo"> Voucher No.</span>
            </td>
            <td colspan="3">
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtVoucherNo" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                Amount (Rs.)
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtAmount" placeholder="0.00" onkeydown="fnNumericvalidation1(this);"/>
            </td>

               <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;" id="Td1">
              Section
            </td>
            <td>
                <select class="form-control input-sm" id="ddlbatch" style="width: 150px; text-transform:capitalize; font-family:Book Antiqua;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>

            <td class="style1"  style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua; display:none;">
              <span id="tdchequedate"> Cheque Date </span>   
             <span id="tddddate"> DD Date </span>
             <span id="tdIFIScode"> IFIS Code </span>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;display:none;">
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtChequeDate" />
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtIFIScode" />
            </td>




            

        </tr>
        
        <tr  class="description">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;" rowspan="2" >
                Description
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;" rowspan="2" >
                <textarea class="form-control input-sm" style="width: 250px;" rows="4" id="txtDescription"></textarea>
            </td>
            
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
              <span id="tdbankname"> Bank Name </span>
              <span id="tdTransferBank"> Transfer Bank  </span>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtBankName" />
            </td>
            
            </tr>
            <tr style=" height:45px;" class="description">

            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
               <span id="tdbranch"> Branch</span> 
               <span id="tdTransferBranch"> Transfer Branch</span> 
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize; font-family:Book Antiqua;">
                <input type="text" class="form-control input-sm" style="width: 200px;" id="txtBranchName" />
            </td>
       

        </tr>


        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary" value="Submit" id="btnSubmit" />
                <input type="button" class="btn btn-info" id="btnclear" value="Clear" onclick="javascript:window.location.reload();" />
                <input type="button" class="btn btn-warning" id="btnexit" value="Exit" onclick="window.location='../Home/HomeDashboard'"/>
            </td>
        </tr>


         <tr>
                <td colspan="4"  align="left" id="plusminus">
                    <input id="plus" class="btn btn-info" type="button" value="+&nbsp;" onclick="addTableRow('#CodeTable',1)"
                        style="height: 30px; width: 30px; text-align: center;" title='Add subject details'
                        onmouseover='this.tiltle' />
                    <input id="minus" class="btn btn-info" type="button" value="&nbsp;-&nbsp;" onclick="deleteRow('CodeTable',1)"
                        style="height: 30px; width: 30px; text-align: center;" title='Remove checked enter subject details'
                        onmouseover='this.tiltle' />
                </td>
            </tr>

    </table>
    <table class="data-table" id="CodeTable" style=" width:70%;">
            <tr>
                <td  style="width: 1%; display:none;" align="center" >
                </td>
                <td  style="width: 5%; font-weight:bold; color:Blue;" align="center">
                    Sr No
                </td>
               
                <td  style="width: 10%; padding-left:-2px;  font-weight:bold; color:Blue;" align="center">
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Cheque No/Pay order 
                </td>
                 <td  style="width: 10%; padding-left:-2px;  font-weight:bold; color:Blue;" align="center">
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Description 
                </td>

                <td  style="width: 10%; font-weight:bold; color:Blue;"  align="center">
                  Amount
                </td>
               
               
            </tr>
        </table>
</asp:Content>
