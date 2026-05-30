<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
CodeFile="AllFeeEntry.aspx.cs" Inherits="Entry_AllFeeEntry" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
     <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/font-awesome/4.4.0/css/font-awesome.min.css">
    <style>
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
        .style1
        {
            width: 14px;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
           /* jAlert('Put student code, then press enter key', 'Information Message', function (r) {*/
                $('#txtapplicant').focus();
/*            });*/
            $('#trdiscountreason').hide();
            $('#txtdiscountreason').hide();
            //            GetMenusDetails();
            fnGetBankName();          
            $('#btnview').attr('disabled', true);          

            //            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "", "#btnview", "");
            //            fnAccessApply(Controlarr);


            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "", "");
            fnAccessApply(Controlarr);


            $('#txtapplicant').focus();
            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            var Access = '<%= Session["Access"] %>';
            $('#txtapplicant').bind('keyup', function (e) {
                if ($('#txtapplicant')[0].value != "") {
                    if ($('#txtapplicant')[0].value.length >= 1) {
                        fngetStudentCode($('#txtapplicant'));
                       // $('#txtdate').attr('disabled', 'disabled');
                    }
                }

            });
            var User = '<%=Session["UserName"]%>';
            if (User.toLowerCase().trim() !== "admin" && User.toUpperCase().trim() !== "SUPERADMIN" && User.toLowerCase().trim() !== "superadmin") {
            //if (User !== "Admin" || User !== "Superadmin") {
                debugger;
                $('#rbtexisting').attr('disabled', 'disabled');
            }

            $("#rbtexisting").click(function () {
                ($(this).is(":checked"))
                {
                    $("#change1").show();
                    $("#change").hide();

                }

            });

            $('#txtdiscountreason').hide();
            $('#tdbank').hide();
            $('#tdbank1').hide();
            $('#tdbranch').hide();
            $('#tdbranch1').hide();
            $('#cheque').hide();
            $('#cash').show();
            $('#Tr1').hide();
            $('#tdbranch').hide();
            $('#tdate').hide();
            $('#tdate2').hide();
            $('#tdate1').hide();
            $('#txtbankname1').hide();
            $("#change1").hide();

            $('#txtnotecurrency').show();

            $("#txtnoofmonth").on('change', function () {

                if ($('#txtnoofmonth')[0].value < 6) {
                    $('#Checkbox19').prop('checked', 'checked');
                    $('#Checkbox14').prop('checked', false);
                    $('#txttermfee')[0].value = $('#HiddenTermFeeI')[0].value;
                    onblurCalculation(this);
                }
                else {
                    $('#Checkbox19').prop('checked', 'checked');
                    $('#Checkbox14').prop('checked', 'checked');
                    $('#txttermfee')[0].value = parseFloat($('#HiddenTermFeeI')[0].value) + parseFloat($('#HiddenTermFee')[0].value);
                    onblurCalculation(this);
                }
            });


            $("#txtnoofmonth").blur(function () {
                if ($('#Checkbox18').is(':checked')) {
                    if (parseFloat($('#txtnoofmonth')[0].value) == "0" || $('#txtnoofmonth')[0].value == "") {
                        jAlert('Please enter no of Tuition month', 'Information Message', function (r) {
                            $('#txtnoofmonth').focus();
                        });
                        return;
                    }
                }
            });


            //            $('#txtdiscount').bind('keyup' {
            //            if ($('#txtdiscount')[0].value != "")
            //            {
            //            }
            //            });

            $('#txtreceiptno').bind('keyup', function (e) {
                if ($('#txtreceiptno')[0].value != "") {
                    if ($('#txtreceiptno')[0].value.length >= 1) {
                        fngetReceiptNo($('#txtreceiptno'));
                    }
                }
            });
            $("#txtcompmonth").blur(function () {
                if ($('#Checkbox13').is(':checked')) {
                    if (parseFloat($('#txtcompmonth')[0].value) == "0" || $('#txtcompmonth')[0].value == "") {
                        jAlert('Please enter no of Computer month', 'Information Message', function (r) {
                            $('#txtcompmonth').focus();
                        });
                        return;
                    }
                }
            });
            $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtchequedate")[0].value = fngetDate();

            //            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdate").click(function () {
                return validateDate($("#txtdate")[0].value, "#txtdate");
            });


            $('#txtchequeno').blur(function () {
                if ($('#txtchequeno')[0].value.length > 2) {
                    if ($('#txtchequeno')[0].value.length < 6) {
                        jAlert('Please enter proper cheque no.', 'Information Message', function () {
                            $('#txtchequeno').focus();
                        });
                    }
                }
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
                        $('#txtapplicant').bind('keydown', function (e) {
                            var key = e.which;
                            if (key == 13) {
                                e.preventDefault();
                                if ($('#txtapplicant')[0].value == "") {
                                    jAlert('Please student code', 'Information Message', function (r) {
                                        $('#txtapplicant').focus();
                                    });
                                    return;
                                }
                                else
                                    fnenternewkeyword();
                                    //fnGetStudentRef();
                            }
                        });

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
            $('#txtbankname').bind('keyup', function (e) {
                if ($('#txtbankname')[0].value.length >= 1) {
                    fngetbankname($('#txtbankname'));
                }
            });

            //        if("<%= Session["UserName"]%>"!="admin")
            //        {
            //        $('#txtapplicant').attr('disabled','disabled');
            //        }

            $("#Checkbox20").click(function () {
                debugger;
                if ($(this).is(":checked")) {
                    $("#txtdiscount").removeAttr("disabled");
                    $("#trdiscountreason").show();
                    $("#txtdiscountreason").show();
                    $("#txtdiscount").focus();
                } else {
                    $("#txtdiscount").attr("disabled", "disabled");
                    $("#trdiscountreason").hide();
                    $("#txtdiscountreason").hide();
                }
            });

        });
        var ExamAdm = 0, ExamFee = 0, EX1 = 0, EX2 = 0, hiddenDateMonthTui = "", hiddenDateMonthCom = "", paid = 0, onclikTui = 0, onclikCom = 0, TotalFee = 0,
        Installpaid = 0, PreviousInspaid = 0, Tuimon = 0;
        function fnenternewkeyword() {
            if ($('#txtapplicant')[0].value.length < 5) {
                if ($('input[name="Chknewupdate"]:checked').val() == "1")
                    fngetdataOnStudentCodeEnter();
            }
        }
        function fngetReceiptNo(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:25,surname:'" + $(control)[0].value + "'}",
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

        function fnGetStudentRef() {
            debugger;
            //alert('crap');
            $.ajax({
                type: "POST",
                url: "AllFeeEntry.aspx/GetStudentCodeFromRef",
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
        function fngetbankname(ratio) {
            debugger;
            $.ajax({
                type: "POST",
                url: "AllFeeEntry.aspx/getbankname",
                data: "{bankname:'" + $('#txtbankname')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    $('#txtbankname').autocomplete({
                        source: msg.d,
                        selectFirst: true,
                        select: function (event, ui) {
                            debugger;
                            var loc_array = ui.item.value.split('|');
                            $('#txtbankname')[0].value = LTrim(RTrim(loc_array[1]));
                            return false;
                        }


                    });
                },

                erroe: function (msg) { }
            });
        }
        function fngetStudentCode(control) {
            $.ajax({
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
			        $('#txtapplicant').prop('disabled', 'disabled');
			        fngetdataOnStudentCodeEnter();
			        GetArrearsdata();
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
        function fnGetMonth() {
            var currentTui = 0, previousTui = 0, currentCom = 0, previousCom = 0;
            if (parseInt($('#HiddenTuiMonth')[0].value) == "" || parseInt($('#HiddenTuiMonth')[0].value) == null) {
                $('#HiddenTuiMonth')[0].value = 0;
            }
            if (parseInt($('#HiddenComMonth')[0].value) == "" || parseInt($('#HiddenComMonth')[0].value) == null) {
                $('#HiddenComMonth')[0].value = 0;
            }
            var month = new Array();
            month[1] = "Jan"; month[2] = "Feb"; month[3] = "Mar"; month[4] = "Apr"; month[5] = "May"; month[6] = "Jun";
            month[7] = "Jul"; month[8] = "Aug"; month[9] = "Sep"; month[10] = "Oct"; month[11] = "Nov"; month[12] = "Dec";

            currentTui = parseInt($('#txtnoofmonth')[0].value);
            previousTui = parseInt($('#HiddenTuiMonth')[0].value) + 6;
            currentCom = parseInt($('#txtcompmonth')[0].value);
            previousCom = parseInt($('#HiddenComMonth')[0].value) + 6;
            if ($('#Checkbox18').is(':checked')) {
                if (parseInt(previousTui) > 12) {
                    var aa = previousTui - 12;
                    previousTui = aa;
                }
                var totalTui = previousTui + currentTui;
                var a;
                if ($('input[name=Chknewupdate]:checked').val() == "1") {
                    var currentTui = parseInt($('#txtnoofmonth')[0].value) * 1;
                    totalTui = previousTui + currentTui;
                }
                if ($('input[name=Chknewupdate]:checked').val() == "2") {
                    currentTui = parseInt($('#txtnoofmonth')[0].value) * 1;
                    previousTui = parseInt($('#HiddenTuiMonth')[0].value) - Tuimon + 6;
                    if (parseInt(previousTui) > 12) {
                        var aa1 = previousTui - 12;
                        previousTui = aa1;
                    }
                    totalTui = previousTui + currentTui;
                }
                for (var i = previousTui; i < totalTui; i++) {
                    if (i > 12)
                        a = i - 12;
                    else
                        a = i;
                }
                var d = new Date();
                var mm = month[previousTui];
                var nn = month[a];
                if (mm == nn)
                    hiddenDateMonthTui = nn;
                else
                    hiddenDateMonthTui = mm + "-" + nn;
            }
            if ($('#Checkbox13').is(':checked')) {
                if (parseInt(previousCom) > 12) {
                    var aa = previousCom - 12;
                    previousCom = aa;
                }
                var totalCom = previousCom + currentCom;
                var a;
                if (parseInt($('#HiddenCompduration')[0].value) == "12") {
                    currentCom = parseInt($('#txtcompmonth')[0].value) * 1;
                }
                else if (parseInt($('#HiddenCompduration')[0].value) == "4") {
                    currentCom = parseInt($('#txtcompmonth')[0].value) * 3;
                }
                else if (parseInt($('#HiddenCompduration')[0].value) == "2") {
                    currentCom = parseInt($('#txtcompmonth')[0].value) * 6;
                }
                else if (parseInt($('#HiddenCompduration')[0].value) == "1") {
                    currentCom = parseInt($('#txtcompmonth')[0].value) * 12;
                }
                if ($('input[name=Chknewupdate]:checked').val() == "1") {
                    totalCom = previousCom + currentCom;
                }

                if ($('input[name=Chknewupdate]:checked').val() == "2") {
                    if (parseInt($('#HiddenCompduration')[0].value) == "12") {
                        previousCom = parseInt($('#HiddenComMonth')[0].value) - paid + 6;
                    }
                    else if (parseInt($('#HiddenCompduration')[0].value) == "4") {
                        previousCom = parseInt($('#HiddenComMonth')[0].value) - (paid * 3) + 6;
                    }
                    else if (parseInt($('#HiddenCompduration')[0].value) == "2") {
                        previousCom = parseInt($('#HiddenComMonth')[0].value) - (paid * 6) + 6;
                    }
                    else if (parseInt($('#HiddenCompduration')[0].value) == "1") {
                        previousCom = parseInt($('#HiddenComMonth')[0].value) - (paid * 12) + 6;
                    }
                    totalCom = previousCom + currentCom;
                    if (parseInt(previousCom) > 12) {
                        var aa = previousCom - 12;
                        previousCom = aa;
                    }
                }
                for (var i = previousCom; i < totalCom; i++) {
                    if (i > 12)
                        a = i - 12;
                    else
                        a = i;
                }
                var d = new Date();
                var mm = month[previousCom];
                var nn = month[a];
                if (mm == nn) {
                    hiddenDateMonthCom = nn;
                }
                else {
                    hiddenDateMonthCom = mm + "-" + nn;
                }
            }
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
            var Access = '<%= Session["Access"] %>';
            $('#Table1 input:checkbox').each(function () {
                $(this).attr('checked', null);
            });
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            if (ratio.value == "1") {
                $('#rbtnew').prop('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#btnsubmit')[0].value = "Submit";
                $('#txtapplicant').focus();
                $('#txtreceiptno').attr('readonly', 'readonly');
            }
            else if (ratio.value == "2") {
                $('#txtreceiptno').prop('readonly', null);
                $('#rbtexisting').prop('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                $('#txtreceiptno').focus();
            }
            $('#tdremarks').empty();
            $('#tdbalance').empty();
            $('#tdbalancePreviousAcadmic').empty();
            
            $('#td1').empty();         
            $('#btnsubmit').attr('disabled', null);
            $('#btnview').attr('disabled', 'disabled');
            $('#txtdate')[0].value = fngetDate();
            $('#txtreceiptno')[0].value = '000'; $('#txtlatefee')[0].value = "0";
            $('#txtnoofmonth')[0].value = "1"; $('#txtpreviouscom')[0].value = "0";
            $('#txtcompmonth')[0].value = "0"; $('#txtnoofmonth').prop('disabled', true);
            $('#ddlclass').val("0"); $('#txtcompmonth').prop('disabled', true);
            $('#txtpreviouscom')[0].value = "0"; $('#txtpaidfee')[0].value = "0";
            $('#txtpreviousPaidIns')[0].value = "0"; $('#txtmonthfee')[0].value = "0";
            $('#txtcomputerfee')[0].value = "0"; $('#txttermfee')[0].value = "0";
            $('#txtexamfee')[0].value = "0"; $('#txtinstallpaid')[0].value = "0";
            $('#txtinstallment')[0].value = "0";
            $('#Checkbox18').prop('checked', null); $('#Checkbox13').prop('checked', null);
            $('#Checkbox19').prop('checked', null); $('#Checkbox15').prop('checked', null);
            $('#Checkbox14').prop('checked', null); $('#Checkbox15').prop('checked', null);
            $('#Checkbox16').prop('checked', null); $('#Checkbox17').prop('checked', null);
            $('#txtapplicant').attr('disabled', 'disabled');
          //  $('#txtpaidfee').attr('disabled', 'disabled');
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#Checkbox13').prop('checked', null);
            $('#cheque').hide();
            $('#txtdiscount')[0].value = "0";
        }
        function fngetdataOnStudentCodeEnter() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{student:'" + $('#txtapplicant')[0].value + "'}",
                url: "AllFeeEntry.aspx/GetdetailsOnStudentEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    var bb = parseFloat(500);
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                debugger;
                                $('#txtapplicant').attr('disabled', 'disabled');
                                // $('#txtpaidfee').attr('disabled', 'disabled');
                                $('#tdbalance')[0].innerHTML = "Current year balance is : " + msg.d[0].GrandDiscount + ".00";
                                $('#tdbalancePreviousAcadmic')[0].innerHTML = "Previous year balance is : " + msg.d[0].GrandMaterialCharge + ".00";
                                if (msg.d[0].Arrears != 0) {
                                    //$('#td1')[0].innerHTML = "" + (msg.d[0].InstallmentFee + msg.d[0].Arrears) + ".00";
                                    $('#td1')[0].innerHTML = "" + msg.d[0].InstallmentFee + ".00";

                                    $('#txtinstallment')[0].value = msg.d[0].InstallmentFee;
                                }
                                else {
                                    $('#td1')[0].innerHTML = "" + msg.d[0].InstallmentFee + ".00";

                                    $('#txtinstallment')[0].value = msg.d[0].InstallmentFee;
                                }

                                $('#txtsurname')[0].value = msg.d[0].SurName;
                                $('#txtname')[0].value = msg.d[0].Name;
                                $('#txtfathername')[0].value = msg.d[0].FatherName;
                                $('#txtgrnumber')[0].value = msg.d[0].GRNumber;
                                $('#txtbatchno')[0].value = msg.d[0].BatchCode;
                                $('#txtdivision')[0].value = msg.d[0].Division;
                                $('#txtmonthfee')[0].value = msg.d[0].monthfee;
                                $('#txtrollnumber')[0].value = msg.d[0].RollNumber;
                                $('#ddlclass').children('option').remove();
                                $("#ddlclass").append("<option>" + (msg.d[0].strClass) + "</option>");
                                if (msg.d[0].num == 1) {
                                    jAlert("This student has discounted for:\t" + msg.d[0].DiscountMonth + " month.", "information message", function (r) {
                                        OnRadioClick($('#rbtnew')[0]);
                                    });
                                    return;
                                }

                                if (parseFloat($('#txtinstallment')[0].value) == "0.00") {

                                    $('#Checkbox17').prop('disabled', 'disabled');



                                }
                                $('#HiddenMobile')[0].value = msg.d[0].SelfMobile;
                                $('#txtpreviousPaidIns')[0].value = msg.d[0].PaidFee;
                                $('#HiddenCompduration')[0].value = msg.d[0].ComputerDuration;
                                $('#txtpreviouscom')[0].value = msg.d[0].ComputerMonth;
                                $('#HiddenComMonth')[0].value = msg.d[0].RollNumber1;
                                $('#HiddenComputerFee')[0].value = msg.d[0].BComputerFee;
                                previousmonth = msg.d[0].ComputerMonth;

                                $('#HiddenTuiLastmnt')[0].value = "0";
                                $('#HiddenTuiMonth')[0].value = msg.d[0].Month;
                                $('#HiddenMonthFee')[0].value = msg.d[0].BMonthfee;
                                $('#HiddenExam1')[0].value = msg.d[0].BExamFee;
                                $('#HiddenExam2')[0].value = msg.d[0].BExamFee;
                                $('#HiddenTermFeeI')[0].value = msg.d[0].TermFee1;
                                $('#HiddenTermFee')[0].value = msg.d[0].BTermFee;
                                $('#HiddenBounceAmt')[0].value = msg.d[0].BalanceFee;

                                $('#hiddenbalance')[0].value = msg.d[0].Arrears;


                                //                                if ($('#HiddenBounceAmt')[0].value == "0") {
                                //                                    $('#tdbalance')[0].innerHTML = "Your Fee Balance : " + msg.d[0].GrandDiscount + ".00";
                                //                                }
                                //                                else {
                                //                                    $('#tdbalance')[0].innerHTML = "Your Fee Balance : " + (msg.d[0].GrandDiscount + parseFloat(500) + ".00";
                                //                                   
                                //                                
                                //                                 }

                                $('#HiddenInstallment')[0].value = msg.d[0].InstallmentFee;
                                for (var i = 0; i < parseInt($('#HiddenTuiMonth')[0].value) ; i++) {
                                    if (i <= 6)
                                        $('#Checkbox' + (i + 6)).attr('checked', 'checked');
                                    else
                                        $('#Checkbox' + (i - 6)).attr('checked', 'checked');
                                }
                                if (parseFloat(msg.d[0].TermFee1) == "0") {
                                    $('#Checkbox19').prop('checked', true); $('#Checkbox19').prop('disabled', true); $('#HiddenTermFeeI')[0].value = "0.00";
                                }
                                if (parseFloat(msg.d[0].BTermFee) == "0") {
                                    $('#Checkbox14').prop('checked', true); $('#Checkbox14').prop('disabled', true); $('#HiddenTermFee')[0].value = "0.00";
                                }

                                //                                if (msg.d[0].Arrears == 0) {
                                //                                    $('#Checkbox17').prop('disabled', true); $('#txtpreviousPaidIns')[0].value = "0";
                                //                                }

                                //                                else {
                                //                                    $('#Checkbox17').prop('disabled', false); $('#txtpreviousPaidIns')[0].value = "0";
                                //                                }
                                //                                if (parseFloat(msg.d[0].InstallmentFee) == "0") {
                                //                                    $('#Checkbox17').prop('disabled', true); $('#txtpreviousPaidIns')[0].value = "0";}


                                if (msg.d[0].ComputerDuration == "0" || msg.d[0].ComputerMonth == msg.d[0].ComputerDuration) {
                                    $('#Checkbox13').prop('disabled', true);
                                }
                                if (msg.d[0].ExamType != "") {
                                    if (msg.d[0].ExamType == "1") {
                                        $('#Checkbox15').prop('checked', true); $('#Checkbox15').prop('disabled', true); $('#HiddenExam1')[0].value = "0.00"; EX1 = 1;
                                    }
                                    else if (msg.d[0].ExamType == "2") {
                                        $('#Checkbox15').prop('checked', true); $('#Checkbox15').prop('disabled', true); $('#HiddenExam1')[0].value = "0.00";
                                        $('#Checkbox16').prop('checked', true); $('#Checkbox16').prop('disabled', true); $('#HiddenExam2')[0].value = "0.00"; EX1 = 2;
                                    }
                                }
                                if (parseInt($('#HiddenTuiMonth')[0].value) == "12") {
                                    $('#Checkbox18').prop('disabled', true);
                                }
                                if ($('#HiddenBounceAmt')[0].value != 0 && $('#HiddenBounceAmt')[0].value >= 0) {
                                    $('#tdremarks')[0].innerHTML = "This student has to pay penalty of " + msg.d[0].BalanceFee + " for cheque bounce.";
                                    // $('#txttotalfee')[0].value = msg.d[0].BalanceFee;

                                    // $('#txtnetfee')[0].value = msg.d[0].BalanceFee;
                                    // $('#txtpaidfee')[0].value = msg.d[0].BalanceFee;
                                    // $('#td1')[0].innerHTML = "" + (msg.d[0].InstallmentFee + parseFloat(500)) + ".00";
                                    // $('#HiddenInstallment')[0].value = (msg.d[0].InstallmentFee +parseFloat(500));
                                }
                                else {
                                    $('#tdremarks').empty();
                                    $('#HiddenBounceAmt')[0].value = "0";
                                }
                                $('#txtnoofmonth').focus();
                                //                                $('#txtnetpayable')[0].value = parseFloat(msg.d[0].monthfee);
                                //                                $('#txttotalfee')[0].innerHTML = parseFloat(msg.d[0].monthfee) + parseFloat(msg.d[0].TermFee2);
                                //                                $('#txttermfee')[0].value = parseFloat(msg.d[0].TermFee2);
                                //                                $('#hiddenterm')[0].value = parseFloat(msg.d[0].TermFee2);
                                //                                
                                //                                $('#txtnetpayable')[0].value = parseFloat(msg.d[0].monthfee) + parseFloat(msg.d[0].TermFee2);
                                //                                $('#hiddenMonth')[0].value = parseInt(msg.d[0].Month) + parseInt(msg.d[0].NO);
                                //                                hiddenprevious = parseInt(msg.d[0].Month) + parseInt(msg.d[0].NO);
                                //                                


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

//        function checkLength(el) {
//            if (el[0].value.length != 6) {
//                jAlert('Enter 6 digit number.', 'Error Message', function (r) {
//                    $('#txtchequeno').focus();
//                });
//                return;
//            }
//        }

        function fnGetExistingReceiptDetails() {
            $.ajax
		({
		    type: "POST",
		    url: "AllFeeEntry.aspx/GetExistingFeeEntryDetails",
		    data: "{ReceiptNumber:'" + $('#txtreceiptno')[0].value + "'}",
		    contentType: "application/json; charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d.length > 0) {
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
        var previousmonth = 0;
        function AssignvalueTextBoxesReceiptDetails(msg) {
            debugger;
            $('#txtdate')[0].value = msg.d[0].Date;
            $('#txtCurrency')[0].value = msg.d[0]._EnyStuName;
            $('#txtapplicant')[0].value = msg.d[0].StudentCode;
            $('#txtsurname')[0].value = msg.d[0].SurName;
            $('#txtname')[0].value = msg.d[0].Name;
            $('#txttermfee')[0].value = msg.d[0].TermFee;
            $('#txtfathername')[0].value = msg.d[0].FatherName;
            $('#txtgrnumber')[0].value = msg.d[0].GRNumber;
            $('#txtbatchno')[0].value = msg.d[0].BatchCode;
            $('#txtdivision')[0].value = msg.d[0].Division;
            $('#ddlclass').children('option').remove();
            $("#ddlclass").append("<option>" + (msg.d[0].strClass) + "</option>");
            $('#txtrollnumber')[0].value = msg.d[0].RollNumber;
            $('#HiddenMobile')[0].value = msg.d[0].SelfMobile;
            $('#txtchequeno')[0].value = msg.d[0].cheque;
            $('#txtbankname')[0].value = msg.d[0].BankName;
//            $('#txtbankname').children('option').remove();
//            $("#txtbankname").append("<option>" + (msg.d[0].BankName) + "</option>");
            $('#txtchequedate')[0].value = msg.d[0].ChequeDate;
            $('#txtbranch')[0].value = msg.d[0].BranchName;
            $('#txtdiscount')[0].value = msg.d[0].DiscountFee;
            $('#txtdiscountreason')[0].value = msg.d[0].Remark1;

            $('#txtlatefee')[0].value = msg.d[0].LateFee;
            if (msg.d[0].Amount == "" || msg.d[0].Amount == null)
                $('#HiddenBounceAmt')[0].value = "0";
            $('#HiddenBounceAmt')[0].value = msg.d[0].Amount;
            $('#txtpaidfee')[0].value = msg.d[0].PaidFee;
            $('#txttotalfee')[0].value = msg.d[0].PaidFee + msg.d[0].BalanceFeeNEW + msg.d[0].DiscountFee;
            $('#txtnetfee')[0].value = msg.d[0].PaidFee + msg.d[0].BalanceFeeNEW;
           // $('#txtnetfee')[0].value = msg.d[0].PaidFee;
           // $('#txttotalfee')[0].value = msg.d[0].PaidFee;
            $('#txtbalance')[0].value = msg.d[0].BalanceFeeNEW;
           // $('#txtfive')[0].value = msg.d[0].Notebook_name;
           // $('#txtone')[0].value = msg.d[0].NoteBookName;
           // $('#txttwo')[0].value = msg.d[0].NoteBook_quantity;
            $('#txtCurrency')[0].value = msg.d[0].GRNumber1;
            $('#txtreceiptno').attr('disabled', 'disabled');


            if (msg.d[0].DiscountFee != "0") {
                $("#txtdiscount").removeAttr("disabled");
                $("#trdiscountreason").show();
                $("#txtdiscountreason").show();
                $("#txtdiscount").focus();
            }
            else {
                $("#txtdiscount").attr("disabled", "disabled");
                $("#trdiscountreason").hide();
                $("#txtdiscountreason").hide();
            }
          

                if (msg.d[0].NativeAddress == "1") {
                    $('#cheque').hide();
                    $('#cash').show();
                    $('#Tr1').hide();
                    $('#tdbranch').hide();
                    $('#tdbranch1').hide();
                    $('#tdate').hide();
                    $('#tdate1').hide();
                    $('#tdate2').hide();
                    $('#txtbankname1').hide();
                    $('#tdbank').hide();
                    $('#tdbank1').hide();
                    $('#txtnotecurrency').show();
                    $('#rdcash').prop('checked', 'checked');
                    $('#rdcheque').prop('checked', null);
                    $('#Radio1').prop('checked', null);
                }
                else if (msg.d[0].NativeAddress == "2") {

                    $('#cheque').show();
                    $('#cash').hide();
                    $('#Tr1').hide();
                    $('#tdate').show();
                    $('#tdate1').show();
                    $('#tdate2').show();
                    $('#tdbranch').show();
                    $('#txtbankname1').show();
                    $('#tdbank').show();
                    $('#tdbank1').show();
                    $('#tdbranch').show();
                    $('#tdbranch1').show();
                    $('#txtnotecurrency').hide();
                    $('#rdcheque').prop('checked', 'checked');
                    $('#rdcash').prop('checked', null);
                    $('#Radio1').prop('checked', null);
                    $('#cheque')[0].innerHTML = "Cheque No";
                }
                else if (msg.d[0].NativeAddress == "4") {

                    $('#cheque').show();
                    $('#cash').hide();
                    $('#Tr1').hide();
                    $('#tdate').show();
                    $('#tdate1').show();
                    $('#tdate2').show();
                    $('#tdbranch').show();
                    $('#txtbankname1').show();
                    $('#tdbank').show();
                    $('#tdbank1').show();
                    $('#tdbranch').show();
                    $('#tdbranch1').show();
                    $('#txtnotecurrency').hide();
                    $('#rbtdd').prop('checked', 'checked');
                    $('#rdcash').prop('checked', null);
                    $('#Radio1').prop('checked', null);
                   // $('#tdate1')[0].innerHTML = "Pay Order Date";
                    $('#cheque')[0].innerHTML = "DD";
                }
                else if (msg.d[0].NativeAddress == "3") {

                    $('#tdbranch').hide();
                    $('#tdate2').show();
                    $('#tdate1').show();
                    $('#tdate').show();
                    $('#cheque').hide();
                    $('#cash').show();
                    $('#Tr1').show();
                    $('#txtbankname1').show();
                    $('#txtnotecurrency').hide();
                    $('#tdbank').show();
                    $('#tdbank1').show();
                    $('#tdbranch').hide();
                    $('#tdbranch1').hide();
                    $('#Radio1').prop('checked', 'checked');
                    $('#rdcheque').prop('checked', null);
                    $('#rbtdd').prop('checked', null);
                    $('#rdcash').prop('checked', null);
                }

                else if (msg.d[0].NativeAddress == "5") {

                    $('#tdbranch').hide();
                    $('#tdate2').show();
                    $('#tdate1').show();
                    $('#tdate').show();
                    $('#cheque').hide();
                    $('#cash').show();
                    $('#Tr1').show();
                    $('#txtbankname1').show();
                    $('#txtnotecurrency').hide();
                    $('#tdbank').show();
                    $('#tdbank1').show();
                    $('#tdbranch').hide();
                    $('#tdbranch1').hide();
                    $('#Radio2').prop('checked', 'checked');
                    $('#rdcheque').prop('checked', null);
                    $('#rbtdd').prop('checked', null);
                    $('#rdcash').prop('checked', null);
                }
         
            //Install
            $('#txtinstallpaid')[0].value = msg.d[0].InstallmentFee;
            $('#HiddenInstallment')[0].value = msg.d[0].GrandMaterialCharge;
            $('#hiddenbalance')[0].value = msg.d[0].Arrears;
            PreviousInspaid = msg.d[0].GrandAdditionalFee;
            Installpaid = msg.d[0].InstallmentFee;
            if (msg.d[0].InstallmentFee > "0") {
                $('#txtpreviousPaidIns')[0].value = msg.d[0].GrandAdditionalFee;
                $('#txtinstallment')[0].value = msg.d[0].GrandMaterialCharge;
                $('#txtinstallpaid').prop('disabled', null);
                $('#Checkbox17').prop('checked', true);
            }

            //Check Bounce
            if (msg.d[0].SubCaste == 1) {
                jAlert('Cheque Bounce on this Receipt.', 'Information Message', function (r) {
                    OnRadioClick($('#rbtnew')[0]);
                });
            }
            else
                $('#txtnoofmonth').focus();
            //Term
            $('#HiddenTermFeeI')[0].value = msg.d[0].TotalFeeNEW;
            $('#HiddenTermFee')[0].value = msg.d[0].TermFee2;
            if (parseFloat(msg.d[0].TotalFee) == "0" && parseFloat(msg.d[0].TermFee1) == "0")
                $('#Checkbox19').prop('disabled', true);

            if (parseFloat(msg.d[0].TermFee) == "0" && parseFloat(msg.d[0].BTermFee) == "0")
                $('#Checkbox14').prop('disabled', true);

            if (parseFloat(msg.d[0].TotalFee) > 0) {
                $('#Checkbox19').prop('checked', true);
            }
            if (parseFloat(msg.d[0].TermFee) > 0) {
                //                            $('#txttermfee')[0].value = msg.d[0].TotalFee;
                //                            $('#txttermfee')[0].value =msg.d[0].TermFee ;
                $('#Checkbox14').prop('checked', true);
            }

            if ($('#Checkbox19').is(':checked') == true && $('#Checkbox14').is(':checked') == true) {
                $('#txttermfee')[0].value = msg.d[0].TotalFee + msg.d[0].TermFee;
            }
            else if ($('#Checkbox19').is(':checked') == true) {
                $('#txttermfee')[0].value = msg.d[0].TotalFee;
            }
            else {
                $('#txttermfee')[0].value = msg.d[0].TermFee;
            }
            //Computer
            $('#HiddenCompduration')[0].value = msg.d[0].ComputerDuration;
            $('#HiddenComMonth')[0].value = msg.d[0].RollNumber1;
            $('#HiddenComputerFee')[0].value = msg.d[0].BComputerFee;
            $('#HiddenComLastmnt')[0].value = msg.d[0].num;
            previousmonth = msg.d[0].ComputerMonth;
            if ((msg.d[0].ComputerDuration == "0" || msg.d[0].ComputerMonth == msg.d[0].ComputerDuration) && parseInt(msg.d[0].num) == "0") {
                $('#Checkbox13').prop('disabled', true);
                $('#Checkbox13').prop('checked', true);
            }
            if (parseInt(msg.d[0].num) > 0) {
                onclikCom = 1;
                $('#Checkbox13').prop('checked', true);
                $('#txtcompmonth').prop('disabled', null);
                $('#txtpreviouscom')[0].value = msg.d[0].ComputerMonth;
                $('#txtcomputerfee')[0].value = msg.d[0].BComputerFee;
                $('#txtcompmonth')[0].value = msg.d[0].num;
                paid = msg.d[0].num;
            }
            //Tuition
            Tuimon = msg.d[0].Month;
            $('#HiddenTuiMonth')[0].value = msg.d[0].Dancemonth;
            $('#HiddenMonthFee')[0].value = msg.d[0].BMonthfee;
            $('#HiddenTuiLastmnt')[0].value = msg.d[0].Month;
            if (parseInt(msg.d[0].Dancemonth) == "12" && parseInt(msg.d[0].Month) == "0")
                $('#Checkbox18').prop('disabled', true);
            if (parseInt(msg.d[0].Month) > 0) {
                $('#Checkbox18').prop('checked', true);
                onclikTui = 1;
                $('#txtnoofmonth').prop('disabled', null);
                $('#txtmonthfee')[0].value = msg.d[0].BMonthfee;
                $('#txtnoofmonth')[0].value = msg.d[0].Month;
            }
            for (var i = 0; i < parseInt($('#HiddenTuiMonth')[0].value); i++) {
                if (i <= 6)
                    $('#Checkbox' + (i + 6)).attr('checked', 'checked');
                else
                    $('#Checkbox' + (i - 6)).attr('checked', 'checked');
            }
            //Exam
            debugger;
            $('#HiddenExam1')[0].value = msg.d[0].BExamFee;
            $('#HiddenExam2')[0].value = msg.d[0].BExamFee;
            if (msg.d[0].ExamType != "") {
                if (parseInt(msg.d[0].ExamType) == "1" && parseInt(msg.d[0].ExamType1) != "1") {
                    $('#Checkbox15').prop('checked', true); $('#Checkbox15').prop('disabled', true); $('#HiddenExam1')[0].value = "0.00"; EX1 = 1;
                }
                if (parseInt(msg.d[0].ExamType) == "2" && parseInt(msg.d[0].ExamType1) != "2") {
                    $('#Checkbox15').prop('checked', true); $('#Checkbox15').prop('disabled', true); $('#HiddenExam1')[0].value = "0.00";
                    $('#Checkbox16').prop('checked', true); $('#Checkbox16').prop('disabled', true); $('#HiddenExam2')[0].value = "0.00"; EX1 = 2;
                }
                if (parseInt(msg.d[0].ExamType1) == "1") {
                    
                    $('#Checkbox15').prop('checked', true); $('#Checkbox15').prop('disabled', null); $('#txtexamfee')[0].value = parseFloat(msg.d[0].BExamFee); EX2 = 1;
                }
                if (parseInt(msg.d[0].ExamType1) == "2") {
                   
                    $('#Checkbox16').prop('checked', true); $('#Checkbox16').prop('disabled', null); $('#txtexamfee')[0].value = parseFloat(msg.d[0].BExamFee); EX2 = 1;
                }
                if (parseInt(msg.d[0].ExamType1) == "3") {
                    $('#Checkbox15').prop('checked', true); $('#Checkbox15').prop('disabled', null);
                    $('#Checkbox16').prop('checked', true); $('#Checkbox16').prop('disabled', null); $('#txtexamfee')[0].value = parseFloat(parseFloat(msg.d[0].BExamFee) * 2); EX2 = 2;
                }

            }

        }
        function onBlurvalidation(obj) {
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
                if (obj.id == "txtpaidfee") {
                    jAlert('Please enter full amount.', 'Information Message', function (r) {
                        $('#txtpaidfee').focus();
                    });
                    return
                }
            }
        }
        function OnclickCheckbox(pqr) {
            debugger;
            var examfe = $('#txtexamfee')[0].value;
            var termfe = $('#txttermfee')[0].value;
            
            if ($('#txtapplicant')[0].value != "" && $('#txtapplicant')[0].value > "0") {
                if (pqr.id == "Checkbox18") {
                    if ($('#Checkbox18').is(':checked')) {
                        if (parseInt($('#HiddenTuiMonth')[0].value) != "12" || onclikTui == "1")
                            $('#txtnoofmonth').prop('disabled', null);
                        $('#txtmonthfee')[0].value = parseFloat($('#HiddenMonthFee')[0].value);
                        onblurCalculation(0);
                    }
                    else {
                        $('#txtmonthfee')[0].value = "0";
                        onblurCalculation(0);
                    }
                }
                else if (pqr.id == "Checkbox13") {
                    if ($('#Checkbox13').is(':checked')) {
                        if (parseInt($('#txtpreviouscom')[0].value) != parseInt($('#HiddenCompduration')[0].value) || onclikCom == "1")
                            $('#txtcompmonth').prop('disabled', null);
                        $('#txtcomputerfee')[0].value = parseFloat($('#HiddenComputerFee')[0].value);
                        onblurCalculation(0);
                    }
                    else {
                        $('#txtcomputerfee')[0].value = "0";
                        onblurCalculation(0);
                    }
                }
                else if ($('#Checkbox19').is(':checked') == true && $('#Checkbox14').is(':checked') == true) {
                    $('#txttermfee')[0].value = parseFloat(parseFloat($('#HiddenTermFeeI')[0].value) + parseFloat($('#HiddenTermFee')[0].value));
                    onblurCalculation(0);
                }
                if (pqr.id == "Checkbox19") {
                    if ($('#Checkbox19').is(':checked')) {
                        $('#txttermfee')[0].value = parseFloat($('#HiddenTermFeeI')[0].value);
                        onblurCalculation(0);
                    }
                    else {
                        $('#txttermfee')[0].value = "0";
                        onblurCalculation(0);
                    }
                }
                else if (pqr.id == "Checkbox14") {
                    if ($('#Checkbox19').prop("checked") == false) {
                        jAlert('Please select Term-I first.', 'Information Message', function (r) {
                            $('#Checkbox14').prop('checked', null);
                            $('#txtpaidfee').focus();
                        });
                        return;
                    }
                    if ($('#Checkbox14').is(':checked')) {
                        $('#txttermfee')[0].value = parseFloat(parseFloat($('#HiddenTermFeeI')[0].value) + parseFloat($('#HiddenTermFee')[0].value));
                        onblurCalculation(0);
                    }
                    else {
                        $('#txttermfee')[0].value = termfe - parseFloat($('#HiddenTermFee')[0].value);
                        onblurCalculation(0);
                    }
                }
//                else if (pqr.id == "Checkbox14") {
//                    if ($('#Checkbox14').is(':checked')) {
//                        $('#txttermfee')[0].value = parseFloat($('#HiddenTermFee')[0].value);
//                        onblurCalculation(0);
//                    }
//                    else {
//                        $('#txttermfee')[0].value = "0";
//                        onblurCalculation(0);
//                    }
//                }

                else if (pqr.id == "Checkbox15") {
                    debugger;
                    if ($('#Checkbox15').is(':checked')) {
                        $('#txtexamfee')[0].value = parseFloat($('#HiddenExam1')[0].value);
                        onblurCalculation(0);
                    }
                    else {
                        $('#txtexamfee')[0].value = "0";
                        onblurCalculation(0);
                    }
                }
                else if (pqr.id == "Checkbox16") {
                    if ($('#Checkbox15').prop("checked") == false && EX1 != "1" && EX2 != "1") {
                        jAlert('Please select sem-I first.', 'Information Message', function (r) {
                            $('#Checkbox16').prop('checked', null);
                            $('#txtpaidfee').focus();
                        });
                        return;
                    }
                    if ($('#Checkbox16').is(':checked')) {
                        $('#txtexamfee')[0].value = parseFloat(parseFloat($('#HiddenExam1')[0].value) + parseFloat($('#HiddenExam2')[0].value));
                        onblurCalculation(0);
                    }
                    else {
                        $('#txtexamfee')[0].value = examfe - parseFloat($('#HiddenExam2')[0].value);
                        onblurCalculation(0);
                    }
                }
                else if (pqr.id == "Checkbox17") {
                    if ($('#Checkbox17').is(':checked')) {
                        $('#txtinstallpaid').prop('disabled', false);
                        if ($('#hiddenbalance')[0].value !=0){
                            $('#txtinstallment')[0].value = parseFloat(parseFloat($('#HiddenInstallment')[0].value) + parseFloat($('#hiddenbalance')[0].value));
                        }
                        else {
                            $('#txtinstallment')[0].value = parseFloat($('#HiddenInstallment')[0].value);
                        }

                        $('#txtpreviousPaidIns')[0].value = parseFloat(PreviousInspaid);
                        //$('#txtinstallpaid')[0].value = parseFloat($('#HiddenInstallment')[0].value);
                      //  
                        onblurCalculation(0);
                    }
                    else {
                        //                        $('#txtinstallment')[0].value = "0";
                        onblurCalculation(0);
                    }
                }               
            }
        }
        function fninsertFeesDetails() {
            debugger;
            //            var Access = '<%= Session["Access"] %>';
            //            if (Access.toLowerCase() != "f" && $('input[name="Chknewupdate"]:checked').val() == "2") {
            //                jAlert('You dont have rights to update.', 'Information Message', function (r) {
            //                    $('#btnsubmit').prop('disabled', 'disabled');
            //                });
            //                return;
            //            }
            if ($('#Checkbox13').prop('checked') == true || $('#Checkbox18').prop('checked') == true)
                fnGetMonth();
            var calculated = 0, computermonth = 0, Exam = 0, tuimonth = 0, termf1 = 0, termf2 = 0; ;
            //            if (parseFloat($('#txtfeepaid')[0].value) == parseFloat(countfee))
            //                calculated = 0;

            //            else if (parseFloat($('#txtfeepaid')[0].value) == parseFloat(countfee) + parseFloat($('#txttermfee')[0].value))
            //                calculated = parseFloat($('#txttermfee')[0].value);
            if ($('#txtapplicant')[0].value == "") 
            {
                jAlert('Please enter student code', 'Information Message', function (r) 
                {
                    $('#txtapplicant').focus();
                });
                return;
            }

            if (parseFloat($('#txtinstallpaid')[0].value) > parseFloat($('#txtpaidfee')[0].value)) {
                jAlert('Please enter proper amount.', 'Information Message', function (r) {
                    $('#txtinstallpaid').focus();
                    $('#txtpaidfee').focus();
                });
                return;
            }
            //if ($('#txtpaidfee')[0].value == "0" || $('#txtpaidfee')[0].value == "" || $('#txtpaidfee')[0].value == "0.00") 
            //{
            //    if ($('#txtnetfee')[0].value != "0" || $('#txtnetfee')[0].value != "0.00" || $('#txtnetfee')[0].value != null) {
            //        jAlert('Please enter full amount.', 'Information Message', function (r) {
            //            $('#txtpaidfee').focus();
            //        });
            //        return;
            //    }
            //}
            if ($('#txtpaidfee')[0].value == "0" || $('#txtpaidfee')[0].value == "" || $('#txtpaidfee')[0].value == "0.00") {
                if ($('#Checkbox20').prop('checked') == true) {
                    if (parseFloat($('#txttotalfee')[0].value) != parseFloat($('#txtdiscount')[0].value)) {
                        jAlert('Please enter full discount amount.', 'Information Message', function (r) {
                            $('#txtdiscount').focus();
                        });
                        return;
                    }
                }
                else {
                    if ($('#txtnetfee')[0].value != "0" || $('#txtnetfee')[0].value != "0.00" || $('#txtnetfee')[0].value != null) {
                        jAlert('Please enter full amount.', 'Information Message', function (r) {
                            $('#txtpaidfee').focus();
                        });
                        return;
                    }
                }
            }

//            if ($('#txtpaidfee')[0].value != "0" || $('#txtpaidfee')[0].value != "") 
//            {
////                if (($('#txtinstallpaid')[0].value) == ($('#txtdiscount')[0].value)) 
////                {
////                    $('#txtpaidfee')[0].value = '00';
////                }
////                 else
////                {
//                if (($('#txtpaidfee')[0].value != $('#txtnetfee')[0].value))
//                  
//                {
//               jAlert('Please enter full amount.', 'Information Message', function (r) 
//               {
//                $('#txtpaidfee').focus();
//               });
//               
//               }
////                    }
//                   
//                
//                 return;
            //            }

//            if ($('#txtdiscount')[0].value == $('#txtinstallpaid')[0].value || $('#txtdiscount')[0].value == $('#txtinstallment')[0].value) {
            if ($('#txtdiscount')[0].value != 0 || $('#txtdiscount')[0].value != "" || $('#txtdiscount')[0].value != null)
                {

                $('#txtpaidfee').prop('disabled', null);
            }
//            else 
//            {
//                if ($('#txtpaidfee')[0].value == "0" || $('#txtpaidfee')[0].value == "") 
//                {
//                    jAlert('Please enter full amount.', 'Information Message', function (r) 
//                    {
//                        $('#txtpaidfee').focus();
//                    });
//                    return;
//                }
//            }
//            if ($('#txtpaidfee')[0].value != "0" || $('#txtpaidfee')[0].value != "") {
//              //  if (($('#txtpaidfee')[0].value != $('#txtnetfee')[0].value)) {
//                if (($('#txtpaidfee')[0].value - $('#txtlatefee')[0].value != $('#txtnetfee')[0].value)) {
//                    jAlert('Please enter full amount.', 'Information Message', function (r) {
//                        $('#txtpaidfee').focus();
//                    });
//                    return;
//                }
//            }


            if ($('#Checkbox13').is(':checked'))
                computermonth = $('#txtcompmonth')[0].value;
            if ($('#Checkbox18').is(':checked'))
                tuimonth = $('#txtnoofmonth')[0].value;

            //            var check = $("input[name='feetype']:checked").val();

            if ($('#Checkbox15').prop('checked') == true && $('#Checkbox16').prop('checked') == true && EX1 == "0")
                Exam = "1, 2";
            else if ($('#Checkbox15').is(':checked') && EX1 == "0")
                Exam = 1;
            else if ($('#Checkbox16').is(':checked') && EX1 == "1")
                Exam = 2;

            if ($('#Checkbox19').is(':checked')) {
                termf1 = parseFloat($('#HiddenTermFeeI')[0].value);
            }
            if ($('#Checkbox14').is(':checked')) {
                termf2 = parseFloat($('#HiddenTermFee')[0].value);
            }

            $('#btnsubmit').prop('disabled', 'disabled');
            var ListDetails = [
			$('#txtreceiptno')[0].value, //0
			$('#txtapplicant')[0].value,
			$('#txtgrnumber')[0].value,
			$('#txtbatchno')[0].value, //3
			$('#ddlclass')[0].value,
			$('#txtdivision')[0].value,
			$('#txtrollnumber')[0].value, //6
			$('#txtpaidfee')[0].value,
			$('#txtinstallpaid')[0].value,
			$('#txtexamfee')[0].value, //9
			$('#txttermfee')[0].value,
			$('#txtcomputerfee')[0].value,
			$('#txtmonthfee')[0].value, //12
			$('#txtchequedate')[0].value,
			$('#txtchequeno')[0].value,
            $('#txtbankname option:selected').text(),
//		$('#txtbankname option:selected').text(), //15
			$('#txtbranch')[0].value,
			$('input[name="Chknewupdate"]:checked').val(),
			tuimonth, //18
			computermonth,
			$('#txtdate')[0].value,
		   null, //$('#txtduedate')[0].value,21
		   "",
		   $('#txtbalance')[0].value,
		   1, //ispaid 24
		   $('#HiddenBounceAmt')[0].value,
		   $("input[name='feetype']:checked").val(),
		   Exam, //27
		   $('#txtlatefee')[0].value,
           $('#HiddenMobile')[0].value,
           $('#txtdiscount')[0].value,
           termf1,
           termf2,//32
        $('#txtCurrency')[0].value,// 33
            //$('#HiddenInstallment')[0].value
        $('#PreviousInstallment')[0].value,
        $("input[name='radiobutton1']:checked").val(),
        $('#txtdiscountreason')[0].value,  //36
        hiddenDateMonthTui,
        hiddenDateMonthCom  //38
	   ];
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax({
                type: "POST",
                data: jsonText,
                url: "AllFeeEntry.aspx/InsertupdateFee",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "" && msg.d != "null" && msg.d != null && msg.d != "Error") {
                        switch ($('input[name=Chknewupdate]:checked').val()) {
                            case "1":
                                //jAlert('Fee details inserted.\n&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Receipt Number:' + msg.d, 'Information Message', function (r) {
                                jAlert('Fee details inserted.\nReceipt No&nbsp;:&nbsp;' + msg.d, 'Successfully!', function (r) {
                                    $('#txtreceiptno')[0].value = msg.d;
                                    //                                    $('#btnDelete').attr('disabled', null);
                                    //                                    $('#btnaddmobile').css('display', 'inline');
                                    //                                    $('#btnaddemail').css('display', 'inline');
                                    
                                    $('#btnview').attr('disabled', null);
                                    $('#btnview').focus();
                                    $('#btnsubmit').attr('disabled', 'disabled');
                                    //fnsendMessageforStudentAboutFeePaid();
                                    $('#btnview').attr('disabled', null);                                   
                                });
                                break;
                            case "2":
                                jAlert('Tuition fee details updated.', 'Information Message', function (r) {
                                    //                                    $('#btnaddmobile').css('display', 'inline');
                                    //                                    $('#btnaddemail').css('display', 'inline');
                                    $('#btnview').attr('disabled', null);                                   
                                    $('#btnview').focus();
                                });
                                break;
                            default:
                                jAlert('Tuition fee details not updated.', 'Information Message', function (r) {
                                });
                                break;
                        }
                    }
                    else {
                        jAlert('Error occured while inserting Tuition fee details..', 'Error Message', function (r) {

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


        function fnsendMessageforStudentAboutFeePaid() {
            debugger;
            $.ajax({
                type: "POST",
                url: "AllFeeEntry.aspx/newaddTOSessionMobile",
                data: "{AdmissionFormNo:'" + $('#txtreceiptno')[0].value + "',ApplicantNo:'" + $('#txtapplicant')[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d == "101") {
                        jAlert('PLEASE SELECT VALID PHONE..!', 'Error  Message', function (r) {
                        });
                    }
                    if (msg.d == "100") {
                        jAlert('Your Instalment Message has been sent.', 'Information Message', function (r) {
                        });
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

        function ShowmodaldialogueBox() {
            $.ajax({
                type: "POST",
                url: "AllFeeEntry.aspx/ViewFile",
                data: "{ReceiptNo:'" + $('#txtreceiptno')[0].value + "',Tmonth:'" + hiddenDateMonthTui + "',Cmonth:'" + hiddenDateMonthCom + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../Entry/ReceiptViewer.aspx?FileName=FeeReceipt.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                    $('#btnmoti').prop('disabled', null);
                    $('#btnmoti').focus();
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');

                }
            });
        }
        function onblurCalculation(xrt) {
            debugger;            

            var CalMonth = 0, CalComp = 0;
//            $('#txttotalfee')[0].value = parseFloat(parseInt($('#txtnoofmonth')[0].value) * parseFloat($('#txtmonthfee')[0].value) + parseFloat($('#HiddenBounceAmt')[0].value) +
//									 (parseFloat($('#txtcompmonth')[0].value) * parseFloat($('#txtcomputerfee')[0].value)) + parseFloat($('#txttermfee')[0].value) + parseFloat($('#txtexamfee')[0].value) +
//									 parseFloat($('#txtinstallment')[0].value) + parseFloat($('#txtlatefee')[0].value));
//            TotalFee = parseFloat($('#txttotalfee')[0].value) - parseFloat($('#txtinstallment')[0].value);
            //            $('#txtnetfee')[0].value = parseFloat($('#txttotalfee')[0].value);

            $('#txttotalfee')[0].value = parseFloat(parseInt($('#txtnoofmonth')[0].value) * parseFloat($('#txtmonthfee')[0].value) + parseFloat($('#HiddenBounceAmt')[0].value) +
									 (parseFloat($('#txtcompmonth')[0].value) * parseFloat($('#txtcomputerfee')[0].value)) + parseFloat($('#txttermfee')[0].value) + parseFloat($('#txtexamfee')[0].value) +
									 parseFloat($('#txtinstallpaid')[0].value) );
            TotalFee = parseFloat($('#txttotalfee')[0].value) - parseFloat($('#txtinstallment')[0].value);
            $('#txtnetfee')[0].value = parseFloat($('#txttotalfee')[0].value) + parseFloat($('#txtlatefee')[0].value);
           
            $('#HiddenLatefee')[0].value = parseFloat($('#txtnetfee')[0].value);
            
            $('#PreviousInstallment')[0].value = parseFloat($('#txtinstallment')[0].value) - parseFloat($('#txtinstallpaid')[0].value);

            //$('#txtnetfee')[0].value = parseInt($('#txttotalfee')[0].value - $('#txtdiscount')[0].value);

//            if ($('#Checkbox17').prop('checked') == true) {

//                $('#td1')[0].innerHTML = parseFloat($('#txtinstallment')[0].value) - parseFloat($('#txtinstallpaid')[0].value);

//                $('#txtinstallment')[0].value = parseFloat($('#txtinstallment')[0].value) - parseFloat($('#txtinstallpaid')[0].value);

                //$('#txtpaidfee')[0].value = parseFloat($('#txtinstallment')[0].value) - parseFloat($('#txtinstallpaid')[0].value);
            
         //   }
           
           

                        //  $('#txtpaidfee')[0].value = parseFloat($('#txtnetfee')[0].value);


         //   $('#txtpaidfee')[0].value = parseFloat($('#txttotalfee')[0].value) + parseFloat($('#txtlatefee')[0].value) - parseFloat($('#txtdiscount')[0].value);


//            $('#txttotalfee')[0].value = parseFloat($('#txttotalfee')[0].value) - parseFloat($('#txtlatefee')[0].value);
           // $('#txtnetfee')[0].value = parseFloat($('#txtinstallpaid')[0].value);
        

            if ($('input[name="Chknewupdate"]:checked').val() == "1") {
                var Month = $('#HiddenTuiMonth')[0].value == "" ? parseInt($('#txtnoofmonth')[0].value) : parseInt($('#HiddenTuiMonth')[0].value) + parseInt($('#txtnoofmonth')[0].value);

            }
            else if ($('input[name="Chknewupdate"]:checked').val() == "2") {
                if ($('#Checkbox17').is(':checked')) {
                    var installpay = 0;
                    installpay = Installpaid - parseFloat($('#txtinstallpaid')[0].value);
                    var asdf = parseFloat(PreviousInspaid) - installpay; $('#txtpreviousPaidIns')[0].value = asdf;
                }
                if ($('#Checkbox18').is(':checked')) {
                    if (parseInt($('#HiddenTuiLastmnt')[0].value) != "" && parseInt($('#HiddenTuiLastmnt')[0].value) != "0")
                        CalMonth = parseInt($('#HiddenTuiLastmnt')[0].value) - parseInt($('#txtnoofmonth')[0].value);
                    var Month = parseInt($('#HiddenTuiMonth')[0].value) - CalMonth;
                }
                if ($('#Checkbox13').is(':checked')) {
                    CalComp = parseInt($('#HiddenComLastmnt')[0].value) - parseInt($('#txtcompmonth')[0].value);
                    var Computer = parseInt(previousmonth) - CalComp;
                    $('#txtpreviouscom')[0].value = Computer;
                }
            }
            if ($('#Checkbox13').is(':checked')) {
                if ((parseInt($('#txtcompmonth')[0].value) + parseInt(previousmonth) - $('#HiddenComLastmnt')[0].value) > parseInt($('#HiddenCompduration')[0].value)) {
                    jAlert(parseInt($('#HiddenCompduration')[0].value) - parseInt(previousmonth) + ' Month Fee Pending.', 'Information Message', function (r) {
                        if (onclikCom == "0")
                            $('#txtcompmonth')[0].value = "1";
                        else
                            $('#txtcompmonth')[0].value = $('#HiddenComLastmnt')[0].value;
                        $('#txtcompmonth').focus();
                    });
                    return;
                }
            }
            if ($('#Checkbox18').is(':checked')) {
                if (parseInt($('#txtnoofmonth')[0].value) + parseInt($('#HiddenTuiMonth')[0].value) - parseInt($('#HiddenTuiLastmnt')[0].value) > 12) {
                    jAlert((12 - parseInt($('#HiddenTuiMonth')[0].value) - parseInt($('#HiddenTuiLastmnt')[0].value)) + ' no of months only pending.', 'Information Message', function (r) {
                        if (onclikTui == "0")
                            $('#txtnoofmonth')[0].value = "1";
                        else
                            $('#txtnoofmonth')[0].value = $('#HiddenTuiLastmnt')[0].value;
                        $('#txtnoofmonth').focus();
                    });
                    return;
                }
                $('#Table1 input:checkbox').each(function () {
                    $(this).attr('checked', null);
                });
                for (var i = 0; i < parseInt(Month); i++) {
                    if (i <= 6)
                        $('#Checkbox' + (i + 6)).attr('checked', 'checked');
                    else
                        $('#Checkbox' + (i - 6)).attr('checked', 'checked');
                }
            }
            if ($('#txtlatefee')[0].value != "0" && $('#txtlatefee')[0].value != "" && $('#txtdiscount')[0].value != "0" && $('#txtdiscount')[0].value != "") { } 
            else {
                $('#txtnetfee')[0].value = parseInt($('#txtnetfee')[0].value - $('#txtdiscount')[0].value);
            }
            if ($('#txtlatefee')[0].value == "" || $('#txtlatefee')[0].value == "0") {
                $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value) - parseFloat($('#txtpaidfee')[0].value - parseFloat($('#txtlatefee')[0].value));
            } else {
                var latefee = parseInt($('#txtdiscount')[0].value);
                if ($('#txtlatefee')[0].value != "0" && $('#txtlatefee')[0].value != "" && $('#txtdiscount')[0].value != "0" && $('#txtdiscount')[0].value != "") {
                    $('#txtnetfee')[0].value = parseInt($('#HiddenLatefee')[0].value - $('#txtdiscount')[0].value);

                    $('#txtbalance')[0].value = parseInt($('#txtnetfee')[0].value - $('#txtpaidfee')[0].value);
                } else {
                   // $('#txtnetfee')[0].value = parseInt($('#txttotalfee')[0].value - $('#txtdiscount')[0].value);

                    $('#txtbalance')[0].value = parseInt($('#HiddenLatefee')[0].value - $('#txtpaidfee')[0].value);
                }
            }

          //  $('#txtpaidfee')[0].value = parseFloat(parseInt($('#txttotalfee')[0].value));

            if (parseFloat($('#txtpaidfee')[0].value) > parseFloat($('#txtnetfee')[0].value)) {
                if (parseFloat($('#txtpaidfee')[0].value + ".00") > parseFloat($('#txtnetfee')[0].value)) {
                    jAlert('Please enter proper amount.', 'Information Message', function (r) {
                        $('#txtpaidfee').focus();
                    });
                    return;
                }
            }
//            if (((parseFloat($('#txtpaidfee')[0].value) + parseFloat(discountamount)) > parseFloat($('#txtnetfee')[0].value)) && (parseFloat($('#txttrustdiscount')[0].value) != "0.00")) {
//                jAlert('Please enter proper amount.', 'Information Message', function (r) {
//                    $('#txtpaidfee').focus();
//                });
//                return;
//            }
           // $('#txtpaidfee')[0].value = parseInt($('#txttotalfee')[0].value - $('#txtdiscount')[0].value);
            
        }
        function GetMenusDetails() {
            var arr = [];
            $.ajax({
                type: 'POST',
                dataType: 'json',
                contentType: 'application/json',
                data: '{Type: "' + 6 + '"}',
                url: "../MasterPage/Default.aspx/GetSubMMenuAccess",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger
                        var id = "", a = 0, b = 0, c = 0, d = 0, e = 0, f = 0, g = 0, h = 0, ii = 0, j = 0, l = 0;
                        for (var i = 0; i < msg.d.length; i++) {
                            var ad = [msg.d[i].MenuID];
                            arr.push(ad);
                            if (parseInt(ad) == "6")
                                a = 1; if (parseInt(ad) == "7")
                                b = 1; if (parseInt(ad) == "8")
                                c = 1; if (parseInt(ad) == "9")
                                d = 1; if (parseInt(ad) == "10")
                                e = 1; if (parseInt(ad) == "11")
                                f = 1; if (parseInt(ad) == "12")
                                g = 1; if (parseInt(ad) == "13")
                                h = 1; if (parseInt(ad) == "14")
                                ii = 1; if (parseInt(ad) == "15")
                                j = 1; if (parseInt(ad) == "16")
                                l = 1;
                        }
                        if (parseInt(msg.d.length) > "1" && parseInt(a) == "1") {
                            debugger
                            for (var k = 6; k < 17; k++) {
                                var z = true;
                                for (var p = 0; p < arr.length; p++) {
                                    if (k == arr[p]) {
                                        z = false;
                                        var id = "#g" + k;
                                        $(id).show();
                                    }
                                }
                                if (z) {
                                    var id = "#g" + k;
                                    $(id).hide();
                                }
                            }
                        }
                        var data = document.location.pathname.match(/[^\/]+$/)[0];

                        if (data == "MonthFee.aspx" && parseInt(a) == "1")
                            return false;

                        if (parseInt(a) == "1")
                            window.parent.location = "../Entry/AllFeeEntry.aspx";
                        //                        else if (parseInt(a) != "1" && parseInt(b) == "1")
                        //                            window.parent.location = "../Entry/ComputerFeeEntry.aspx";
                        //                        else if (parseInt(a) != "1" && parseInt(c) == "1")
                        //                            window.parent.location = "../Entry/TermFee.aspx";
                        else if (parseInt(a) != "1" && parseInt(d) == "1")
                            window.parent.location = "../Entry/AdditionalFee.aspx";
                        else if (parseInt(a) != "1" && parseInt(e) == "1")
                            window.parent.location = "../Entry/OtherFee.aspx";
                        //                        else if (parseInt(a) != "1" && parseInt(f) == "1")
                        //                            window.parent.location = "../Entry/TuitionFee.aspx";
                        else if (parseInt(a) != "1" && parseInt(g) == "1")
                            window.parent.location = "../Entry/BookFee.aspx";
                        else if (parseInt(a) != "1" && parseInt(h) == "1")
                            window.parent.location = "../Entry/UniformFee.aspx";
                        //                        else if (parseInt(a) != "1" && parseInt(ii) == "1")
                        //                            window.parent.location = "../Entry/InstallmentFee.aspx";
                        else if (parseInt(a) != "1" && parseInt(j) == "1")
                            window.parent.location = "../Entry/BusFee.aspx";
                        else if (parseInt(a) != "1" && parseInt(k) == "1")
                            window.parent.location = "../Entry/DanceEntry.aspx";
                    }
                    else {
                        for (var k = 6; k < 17; k++) {
                            var id = "#g" + k;
                            $(id).show();
                        }
                    }
                },
                error: function () {
                    jAlert('Error occured.', 'Error Message', function (r) {
                    });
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
                    jAlert('PLEASE SELECT STUDENT', 'Information MESSAGE', function (r) {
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
                                jAlert('PLEASE SELECT VALID Phone', 'Information MESSAGE', function (r) {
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
                                jAlert('PLEASE SELECT VALID EMAIL', 'Information MESSAGE', function (r) {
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


//        function fngetbankname() {
//            debugger;
//            $.ajax({
//                type: "post",

//                url: "AllFeeEntry.aspx/bankname",
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    debugger;
//                    $("#txtbankname").empty();
//                    $("#txtbankname").append("<option value='0'>--SELECT--</option>");
//                    $.each(JSON.parse(msg.d), function (index, obj) {
//                        $("#txtbankname").append("<option value='" + obj.bankid + "'>" + obj.bankname + "</option>");
//                    });


//                },
//                Error: function (msg) {
//                }

//            });
        //        }
        function fnradiopayment(ratio) {
            debugger;
            if (ratio.value == "1") {
                $('#cheque').hide();
                $('#cash').show();
                $('#Tr1').hide();
                $('#tdbranch').hide();
                $('#tdbranch1').hide();
                $('#tdate').hide();
                $('#tdate1').hide();
                $('#tdate2').hide();
                $('#txtbankname1').hide();
                $('#tdbank').hide();
                $('#tdbank1').hide();
                $('#txtnotecurrency').show();
            }
            else if (ratio.value == "2") {

                $('#cheque').show();
                $('#cash').hide();
                $('#Tr1').hide();
                $('#tdate').show();
                $('#tdate1').show();
                $('#tdate2').show();
                $('#tdbranch').show();
                $('#txtbankname1').show();
                $('#tdbank').show();
                $('#tdbank1').show();
                $('#tdbranch').show();
                $('#tdbranch1').show();
                $('#txtnotecurrency').hide();
               // $('#txtchequeno')[0].value = "";
                $('#cheque')[0].innerHTML = "Cheque No";
                $('#txtchequeno').attr('maxlength', '6');
            }
            else if (ratio.value == "4") {

                $('#cheque').show();
                $('#cash').hide();
                $('#Tr1').hide();
                $('#tdate').show();
                $('#tdate1').show();
                $('#tdate2').show();
                $('#tdbranch').show();
                $('#txtbankname1').show();
                $('#tdbank').show();
                $('#tdbank1').show();
                $('#tdbranch').show();
                $('#tdbranch1').show();
                $('#txtnotecurrency').hide();
                //$('#txtchequeno')[0].value = "";
                $('#txtchequeno').attr('maxlength', '6');
                //$('#tdate1')[0].innerHTML = "Pay Order Date";
                $('#cheque')[0].innerHTML = "DD";
            }
            else if (ratio.value == "3") {

                $('#tdbranch').hide();
                $('#tdate2').show();
                $('#tdate1').show();
                $('#tdate').show();
                $('#cheque').hide();
                $('#cash').show();
                $('#Tr1').show();
                $('#txtbankname1').show();
                $('#txtnotecurrency').hide();
                $('#tdbank').show();
                $('#tdbank1').show();
                $('#tdbranch').hide();
                $('#tdbranch1').hide();
                //$('#txtchequeno')[0].value = "";
                $('#txtchequeno').attr('maxlength', '16');
            }

            else if (ratio.value == "5") {

                $('#tdbranch').hide();
                $('#tdate2').show();
                $('#tdate1').show();
                $('#tdate').show();
                $('#cheque').hide();
                $('#cash').show();
                $('#Tr1').show();
                $('#txtbankname1').show();
                $('#txtnotecurrency').hide();
                $('#tdbank').show();
                $('#tdbank1').show();
                $('#tdbranch').hide();
                $('#tdbranch1').hide();
                //$('#txtchequeno')[0].value = "";
                $('#txtchequeno').attr('maxlength', '16');
            }
        }


        function GetArrearsdata() {
            debugger;
            $.ajax
		({
		    type: "POST",
		    // data: "{student:'" + control + "'}",

		    data: "{student:'" + $('#txtapplicant')[0].value + "'}",

		    url: "AllFeeEntry.aspx/GetStudentArrearsdata",
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d != "" && msg.d != "null") {
		         //   $('#txtarrears')[0].value = msg.d[0].Arrears;
		            $('#tdarresbalance')[0].innerHTML = "Your Last Year Balance : " + msg.d[0].Arrears + ".00";
		        }
		        else {
		            $('#tdarresbalance')[0].value = "0.00";
		        }
		    },
		    error: function (msg) {
		    }
		});
}


function fnGetBankName() {
    debugger;
    $.ajax({
        type: "POST",
        data: "{}",
        url: "AllFeeEntry.aspx/getbankname",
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








//        function fnradiopayment(ratio) {
//            debugger;
//            if (ratio.value == "1") {
//                $('#cheque').hide();
//                $('#cash').show();
//                $('#txtnotecurrency').show();
//            }
//            else {
//                $('#cheque').show();
//                $('#cash').hide();
//                $('#txtnotecurrency').hide();
//            }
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
                window.open(msg.d);                
            }
        }

    });
}
    </script>
    <input type="hidden" id="HiddenMobile" enableviewstate="true" />
    <input type="hidden" id="HiddenLatefee" enableviewstate="true" />
    <input type="hidden" id="HiddenCompduration" enableviewstate="true" />
    <input type="hidden" id="HiddenComMonth" enableviewstate="true" />
    <input type="hidden" id="HiddenComputerFee" enableviewstate="true" />
    <input type="hidden" id="HiddenComLastmnt" enableviewstate="true" />
    <input type="hidden" id="HiddenMonthFee" enableviewstate="true" />
    <input type="hidden" id="HiddenTuiMonth" enableviewstate="true" />
    <input type="hidden" id="HiddenTuiLastmnt" enableviewstate="true" />
    <input type="hidden" id="HiddenExam1" enableviewstate="true" />
    <input type="hidden" id="HiddenExam2" enableviewstate="true" />
    <input type="hidden" id="HiddenInstallment" enableviewstate="true" />
    <input type="hidden" id="HiddenTermFeeI" enableviewstate="true" />
    <input type="hidden" id="HiddenTermFee" enableviewstate="true" />
    <input type="hidden" id="HiddenBounceAmt" enableviewstate="true" />

     <input type="hidden" id="hiddenbalance" enableviewstate="true" />
     <input type='hidden' id='PreviousInstallment' enableviewstate="true">
     <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a>
        <a  id="myfancymail"
            style="display: none;" href="../Email/Single_MAIL.aspx">
        </a>
    <%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
    Fee Collection >> <b> Academic Fee</b> </span>--%>
    <div class="header" style="padding-left: 0%;  height: 30px; display: none;">
        <table style="font-size: 16px;" align="center">
            <tr>
                <td id="g6"> <%--style="display: none;"--%>
                    <a href="AllFeeEntry.aspx">
                        <input type="radio" value="9" id="rbtmonth" checked="checked" class="inputRadio"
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
                <td id="g10" style="display: none;">
                    <a href="OtherFee.aspx">
                        <input type="radio" value="14" id="rbtother" class="inputRadio" name="menu" onclick="window.open('OtherFee.aspx','_self');" />&nbsp;&nbsp;OTHER</a>&nbsp;&nbsp;
                </td>
                <td id="g12" style="display: none;">
                    <a href="BookFee.aspx">
                        <input type="radio" value="6" id="rbtbook" class="inputRadio" name="menu" onclick="window.open('BookFee.aspx','_self');" />&nbsp;&nbsp;BOOK</a>&nbsp;&nbsp;
                </td>
                <td id="g13" style="display: none;">
                    <a href="UniformFee.aspx">
                        <input type="radio" value="5" id="rbtuniform" class="inputRadio" name="menu" onclick="window.open('UniformFee.aspx','_self');" />&nbsp;&nbsp;UNIFORM</a>&nbsp;&nbsp;
                </td>
                <td id="g15"style="display: none;">
                    <a href="BusFee.aspx">
                        <input type="radio" value="11" id="rbtbus" class="inputRadio" name="menu" onclick="window.open('BusFee.aspx','_self');" />&nbsp;&nbsp;BUS</a>&nbsp;&nbsp;
                </td>
                <td id="g16" style="display: none;">
                    <a href="DanceEntry.aspx">
                        <input type="radio" value="10" id="rbtdance" class="inputRadio" name="menu" onclick="window.open('DanceEntry.aspx','_self');" />&nbsp;&nbsp; DAY BOARDING</a>
                </td>
            </tr>
        </table>
    </div>
    <div class="header" style="background-color: #D6E5F5; color: #050D14;padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;UPDATE
                </center>
    </div>
    <div class="form">
        <table id="table2" class="data-table">
            <tr>
                <td class="col-sm-2" align="right" style="width: 10%">
                    Date
                </td>
                <td style="height: 5px; width: 10%;" colspan="2">
                    <input id="txtdate" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                 <td class="col-sm-2" align="right" style="width: 22%;">
                    Receipt No
                <%--</td>
                <td style="height: 5px; width: 138px;" colspan="1">--%>
                    <input id="txtreceiptno" onfocus="DoFocus(this);" style="width: 145px; display:inline;" onblur="onBlurvalidation(this);"
                        class="form-control input-sm" readonly="readonly" value="000" />
                </td>
                <td align="center" rowspan="1" style="color:Red;font-weight:bold; width: 26%;" >
                <span id="tdbalance"></span><br />
                <span id="tdbalancePreviousAcadmic"></span></td>

                <td align="center" rowspan="1" style="color:Red;font-weight:bold; display:none; width: 22%;" id="tdarresbalance" ></td>
                   <td align="center" colspan="1" rowspan="1" id="change"  style="font-weight: bold;  width: 22%;">
                    <%--<div class="summary-sky-color" style="font-weight: bold; width:80%; font-size: 12px; text-align: center; " >--%>
                      <%--  Enter student id for existing student details in applicant textbox.</div>--%>
                     <span style="color:Green;">Enter Studentcode </span>  <%-- <span style="font-size:medium;"> for </span><span style="color:blue; font-size:medium;"> Existing Student Details </span>--%> <span style="color:Red;"> in Applicant Box </span>
                     <%--</div>--%>
              
                </td>

                <td colspan="1" rowspan="1" id="change1" align="center"   style="font-weight: bold;  width: 22%;">
                        <%--<div style="font: bold 12px/30px Georgia,serif; ">--%>
                           <center> <span style="color:Green;"><strong>Enter</strong></span><span style="color:red;"><strong>&nbsp;Reecipt No</strong></span> <span style="color:green; "><strong>&nbsp;for</strong></span><span style="color:red; "><strong>&nbsp;Receipt Information</strong></span> </center>                    
                        <%--</div>--%>
                    </td>
            </tr>
            <tr>
               
               
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Applicant&nbsp;<font color="red" style="font-size:larger">*</font>
                </td>
                <td style="width: 138px" colspan="2">
                    <input id="txtapplicant" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
               
                <td style="width: 270px" align="center">
                    <input id="txtname" onfocus="DoFocus(this);" class="form-control input-sm" onblur="DoBlur(this);"
                        style="width: 200px;" disabled="disabled" />
                </td>
                 <td style="width: 270px" align="center">
                    <input id="txtsurname" onfocus="DoFocus(this);" class="form-control input-sm" onblur="DoBlur(this);"
                        style="width: 200px;" disabled="disabled" />
                </td>
                <td align="center" style="width: 270px;">
                    <input id="txtfathername" onfocus="DoFocus(this);" class="form-control input-sm"
                        onblur="DoBlur(this);" style="width: 200px; " disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Section
                </td>
                <td style="width: 138px" colspan="2">
                    <input id="txtbatchno" onfocus="DoFocus(this);" style="width: 145px;" disabled="disabled"
                        class="form-control input-sm" />
                </td>
              
                <td style="width: 270px" align="center" class="col-sm-2">
                    &nbsp;&nbsp; Student Name&nbsp;&nbsp;
                </td>
                  <td style="width: 270px" align="center" class="col-sm-2">
                    Surname&nbsp;&nbsp;
                </td>
                <td style="width: 270px" align="center" class="col-sm-2">
                    &nbsp;&nbsp; Father Name&nbsp;&nbsp;
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Standard
                </td>
                <td style="width: 138px" colspan="2">
                    <select id="ddlclass" style="width: 145px;" disabled="disabled" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Division&nbsp;<span style="display: inline-block;">
                        <input id="txtdivision" onfocus="DoFocus(this);" style="width: 145px;" class="form-control input-sm"
                            maxlength="1" disabled="disabled" />
                    </span></span>
                </td>
                <td rowspan="2" colspan="2" align="right">


                    <table id="Table1" align="center" style="background-color: #ffffe1;" border="1px solid">
                        <tr>
                            <td align="center" style="width: 450px">
                                <span>
                                    <input type="checkbox" id="Checkbox6" value="6" name="chkmonth" disabled="disabled" />Jun&emsp;&emsp;
                                    <span style="display: inline-block;">
                                        <input type="checkbox" id="Checkbox7" value="7" name="chkmonth" disabled="disabled" />Jul&emsp;&emsp;
                                        <span style="display: inline-block;">
                                            <input type="checkbox" id="Checkbox8" value="8" name="chkmonth" disabled="disabled" />Aug&emsp;&emsp;
                                            <span style="display: inline-block;">
                                                <input type="checkbox" id="Checkbox9" value="9" name="chkmonth" disabled="disabled" />Sep&emsp;&emsp;
                                                <span style="display: inline-block;">
                                                <input type="checkbox" id="Checkbox10" value="10" name="chkmonth" disabled="disabled" />Oct&emsp;&emsp;
                                    <span style="display: inline-block;">
                                        <input type="checkbox" id="Checkbox11" value="11" name="chkmonth" disabled="disabled" />Nov&emsp;&emsp;
                                          </span></span>   </span></span></span></span>
                            </td>
                        </tr>

                  
                        <tr>
                            <td align="center" style="width: 450px">
                                <span>
                                   <input type="checkbox" id="Checkbox12" value="12" name="chkmonth" disabled="disabled" />Dec&emsp;&emsp;
                                            <span style="display: inline-block;">
                                                <input type="checkbox" id="Checkbox1" value="1" name="chkmonth" disabled="disabled" />Jan&emsp;&emsp;
                                    <input type="checkbox" id="Checkbox2" value="2" name="chkmonth" disabled="disabled" />Feb&emsp;&emsp;
                                    <span style="display: inline-block;">
                                        <input type="checkbox" id="Checkbox3" value="3" name="chkmonth" disabled="disabled" />Mar&emsp;&emsp;
                                        <span style="display: inline-block;">
                                            <input type="checkbox" id="Checkbox4" value="4" name="chkmonth" disabled="disabled" />Apr&emsp;&emsp;
                                            <span style="display: inline-block;">
                                                <input type="checkbox" id="Checkbox5" value="5" name="chkmonth" disabled="disabled" />MAy
                                            </span></span></span></span>
                            </td>
                        </tr>
                    </table>



                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    GR No
                </td>
                <td style="width: 138px" colspan="2">
                    <input id="txtgrnumber" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 145px;"
                        class="form-control input-sm" disabled="disabled" style="background-color: #FFFFCC;" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Roll No&nbsp;<span style="display: inline-block;">
                        <input id="txtrollnumber" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 145px;"
                            class="form-control input-sm" disabled="disabled" />
                    </span></span>
                </td>
            </tr>
            <tr>
                <td align="center" colspan="6" 
                    style="background-color: #D6E5F5; font-weight: bold;">
                    Select Fee Type
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Month
                </td>
                <td style="width: 138px" align="left" colspan="2">
                    <input onclick="OnclickCheckbox(this);" name="feetype" type="checkbox" value="9"
                        id="Checkbox18">
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Month Fee&nbsp;<span style="display: inline-block;">
                        <input type="text" value="0" id="txtmonthfee" onfocus="DoFocus(this);" style="width: 145px;"
                            class="form-control input-sm" disabled="disabled" />
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>No of Month&nbsp;<span style="display: inline-block;">
                        <input id="txtnoofmonth" value="0" disabled="disabled" onfocus="DoFocus(this);" style="width: 145px;"
                            onblur="onblurCalculation(this);" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" />
                    </span></span>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Computer
                </td>
                <td style="width: 138px" align="left" colspan="2">
                    <input type="checkbox" name="feetype" onclick="OnclickCheckbox(this);" value="9"
                        id="Checkbox13">
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Computer Fee&nbsp;<span style="display: inline-block;">
                        <input id="txtcomputerfee" disabled="disabled" value="0" onfocus="DoFocus(this);"
                            style="width: 145px;" onblur="onblurCalculation(this);" class="form-control input-sm"
                            onkeydown="fnNumericvalidation(this);" />
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>No of Month&nbsp;<span style="display: inline-block;">
                        <input id="txtcompmonth" disabled="disabled" value="0" onfocus="DoFocus(this);" style="width: 145px;"
                            onblur="onblurCalculation(this);" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" />
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px; display:none;">
                    <span>Previous Month&nbsp;<span style="display: inline-block;">
                        <input id="txtpreviouscom" disabled="disabled" onfocus="DoFocus(this);" style="width: 145px;"
                            onblur="onblurCalculation(this);" value="0" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" />
                    </span></span>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Term
                </td>
                <td style="width: 138px" align="left" colspan="2">
                   <label class="checkbox-inline">
                         <input name="feetype" type="checkbox" onclick="OnclickCheckbox(this);" value="9"
                        id="Checkbox19">Term-I</label>
                <label class="checkbox-inline">
                    <input name="feetype" type="checkbox" onclick="OnclickCheckbox(this);" value="9"
                        id="Checkbox14">Term-II
                        </label>
                &nbsp;</td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Term Fee&nbsp;<span style="display: inline-block;">
                        <input id="txttermfee" disabled="disabled" onfocus="DoFocus(this);" value="0" style="width: 145px;"
                            onblur="onblurCalculation(this);" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" />
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Late Fee&nbsp;<span style="display: inline-block;">
                        <input id="txtlatefee" value="0" onfocus="DoFocus(this);" style="width: 145px;" onblur="onblurCalculation(this);"
                            class="form-control input-sm" onkeydown="fnNumericvalidation(this);" />
                    </span></span>
                </td>

                  <td class="col-sm-2" align="right" style="width: 270px">
                  <span>  &nbsp; <input type="checkbox" id="Checkbox20" value="1" name="radiobutton2" onclick="EnableDisableTextBox(this)"/></span><span style="display: inline-block;">Concession&nbsp;</span >
                    <span style="display: inline-block;">
                        <input id="txtdiscount" value="0" onfocus="DoFocus(this);" style="width: 145px;" onblur="onblurCalculation(this);"
                            class="form-control input-sm" onkeydown="fnNumericvalidation(this);" disabled="disabled"/>
                    </span>
                </td>
                <%--<td class="col-sm-2" align="right" style="width: 270px">
                    <span>Roll No&nbsp;<span style="display: inline-block;"> </span></span>
                </td>--%>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Exam
                </td>
                <td style="width: 138px" align="left" colspan="2">
                    <label class="checkbox-inline">
                        <input onclick="OnclickCheckbox(this);" name="feetype" type="checkbox" id="Checkbox15"
                            value="9">Sem-I
                    </label>
                    &nbsp;<label class="checkbox-inline"><input onclick="OnclickCheckbox(this);" name="feetype" type="checkbox" id="Checkbox16"
                            value="9">Sem-II
                    </label>
                &nbsp;</td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Exam Fee&nbsp;<span style="display: inline-block;">
                        <input id="txtexamfee" disabled="disabled" value="0" onfocus="DoFocus(this);" style="width: 145px;"
                            onblur="onblurCalculation(this);" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" />
                    </span></span>
                </td>
               
             <td style="text-align: center;" colspan="2">
                        <input type="radio" id="rdcash" value="1" name="radiobutton1" onclick="fnradiopayment(this)"
                            checked />CASH&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                          
                            <input type="radio" id="rdcheque"
                                value="2" name="radiobutton1" onclick="fnradiopayment(this)" />
                                CHEQUE/DD&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <span style="display:none;"> 
                                <input type="radio" id="Radio1"
                                value="3" name="radiobutton1" onclick="fnradiopayment(this)" />
                                ONLINE&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                 
                                
                               <span style="display:none;">  <input type="radio" id="rbtdd"
                                value="4" name="radiobutton1" onclick="fnradiopayment(this)" />
                                DD &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                <input type="radio" id="Radio2"
                                value="5" name="radiobutton1" onclick="fnradiopayment(this)" />
                                UPI
                                
             </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 14%">
                    Installment / Other Fee
                </td>
                <td align="left" class="style1">
                    <input onclick="OnclickCheckbox(this);" name="feetype" type="checkbox" value="9"
                        id="Checkbox17">
                </td>
                <td style="width: 138px; color:Red;font-weight:bold;" align="left" id="td1">
                    &nbsp;</td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Pending&nbsp;<span style="display: inline-block;">
                        <input id="txtinstallment" onfocus="DoFocus(this);" style="width: 145px;" disabled="disabled"
                            value="0" onblur="onblurCalculation(this);" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" />
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Installment/Other Fee&nbsp;<span style="display: inline-block;">
                        <input id="txtinstallpaid" onfocus="DoFocus(this);" style="width: 145px;" disabled="disabled"
                            value="0" onblur="onblurCalculation(this);" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" />
                    </span></span>
                </td>
                <%--<td class="col-sm-2" align="right" style="width: 270px">
                </td>--%>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Previous Paid&nbsp;<span style="display: inline-block;">
                        <input id="txtpreviousPaidIns" disabled="disabled" onfocus="DoFocus(this);" style="width: 145px;"
                            onblur="onblurCalculation(this);" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" />
                    </span></span>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    Selected Fee
                </td>
                <td style="width: 138px" colspan="2">
                    <input id="txttotalfee" disabled="disabled" onfocus="DoFocus(this);" style="width: 145px;"
                        onblur="DoBlur(this);" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                        maxlength="6" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Net Fee&nbsp;<span style="display: inline-block;">
                        <input id="txtnetfee" onfocus="DoFocus(this);" disabled="disabled" style="width: 145px;"
                            onblur="DoBlur(this);" class="form-control input-sm" />
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Fee Paid&nbsp;<span style="display: inline-block;">
                        <input id="txtpaidfee" onfocus="DoFocus(this);" style="width: 145px;" onblur="onblurCalculation(this);"
                            value="0" class="form-control input-sm" />
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Balance&nbsp;<span style="display: inline-block;">
                        <input id="txtbalance" onfocus="DoFocus(this);" disabled="disabled" style="width: 145px;"
                            onblur="DoBlur(this);" class="form-control input-sm" />
                    </span></span>
                </td>
            </tr>
         <%--   <tr id="cheque" style="display:none;">
                <td class="col-sm-2" align="right" style="width: 15%">
                    Cheque/DD No
                </td>
                <td style="width: 138px" colspan="2">
                    <input id="txtchequeno" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" maxlength="6" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Cheque Date&nbsp;<span style="display: inline-block;">
                        <input id="txtchequedate" onfocus="DoFocus(this);" maxlength="10" style="width: 145px;" placeholder="dd/mm/yyyy"
                            onblur="DoBlur(this);" class="form-control input-sm" />
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Bank&nbsp;<span style="display: inline-block;">
                        <input id="txtbankname" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" />
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Branch&nbsp;<span style="display: inline-block;">
                        <input id="txtbranch" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" />
                    </span></span>
                </td>
            </tr>--%>



           <%-- <tr id="cash">
                <td class="col-sm-2" align="right" style="width: 15%">
                    500 NOTE
                </td>
                <td style="width: 138px">
                    <input id="txtfive" onfocus="DoFocus(this);" style="width: 145px;"
                        onblur="DoBlur(this);" class="form-control input-sm"/>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>1000 NOTE&nbsp;<span style="display: inline-block;">
                        <input id="txtone" onfocus="DoFocus(this);" style="width: 145px;"
                            onblur="DoBlur(this);" class="form-control input-sm" />
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>2000 NOTE&nbsp;<span style="display: inline-block;">
                        <input id="txttwo" onfocus="DoFocus(this);" style="width: 145px;" onblur="onblurCalculation(this);" class="form-control input-sm" />
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">                    
                </td>
            </tr>--%>
 <%--           <tr id="Tr1" style="display:none;">
                <td class="col-sm-2" align="right" style="width: 15%">
                    Cheque/DD No
                </td>
                <td style="width: 138px" colspan="2">
                    <input id="Text5" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" maxlength="6" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Cheque Date&nbsp;<span style="display: inline-block;">
                        <input id="Text6" onfocus="DoFocus(this);" maxlength="10" style="width: 145px;" placeholder="dd/mm/yyyy"
                            onblur="DoBlur(this);" class="form-control input-sm" />
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Bank&nbsp;<span style="display: inline-block;">
                    <input id="txtbankname" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" />

                           <%--  <select id="Select1"  style="width:150px;">
                        </select>
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Branch&nbsp;<span style="display: inline-block;">
                        <input id="Text7" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" />
                    </span></span>
                </td>
               </tr>--%>

            <tr>
                <td class="col-sm-2" align="right" style="width: 15%" id="cheque">
                    Cheque No
                </td>
                 <td class="col-sm-2" align="right" style="width: 15%" id="Tr1">
                   Refrence No.
                </td>
                <td style="width: 138px" id="tdate"  colspan="2">
                    <input id="txtchequeno" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);"  />
                </td>
                <td class="col-sm-2" align="right" style="width: 15%" id="tdate1">
                   Date&nbsp;
                  <%--</td>
                   <td style="width: 138px" id="tdate2">--%>
                     
                        <input id="txtchequedate" onfocus="DoFocus(this);" maxlength="10" style="width: 145px; display:inline;" placeholder="dd/mm/yyyy"
                            onblur="DoBlur(this);" class="form-control input-sm" />
                
                </td>
                  <td class="col-sm-2" align="right" style="width: 270px" id="tdbank1">
                    <span>Bank&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<span style="display: inline-block;">
                    
                        <select id="txtbankname" style="width: 145px;" class="form-control input-sm">
                            <option value="0">Select</option>
                        </select>
                    
                        <%--<input id="txtbankname" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" />--%>

                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px" id="tdbranch1">
                    <span>Branch&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtbranch" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" />

                    </span></span>
                </td>
         
            </tr>

               <tr id="txtnotecurrency">
                    <td class="col-sm-2" align="right" style="width: 14%">
                       Currency
                    </td>
                    <td style="width: 275px;" align="left" colspan="3">
                        <textarea rows="2" id="txtCurrency" style="width: 300" class="form-control input-sm"></textarea>
                    </td>
                    </tr>
                    
                    <tr id="trdiscountreason">
                    <td class="col-sm-2" align="right" style="width: 18%">
                       Concession Reason
                    </td>
                    <td style="width: 275px;" align="left" colspan="3">
                        <textarea rows="2" id="txtdiscountreason" style="width: 300" class="form-control input-sm"></textarea>
                    </td>
                    </tr>
            <tr>
              <td colspan="4" style="height: 5px; background-color: Silver; color: Red; font-weight: bold;
                    font-size: large;" align="center" id="tdremarks">
                </td>
            </tr>
            <tr>
                <td colspan="6" align="center" style="padding-left: 0%">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertFeesDetails();" />
                    <input class="button" id="btnview" value="Print" type="button" onclick="ShowmodaldialogueBox();"
                         style="width: 130px;" />                     
                     <%--<asp:Button ID="motiwhatsapp" runat="server" Text="Whatsapp Send" OnClick="SendWhatsapp" class="ion-social-whatsapp" ></asp:Button>--%>
                     <input class="fa fa-whatsapp btn btn-success" id="btnmoti" value=" &#xf232; Send Whatsapp" type="button" onclick="chalnikal();"
                      disabled="disabled" style="font-size:18px;"/>    
                    <input class="button" id="btnclear" value="Refresh" type="button" onclick="location.reload();" />
               <%--     <input class="button" id="btnDelete" value="Delete" type="button" onclick="DeleteReceipt();"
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
