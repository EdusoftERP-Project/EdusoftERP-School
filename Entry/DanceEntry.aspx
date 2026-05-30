<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="DanceEntry.aspx.cs" Inherits="Entry_DanceEntry"  %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
        {
            color: #E8FAFA;
        }
        a:hover
        {
            color: #ABD5DA;
            text-decoration: none;
        }
    </style>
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
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            window.onload = function () {
                $("#change1").hide();
                document.getElementById("btnview").disabled = true;
                // $("#rdcash").checked(true);
            }
            $('#cheque').hide();
            $('#tddd').hide();
            $('#cash').hide();
            $('#cheque').hide();
            $('#cheque1').hide();
            $('#cheque2').hide();
            $('#cheque3').hide();
            $('#cheque4').hide();
            $('#cheque5').hide();
            fnGetBankName();

            var jq = jQuery.noConflict();
            GetMenuSubmDetails("6");
            $('#txtfeepaid').prop('disabled', 'disabled');
            $('#txtchequedate')[0].value = fngetDate();
            //            $('#btnDelete').hide();
            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "", "#btnview", "");
            fnAccessApply(Controlarr);
            //            $('#txtchequedate').datepicker({
            //                showOn: "button",
            //                buttonImage: "../Images/calendar.gif",
            //                buttonImageOnly: true,
            //                buttonText: "Select date",
            //                dateFormat: 'dd/mm/yy'
            //            });

            //            $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            var array;

            array = new Array("A", "B", "C", "D");
            autocomplete($('#txtdivision'), array);
            $('#txtbalance')[0].value = "0.00";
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
                    url: "DanceEntry.aspx/GetStudentCodeFromRef",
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
            $("#rbtexisting").click(function () {
                ($(this).is(":checked"))
                {
                    $("#change1").show();
                    $("#change").hide();
                }
            });
            $("#rbtnew").click(function () {
                ($(this).is(":checked"))
                {
                    $("#change").show();
                    $("#change1").hide();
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
            $('#txtreceiptno').bind('keyup', function (e) {
                if ($('#txtreceiptno')[0].value != "") {
                    if ($('#txtreceiptno')[0].value.length >= 1) {
                        fngetReceiptNo($('#txtreceiptno'));
                    }
                }
            });

            //$("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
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
                        jAlert('Please enter student code', 'Alert', function (r) {
                            $('#txtapplicant').focus();
                        });
                        return;
                    }
                    else
                        fnenternewkeyword();
                }
            });
            $('#txtreceiptno').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtreceiptno')[0].value == "") {
                        jAlert('Please enter receipt no', 'Alert', function (r) {
                            $('#txtreceiptno').focus();
                        });
                        return;
                    }
                    else {
                        fnGetExistingReceiptDetails();
                    }
                }
            });
            $('#txtnoofmonth').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    $('#txtfeepaid').focus();
                }
            });

            $('#txtapplicant').focus();
        });

        var previousmonth = 0, paid = 0, hiddenduration = 12, hiddenprevious = 0, hiddenDateMonth = "", hiddenisbounce = 0,
        registerdate = "";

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
        function fnGetMonth() {
            if (parseInt(hiddenprevious) == "" || parseInt(hiddenprevious) == null) {
                hiddenprevious = 0;
            }
            var month = new Array();
            month[0] = "Jan";
            month[1] = "Feb";
            month[2] = "Mar";
            month[3] = "Apr";
            month[4] = "May";
            month[5] = "Jun";
            month[6] = "Jul";
            month[7] = "Aug";
            month[8] = "Sep";
            month[9] = "Oct";
            month[10] = "Nov";
            month[11] = "Dec";
            var x = 0;
            var d = new Date(registerdate);

            var dd = month[d.getMonth()];
            x = d.getMonth();
            //            x=5;
            var current = parseInt($('#txtnoofmonth')[0].value);
            var previous = parseInt(hiddenprevious) + x;
            if (parseInt(previous) > 11) {
                var aa = previous - 11 - 1;
                previous = aa;
            }
            var total = previous + current;
            var a;
            if ($('input[name=Chknewupdate]:checked').val() == "1") {
                var current = parseInt($('#txtnoofmonth')[0].value) * 1;
                total = previous + current;
            }
            if ($('input[name=Chknewupdate]:checked').val() == "2") {
                current = parseInt($('#txtnoofmonth')[0].value) * 1;
                previous = parseInt(hiddenprevious) - paid + x;
                total = previous + current;
                if (parseInt(previous) > 11) {
                    var aa = previous - 11 - 1;
                    previous = aa;
                }
            }
            for (var i = previous; i < total; i++) {
                if (i > 11)
                    a = i - 11 - 1;
                else
                    a = i;
            }

            var mm = month[previous];
            var nn = month[a];
            if (mm == nn)
                hiddenDateMonth = nn;
            else
                hiddenDateMonth = mm + "-" + nn;
        }
        function fngetdataOnStudentCodeEnter() {
            $.ajax({
                type: "POST",
                data: "{student:'" + $('#txtapplicant')[0].value + "'}",
                url: "DanceEntry.aspx/GetdetailsOnStudentEnter",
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
                                $('#txtbatchno')[0].value = msg.d[0].BatchCode;
                                $('#ddlclass').children('option').remove();
                                $("#ddlclass").append("<option>" + (msg.d[0].strClass) + "</option>");
                                $('#txtrollnumber')[0].value = msg.d[0].RollNumber;
                                $('#txtdivision')[0].value = msg.d[0].Division;
                                $('#txtactualmonth')[0].value = msg.d[0].Duration;
                                hiddenduration = msg.d[0].Duration;
                                $('#HiddenMobile')[0].value = msg.d[0].SelfMobile;
                                $('#ddldancetype').children('option').remove();
                                $("#ddldancetype").append("<option>" + (msg.d[0].DanceType) + "</option>");
                                $('#txtdancefee')[0].value = msg.d[0].DanceFee;
                                registerdate = msg.d[0].CreatedDate;
                                $('#hiddencode')[0].value = msg.d[0].strClass1;
                                hiddenprevious = msg.d[0].Dancemonth;
                                $('#txtprevious')[0].value = msg.d[0].Dancemonth;
                                if (parseInt(msg.d[0].BalanceFee) == "" || parseInt(msg.d[0].BalanceFee) == "null") {
                                    $('#hiddenbalance')[0].value = "0";
                                }
                                else {
                                    $('#hiddenbalance')[0].value = msg.d[0].BalanceFee;
                                }
                                $('#txtnetpayable')[0].value = parseFloat($('#hiddenbalance')[0].value) + parseFloat($('#txtdancefee')[0].value);

                                if ($('#hiddenbalance')[0].value != 0 && $('#hiddenbalance')[0].value >= 0)
                                    $('#tdremarks')[0].innerHTML = "This student has to pay penalty of " + msg.d[0].BalanceFee + " for cheque bounce.";
                                else {
                                    $('#tdremarks').empty();
                                }
                                if (parseInt(msg.d[0].Duration) == parseInt(msg.d[0].Dancemonth)) {
                                    jAlert('Paid full Dance fee.', 'Alert', function (r) {
                                        OnRadioClick($('#rbtnew')[0]);
                                    });
                                }
                                else
                                    $('#txtnoofmonth').focus();
                            }
                            else {
                                jAlert('Record not found', 'Alert', function (r) {
                                    $('#txtapplicant').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Student not register for dance', 'Alert', function (r) {
                                $('#txtapplicant').focus();
                            });
                            return;
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error Occured', 'Error Message', function (r) {
                        $('#txtapplicant').focus();
                    });
                }
            });
        }
        function OnDropdownChange(control) {
            if (control.value != "0") {
                if ($('#txtapplicant')[0].value == "") {
                    jAlert('Please enter student code', 'Alert', function (r) {
                        $('#txtapplicant').focus();
                    });
                    return;
                }
                if (control.id == "ddldancetype") {
                    fnGetdancefees();
                }
            }
            else {
                $('#txtdancefee')[0].value = "0.00";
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
            $.ajax({
                type: "POST",
                url: "DanceEntry.aspx/GetStudentCode",
                data: "{surname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = LTrim(RTrim(loc_array[0]));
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

            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:11,surname:'" + $(control)[0].value + "'}",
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
            var loc_array = $('#txtreceiptno')[0].value.split('|');
            $('#txtreceiptno')[0].value = loc_array[0];
            $.ajax
            ({
                type: "POST",
                url: "DanceEntry.aspx/GetExistingFeeEntryDetails",
                data: "{ReceiptNumber:'" + $('#txtreceiptno')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        AssignvalueTextBoxesReceiptDetails(msg);
                    }
                    else {
                        jAlert('Record not found', 'Alert', function (r) {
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
            $('#txtapplicant')[0].value = msg.d[0].StudentCode;
            $('#txtsurname')[0].value = msg.d[0].SurName;
            $('#txtname')[0].value = msg.d[0].Name;
            $('#txtfathername')[0].value = msg.d[0].FatherName;
            $('#txtgrnumber')[0].value = msg.d[0].GRNumber;
            $('#txtbatchno')[0].value = msg.d[0].BatchCode;
            $('#txtdivision')[0].value = msg.d[0].Division;
            $('#txtdancefee')[0].value = msg.d[0].dancefee;
            $('#HiddenMobile')[0].value = msg.d[0].SelfMobile;
            $('#ddldancetype').children('option').remove();
            $("#ddldancetype").append("<option>" + (msg.d[0].DanceType) + "</option>");
            $('#txtnoofmonth')[0].value = msg.d[0].num;
            $('#hiddencode')[0].value = msg.d[0].strClass1;

            if (msg.d[0].NativeAddress == "1") {
                $('#cheque').hide();
                $('#tddd').hide();
                $('#cheque1').hide();
                $('#cheque2').hide();
                $('#cheque3').hide();
                $('#cheque4').hide();
                $('#cheque5').hide();
                $('#cash').show();
                $('#txtnotecurrency').show();
                $('#rdcash').prop('checked', 'checked');
                $('#rdcheque').prop('checked', null);
                $('#Radio1').prop('checked', null);
            }
            else if (msg.d[0].NativeAddress == "2") {
                $('#cheque').show();
                $('#tddd').hide();
                $('#cheque1').hide();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').show();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '6');
                });
                $('#cash').hide();
                $('#txtnotecurrency').hide();
                $('#cheque').show();
                $('#cash').hide();
                $('#txtnotecurrency').hide();
                $('#rdcheque').prop('checked', 'checked');
                $('#rdcash').prop('checked', null);
                $('#Radio1').prop('checked', null);
            }
            else if (msg.d[0].NativeAddress == "3") {

                $('#cheque').hide();
                $('#tddd').hide();
                $('#cheque1').show();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').hide();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '16');
                });
                $('#cash').hide();
                $('#txtnotecurrency').hide();
                $('#Radio1').prop('checked', 'checked');
                $('#rdcheque').prop('checked', null);
                $('#rdcash').prop('checked', null);
            }
            else if (msg.d[0].NativeAddress == "4") {

                $('#cheque').hide();
                $('#tddd').show();
                $('#cheque1').hide();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').show();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '6');
                });
                $('#cash').hide();
                $('#txtnotecurrency').hide();
                $('#cheque').hide();
                $('#cash').hide();
                $('#txtnotecurrency').hide();
                $('#rddd').prop('checked', 'checked');
                $('#rdcash').prop('checked', null);
                $('#Radio1').prop('checked', null);
            }
            else if (msg.d[0].NativeAddress == "5") {
                $('#cheque').hide();
                $('#tddd').hide();
                $('#cheque1').show();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').hide();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '16');
                });
                $('#cash').hide();
                $('#txtnotecurrency').hide();
                $('#rdcard').prop('checked', 'checked');
                $('#rdcheque').prop('checked', null);
                $('#rdcash').prop('checked', null);
            }

            paid = msg.d[0].num;
            hiddenprevious = msg.d[0].PaidFeeNEW;
            registerdate = msg.d[0].CreatedDate;
            //            $('#hiddenpaid')[0].value=msg.d[0].num;
            $('#hiddenamount')[0].value = msg.d[0].Amount;
            if ($('#hiddenamount')[0].value == "") {
                $('#hiddenamount')[0].value = 0;
            }
            $('#txtactualmonth')[0].value = msg.d[0].Duration;
            $('#ddlclass').children('option').remove();
            $("#ddlclass").append("<option>" + (msg.d[0].strClass) + "</option>");
            $('#txtrollnumber')[0].value = msg.d[0].RollNumber;
            //            $('#txtnoofmonth')[0].value=msg.d[0].Month;
            $('#txtnetpayable')[0].value = parseFloat(msg.d[0].PaidFee);
            $('#txtprevious')[0].value = msg.d[0].PaidFeeNEW;
            previousmonth = msg.d[0].PaidFeeNEW;
            $('#txtfeepaid')[0].value = msg.d[0].PaidFee;
            $('#txtbalance')[0].value = msg.d[0].GrandBalance;
            $('#txtchequedate')[0].value = msg.d[0].ChequeDate;
            $('#txtchequeno')[0].value = msg.d[0].cheque;
            $('#txtbankname')[0].value = msg.d[0].BankName;
            $('#txtbranch')[0].value = msg.d[0].BranchName;
            $('#txtCurrency')[0].value = msg.d[0].GRNumber1;
            $('#txtdate')[0].value = msg.d[0].Acadmicyear;
            $('#txtreceiptno').attr('disabled', 'disabled');

            if (msg.d[0].SubCaste == 1) {
                jAlert('Cheque Bounce on this Receipt.', 'Enter Valid Date', function (r) {
                    OnRadioClick($('#rbtnew')[0]);
                });
            }
            else
                $('#txtnoofmonth').focus();
        }
        function DoColulationBlur(control) {
            fnGetMonth();
            if (control.value != "") {
                //                control.className = 'normalfld';
                if (control.id == "txtdiscount") {
                    $('#txtnetpayable')[0].value = parseInt($('#txttotalfee')[0].innerHTML) - parseInt($('#txtdiscount')[0].value);
                }
                else {
                    $('#txtbalance')[0].value = parseFloat($('#txtnetpayable')[0].value) - parseFloat($('#txtfeepaid')[0].value);
                }
            }
        }
        function OnRadioClick(ratio) {
            $('#tdremarks')[0].innerHTML = "";
            $('#table2 input:text').each(function (index) {
                var textbox = $(this)[0];
                if (textbox.alt == "")
                    textbox.value = "";
                else
                    textbox.value = "0.00";
            });
            $('#txtnetpayable')[0].value = "0.00";
            $('#txtnoofmonth')[0].value = "1";
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').prop('disabled', null);
            $('#btnview').attr('disabled', 'disabled');
            $('#ddldancetype').get(0).options.length = 0;
            $('#ddldancetype').get(0).options[0] = new Option("Select", "0");
            $('#txtnoofmonth')[0].value = ""
            $('#ddlclass').val("0");
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#txtreceiptno')[0].value = '000';
            $('#txtdancefee')[0].value = '';
            $('#txtdate')[0].value = fngetDate();
            if (ratio.value == "2") {
                $('#txtreceiptno').prop('readonly', null);
                $('#rbtexisting').attr('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                $('#txtreceiptno').focus();
                $('#txtnetpayable')[0].value = "0.00";
                $('#btnDelete').attr('disabled', null);
            }
            else {
                $('#btnDelete').attr('disabled', 'disabled');
                $('#btnsubmit')[0].value = "Submit";
                $('#txtreceiptno').attr('readonly', 'readonly');
                $('#rbtnew').attr('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#btnDelete').attr('disabled', 'disabled');
                $('#txtnetpayable')[0].value = "0.00";
               
            }
            $('#Table1 input:checkbox').each(function () {
                $(this).prop('checked', null);

            });
            $('#txtapplicant').attr('disabled', 'disabled');
            $('#txtpaidfee').attr('disabled', 'disabled');
        }
        function onBlurvalidation(obj) {
            //            obj.className = 'normalfld';
            if (obj.value == "") {
                if (obj.id == "txtreceiptno") {
                    jAlert('Please enter receipt no.', 'Alert', function (r) {
                        $('#txtreceiptno').focus();
                    });
                    return
                }
                if (obj.id == "txtbatchno") {
                    jAlert('Please enter Section.', 'Alert', function (r) {
                        $('#txtbatchno').focus();
                    });
                    return
                }
                if (obj.id == "txtfeepaid") {
                    jAlert('Please enter full amount.', 'Alert', function (r) {
                        $('#txtfeepaid').focus();
                    });
                    return
                }
            }
        }
        function checkLength(el) {
            if (el[0].value.length != 6) {
                jAlert('Please enter 6 digit value.', 'Alert', function (r) {
                    $('#txtchequeno').focus();
                });
                return;
            }
        }
        function InsertupdateDanceFee() {
            if ($('#txtapplicant')[0].value == "") {
                jAlert('Please enter student code', 'Alert', function (r) {
                    $('#txtapplicant').focus();
                });
                return;
            }
            if ($('#txtfeepaid')[0].value == "") {
                jAlert('Please enter full amount.', 'Alert', function (r) {
                    $('#txtfeepaid').focus();
                });
                return;
            }
            $('#btnsubmit').attr('disabled', 'disabled');
            var ListDetails = [$('#txtapplicant')[0].value,
                               $('#txtgrnumber')[0].value,
                               $('#txtbatchno')[0].value,
                               $('#txtrollnumber')[0].value,
                               $('#txtfeepaid')[0].value, //4
                               "",
                               10,
                               null,
                               $('#txtchequedate')[0].value, //8
                               $('#txtchequeno')[0].value,
                             //  $('#txtbankname')[0].value,
                               $('#txtbankname option:selected').text(),
                               $('#txtbranch')[0].value,
                               $('#txtreceiptno')[0].value, //12
                               $('input[name="Chknewupdate"]:checked').val(),
                               $('#txtbalance')[0].value,
                               $('#txtnoofmonth')[0].value,
                               $('#txtdivision')[0].value, //16
                               $('#ddlclass').text(),
                               0, //comp fee
                               0, //term fee2
                               $('#txtdancefee')[0].value, // 20
                               $('#txtdate')[0].value,
                               $('#ddldancetype option:selected').text(),
                               $('#hiddenbalance')[0].value, //23
                               $('#hiddencode')[0].value,
                               $('#HiddenMobile')[0].value,
                                 $('#txtCurrency')[0].value,
                                 $("input[name='radiobutton1']:checked").val()
                               ]; //22
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "DanceEntry.aspx/InsertupdateDanceFee",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                switch ($('input[name=Chknewupdate]:checked').val()) {
                                    case "1":
                                        jAlert('Dance fee Details inserted.\n&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Receipt Number:' + msg.d, 'Alert', function (r) {
                                            $('#txtreceiptno')[0].value = msg.d;
                                            $('#btnview').prop('disabled', null);
//                                            $('#btnaddmobile').css('display', 'inline');
//                                            $('#btnaddemail').css('display', 'inline');
                                            $('#btnview').focus();
                                        });
                                        break;
                                    case "2":
                                        jAlert('Dance fee Details updated.', 'Alert', function (r) {
                                            $('#btnview').prop('disabled', null);
//                                            $('#btnaddmobile').css('display', 'inline');
//                                            $('#btnaddemail').css('display', 'inline');
                                            $('#btnview').focus();
                                        });
                                        break;
                                    default:
                                        jAlert('Dance fee Details not updated.', 'Alert', function (r) {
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
                            jAlert('Error occured while inserting Dance fee  details', 'Error Message', function (r) {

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
                jAlert(alerts, 'Alert', function (r) {
                    $('#btnDelete').prop('disabled', 'disabled');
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
               $('#txtbatchno')[0].value,
               $('#txtrollnumber')[0].value,
               $('#ddlclass option:selected').val(),

            ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax
            ({
                type: "POST",
                url: "DanceEntry.aspx/DelDanceReceptCS",
                data: jsonText,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "null" && msg.d != null) {
                            switch (msg.d) {
                                case "100":
                                    jAlert('Dance Fee receipt Deleted.', 'Alert', function (r) {
                                        OnRadioClick($('#rbtnew')[0]);
                                    });
                                    break;
                                case "150":
                                    jAlert('Dance Fee receipt Not Deleted.', 'Alert', function (r) {
                                        $('#btnsubmit').prop('disabled', 'disabled');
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
        function ShowmodaldialogueBox() {
            $.ajax({
                type: "POST",
                url: "DanceEntry.aspx/ViewFile",
                data: "{ReceiptNo:'" + $('#txtreceiptno')[0].value + "',month:'" + hiddenDateMonth + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../Entry/ReceiptViewer.aspx?FileName=DanceFeeReceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function onblurCalculation(fld) {
            if ($('#txtfeepaid')[0].value == "")
                $('#txtfeepaid')[0].value = "0.00";
            if (fld.value == "") {
                if (fld.id == "txtnoofmonth") {
                    fld.value = "1";
                    fld.focus();
                }
                else
                    fld.value = "0.00";
            }
            else {
                //                fld.className = 'normalfld';
                fnGetMonth();
                if ($('input[name="Chknewupdate"]:checked').val() == "1") {

                    if (parseInt($('#txtnoofmonth')[0].value) + parseInt(hiddenprevious) > parseInt($('#txtactualmonth')[0].value)) {
                        jAlert((parseInt($('#txtactualmonth')[0].value) - parseInt(hiddenprevious)) + ' no of months only pending.', 'Alert', function (r) {
                            $('#txtnoofmonth')[0].value = "1";
                            $('#txtnoofmonth').focus();
                        });
                        return;
                    }
                    $('#txtnetpayable')[0].value = parseFloat($('#hiddenbalance')[0].value) + (parseFloat($('#txtdancefee')[0].value) * parseFloat($('#txtnoofmonth')[0].value));
                    $('#txtfeepaid')[0].value = parseFloat($('#hiddenbalance')[0].value) + (parseFloat($('#txtdancefee')[0].value) * parseFloat($('#txtnoofmonth')[0].value));
                    $('#txtbalance')[0].value = parseFloat($('#hiddenbalance')[0].value) + (parseFloat($('#txtdancefee')[0].value) * parseFloat($('#txtnoofmonth')[0].value));
                }
                if ($('input[name="Chknewupdate"]:checked').val() == "2") {
                    if (parseInt(paid) != parseInt($('#txtnoofmonth')[0].value)) {
                        if (parseInt(paid) > parseInt($('#txtnoofmonth')[0].value)) {
                            $('#txtprevious')[0].value = parseInt(previousmonth) - parseInt($('#txtnoofmonth')[0].value);
                        }
                        if (parseInt(paid) < parseInt($('#txtnoofmonth')[0].value)) {
                            $('#txtprevious')[0].value = parseInt(previousmonth) - paid + parseInt($('#txtnoofmonth')[0].value);
                        }
                        if (parseInt($('#txtprevious')[0].value) > parseInt($('#txtactualmonth')[0].value)) {
                            jAlert(parseInt($('#txtactualmonth')[0].value) - parseInt(previousmonth) + ' Month Fee Pending.', 'Error Message', function (r) {
                                $('#txtnoofmonth')[0].value = parseInt(paid);
                                $('#txtprevious')[0].value = parseInt(previousmonth);
                                $('#txtnoofmonth').focus();
                            });
                            return;
                        }
                    }
                    $('#txtnetpayable')[0].value = parseFloat($('#hiddenamount')[0].value) + (parseFloat($('#txtdancefee')[0].value) * parseFloat($('#txtnoofmonth')[0].value));
                    $('#txtbalance')[0].value = parseFloat($('#hiddenamount')[0].value) + (parseFloat($('#txtdancefee')[0].value) * parseFloat($('#txtnoofmonth')[0].value));
                }

                if (parseFloat($('#txtfeepaid')[0].value) != "0.00" && parseFloat($('#txtfeepaid')[0].value) != "") {
                    $('#txtbalance')[0].value = parseFloat($('#txtnetpayable')[0].value) - parseFloat($('#txtfeepaid')[0].value);
                }
            }
            if (parseFloat($('#txtfeepaid')[0].value + ".00") != parseFloat($('#txtnetpayable')[0].value) && parseFloat($('#txtnetpayable')[0].value) > "0") {
                if (parseFloat($('#txtfeepaid')[0].value) != parseFloat($('#txtnetpayable')[0].value)) {
                    jAlert('Please enter full amount.', 'Alert', function (r) {
                        $('#txtfeepaid').focus();
                        $('#txtfeepaid')[0].value = "0.00";
                    });
                    return;
                }
            }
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


        function fnradiopayment(ratio) {
            debugger;
            if (ratio.value == "1") {
                $('#cheque').hide();
                $('#tddd').hide();
                $('#cheque1').hide();
                $('#cheque2').hide();
                $('#cheque3').hide();
                $('#cheque4').hide();
                $('#cheque5').hide();
                $('#cash').show();
                $('#txtnotecurrency').show();
            }
            else if (ratio.value == "2") {

                document.getElementById('txtchequeno').value = '';
                $('#cheque').show();
                $('#tddd').hide();
                $('#cheque1').hide();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').show();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '6');
                });
                $('#cash').hide();
                $('#txtnotecurrency').hide();
                $('#cheque').show();
                $('#cash').hide();
                $('#txtnotecurrency').hide();
            }
            else if (ratio.value == "3") {
                document.getElementById('txtchequeno').value = '';
                $('#cheque').hide();
                $('#tddd').hide();
                $('#cheque1').show();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').hide();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '16');
                });
                $('#cash').hide();
                $('#txtnotecurrency').hide();
            }
            else if (ratio.value == "4") {

                document.getElementById('txtchequeno').value = '';
                $('#cheque').hide();
                $('#tddd').show();
                $('#cheque1').hide();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').show();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '6');
                });
                $('#cash').hide();
                $('#txtnotecurrency').hide();
                $('#cheque').hide();
                $('#cash').hide();
                $('#txtnotecurrency').hide();
            }
            else if (ratio.value == "5") {
                document.getElementById('txtchequeno').value = '';
                $('#cheque').hide();
                $('#tddd').hide();
                $('#cheque1').show();
                $('#cheque2').show();
                $('#cheque3').show();
                $('#cheque4').show();
                $('#cheque5').hide();
                $(document).ready(function () {
                    $("#txtchequeno").attr('maxlength', '16');
                });
                $('#cash').hide();
                $('#txtnotecurrency').hide();
            }
        }



        function fnGetBankName() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "DanceEntry.aspx/getbankname",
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



       
    </script>
    <script type="text/javascript">

    </script>
     <input type="hidden" id="HiddenMobile" enableviewstate="true" />
    <input type="hidden" id="hiddenisbounce" enableviewstate="true" />
    <input type="hidden" id="hiddenbalance" enableviewstate="true" />
    <input type="hidden" id="hiddenamount" enableviewstate="true" />
    <input type="hidden" id="hiddeninsert" enableviewstate="true" />
    <input type="hidden" id="hiddencode" enableviewstate="true" />
         <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a>
        <a  id="myfancymail"
            style="display: none;" href="../Email/Single_MAIL.aspx">
        </a>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Day Boarding >> <B>Fees Entry </B></span>
    <div  class="header" style="padding-left: 5%; height: 30px; display:none;">
        <table style="width: 80%; font-size: 16px;" align="center">
            <tr>
               <td id="g6"> <%--style="display: none;"--%>
                    <a href="AllFeeEntry.aspx">
                        <input type="radio" value="9" id="rbtmonth"  class="inputRadio"
                            name="menu" onclick="window.open('AllFeeEntry.aspx','_self');" />&nbsp;&nbsp;FEE</a>&nbsp;&nbsp;
                </td>
                 <td id="fjhdf" style="display: none;">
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
                        <input type="radio" value="5" id="rbtuniform" class="inputRadio" name="menu" onclick="window.open('UniformFee.aspx','_self');" />&nbsp;&nbsp;UNIFORM</a>&nbsp;&nbsp;
                </td>
                <td id="g15"> <%--style="display: none;"--%>
                    <a href="BusFee.aspx">
                        <input type="radio" value="11" id="rbtbus" class="inputRadio" name="menu" onclick="window.open('BusFee.aspx','_self');" />&nbsp;&nbsp;BUS</a>&nbsp;&nbsp;
                </td>
                <td id="g16"> <%--style="display: none;"--%>
                    <a href="DanceEntry.aspx">
                        <input type="radio" value="10" id="rbtdance"  checked="checked" class="inputRadio" name="menu" onclick="window.open('DanceEntry.aspx','_self');" />&nbsp;&nbsp; DAY BOARDING</a>
                </td>
            </tr>
        </table>
    </div>
    <div class="header" style=" color:White;padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADD&nbsp;<input type="radio" value="2" id="rbtexisting"
                class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;UPDATE
                </center>
    </div>
    <div class="form">
        <table id="table2" class="data-table" style="width: 100%">
            <tr>
                <td colspan="5" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Date&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 145px;"
                        class="form-control input-sm" />
                </td>
                
                  <td align="left" colspan="2" rowspan="2" id="change">
                    <div style="font-weight: bold; width:80%; font-size: 12px; text-align: center;">
                      <%--  Enter student id for existing student details in applicant textbox.</div>--%>
                     <span style="font-size:medium;"> Put</span> <span style="color:Green; font-size:medium;"> Student Code </span>   <span style="font-size:medium;"> for </span><span style="color:blue; font-size:medium;"> Existing Student Details </span><span style="font-size:medium;"> in </span> <span style="color:Red; font-size:medium;"> Applicant Textbox </span></div>
              
                </td>
                 <td align="left" colspan="2" rowspan="2" id="change1">
                    <div class="summary-sky-color" style="font-weight: bold; width:80%; font-size: 12px; text-align: center;">
                      <%--  Enter student id for existing student details in applicant textbox.</div>--%>
                     <span style="font-size:medium;"> Enter</span> <span style="color:Green; font-size:medium;"> Receipt No</span>   <span style="font-size:medium;"> for </span><span style="color:blue; font-size:medium;"> Receipt Information </span></div>
              
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Receipt No&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtreceiptno" onfocus="DoFocus(this);" style="width: 145px;" onblur="onBlurvalidation(this);"
                        class="form-control input-sm" readonly="readonly" value="000" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Applicant&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtapplicant" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                <td style="width: 270px" align="center">
                    <input id="txtsurname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 200px; " disabled="disabled" />
                </td>
                <td style="width: 270px" align="center">
                    <input id="txtname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 200px; " disabled="disabled" />
                </td>
                <td style="width: 270px" align="center">
                    <input id="txtfathername" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 200px; " disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Section &nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtbatchno" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" disabled="disabled">
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                    SurName&nbsp;&nbsp;
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                    &nbsp;&nbsp; Student Name&nbsp;&nbsp;
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                    &nbsp;&nbsp; Father Name&nbsp;&nbsp;
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Division&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtdivision" style="width: 145px;" onfocus="DoFocus(this);" class="form-control input-sm"
                        maxlength="1" disabled="disabled" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    Standard&nbsp;&nbsp;<span style="display: inline-block;">
                        <select id="ddlclass" style="width: 145px" disabled="disabled" class="form-control input-sm">
                            <option>Select</option>
                        </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    GR No&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtgrnumber" onfocus="DoFocus(this);" style="width: 145px" onblur="DoBlur(this);"
                            class="form-control input-sm" disabled="disabled"  />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    Roll No&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtrollnumber" onfocus="DoFocus(this);" style="width: 145px" onblur="DoBlur(this);"
                            class="form-control input-sm" disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Month To Pay&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtactualmonth" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Previous Paid&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtprevious" onfocus="DoFocus(this);" style="width: 145px" disabled="disabled"
                            class="form-control input-sm" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Day Boarding Type&nbsp;&nbsp;<span style="display: inline-block;">
                        <select id="ddldancetype" style="width: 145px" disabled="disabled" class="form-control input-sm">
                            <option>Select</option>
                        </select></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Day Boarding fee&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtdancefee" onfocus="DoFocus(this);" style="width: 145px" onblur="DoBlur(this);"
                            class="form-control input-sm" disabled="disabled" /></span></span>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Net Fee&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtnetpayable" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" disabled="disabled" value="0.00" 
                        onkeydown="fnNumericvalidation(this);" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>No Of Month&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtnoofmonth" onfocus="DoFocus(this);" onblur="onblurCalculation(this);"
                            style="width: 145px" value="1" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Fee Paid&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtfeepaid" onfocus="DoFocus(this);" onblur="onblurCalculation(this);"
                            style="width: 145px" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                            value="0.00" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Balance Fee&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtbalance" onfocus="DoFocus(this);" onblur="DoColulationBlur(this);"
                            class="form-control input-sm" disabled="disabled" value="0.00" style="
                            width: 145px" onkeydown="fnNumericvalidation(this);" /></span></span>
                </td>
                 <tr>
                 <td style="text-align: center;" colspan="5">
                        <input type="radio" id="rdcash" value="1" name="radiobutton1" onclick="fnradiopayment(this)"
                            checked="checked" />CASH&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                          
                            <input type="radio" id="rdcheque"
                                value="2" name="radiobutton1" onclick="fnradiopayment(this)" />
                                CHEQUE/DD&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                  <span style="display:none;"><input type="radio" id="Radio1" value="3" name="radiobutton1" onclick="fnradiopayment(this)"
                             />ONLINE&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                             
                            <span style="display:none;"> <input type="radio" id="rddd"
                                value="4" name="radiobutton1" onclick="fnradiopayment(this)" />
                                DD &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>

                                  <input type="radio" id="rdcard" value="5" name="radiobutton1" onclick="fnradiopayment(this)"
                             />UPI 
                             
             </td>
            </tr>
            <tr>
              <tr>
               <td class="col-sm-2" align="right" style="width: 15%" id="cheque">
                    Cheque No&nbsp;
                </td>
                <td class="col-sm-2" align="right" style="width: 15%" id="tddd">
                    DD No&nbsp;
                </td>
                 <td class="col-sm-2" align="right" style="width: 15%" id="cheque1">
                    Refrence No&nbsp;
                </td>
                <td style="width: 138px" id="cheque2">
                    <input id="txtchequeno" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" maxlength="6" />
                </td>
                 <td class="col-sm-2" align="right" style="width: 270px" id="cheque3">
                    <span> Date&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtchequedate" onfocus="DoFocus(this);" style="width: 145px" onblur="DoBlur(this);"
                            class="form-control input-sm" /></span></span>
                </td>
                  <td class="col-sm-2" align="right" style="width: 270px" id="cheque4">
                    <span>Bank&nbsp;&nbsp;<span style="display: inline-block;">
                        <%--<input id="txtbankname" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" />--%>
                            
                            <select id="txtbankname" style="width: 145px;" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>

                            </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px" id="cheque5">
                    <span>Branch&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtbranch" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 145px"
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
            <tr>
                <td colspan="3" style="height: 5px; background-color: Silver; color: Red; font-weight: bold;
                    font-size: large;" align="center" id="tdremarks">
                </td>
            </tr>
            <tr>
                <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="InsertupdateDanceFee();" />
                    <input class="button" id="btnview" value="Print" type="button" onclick="ShowmodaldialogueBox();"
                        disabled="disabled" style="width: 130px;" />
                    <%--<input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="window.location='../Entry/DanceEntry.aspx'" />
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
