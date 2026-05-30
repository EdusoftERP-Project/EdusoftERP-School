<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="OtherFee.aspx.cs" Inherits="Entry_OtherFee"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
         <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
        <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
     <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <%--<script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>--%>
     <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/font-awesome/4.4.0/css/font-awesome.min.css">
    <style>
        .ui-datepicker
        {
            font-size: 10pt !important;
            border-radius: 0px;
        }
        .ui-corner-all
        {
            border-radius: 0px;
            padding: 0px;
            margin: 0px;
        }
        a
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
        #g24
        {
            color: Navy;
        }
         .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
    </style>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            window.onload = function () {

                document.getElementById("btnview").disabled = true;
                $('#txtnotecurrency').hide();
            }
            $('#trcon').show();
            $('#txtchequedate')[0].value = fngetDate();
        /*    jAlert('Put student code, then press enter key', 'Information Message', function (r) {*/
                $('#txtapplicant').focus();
   /*         });*/
            fnGetBankName();

            //            GetMenuSubmDetails("6");
            //        var jq=jQeury.noConflict();
            //            $('#btnDelete').hide();
            //            $('#tdprevious').hide();
            //            $('#txtchequedate').datepicker({
            //                showOn: "button",
            //                buttonImage: "../Images/calendar.gif",
            //                buttonImageOnly: true,
            //                buttonText: "Select date",
            //                dateFormat: 'dd/mm/yy'
            //            });

            //            $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $(function () {
                $("#chkdiscount").click(function () {
                    if ($(this).is(":checked")) {
                        $("#txtconcessionamount").removeAttr("disabled");
                        $("#txtconcessionarea").removeAttr("disabled");
                        $('#txtconcessionarea').show();
                        $("#txtconcessionamount").focus();
                        $("#txtconcessionarea").focus();

                    } else {
                        $("#txtconcessionamount").attr("disabled", "disabled");
                        $("#txtconcessionarea").attr("disabled", "disabled");
                    }
                });
            });
            $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#tdremarks').empty();
            var array;
            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "", "", "");
            fnAccessApply(Controlarr);
            array = new Array("A", "B", "C", "D");
            autocomplete($('#txtdivision'), array);
            $('#txtdate')[0].value = fngetDate();






            $('#txtapplicant').bind('keyup', function (e) {
                if ($('#txtapplicant')[0].value != "") {
                    if ($('#txtapplicant')[0].value.length == 10) {
                        var key = e.which;
                        if (key == 13) {
                            fnGetStudentRef();
                        }
                    }
                    else if ($('#txtapplicant')[0].value.length >= 1 && $('#txtapplicant')[0].value.length < 6) {
                        fngetStudentCode($('#txtapplicant'));
                    }
                }

            });
            function fnGetStudentRef() {
                debugger;

                $.ajax({
                    type: "POST",
                    url: "OtherFee.aspx/GetStudentCodeFromRef",
                    data: "{RefNO:'" + $("#txtapplicant")[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "-10") {
                            jAlert('Record Not Found', 'ERROR MESSAGE', function (r) {
                            });
                        }
                        else {
                            var studentcode = msg.d;
                            $('#txtapplicant')[0].value = studentcode;
                            fngetdataOnStudentCodeEnter();
                        }
                    },
                    error: function (msg) {
                    }
                });

            }
            $('#txtreceiptno').bind('keyup', function (e) {
                if ($('#txtreceiptno')[0].value != "") {
                    if ($('#txtreceiptno')[0].value.length >= 1) {
                        fngetReceiptNo($('#txtreceiptno'));
                    }
                }
            });


            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });
            $("#txtdate").blur(function () {
                if ($("#txtdate")[0].value != "")
                    return validateDate($("#txtdate")[0].value, "#txtdate");
                else
                    $("#txtdate").focus();
            });
            $("#txtchequedate").blur(function () {
                return validateDate($("#txtchequedate")[0].value, "#txtchequedate");
            });
            $('#txtapplicant').bind('keydown', function (e) {
                $('#ListBox')[0].innerHTML = "";
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtapplicant')[0].value == "") {
                        jAlert('Please enter student code', 'Information Message', function (r) {
                            $('#txtapplicant').focus();
                        });
                        return;
                    }
                    else {
                        fnenternewkeyword();
                    }
                }
            });
            $('#txtreceiptno').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtreceiptno')[0].value == "") {
                        jAlert('Please enter receipt no', 'Information Message', function (r) {
                            $('#txtreceiptno').focus();
                        });
                        return;
                    }
                    else {
                        fnGetExistingReceiptDetails();
                    }
                }
            });
            $('#txtapplicant').focus();
        });
        function OnblurApplicant(fld) {
//            fld.className = 'normalfld';
            if (LTrim(RTrim(('#txtapplicant')[0].value)) != "") {
                fnenternewkeyword()
            }
            else {
                $('#txtapplicant').focus();
            }
        }
        function fnenternewkeyword() {
            $('#ListBox')[0].innerHTML = "";
            if ($('#txtapplicant')[0].value.length < 5) {
                if ($('input[name="Chknewupdate"]:checked').val() == "1")
                    fngetdataOnStudentCodeEnter();
            }
        }
        function fngetdataOnStudentCodeEnter() {
            debugger;
            $.ajax
            ({
                type: "POST",
                data: "{student:'" + $('#txtapplicant')[0].value + "'}",
                url: "OtherFee.aspx/GetdetailsOnStudentEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#txtsurname')[0].value = msg.d[0].SurName;
                                $('#txtname')[0].value = msg.d[0].Name;
                                $('#txtfathername')[0].value = msg.d[0].FatherName;
                                $('#txtgrnumber')[0].value = msg.d[0].GRNumber;
                                $('#txtbatchno')[0].value = msg.d[0].BatchCode;
                                $('#hiddenBatchID')[0].value = msg.d[0].BatchID;
                                $('#ddlclass').children('option').remove();
                                $("#ddlclass").append("<option>" + (msg.d[0].strClass) + "</option>");
                                $('#txtdivision')[0].value = msg.d[0].Division;
                                $('#txtrollnumber')[0].value = msg.d[0].RollNumber;
                                fnGetAdditionalFees(0);
                                fnGetpaidadditionalfeedetails();
                                $('#hiddenbalance')[0].value = msg.d[0].BalanceFee;
                                $('#HiddenMobile')[0].value = msg.d[0].SelfMobile;
                                $('#hiddenpenalty')[0].value = 0;
                                $('#txtnetfee')[0].value = parseFloat($('#hiddenbalance')[0].value);
                                if ($('#hiddenbalance')[0].value != 0 && $('#hiddenbalance')[0].value >= 0)
                                    $('#tdremarks')[0].innerHTML = "This student has to pay penalty of " + msg.d[0].BalanceFee + " for cheque bounce.";
                                else
                                    $('#tdremarks').empty();
                                $('#ListBox').focus();
                            } else 
                            {
                                var messagess = '<%=Session["messagess"] %>';
                                if (messagess == "9") {
                                    jAlert('Already Paid', 'Already Paid', function (r) {
                                    });
                                    return;
                                } 
                            }
                        }
                    }
                },
                error: function (msg) {
                }
            });
        }
        function fnGetpaidadditionalfeedetails() {
            $.ajax
            ({
                type: "POST",
                data: "{student:'" + $('#txtapplicant')[0].value + "',receipt_no:'" + $('#txtreceiptno')[0].value + "',radio:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                url: "OtherFee.aspx/GetpaidOtherfeedetails",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                for (var i = 0; i < msg.d.length; i++) {
                                    $('#hiddenFeetype')[0].value = msg.d[i].Remark1;
                                    $('#hiddenbalancess')[0].value = msg.d[i].BalanceFee;
                                    $('#txtbalance')[0].value = msg.d[i].BalanceFee;
                                    checkCheckBox(1);
                                    //totalamount = parseFloat($('#tdprevious')[0].innerHTML == "" ? "0" :
                                    //$('#tdprevious')[0].innerHTML) + parseFloat(msg.d[i].PaidFee == "" ? "0" : msg.d[i].PaidFee);
                                    //$('#tdprevious')[0].innerHTML = totalamount;
                                    //if ($('#tdprevious')[0].innerHTML.indexOf('.') == -1)
                                    //$('#tdprevious')[0].innerHTML = totalamount + ".00";
                                }
                            }
                        }
                    }
                },
                error: function (msg) {
                }
            });
        }
        function validateDate(FromDate, FieldName) {
            if (FromDate != "") {
                var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
                if (filter.test(FromDate)) {
                }
                else {
                    jAlert('Please Enter valid date', 'Enter Valid Date', function (r) {
                        $(FieldName)[0].value = "";
                        $(FieldName).focus();
                    });
                }
            }
        }
        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:24,surname:'" + $('#txtapplicant')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $(control)[0].value = LTrim(RTrim(loc_array[5]));

                            fngetdataOnStudentCodeEnter();
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }


        function fngetReceiptNo(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/Getstudentforreceiptdetails",
                data: "{isCondition:7,surname:'" + $('#txtreceiptno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#txtreceiptno').autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $('#txtreceiptno')[0].value = LTrim(RTrim(loc_array[0]));

                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

        function fnGetExistingReceiptDetails() {
            debugger;
            var loc_array = $('#txtreceiptno')[0].value.split('|');
            $('#txtreceiptno')[0].value = loc_array[0];
            $.ajax({
                type: "POST",
                url: "OtherFee.aspx/GetExistingFeeEntryDetails",
                data: "{ReceiptNumber:'" + $('#txtreceiptno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#hiddenBatchID')[0].value = msg.d[0].BatchID;
                        AssignvalueTextBoxesReceiptDetails(msg);

                    }
                    else {
                        jAlert('Record not found or Student already exists.', 'Information Message', function (r) {
                            $('#txtreceiptno').focus();
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                        $('#txtreceiptno').focus();
                    });
                    return;
                }
            });
        }

        function AssignvalueTextBoxesReceiptDetails(msg) {
            debugger;
//            if ($('input[name="Chknewupdate"]:checked').val() == "2") {
//                // $('#txtfeepaid')[0].val('disable','disable');
//                $('#txtfeepaid').attr('disabled', 'disabled');
//            }
            
            $('#txtapplicant')[0].value = msg.d[0].StudentCode;
            $('#txtCurrency')[0].value = msg.d[0].AtktExamAttempt;
            $('#txtsurname')[0].value = msg.d[0].SurName;
            $('#txtname')[0].value = msg.d[0].Name;
            $('#txtfathername')[0].value = msg.d[0].FatherName;
            $('#txtgrnumber')[0].value = msg.d[0].GRNumber;
            $('#HiddenMobile')[0].value = msg.d[0].SelfMobile;
            $('#txtbatchno')[0].value = msg.d[0].BatchCode;
            $('#ddlclass').children('option').remove();
            $('#ddlclass').children('option').remove();
            $("#ddlclass").append("<option>" + (msg.d[0].BatchFor) + "</option>");
            $('#txtdivision')[0].value = msg.d[0].Division;

            if (msg.d[0].SrNo == "2") {
                $('#cheque').show();
                $('#cash').hide();
                $('#trcon').show();
                $('#tdcheque').show();
                $('#tddd').hide();
                $('#cc').hide();
                $('#tbbranch').show();
                $('#Spnmodethrough').hide();
                $('#txtnotecurrency').hide();
                $('#txtnotecurrency').hide();
                // $('#txtchequeno')[0].value = "";
                $('#txtchequeno').attr('maxlength', '6');
                $('#txtnotecurrency').hide();
                $('#rdcheque').prop('checked', 'checked');
                $('#txtchequeno')[0].value = msg.d[0].cheque;
                $('#txtbankname')[0].value = msg.d[0].BankName;
                $('#txtchequedate')[0].value = msg.d[0].ChequeDate;
                $('#txtbranch')[0].value = msg.d[0].BranchName;
            }
            if (msg.d[0].SrNo == "3") {
                $('#cheque').show();
                $('#cash').hide();
                $('#trcon').show();
                $('#txtnotecurrency').hide();
                $('#tdcheque').hide();
                $('#tddd').hide();
                $('#cc').show();
                $('#tbbranch').hide();
                $('#Radio1').prop('checked', 'checked');
                $('#Spnmodethrough').hide();
                $('#txtnotecurrency').hide();
                // $('#txtchequeno')[0].value = "";
                $('#txtchequeno').attr('maxlength', '16');
                $('#txtnotecurrency').hide();
                $('#txtchequeno')[0].value = msg.d[0].cheque;
                $('#txtbankname')[0].value = msg.d[0].BankName;
                $('#txtchequedate')[0].value = msg.d[0].ChequeDate;
                //$('#txtbranch')[0].value = msg.d[0].BranchName;
            }

            if (msg.d[0].SrNo == "4") {
                $('#cheque').show();
                $('#cash').hide();
                $('#trcon').show();
                $('#tdcheque').hide();
                $('#tddd').show();
                $('#cc').hide();
                $('#tbbranch').show();
                $('#spnbranch').show();
                $('#Spnmodethrough').hide();
                $('#txtnotecurrency').hide();
                // $('#txtchequeno')[0].value = "";
                $('#txtchequeno').attr('maxlength', '6');
                $('#txtnotecurrency').hide();
                $('#rddd').prop('checked', 'checked');
                $('#txtchequeno')[0].value = msg.d[0].cheque;
                $('#txtbankname')[0].value = msg.d[0].BankName;
                $('#txtchequedate')[0].value = msg.d[0].ChequeDate;
                $('#txtbranch')[0].value = msg.d[0].BranchName;
            }
            if (msg.d[0].SrNo == "5") {
                $('#cheque').show();
                $('#cash').hide();
                $('#trcon').show();
                $('#txtnotecurrency').hide();
                $('#tdcheque').hide();
                $('#tddd').hide();
                $('#cc').show();
                $('#tbbranch').hide();
                $('#spnbranch').hide();
                $('#Spnmodethrough').show();
                $('#rdcard').prop('checked', 'checked');
                // $('#txtchequeno')[0].value = "";
                $('#txtchequeno').attr('maxlength', '16');
                $('#txtnotecurrency').hide();
                $('#txtchequeno')[0].value = msg.d[0].cheque;
                $('#txtbankname')[0].value = msg.d[0].BankName;
                $('#txtchequedate')[0].value = msg.d[0].ChequeDate;
                //$('#txtbranch')[0].value = msg.d[0].BranchName;
            }

            $('#hiddenbalance')[0].value = msg.d[0].DiscountFee;
            $('#txtrollnumber')[0].value = msg.d[0].RollNumber;
            $('#txtfeepaid')[0].value = msg.d[0].PaidFeeNEW;
            $('#txtnetfee')[0].value = msg.d[0].PaidFee;
            $('#txtchequedate')[0].value = msg.d[0].ChequeDate;
            $('#txtchequeno')[0].value = msg.d[0].cheque;
            $('#txtbankname')[0].value = msg.d[0].BankName;
            $('#txtbranch')[0].value = msg.d[0].BranchName;
            $('#txtdate')[0].value = msg.d[0].CreatedDate;
              $('#hiddentxtconcessionamount')[0].value = msg.d[0].SingleMonthFee;
              $('#hiddenpaidfeee')[0].value = msg.d[0].PaidFeeNEW;

            $('#hiddenpenalty')[0].value = msg.d[0].Amount;
            if (parseFloat($('#hiddenpenalty')[0].value) == "") {
                $('#hiddenpenalty')[0].value = 0;
            }
            $('#hiddenFeetype')[0].value = msg.d[0].Remark1;
            fnGetAdditionalFees(1);

            $('#txttotalfee')[0].value = msg.d[0].PaidFee;
            
            if ($('#hiddenbalance')[0].value == "") {
                $('#hiddenbalance')[0].value = 0;
            }

            if ($('#txttotalfee')[0].value.indexOf('.') == -1) {
                $('#txttotalfee')[0].value = msg.d[0].PaidFee + ".00";

                //            $('#txtnetfee')[0].value=parseFloat($('#hiddenbalance')[0].value) + parseInt($('#txttotalfee')[0].value);    
            }
            fnGetpaidadditionalfeedetails();
            if (msg.d[0].SubCaste == 1) {
                jAlert('Cheque Bounce on this Receipt.', 'Information Message', function (r) {
                    OnRadioClick($('#rbtnew')[0]);
                });
            }
            else {
                if (msg.d[0].SingleMonthFee != 0) {
                    debugger;
                    $('#cheque').hide();
                    $('#trcon').show();
                    $('#txtnotecurrency').hide();
                    $('#Radio1').prop('checked', 'checked');
                    $('#rdcash').prop('checked', null);
                    $('#rdcheque').prop('checked', null);
                    $('#txtconcessionamount')[0].value = msg.d[0].SingleMonthFee;
                    $('#hiddentxtconcessionamount')[0].value = msg.d[0].SingleMonthFee;
                    
                    $('#txtconcessionarea')[0].value = msg.d[0].ObtainExam;
                   // $('#txtconcessionamount').focus();
                } 

              }
                $('#txtfeepaid').focus();
            $('#txtreceiptno').attr('disabled', 'disabled');
        }


        function OnRadioClick(ratio) {
            debugger;
            $('#table2 input:text').each(function (index) {
                var textbox = $(this)[0];
                if (textbox.alt == "")
                    textbox.value = "";
                else
                    textbox.value = "0.00";
            });
            $('#tdremarks').empty();
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            $('#txttotalfee')[0].value = "0.00";
            $('#txtfeepaid')[0].value = "0.00";
            $('#txtnetfee')[0].value = "0.00";
//            $('#txttotalfee')[0].value = "0.00";

            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').attr('disabled', null);
            $('#ListBox')[0].innerHTML = "";
            //            $('#tdprevious')[0].innerHTML = "0.00";

            $('#ddlclass').val("0");
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#txtreceiptno')[0].value = '000';
            if (ratio.value == "2") {
                $('#btnview').attr('disabled', null);
                $('#txtreceiptno').attr('readonly', null);
                $('#rbtexisting').prop('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                $('#btnDelete').attr('disabled', null);
                $('#tdremarks').empty();
                $('#txtreceiptno').focus();
            }
            else {
                $('#btnview').attr('disabled', 'disabled');
                $('#btnsubmit')[0].value = "Submit";
                $('#btnDelete').attr('disabled', 'disabled');
                $('#txtreceiptno').attr('readonly', 'readonly');
                $('#rbtnew').prop('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#txtdate')[0].value = fngetDate();
                $('#tdremarks').empty();
                $('#txtapplicant').attr('readonly', null);
                

            }
            $('#txtapplicant').attr('disabled', 'disabled');
          //  $('#txtfeepaid').attr('disabled', 'disabled');
        }
        function DeleteReceipt() {
            var username = '<%= Session["UserName"] %>'
            var Access = '<%= Session["Access"] %>';
            var alerts = "You don't Have Permission To Delete";
            if ((Access.toLowerCase() == "f" || Access.toLowerCase() == "m") && username.toLowerCase() == "admin") {
                jAlert('Do you want to Delete this Receipt Number', 'Confirm Message', function (r) {
                    PromptAlert();
                });
            }
            else {
                jAlert(alerts, 'Information Message', function (r) {
                    $('#btnDelete').attr('disabled', 'disabled');
                });
            }
        }
        function PromptAlert() {
            jConfirm('&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Are u sure,\nYou wants to delete this receipt', 'Prompt for deletion', function (r) {
                if (r) {
                    DeleteAdditionalFeeRecept();
                }
            });
        }
        function DeleteAdditionalFeeRecept() {
            var ListDetails =
            [
               $('#txtreceiptno')[0].value,
               $('#txtapplicant')[0].value,
               $('#txtgrnumber')[0].value,
               $('#hiddenBatchID')[0].value,
               $('#txtrollnumber')[0].value,
               $('#ddlclass option:selected').val(),
            ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax
            ({
                type: "POST",
                url: "OtherFee.aspx/DelAdditionalReceptCS",
                data: jsonText,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "null" && msg.d != null) {
                            switch (msg.d) {
                                case "100":
                                    jAlert('Additional Fee receipt Deleted.', 'Information Message', function (r) {
                                        OnRadioClick($('#rbtnew')[0]);
                                    });
                                    break;
                                case "150":
                                    jAlert('Additional Fee receipt Not Deleted.', 'Information Message', function (r) {
                                        $('#btnsubmit').attr('disabled', 'disabled');
                                    });
                                    break;
                            }
                        }
                    }
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function onBlurvalidation(obj) {
            obj.className = 'normalfld';
            if (obj.value == "") {
                if (obj.id == "txtreceiptno") {
                    jAlert('Please enter receipt no.', 'Information Message', function (r) {
                        $('#txtreceiptno').focus();
                    });
                    return
                }
                if (obj.id == "txtbatchno") {
                    jAlert('Please enter batch.', 'Information Message', function (r) {
                        $('#txtbatchno').focus();
                    });
                    return
                }
                if (obj.id == "txtfeepaid") {
                    jAlert('Please enter full amount.', 'Information Message', function (r) {
                        $('#txtfeepaid').focus();
                    });
                    return
                }
            }
        }
        function fninsertFormadmission() {
            debugger;
            if ($('#txtapplicant')[0].value == "") {
                jAlert('Please enter student code', 'Information Message', function (r) {
                    $('#txtapplicant').focus();
                });
                return;
            }
//            if ($('#txttotalfee')[0].value == "" || $('#txttotalfee')[0].value == "0.00") {
//                jAlert('Please select other type.', 'Information Message', function (r) {
//                    $('#txtfeepaid').focus();
//                });
//                return;
            //  }radiobutton1
//            if ($('input[name="radiobutton1"]:checked').val() != "3") {
//                if ($('input[name="Chknewupdate"]:checked').val() == "1") {
//                    if ($('#txtfeepaid')[0].value == "" || $('#txtfeepaid')[0].value == "0"
//             || $('#txtfeepaid')[0].value == "0.00" || $('#txtfeepaid')[0].value == "000") {
//                        jAlert('Please enter full amount.', 'Information Message', function (r) {
//                            $('#txtfeepaid').focus();
//                        });
//                        return;
//                    }
//                }

//                if (parseFloat($('#hiddenbalance')[0].value) != "0" && $('#hiddenbalance')[0].value != "") {
//                    if (parseFloat($('#txtnetfee')[0].value) != parseFloat($('#txtfeepaid')[0].value) && parseFloat($('#txtnetfee')[0].value) > "0") {
//                        jAlert('Please enter full amount.', 'Information Message', function (r) {
//                            $('#txtfeepaid')[0].value = 0.00;
//                            $('#txtfeepaid').focus();
//                        });
//                        return;
//                    }
//                } 
//            }
            var strfeetype = "";
            $('#ListBox input:checkbox').each(function () {
                if ($(this)[0].checked == true) {
                    if ($(this)[0].disabled == false) {
                        if (strfeetype == "")
                            strfeetype = $(this)[0].id.substr(($(this)[0].id.lastIndexOf('_') + 1));
                        else
                            strfeetype += "," + $(this)[0].id.substr(($(this)[0].id.lastIndexOf('_') + 1));
                    }
                }
            });
            if (strfeetype == "") {
                jAlert('Please select other type.', 'Information Message', function (r) {
                    $('#ListBox').focus();
                });
                return;
            }
//            if (parseFloat($('#txtnetfee')[0].value) != parseFloat($('#txtfeepaid')[0].value) && parseFloat($('#txtnetfee')[0].value) > "0") {
//                jAlert('Please enter full amount.', 'Information Message', function (r) {
//                    $('#txtfeepaid').focus();
//                });
//                return;
//            }
            $('#btnsubmit').attr('disabled', 'disabled');
            var ListDetails = [
               $('#txtapplicant')[0].value,
               $('#txtgrnumber')[0].value,
               $('#txtbatchno')[0].value,
               $('#txtrollnumber')[0].value,
               $('#txtfeepaid')[0].value, //4
               strfeetype, //5
               $('#txtchequedate')[0].value,
               $('#txtchequeno')[0].value,
              // $('#txtbankname')[0].value,
               $('#txtbankname option:selected').text(), //8
               $('#txtbranch')[0].value,
               $('#txtreceiptno')[0].value,
               $('#ddlclass option:selected').text(),
               $('#txtdivision')[0].value, //12
               $('#txtdate')[0].value,
               $('input[name="Chknewupdate"]:checked').val(),
               $('#hiddenID')[0].value,//15
               $('#hiddenbalance')[0].value,
               $('#txttotalfee')[0].value,
               $('#HiddenMobile')[0].value,//18
               $('#txtCurrency')[0].value,
               $('#hiddenbalancess')[0].value,
               $('#txtconcessionamount')[0].value,
               $('#txtconcessionarea')[0].value,//22
               $('input[name="radiobutton1"]:checked').val(),
               $('#txtbalance')[0].value
               
               
               ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "OtherFee.aspx/InsertupdateAdmissionForm",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                debugger;
                                switch ($('input[name=Chknewupdate]:checked').val()) {
                                    case "1":
                                        jAlert('Other fee details inserted.\n&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Receipt Number:' + msg.d, 'Information Message', function (r) {
                                            $('#txtreceiptno')[0].value = msg.d;
                                            //                                            $('#btnaddmobile').css('display', 'inline');
                                            //                                            $('#btnaddemail').css('display', 'inline');
                                            $('#btnview').attr('disabled', null);
                                            $('#btnsubmit').attr('disabled', 'disabled');
                                        });
                                        break;
                                    case "2":
                                        jAlert('Other fee details updated.', 'Information Message', function (r) {
                                            //                                            $('#btnaddmobile').css('display', 'inline');
                                            //                                            $('#btnaddemail').css('display', 'inline');
                                        });
                                        break;
                                    default:
                                        jAlert('Other fee details not updated.', 'Information Message', function (r) {

                                        });
                                        break;
                                }
                            }
                            else {
                                jAlert('Error occured, please restart the application.', 'Error Message', function (r) {
                                    $('#txtapplicant').focus();
                                });
                                return;

                            }
                        }
                        else {
                            jAlert('Error occured while inserting other fee details', 'Error Message', function (r) {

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
        }
        $.fn.focusNextInputField = function () {
            return this.each(function () {
                var fields = $(this).parents('form:eq(0),body').find('input', 'textarea');
                var index = fields.index(this);
                if (index > -1 && (index + 1) < fields.length) {
                    if (fields.eq(index + 1)[0].disabled == false)
                        fields.eq(index + 1).focus();
                    else {
                        if (fields.eq(index + 2)[0].disabled == false)
                            fields.eq(index + 2).focus();
                    }
                }
                return false;
            });
        }
//        function onblurCalculation(fld) {
//            debugger;
//            if ($('input[name="Chknewupdate"]:checked').val() == "1") {
//                var currentYear = '<%=Session["id"] %>';
//                //            fld.className = 'normalfld';
//                if (($('#txtfeepaid')[0].value) == "")
//                    $('#txtfeepaid')[0].value = "0.00";
//                if (currentYear == "100") {
//                    $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value) - parseFloat($('#txtfeepaid')[0].value);
//                    //            $('#txtnetfee')[0].value = parseFloat($('#hiddenpenalty')[0].value) + parseFloat($('#hiddenbalance')[0].value) + parseFloat($('#txttotalfee')[0].value);
//                    $('#txtnetfee')[0].value = parseFloat($('#hiddenpenalty')[0].value) + parseFloat($('#txttotalfee')[0].value);
//                }
//                else {
//                    //                $('#hiddenbalancess')[0].value = msg.d[i].PaidFee;
//                    //                $('#txtbalance')[0].value = msg.d[i].PaidFee;parseFloat($('#txtfeepaid')[0].value) <= parseFloat($('#hiddenbalancess')[0].value)
//                    if (parseFloat($('#txtfeepaid')[0].value) <= parseFloat($('#hiddenbalancess')[0].value)) {
//                        var Totalamount = parseFloat($('#txtconcessionamount')[0].value) + parseFloat($('#txtfeepaid')[0].value);
//                        $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value) - Totalamount;
//                    } else {
//                        jAlert('Please enter Valid amount.', 'Information Message', function (r) {
//                            $('#txtfeepaid')[0].value = 0.00;
//                            $('#txtfeepaid').focus();
//                            $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
//                        });
//                        return;

//                    }
//                }
//                if (fld.id == "txtfeepaid") {
//                }
//                else {
//                    var totalamount = 0;
//                    $('#txtbalance')[0].value = totalamount;
//                    if ($('#txtbalance')[0].value.indexOf('.') == -1)
//                    // $('#txtbalance')[0].value = totalamount + ".00";
//                        if (parseFloat($('#txtconcessionamount')[0].value) <= parseFloat($('#hiddenbalancess')[0].value ) || parseFloat($('#txtnetfee')[0].value) <= parseFloat($('#txtfeepaid')[0].value)) {
//                            var Totalamount = parseFloat($('#txtconcessionamount')[0].value) + parseFloat($('#txtfeepaid')[0].value);
//                            $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value) - Totalamount;
//                        } else {
//                            jAlert('Please enter Valid amount.', 'Information Message', function (r) {
//                                $('#txtfeepaid').focus();
//                            });
//                            return;

//                        }
//                   
//                  //  $('#txtconcessionamount')[0].value = parseFloat($('#txtfeepaid')[0].value);
//                  // $('#txtconcessionamount').focus();
//                }
//                //             if($('#hiddenbalance')[0].value > 0)
//                //                {
//                //                    
//                //                    var fee=parseInt($('#txttotalfee')[0].value) + parseFloat($('#hiddenbalance')[0].value);
//                //                    $('#txttotalfee')[0].value=fee;
//                //                }
//                //                else
//                //                {
//                //                    var fee=parseInt($('#txttotalfee')[0].value);
//                //                    $('#txttotalfee')[0].value=fee
//                //                }}
//                } else {
//                if ($('input[name="radiobutton1"]:checked').val() != "3") {
//                    if (parseFloat($('#txtfeepaid')[0].value) <= parseFloat($('#txtnetfee')[0].value)) {
//                        $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
//                        $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value) - parseFloat($('#txtfeepaid')[0].value);
//                    } else {
//                        jAlert('Please enter Valid amount.', 'Information Message', function (r) {
//                            $('#txtfeepaid')[0].value = 0.00;
//                            $('#txtfeepaid').focus();
//                            $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
//                        });
//                        return;

//                    }
//                } else {

//                    if ($('input[name="Chknewupdate"]:checked').val() == "1") {
//                        var Totalamount = parseFloat($('#txtconcessionamount')[0].value) + parseFloat($('#txtfeepaid')[0].value);
//                        if (Totalamount <= parseFloat($('#hiddenbalancess')[0].value)) {
//                            //$('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
//                            //  $('#txtfeepaid')[0].value = 0.00;
//                            $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value) - Totalamount;
//                        } else {
//                            jAlert('Please enter Valid amount.', 'Information Message', function (r) {
//                                //  $('#txtfeepaid')[0].value = 0.00;
//                                //  $('#txtconcessionamount').focus();
//                                $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
//                            });
//                            return;

//                        }
//                    } else {
//                        var Totalamount = parseFloat($('#hiddentxtconcessionamount')[0].value) + parseFloat($('#hiddenpaidfeee')[0].value) + parseFloat($('#hiddenbalancess')[0].value);
//                        var Totalamount1 = parseFloat($('#txtconcessionamount')[0].value) + parseFloat($('#txtfeepaid')[0].value);
//                        if (Totalamount1 <= Totalamount) {
//                            //$('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
//                            //  $('#txtfeepaid')[0].value = 0.00;
//                            $('#txtbalance')[0].value = Totalamount - Totalamount1;
//                        } else {
//                            jAlert('Please enter Valid amount.', 'Information Message', function (r) {
//                                //  $('#txtfeepaid')[0].value = 0.00;
//                                //  $('#txtconcessionamount').focus();
//                                $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
//                            });
//                            return;

//                        } 
//                    }
//                }
//              //  $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value) - parseFloat($('#txtfeepaid')[0].value); 
//            }
        //        }

        function onblurCalculation1(fld) {
            debugger;
            var currentYear = '<%=Session["id"] %>';
            //            fld.className = 'normalfld';
            if (($('#txtfeepaid')[0].value) == "")
                $('#txtfeepaid')[0].value = "0.00";
            if (currentYear == "100") {
                var Totalamount1 = parseFloat($('#txtconcessionamount')[0].value) + parseFloat($('#txtfeepaid')[0].value);
                if (Totalamount1 <= parseFloat($('#txtnetfee')[0].value)) {
                    $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value) - Totalamount1;

                    //            $('#txtnetfee')[0].value = parseFloat($('#hiddenpenalty')[0].value) + parseFloat($('#hiddenbalance')[0].value) + parseFloat($('#txttotalfee')[0].value);
                    $('#txtnetfee')[0].value = parseFloat($('#hiddenpenalty')[0].value) + parseFloat($('#txttotalfee')[0].value);
                } else {
                    jAlert('Please enter Valid amount.', 'Information Message', function (r) {
                        $('#txtconcessionamount')[0].value = 0.00;
                        $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
                    });
                    return;

                }
            } else {
                var Totalamount1 = parseFloat($('#txtconcessionamount')[0].value) + parseFloat($('#txtfeepaid')[0].value);
                if (Totalamount1 <= parseFloat($('#hiddenbalancess')[0].value)) {
                    $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value) - Totalamount1;

                    //            $('#txtnetfee')[0].value = parseFloat($('#hiddenpenalty')[0].value) + parseFloat($('#hiddenbalance')[0].value) + parseFloat($('#txttotalfee')[0].value);
                    // $('#txtnetfee')[0].value = parseFloat($('#hiddenpenalty')[0].value) + parseFloat($('#txttotalfee')[0].value);
                } else {
                    jAlert('Please enter Valid amount.', 'Information Message', function (r) {
                        $('#txtconcessionamount')[0].value = 0.00;
                        $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
                    });
                    return;

                }
            }
        }
        function onblurCalculation(fld) {
            debugger;
            if ($('input[name="Chknewupdate"]:checked').val() == "1") {
                var currentYear = '<%=Session["id"] %>';
                //            fld.className = 'normalfld';
                if (($('#txtfeepaid')[0].value) == "")
                    $('#txtfeepaid')[0].value = "0.00";
                if (currentYear == "100") {
                    var Totalamount1 = parseFloat($('#txtconcessionamount')[0].value) + parseFloat($('#txtfeepaid')[0].value);
                    if (Totalamount1 <= parseFloat($('#txtnetfee')[0].value)) {
                        $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value) - Totalamount1;

                        //            $('#txtnetfee')[0].value = parseFloat($('#hiddenpenalty')[0].value) + parseFloat($('#hiddenbalance')[0].value) + parseFloat($('#txttotalfee')[0].value);
                        $('#txtnetfee')[0].value = parseFloat($('#hiddenpenalty')[0].value) + parseFloat($('#txttotalfee')[0].value);
                    } else {
                        jAlert('Please enter Valid amount.', 'Information Message', function (r) {
                            $('#txtfeepaid')[0].value = 0.00;
                         //   $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
                            $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value);
                        });
                        return;

                    }
                }
                else {
                    //                $('#hiddenbalancess')[0].value = msg.d[i].PaidFee;
                    //                $('#txtbalance')[0].value = msg.d[i].PaidFee;parseFloat($('#txtfeepaid')[0].value) <= parseFloat($('#hiddenbalancess')[0].value)
                  //  if (parseFloat($('#txtfeepaid')[0].value) <= parseFloat($('#hiddenbalancess')[0].value)) {
                    if (parseFloat($('#txtfeepaid')[0].value) <= parseFloat($('#txtnetfee')[0].value) ) {
                        var Totalamount = parseFloat($('#txtconcessionamount')[0].value) + parseFloat($('#txtfeepaid')[0].value);
                       // $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value) - Totalamount;
                        $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value) - Totalamount1;
                    } else {
                        jAlert('Please enter Valid amount.', 'Information Message', function (r) {
                            $('#txtfeepaid')[0].value = 0.00;
                            $('#txtfeepaid').focus();
                           // $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
                            $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value);
                        });
                        return;

                    }
                }
                if (fld.id == "txtfeepaid") {
                }
                else {
                    var totalamount = 0;
                    $('#txtbalance')[0].value = totalamount;
                    if ($('#txtbalance')[0].value.indexOf('.') == -1)
                    // $('#txtbalance')[0].value = totalamount + ".00";
                        if (parseFloat($('#txtconcessionamount')[0].value) <= parseFloat($('#hiddenbalancess')[0].value) || parseFloat($('#txtnetfee')[0].value) <= parseFloat($('#txtfeepaid')[0].value)) {
                            var Totalamount = parseFloat($('#txtconcessionamount')[0].value) + parseFloat($('#txtfeepaid')[0].value);
                          //  $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value) - Totalamount;
                            $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value) - Totalamount1;
                        } else {
                            jAlert('Please enter Valid amount.', 'Information Message', function (r) {
                                $('#txtfeepaid').focus();
                            });
                            return;

                        }

                    //  $('#txtconcessionamount')[0].value = parseFloat($('#txtfeepaid')[0].value);
                    // $('#txtconcessionamount').focus();
                }
                //             if($('#hiddenbalance')[0].value > 0)
                //                {
                //                    
                //                    var fee=parseInt($('#txttotalfee')[0].value) + parseFloat($('#hiddenbalance')[0].value);
                //                    $('#txttotalfee')[0].value=fee;
                //                }
                //                else
                //                {
                //                    var fee=parseInt($('#txttotalfee')[0].value);
                //                    $('#txttotalfee')[0].value=fee
                //                }}
            } else {
                if ($('input[name="radiobutton1"]:checked').val() != "3") {
                    if (parseFloat($('#txtfeepaid')[0].value) <= parseFloat($('#txtnetfee')[0].value)) {
                        $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
                        $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value) - parseFloat($('#txtfeepaid')[0].value);
                    } else {
                        jAlert('Please enter Valid amount.', 'Information Message', function (r) {
                            $('#txtfeepaid')[0].value = 0.00;
                            $('#txtfeepaid').focus();
                           // $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
                            $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value);
                        });
                        return;

                    }
                } else {

                    if ($('input[name="Chknewupdate"]:checked').val() == "1") {
                        var Totalamount = parseFloat($('#txtconcessionamount')[0].value) + parseFloat($('#txtfeepaid')[0].value);
                        if (Totalamount <= parseFloat($('#hiddenbalancess')[0].value)) {
                            //$('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
                            //  $('#txtfeepaid')[0].value = 0.00;
                            //   $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value) - Totalamount;
                            $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value) - Totalamount1;
                        } else {
                            jAlert('Please enter Valid amount.', 'Information Message', function (r) {
                                //  $('#txtfeepaid')[0].value = 0.00;
                                //  $('#txtconcessionamount').focus();
                               // $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
                                $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value);
                            });
                            return;

                        }
                    } else {
                        var Totalamount = parseFloat($('#hiddentxtconcessionamount')[0].value) + parseFloat($('#hiddenpaidfeee')[0].value) + parseFloat($('#hiddenbalancess')[0].value);
                        var Totalamount1 = parseFloat($('#txtconcessionamount')[0].value) + parseFloat($('#txtfeepaid')[0].value);
                        if (Totalamount1 <= Totalamount) {
                            //$('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
                            //  $('#txtfeepaid')[0].value = 0.00;
                            $('#txtbalance')[0].value = Totalamount - Totalamount1;
                        } else {
                            jAlert('Please enter Valid amount.', 'Information Message', function (r) {
                                //  $('#txtfeepaid')[0].value = 0.00;
                                //  $('#txtconcessionamount').focus();
                               // $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value);
                                $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value);
                            });
                            return;

                        }
                    }
                }
                //  $('#txtbalance')[0].value = parseFloat($('#hiddenbalancess')[0].value) - parseFloat($('#txtfeepaid')[0].value); 
            }
        }
        function fnGetAdditionalFees(intEntry) {
            $('#ListBox')[0].innerHTML = "";
            $('#hiddenamount')[0].value = "0.00";
            //            $('#tdprevious')[0].innerHTML = "0.00";
            $('#txttotalfee')[0].value = "0.00";
            var tds = "";
            $.ajax({
                type: "POST",
                url: "OtherFee.aspx/GetOtherFees",
                data: "{Batchcode:'" + $('#txtbatchno')[0].value + "',Classname:'" + $('#ddlclass option:selected').val() + "',radio:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length == 0) {
                        jAlert('Please create other fee master.', 'Information Message', function (r) {
                            OnRadioClick('rbtnew');
                        });
                        return;
                    }
                    else {
                        tds = "<table  style='width:100%;'>";
                        for (var i = 0; i < msg.d.length; i++) {
                            if ($('input[name="Chknewupdate"]:checked').val()=='1') {
                                tds += "<tr class='odd'>";
                                tds += "<td style='width:2%;'><input  type='checkbox' id=chk_" + msg.d[i].ID + " class='ranjeet'  onclick='fnclickcheckbox(" + msg.d[i].ID + "," + msg.d[i].Remark2 + ",this);'/></td>";
                                tds += "<td><a id='g24' href='#'>" + msg.d[i].Remark1 + "-" + msg.d[i].Remark2 + "</a> </td>";
                                $('#hiddenamount')[0].value = parseInt($('#hiddenamount')[0].value) + parseInt(msg.d[i].Remark2);
                            } else {
                                tds += "<tr class='odd'>";
                                tds += "<td style='width:2%;'><input  type='checkbox' id=chk_" + msg.d[i].ID + " class='ranjeet' disabled='disabled' onclick='fnclickcheckbox(" + msg.d[i].ID + "," + msg.d[i].Remark2 + ",this);'/></td>";
                                tds += "<td><a id='g24' href='#'>" + msg.d[i].Remark1 + "-" + msg.d[i].Remark2 + "</a> </td>";
                                $('#hiddenamount')[0].value = parseInt($('#hiddenamount')[0].value) + parseInt(msg.d[i].Remark2);
                            }
                            
                        }
                        tds += "</table>"
                        $('#ListBox').append(tds);
                        if (intEntry == 1)
                            checkCheckBox(0);
                    }
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                }
            });
        }
        function checkCheckBox(isdisabled_ischecked) {
            debugger;
            if ($('#hiddenFeetype')[0].value != "") {
                var array = $('#hiddenFeetype')[0].value.split(",");
                if (array.length > 0) {
                    $('#ListBox input:checkbox').each(function () {
                        var checkbox = $(this)[0];
                        var ID = checkbox.id.substr(4, (checkbox.id.length - 4))
                        for (var z = 0; z < array.length; z++) {

                            if (ID == array[z]) {
                                debugger;

                                if ($('input[name="Chknewupdate"]:checked').val() == "1") {
                                    debugger;
                                    checkbox.checked = true;
                                    if (isdisabled_ischecked == 1) {
                                        checkbox.disabled = true;
                                    }
                                }
                                if (ID == array[z]) {
                                    if ($('input[name="Chknewupdate"]:checked').val() == "2") {
                                        checkbox.checked = true;
                                        if (isdisabled_ischecked >= 0) {
                                            checkbox.disabled = false;
                                        }
                                    }
                                    //checkbox.disabled = true;
                                }
                                break;
                            }
                        }
                    });
                }
            }
        }

       
      
        function fnclickcheckbox(id, price, control) {
            debugger;
            var totalamount = 0;
            var currentYear = '<%=Session["id"] %>';
            if (control.checked) {
                totalamount = parseFloat($('#txttotalfee')[0].value == "" ? "0" : $('#txttotalfee')[0].value) +
                parseFloat(price == "" ? "0" : price);


                if ($('input[name="Chknewupdate"]:checked').val() == "1") {

//                    if ($('#chk_1').is(':checked')) {
//                        $('#chk_1').prop('disabled', false);
//                        $('#chk_2').prop('disabled', true);
//                        $('#chk_3').prop('disabled', true);
//                        $('#chk_4').prop('disabled', true);
//                    }

                    $('#chk_1').change(function () {
                        $('#chk_1').prop('disabled', false);
                        $('#chk_2').prop('disabled', true);
                        $('#chk_3').prop('disabled', true);
                        $('#chk_4').prop('disabled', true);
                    });
                    $('#chk_2').change(function () {
                        $('#chk_1').prop('disabled', true);
                        $('#chk_2').prop('disabled', false);
                        $('#chk_3').prop('disabled', true);
                        $('#chk_4').prop('disabled', true);
                    });
//                    if ($('#chk_2').is(':checked')) {
//                        $('#chk_1').prop('disabled', true);
//                        $('#chk_2').prop('disabled', false);
//                        $('#chk_3').prop('disabled', true);
//                        $('#chk_4').prop('disabled', true);
//                    }
//                    if ($('#chk_3').is(':checked')) {
//                        $('#chk_1').prop('disabled', true);
//                        $('#chk_2').prop('disabled', true);
//                        $('#chk_3').prop('disabled', false);
//                        $('#chk_4').prop('disabled', true);
//                    }
                    $('#chk_3').change(function () {
                        $('#chk_1').prop('disabled', true);
                        $('#chk_2').prop('disabled', true);
                        $('#chk_3').prop('disabled', false);
                        $('#chk_4').prop('disabled', true);
                    });
//                    if ($('#chk_4').is(':checked')) {
//                        $('#chk_1').prop('disabled', true);
//                        $('#chk_2').prop('disabled', true);
//                        $('#chk_3').prop('disabled', true);
//                        $('#chk_4').prop('disabled', false);
//                    }
                    $('#chk_4').change(function () {
                        $('#chk_1').prop('disabled', true);
                        $('#chk_2').prop('disabled', true);
                        $('#chk_3').prop('disabled', true);
                        $('#chk_4').prop('disabled', false);
                    });
                }


                        
                   
               
               

            }
            else {
                debugger;
                if ($('input[name="Chknewupdate"]:checked').val() == "1") {
                    $('#chk_1').prop('disabled', false);
                    $('#chk_2').prop('disabled', false);
                    $('#chk_3').prop('disabled', false);
                    $('#chk_4').prop('disabled', false);
                }
                totalamount = parseFloat($('#txttotalfee')[0].value == "" ? "0" : $('#txttotalfee')[0].value) -
                parseFloat(price == "" ? "0" : price);
            }

            $('#txttotalfee')[0].value = totalamount;
            if ($('#txttotalfee')[0].value.indexOf('.') == -1) {
                $('#txttotalfee')[0].value = totalamount + ".00";
            }
           if ($('input[name=Chknewupdate]:checked').val()=="1")
               $('#txtnetfee')[0].value = parseFloat($('#hiddenpenalty')[0].value) + parseFloat($('#hiddenbalance')[0].value) + parseInt($('#txttotalfee')[0].value);
           else
               $('#txtnetfee')[0].value = parseFloat($('#hiddenpenalty')[0].value) + parseInt($('#txttotalfee')[0].value);
           if (currentYear == "90") {
               //  $('#txtfeepaid')[0].value = parseFloat($('#hiddenbalancess')[0].value);
               $('#txtfeepaid')[0].value = parseFloat($('#hiddenpenalty')[0].value) + parseFloat($('#hiddenbalance')[0].value) + parseInt($('#txttotalfee')[0].value);

              // $('#txtfeepaid')[0].value = parseFloat($('#hiddenbalancess')[0].value);
           } else {
//               $('#txtfeepaid')[0].value = $('#hiddenbalancess')[0].value;
//               $('#txtbalance')[0].value = $('#hiddenbalancess')[0].value;

               //$('#txtfeepaid')[0].value = "0.00";

               $('#txtfeepaid')[0].value = totalamount + ".00";
               $('#txtbalance')[0].value = totalamount - $('#txtfeepaid')[0].value + ".00";
           }
          
           // $('#txtfeepaid').prop('disabled', 'disabled');
           // $('#txtfeepaid').focus();

        }
        function ShowmodaldialogueBox() {
            var strfeetype = "";
            $('#ListBox input:checkbox').each(function () {
                if ($(this)[0].checked == true)
                    if ($(this)[0].disabled == false) {
                        if (strfeetype == "")
                            strfeetype = $(this)[0].id.substr(($(this)[0].id.lastIndexOf('_') + 1));
                        else
                            strfeetype += "," + $(this)[0].id.substr(($(this)[0].id.lastIndexOf('_') + 1));
                    }
            });
            $.ajax({
                type: "POST",
                url: "OtherFee.aspx/ViewFile",
                data: "{ReceiptNo:'" + $('#txtreceiptno')[0].value + "',strfeetype:'" + strfeetype + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../Entry/ReceiptViewer.aspx?FileName=otherfeereceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                    $('#btnmoti').attr('disabled', null);
                    $('#btnmoti').focus();
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function fnGetPage() {
            myfunction($("#myfancy"));
        }
        function fnGetMailPage() {
            myfunction($("#myfancymail"));
        }
        function myfunction(me) {
            // $(me)[0].click();
            $(me).fancybox({
                'autoScale': false,
                'width': '1000',
                'transitionIn': 'elastic',
                'transitionOut': 'elastic',
                'speedIn': 500,
                'speedOut': 300,
                'autoDimensions': true,
                'centerOnScroll': true // remove the trailing comma!!
            }).click();
        }

        function addmobile(tableID, isCheck) {
            try {
                debugger;
                var phn = $('#HiddenMobile')[0].value;

                if (phn == "" || phn == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "AllFeeEntry.aspx/addTOSessionMobile",
                        data: "{data:'" + phn + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100")
                                jAlert('PLEASE SELECT VALID Phone', 'ERROR MESSAGE', function (r) {
                                });
                            else
                                fnGetPage();
                        },
                        error: function () {
                            debugger;
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                }

            } catch (e) {
                alert(e);
            }
        }
        function addemail(tableID, isCheck) {
            try {
                var email = "";
                email = LTrim(RTrim(email));
                if (email == "" || email == "0") {
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    $.ajax({
                        type: "POST",
                        url: "AllFeeEntry.aspx/addTOSession",
                        data: "{data:'" + email + "'}", //"{batchid:'" + $('#hiddenBatchID')[0].value + "',semester:'" + $('#ddlsemester option:selected').val() + "'}",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg.d[0] == "100") {
                                jAlert('PLEASE SELECT VALID EMAIL', 'ERROR MESSAGE', function (r) {
                                });
                            }
                            else
                                fnGetMailPage();
                        },
                        error: function () {
                            jAlert('Loading Error', 'Error Message', function (r) {
                            });
                        }
                    });
                }

            } catch (e) {
                alert(e);
            }
        }

//        function fnradiopayment1(rate) {
//            debugger;
//            if (rate.value == "3") {
//               // $('#cheque').hide();
//                $('#trcon').show();
//              //  $('#txtnotecurrency').hide();
//               // $('#txtconcessionamount').focus();
//              //  $('#txtconcessionamount')[0].value = parseFloat($('#txtfeepaid')[0].value);
//               // $('#txtfeepaid')[0].value = 0.00;
//            }
//            else {
//                $('#trcon').show();
//              //  $('#cheque').hide();
//                //$('#cheque').show();
//              //  $('#trcon').hide();
//              //  $('#txtnotecurrency').hide();
//            }
//        }
        function fnradiopayment(ratio) {
            debugger;
            if (ratio.value == "1") {
                $('#cheque').hide();
                $('#cash').show();
                $('#txtnotecurrency').show();
                $('#trcon').show();
                $('#tdcheque').hide();
                $('#tddd').hide();
                $('#cc').hide();
                $('#tbbranch').hide();
                $('#txtchequeno').attr('maxlength', '6');
            }
//            else if (ratio.value == "3") {
//                $('#cheque').show();
//                $('#cash').hide();
//                $('#trcon').show();
//                $('#txtnotecurrency').hide();
//                $('#tdcheque').hide();
//                $('#tddd').hide();
//                $('#cc').show();
//                $('#tbbranch').hide();
//                $('#txtchequeno').attr('maxlength', '16');
//            }
            else if (ratio.value == "2") {
                $('#cheque').show();
                $('#cash').hide();
                $('#trcon').show();
                $('#tdcheque').show();
                $('#tddd').hide();
                $('#cc').hide();
                $('#tbbranch').show();
                $('#spnbranch').show();
                $('#Spnmodethrough').hide();
                $('#txtnotecurrency').hide();
                $('#txtchequeno').attr('maxlength', '6');
            }
            else if (ratio.value == "5") {
                $('#cheque').show();
                $('#cash').hide();
                $('#trcon').show();
                $('#txtnotecurrency').hide();
                $('#tdcheque').hide();
                $('#spnbranch').hide();
                $('#Spnmodethrough').show();
                $('#tddd').hide();
                $('#cc').show();
                $('#tbbranch').show();
                $('#txtchequeno').attr('maxlength', '16');
            }
            else if (ratio.value == "4") {
                $('#cheque').show();
                $('#cash').hide();
                $('#trcon').show();
                $('#tdcheque').hide();
                $('#tddd').show();
                $('#cc').hide();
                $('#tbbranch').show();
                $('#spnbranch').show();
                $('#Spnmodethrough').hide();
                $('#txtnotecurrency').hide();
                $('#txtchequeno').attr('maxlength', '6');
            }
        }


        function fnGetBankName() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "OtherFee.aspx/getbankname",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    //                    $("#ddlstaandard").empty();
                    //                   $("#ddlstaandard").append("<option value='0'>--STANDARD--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#txtbankname").append("<option value='" + obj.bankname + "'>" + obj.bankname + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }
        function chalnikal() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "AllFeeEntry.aspx/getsee",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "") {
                        //jAlert('Record Not Found', 'ERROR MESSAGE', function (r) {
                        //});
                        location.reload("AllFeeEntry.aspx");
                    }
                    else {
                        debugger;
                        location.href = msg.d;
                    }
                }

            });
        }
 
    </script>

    <input type="hidden" id="hiddenpaidfeee" enableviewstate="true" />    
    <input type="hidden" id="hiddentxtconcessionamount" enableviewstate="true" />  
    <input type="hidden" id="hiddenbalancess" enableviewstate="true" />    
    <input type="hidden" id="HiddenMobile" enableviewstate="true" />                   
    <input type="hidden" id="hiddenisbounce" enableviewstate="true" />
    <input type="hidden" id="hiddenbalance" enableviewstate="true" />
    <input type="hidden" id="hiddenfee" enableviewstate="true" />
    <input type="hidden" id="hiddeninsert" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenClass" enableviewstate="true" />
    <input type="hidden" id="hiddenamount" enableviewstate="true" />
    <input type="hidden" id="hiddenpenalty" enableviewstate="true" />
    <input type="hidden" id="hiddenFeetype" enableviewstate="true" />
    <input type="hidden" id="hiddenID" enableviewstate="true" />
    <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a>
        <a  id="myfancymail"
            style="display: none;" href="../Email/Single_MAIL.aspx">
        </a>
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Fee Collection >> <b>Other Fee</b> </span>--%>
    <div  class="header" style="padding-left: 0%; height: 30px; display:none;">
    <center>
        <table style=" font-size: 16px;" align="center">
            <tr>
                <td id="g6"> <%--style="display: none;"--%>
                    <a href="AllFeeEntry.aspx">
                        <input type="radio" value="9" id="rbtmonth" class="inputRadio"
                            name="menu" onclick="window.open('AllFeeEntry.aspx','_self');" />&nbsp;&nbsp;FEE</a>&nbsp;&nbsp;&nbsp;&nbsp;
                </td>
                 <td id="g7" style="display: none;">
                    <a href="computerfeeentry.aspx">
                        <input type="radio" value="3" id="rbtcomputer"  class="inputRadio"
                            name="menu" onclick="window.open('computerfeeentry.aspx','_self');" />&nbsp;&nbsp;COMPUTER</a>&nbsp;&nbsp;
                </td>
                <td id="g9"> <%--style="display: none;"--%>
                    <a href="AdditionalFee.aspx">
                        <input type="radio" value="7" id="rbtadditional" class="inputRadio" name="menu" onclick="window.open('AdditionalFee.aspx','_self');" />&nbsp;&nbsp;MISCELLANEOUS</a>&nbsp;&nbsp;&nbsp;&nbsp;
                </td>
                <td id="g10"> <%--style="display: none;"--%>
                    <a href="OtherFee.aspx">
                        <input type="radio" value="14" id="rbtother"  checked="checked" class="inputRadio" name="menu" onclick="window.open('OtherFee.aspx','_self');" />&nbsp;&nbsp;OTHER</a>&nbsp;&nbsp;
                </td>
                <td id="g12" style="display: none;">
                    <a href="BookFee.aspx">
                        <input type="radio" value="6" id="rbtbook" class="inputRadio" name="menu" onclick="window.open('BookFee.aspx','_self');" />&nbsp;&nbsp;BOOK</a>&nbsp;&nbsp;
                </td>
                <td id="g13" style="display: none;" >
                    <a href="UniformFee.aspx">
                        <input type="radio" value="5" id="rbtuniform" class="inputRadio" name="menu" onclick="window.open('UniformFee.aspx','_self');" />&nbsp;&nbsp;UNIFORM</a>&nbsp;&nbsp;
                </td>
                <td id="g15" style="display: none;" >
                    <a href="BusFee.aspx">
                        <input type="radio" value="11" id="rbtbus" class="inputRadio" name="menu" onclick="window.open('BusFee.aspx','_self');" />&nbsp;&nbsp;BUS</a>&nbsp;&nbsp;
                </td>
                <td id="g16" style="display: none;">
                    <a href="DanceEntry.aspx">
                        <input type="radio" value="10" id="rbtdance" class="inputRadio" name="menu" onclick="window.open('DanceEntry.aspx','_self');" />&nbsp;&nbsp; DAY BOARDING</a>
                </td>
            </tr>
        </table></center>
    </div>
    <div class="header" style=" color: white;padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;UPDATE
                </center>
    </div>
    <div class="form">
        <table id="table2" class="data-table" style="width: 100%">
            <tr>
                <td colspan="5" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right">
                    Date&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtdate" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td align="left" colspan="4" rowspan="2">
                    <div  style="font-weight: bold; width:80%; font-size: 12px; text-align: center;">
                      <%--  Enter student id for existing student details in applicant textbox.</div>--%>
                     <%--<span style="font-size:medium;"> Enter</span> <span style="color:Green; font-size:medium;"> Student Code </span>   <span style="font-size:medium;"> for </span><span style="color:blue; font-size:medium;"> Existing Student Details </span><span style="font-size:medium;"> in </span> <span style="color:Red; font-size:medium;"> Applicant Textbox </span></div>--%>
              <span style="font-size:medium;"> Put</span> <span style="color:Green; font-size:medium;"> Student Code </span><span style="font-size:medium;"> in </span> <span style="color:Red; font-size:medium;"> Applicant Textbox </span></div>
                </td>
            </tr>
            <tr>
                <td align="right" class="col-sm-2">
                    Receipt No&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtreceiptno" style="width: 145px;" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        class="form-control input-sm" readonly="readonly" value="000" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right">
                    Applicant&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtapplicant" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
               
                <td style="width: 338px" align="right">
                    <input id="txtname" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 200px;" class="form-control input-sm"
                        background-color: #FFFFCC;" disabled="disabled" onclick="return Text40_onclick()" />
                </td>
                 <td align="right" >
                    <input id="txtsurname" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 200px;" class="form-control input-sm"
                        background-color: #FFFFCC;" disabled="disabled" />
                </td>
                <td align="right">
                    <input id="txtfathername" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 200px;" class="form-control input-sm"
                        background-color: #FFFFCC;" disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right">
                    &nbsp;Batch&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtbatchno" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        disabled="disabled">
                </td>
               
                <td style="width: 270px" align="right" class="col-sm-2">
                  Student Name&nbsp;&nbsp;
                </td>
                 <td style="width: 270px" align="right" class="col-sm-2">
                    SurName&nbsp;&nbsp;
                </td>
                <td style="width: 270px" align="right" class="col-sm-2">
                    Father Name&nbsp;&nbsp;
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right">
                    Standard&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <select id="ddlclass" style="width: 145px;" disabled="disabled" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                   <span> Division&nbsp;<span style="display: inline-block;">
                    <input id="txtdivision" style="width: 145px;" onfocus="DoFocus(this);" class="form-control input-sm" maxlength="1"
                        disabled="disabled" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 253px">
                   <span> GR No&nbsp;<span style="display: inline-block;">
                    <input id="txtgrnumber" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        disabled="disabled" style="background-color: #FFFFCC;" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                   <span> Roll No&nbsp;<span style="display: inline-block;">
                    <input id="txtrollnumber" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        disabled="disabled" /></span></span>
                </td>
            </tr>
            <tr>
                <td colspan="5" class="header" style="background-color: #D6E5F5; color: Navy; text-align: center;
                    font-weight: bold">
                    Other Fee Types
                </td>
            </tr>
            <tr>
                <td colspan="5" id="tdadditional">
                    <div id="ListBox" class="col-sm-2">
                    </div>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right">
                    Total Fee&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txttotalfee" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" style="width: 145px;"
                        alt="int" disabled="disabled" onkeydown="fnNumericvalidation(this);" />
                </td>
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <td class="col-sm-2" align="right" style="width: 270px;display:none; "><%--display:none;--%> 
                    <span>Net Fee&nbsp;<span style="display: inline-block; ">
                    <input id="txtnetfee" onfocus="DoFocus(this);" onblur="onblurCalculation(this);" style="width: 145px;"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" disabled="disabled" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px;display:none; "><%--display:none;--%>
                    <span>Fee Paid&nbsp;<span style="display: inline-block; ">
                    <input id="txtfeepaid" onfocus="DoFocus(this);" onblur="onblurCalculation(this);" style="width: 145px;"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" value="0.00" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px;display:none;"><%--display:none;--%>
                    <span>Balance Fee&nbsp;<span style="display: inline-block; ">
                    <input id="txtbalance" onfocus="DoFocus(this);" onblur="DoColulationBlur(this);" style="width: 145px;"
                        class="form-control input-sm" disabled="disabled" value="0.00" style="background-color: #FFFFCC;"
                        onkeydown="fnNumericvalidation(this);" /></span></span>
                </td>

              
           



        
            </tr>
            <tr>
  
           
                  <td  colspan=5;  style="text-align: center; padding-left: 100px;">
                        <input type="radio" id="rdcash" value="1" name="radiobutton1" onclick="fnradiopayment(this)"
                            checked />CASH&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                          
                            <input type="radio" id="rdcheque"
                                value="2" name="radiobutton1" onclick="fnradiopayment(this)" />CHEQUE/DD&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
              <span style="display:none;"><input type="radio" id="Radio1" value="3" name="radiobutton1" onclick="fnradiopayment(this)"/>
              ONLINE&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
              
                          <span style="display:none;">  <input type="radio" id="rddd"  value="4" name="radiobutton1" onclick="fnradiopayment(this)" />
                                DD &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>

             <%-- <input type="radio" id="rdcard" value="5" name="radiobutton1" onclick="fnradiopayment(this)"/>--%>
             <%-- UPI--%>
         <%--    </td>   <td class="col-sm-2" align="right" style="width: 270px">--%>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   <input style=" display:none;" type="checkbox" id="chkdiscount" value="1" name="radiobutton2" onclick="EnableDisableTextBox(this)"/><span><%--CONCESSION--%>&nbsp;<span style="display: inline-block;">
                         <%--  <input id="Text1" onfocus="DoFocus(this);" onblur="onblurCalculation(this);" style="width: 145px;"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" value="0.00" disabled="disabled" />--%>
                    </span></span>
                </td>
            
            </td>
            </tr>
           <%-- <tr>--%>
       
                 <tr id="cheque" style="display:none;">
                <td id="tdcheque" class="col-sm-2" align="right" style="width: 15%">
                    Cheque No&nbsp;&nbsp;
                </td>
                <td id="tddd" class="col-sm-2" align="right" style="width: 15%">
                    DD No&nbsp;&nbsp;
                </td>
                 <td id="cc" class="col-sm-2" align="right" style="width: 15%">
                    Reference No&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtchequeno" style="width: 145px;" onfocus="DoFocus(this);" maxlength="6"
                        onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span> Date&nbsp;<span style="display: inline-block;">
                        <input id="txtchequedate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                            style="width: 145px;" onkeydown="fnNumericvalidation(this);" maxlength="6" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Bank&nbsp;<span style="display: inline-block;">
                     <select id="txtbankname" style="width: 145px;" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>

                      <%--  <input id="txtbankname" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" />--%>
                            </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px" id="tdbranch">
                    <span id="spnbranch">Branch</span> <span id="Spnmodethrough">Mode Through</span>&nbsp;<span style="display: inline-block;">
                        <input id="txtbranch" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" />
                    </span>
                </td>
            </tr>
            
              <tr id="txtnotecurrency" style="display:none;">
                    <td class="col-sm-2" align="right" style="width: 18%">
                      Note Details
                    </td>
                    <td style="width: 275px;" align="left" colspan="2">
                        <textarea id="txtCurrency" style="width: 300" class="form-control input-sm"></textarea>
                    </td>
                    </tr>
                      <tr id="trcon">
                 <td class="col-sm-2" align="right" style="width: 270px; display:none;">
                    Concession Amount&nbsp;</td>
                    <td style="display:none;">
                    <input id="txtconcessionamount" onfocus="DoFocus(this);"  onblur="onblurCalculation1(this);" style="width: 145px;"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" value="0.00" disabled="disabled" />
                
                </td>
               
                    <td class="col-sm-2" align="right" style="width: 18%;display:none;">
                       Concession
                    </td>
                    <td style="width: 275px;display:none;"" align="left" colspan="2">
                        <textarea id="txtconcessionarea" style="width: 300" class="form-control input-sm" disabled="disabled"></textarea>
                    </td>
              </tr>
            <tr>
                <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertFormadmission();" />
                    <input class="button" id="btnview" value="Print" type="button" onclick="ShowmodaldialogueBox();"
                        disabled="disabled" style="width: 130px;" />
                          <input class="fa fa-whatsapp btn btn-success" id="btnmoti" value=" &#xf232; Send Whatsapp" type="button" onclick="chalnikal();"
                      disabled="disabled" style="font-size:18px;"/> 
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="window.location='../Entry/OtherFee.aspx'" />
                    <%--<input class="button" id="btnDelete" value="Delete" type="button" onclick="DeleteReceipt();"
                        disabled="disabled" />--%>
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('AttendenceTable',1);" />
                </td>
                <td>&nbsp;&nbsp;
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('AttendenceTable',1);" />
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
