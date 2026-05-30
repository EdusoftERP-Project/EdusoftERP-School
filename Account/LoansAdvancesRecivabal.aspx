<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LoansAdvancesRecivabal.aspx.cs" Inherits="Account_LoansAdvancesRecivabal" %>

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
    <!--<script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script> -->
   
    <link href="http://code.jquery.com/ui/1.10.2/themes/smoothness/jquery-ui.css" rel="Stylesheet"></link>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
     <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jquery.maskedinput/1.4.1/jquery.maskedinput.js"></script>
    <style>
        .data-table {
            font-family: Book Antiqua;
        }

        .table table-condensed {
            font-family: Book Antiqua;
        }
    </style>


    <script type="text/javascript" language="javascript">
        var currentEntryMode = "1"; // 1 = Add, 2 = Update


        $(document).ready(function () {

            $('#CodeTable').hide();

            //           GetBankList();
            $("#tblDisplayAccount").hide();

            $("#td1").hide();
            $("#td2").hide();


            $("#txtloanno").autocomplete({
                minLength: 1,
                source: function (request, response) {
                    $.ajax({
                        type: "POST",
                        url: "LoansAdvancesRecivabal.aspx/GetDetailsOnStudentCode1",
                        data: JSON.stringify({ ID: request.term }),
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            response(msg.d);
                        }
                    });
                },
                select: function (event, ui) {
                    var loc_array = ui.item.value.split('|');
                    debugger;
                    $('#txtloanno').val($.trim(loc_array[0]));
                    $('#txtname').val($.trim(loc_array[1]));
                    $('#txtamount').val($.trim(loc_array[2]));
                    $('#Text1').val($.trim(loc_array[3]));
                    $('#Text4').val($.trim(loc_array[4]));

                    // pending logic handled later
                    return false;
                }
            });


            $(".rowRegular").hide();
            $('#txtAmount').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))

            });

            $('#txtdate')[0].value = fngetDate();
            $('#txtdate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

         

            //$("#ddlTransactionMode").on("change", function () {
            //    debugger;
            //    if ($("#ddlTransactionMode").val() == "1") {

            //        $(".rowRegular").hide();
            //        $("#td1").show();
            //        $("#td2").show();
            //    }
            //    if ($("#ddlTransactionMode").val() == "2") {


            //        $("#td1").hide();
            //        $("#td2").hide();
            //        $(".rowRegular").show();

            //    }
            //    if ($("#ddlTransactionMode").val() == "3") {
            //        $("#td1").hide();
            //        $("#td2").hide();
            //        $(".rowRegular").hide();
            //        $(".rowRegular").hide();
            //        $("#td1").hide();
            //        $("#td2").hide();


            //    }
            //});

            $("#ddlTransactionMode").change(function () {

                var mode = $(this).val();

                // Reset cheque / txn field
                $("#txtChequeNo").val("");

                // Always hide cash fields first
                $("#td1").hide();
                $("#td2").hide();

                // ================= CHEQUE =================
                if (mode == "3") {

                    resetBankSection();

                    $("#tdcheque").text("Cheque No.");
                    $("#txtChequeNo")
                        .attr("placeholder", "Enter Cheque No")
                        .attr("maxlength", "6");
                }

                // ================= TRANSFER =================
                else if (mode == "5") {

                    resetBankSection();

                    $("#tdcheque").text("Transaction ID");
                    $("#txtChequeNo")
                        .attr("placeholder", "Enter Transaction ID")
                        .attr("maxlength", "16");
                }

                // ================= NONE SELECTED =================
                else {

                    $(".rowRegular").hide();

                    $("#ddlBank").empty().append("<option value='0'>--SELECT--</option>");
                    $("#ddlBranch").empty().append("<option value='0'>--SELECT--</option>");
                    $("#ddlAccountNumber").empty().append("<option value='0'>--SELECT--</option>");
                }
            });

            $('#Text2').change(function () {
                $(this).val(parseFloat($(this).val()).toFixed(2))
            });

            $('#Text2').on('change keyup', function () {

                var pendingAmount = parseFloat($('#Text4').val()) || 0;   // Loan + Interest (or last balance)
                var currReceived = parseFloat($(this).val()) || 0;

                var balance = pendingAmount - currReceived;

                if (balance < 0) {
                    jAlert('Received amount exceeds pending balance', 'Warning');
                    $(this).val('');
                    $('#Text3').val('');
                    return;
                }

                $('#Text3').val(balance.toFixed(2));
            });

            $("#ddlBank").on("change", function () {
                debugger;
                if ($("#ddlBank").val() != "0") {
                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $("#ddlBank").val() + "'}",
                        url: "LoansAdvancesRecivabal.aspx/GetBranchList",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            //   $("#ddlBranch").find("option").empty();
                            //   $("#ddlBranch").find("option").append("<option value='0'>--SELECT--</option>");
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
                debugger;
                if ($("#ddlBranch").val() != "0") {
                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $("#ddlBranch").val() + "'}",
                        url: "LoansAdvancesRecivabal.aspx/GetAccountNumbers",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            // $("#ddlAccountNumber").find("option").empty();
                            //  $("#ddlAccountNumber").find("option").append("<option value='0'>--SELECT--</option>");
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

            //        $('#txtdate')[0].value = fngetDate();
            //        $('#txtdate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $('#txtdate')[0].value = fngetDate();
            $('#txtdate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

            $(document).on('keydown', '#Text2', function (e) {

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

            // Restore correct UI after refresh
            if ($('#rbtexisting').is(':checked')) {
                currentEntryMode = "2";
                $('#table1').hide();
                $('#CodeTable').show();
                fnGetExistingExpenditureDetails();
            }
            else {
                currentEntryMode = "1";
                $('#table1').show();
                $('#CodeTable').hide();
            }

        });

        function GetBankList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "LoansAdvancesRecivabal.aspx/GetBankList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    // $("#ddlBank").find("option").empty();
                    //   $("#ddlBank").find("option").append("<option value='0'>--SELECT--</option>");
                    var banks = JSON.parse(msg.d);

                    $("#ddlBank").empty()
                        .append("<option value='0'>--SELECT--</option>");

                    $.each(banks, function (index, obj) {
                        $("#ddlBank").append(
                            "<option value='" + obj.Id + "'>" + obj.BankName + "</option>"
                        );
                    });

                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        };

        //Autocomplete

        function getAutoStudent() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{ID:'" + $('#txtloanno')[0].value + "'}",
                url: "LoansAdvancesRecivabal.aspx/GetDetailsOnStudentCode1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#txtloanno").autocomplete
                        ({
                            source: msg.d,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                debugger;
                                $('#txtloanno')[0].value = LTrim(RTrim(loc_array[0]));
                                $('#txtname')[0].value = LTrim(RTrim(loc_array[1]));
                                $('#txtamount')[0].value = LTrim(RTrim(loc_array[2]));
                                $('#Text1')[0].value = LTrim(RTrim(loc_array[3]));
                                $('#Text4')[0].value = LTrim(RTrim(loc_array[4]));

                                var app = LTrim(RTrim(loc_array[3]));

                                if (app == "") {
                                    $('#Text3').val("0");
                                    $('#Text4')[0].value = LTrim(RTrim(loc_array[2]));
                                }


                                //  $('#Text1')[0].value = LTrim(RTrim(loc_array[3]));
                                return false;
                            }
                        });
                },
                error: function (msg) {
                }
            });
        }

        function fninsertloanaccountentry() {
            debugger;

            if ($('#txtloanno')[0].value == "") {
                jAlert('Please enter Loan A/C No', 'Warning Message', function (r) {
                    $('#txtloanno').focus();

                });
                return;
            }

            if ($('#Text2')[0].value == "") {
                jAlert('Please enter Amount', 'Warning Message', function (r) {
                    $('#Text2').focus();

                });
                return;
            }

            if ($('#ddlTransactionMode')[0].value == "" || $('#ddlTransactionMode')[0].value == "0" || $('#ddlTransactionMode')[0].value == "--SELECT--") {
                jAlert('Please Select Payment Mode', 'Warning Message', function (r) {
                    $('#ddlTransactionMode').focus();

                });
                return;
            }

            if ($("#ddlTransactionMode").val() == "3") {

                if ($('#ddlBank')[0].value == "" || $('#ddlBank')[0].value == "0" || $('#ddlBank')[0].value == "--SELECT--") {
                    jAlert('Please Select Bank Name', 'Warning Message', function (r) {
                        $('#ddlBank').focus();

                    });
                    return;
                }

                if ($('#ddlBranch')[0].value == "" || $('#ddlBranch')[0].value == "0" || $('#ddlBranch')[0].value == "--SELECT--") {
                    jAlert('Please Select Branch Name', 'Warning Message', function (r) {
                        $('#ddlBranch').focus();

                    });
                    return;
                }


                if ($('#ddlAccountNumber')[0].value == "" || $('#ddlAccountNumber')[0].value == "0" || $('#ddlAccountNumber')[0].value == "--SELECT--") {
                    jAlert('Please Select Account Number', 'Warning Message', function (r) {
                        $('#ddlAccountNumber').focus();

                    });
                    return;
                }





                if ($('#txtChequeNo')[0].value == "") {
                    jAlert('Please Enter Cheque No.', 'Warning Message', function (r) {
                        $('#txtChequeNo').focus();

                    });
                    return;
                }


            }


            if ($('#Text3')[0].value < 0) {
                jAlert('Loan Is Cleared', 'Warning Message', function (r) {
                    $('#Text3').focus();

                });
                return;
            }

            if ($("#ddlTransactionMode").val() == "5") { // TRANSFER

                var txn = $('#txtChequeNo').val().trim();

                if (txn.length < 12 || txn.length > 16) {
                    jAlert(
                        'Transaction ID must be between 12 and 16 characters',
                        'Warning Message',
                        function () {
                            $('#txtChequeNo').focus();
                        }
                    );
                    return;
                }
            }

            var ListDetails = [
                $('#txtdate')[0].value,  //0
                $('#txtloanno')[0].value, //1
                $('#txtname')[0].value, //2
                $('#Text4')[0].value, //3 Ammount
                $('#Text1')[0].value, //4
                $('#Text2')[0].value, //5
                $('#Text3')[0].value, //6
                $('#ddlTransactionMode option:selected').val(),  //7
                $('#ddlBank option:selected').val(),  //8                
                $('#ddlBranch option:selected').val(), //9                  
                $('#ddlAccountNumber option:selected').text(), //10 
                $('#txtChequeNo')[0].value, //11
                $('#txtDescription')[0].value, //12
                $('#ddlcashtype option:selected').val(), //13

                $('input[name=radiobutton]:checked').val(), //14 
                $('#txtid')[0].value  //15     

            ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "LoansAdvancesRecivabal.aspx/InsertInputData",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            switch (msg.d) {
                                case "150":
                                    jAlert('Expenditure details already exists.', 'Information Message', function (r) {
                                    });
                                    break;
                                case "100":
                                    jAlert('Your Data inserted.', 'Information Message', function () {
                                        clearLoanEntryUI();
                                        $('#btnsubmit').prop('disabled', false);
                                    });
                                    break;

                                case "50":
                                    jAlert('Your Data updated.', 'Information Message', function () {
                                        clearLoanEntryUI();
                                        $('#ddlTransactionMode').prop('disabled', false);
                                    });
                                    break;
                                default:
                                    jAlert('Your Data Not Updated.', 'Information Message', function (r) {
                                    });
                                    break;
                            }
                        }
                        else {
                            jAlert('Error occured while inserting expenditure details', 'Error Message', function (r) {
                            });
                            return;
                        }
                    }
                    else {
                        jAlert('Your MaineBalance is Insufficient ..', 'Error Message', function (r) {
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


        }

        function Clear() {

            clearLoanEntryUI();

            if (currentEntryMode === "2") {
                // Stay in UPDATE mode
                $('#table1').hide();
                $('#CodeTable').show();
                fnGetExistingExpenditureDetails();
            }
            else {
                // Stay in ADD mode
                $('#table1').show();
                $('#CodeTable').hide();
            }
        }


        function addTableRow1(jQtable, msg) {
            debugger;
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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].CollgCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].BranchName;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].CreatedDate;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].SurName;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%; 'align='center' >";
                                var Access = '<%= Session["Access"] %>';
                                 tds += "<a href='#' onclick='Update(" + msg.d[z].CollgCode + "," + msg.d[z].ID + "," + msg.d[z].CreatedDate.length + ")' class='btn btn-info btn-xs'><b>Update</b>&emsp;<span class='glyphicon glyphicon-Update'></span></a>"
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

        function GetTypeList() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "LoansAdvancesRecivabal.aspx/GetTypeList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    debugger;
                    //  $("#ddlcashtype").empty();
                    $("#ddlcashtype").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        debugger;
                        $("#ddlcashtype").append("<option value='" + obj.ID + "'>" + obj.PettyCashType + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }
        GetTypeList();

        function fnGetExistingExpenditureDetails() {
            debugger;
            $('#autocompleteTable').show();
            //deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                url: "LoansAdvancesRecivabal.aspx/GetExistingExpenditureDetailsforAddtable",
                data: "",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        // $('#div1').hide();
                        $('#CodeTable').show();
                        // assignmentvalue(msg.d[0]);
                        // deleteRow('#CodeTable');
                        addTableRow1('#CodeTable', msg);
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) { $('#txtname').focus(); });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { });
                }
            });
        }

        function Update(CollgCode, ID, CreatedDate) {
            // $('#btnsubmit').attr('disabled', 'disabled');
            $('#tableupdate').hide();
            $('#btndisplay').attr('disabled', 'disabled');
            debugger;
            $.ajax({
                type: "POST",
                url: "LoansAdvancesRecivabal.aspx/GetExistingExpenditureDetails",
                data: "{LoanAcountNo:'" + CollgCode + "',Id:'" + ID + "',PaymentMode:'" + CreatedDate + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#autocompleteTable').hide();
                        $('#table1').show();
                        assignmentvalue(msg.d[0]);
                        $('#CodeTable').hide();
                    }
                    else
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#txtname').focus();
                        });
                },
                error: function () {
                    jAlert('Loading Error', 'Error Message', function (r) { $('#txtname').focus(); });
                }
            });
        }

        //function assignmentvalue(item) {
        //    debugger;

        //    $('#txtid')[0].value = item.ID;
        //    $('#txtloanno')[0].value = item.CollgCode;
        //    $('#txtdate')[0].value = item.Address;
        //    $('#txtname')[0].value = item.Name;
        //    $('#txtamount')[0].value = item.FatherName;
        //    $('#Text1')[0].value = item.FatherMail;
        //    $('#Text2')[0].value = item.SurName;
        //    $('#Text3')[0].value = item.FormNumber;

        //    var rr = parseFloat(item.SurName) + parseFloat(item.FormNumber);
        //    $('#Text4')[0].value = rr.toFixed(2);
        //    $('#txtChequeNo')[0].value = item.cheque;
        //    $('#txtDescription')[0].value = item.BranchName;

        //    //$("#ddlTransactionMode").empty();
        //    //$("#ddlTransactionMode").append("<option value='NA'>" + (item.CreatedDate) + "</option>").attr("selected", "selected");

        //    $("#ddlTransactionMode").val(item.CreatedDate).trigger("change");

        //    if (item.CreatedDate == "Cash") {
        //        $("#td1").show();
        //        $("#td2").show();

        //        $("#ddlcashtype").empty();
        //        $("#ddlcashtype").append("<option value='" + item.PE + "'>" + (item.ChequeDate) + "</option>").attr("selected", "selected");
        //        GetTypeList();
        //        $('#ddlTransactionMode').attr('disabled', 'disabled');
        //    }


        //    if (item.CreatedDate == "3" || item.CreatedDate == "5") {
        //        $(".rowRegular").show();
        //        $("#td1").hide();
        //        $("#td2").hide();

        //        $("#ddlBank").empty();
        //        $("#ddlBank").append("<option value='" + item.AadharNo + "'>" + (item.DueDate) + "</option>").attr("selected", "selected");
        //        GetBankList();
        //        $("#ddlBranch").empty();
        //        $("#ddlBranch").append("<option value='" + item.AC + "'>" + (item.BankName) + "</option>").attr("selected", "selected");

        //        $("#ddlAccountNumber").empty();
        //        $("#ddlAccountNumber").append("<option value='" + item.Access + "'>" + (item.AccountType) + "</option>").attr("selected", "selected");
        //    }

        //    $('#CodeTable').hide();
        //    $('#ddlTransactionMode').attr('disabled', 'disabled');
        //    $('#txtloanno').attr('disabled', 'disabled');
        //}

        function assignmentvalue(item) {
            debugger;

            $('#txtid').val(item.ID);
            $('#txtloanno').val(item.CollgCode).prop('disabled', true);
            $('#txtdate').val(item.Address);
            $('#txtname').val(item.Name);
            $('#txtamount').val(item.FatherName);
            $('#Text1').val(item.FatherMail);
            $('#Text2').val(item.SurName);
            $('#Text3').val(item.FormNumber);

            var rr = (parseFloat(item.SurName) || 0) + (parseFloat(item.FormNumber) || 0);
            $('#Text4').val(rr.toFixed(2));

            //'#txtChequeNo').val(item.cheque);
            $('#txtDescription').val(item.BranchName);

            // ✅ This alone handles bank loading
            $("#ddlTransactionMode")
                .val(item.CreatedDate)
                .prop('disabled', true)
                .trigger("change");

            // ================= CASH =================
            if (item.CreatedDate == "1") {
                $("#td1,#td2").show();
                $("#ddlcashtype")
                    .empty()
                    .append("<option value='" + item.PE + "'>" + item.ChequeDate + "</option>")
                    .val(item.PE);
            }

            // ================= CHEQUE / TRANSFER =================
            if (item.CreatedDate == "3" || item.CreatedDate == "5") {

                setTimeout(function () {
                    $("#ddlBank").val(item.AadharNo).trigger("change");
                }, 300);

                setTimeout(function () {
                    $("#ddlBranch").val(item.AC).trigger("change");
                }, 600);

                setTimeout(function () {
                    $("#ddlAccountNumber").val(item.Access);
                }, 900);

                // ✅ Then set Cheque / Transaction No AFTER UI is ready
                setTimeout(function () {
                    $('#txtChequeNo').val(item.cheque);
                }, 50);
            }

            $('#CodeTable').hide();
        }

        function OnRadioClick(radio) {

            clearLoanEntryUI();

            if (radio && radio.value === "2") {
                // ================= UPDATE MODE =================
                currentEntryMode = "2";

                $('#btnsubmit').val("UPDATE");
                $('#rbtnew').prop('checked', false);
                $('#rbtexisting').prop('checked', true);

                $('#table1').hide();
                $('#CodeTable').show();

                fnGetExistingExpenditureDetails();
            }
            else {
                // ================= ADD MODE =================
                currentEntryMode = "1";

                $('#btnsubmit').val("SUBMIT");
                $('#rbtnew').prop('checked', true);
                $('#rbtexisting').prop('checked', false);

                $('#table1').show();
                $('#CodeTable').hide();
            }
        }

        $(document).on('keydown', '#txtChequeNo', function (e) {

            var mode = $('#ddlTransactionMode').val(); // 3 = Cheque, 5 = Transfer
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

        function clearLoanEntryUI() {

            // Text inputs
            $('#txtloanno').val('').prop('disabled', false);
            $('#txtname').val('');
            $('#txtamount').val('');
            $('#Text1').val('0.00');
            $('#Text2').val('');
            $('#Text3').val('');
            $('#Text4').val('0.00');
            $('#txtChequeNo').val('');
            $('#txtDescription').val('');
            $('#txtid').val('');

            // Date
            $('#txtdate').val(fngetDate());

            // Dropdowns
            $('#ddlTransactionMode').val('0').prop('disabled', false);
            $('#ddlcashtype').val('0');

            $('#ddlBank').val('0').empty().append("<option value='0'>--SELECT--</option>");
            $('#ddlBranch').val('0').empty().append("<option value='0'>--SELECT--</option>");
            $('#ddlAccountNumber').val('0').empty().append("<option value='0'>--SELECT--</option>");

            // Labels
            $('#tdcheque').text('Cheque No.');

            // Hide sections
            $('.rowRegular').hide();
            $('#td1').hide();
            $('#td2').hide();

            // Tables
            $('#CodeTable').hide();
            $('#CodeTable tr:gt(0)').remove(); // remove rows except header
        }

        function resetBankSection() {

            $(".rowRegular").show();

            // clear dependent fields
            $("#ddlBank").empty().append("<option value='0'>--SELECT--</option>");
            $("#ddlBranch").empty().append("<option value='0'>--SELECT--</option>");
            $("#ddlAccountNumber").empty().append("<option value='0'>--SELECT--</option>");

            $("#txtChequeNo").val("");

            // load banks only once, clean
            GetBankList();
        }


    </script>

    <input type="hidden" id="hiddenExpenditureCode" enableviewstate="true" />
    <input type="hidden" value="Master" class="pageHead" />
    <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">Account >>Loan & Liability(Expense) Entry </span>


    <table class="data-table">
        <tr>
            <td style="color: black;" align="center" class="pageheader" colspan="3" valign="middle">
                <input type="radio" value="3" id="Radio1" checked="checked" class="inputRadio1" name="radiobutton1"
                    onclick="window.location='../Account/LoansAdvancesRecivabal.aspx'" />&nbsp;&nbsp;<span style="font-family: Book Antiqua; text-transform: capitalize;">
Loan Payment Entry</span>&nbsp&nbsp<input type="radio"
    value="4" id="Radio2" class="inputRadio1" name="radiobutton2" onclick="window.location='../Account/LoanAndIncomeEntry.aspx'" />&nbsp;&nbsp;<span style="font-family: Book Antiqua; text-transform: capitalize;">Loan Receivable Entry </span>
            </td>
        </tr>
    </table>

    <table class=" data-table">
        <tr>
            <td style="color: black;" align="center" class="pageheader" colspan="5" valign="middle">
                <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style="font-family: Book Antiqua; text-transform: capitalize;">Addition</span>&nbsp&nbsp<input type="radio"
                        value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;<span style="font-family: Book Antiqua; text-transform: capitalize;"> Updation</span>
            </td>
        </tr>
    </table>
    <table class="data-table" id="table1">
        <tr>
            <td colspan="4" class="pagedivheader" align="center" style="text-transform: capitalize;">Expense Entry
            </td>
        </tr>

        <tr>

            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 25%; text-transform: capitalize;">Loan A/C No.
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtloanno" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform: capitalize;">Date
            </td>
            <td style="width: 19%;">
                <input type="text" placeholder="DD/MM/YYYY" class="form-control input-s dateInput" style="width: 150px;" id="txtdate"  autocomplete="off" spellcheck="false"  autocorrect="off" autocapitalize="off" />
            </td>


        </tr>
        <tr>

            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 25%; text-transform: capitalize;">Name
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px; text-transform: uppercase;"
                    id="txtname" disabled="disabled"  autocomplete="off" spellcheck="false"  autocorrect="off" autocapitalize="off" />
            </td>

            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform: capitalize;">Loan Amount
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtamount" placeholder="0.00" disabled="disabled"  autocomplete="off" spellcheck="false"  autocorrect="off" autocapitalize="off" />
            </td>

        </tr>

        <tr>



            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 25%; text-transform: capitalize;">Paid Amount
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="Text1" placeholder="0.00" disabled="disabled" value="0.00"  autocomplete="off" spellcheck="false"  autocorrect="off" autocapitalize="off" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform: capitalize;">Pending Amount 
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="Text4" placeholder="0.00" disabled="disabled" value="0.00"   autocomplete="off" spellcheck="false"  autocorrect="off" autocapitalize="off"/>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform: capitalize;">Received Amount
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="Text2" placeholder="0.00"  autocomplete="off" spellcheck="false"  autocorrect="off" autocapitalize="off"/>
            </td>

            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 9%; text-transform: capitalize;">Balance
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="Text3" placeholder="0.00" disabled="disabled"  autocomplete="off" spellcheck="false"  autocorrect="off" autocapitalize="off" />
            </td>
        </tr>

        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform: capitalize; font-family: Book Antiqua;">Payment Mode
            </td>

            <td style="width: 3%;">
                <select class="form-control input-sm" id="ddlTransactionMode" style="width: 150px; text-transform: capitalize; font-family: Book Antiqua;">
                    <option value="0">--SELECT--</option>
                    <option value="3">Cheque</option>
                    <option value="5">TRANSFER</option>

                </select>
            </td>

            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;" id="td1">Account Holder
                <%-- <label style="color:Red; font-size:small; vertical-align:middle;">*</label>--%>
            </td>
            <td id="td2">
                <select id="ddlcashtype" class="form-control input-sm" style="width: 150px;">
                </select>
            </td>
        </tr>

        <tr class="rowRegular">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform: capitalize; font-family: Book Antiqua;">Bank Name
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform: capitalize; font-family: Book Antiqua;">
                <select class="form-control input-sm" id="ddlBank" style="width: 150px;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform: capitalize; font-family: Book Antiqua;">Branch
            </td>
            <td>
                <select class="form-control input-sm" id="ddlBranch" style="width: 150px; text-transform: capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
        </tr>

        <tr class="rowRegular">
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform: capitalize; font-family: Book Antiqua;">Account Number
            </td>
            <td>
                <select class="form-control input-sm" id="ddlAccountNumber" style="width: 150px; text-transform: capitalize; font-family: Book Antiqua;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform: capitalize; font-family: Book Antiqua;">
                <span id="tdcheque">Cheque No.</span>
                <%--              <span id="tdd"> DD No. </span>   
               <span id="tdref"> Reference No.</span>
               <span id="ddslip"> Withdraw Slip No.</span>--%>  
     
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 150px;" id="txtChequeNo" maxlength="6" />
                <input type="text" class="form-control input-sm" style="width: 150px; display: none;" id="txtid" maxlength="6" />
                <%--               <input type="text" class="form-control input-sm" style="width: 200px; text-transform: uppercase;" id="txtBankVoucher" />--%>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform: capitalize;">Description
            </td>
            <td>
                <textarea class="form-control input-sm" style="width: 300px;" rows="4" id="txtDescription"></textarea>
            </td>
        </tr>

        <tr>
            <td align="center" colspan="4">
                <input class="btn btn-success" id="btnsubmit" value="Submit" type="button" onclick="fninsertloanaccountentry();" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-info" id="btnclear" value="Clear" type="button" onclick="Clear()" />&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-warning" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                <input class="btn btn-yellow" id="btndisplay" value="Generate" type="button" onclick="ShowmodaldialogueBox();" style="display: none;" />
            </td>
        </tr>
    </table>

    <table class="data-table" id="CodeTable" style="width: 80%;">
        <tr>
            <td style="width: 1%;" align="center"></td>
            <%--                <td  style="width: 5%; font-weight:bold; color:Blue;" align="center">
                    Sr No
                </td>--%>
            <td style="width: 10%; padding-left: -2px; font-weight: bold; color: Blue;" align="center">Loan A/C No
            </td>
            <td style="width: 10%; padding-left: -2px; font-weight: bold; color: Blue;" align="center">Name 
            </td>
            <td style="width: 10%; padding-left: -2px; font-weight: bold; color: Blue;" align="center">Description
            </td>
            <td style="width: 10%; padding-left: -2px; font-weight: bold; color: Blue;" align="center">Payment Mode
            </td>
            <td style="width: 10%; font-weight: bold; color: Blue;" align="center">Amount
            </td>
            <td style="width: 10%; font-weight: bold; color: Blue;" align="center">Update
            </td>
        </tr>
    </table>



</asp:Content>

