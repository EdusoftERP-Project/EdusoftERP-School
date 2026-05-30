<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BusFee.aspx.cs" Inherits="Entry_TuitionFee" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <%--<script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>--%>
     <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
   <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery.mask/1.14.10/jquery.mask.js"></script>
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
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
         .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
        .style1
        {
            width: 15%;
            height: 21px;
        }
        .style2
        {
            width: 138px;
            height: 21px;
        }
        .style3
        {
            width: 270px;
            height: 21px;
        }
        .style4
        {
            width: 15%;
        }
        .style6
        {
            width: 138px;
        }
        .style7
        {
            width: 270px;
        }
    </style>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#txtfeepaid').prop('disabled', 'disabled');
            $('#txtchequedate')[0].value = fngetDate();
            $('#cheque').hide();
            $('#tddd').hide();
            $('#cash').hide();

            $('#tdbank').hide();
            $('#tdbanktxt').hide();
            $('#tdbank1').hide();
            $('#tdbranch').hide();
            $('#tdbranchtxt').hide();
            $('#tdbranchtxt').hide();
            $('#tdbranch1').hide();
            $('#cheque').hide();
            $('#cash').show();
            $('#Tr1').hide();
            $('#tdbranch').hide();
            $('#tdate').hide();
            $('#tdate2').hide();
            $('#tdatetxt').hide();
            $('#tdate1').hide();
            $('#txtbankname1').hide();

            $('#txtnotecurrency').show();

            $('#txtbankname').bind('keyup', function (e) {
                if ($('#txtbankname')[0].value.length >= 1) {
                    fngetbankname($('#txtbankname'));
                }
            });

            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "", "");
            fnAccessApply(Controlarr);
            //            GetMenuSubmDetails("6");
            var array;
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
                    url: "BusFee.aspx/GetStudentCodeFromRef",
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
//            $('#txtchequeno').bind('keydown', function (e) {
//                debugger;
//                var key = e.which;
//                if (key == 13) {
//                    e.preventDefault();
//                    //                    if ($('#txtchequeno')[0].value != "6") {
//                    if ($('#txtchequeno')[0].value != "14") {
//                        checkLength($('#txtchequeno'));
//                    }
//                }
            //            });
            $('#txtchequeno').blur(function () {
                if ($('#txtchequeno')[0].value.length > 2) {
                    if ($('#txtchequeno')[0].value.length < 6) {
                        jAlert('Please enter proper cheque no.', 'Information Message', function () {
                            $('#txtchequeno').focus();
                        });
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
            //            $('#txtchequedate').datepicker({
            //                showOn: "button",
            //                buttonImage: "../Images/calendar.gif",
            //                buttonImageOnly: true,
            //                buttonText: "Select date",
            //                dateFormat: 'dd/mm/yy'
            //            });

            //            $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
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
            $('#txtnoofmonth').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtnoofmonth')[0].value == "") {
                        jAlert('Please enter  No Of Months', 'Information Message', function (r) {
                            $('#txtnoofmonth').focus();
                        });
                        return;
                    }
                    else {
                        onblurCalculation(this);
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
        var previousmonth = 0, paid = 0, hiddenduration = 12, hiddenprevious = 0, hiddenDateMonth = "", hiddenisbounce = 0, registerdate = 0;
        var x = 0;
        var endmonth = 0;
//        function fnGetMonth() {
//            debugger;
//            if (parseInt(hiddenprevious) == "" || parseInt(hiddenprevious) == null) {
//                hiddenprevious = 0;
//            }
//            var month = new Array();
//            month[1] = "Jan";
//            month[2] = "Feb";
//            month[3] = "Mar";
//            month[4] = "Apr";
//            month[5] = "May";
//            month[6] = "Jun";
//            month[7] = "Jul";
//            month[8] = "Aug";
//            month[9] = "Sep";
//            month[10] = "Oct";
//            month[11] = "Nov";
//            month[12] = "Dec";

//          //  x = parseInt(registerdate);
//            x = parseInt(6);

//            //		 x=d.getMonth();
//            //        var x=5;
//            var current = parseInt($('#txtnoofmonth')[0].value);
//            var previous = parseInt(hiddenprevious)+6;
//            if (parseInt(previous) > 12) {
//                debugger;
//                var aa = previous - 12;
//                previous = aa;
//            }
//            var total = previous + current;
//            var a;
//            if ($('input[name=Chknewupdate]:checked').val() == "1") {
//                var current = parseInt($('#txtnoofmonth')[0].value) * 1;
//                total = previous + current;
//            }
//            if ($('input[name=Chknewupdate]:checked').val() == "2") {
//                debugger;
//                current = parseInt($('#txtnoofmonth')[0].value) * 1;
//                previous = parseInt(hiddenprevious) - paid + x;
//                if (parseInt(previous) > 12) {
//                    var aa = previous - 12;
//                    previous = aa;
//                }
//                total = previous + current;
//            }
//            for (var i = previous; i < total; i++) {
//                debugger;
//                if (i > 12)
//                    a = i - 12;
//                else
//                    a = i;
//            }
//            var d = new Date();
//            var mm = month[previous];
//            var nn = month[a];
//            if (mm == nn)
//                hiddenDateMonth = nn;
//            else
//                hiddenDateMonth = mm + "-" + nn;
        //        }
        function fnGetMonth() 
        {
            debugger;
            if (parseInt(hiddenprevious) == "" || parseInt(hiddenprevious) == null) 
            {
                hiddenprevious = 0;
            }
            var month = new Array();
//            month[1] = "Jan";
//            month[2] = "Feb";
//            month[3] = "Mar";
//            month[4] = "Apr";
//            month[5] = "May";
//            month[6] = "Jun";
//            month[7] = "Jul";
//            month[8] = "Aug";
//            month[9] = "Sep";
//            month[10] = "Oct";
//            month[11] = "Nov";
            //            month[12] = "Dec";
           
            month[1] = "Jun";
            month[2] = "Jul";
            month[3] = "Aug";
            month[4] = "Sep";
            month[5] = "Oct";           //  -- g --
            month[6] = "Nov";
            month[7] = "Dec";
            month[8] = "Jan";
            month[9] = "Feb";
            month[10] = "Mar";
            month[11] = "Apr";
            month[12] = "May";

//            month[11] = "Apr";
//            month[12] = "May";
//            month[1] = "Jun";
//            month[2] = "Jul";
//            month[3] = "Aug";
//            month[4] = "Sep";
//            month[5] = "Oct";
//            month[6] = "Nov";
//            month[7] = "Dec";
//            month[8] = "Jan";
//            month[9] = "Feb";
//            month[10] = "Mar";
          
               x = parseInt(registerdate);
            //x = parseInt(4);
            //		 x=d.getMonth();
            //        var x=5;
            var current = parseInt($('#txtnoofmonth')[0].value);
            var previous = parseInt(hiddenprevious) + parseInt(registerdate);//  4;
            if (parseInt(previous) > 12) 
            {
                var aa = previous - 12;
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
                if (parseInt(previous) > 12) {
                    var aa = previous - 12;
                    previous = aa;
                }
                total = previous + current;
            }
            for (var i = previous; i < total; i++) {
                if (i > 12)
                    a = i - 12;
                else
                    a = i;
            }
            var d = new Date();
            var mm = month[previous];
            var nn = month[a];
            if (mm == nn)
                hiddenDateMonth = nn;
            else
                hiddenDateMonth = mm + "-" + nn;
        }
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
            debugger;
            if ($('#txtapplicant')[0].value.length < 5) {
                if ($('input[name="Chknewupdate"]:checked').val() == "1")
                    fngetdataOnStudentCodeEnter();
            }
        }
        function fngetdataOnStudentCodeEnter() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{student:'" + $('#txtapplicant')[0].value + "'}",
                url: "BusFee.aspx/GetdetailsOnStudentEnter",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d == "-25") {
                                jAlert('Record Not Found .', 'Information Message', function (r) {
                                    $('#txtapplicant').focus();
                                });
                            }
                            if (msg.d.length > 0) {
                                $('#lblfrom')[0].innerHTML = msg.d[0].StartTime + "  TO  " +msg.d[0].EndTime;
                               // $('#lblto')[0].innerHTML = "  " + msg.d[0].EndTime;
                                $('#txttlmnth')[0].value = msg.d[0].Total1;
                                $('#txtpaidfee')[0].value = msg.d[0].PreviousTotalPaidFee;
                                $('#txtbalance')[0].value = msg.d[0].TotalFee - msg.d[0].PreviousTotalPaidFee;
                               
                                $('#txtapplicant').attr('disabled', 'disabled');
                                $('#txtsurname')[0].value = msg.d[0].SurName;
                                $('#txtname')[0].value = msg.d[0].Name;
                                $('#txtfathername')[0].value = msg.d[0].FatherName;
                                $('#txtgrnumber')[0].value = msg.d[0].GRNumber;
                                $('#HiddenMobile')[0].value = msg.d[0].SelfMobile;
                                $('#txtbatchno')[0].value = msg.d[0].BatchCode;
                                $("#ddlclass")[0].value=  msg.d[0].strClass;
                                $('#txtdivision')[0].value = msg.d[0].Division;
                                $('#txtdestination')[0].value = msg.d[0].Destination;
                               // $('#txtsource')[0].value = msg.d[0].Source;
                                $('#txtrollnumber')[0].value = msg.d[0].RollNumber;
                               // $('#txtnetpayable')[0].value = parseFloat(msg.d[0].Amount) + parseFloat(msg.d[0].BalanceFee);
                                $('#txttotalfee')[0].value = parseFloat(msg.d[0].TotalFee);
                                $('#hiddenbalance')[0].value = msg.d[0].BalanceFee;
                                $('#txtbusfee')[0].value = msg.d[0].Amount;
                                $('#hiddenMonth')[0].value = parseInt(msg.d[0].Month) + parseInt(msg.d[0].NO);          //paidmonth
                                hiddenprevious = parseInt(msg.d[0].Month) + parseInt(msg.d[0].NO);                                  
                                registerdate = msg.d[0].Date;
                                endmonth = msg.d[0].TotalNoofMonth;
                                //                                fnGetMonth();
                                //                                for (var i = 0; i < parseInt($('#hiddenMonth')[0].value); i++) {
                                //                                    if (i <= 6 && (i + x) <= 12)
                                //                                        $('#Checkbox' + (i + x)).attr('checked', 'checked');
                                //                                    else
                                //                                        $('#Checkbox' + ((i + x) - 12)).attr('checked', 'checked');
                                //                                }
                                //                                if ($('#hiddenbalance')[0].value != 0 && $('#hiddenbalance')[0].value >= 0)
                                //                                    $('#tdremarks')[0].innerHTML = "This student has to pay penalty of " + msg.d[0].BalanceFee + " for cheque bounce.";
                                //                                else {
                                //                                    $('#tdremarks').empty();
                                //                                }
                                //                                $('#txtnoofmonth').focus();
                                //                            }
                                //                        }
                                fnGetMonth();
                                for (var i = 0; i < parseInt($('#hiddenMonth')[0].value); i++) {
//                                    if (i <= 8 && (i + x) <= 12)
                                        $('#Checkbox' + (i + x)).attr('checked', 'checked');
//                                    else
//                                        $('#Checkbox' + ((i + x) - 12)).attr('checked', 'checked');
                                }
                                if ($('#hiddenbalance')[0].value != 0 && $('#hiddenbalance')[0].value >= 0)
                                    $('#tdremarks')[0].innerHTML = "This student has to pay penalty of " + msg.d[0].BalanceFee + " for cheque bounce.";
                                else {
                                    $('#tdremarks').empty();
                                }
                                $('#txtnoofmonth').focus();
                            }
                        }
                        else {
                            jAlert('Student not register for bus', 'Information Message', function (r) {
                                $('#txtapplicant').focus();
                            });
                            return;
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Record Not Fount', 'Error Message', function (r) {
                    });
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
            debugger;
            $.ajax({
                type: "POST",
                url: "BusFee.aspx/GetStudentCode",
                data: "{surname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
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
		    url: "BusFee.aspx/GetExistingFeeEntryDetails",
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
        function AssignvalueTextBoxesReceiptDetails(msg) {
            debugger;
            $('#txtdate')[0].value = msg.d[0].Date;
            $('#txtapplicant')[0].value = msg.d[0].StudentCode;
            $('#txtsurname')[0].value = msg.d[0].SurName;
            $('#txtname')[0].value = msg.d[0].Name;
            $('#txtfathername')[0].value = msg.d[0].FatherName;
            $('#txtgrnumber')[0].value = msg.d[0].GRNumber;
            $('#txtbatchno')[0].value = msg.d[0].BatchCode;
            $('#txtdivision')[0].value = msg.d[0].Division;
            $('#txtbusfee')[0].value = msg.d[0].monthfee;
            $('#HiddenMobile')[0].value = msg.d[0].SelfMobile;
            $('#hiddenamount')[0].value = msg.d[0].Amount;
            if ($('#hiddenamount')[0].value == "") {
                $('#hiddenamount')[0].value = 0;
            }
            $('#txtrollnumber')[0].value = msg.d[0].RollNumber;
            $("#ddlclass")[0].value=msg.d[0].strClass;
            $('#hiddenNoOfMonth')[0].value = parseInt(msg.d[0].Month);
            $('#hiddenMonth')[0].value = parseInt(msg.d[0].NO);
            paid = msg.d[0].Month;
            $('#txtnoofmonth')[0].value = msg.d[0].Month;
          //  $('#txtnetpayable')[0].value = msg.d[0].PaidFee;
            $('#txttotalfee')[0].value = msg.d[0].PaidFeeNEW;
            $('#txtfeepaid')[0].value = msg.d[0].PaidFee;
            $('#txtchequedate')[0].value = msg.d[0].ChequeDate;
            hiddenisbounce = msg.d[0].Caste;
            $('#txtchequeno')[0].value = msg.d[0].cheque;
            $('#txtbankname')[0].value = msg.d[0].BankName;
            $('#txtbranch')[0].value = msg.d[0].BranchName;
            //		$('#txtdate')[0].value=msg.d[0].CreatedDate;
          //  $('#txtsource')[0].value = msg.d[0].Source;
            $('#txtdestination')[0].value = msg.d[0].Destination;
            $('#hiddenbalance')[0].value = msg.d[0].BalanceFee;
            $('#txttlmnth')[0].value = msg.d[0].Total2 ;
            $('#txtpaidfee')[0].value = msg.d[0].Amount;
            $('#txtbalance')[0].value = msg.d[0].PaidFeeNEW - msg.d[0].Amount;
            $('#lblfrom')[0].innerHTML = msg.d[0].StartTime +"  " +"TO" +"  "+ msg.d[0].EndTime;
            //$('#lblto')[0].innerHTML = msg.d[0].EndTime;
           // $('#txtCurrency')[0].value = msg.d[0].GRNumber1;
         //   $('#txtCurrency')[0].value = msg.d[0]._EnyStuName;
          //  $('#txtdiscount')[0].value = msg.d[0].DiscountFee;
            // ** Online ***
            if (msg.d[0].NativeAddress == "1") {
                $('#cheque').hide();
                $('#tddd').hide();
                $('#cash').show();
                $('#Tr1').hide();
                $('#tdbranch').hide();
                $('#tdbranchtxt').hide();
                $('#tdbranch1').hide();
                $('#tdate').hide();
                $('#tdatetxt').hide();
                $('#tdate1').hide();
                $('#tdate2').hide();
                $('#txtbankname1').hide();
                $('#tdbank').hide();
                $('#tdbanktxt').hide();
                $('#tdbank1').hide();
                $('#txtnotecurrency').show();
                $('#rdcash').prop('checked', 'checked');
                $('#rdcheque').prop('checked', null);
                $('#Radio1').prop('checked', null);
            }
            else if (msg.d[0].NativeAddress == "2") {

                $('#cheque').show();
                $('#tddd').hide();
                $('#cash').hide();
                $('#Tr1').hide();
                $('#tdate').show();
                $('#tdatetxt').show();
                $('#tdate1').show();
                $('#tdate2').show();
                $('#tdbranch').show();
                $('#txtbankname1').show();
                $('#tdbank').show();
                $('#tdbanktxt').show();
                $('#tdbank1').show();
                $('#tdbranch').show();
                $('#tdbranchtxt').show();
                $('#tdbranch1').show();
                $('#tdbranch2').show();
                $('#ModeThrough').hide();
                $('#txtnotecurrency').hide();
                $('#rdcheque').prop('checked', 'checked');
                $('#rdcash').prop('checked', null);
                $('#Radio1').prop('checked', null);
            }
            else if (msg.d[0].NativeAddress == "3") {

                $('#tdbranch').hide();
                $('#tdate2').show();
                $('#tdatetxt').show();
                $('#tdate1').show();
                $('#tdate').show();
                $('#cheque').hide();
                $('#tddd').hide();
                $('#cash').show();
                $('#Tr1').show();
                $('#txtbankname1').show();
                $('#txtnotecurrency').hide();
                $('#tdbank').show();
                $('#tdbanktxt').show();
                $('#tdbank1').show();
                $('#tdbranch').hide();
                $('#tdbranchtxt').show();
                $('#tdbranch1').show();
                $('#tdbranchtxt').hide();
                $('#tdbranch1').hide();
                $('#Radio1').prop('checked', 'checked');
                $('#rdcheque').prop('checked', null);
                $('#rdcash').prop('checked', null);
            }
            else if (msg.d[0].NativeAddress == "4") {

                $('#cheque').hide();
                $('#tddd').show();
                $('#cash').hide();
                $('#Tr1').hide();
                $('#tdate').show();
                $('#tdatetxt').show();
                $('#tdate1').show();
                $('#tdate2').show();
                $('#tdbranch').show();
                $('#txtbankname1').show();
                $('#tdbank').show();
                $('#tdbanktxt').show();
                $('#tdbank1').show();
                $('#tdbranch').show();
                $('#tdbranchtxt').show();
                $('#tdbranch1').show();
                $('#tdbranchtxt').show();
                $('#tdbranch1').show();
                $('#txtnotecurrency').hide();
                $('#rddd').prop('checked', 'checked');
                $('#rdcash').prop('checked', null);
                $('#Radio1').prop('checked', null);
            }
            else if (msg.d[0].NativeAddress == "5") {

                $('#tdbranch').hide();
                $('#tdate2').show();
                $('#tdatetxt').show();
                $('#tdate1').show();
                $('#tdate').show();
                $('#cheque').hide();
                $('#tddd').hide();
                $('#cash').show();
                $('#Tr1').show();
                $('#txtbankname1').show();
                $('#txtnotecurrency').hide();
                $('#tdbank').show();
                $('#tdbanktxt').show();
                $('#tdbank1').show();
                $('#tdbranch').hide();
                $('#tdbranchtxt').show();
                $('#tdbranch1').show();
                $('#tdbranch2').hide();
                $('#ModeThrough').show();
                $('#rdcard').prop('checked', 'checked');
                $('#rdcheque').prop('checked', null);
                $('#rdcash').prop('checked', null);
            }




            var totalmonths = parseInt(msg.d[0].NO);
            hiddenprevious = parseInt(msg.d[0].NO);
            registerdate = msg.d[0].CreatedDate;
            endmonth = msg.d[0].Noofmonth;
//            fnGetMonth();
//            for (var i = 0; i < parseInt(totalmonths); i++) {
//                if (i <= 6 && (i + x) <= 12)
//                    $('#Checkbox' + (i + x)).attr('checked', 'checked');
//                else
//                    $('#Checkbox' + ((i + x) - 12)).attr('checked', 'checked');
//            }
//            if (msg.d[0].SubCaste == 1) {
//                jAlert('Cheque Bounce on this Receipt.', 'Enter Valid Date', function (r) {
//                    OnRadioClick($('#rbtnew')[0]);
//                });
//            }
            fnGetMonth();
            for (var i = 0; i < parseInt(totalmonths); i++) {
                if (i <= 12 && (i + x) <= 12)
                    $('#Checkbox' + (i + x)).attr('checked', 'checked');
                else
                    $('#Checkbox' + ((i) - 12)).attr('checked', 'checked');
            }
            if (msg.d[0].SubCaste == 1) {
                jAlert('Cheque Bounce on this Receipt.', 'Enter Valid Date', function (r) {
                    OnRadioClick($('#rbtnew')[0]);
                });
            }
            else
                $('#txtfeepaid').focus();
        }
        function DoColulationBlur(control) {
            fnGetMonth();
            if (control.value != "") {
                //                control.className = 'normalfld';
                if (control.id == "txtdiscount") {
                    //$('#txtnetpayable')[0].value = parseInt($('#txttotalfee')[0].innerHTML) - parseInt($('#txtdiscount')[0].value);
                }
                else {
                   // $('#txtbalance')[0].value = parseFloat($('#txtnetpayable')[0].value) - parseFloat($('#txtfeepaid')[0].value);
                }
            }
            if ($('input[name="Chknewupdate"]:checked').val() == "1" && (parseInt($('#hiddeninsert')[0].value) <= "12" || parseInt($('#hiddeninsert')[0].value) < "12")) {
//                if (($('#txtfeepaid')[0].value + ".00") != $('#txtnetpayable')[0].value) {
//                    if (($('#txtfeepaid')[0].value) != $('#txtnetpayable')[0].value) {
//                        jAlert('You need to enter full amount.', 'Information Message', function (r) {
//                            $('#txtfeepaid')[0].value = 0.00;
//                            $('#txtfeepaid').focus();
//                        });
//                        return;
//                    }
//                }
            }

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
            $('#txttotalfee')[0].value = "";
            var Access = '<%= Session["Access"] %>';
            $('#btnaddmobile').css('display', 'none');
            $('#btnaddemail').css('display', 'none');
            if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                $('#btnsubmit').attr('disabled', null);
            $('#btnview').attr('disabled', 'disabled');
            $('#ddlclass').attr('disabled','disabled');
            $('#txtnoofmonth')[0].value = "";
            $('#txtreceiptno')[0].value = '000';
            $('#txtbusfee')[0].value = '0.00';
            $('#txtdate')[0].value = fngetDate();
            if (ratio.value == "2") {
                $('#txtreceiptno').attr('readonly', null);
                $('#rbtexisting').prop('checked', 'checked');
                $('#rbtnew').prop('checked', null);
                $('#btnsubmit')[0].value = "Update";
                $('#txtreceiptno').focus();
                $('#btnDelete').attr('disabled', null);
            }
            else {
                $('#btnDelete').attr('disabled', 'disabled');
                $('#btnsubmit')[0].value = "Submit";
                $('#txtreceiptno').attr('readonly', 'readonly');
                $('#rbtnew').prop('checked', 'checked');
                $('#rbtexisting').prop('checked', null);
                $('#btnDelete').attr('disabled', 'disabled');
                $('#txtapplicant').focus();
               // $('#txtdiscount')[0].value = "0";
            }
            $('#Table1 input:checkbox').each(function () {
                $(this).attr('checked', null);
            });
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
        function fninsertFormadmission() {
            debugger;
            if ($('#txtapplicant')[0].value == "") {
                jAlert('Please enter student code', 'Information Message', function (r) {
                    $('#txtapplicant').focus();
                });
                return;
            }
//            if ($('#txtdiscount')[0].value != 0 || $('#txtdiscount')[0].value != "" || $('#txtdiscount')[0].value != null) {

//                $('#txtpaidfee').prop('disabled', null);
//            }
//            else {
//                if ($('#txtpaidfee')[0].value == "0" || $('#txtpaidfee')[0].value == "") {
//                    jAlert('Please enter full amount.', 'Information Message', function (r) {
//                        $('#txtpaidfee').focus();
//                    });
//                    return;
//                }
//            }
            if ($('#txtfeepaid')[0].value == "") {
                jAlert('Please enter full amount.', 'Information Message', function (r) {
                    $('#txtfeepaid').focus();
                });
                return;
            }
            $('#btnsubmit').attr('disabled', 'disabled');

            var ListDetails = [
		   $('#txtapplicant')[0].value,
		   $('#txtgrnumber')[0].value,
		   $('#txtbatchno')[0].value,
		   $('#txtrollnumber')[0].value, //3
		   $('#txtfeepaid')[0].value,
		   "",
		   11,
		   null, //$('#txtduedate')[0].value,//7
		   $('#txtchequedate')[0].value,
		   $('#txtchequeno')[0].value,
		   $('#txtbankname')[0].value,
		   $('#txtbranch')[0].value, //11
		   $('#txtreceiptno')[0].value,
		   $('input[name="Chknewupdate"]:checked').val(),
		   $('#txtbalance')[0].value, //14
		   $('#txtnoofmonth')[0].value,
		   $('#txtdivision')[0].value,
		   $('#ddlclass')[0].value, //17
		   0,
		   0,
		   $('#txtbusfee')[0].value,
		   $('#txtdate')[0].value, //21
		  // $('#txtsource')[0].value,
		   $('#txtdestination')[0].value, //22
		   $('#hiddenbalance')[0].value, //23
           $('#HiddenMobile')[0].value, //24 
          // $('#txtCurrency')[0].value,  //26
          // $('#txtdiscount')[0].value,//27
            //$('#txtdiscount')[0].val
           $("input[name='radiobutton1']:checked").val() //25
		   ];
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax({
                type: "POST",
                data: jsonText,
                url: "BusFee.aspx/InsertupdateAdmissionForm",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                switch ($('input[name=Chknewupdate]:checked').val()) {
                                    case "1":
                                        jAlert('Bus fee details inserted with:Receipt Number:' + msg.d, 'Information Message', function (r) {
                                            $('#txtreceiptno')[0].value = msg.d;
                                            $('#btnDelete').attr('disabled', null);
//                                            $('#btnaddmobile').css('display', 'inline');
//                                            $('#btnaddemail').css('display', 'inline');
                                            $('#btnview').attr('disabled', null);
                                            $('#btnview').focus();
                                        });
                                        break;
                                    case "2":
                                        jAlert('Bus fee details updated.', 'Information Message', function (r) {
                                            $('#btnview').attr('disabled', null);
                                            $('#btnDelete').attr('disabled', null);
//                                            $('#btnaddmobile').css('display', 'inline');
//                                            $('#btnaddemail').css('display', 'inline');
                                            $('#btnview').focus();
                                        });
                                        break;
                                    default:
                                        jAlert('BUS fee details not updated.', 'Information Message', function (r) {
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
                            jAlert('Error occured while inserting BUS fee  details', 'Error Message', function (r) {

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
//        function checkLength(el) {
//            debugger;
////            if (el[0].value.length != 6) {
//            if (el[0].value.length != 14) {
//                jAlert('Enter 14 digit number.', 'Error Message', function (r) {
//                    $('#txtchequeno').focus();
//                });
//                return;
//            }
        //        }

        function checkLength(el) {
            if (el[0].value.length != 6) {
                jAlert('Enter 6 digit number.', 'Error Message', function (r) {
                    $('#txtchequeno').focus();
                });
                return;
            }
        }
        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BusFee.aspx/ViewFile",
                data: "{ReceiptNo:'" + $('#txtreceiptno')[0].value + "',month:'" + hiddenDateMonth + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../Entry/ReceiptViewer.aspx?FileName=busfeereceipt.txt', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        var Month = 0, a1 = 0, b1 = 0;
        function onblurCalculation(fld) {
            debugger;
            fnGetMonth();
            if ($('#txtfeepaid')[0].value == "")
                $('#txtfeepaid')[0].value = "0.00";
            a1 = 12 - x;
            a1 = 12 - a1;
            if ($('input[name=Chknewupdate]:checked').val() == "1") {
                if (fld.value == "") {
                    if (fld.id == "txtnoofmonth") {
                        fld.value = "1";
                        fld.focus();
                    }
                    else
                        fld.value = "0.00";
                }
                else {
                    //                    fld.className = 'normalfld';
                    var totalamount;
                    if ($('#hiddenbalance')[0].value > 0) {
                        totalamount = parseFloat(parseFloat($('#txtbusfee')[0].value == "" ? "0" : $('#txtbusfee')[0].value) *
							 parseInt($('#txtnoofmonth')[0].value));
                    }
                    else
                        totalamount = parseFloat(parseFloat($('#txtbusfee')[0].value == "" ? "0" : $('#txtbusfee')[0].value) *
							 parseInt($('#txtnoofmonth')[0].value));
                  //  $('#txttotalfee')[0].innerHTML = totalamount;
                    $('#txtfeepaid')[0].value = totalamount;

//                    if ($('#txttotalfee')[0].innerHTML.indexOf('.') == -1) {
//                        $('#txttotalfee')[0].innerHTML = totalamount + ".00";
//                    }
                   // $('#txtnetpayable')[0].value = parseFloat($('#txttotalfee')[0].innerHTML) + parseFloat($('#hiddenbalance')[0].value);
                 //   $('#txtbalance')[0].value = parseFloat($('#txtnetpayable')[0].value) - parseFloat($('#txtfeepaid')[0].value);
                    $('#hiddeninsert')[0].value = parseInt($('#txtnoofmonth')[0].value) + parseInt($('#hiddenMonth')[0].value);

                    Month = $('#hiddenMonth')[0].value == "" ? parseInt($('#txtnoofmonth')[0].value) : parseInt($('#hiddenMonth')[0].value) + parseInt($('#txtnoofmonth')[0].value);

                    if (parseInt($('#hiddeninsert')[0].value) > (endmonth - registerdate + 1)) {

                        jAlert((endmonth - parseInt($('#hiddenMonth')[0].value) - parseInt(registerdate) + 1 ) + ' no of months only pending.', 'Information Message', function (r) {
                            $('#txtnoofmonth')[0].value = "";
                            fld.focus();
                        });
                        return;
                    }
                    if (fld.id == "txtnoofmonth") {
                        if (fld.value == "0") {
                            jAlert('Please enter no of month.', 'Information Message', function (r) {
                                fld.value = "1";
                            });
                            return;
                        }
                        else {
                            //						var Month = $('#hiddenMonth')[0].value==""?parseInt($('#txtnoofmonth')[0].value):parseInt($('#hiddenMonth')[0].value)+parseInt($('#txtnoofmonth')[0].value);
                            $('#Table1 input:checkbox').each(function () {
                                $(this).attr('checked', null);

                            });
                            for (var i = 0; i < Month; i++) {
                                debugger;
                                if (i <= 12 && (i + x) <= 12)
                                    $('#Checkbox' + (i + x)).attr('checked', 'checked');
                                else
                                    $('#Checkbox' + ((i) - 12)).attr('checked', 'checked');
                            }
                            $('#txtfeepaid').focus();
                        }
                    }
//                    if (($('#txtfeepaid')[0].value + ".00") != $('#txtnetpayable')[0].value) {
//                        if (($('#txtfeepaid')[0].value) != $('#txtnetpayable')[0].value) {
//                            jAlert('You need to enter full amount.', 'Information Message', function (r) {
//                                $('#txtfeepaid')[0].value = 0.00;
//                                $('#txtfeepaid').focus();
//                            });
//                            return;
//                        }
//                    }
                }
            }
            if ($('input[name=Chknewupdate]:checked').val() == "2") {
                if (fld.value == "") {
                    if (fld.id == "txtnoofmonth") {
                        fld.value = "1";
                        fld.focus();
                    }
                    else
                        fld.value = "0.00";
                }
                else {
                    //                    fld.className = 'normalfld';
                    var totalamount;
                    if ($('#hiddenNoOfMonth')[0].value != "") {
                        var CalMonth = parseFloat($('#hiddenNoOfMonth')[0].value) - parseFloat($('#txtnoofmonth')[0].value);
                    }
                    var totalmonths = parseInt($('#hiddenMonth')[0].value) - parseInt(CalMonth);
//                    totalamount = parseFloat(parseFloat($('#txtbusfee')[0].value == "" ? "0" : $('#txtbusfee')[0].value) *
//							 parseInt($('#txtnoofmonth')[0].value));
//                   
//                    $('#txtfeepaid')[0].value = totalamount;

                    $('#hiddenbusmonth')[0].value = parseInt(totalmonths);
                 //   $('#txtbalance')[0].value = parseFloat($('#txtnetpayable')[0].value) - parseFloat($('#txtfeepaid')[0].value);
                    if (parseInt(totalmonths) > (endmonth - registerdate + 1)) {
                        jAlert((parseInt($('#hiddenNoOfMonth')[0].value)) + ' no of months only pending.', 'Information Message', function (r) {
                            fld.focus();
                            $('#txtnoofmonth')[0].value = "";
                            var actualmonth = parseFloat($('#hiddenNoOfMonth')[0].value);
                            $('#txtnoofmonth')[0].value = actualmonth;
                        });
                        return;
                    }
                    $('#Table1 input:checkbox').each(function () {
                        $(this).attr('checked', null);

                    });

                    for (var i = 0; i < parseInt(totalmonths); i++) {
                        if (i <= 8 && (i + x) <= 12)
                            $('#Checkbox' + (i + x)).attr('checked', 'checked');
                        else
                            $('#Checkbox' + ((i + x) - 12)).attr('checked', 'checked');
                    }
                }
                if ($('#hiddenbusmonth')[0].value != "" && (parseInt($('#hiddenbusmonth')[0].value) <= x || parseInt($('#hiddenbusmonth')[0].value) < x)) {
//                    if (($('#txtfeepaid')[0].value + ".00") != $('#txtnetpayable')[0].value) {
//                        if (($('#txtfeepaid')[0].value) != $('#txtnetpayable')[0].value) {
//                            jAlert('You need to enter full amount.', 'Information Message', function (r) {
//                                $('#txtfeepaid')[0].value = 0.00;
//                                $('#txtfeepaid').focus();
//                            });
//                            return;
//                        }
//                    }
                }
//                $('#txttotalfee')[0].innerHTML = parseFloat($('#txtbusfee')[0].value) * parseFloat($('#txtnoofmonth')[0].value);
//                $('#txtnetpayable')[0].value = parseFloat($('#hiddenamount')[0].value) + parseFloat($('#txtbusfee')[0].value) * parseFloat($('#txtnoofmonth')[0].value);  -- old --
//                $('#txtfeepaid')[0].value = parseFloat($('#txtbusfee')[0].value) * parseFloat($('#txtnoofmonth')[0].value);
                //                $('#txtbalance')[0].value = parseFloat($('#txtnetpayable')[0].value) - parseFloat($('#txtfeepaid')[0].value);
                $('#txttotalfee')[0].value = parseFloat($('#txtbusfee')[0].value) * parseFloat($('#txtnoofmonth')[0].value);
                //$('#txtnetpayable')[0].value = parseFloat($('#hiddenamount')[0].value) + parseFloat($('#txtbusfee')[0].value) * parseFloat($('#txtnoofmonth')[0].value);
                $('#txtfeepaid')[0].value = parseFloat($('#txtbusfee')[0].value) * parseFloat($('#txtnoofmonth')[0].value);
               // $('#txtbalance')[0].value = parseFloat($('#txtnetpayable')[0].value) - parseFloat($('#txtfeepaid')[0].value);
             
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
                    $('#btnDelete').attr('disabled', 'disabled');
                });
            }
        }
        function PromptAlert() {
            jConfirm('&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Are u sure,\nYou wants to delete this receipt', 'Prompt for deletion', function (r) {
                if (r) {
                    DeleteMonthRecept();
                }
            });
        }
        function DeleteMonthRecept() {
            var ListDetails =
		[
		   $('#txtreceiptno')[0].value,
		   $('#txtapplicant')[0].value,
		   $('#txtgrnumber')[0].value,
		   $('#txtbatchno')[0].value,
		   $('#txtrollnumber')[0].value,
		   $('#txtnoofmonth')[0].value,
		];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax
		({
		    type: "POST",
		    url: "BusFee.aspx/DelMonthReceptCS",
		    data: jsonText,
		    contentType: "application/json;charset=utf-8",
		    dataType: "json",
		    success: function (msg) {
		        if (msg.d != "") {
		            if (msg.d != "null" && msg.d != null) {
		                switch (msg.d) {
		                    case "100":
		                        jAlert('Bus Fee receipt Deleted.', 'Information Message', function (r) {
		                            OnRadioClick($('#rbtnew')[0]);
		                        });
		                        break;
		                    case "150":
		                        jAlert('Bus Fee receipt Not Deleted.', 'Information Message', function (r) {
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
        function txtbusfee_onblur() {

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

        function fnradiopayment(ratio) {
            debugger;
            if (ratio.value == "1") {
                $('#cheque').hide();
                $('#tddd').hide();
                $('#cash').show();
                $('#Tr1').hide();
                $('#tdbranch').hide();
                $('#tdbranchtxt').hide();
                $('#tdbranch1').hide();
                $('#tdate').hide();
                $('#tdatetxt').hide();
                $('#tdate1').hide();
                $('#tdate2').hide();
                $('#txtbankname1').hide();
                $('#tdbank').hide();
                $('#tdbanktxt').hide();
                $('#tdbank1').hide();


                $('#txtnotecurrency').show();
            }
            else if (ratio.value == "2") {

                $('#cheque').show();
                $('#tddd').hide();
                $('#cash').hide();
                $('#Tr1').hide();
                $('#tdate').show();
                $('#tdatetxt').show();
                $('#tdate1').show();
                $('#tdate2').show();
                $('#tdbranch').show();
                $('#txtbankname1').show();
                $('#tdbank').show();
                $('#tdbanktxt').show();
                $('#tdbank1').show();
                $('#tdbranch').show();
                $('#tdbranchtxt').show();
                $('#tdbranch1').show();
                $('#tdbranch2').show();
                $('#ModeThrough').hide();
                $('#txtnotecurrency').hide();
            }
            else if (ratio.value == "3") {

                $('#tdbranch').hide();
                $('#tdate2').show();
                $('#tdatetxt').show();
                $('#tdate1').show();
                $('#tdate').show();
                $('#cheque').hide();
                $('#tddd').hide();
                $('#cash').show();
                $('#Tr1').show();
                $('#txtbankname1').show();
                $('#txtnotecurrency').hide();
                $('#tdbank').show();
                $('#tdbanktxt').show();
                $('#tdbank1').show();
                $('#tdbranch').hide();
                $('#tdbranchtxt').hide();
                $('#tdbranch1').hide();
            }
            else if (ratio.value == "4") {

                $('#cheque').hide();
                $('#tddd').show();
                $('#cash').hide();
                $('#Tr1').hide();
                $('#tdate').show();
                $('#tdatetxt').show();
                $('#tdate1').show();
                $('#tdate2').show();
                $('#tdbranch').show();
                $('#txtbankname1').show();
                $('#tdbank').show();
                $('#tdbanktxt').show();
                $('#tdbank1').show();
                $('#tdbranch').show();
                $('#tdbranchtxt').show();
                $('#tdbranch1').show();
                $('#txtnotecurrency').hide();
            }
            else if (ratio.value == "5") {

                $('#tdbranch').hide();
                $('#tdate2').show();
                $('#tdatetxt').show();
                $('#tdate1').show();
                $('#tdate').show();
                $('#cheque').hide();
                $('#tddd').hide();
                $('#cash').show();
                $('#Tr1').show();
                $('#txtbankname1').show();
                $('#txtnotecurrency').hide();
                $('#tdbank').show();
                $('#tdbanktxt').show();
                $('#tdbank1').show();
                $('#tdbranch').hide();
                $('#tdbranchtxt').show();
                $('#tdbranch1').show();
                $('#tdbranch2').hide();
                $('#ModeThrough').show();
            }
        }


        function fngetbankname(ratio) {
            debugger;
            $.ajax({
                type: "POST",
                url: "BusFee.aspx/getbankname",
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
    </script>
    <input type="hidden" id="HiddenMobile" enableviewstate="true" />
    <input type="hidden" id="hiddenbalance" enableviewstate="true" />
    <input type="hidden" id="hiddenMonth" enableviewstate="true" />
    <input type="hidden" id="hiddenbusmonth" enableviewstate="true" />
    <input type="hidden" id="hiddeninsert" enableviewstate="true" />
    <input type="hidden" id="hiddenNoOfMonth" enableviewstate="true" />
    <input type="hidden" id="hiddenamount" enableviewstate="true" />
     <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a>
        <a  id="myfancymail"
            style="display: none;" href="../Email/Single_MAIL.aspx">
        </a>
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Fee Collection >> <b>Bus Fee </b></span>--%>
    <div class="header" style="padding-left: 5%; height: 30px;display: none;">
        <table style="width: 80%; font-size: 16px;" align="center">
            <tr>
              <%--  <td id="g6" >--%><%--style="display: none;"--%>
                 <%--   <a href="AllFeeEntry.aspx">
                        <input type="radio" value="9" id="rbtmonth"  class="inputRadio"
                            name="menu" onclick="window.open('AllFeeEntry.aspx','_self');" />&nbsp;&nbsp;FEE</a>&nbsp;&nbsp;
                </td>--%>
                <%-- <td id="g7"  style="display: none;">--%><%--style="display: none;"--%>
                  <%--  <a href="computerfeeentry.aspx">
                        <input type="radio" value="3" id="rbtcomputer"  class="inputRadio"
                            name="menu" onclick="window.open('computerfeeentry.aspx','_self');" />&nbsp;&nbsp;COMPUTER</a>&nbsp;&nbsp;
                </td>
                <td id="g9" >--%><%--style="display: none;"--%>
                   <%-- <a href="AdditionalFee.aspx">
                        <input type="radio" value="7" id="rbtadditional" class="inputRadio" name="menu" onclick="window.open('AdditionalFee.aspx','_self');" />&nbsp;&nbsp;MISCELLANEOUS</a>&nbsp;&nbsp;
                </td>
                <td id="g10" >
                    <a href="OtherFee.aspx">
                        <input type="radio" value="14" id="rbtother" class="inputRadio" name="menu" onclick="window.open('OtherFee.aspx','_self');" />&nbsp;&nbsp;OTHER</a>&nbsp;&nbsp;
                </td>
                <td id="g12" >--%><%--style="display: none;"--%>
                   <%-- <a href="BookFee.aspx">
                        <input type="radio" value="6" id="rbtbook" class="inputRadio" name="menu" onclick="window.open('BookFee.aspx','_self');" />&nbsp;&nbsp;BOOK</a>&nbsp;&nbsp;
                </td>
                <td id="g13" >
                    <a href="UniformFee.aspx">
                        <input type="radio" value="5" id="rbtuniform" class="inputRadio" name="menu" onclick="window.open('UniformFee.aspx','_self');" />&nbsp;&nbsp;UNIFORM</a>&nbsp;&nbsp;
                </td>--%>
                <td id="g15" ><%--style="display: none;"--%>
                    <a href="BusFee.aspx">
                        <input type="radio" value="11" id="rbtbus" checked="checked"  class="inputRadio" name="menu" onclick="window.open('BusFee.aspx','_self');" />&nbsp;&nbsp;BUS</a>&nbsp;&nbsp;
                </td>
                <%--<td id="g16" >--%><%--style="display: none;"--%>
                 <%--   <a href="DanceEntry.aspx">
                        <input type="radio" value="10" id="rbtdance" class="inputRadio" name="menu" onclick="window.open('DanceEntry.aspx','_self');" />&nbsp;&nbsp; DAY BOARDING</a>
                </td>--%>
            </tr>
        </table>
    </div>
    <%--<div class="header" style="background-color: #4286f4; color: white;">
        <table>
       <tr>
        <td>
        <a href="BusFee.aspx">
         <input type="radio" value="11" id="Radio1" checked="checked" class="inputRadio" name="submenu"
                            onclick="window.open('BusFee.aspx','_self');" />&nbsp;&nbsp;SCHOOL BUS</a>&nbsp;&nbsp;
        </td>
       <td>
        <a href="BusFeeClg.aspx">
         <input type="radio" value="11" id="Radio2" class="inputRadio" name="submenu"
                            onclick="window.open('BusFeeClg.aspx','_self');" />&nbsp;&nbsp;COLLEGE BUS</a>&nbsp;&nbsp;
        </td>
        </tr>
        </table>
    </div>--%>
    <div class="header" style="background-color: #LIGHTSEAGREEN;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;UPDATE
    </div>
    <div class="form">
        <table id="table2" style="width: 1175px" class="data-table">
            <tr>
                <td  align="right" style="width: 15%">
                    Date&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" style="width: 135px"
                        class="form-control input-sm" />
                </td> <td align="right" style="padding-left:40px;white-space:nowrap;" >
                    Receipt No&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtreceiptno" onfocus="DoFocus(this);" style="width: 135px" onblur="onBlurvalidation(this);"
                        class="form-control input-sm" readonly="readonly" value="000" />
                </td>
                <td align="left" colspan="4" rowspan="2">
                    <div class="summary-sky-color" style="font-weight:bold">
                       <%-- Enter student id for existing student details in applicant textbox.--%>
                       <%--<center>Enter <span style="color:Red; font-size:medium;">Student Code</span> for Student Details in <span style="color:Red; font-size:medium;">Applicant Textbox</span></center></div>--%>
                       <center>Enter <span style="color:Red; font-size:medium;">Student Code</span>  in <span style="color:Red; font-size:medium;">Applicant Textbox</span></center></div>
                </td>
            </tr>
            <tr>
               
            </tr>
            <tr>
                <td align="right" style="padding-left:90px;white-space:nowrap;">
                    Applicant&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" style="width: 135px"/>
                </td>
                
                 <td align="right" style="padding-left:68px;white-space:nowrap;" >
                    Student Name&nbsp;&nbsp;
                </td>
                <td style="width: 270px"  >
                    <input id="txtname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 135px;" disabled="disabled" />
                </td>
                 <td align="right" style="padding-left:90px;white-space:nowrap;">
                    SurName&nbsp;&nbsp;
                </td>
                <td style="width: 270px" >
                    <input id="txtsurname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 135px; " disabled="disabled" />
                </td>
                 <td align="center" style="padding-left:70px;white-space:nowrap;" >
                    Father Name&nbsp;&nbsp;
                </td>
                <td style="width: 270px" align="center">
                    <input id="txtfathername" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 135px; " disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td  align="right">
                    Section &nbsp;
                </td>
                <td class="style2">
                    <input id="txtbatchno" onfocus="DoFocus(this);" disabled="disabled" class="form-control input-sm" style="width: 135px" />
                </td>
               
               <td   align="right">
                    Standard&nbsp;
                </td>
                <td class="style6">
                   <span style="display: inline-block;">
                        <input id="ddlclass" onfocus="DoFocus(this);" style="width:135px" class="form-control input-sm"
                            maxlength="1" disabled="disabled" />
                    </span>
                </td> <td  align="right">
                 <span>Division&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtdivision" onfocus="DoFocus(this);" style="width: 40px" class="form-control input-sm"
                            maxlength="1" disabled="disabled" />
                    </span></span>
                </td>
                <td align="right">
                 <span>Roll No&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtrollnumber" onfocus="DoFocus(this);" style="width: 40px" onblur="DoBlur(this);"
                            class="form-control input-sm" disabled="disabled" />
                    </span></span>
                    </td>
                     <td  align="right">  <span>GR No&nbsp;<span style="display: inline-block;"></td>   <td  align="center"> 
                    <input id="txtgrnumber" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        disabled="disabled" style=" width: 135px" /></span></span>
                    </td>
            </tr>
            <tr>
                

               
                   
                   

               
                  <td   align="right">
                    Monthly Bus Fee&nbsp;<span style="display: inline-block;"></td>  <td class="col-sm-2" style="width: 19%">
                        <input id="txtbusfee" onfocus="DoFocus(this);" onblur="onblurCalculation(this);"
                            class="form-control input-sm" disabled="disabled" style="width: 135px" onkeydown="fnNumericvalidation(this);" />
                </td>
                <td   align="right"  ><span >
                 Total Months&nbsp;</td>
                 <td class="col-sm-2" align="left" style="width: 270px" colspan="3"><span style="display: -webkit-inline-box;">
                        <input id="txttlmnth" onfocus="DoFocus(this);" onblur="onblurCalculation(this);"
                            class="form-control input-sm" disabled="disabled" style="
                            width: 100px" onkeydown="fnNumericvalidation(this);" />
                            <label id="lblfrom" style="padding-left:58px;padding-top:6px;"></label>&nbsp;&nbsp;<label id="lblto"></label></span>
                  
                <%--</td>--%>
                </td>    <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Bus Stop Name&nbsp;</td><td class="col-sm-2" align="right" style="width: 270px"><span style="display: inline-block;">
                        <input id="txtdestination" onfocus="DoFocus(this);" style="width: 140px" onblur="DoBlur(this);"
                            class="form-control input-sm" disabled="disabled" /></span></span>
                </td>
              <%--  <td  colspan="2" align="right">--%>
                   <%-- <table id="Table1" align="center" style="background-color: #ffffe1;" border="1px solid">
                        <tr>
                            <td>
                                <input type="checkbox" id="Checkbox6" value="6" name="chkmonth" disabled="disabled" />Jun&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox7" value="7" name="chkmonth" disabled="disabled" />Jul&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                &nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox8" value="8" name="chkmonth" disabled="disabled" />Aug&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox9" value="9" name="chkmonth" disabled="disabled" />Sep&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="checkbox" id="Checkbox10" value="10" name="chkmonth" disabled="disabled" />Oct&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox11" value="11" name="chkmonth" disabled="disabled" />Nov&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox12" value="12" name="chkmonth" disabled="disabled" />Dec&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox1" value="1" name="chkmonth" disabled="disabled" />Jan&nbsp;&nbsp;&nbsp;&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <input type="checkbox" id="Checkbox2" value="2" name="chkmonth" disabled="disabled" />Feb&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox3" value="3" name="chkmonth" disabled="disabled" />Mar&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox4" value="4" name="chkmonth" disabled="disabled" />Apr&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox5" value="5" name="chkmonth" disabled="disabled" />May&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </td>
                        </tr>
                    </table>--%>
                   
                <%--</td>--%>
            </tr>
<%--            <tr>
            <td class="style4" align="right">
                    Month From&nbsp;
                </td>
                <td class="style6">
                    <select id="ddlMonth" style="width: 140px" class="form-control input-sm">
                        <option>Select</option>
                        <option>Select</option>
                        <option>Select</option>
<option>Select</option>
                        <option>Select</option>
                    </select>
                     </td>
                   <td class="style7" align="right">
                    <span>To&nbsp;&nbsp;<span style="display: inline-block;">
                    <select id="ddlMonth1" style="width: 140px" class="form-control input-sm">
                        <option>Select</option>
                    </select>
                    </span></span>
                </td>
                </tr>--%>
<%--            <tr>--%>
              
               
                
                 <%--<td style="text-align: center;" colspan="2">
                        <input type="radio" id="rdcash" value="1" name="radiobutton1" onclick="fnradiopayment(this)"
                            checked />CASH&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                          
                            <input type="radio" id="rdcheque"
                                value="2" name="radiobutton1" onclick="fnradiopayment(this)" />CHEQUE
             </td>--%>
         
          <%--  </tr>--%>
            <tr>
                <td  align="right"  >
                    Total Bus Fee&nbsp;
                </td>
                <td id="txttotalfee1" style="width: 145px">
                <span style="display: inline-block;">
                        <input type="text" id="txttotalfee" onfocus="dofocus(this);" class="form-control input-sm"
                            style="width: 135px" disabled="disabled" onblur="return txtbusfee_onblur()" /></span>
                </td>
                  <td  align="right" >
                    <span>Paid Bus Fee&nbsp;&nbsp;  </td>      <td class="col-sm-2"  style="width: 270px"><span style="display: inline-block;">
                        <input type="text" id="txtpaidfee" onfocus="dofocus(this);" class="form-control input-sm"
                            style="width: 135px" disabled="disabled" onblur="return txtbusfee_onblur()" /></span></span>
                </td>
                
                <td class="col-sm-2" align="right"> 
                    <span>Balance Bus Fee&nbsp;&nbsp;</td>                <td class="col-sm-2" align="right" style="width: 270px">  <span style="display: inline-block;">
                        <input id="txtbalance" onfocus="DoFocus(this);" onblur="onblurCalculation(this);"
                            style="width: 135px" class="form-control input-sm" onkeydown="fnNumericvalidation(this);"
                            disabled="disabled" /></span></span>
                </td>
           
                <%-- <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Consession&nbsp;<span style="display: inline-block;">
                        <input id="txtdiscount" value="0" onfocus="DoFocus(this);" style="width: 145px;" onblur="onblurCalculation(this);"
                            class="form-control input-sm" onkeydown="fnNumericvalidation(this);" />
                    </span></span>
                </td>--%>
            </tr>
            <tr>
               
               
              
            </tr>
           <%-- <tr id="cheque">
                <td class="col-sm-2" align="right" style="width: 15%">
                    Cheque / DD No&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtchequeno" onfocus="DoFocus(this);" style="width: 145px" onblur="DoBlur(this);"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" maxlength="6" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Cheque Date&nbsp;&nbsp;<span style="display: inline-block;">
                    <input id="txtchequedate" style="width: 145px" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Bank&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtbankname" onfocus="DoFocus(this);" style="width: 145px" onblur="DoBlur(this);"
                            class="form-control input-sm" /></span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Branch&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtbranch" onfocus="DoFocus(this);" style="width: 145px" onblur="DoBlur(this);"
                            class="form-control input-sm" /></span></span>
                </td>
            </tr>--%>
            <tr><td colspan="8" style="font-size:15px;text-align:center;"><b>Payment Details</b></td></tr>
             <tr  >      <td style="text-align: center;" colspan="8">
                        <input type="radio" id="rdcash" value="1" name="radiobutton1" onclick="fnradiopayment(this)" checked />CASH&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                          
                            <input type="radio" id="rdcheque"
                                value="2" name="radiobutton1" onclick="fnradiopayment(this)" />CHEQUE/DD&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <span style="display:none;">  <input type="radio" id="Radio1"
                                value="3" name="radiobutton1" onclick="fnradiopayment(this)" />ONLINE&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                <input type="radio" id="rddd" style="display:none;"
                                value="4" name="radiobutton1" onclick="fnradiopayment(this)" />
                                <span style="display:none;">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                 <input type="radio" id="rdcard"
                                value="5" name="radiobutton1" onclick="fnradiopayment(this)" /> UPI
             </td> </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%" id="cheque">
                    Cheque/DD No
                </td>
                <td class="col-sm-2" align="right" style="width: 15%" id="tddd">
                    DD No
                </td>
                 <td class="col-sm-2" align="right" style="width: 15%" id="Tr1">
                   Reference No.
                </td>
                <td style="width: 138px" id="tdate">
                    <input id="txtchequeno" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" maxlength="14" />
                </td>
                   <td class="col-sm-2" align="right" style="width: 15%" id="tdatetxt">
                   
                     <span>Date&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                
                </td>
                <td class="col-sm-2" align="right" style="width: 15%" id="tdate1">
                   
                    <span style="display: inline-block;">
                        <input id="txtchequedate" onfocus="DoFocus(this);" maxlength="10" style="width: 145px;" placeholder="dd/mm/yyyy"
                            onblur="DoBlur(this);" class="form-control input-sm" />
                            </span>
                
                </td>
                <td class="col-sm-2" align="right" style="width: 270px" id="tdbanktxt"> <span>Bank&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                  <td class="col-sm-2" align="right" style="width: 270px" id="tdbank1">
                   <span style="display: inline-block;">
                        <input id="txtbankname" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" />

                    </span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px" id="tdbranchtxt"> <span id="tdbranch2">Branch&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                    <span id="ModeThrough">Mode Through&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span></td>
                <td class="col-sm-2" align="right" style="width: 270px" id="tdbranch1">
                    
                    <span style="display: inline-block;">
                        <input id="txtbranch" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" /></span>
                </td>
         
            </tr>

      <%--      <tr>--%>
                <%--<td class="col-sm-2" align="right" style="width: 15%">
                    Source&nbsp;
                </td>
                <td style="width: 138px">
                    <input id="txtsource" onfocus="DoFocus(this);" style="width: 145px" onblur="DoBlur(this);"
                        class="form-control input-sm" disabled="disabled" />
                </td>--%>
              
            <%--</tr>--%>
           <%--  <tr id="txtnotecurrency">--%>
                   <%-- <td class="col-sm-2" align="right" style="width: 18%">
                       Currency
                    </td>
                    <td style="width: 275px;" align="left" colspan="2">
                        <textarea id="txtCurrency" style="width: 300" class="form-control input-sm"></textarea>
                    </td>--%>
                    <%--</tr>--%>
            <tr><td colspan="8" > <table id="Table1" align="center" style="background-color: #ffffe1;" border="1px solid">
                        <tr>
                            <td>
                               <%--<input type="checkbox" id="Checkbox1" value="1" name="chkmonth" disabled="disabled" />APRIL&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox2" value="2" name="chkmonth" disabled="disabled" />MAY&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;--%> <%-- -- G----%>
                             <%--   <input type="checkbox" id="Checkbox3" value="3" name="chkmonth" disabled="disabled" />JUNE&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox4" value="4" name="chkmonth" disabled="disabled" />JULY&nbsp;&nbsp;&nbsp;
                                &nbsp;&nbsp;&nbsp;--%>

                                  <input type="checkbox" id="Checkbox1" value="1" name="chkmonth" disabled="disabled" />JUNE&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox2" value="2" name="chkmonth" disabled="disabled" />JULY&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox3" value="3" name="chkmonth" disabled="disabled" />AUGUST&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox4" value="4" name="chkmonth" disabled="disabled" />SEPTEMBER&nbsp;&nbsp;&nbsp;
                                &nbsp;&nbsp;&nbsp;
                               
                            </td>
                       <%-- </tr>
                        <tr>--%>
                            <td>
                              <%--  <input type="checkbox" id="Checkbox5" value="5" name="chkmonth" disabled="disabled" />AUGUST&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox6" value="6" name="chkmonth" disabled="disabled" />SEPTEMBER&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; --%><%---- G----%>
              <%--                  <input type="checkbox" id="Checkbox7" value="7" name="chkmonth" disabled="disabled" />OCTOBER&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox8" value="8" name="chkmonth" disabled="disabled" />NOVEMBER&nbsp;&nbsp;&nbsp;--%>

                                 <input type="checkbox" id="Checkbox5" value="5" name="chkmonth" disabled="disabled" />OCTOBER&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox6" value="6" name="chkmonth" disabled="disabled" />NOVEMBER&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox7" value="7" name="chkmonth" disabled="disabled" />DECEMBER&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox8" value="8" name="chkmonth" disabled="disabled" />JANUARY&nbsp;&nbsp;&nbsp;
                               
                            </td>
                        <%--</tr>
                        <tr>--%>
                            <td>
                             <%--<input type="checkbox" id="Checkbox9" value="9" name="chkmonth" disabled="disabled" />DECEMBER&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox10" value="10" name="chkmonth" disabled="disabled" />JANUARY&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox11" value="11" name="chkmonth" disabled="disabled" />FEBRUARY&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;--%>  <%---- G ----%>
                                <%--<input type="checkbox" id="Checkbox12" value="12" name="chkmonth" disabled="disabled" />MARCH&nbsp;&nbsp;&nbsp;--%>

                                <input type="checkbox" id="Checkbox9" value="9" name="chkmonth" disabled="disabled" />FEBRUARY&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox10" value="10" name="chkmonth" disabled="disabled" />MARCH&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox11" value="11" name="chkmonth" disabled="disabled" />APRIL&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                <input type="checkbox" id="Checkbox12" value="12" name="chkmonth" disabled="disabled" />MAY&nbsp;&nbsp;&nbsp;
                               
                            </td>
                        </tr>
                    </table></td></tr>  <tr> <td  align="right" >
                    No of Month&nbsp;
                </td>
                <td>
                    <span>
                        <input id="txtnoofmonth" onfocus="DoFocus(this);" onblur="onblurCalculation(this);"
                            style="width: 145px" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" /></span></span>
                </td>   <td align="right">         <span>Fee Paid&nbsp;&nbsp;</td><td><span style="display: inline-block;">
                        <input id="txtfeepaid" onfocus="DoFocus(this);" value="0.00" style="width: 145px"
                            onblur="onblurCalculation(this);" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" /></span></span></td></tr> 
            <tr>
                <td colspan="8" style="height: 5px; background-color: Silver; color: Red; font-weight: bold;
                    font-size: large;" align="center" id="tdremarks">
                </td>
            </tr>
            <tr>
                <td colspan="8" align="center" style="border:none;">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsertFormadmission();" />
                    <input class="button" id="btnview" value="Print Receipt" type="button" onclick="ShowmodaldialogueBox();"
                        disabled="disabled" style="width: 130px;" />
                    <%--<input class="button" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />   GG--%>
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <%--<input class="button" id="btnDelete" value="Delete" type="button" onclick="DeleteReceipt();"
                        disabled="disabled" />--%>
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
               <%-- </td>--%>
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
