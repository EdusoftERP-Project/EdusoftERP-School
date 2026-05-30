<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="UniformFee.aspx.cs" Inherits="Entry_UniformFee"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
<%--            <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>--%>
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
    </style>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            window.onload = function () {
                document.getElementById("btnview").disabled = true;
            }
            /*  jAlert('Put student code, then press enter key', 'Information Message', function (r) {*/
            $('#txtapplicant').focus();
            /*            });*/
            $('#txtfeepaid').prop("disabled", 'disabled');
            //            GetMenuSubmDetails("6");
            $('#txtchequedate')[0].value = fngetDate();
            var $jq = jQuery.noConflict();
            //        $('#btnDelete').hide(); 
            //            onclickMenu(1);
            $('#trcon').show();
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
            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "", "#btnview", "");
            fnAccessApply(Controlarr);
            $('#tdremarks').empty();
            var array;
            array = new Array("A", "B", "C", "D");
            autocomplete($('#txtdivision'), array);
            fnGetUniformType(0);
            $('#txtuniformfee').attr('readonly', 'readonly');
            $('#txtdate')[0].value = fngetDate();

            fnGetBankName();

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
                    url: "UniformFee.aspx/GetStudentCodeFromRef",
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
            //            $('#txtchequedate').datepicker({
            //                showOn: "button",
            //                buttonImage: "../Images/calendar.gif",
            //                buttonImageOnly: true,
            //                buttonText: "Select date",
            //                dateFormat: 'dd/mm/yy'
            //            });

            //            $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            //            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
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
                        fnenternewkeyword()
                    }
                }
            });
            $('#txtchequeno').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtchequeno')[0].value != "6") {
                        checkLength($('#txtchequeno'));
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
            $('#txtnoofset').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13 || key == 9) {
                    e.preventDefault();
                    $('#txtfeepaid').focus();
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
            if ($('#txtapplicant')[0].value.length < 5) {
                if ($('input[name="Chknewupdate"]:checked').val() == "1")
                    fngetdataOnStudentCodeEnter();
            }
        }
        function fngetdataOnStudentCodeEnter() {
            if ($('#txtapplicant')[0].value.toUpperCase() == "NEW") {
                jAlert('Please enter student code', 'Information Message', function (r) {
                    $('#txtreceiptno').focus();
                });
            }
            else {
                $.ajax
                    ({
                        type: "POST",
                        data: "{student:'" + $('#txtapplicant')[0].value + "'}",
                        url: "UniformFee.aspx/GetdetailsOnStudentEnter",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            if (msg != "null" && msg != null) {
                                if (msg.d != "null" && msg.d != null) {
                                    if (msg.d.length > 0) {
                                        $('#txtsurname')[0].value = msg.d[0].SurName;
                                        $('#txtname')[0].value = msg.d[0].Name;
                                        $('#txtfathername')[0].value = msg.d[0].FatherName;
                                        $('#txtgrnumber')[0].value = msg.d[0].GRNumber;
                                        $('#HiddenMobile')[0].value = msg.d[0].SelfMobile;
                                        //$('#hiddenClass')[0].value= msg.d[0].Class;
                                        $('#txtbatchno')[0].value = msg.d[0].BatchCode;

                                        $('#ddlclass').children('option').remove();
                                        $("#ddlclass").append("<option>" + (msg.d[0].strClass) + "</option>");

                                        //$('#hiddenBatchID')[0].value=msg.d[0].BatchID;
                                        //fnGetClass($('#hiddenClass')[0].value);
                                        $('#txtdivision')[0].value = msg.d[0].Division;
                                        $('#txtrollnumber')[0].value = msg.d[0].RollNumber;
                                        $('#hiddenbalance')[0].value = msg.d[0].BalanceFee;
                                        $('#hiddenamount')[0].value = 0;
                                        if ($('#hiddenbalance')[0].value == "") {
                                            $('#hiddenbalance')[0].value = 0;
                                        }
                                        fnGetpaidadditionalfeedetails();
                                        //                                        $('#hisssssss')[0].value = msg.d[0].BalanceFee;
                                        //                                        $('#hiddenbalancess')[0].value = msg.d[0].BalanceFee;
                                        if ($('#hiddenbalancess')[0].value == "" || $('#hiddenbalancess')[0].value == null) {
                                            $('#txtbalance')[0].value = $('#hiddenbalancess')[0].value;
                                        } else {
                                            $('#txtnetpaid')[0].value = parseFloat($('#hiddenbalance')[0].value);
                                        }
                                        if ($('#hiddenbalance')[0].value != 0 && $('#hiddenbalance')[0].value >= 0)
                                            $('#tdremarks')[0].innerHTML = "This student has to pay penalty of " + msg.d[0].BalanceFee + " for cheque bounce.";
                                        else {
                                            $('#tdremarks').empty();
                                        }
                                        $('#ddluniformtype').focus();

                                    }
                                    else {
                                        jAlert('Please enter proper studentcode', 'Information Message', function (r) {
                                            $('#txtapplicant').focus();
                                        });
                                    }
                                }

                            }
                        },
                        error: function (msg) {
                        }
                    });
            }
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
            $.ajax
                ({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                    data: "{isCondition:24,surname:'" + $(control)[0].value + "'}",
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
            $.ajax
                ({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                    data: "{isCondition:18,surname:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete
                            ({
                                source: msg.d,
                                select: function (event, ui) {
                                    var loc_array = ui.item.value.split('|');
                                    $(control)[0].value = LTrim(RTrim(loc_array[0]));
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
                url: "UniformFee.aspx/GetExistingFeeEntryDetails",
                data: "{ReceiptNumber:'" + $('#txtreceiptno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#hiddenBatchID')[0].value = msg.d[0].BatchID;
                        AssignvalueTextBoxesReceiptDetails(msg);
                    }
                    else {
                        jAlert('Record not found', 'Information Message', function (r) {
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

        function fnGetClass(selectedval) {
            $.ajax
                ({
                    type: "POST",
                    url: "../MasterPage/Default.aspx/GetClass",
                    data: "{Batch_ID:'" + $('#hiddenBatchID')[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0) {
                            $('#ddlclass').get(0).options.length = 0
                            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
                            $.each(msg.d, function (index, item) {
                                $('#ddlclass').get(0).options[$('#ddlclass').get(0).options.length] = new Option(item.strClass, item.Class);
                            });
                            $('#ddlclass').val(parseInt(selectedval));
                        }
                        else {
                            jAlert('Please create class master', 'Information Message', function (r) {
                            });
                        }
                    },
                    error: function (msg) {
                        jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                            $('#ddlclass').focus();
                        });
                        return;
                    }
                });
        }
        function AssignvalueTextBoxesReceiptDetails(msg) {
            debugger;
            $('#txtapplicant')[0].value = msg.d[0].StudentCode;
            $('#txtsurname')[0].value = msg.d[0].SurName;
            $('#txtname')[0].value = msg.d[0].Name;
            $('#HiddenMobile')[0].value = msg.d[0].SelfMobile;
            $('#txtfathername')[0].value = msg.d[0].FatherName;
            $('#txtgrnumber')[0].value = msg.d[0].GRNumber;
            $('#hiddenClass')[0].value = msg.d[0].Class;
            $('#txtbatchno')[0].value = msg.d[0].BatchCode;
            //$('#hiddenBatchID')[0].value=msg.d[0].BatchID;
            //fnGetClass(msg.d[0].Class);

            $('#ddlclass').children('option').remove();
            $('#ddlclass').children('option').remove();
            $("#ddlclass").append("<option>" + (msg.d[0].strClass) + "</option>");

            $('#txtdivision')[0].value = msg.d[0].Division;
            if ($('#hiddenbalance')[0].value == "") {
                $('#hiddenbalance')[0].value = 0;
            }
            $('#txtrollnumber')[0].value = msg.d[0].RollNumber;
            $('#txtchequedate')[0].value = msg.d[0].ChequeDate;
            $('#txtchequeno')[0].value = msg.d[0].cheque;
            $('#txtbankname')[0].value = msg.d[0].BankName;
            $('#txtbranch')[0].value = msg.d[0].BranchName;
            $('#Hiddennoofset')[0].value = msg.d[0].UniformSet;
            $('#txtdate')[0].value = msg.d[0].CreatedDate;
            //            $('#ddluniformtype').val(msg.d[0].Remark1);
            $('#hiddenisbounce')[0].value = msg.d[0].Source;
            $('#hiddenamount')[0].value = msg.d[0].Amount;

            if (msg.d[0].SrNo == "2") {
                $('#cheque').show();
                $('#cash').hide();
                $('#trcon').show();
                $('#tdcheque').show();
                $('#tddd').hide();
                $('#cc').hide();
                $('#tbbranch').show();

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
                $('#rdcard').prop('checked', 'checked');
                // $('#txtchequeno')[0].value = "";
                $('#txtchequeno').attr('maxlength', '16');
                $('#txtnotecurrency').hide();
                $('#txtchequeno')[0].value = msg.d[0].cheque;
                $('#txtbankname')[0].value = msg.d[0].BankName;
                $('#txtchequedate')[0].value = msg.d[0].ChequeDate;
                //$('#txtbranch')[0].value = msg.d[0].BranchName;
            }


            if ($('#hiddenamount')[0].value == "") {
                $('#hiddenamount')[0].value = 0;
            }
            $('#ddluniformtype').val(msg.d[0].UniformType);
            $('#ddluniformtype2').val(msg.d[0].UniformType2);

            $('#txtuniformfee')[0].value = msg.d[0].UniformFee;
            $('#txtuniformfee2')[0].value = msg.d[0].UniformFee2;
            $('#ddlsize').children('option').remove();
            //$("#ddlsize").append('<option value="0">Select</option>');
            $("#ddlsize").append('<option value=' + msg.d[0].Unifomrsize + '>' + msg.d[0].Unifomrsize + '</option>');
            $("#ddlsize")[0].value = msg.d[0].Unifomrsize;
            if (msg.d[0].Unifomrsize2 != "") {
                $('#ddlsize2').children('option').remove();
                $("#ddlsize2").append('<option value="0">Select</option>');
                $("#ddlsize2").append('<option value=' + msg.d[0].Unifomrsize2 + '>' + msg.d[0].Unifomrsize2 + '</option>');
                $("#ddlsize2")[0].value = msg.d[0].Unifomrsize2;
            }


            $('#txtnoofset')[0].value = msg.d[0].UniformSet;
            $('#txtnoofset2')[0].value = msg.d[0].UniformSet2;
            //            $('#txtuniformfee')[0].value = msg.d[0].RenewAmount;

            //            $('#ddlsize').children('option').remove();
            //            $("#ddlsize").append('<option value="0">----Select----</option>');
            //            $("#ddlsize").append('<option value=' + msg.d[0].Remark2 + '>' + msg.d[0].Remark2 + '</option>');
            //            $("#ddlsize")[0].value = msg.d[0].Remark2;

            //            $('#txtnoofset')[0].value = msg.d[0].Month;


            $('#txttotalfee')[0].innerHTML = msg.d[0].ITFee;
            $('#txtfeepaid')[0].value = msg.d[0].PaidFee;
            $('#txtbalance')[0].value = msg.d[0].NetFee;

            $('#txtnetpaid')[0].value = parseFloat(msg.d[0].TotalFee)
            $('#txtreceiptno').attr('disabled', 'disabled');
            $('#txtCurrency')[0].value = msg.d[0].GRNumber1;

            //fnGetuniformfees();
            if (msg.d[0].Destination == 1) {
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
        }
        function OnRadioClick(ratio) {
            $('#tdremarks').empty();
            $('#table2 input:text').each(function (index) {
                var textbox = $(this)[0];
                if (textbox.alt == "")
                    textbox.value = "";
                else
                    textbox.value = "0.00";
            });
            $('#txttotalfee')[0].innerHTML = "";
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled', null);
            $('#btnview').attr('disabled', 'disabled');
            $("#ddlsize2").val("0");
            $("#ddlsize1").val("0");
            $('#txtnoofset')[0].value = 1;
            $('#txtnoofset2')[0].value = 0;
            $('#ddluniformtype').val("0");
            $('#ddluniformtype2').val("0");
            $('#ddlclass').val("0");
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#txtreceiptno')[0].value = '000';
            $('#txtuniformfee').attr('disabled', 'disabled');
            $('#txtdate')[0].value = fngetDate();
            if (ratio.value == "2") {
                $('#txtreceiptno').prop('readonly', null);
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                $('#txtreceiptno').focus();
                $('#btnDelete').attr('disabled', null);
                $('#tdremarks').empty();
            }
            else {
                $('#tdremarks').empty();
                $('#btnsubmit')[0].value = "Submit";
                $('#txtreceiptno').attr('readonly', 'readonly');
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#btnDelete').attr('disabled', 'disabled');

            }
            $('#txtapplicant').attr('disabled', 'disabled');
            $('#txtpaidfee').attr('disabled', 'disabled');
        }
        function onBlurvalidation(obj) {
            //            obj.className = 'normalfld';
            if (obj.value == "") {
                if (obj.id == "txtreceiptno") {
                    jAlert('Please enter receipt no.', 'Information Message', function (r) {
                        $('#txtreceiptno').focus();
                    });
                    return
                }
                if (obj.id == "txtbatchno") {
                    jAlert('Please enter Section.', 'Information Message', function (r) {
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
        function GetUniformAlert() {
            $.ajax
                ({
                    type: "POST",
                    url: "UniformFee.aspx/GetUniformAlert",
                    data: "{uniform:'" + $('#ddluniformtype option:selected').val() + "',size:'" + $('#ddlsize option:selected').text() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    $('#hiddenuniform')[0].value = msg.d[0].UniformType;
                                    $('#hiddenuniformid')[0].value = msg.d[0].ID;
                                    $('#hiddenuniformsize')[0].value = msg.d[0].Source;
                                    $('#hiddenuniformset')[0].value = msg.d[0].num;
                                    if (msg.d[0].num <= 20) {
                                        jAlert("Uniform Stock Remaing:\t" + msg.d[0].num + "<br/> Uniform Type:\t " + msg.d[0].UniformType + "<br/> Uniform Size:\t " + msg.d[0].Source + "", "information message", function (r) {

                                        });
                                    }
                                    if (msg.d[0].num == 0) {
                                        $('#ddluniformtype').get(0).options[0] = new Option("Select", "0");
                                        $('#ddluniformsize').get(0).options[0] = new Option("Select", "0");
                                    }

                                }
                            }
                        }
                    },
                    error: function (msg) {
                        jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                            $('#ddluniformtype').focus();
                        });
                        return;
                    }
                });
        }

        function ShowmodaldialogueBox() {
            $.ajax
                ({
                    type: "POST",
                    url: "UniformFee.aspx/ViewFile",
                    data: "{ReceiptNo:'" + $('#txtreceiptno')[0].value + "'}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function () {
                        window.open('../Entry/ReceiptViewer.aspx?FileName=uniformfeereceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                        $('#btnmoti').attr('disabled', null);
                        $('#btnmoti').focus();
                    },
                    error: function () {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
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
        };
        function fnGetSize(selectvals, val) {
            $('#txtuniformfee')[0].value = "";
            var UniformTypeID;
            if ($('input[name=name="Chknewupdate"]:checked').val() == 1) {
                UniformTypeID = $('#ddluniformtype option:selected').val();
            }
            else {
                UniformTypeID = val;
                if (val == 0)
                    UniformTypeID = $('#ddluniformtype option:selected').val();
            }
            $.ajax
                ({
                    type: "POST",
                    url: "UniformFee.aspx/GetSize",
                    data: "{UniformTypeID:'" + UniformTypeID + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0) {
                            $('#ddlsize').get(0).options.length = 0
                            $('#ddlsize').get(0).options[0] = new Option("Select", "0");
                            $.each(msg.d, function (index, item) {
                                $('#ddlsize').get(0).options[$('#ddlsize').get(0).options.length] = new Option(item.size, item.size);
                                $('#txtfeepaid').prop('disabled', null);
                            });
                            $('#ddlsize').bind("change", function () {
                                if ($(this).val() != "0") {
                                    GetUniformAlert();
                                    fnGetuniformfees();
                                    $('#txtnetpaid').prop('disabled', null);
                                }
                            });
                            $('#ddlsize').val(selectvals);
                        }
                        else {
                        }
                    },
                    error: function (msg) {
                        jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                            $('#ddlsize').focus();
                        });
                        return;
                    }
                });
        }
        function fnGetUniformType(selectval) {
            $('#txtuniformfee')[0].value = "";
            var val = 0;
            $.ajax
                ({
                    type: "POST",
                    url: "Uniformfee.aspx/GetUniformType",
                    data: "",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0) {
                            //1
                            $('#ddluniformtype').get(0).options.length = 0
                            $('#ddluniformtype').get(0).options[0] = new Option("Select", "0");
                            $.each(msg.d, function (index, item) {
                                $('#ddluniformtype').get(0).options[$('#ddluniformtype').get(0).options.length] = new Option(item.UniformType, item.ID);
                            });

                            $('#ddluniformtype').bind("change", function () {
                                if ($(this).val() != "0")
                                    fnGetSize(selectval, val);
                            });
                            $('#ddluniformtype').val(selectval);
                            //2
                            $('#txtnetpaid').prop('disabled', null);
                            $('#ddluniformtype2').get(0).options.length = 0
                            $('#ddluniformtype2').get(0).options[0] = new Option("Select", "0");
                            $.each(msg.d, function (index, item) {
                                $('#ddluniformtype2').get(0).options[$('#ddluniformtype2').get(0).options.length] = new Option(item.UniformType, item.ID);
                            });

                            $('#ddluniformtype2').bind("change", function () {
                                if ($(this).val() != "0")
                                    fnGetSize2(selectval, val);
                            });
                            $('#ddluniformtype2').val(selectval);
                            $('#txtuniformfee')[0].value = "0";
                            $('#txtuniformfee2')[0].value = "0";
                        }
                        else {
                        }
                    },
                    error: function (msg) {
                        jAlert('Loading Error' + msg.d, 'Error Message', function (r) {
                            $('#ddluniformtype').focus();
                        });
                        return;
                    }
                });
        }

        function fnGetuniformfees() {
            $('#txtuniformfee')[0].value = "";
            $.ajax
                ({
                    type: "POST",
                    url: "UniformFee.aspx/GetUniformFees",
                    data: "{Uniformtype:'" + $('#ddluniformtype option:selected').val() + "',size:'" + $('#ddlsize option:selected').text() + "',studentcode:'" + $('#txtapplicant')[0].value + "'}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "0" || msg.d == "0.00") {
                            jAlert('Please create uniform master.', 'Information Message', function (r) {
                            });
                            return;
                        }
                        else {
                            $('#txtuniformfee').prop('disabled', null);
                            $('#txtnetpaid').prop('disabled', null);

                            $('#txtuniformfee')[0].value = msg.d;
                            $('#txtnetpaid')[0].value = parseFloat($('#hiddenbalance')[0].value) + parseFloat(msg.d);

                            var totalamount;
                            totalamount = (parseInt($('#txtuniformfee')[0].value == "" ? "0" : $('#txtuniformfee')[0].value) *
                                parseInt($('#txtnoofset')[0].value == "" ? "0" : $('#txtnoofset')[0].value));
                            $('#txtnetpaid').prop('disabled', null);
                            $('#txttotalfee')[0].innerHTML = totalamount;
                            if ($('#txttotalfee')[0].innerHTML.indexOf('.') == -1) {
                                $('#txttotalfee')[0].innerHTML = totalamount + ".00";
                            }
                            //                        $('#txtnetpaid')[0].value=$('#txttotalfee')[0].innerHTML; 
                            $('#txtnoofset').focus();
                        }
                    },
                    error: function () {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                    }
                });
        }

        function DeleteReceipt() {
            var username = '<%= Session["UserName"] %>'
            var Access = '<%= Session["Access"] %>';
            var alerts = "You don't Have Permission To Delete";
            if ((Access.toLowerCase() == "f" || Access.toLowerCase() == "m") && username.toLowerCase() == "admin") {
                jAlert('Do you want to Delete this Receipt Number:', 'Confirm Message', function (r) {
                    PromptAlert();
                });
            }
            else {
                jAlert(alerts, 'Information Message', function (r) {
                    $('#btnDelete').prop('disabled', 'disabled');
                });
            }
        }
        function PromptAlert() {
            jConfirm('&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Are u sure,\nYou wants to delete this receipt', 'Prompt for deletion', function (r) {
                if (r) {
                    DeleteUniformRecept();
                }
            });
        }
        function checkLength(el) {
            if (el[0].value.length != 6) {
                jAlert('Enter 6 digit number.', 'Error Message', function (r) {
                    $('#txtchequeno').focus();
                });
                return;
            }
        }
        function DeleteUniformRecept() {
            var ListDetails = [$('#txtreceiptno')[0].value, $('#txtapplicant')[0].value, $('#txtgrnumber')[0].value,
            $('#hiddenBatchID')[0].value, $('#txtrollnumber')[0].value, $('#ddlclass option:selected').val(),];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax
                ({
                    type: "POST",
                    url: "UniformFee.aspx/DelUniformReceptCS",
                    data: jsonText,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function () {
                        jAlert('Uniform Fee Record Deleted Successfully', 'Message', function (r) {
                            OnRadioClick(2);
                        });
                    },
                    error: function () {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                    }
                });
        }
        function fnGetSize2(selectvals, val) {
            $('#txtuniformfee2')[0].value = "0";
            var UniformTypeID;
            if ($('input[name=name="Chknewupdate"]:checked').val() == 1) {
                UniformTypeID = $('#ddluniformtype2 option:selected').val();
            }
            else {
                UniformTypeID = val;
                if (val == 0)
                    UniformTypeID = $('#ddluniformtype2 option:selected').val();
            }
            $.ajax
                ({
                    type: "POST",
                    url: "UniformFee.aspx/GetSize",
                    data: "{UniformTypeID:'" + UniformTypeID + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d.length > 0) {
                            $('#ddlsize2').get(0).options.length = 0
                            $('#ddlsize2').get(0).options[0] = new Option("Select", "0");
                            $.each(msg.d, function (index, item) {
                                $('#ddlsize2').get(0).options[$('#ddlsize2').get(0).options.length] = new Option(item.size, item.size);
                            });
                            $('#ddlsize2').bind("change", function () {
                                if ($(this).val() != "0") {
                                    //							GetUniformAlert();
                                    fnGetuniformfees2();
                                }
                            });
                            $('#ddlsize2').val(selectvals);
                        }
                        else {
                        }
                    },
                    error: function (msg) {
                        jAlert('Loading Error ' + msg.d, 'Error Message', function (r) {
                            $('#ddlsize').focus();
                        });
                        return;
                    }
                });
        }
        function fnGetuniformfees2() {
            debugger;
            if ($('#ddluniformtype2').val() == "0")
                $('#ddlsize2').val("0");

            $('#txtuniformfee2')[0].value = "0";
            $.ajax
                ({
                    type: "POST",
                    url: "UniformFee.aspx/GetUniformFees",
                    data: "{Uniformtype:'" + $('#ddluniformtype2 option:selected').val() + "',size:'" + $('#ddlsize2 option:selected').text() + "',studentcode:'" + $('#txtapplicant')[0].value + "'}",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d == "0" || msg.d == "0.00") {
                            jAlert('Please create uniform master.', 'Information Message', function (r) {
                            });
                            return;
                        }
                        else {
                            $('#txtuniformfee2').prop('disabled', null);
                            $('#txtnetpaid').prop('disabled', null);
                            $('#txtuniformfee2')[0].value = msg.d;
                            $('#txtnetpaid')[0].value = parseFloat($('#hiddenbalance')[0].value) + parseFloat(msg.d);

                            var totalamount;
                            totalamount = (parseInt($('#txtuniformfee')[0].value == "" ? "0" : $('#txtuniformfee')[0].value) *
                                parseInt($('#txtnoofset')[0].value == "" ? "0" : $('#txtnoofset')[0].value)) + (parseInt($('#txtuniformfee2')[0].value == "" ? "0" : $('#txtuniformfee2')[0].value) *
                                    parseInt($('#txtnoofset2')[0].value == "" ? "0" : $('#txtnoofset2')[0].value));
                            $('#txtnetpaid').prop('disabled', null);
                            $('#txttotalfee')[0].innerHTML = totalamount;
                            if ($('#txttotalfee')[0].innerHTML.indexOf('.') == -1) {
                                $('#txttotalfee')[0].innerHTML = totalamount + ".00";
                            }
                            //                        $('#txtnetpaid')[0].value=$('#txttotalfee')[0].innerHTML; 
                            $('#txtnoofset2').focus();
                            $('#txtnoofset2')[0].value = "1";
                        }
                    },
                    error: function () {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                    }
                });
        }
        function OnDropdownChange(control) {
            debugger;
            if (control.value != "0") {
                if (control.id == "ddluniformtype" || control.id == "ddluniformtype2") {
                    if ($('#txtapplicant')[0].value == "") {
                        jAlert('Please enter student code', 'Information Message', function (r) {
                            $('#txtapplicant').focus(); $('#ddluniformtype2').val("0");
                        });
                        return;
                    }
                }
                if (control.id == "ddluniformtype2") {
                    if ($('#ddluniformtype').val() == "0") {
                        jAlert('Please select form Type1', 'Information Message', function (r) {
                            $('#ddluniformtype').focus(); $('#ddluniformtype2').val("0");
                        });
                        return;
                    }
                }
                if (control.id == "ddlsize2") {

                    if ($('#ddluniformtype2').val() == "0")
                        $('#ddlsize2').val("0");
                }
                if (control.id == "ddluniformtype") {
                    fnGetSize();
                }
                if (control.id == "ddlbooktype") {
                    fnGetbookfees();
                }
            }
            else {
                if ($('#ddluniformtype')[0].value == "0") {
                    $('#txtuniformfee')[0].value = "0.00";
                    $('#txtnoofset')[0].value = "1";
                }
                if ($('#ddluniformtype2')[0].value == "0") {
                    $('#txtuniformfee2')[0].value = "0.00";
                    $('#txtnoofset2')[0].value = "1";
                }
            }
        }

        function onblurCalculation(fld) {
            debugger;

            $('#txtfeepaid').prop('disabled', null);
            if ($('#txtfeepaid')[0].value == "")
                $('#txtfeepaid')[0].value = "0";

            $('#txttotalfee')[0].innerHTML = (parseInt($('#txtuniformfee')[0].value == "" ? "0" : $('#txtuniformfee')[0].value) *
                parseInt($('#txtnoofset')[0].value == "" ? "0" : $('#txtnoofset')[0].value)) +
                (parseInt($('#txtuniformfee2')[0].value == "" ? "0" : $('#txtuniformfee2')[0].value) *
                    parseInt($('#txtnoofset2')[0].value == "" ? "0" : $('#txtnoofset2')[0].value));

            $('#txtnetpaid')[0].value = $('#txttotalfee')[0].innerHTML;
            if ($('#hiddenbalancess')[0].value == "" || $('#hiddenbalancess')[0].value == null) {
                $('#hiddenbalancess')[0].value = $('#txtnetpaid')[0].value;
            }
            var contotal = 0;
            contotal = parseInt($('#txtconcessionamount')[0].value) + parseInt($('#txtfeepaid')[0].value);

            // hiddenbalancess
            if (contotal <= parseInt($('#hiddenbalancess')[0].value)) {
                $('#txtbalance')[0].value = parseInt($('#hiddenbalancess')[0].value) - contotal;
            } else {
                if (contotal <= parseInt($('#txtbalance')[0].value)) {
                    $('#txtbalance')[0].value = parseInt($('#txtnetpaid')[0].value) - parseInt($('#txtfeepaid')[0].value);
                } else {
                    jAlert('Please enter full amount.', 'Information Message', function (r) {
                        //  $('#txtfeepaid').focus();
                        $('#txtfeepaid')[0].value = "0.00";
                    });
                    return;
                }

            }
            // $('#txtbalance')[0].value = parseInt($('#txttotalfee')[0].value) - parseInt($('#txtfeepaid')[0].value);
            //            $('#txtfeepaid')[0].value = (parseInt($('#txtuniformfee')[0].value == "" ? "0" : $('#txtuniformfee')[0].value) *
            //			parseInt($('#txtnoofset')[0].value == "" ? "0" : $('#txtnoofset')[0].value)) +
            //			(parseInt($('#txtuniformfee2')[0].value == "" ? "0" : $('#txtuniformfee2')[0].value) *
            //			parseInt($('#txtnoofset2')[0].value == "" ? "0" : $('#txtnoofset2')[0].value));



            //            $('#txtnetpaid')[0].value = parseFloat($('#hiddenamount')[0].value == "" ? "0" : $('#hiddenamount')[0].value) + parseFloat($('#hiddenbalance')[0].value == "" ? "0" : $('#hiddenbalance')[0].value) + (parseFloat($('#txtuniformfee')[0].value) * parseInt($('#txtnoofset')[0].value)) +
            //            (parseFloat($('#txtuniformfee2')[0].value) * parseInt($('#txtnoofset2')[0].value));
            $('#txtbalance')[0].value = parseInt($('#txtnetpaid')[0].value) - parseInt($('#txtfeepaid')[0].value);
            //           fld.className = 'normalfld';             
            if (fld.id == "txtfeepaid") {
                //                if ((parseFloat($('#txtnetpaid')[0].value) < parseFloat($('#txtfeepaid')[0].value)) && parseFloat($('#txtnetpaid')[0].value) > "0") {
                //                    jAlert('Please enter full amount.', 'Information Message', function (r) {
                //                        $('#txtfeepaid').focus();
                //                        $('#txtfeepaid')[0].value = "0.00";
                //                    });
                //                    return;
                //                }
            }
            else {
                var totalamount;
                if ($('#hiddenbalance')[0].value > 0) {
                    totalamount = (parseInt($('#txtuniformfee')[0].value == "" ? "0" : $('#txtuniformfee')[0].value) *
                        parseInt($('#txtnoofset')[0].value == "" ? "0" : $('#txtnoofset')[0].value)) +
                        (parseInt($('#txtuniformfee2')[0].value == "" ? "0" : $('#txtuniformfee2')[0].value) *
                            parseInt($('#txtnoofset2')[0].value == "" ? "0" : $('#txtnoofset2')[0].value));
                }
                else {
                    totalamount = (parseInt($('#txtuniformfee')[0].value == "" ? "0" : $('#txtuniformfee')[0].value) *
                        parseInt($('#txtnoofset')[0].value == "" ? "0" : $('#txtnoofset')[0].value)) +
                        (parseInt($('#txtuniformfee2')[0].value == "" ? "0" : $('#txtuniformfee2')[0].value) *
                            parseInt($('#txtnoofset2')[0].value == "" ? "0" : $('#txtnoofset2')[0].value));
                }
                $('#txttotalfee')[0].innerHTML = totalamount;

                if ($('#txttotalfee')[0].innerHTML.indexOf('.') == -1) {
                    $('#txttotalfee')[0].innerHTML = totalamount + ".00";
                }
                //                $('#txtnetpaid')[0].value=parseFloat($('#hiddenamount')[0].value) + parseFloat($('#hiddenbalance')[0].value) + (parseFloat($('#txtuniformfee')[0].value) * parseInt($('#txtnoofset')[0].value)); 
                $('#txtfeepaid').focus();
            }
            if (($('#txtfeepaid')[0].value) != $('#txtnetpaid')[0].value) {
                //                if (parseInt($('#txtfeepaid')[0].value) + ".00" != $('#txtnetpaid')[0].value && parseFloat($('#txtnetpaid')[0].value) > "0") {
                //                    jAlert('Please enter full amount.', 'Information Message', function (r) {
                //                        $('#txtfeepaid').focus();
                //                        $('#txtfeepaid')[0].value = "0.00";
                //                    });
                //                    return;
                //                }
            }
        }

        function fnGetpaidadditionalfeedetails() {
            debugger;
            $.ajax
                ({
                    type: "POST",
                    data: "{student:'" + $('#txtapplicant')[0].value + "',receipt_no:'" + $('#txtreceiptno')[0].value + "'}",
                    url: "UniformFee.aspx/GetpaidOtherfeedetails",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg != "null" && msg != null) {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    for (var i = 0; i < msg.d.length; i++) {
                                        $('#txtfeepaid').attr('disabled', null);
                                        $('#txtconcessionamount').attr('disabled', null);
                                        $('#hiddenFeetype')[0].value = msg.d[0].Remark1;
                                        $('#hisssssss')[0].value = msg.d[0].BalanceFee;
                                        $('#hiddenbalancess')[0].value = msg.d[0].BalanceFee;
                                        $('#txtbalance')[0].value = msg.d[0].BalanceFee;
                                        // checkCheckBox(1);
                                    }
                                }
                            }
                        }
                    },
                    error: function (msg) {
                    }
                });
        }


        function fninsertFormadmission() {
            debugger;
            if ($('#txtapplicant')[0].value == "") {
                jAlert('Please enter student code', 'Information Message', function (r) {
                    $('#txtapplicant').focus();
                });
                return;
            }
            if ($('#txtfeepaid')[0].value == "") {
                jAlert('Please enter full amount.', 'Information Message', function (r) {
                    $('#txtfeepaid').focus();
                });
                return;
            }
            if ($('#ddluniformtype option:selected').val() == "0") {
                jAlert('Please select uniform type.', 'Information Message', function (r) {
                    $('#ddluniformtype').focus();
                });
                return;
            }
            if ($('#ddluniformtype2 option:selected').val() != "0") {
                if ($('#ddlsize2 option:selected').val() == "0") {
                    {
                        jAlert('Please select uniform type.', 'Information Message', function (r) {
                            $('#ddluniformtype').focus();
                        });
                        return;
                    }
                }
            }
            if ($('#ddlsize option:selected').val() == "0") {
                jAlert('Please select uniform size.', 'Information Message', function (r) {
                    $('#ddlsize').focus();
                });
                return;
            }
            if ($('#txtnoofset')[0].value == "" || $('#txtnoofset')[0].value == "0") {
                jAlert('Please enter no of set.', 'Information Message', function (r) {
                    $('#txtnoofset').focus();
                });
                return;
            }
            //            if (parseFloat($('#txtnetpaid')[0].value) != parseFloat($('#txtfeepaid')[0].value)) {
            //                jAlert('Please enter full amount.', 'Information Message', function (r) {
            //                    $('#txtfeepaid').focus();
            //                    $('#txtfeepaid')[0].value = "0.00";
            //                });
            //                return;
            //            }
            if ((parseFloat($('#txtnetpaid')[0].value) < parseFloat($('#txtfeepaid')[0].value)) && parseFloat($('#txtnetpaid')[0].value) > "0") {
                jAlert('Please enter full amount1.', 'Information Message', function (r) {
                    $('#txtfeepaid').focus();
                    $('#txtfeepaid')[0].value = "0.00";
                });
                return;
            }
            //            if ($('#hiddenuniformset')[0].value == "0") {
            //                if (($('#hiddenuniformsize')[0].value == $('#ddluniformsize option:selected').text()) && ($('#hiddenuniformid')[0].value == $('#ddluniformtype option:selected').val())) {
            //                    jAlert('Uniform for that size not remaining.', 'Error Message', function (r) {
            //                        $('#hiddenuniformsize').focus();
            //                    });
            //                    return;
            //                }
            //            }
            var uniform = 0;
            if ($('#ddluniformtype').val() != "0" && $('#ddluniformtype2').val() != "0" && $('#ddluniformtype2').val().toLowerCase() != "select")
                uniform = $('#ddluniformtype option:selected').val() + "," + $('#ddluniformtype2 option:selected').val();
            else if ($('#ddluniformtype').val() != "0" && ($('#ddluniformtype2').val() == "0" || $('#ddluniformtype2').val().toLowerCase() == "select"))
                uniform = $('#ddluniformtype option:selected').val();

            var size = 0;

            if ($('#ddlsize').val() != "0" && $('#ddlsize2').val() != "0" && $('#ddlsize2').val().toLowerCase() != "select")
                size = $('#ddlsize option:selected').val() + "," + $('#ddlsize2 option:selected').val();
            else if ($('#ddlsize').val() != "0" && ($('#ddlsize2').val() == "0" || $('#ddlsize2').val().toLowerCase() == "select"))
                size = $('#ddlsize option:selected').val();

            var unifrmfee = 0, NoUniset;

            if ($('#txtuniformfee')[0].value != "0" && $('#txtuniformfee2')[0].value != "0") {
                unifrmfee = (parseFloat($('#txtuniformfee')[0].value) * parseInt($('#txtnoofset')[0].value)) + (parseFloat($('#txtuniformfee2')[0].value) * parseInt($('#txtnoofset2')[0].value));
                NoUniset = parseInt($('#txtnoofset')[0].value) + "," + parseInt($('#txtnoofset2')[0].value);
            }
            else if ($('#txtuniformfee')[0].value != "0" && $('#txtuniformfee2')[0].value == "0") {
                unifrmfee = parseFloat($('#txtuniformfee')[0].value) * parseInt($('#txtnoofset')[0].value);
                NoUniset = parseInt($('#txtnoofset')[0].value);
            }
            $('#btnsubmit').prop('disabled', 'disabled');
            var ListDetails = [
                $('#txtapplicant')[0].value,
                $('#txtgrnumber')[0].value,
                $('#txtbatchno')[0].value,
                $('#txtrollnumber')[0].value,
                $('#txtfeepaid')[0].value,//4
                "",
                5,
                null,
                $('#txtchequedate')[0].value,
                $('#txtchequeno')[0].value,
                //  $('#txtbankname')[0].value,
                $('#txtbankname option:selected').text(),
                $('#txtbranch')[0].value,
                $('#txtreceiptno')[0].value, //12
                $('input[name="Chknewupdate"]:checked').val(),
                $('#txtbalance')[0].value,
                0,
                $('#txtdivision')[0].value,
                $('#ddlclass').text(),
                uniform,     //$('#ddluniformtype option:selected').val(), //18
                NoUniset,     //$('#txtnoofset')[0].value, //19
                $('#txtdate')[0].value,
                size,     //$('#ddlsize option:selected').text(), //21
                unifrmfee, //$('#txtuniformfee')[0].value,
                $('#hiddenbalance')[0].value,//23
                $('#Hiddennoofset')[0].value,
                $('#HiddenMobile')[0].value, //25
                $('#txtCurrency')[0].value,
                $('#txtconcessionamount')[0].value,
                $('#txtconcessionarea')[0].value, //28
                $('input[name="radiobutton1"]:checked').val(),
                $('#txtnetpaid')[0].value
            ];
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax({
                type: "POST",
                data: jsonText,
                url: "UniformFee.aspx/InsertupdateAdmissionForm",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    //alert(msg.d);
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {

                                switch ($('input[name=Chknewupdate]:checked').val()) {
                                    case "1":
                                        jAlert('Uniform fee details inserted.\n&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Receipt Number:' + msg.d, 'Information Message', function (r) {
                                            $('#txtreceiptno')[0].value = msg.d;
                                            //                                            $('#btnaddmobile').css('display', 'inline');
                                            //                                            $('#btnaddemail').css('display', 'inline');
                                            $('#btnview').prop('disabled', null);
                                            $('#btnview').focus();

                                        });
                                        break;
                                    case "2":
                                        jAlert('Uniform fee details updated.', 'Information Message', function (r) {
                                            //                                            $('#btnaddmobile').css('display', 'inline');
                                            //                                            $('#btnaddemail').css('display', 'inline');
                                            $('#btnview').prop('disabled', null);
                                            $('#btnview').focus();
                                        });
                                        break;
                                    default:
                                        jAlert('Uniform fee details not updated.', 'Information Message', function (r) {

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
                            jAlert('Error occured while inserting uniform fee details', 'Error Message', function (r) {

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
        function fnradiopayment1(rate) {
            debugger;
            if (rate.value == "3") {
                // $('#cheque').hide();
                $('#trcon').show();
                //  $('#txtnotecurrency').hide();
                // $('#txtconcessionamount').focus();
                //  $('#txtconcessionamount')[0].value = parseFloat($('#txtfeepaid')[0].value);
                // $('#txtfeepaid')[0].value = 0.00;
            }
            else {
                // $('#cheque').hide();
                $('#trcon').show();
                //  $('#txtnotecurrency').hide();
                // $('#txtconcessionamount').focus();
                //  $('#txtconcessionamount')[0].value = parseFloat($('#txtfeepaid')[0].value);
                // $('#txtfeepaid')[0].value = 0.00;
            }
        }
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
            }
            else if (ratio.value == "2") {
                $('#cheque').show();
                $('#cash').hide();
                $('#trcon').show();
                $('#tdcheque').show();
                $('#tddd').hide();
                $('#cc').hide();
                $('#tbbranch').show();

                $('#txtnotecurrency').hide();
                $('#txtchequeno').attr('maxlength', '6');
            }
            else if (ratio.value == "3") {
                $('#cheque').show();
                $('#cash').hide();
                $('#trcon').show();
                $('#txtnotecurrency').hide();
                $('#tdcheque').hide();
                $('#tddd').hide();
                $('#cc').show();
                $('#tbbranch').hide();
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

                $('#txtnotecurrency').hide();
                $('#txtchequeno').attr('maxlength', '6');
            }
            else if (ratio.value == "5") {
                $('#cheque').show();
                $('#cash').hide();
                $('#trcon').show();
                $('#txtnotecurrency').hide();
                $('#tdcheque').hide();
                $('#tddd').hide();
                $('#cc').show();
                $('#tbbranch').hide();
                $('#txtchequeno').attr('maxlength', '16');
            }
        }

        function fnGetBankName() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "UniformFee.aspx/getbankname",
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


        //        function sdsdsd()
        //        {
        //        var f=0;
        //        }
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
                        //location.href = msg.d;
                        window.open(msg.d, 'width=200,height=100');
                    }
                }

            });
        }
    </script>
    
    <input type="hidden" id="hisssssss" enableviewstate="true" />  
      <input type="hidden" id="hiddenFeetype" enableviewstate="true" />   
    <input type="hidden" id="hiddenpaidfeee" enableviewstate="true" />    
    <input type="hidden" id="hiddentxtconcessionamount" enableviewstate="true" />  
    <input type="hidden" id="hiddenbalancess" enableviewstate="true" />  
    <input type="hidden" id="HiddenMobile" enableviewstate="true" />
    <input type="hidden" id="Hiddennoofset" enableviewstate="true" />
    <input type="hidden" id="hiddenuniformsize" enableviewstate="true" />
    <input type="hidden" id="hiddenuniformid" enableviewstate="true" />
    <input type="hidden" id="hiddenamount" enableviewstate="true" />
    <input type="hidden" id="hiddenuniformset" enableviewstate="true" />
    <input type="hidden" id="hiddenuniform" enableviewstate="true" />
    <input type="hidden" id="hiddenisbounce" enableviewstate="true" />
    <input type="hidden" id="hiddenbalance" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenClass" enableviewstate="true" />
    <input type="hidden" id="hiddenMonth" enableviewstate="true" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
     Fee Collection >> <b>Uniform Fee </b> </span>--%>
    <div  class="header" style="padding-left: 5%; height: 30px; display:none;">
        <table style="width: 80%; font-size: 16px;" align="center">
            <tr>
               <td id="g6"> <%--style="display: none;"--%>
                    <a href="AllFeeEntry.aspx">
                        <input type="radio" value="9" id="rbtmonth"  class="inputRadio"
                            name="menu" onclick="window.open('AllFeeEntry.aspx','_self');" />&nbsp;&nbsp;FEE</a>&nbsp;&nbsp;
                </td>
                 <td id="g7" style="display: none;">
                    <a href="computerfeeentry.aspx">
                        <input type="radio" value="3" id="rbtcomputer"  class="inputRadio"
                            name="menu" onclick="window.open('computerfeeentry.aspx','_self');" />&nbsp;&nbsp;COMPUTER</a>&nbsp;&nbsp;
                </td>
                <td id="g9"> <%--style="display: none;"--%>
                    <a href="AdditionalFee.aspx">
                        <input type="radio" value="7" id="rbtadditional" class="inputRadio" name="menu" onclick="window.open('AdditionalFee.aspx','_self');" />&nbsp;&nbsp;MISCELLANEOUS</a>&nbsp;&nbsp;
                </td>
                <td id="g10"> <%--style="display: none;"--%>
                    <a href="OtherFee.aspx">
                        <input type="radio" value="14" id="rbtother" class="inputRadio" name="menu" onclick="window.open('OtherFee.aspx','_self');" />&nbsp;&nbsp;OTHER</a>&nbsp;&nbsp;
                </td>
                <td id="g12"> <%--style="display: none;"--%>
                    <a href="BookFee.aspx">
                        <input type="radio" value="6" id="rbtbook" class="inputRadio" name="menu" onclick="window.open('BookFee.aspx','_self');" />&nbsp;&nbsp;BOOK</a>&nbsp;&nbsp;
                </td>
                <td id="g13"> <%--style="display: none;"--%>
                    <a href="UniformFee.aspx">
                        <input type="radio" value="5" id="rbtuniform"  checked="checked" class="inputRadio" name="menu" onclick="window.open('UniformFee.aspx','_self');" />&nbsp;&nbsp;UNIFORM</a>&nbsp;&nbsp;
                </td>
                <td id="g15"> <%--style="display: none;"--%>
                    <a href="BusFee.aspx">
                        <input type="radio" value="11" id="rbtbus" class="inputRadio" name="menu" onclick="window.open('BusFee.aspx','_self');" />&nbsp;&nbsp;BUS</a>&nbsp;&nbsp;
                </td>
                <td id="g16"> <%--style="display: none;"--%>
                    <a href="DanceEntry.aspx">
                        <input type="radio" value="10" id="rbtdance" class="inputRadio" name="menu" onclick="window.open('DanceEntry.aspx','_self');" />&nbsp;&nbsp; DAY BOARDING</a>
                </td>
            </tr>
        </table>
    </div>
    <div class="header" style=" color: white;padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this); "
            name="Chknewupdate" />&nbsp;&nbsp;ADD&nbsp;&nbsp;
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;UPDATE</center>
    </div>
    <div class="form">
        <table id="table2" class="data-table" style="width: 100%">
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Date&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtdate" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                  <td align="left" colspan="4" rowspan="2">
                    <div  style="font-weight: bold; width:80%; font-size: 12px; text-align: center;">
                      <%--  Enter student id for existing student details in applicant textbox.</div>--%>
                     <%--<span style="font-size:medium;"> Enter</span> <span style="color:Green; font-size:medium;"> Student Code </span>   <span style="font-size:medium;"> for </span><span style="color:blue; font-size:medium;"> Existing Student Details </span><span style="font-size:medium;"> in </span> <span style="color:Red; font-size:medium;"> Applicant Textbox </span></div>--%>
              <span style="font-size:medium;"> Put</span> <span style="color:Green; font-size:medium;"> Student Code </span> <span style="font-size:medium;"> in </span> <span style="color:Red; font-size:medium;"> Applicant Textbox </span></div>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Receipt No&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtreceiptno" style="width: 145px;" onfocus="DoFocus(this);" onblur="onBlurvalidation(this);"
                        class="form-control input-sm" readonly="readonly" value="000" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Applicant&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtapplicant" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                <td style="width: 270px" align="center">
                    <input id="txtsurname" onfocus="DoFocus(this);" class="form-control input-sm" onblur="DoBlur(this);"
                        style="width: 200px;" disabled="disabled" />
                </td>
                <td style="width: 270px" align="center">
                    <input id="txtname" onfocus="DoFocus(this);" class="form-control input-sm" onblur="DoBlur(this);"
                        style="width: 200px;" disabled="disabled" />
                </td>
                <td style="width: 270px" align="center">
                    <input id="txtfathername" onfocus="DoFocus(this);" class="form-control input-sm"
                        onblur="DoBlur(this);" style="width: 200px;" disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Section&nbsp;&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtbatchno" style="width: 145px;" onfocus="DoFocus(this);" disabled="disabled"
                        class="form-control input-sm" />
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                    SurName&nbsp;&nbsp;
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                    Student Name&nbsp;&nbsp;
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                    Father Name&nbsp;&nbsp;
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Standard&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <select id="ddlclass" style="width: 145px;" disabled="disabled" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Division&nbsp;<span style="display: inline-block;">
                        <input id="txtdivision" style="width: 145px;" onfocus="DoFocus(this);" class="form-control input-sm"
                            maxlength="1" disabled="disabled" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>GR No&nbsp;<span style="display: inline-block;">
                        <input id="txtgrnumber" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                            class="form-control input-sm" disabled="disabled"  /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Roll No&nbsp;<span style="display: inline-block;">
                        <input id="txtrollnumber" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                            class="form-control input-sm" disabled="disabled" /></span></span>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Uniform Type1&nbsp;&nbsp;
                </td>
                <td style="width: 138px">
                    <select id="ddluniformtype" style="width: 145px;" class="form-control input-sm">
                        <option value="0">SELECT</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Size1&nbsp;<span style="display: inline-block;">
                        <select id="ddlsize" style="width: 145px;" class="form-control input-sm">
                            <option>Select</option>
                        </select></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Uniform Fee1&nbsp;<span style="display: inline-block;">
                        <input id="txtuniformfee" style="width: 145px;" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                            value="0.00" readonly="readonly" onblur="onblurCalculation(this);" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>No of Sets1&nbsp;<span style="display: inline-block;">
                        <input id="txtnoofset" style="width: 145px;" onkeydown="fnNumericvalidation(this);"
                            value="0" onblur="onblurCalculation(this);" class="form-control input-sm" maxlength="2" /></span></span>
                </td>
            </tr>
            <tr>
                <td class="style1" align="right">
                    Uniform Type2&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddluniformtype2" style="width: 145px;" class="form-control input-sm"
                        onchange="OnDropdownChange(this);">
                        <option value="0">SELECT</option>
                    </select>
                </td>
                <td class="Label" align="right">
                    <span>Size2&nbsp;<span style="display: inline-block;">
                        <select id="ddlsize2" style="width: 145px;" class="form-control input-sm">
                            <option>Select</option>
                        </select></span></span>
                </td>
                <td class="Label" align="right" style="width: 307px">
                    <span>Uniform Fee2&nbsp;<span style="display: inline-block;">
                        <input id="txtuniformfee2" style="width: 145px;" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                            value="0.00" readonly="readonly" onblur="onblurCalculation(this);" /></span></span>
                </td>
                <td class="Label" align="right">
                    <span>No of Sets2&nbsp;<span style="display: inline-block;">
                        <input id="txtnoofset2" style="width: 145px;" onkeydown="fnNumericvalidation(this);"
                            value="0" onblur="onblurCalculation(this);" class="form-control input-sm" maxlength="2" /></span></span>
                </td>
            </tr>
            <tr>
                <%-- <td class="Label" align="right">
                    Uniform Fee&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtuniformfee" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" value="0.00"
                        disabled="disabled" onblur="onblurCalculation(this);" />
                </td>--%>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Total Fee&nbsp;&nbsp;&nbsp;
                </td>
                <td id="txttotalfee">
                    0
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Net Fee&nbsp;<span style="display: inline-block;">
                        <input id="txtnetpaid" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                            value="0" disabled="disabled" style=" width: 145px;"
                            onkeydown="fnNumericvalidation(this);" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Fee Paid&nbsp;<span style="display: inline-block;">
                        <input id="txtfeepaid" onfocus="DoFocus(this);" style="width: 145px;" onblur="onblurCalculation(this);"
                            class="form-control input-sm" onkeydown="fnNumericvalidation(this);" value="0" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Balance Fee&nbsp;<span style="display: inline-block;">
                        <input id="txtbalance" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" onkeydown="fnNumericvalidation(this);" disabled="disabled"
                            value="0" /></span></span>
                </td>
                <tr>
                 <td style="text-align: center;" colspan="5">
                        <input type="radio" id="rdcash" value="1" name="radiobutton1" onclick="fnradiopayment(this)"
                            checked />CASH&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                          
                            <input type="radio" id="rdcheque"
                                value="2" name="radiobutton1" onclick="fnradiopayment(this)" />CHEQUE/DD&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            
                        <span style="display:none;"> <input type="radio" id="Radio1" value="3" name="radiobutton1" onclick="fnradiopayment(this)"/>
                        ONLINE&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>

            
                      <span style="display:none;">   <input type="radio" id="rddd"
                                value="4" name="radiobutton1" onclick="fnradiopayment(this)" />DD&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                     </span>
                        <input type="radio" id="rdcard" value="5" name="radiobutton1" onclick="fnradiopayment(this)"/>UPI

         <%--    </td>   <td class="col-sm-2" align="right" style="width: 270px">--%>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                   <input type="checkbox" id="chkdiscount" value="1" name="radiobutton2" onclick="EnableDisableTextBox(this)"/><span>CONCESSION&nbsp;<span style="display: inline-block;">
                         <%--  <input id="Text1" onfocus="DoFocus(this);" onblur="onblurCalculation(this);" style="width: 145px;"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" value="0.00" disabled="disabled" />--%>
                    </span></span>
             </td>
            </tr>
            <tr>
                <%--<td>
                    
                </td>--%>
            </tr>
            <tr>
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
                        <%--<input id="txtbankname" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" />--%>
                            <select id="txtbankname" style="width: 145px;" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>

                            </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px" id="tbbranch">
                    <span>Branch&nbsp;<span style="display: inline-block;">
                        <input id="txtbranch" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" /></span></span>
                </td>
            </tr>
              <tr id="txtnotecurrency">
                    <td class="col-sm-2" align="right" style="width: 18%">
                       Currency
                    </td>
                    <td style="width: 275px;" align="left" colspan="2">
                        <textarea id="txtCurrency" style="width: 300" class="form-control input-sm"></textarea>
                    </td>
                    </tr>
                      <tr id="trcon">
                 <td class="col-sm-2" align="right" style="width: 270px">
                    Concession Amount&nbsp;</td>
                    <td>
                    <input id="txtconcessionamount" onfocus="DoFocus(this);"  onblur="onblurCalculation(this);" style="width: 145px;"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" value="0.00" disabled="disabled" />
                
                </td>
               
                    <td class="col-sm-2" align="right" style="width: 18%">
                       Concession
                    </td>
                    <td style="width: 275px;" align="left" colspan="2">
                        <textarea id="txtconcessionarea" style="width: 300" class="form-control input-sm" disabled="disabled"></textarea>
                    </td>
              </tr>
            <tr>
                <td colspan="3" style="height: 5px; background-color: Silver; color: Red; font-weight: bold;
                    font-size: large;" align="center" id="tdremarks">
                </td>
            </tr>
            <tr>
                <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertFormadmission();" />
                    <input class="button" id="btnview" value="Print" type="button" onclick="ShowmodaldialogueBox();"
                        disabled="disabled" style="width: 130px;" />
                        <input class="fa fa-whatsapp btn btn-success" id="btnmoti" value=" &#xf232; Send Whatsapp" type="button" onclick="chalnikal();"
                      disabled="disabled" style="font-size:18px;"/> 
                    <%--<input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" <%--onclick="OnRadioClick(rbtnew);--%> onclick="location.reload();" />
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
