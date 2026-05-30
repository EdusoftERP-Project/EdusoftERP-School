<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="Feeentryforstudent.aspx.cs" 
Inherits="ParentsLogin_Feeentryforstudent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
     <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
    <link rel="stylesheet" type="text/css" href="../css/jquery.alerts.css" />
    <style>
        a
        {
            color: #E8FAFA;
        }
        .context-menu {cursor: context-menu;}
        .not-allowed {cursor: not-allowed;}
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
<link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
     <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
    <link rel="stylesheet" type="text/css" href="../css/jquery.alerts.css" />
    
        <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
      <link rel="stylesheet" type="text/css" href="../css/jquery.alerts.css" />

    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
            $("#txtchequeno").attr("disabled", "disabled");

            $("#txtchequedate").attr("disabled", "disabled");
            $("#txtbankname").attr("disabled", "disabled");


            window.onload = function () {
                debugger;
                document.getElementById("btnview").disabled = true;
                //  document.getElementById("btnview").disabled = true;
                $("#change1").hide();
                $('#Textarea1').hide();
                $('#cheque').hide();
                $('#cash').hide();
                $('#tdbranch').hide();
                var countt = '<%= Session["myValue"]%>';

                $('#txtnotecurrency').hide();
              //  $('#CardDetails').show();
                var studcode = '<%= Session["StudentCode"]%>';

                var AcadmicCode = '<%= Session["Year"]%>';
                var ReceiptNo = '<%= Session["Receipt_No"]%>';
                $("#txtapplicant").attr("disabled", "disabled");
                $("#rdcheque").attr("disabled", "disabled");
                $("#rdcash").attr("disabled", "disabled");
                $('#rdcard').attr('checked', 'checked');
                $("#chkdiscount").attr("disabled", "disabled");
                $("#txtlatefee").attr("disabled", "disabled");
                $("#txtdate").attr("disabled", "disabled");
                $("#txtreceiptno").attr("disabled", "disabled");
                $("#txtpaidfee").attr("disabled", "disabled");
                var idddd = '<%= Session["idddd"]%>';
                if (idddd == '0') {
                    document.getElementById("table2").readOnly = true;
                    var Transationid = '<%= Session["Transationid"]%>';
                    var date = '<%= Session["date"]%>';
                    var sucessss = '<%= Session["sucessss"]%>';
                    $('#btnNext').attr('disabled', 'disabled');

                    $('#txtchequeno')[0].value = Transationid;
                    $('#txtchequeno')[0].value = '<%= Session["Transationid"]%>';

                    $('#txtchequedate')[0].value = date;
                    $('#txtchequedate')[0].value = '<%= Session["date"]%>';

                    $('#txtbankname')[0].value = sucessss;
                    $('#txtbankname')[0].value = '<%= Session["sucessss"]%>';

                    $("#txtchequeno").attr("disabled", "disabled");

                    $("#txtchequedate").attr("disabled", "disabled");
                    $("#txtbankname").attr("disabled", "disabled");
                    var session_value1 = '<%=Session["Checkbox18"]%>';
                    var txtmonthfee1 = '<%=Session["txtmonthfee"]%>';
                    var txttermfee1 = '<%=Session["txttermfee"]%>';
                    var txtexamfee1 = '<%=Session["txtexamfee"]%>';
                    var txtinstallment1 = '<%=Session["txtinstallment"]%>';

                    var Exam = '<%=Session["Exam"]%>';
                    var termf1 = '<%=Session["termf1"]%>';
                    var termf2 = '<%=Session["termf2"]%>';



                    //    $('#Checkbox17').prop('disabled', true); $('#txtpreviousPaidIns')[0].value = "0";


                    if (Exam == "2" || Exam != "0" && Exam != "") {
                        $('#Checkbox15').prop('checked', true); $('#Checkbox15').prop('disabled', true); $('#HiddenExam1')[0].value = "0.00";
                        $('#Checkbox16').prop('checked', true); $('#Checkbox16').prop('disabled', true); $('#HiddenExam2')[0].value = "0.00"; EX1 = 2;
                    }
                    else if (Exam == "1" || Exam != "0" && Exam != "") {
                        $('#Checkbox15').prop('checked', true); $('#Checkbox15').prop('disabled', true); $('#HiddenExam1')[0].value = "0.00"; EX1 = 1;
                    } else if (Exam == "2" || Exam != "0" && Exam != "") {
                        $('#Checkbox15').prop('checked', true); $('#Checkbox15').prop('disabled', true); $('#HiddenExam1')[0].value = "0.00";
                        $('#Checkbox16').prop('checked', true); $('#Checkbox16').prop('disabled', true); $('#HiddenExam2')[0].value = "0.00"; EX1 = 2;
                    }

                    if (termf1 == "" || termf1 == "0") {

                        $('#Checkbox19').prop('checked', false); $('#Checkbox19').prop('disabled', false); $('#HiddenTermFeeI')[0].value = "0.00";
                    } else {
                        $('#Checkbox19').prop('checked', true); $('#Checkbox19').prop('disabled', true); $('#HiddenTermFeeI')[0].value = "0.00";
                    }
                    if (termf2 == "" || termf2 == "0") {
                        $('#Checkbox14').prop('checked', false); $('#Checkbox14').prop('disabled', false); $('#HiddenTermFee')[0].value = "0.00";
                    } else {
                        $('#Checkbox14').prop('checked', true); $('#Checkbox14').prop('disabled', true); $('#HiddenTermFee')[0].value = "0.00";
                    }

                    var txtmonthfees = '<%= Session["txtmonthfee"]%>';
                    var noofmonth = '<%= Session["tuimonth"]%>';
                    if (noofmonth != "" || noofmonth != "0" && parseFloat($('#txtmonthfee')[0].value) != 0 || parseFloat($('#txtmonthfee')[0].value) != "") {
                        debugger;
                        $('#Checkbox18').prop('checked', 'checked');
                        $('#txtnoofmonth').prop('disabled', 'disabled');
                        $('#txtmonthfee')[0].value = parseFloat(txtmonthfees);
                        $('#Checkbox18').prop('disabled', 'disabled');
                        $('#Checkbox19').prop('disabled', 'disabled');
                        $('#Checkbox14').prop('disabled', 'disabled');
                        $('#Checkbox15').prop('disabled', 'disabled');
                        $('#Checkbox16').prop('disabled', 'disabled');
                        $('#Checkbox17').prop('disabled', 'disabled');
                        $('#txtnoofmonth')[0].value = parseFloat(noofmonth);
                    } else {
                        $('#txtmonthfee')[0].value = "0";
                        $('#txtnoofmonth').prop('disabled', 'disabled');
                        $('#Checkbox18').prop('checked', null);
                    }

                    if (txtinstallment1 != "" && txtinstallment1 != "0") {
                        debugger;
                        $('#Checkbox17').prop('checked', 'checked');
                        $('#txtnoofmonth').prop('disabled', 'disabled');
                        $('#txtinstallment')[0].value = parseFloat(txtinstallment1);
                        $('#txtinstallpaid')[0].value = parseFloat(txtinstallment1);

                        $('#Checkbox18').prop('disabled', 'disabled');
                        $('#Checkbox19').prop('disabled', 'disabled');
                        $('#Checkbox14').prop('disabled', 'disabled');
                        $('#Checkbox15').prop('disabled', 'disabled');
                        $('#Checkbox16').prop('disabled', 'disabled');
                        $('#Checkbox17').prop('disabled', 'disabled');

                    } else {
                        $('#txtinstallpaid')[0].value = "0";
                        $('#txtinstallment')[0].value = "0";
                        $('#txtinstallpaid').prop('disabled', 'disabled');
                        $('#txtinstallment').prop('disabled', 'disabled');
                        $('#Checkbox17').prop('checked', null);
                    }


                    OnclickCheckbox(0);
                    $("#txtnoofmonth").attr("disabled", "disabled");
                    $('#txttotalfee')[0].value = '<%= Session["Amount"]%>';
                    $('#txtnetfee')[0].value = '<%= Session["Amount"]%>';
                    $('#txtpaidfee')[0].value = '<%= Session["Amount"]%>';

                    $('#txtmonthfee')[0].value = '<%= Session["txtmonthfee"]%>';
                    $('#txttermfee')[0].value = '<%= Session["txttermfee"]%>';
                    $('#txtexamfee')[0].value = '<%= Session["txtexamfee"]%>';
                    $('#txtinstallment')[0].value = '<%= Session["txtinstallment"]%>';
                    $("#btnsubmit").attr("disabled", null);


                } else {
                    $('#txtchequeno')[0].value = '';
                    $('#txtnoofmonth').prop('disabled', 'disabled');

                    $('#txtchequedate')[0].value = '';

                    $('#txtnoofmonth')[0].value = '0';
                    $('#txtbankname')[0].value = '';

                 //   $("#btnsubmit").attr("disabled", "disabled");


                }

                countt + 1;
                if (studcode != "") {
                    debugger;
                    fngetStudentCode(studcode);
                    fngetdataOnStudentCodeEnter();




                }
                //document.getElementById("txtdiscount").disabled = true;

            }

            //            GetMenusDetails();
            //  fngetbankname();

            $("#rbtexisting").attr("disabled", "disabled");
            $("#rbtnew").attr("disabled", "disabled");


            $(function () {
                $("#chkdiscount").click(function () {
                    if ($(this).is(":checked")) {
                        $("#txtdiscount").removeAttr("disabled");
                        $("#Textarea1").removeAttr("disabled");
                        $('#Textarea1').show();
                        $("#txtdiscount").focus();
                        $("#Textarea1").focus();

                    } else {
                        $("#txtdiscount").attr("disabled", "disabled");
                        $("#Textarea1").hide();
                    }
                });
            });
            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "", "#btnview", "");
            //fnAccessApply(Controlarr);
            $('#txtapplicant').focus();
            $('#txtapplicant')[0].value = '<%= Session["StudentCode"]%>';
            $('#txtdate')[0].value = fngetDate();
            $("#txtdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtchequedate')[0].value = fngetDate();
            $("#txtchequedate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            var Access = '<%= Session["Access"] %>';
            $('#txtapplicant').bind('keyup', function (e) {
                if ($('#txtapplicant')[0].value != "") {
                    if ($('#txtapplicant')[0].value.length >= 1) {
                        fngetStudentCode(studcode);
                    }
                }

            });

            $("#txtnoofmonth").on('change', function () {
                debugger;
                if ($('#HiddenTotalmonth')[0].value == '0' || $('#HiddenTotalmonth')[0].value == '') {
                    $('#HiddenTotalmonth')[0].value = '0';
                }
                var monjths = parseInt($('#HiddenTotalmonth')[0].value);
                var monjths1 = parseInt($('#txtnoofmonth')[0].value);

                if (parseInt(parseInt(monjths) + parseInt(monjths1)) < 6) {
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

        });
        var ExamAdm = 0, ExamFee = 0, EX1 = 0, EX2 = 0, hiddenDateMonthTui = "", hiddenDateMonthCom = "", paid = 0, onclikTui = 0, onclikCom = 0, TotalFee = 0,
        Installpaid = 0, PreviousInspaid = 0, Tuimon = 0;
        function fnenternewkeyword() {
            if ($('#txtapplicant')[0].value.length < 5) {
                if ($('input[name="Chknewupdate"]:checked').val() == "1")
                    fngetdataOnStudentCodeEnter();
            }
        }
        function fngetdataOn() {
            debugger;
            var Transationid = '<%= Session["Transationid"]%>';
            var idddd = '<%= Session["idddd"]%>';
            var countt = '<%= Session["myValue"]%>';

            if (Transationid == Transationid && idddd == '0' && countt == '1') {
               fninsertFeesDetails();
               ShowmodaldialogueBox();
              
                countt += 1;
            }
            else {
                countt += 1;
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


        function fngetTodaysDate() {
            var m_names = new Array("January", "February", "March",
                        "April", "May", "June", "July", "August", "September",
                        "October", "November", "December");
            var d = new Date();
            var curr_date = d.getDate();
            var curr_month = d.getMonth();
            var curr_year = d.getFullYear();
            return curr_date + "-" + m_names[curr_month] + "-" + curr_year;
        }
        function fngetDate() {
            var d = new Date();
            var currentDate = d.getDate();
            var currentMonth = d.getMonth() + 1;
            var currentYear = d.getFullYear();
            if (currentDate <= 9)
                currentDate = '0' + currentDate;
            if (currentMonth <= 9)
                currentMonth = '0' + currentMonth;
            return currentDate + "/" + currentMonth + "/" + currentYear;
        }

        function fngetDateMMDDYYYY() {
            var d = new Date();
            var currentDate = d.getDate();
            var currentMonth = d.getMonth() + 1;
            var currentYear = d.getFullYear();
            if (currentDate <= 9)
                currentDate = '0' + currentDate;
            if (currentMonth <= 9)
                currentMonth = '0' + currentMonth;
            return currentMonth + "/" + currentDate + "/" + currentYear;
        }
        function fnGetWeekDay(date) {
            var d = new Date(date);
            var weekday = new Array(7);
            weekday[0] = "Sunday";
            weekday[1] = "Monday";
            weekday[2] = "Tuesday";
            weekday[3] = "Wednesday";
            weekday[4] = "Thursday";
            weekday[5] = "Friday";
            weekday[6] = "Saturday";
            return weekday[d.getDay()];
        }

        function fnNumericvalidation(cntri) {
        }
        function DoFocus() {
        }
        function DoBlur() {
        }
        function fngetbankname(ratio) {
            debugger;
            $.ajax({
                type: "POST",
                url: "AdmissionEntry.aspx/getbankname",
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
            debugger;
            var nameee = '<%= Session["StudentCode"]%>';
            $.ajax({
                type: "POST",
                url: "Feeentryforstudent.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:24,surname:'" + nameee + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
			({
			    source: msg.d,
			    select: function (event, ui) {
			        var loc_array = ui.item.value.split('|');
			       // $(control)[0].value = LTrim(RTrim(loc_array[5]));
			        $('#txtapplicant').prop('disabled', 'disabled');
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
                if (parseInt($('#HiddenCompduration')[0].value) == "12")
                    currentCom = parseInt($('#txtcompmonth')[0].value) * 1;
                else if (parseInt($('#HiddenCompduration')[0].value) == "4")
                    currentCom = parseInt($('#txtcompmonth')[0].value) * 3;
                else if (parseInt($('#HiddenCompduration')[0].value) == "2")
                    currentCom = parseInt($('#txtcompmonth')[0].value) * 6;
                else if (parseInt($('#HiddenCompduration')[0].value) == "1")
                    currentCom = parseInt($('#txtcompmonth')[0].value) * 12;
                if ($('input[name=Chknewupdate]:checked').val() == "1")
                    totalCom = previousCom + currentCom;

                if ($('input[name=Chknewupdate]:checked').val() == "2") {
                    if (parseInt($('#HiddenCompduration')[0].value) == "12")
                        previousCom = parseInt($('#HiddenComMonth')[0].value) - paid + 6;
                    else if (parseInt($('#HiddenCompduration')[0].value) == "4")
                        previousCom = parseInt($('#HiddenComMonth')[0].value) - (paid * 3) + 6;
                    else if (parseInt($('#HiddenCompduration')[0].value) == "2")
                        previousCom = parseInt($('#HiddenComMonth')[0].value) - (paid * 6) + 6;
                    else if (parseInt($('#HiddenCompduration')[0].value) == "1")
                        previousCom = parseInt($('#HiddenComMonth')[0].value) - (paid * 12) + 6;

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
                if (mm == nn)
                    hiddenDateMonthCom = nn;
                else
                    hiddenDateMonthCom = mm + "-" + nn;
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
            $('#td1').empty();
            $('#btnsubmit').attr('disabled', null);
            $('#btnview').attr('disabled', 'disabled');
            $('#txtdate')[0].value = fngetDate();
            $('#txtreceiptno')[0].value = '000'; $('#txtlatefee')[0].value = "0";
            $('#txtnoofmonth')[0].value = "0"; $('#txtpreviouscom')[0].value = "0";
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
            $('#txtpaidfee').attr('disabled', 'disabled');
            $('#ddlclass').get(0).options.length = 0
            $('#ddlclass').get(0).options[0] = new Option("Select", "0");
            $('#Checkbox13').prop('checked', null);
            $('#cheque').hide();
            $('#txtdiscount')[0].value = "0";
        }
        function fngetdataOnStudentCodeEnter() {
            debugger;
            var nameee11 = '<%= Session["StudentCode"]%>';
            $.ajax({
                type: "POST",
                data: "{student:'" + nameee11 + "'}",
                url: "Feeentryforstudent.aspx/GetdetailsOnStudentEnter111",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                debugger;
                                $('#txtapplicant').attr('disabled', 'disabled');
                                $('#txtpaidfee').attr('disabled', 'disabled');
                                $('#tdbalance')[0].innerHTML = "Your Fee Balance : " + msg.d[0].GrandDiscount + ".00";
                                $('#td1')[0].innerHTML = "" + msg.d[0].InstallmentFee + ".00";
                                //                                $('#td2')[0].innerHTML = "Ajeet" + msg.d[0].chkdiscount +"HII";
                                $('#txtsurname')[0].value = msg.d[0].SurName;
                                $('#txtname')[0].value = msg.d[0].Name;
                                $('#txtfathername')[0].value = msg.d[0].FatherName;
                                $('#txtgrnumber')[0].value = msg.d[0].GRNumber;
                                $('#txtbatchno')[0].value = msg.d[0].BatchCode;
                                $('#txtdivision')[0].value = msg.d[0].Division;

                                $('#txtrollnumber')[0].value = msg.d[0].RollNumber;
                                $('#ddlclass').children('option').remove();
                                $("#ddlclass").append("<option>" + (msg.d[0].strClass) + "</option>");
                                if (msg.d[0].num == 1) {
                                    jAlert("This student has discounted for:\t" + msg.d[0].DiscountMonth + " month.", "information message", function (r) {
                                        OnRadioClick($('#rbtnew')[0]);
                                    });
                                    return;
                                }

                                var idddddd = '<%= Session["idddd"]%>';
                                var countsssfd = '<%= Session["myValue"]%>';
                                var tuimonth = '<%= Session["tuimonth"]%>';
                                var hiddenmonth = '<%= Session["hiddenmonth"]%>';

                                var monthafterpay = parseInt(hiddenmonth) + parseInt(tuimonth);
                                if (idddddd == '0' && countsssfd == "1") {
                                    $('#txtnoofmonth').prop('disabled', 'disabled');
                                    for (var i = 0; i < parseInt(monthafterpay); i++) {
                                        if (i <= 6)
                                            $('#Checkbox' + (i + 6)).attr('checked', 'checked');
                                        else
                                            $('#Checkbox' + (i - 6)).attr('checked', 'checked');
                                    }

                                   fngetdataOn();

                                } else {

                                    $('#txtnoofmonth').prop('disabled', null);

                                    $('#txtmonthfee')[0].value = msg.d[0].monthfee;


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
                                    $('#HiddenInstallment')[0].value = msg.d[0].InstallmentFee;
                                    for (var i = 0; i < parseInt($('#HiddenTuiMonth')[0].value); i++) {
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
                                    if (parseFloat(msg.d[0].InstallmentFee) == "0") {
                                        $('#Checkbox17').prop('disabled', true); $('#txtpreviousPaidIns')[0].value = "0";

                                    }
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
                                        $('#txttotalfee')[0].value = msg.d[0].BalanceFee;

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

                            }
                        }
                    }
                },
                error: function (msg) {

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
        function fnGetExistingReceiptDetails() {
            $.ajax
		({
		    type: "POST",
		    url: "Feeentryforstudent.aspx/GetExistingFeeEntryDetails",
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
            $('#txtinstallment')[0].value = parseFloat($('#txtbalance')[0].value);
            $('#txtdate')[0].value = msg.d[0].Date;
            $('#txtCurrency')[0].value = msg.d[0]._EnyStuName;
            $('#txtapplicant')[0].value = msg.d[0].StudentCode;
            $('#txtsurname')[0].value = msg.d[0].SurName;
            $('#txtname')[0].value = msg.d[0].Name;
            $('#txtrollnumber')[0].value = msg.d[0].LocalAddress;

            $('#txttermfee')[0].value = msg.d[0].TermFee;
            $('#txtfathername')[0].value = msg.d[0].FatherName;
            $('#txtgrnumber')[0].value = msg.d[0].GRNumber;
            $('#txtbatchno')[0].value = msg.d[0].BatchCode;
            $('#txtdivision')[0].value = msg.d[0].Division;

            $('#txtchequeno')[0].value = msg.d[0].vendor;
            $('#txtchequedate')[0].value = msg.d[0].PRA;
            $('#txtbankname')[0].value = msg.d[0].PRA1;


            if (msg.d[0].DanceCode == 1) {
                $('#cheque').hide();
                $('#cash').show();
                $('#txtnotecurrency').show();
                $('#CardDetails').hide();
                $('#rdcash').prop('disabled', 'disabled');
               // $('#rdcash').attr('checked', 'checked');

            }
            if (msg.d[0].DanceCode == 3) {
                $('#cheque').hide();
                $('#cash').hide();
                $('#tdbranch').hide();
                $('#rdcard').attr('checked', 'checked');

                $('#txtnotecurrency').hide();
                $('#CardDetails').show();
            }
            if (msg.d[0].DanceCode == 2) {
                $('#CardDetails').hide();
                $('#cheque').show();
                $('#cash').hide();
                $('#txtnotecurrency').show();
                $('#rdcheque').prop('disabled', 'disabled');
                //$('#rdcheque').attr('checked', 'checked');

            }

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
            $('#txtlatefee')[0].value = msg.d[0].LateFee;
            if (msg.d[0].Amount == "" || msg.d[0].Amount == null)
                $('#HiddenBounceAmt')[0].value = "0";
            $('#HiddenBounceAmt')[0].value = msg.d[0].Amount;
            $('#txtpaidfee')[0].value = msg.d[0].PaidFee;
            $('#txtnetfee')[0].value = msg.d[0].PaidFee;
            $('#txttotalfee')[0].value = msg.d[0].PaidFee;
            // $('#txtfive')[0].value = msg.d[0].Notebook_name;
            // $('#txtone')[0].value = msg.d[0].NoteBookName;
            // $('#txttwo')[0].value = msg.d[0].NoteBook_quantity;
            $('#txtCurrency')[0].value = msg.d[0].GRNumber1;
            $('#Textarea1')[0].value = msg.d[0].institute;
            if ($('#Textarea1')[0].value != "") {
                $('#Textarea1').show();
            }
            if ($("#chkdiscount")[0].value != "") {
                // $("#chkdiscount").prop('checked', true);

            }
            $('#txtreceiptno').attr('disabled', 'disabled');

            //Install
            $('#txtinstallpaid')[0].value = msg.d[0].InstallmentFee;


            $('#HiddenInstallment')[0].value = msg.d[0].GrandMaterialCharge;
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
                    debugger;
                    if (parseInt($('#HiddenTuiMonth')[0].value) != "12" || onclikTui == "1") {
                        $('#txtnoofmonth').prop('disabled', null);
                    } else {
                        $('#txtnoofmonth').prop('disabled', 'disabled');
                    }
                        $('#txtmonthfee')[0].value = parseFloat($('#HiddenMonthFee')[0].value);
                        onblurCalculation(0);
//                         <% var text1= "Checkbox18";%>
//                          <%Session["Checkbox18"] =text1;%>

                          
                         var Checkbox18 = "Checkbox18";
                        '<%Session["Checkbox18"] = "' + Checkbox18 + '"; %>';


                        var session_value='<%=Session["Checkbox18"]%>';  
                  
                     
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
                        var idddddd = '<%= Session["idddd"]%>';
                        if (idddddd == '0') {
                            $('#txtcomputerfee')[0].value = parseFloat($('#HiddenComputerFee')[0].value);
                        } else {

                            // $('#txtnoofmonth').prop('disabled', null);
                        }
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
                        var idddddd = '<%= Session["idddd"]%>';
                        if (idddddd == '0') {
                            $('#txttermfee')[0].value = parseFloat($('#HiddenTermFeeI')[0].value);
                        } else {

                            // $('#txtnoofmonth').prop('disabled', null);
                        }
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
                        $('#txtinstallment')[0].value = parseFloat($('#HiddenInstallment')[0].value);
                        $('#txtpreviousPaidIns')[0].value = parseFloat(PreviousInspaid);
                        $('#txtinstallpaid')[0].value = $('#txtinstallment')[0].value;
                        $('#txtinstallpaid').prop('disabled', 'disabled');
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
            var Access = '<%= Session["Access"] %>';
            if (Access.toLowerCase() != "f" && $('input[name="Chknewupdate"]:checked').val() == "2") {
                jAlert('You dont have rights to update.', 'Information Message', function (r) {
                    $('#btnsubmit').prop('disabled', 'disabled');
                });
                return;
            }
            if ($('#Checkbox13').prop('checked') == true || $('#Checkbox18').prop('checked') == true)
                fnGetMonth();
            var calculated = 0, computermonth = 0, Exam = 0, tuimonth = 0, termf1 = 0, termf2 = 0; ;
            //            if (parseFloat($('#txtfeepaid')[0].value) == parseFloat(countfee))
            //                calculated = 0;

            //            else if (parseFloat($('#txtfeepaid')[0].value) == parseFloat(countfee) + parseFloat($('#txttermfee')[0].value))
            //                calculated = parseFloat($('#txttermfee')[0].value);
            if ($('#txtapplicant')[0].value == "") {
                jAlert('Please enter student code', 'Information Message', function (r) {
                    $('#txtapplicant').focus();
                });
                return;
            }


            if (($('#txtpaidfee')[0].value != $('#txtnetfee')[0].value)) {
                if (($('#txtpaidfee')[0].value - $('#txtlatefee')[0].value != $('#txtnetfee')[0].value)) {
                    jAlert('Please enter full amount.', 'Information Message', function (r) {
                        $('#txtpaidfee').focus();
                    });
                    return;
                }
            }

      

            if ($('#Checkbox13').is(':checked'))
                computermonth = $('#txtcompmonth')[0].value;
            if ($('#Checkbox18').is(':checked'))
                tuimonth = $('#txtnoofmonth')[0].value;

            //            var check = $("input[name='feetype']:checked").val();
           
            if ($('#Checkbox15').prop('checked') == true && $('#Checkbox16').prop('checked') == true && EX1 == "0")
                Exam = '<%=Session["Exam"]%>';
            else if ($('#Checkbox15').is(':checked') && EX1 == "0")
                 Exam = '<%=Session["Exam"]%>';
            else if ($('#Checkbox16').is(':checked') && EX1 == "1")
                 Exam = '<%=Session["Exam"]%>';

            if ($('#Checkbox19').is(':checked')) {
                if ($('#HiddenTermFeeI')[0].value == "0.00" || $('#HiddenTermFeeI')[0].value == "") {
                    termf1 = '<%=Session["termf1"]%>';
                } else {
                    termf1 = parseFloat($('#HiddenTermFeeI')[0].value);
                }
            }
            if ($('#Checkbox14').is(':checked')) {
                if ($('#HiddenTermFee')[0].value == "0.00" || $('#HiddenTermFee')[0].value == "") {
                    termf2 = '<%=Session["termf2"]%>';
                } else {
                    termf2 = parseFloat($('#HiddenTermFee')[0].value);
                }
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
            $('#txtbankname')[0].value,
            //		$('#txtbankname option:selected').text(), //15
			"",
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
           termf2, //32
        $('#txtCurrency')[0].value, // 33
            //$('#HiddenInstallment')[0].value
        "0",
        $("input[name='radiobutton1']:checked").val()
	   ];
            var jsonText = JSON.stringify({ ilist: ListDetails });

            $.ajax({
                type: "POST",
                data: jsonText,
                url: "Feeentryforstudent.aspx/InsertupdateFee",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "" && msg.d != "null" && msg.d != null && msg.d != "Error") {
                        switch ($('input[name=Chknewupdate]:checked').val()) {
                            case "1":
                           //  $('#btnNext').attr('disabled', 'disabled');
                                $('#btnsubmit').prop('disabled', 'disabled');

                                break;
                            case "2":
                              $('#btnNext').attr('disabled', 'disabled');
                              $('#btnsubmit').prop('disabled', 'disabled');
                                break;
                            default:
                                jAlert('Tuition fee details not updated.', 'Information Message', function (r) {
                                    $('#btnNext').attr('disabled', 'disabled');
                                    $('#btnsubmit').prop('disabled', 'disabled');
                                });
                                break;
                        }
                    }
                    else {
                        jAlert('Error occured while inserting Tuition fee details..', 'Error Message', function (r) {
                            $('#btnNext').attr('disabled', 'disabled');
                            $('#btnsubmit').prop('disabled', 'disabled');
                        });
                        return;
                    }
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        $('#btnNext').attr('disabled', 'disabled');
                        $('#btnsubmit').prop('disabled', 'disabled');
                    });
                    return;
                }
            });
        }
        function ShowmodaldialogueBox() {
            debugger;
                var ReceiptNo = '<%= Session["strResult"] %>';

                $('#txtreceiptno')[0].value = ReceiptNo;
            
            $.ajax({
                type: "POST",
                url: "Feeentryforstudent.aspx/ViewFile",
                data: "{ReceiptNo:'" + $('#txtreceiptno')[0].value + "',Tmonth:'" + hiddenDateMonthTui + "',Cmonth:'" + hiddenDateMonthCom + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    //window.open('../ParentsLogin/Receipt.aspx?FileName=FeeReceiptonline.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                    getExcelFile(0);
                    window.parent.location = "../ParentsLogin/Pendingfeedetails.aspx";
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
            //           TotalFee = parseFloat($('#txttotalfee')[0].value) - parseFloat($('#txtinstallment')[0].value);
            //            $('#txtnetfee')[0].value = parseFloat($('#txttotalfee')[0].value);

            $('#txttotalfee')[0].value = parseFloat(parseInt($('#txtnoofmonth')[0].value) * parseFloat($('#txtmonthfee')[0].value) + parseFloat($('#HiddenBounceAmt')[0].value) +

                                	 (parseFloat($('#txtcompmonth')[0].value) * parseFloat($('#txtcomputerfee')[0].value)) + parseFloat($('#txttermfee')[0].value) + parseFloat($('#txtexamfee')[0].value) +
									 parseFloat($('#txtinstallpaid')[0].value) + parseFloat($('#txtlatefee')[0].value));
            TotalFee = parseFloat($('#txttotalfee')[0].value) - parseFloat($('#txtinstallment')[0].value);
            $('#txtnetfee')[0].value = parseFloat($('#txttotalfee')[0].value);
            //  $('#txtpaidfee')[0].value = parseFloat($('#txtnetfee')[0].value);
            $('#txtpaidfee')[0].value = parseFloat($('#txttotalfee')[0].value) + parseFloat($('#txtlatefee')[0].value) - parseFloat($('#txtdiscount')[0].value);
            // $('#txttotalfee')[0].value = parseFloat($('#txttotalfee')[0].value) - parseFloat($('#txtlatefee')[0].value);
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

                $('#HiddenTotalmonth')[0].value = parseInt(Month);

                for (var i = 0; i < parseInt(Month); i++) {
                    if (i <= 6) {
                        $('#Checkbox' + (i + 6)).attr('checked', 'checked');
                     

                    }

                    else {
                        $('#Checkbox' + (i - 6)).attr('checked', 'checked');
                    }

                }
            }
            $('#txtnetfee')[0].value = parseInt($('#txttotalfee')[0].value - $('#txtdiscount')[0].value);
            $('#txtbalance')[0].value = parseFloat($('#txtnetfee')[0].value) - parseFloat($('#txtpaidfee')[0].value - parseFloat($('#txtlatefee')[0].value));
            $('#txtpaidfee')[0].value = parseInt($('#txttotalfee')[0].value - $('#txtdiscount')[0].value);
            $('#txtbalance')[0].value = parseFloat($('#txtinstallment')[0].value) - parseFloat($('#txtinstallpaid')[0].value)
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
                            window.parent.location = "../Entry/Feeentryforstudent.aspx";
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
                    jAlert('PLEASE SELECT STUDENT', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    debugger;
                    $.ajax({
                        type: "POST",
                        url: "Feeentryforstudent.aspx/addTOSessionMobile",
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
                        url: "Feeentryforstudent.aspx/addTOSession",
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


                function fngetbankname() {
                    debugger;
                 
                  var txtinstallmentchedked= $('#HiddenInstallment')[0].value;
//                  $('#HiddenExam1')[0].value = msg.d[0].BExamFee;
//                  $('#HiddenExam2')[0].value = msg.d[0].BExamFee;
//                  $('#HiddenTermFeeI')[0].value = msg.d[0].TermFee1;
//                  $('#HiddenTermFee')[0].value = msg.d[0].BTermFee;
                     var pageno1 = $('#pageno')[0].value;
                    var txtmonthfee = $('#txtmonthfee')[0].value;
                    var txttermfee = $('#txttermfee')[0].value;
                    var txtexamfee = $('#txtexamfee')[0].value;
                   var hiddenmonth= $('#HiddenTuiMonth')[0].value;
                    var txtinstallment = $('#txtinstallment')[0].value;
                    var computermonth = "", tuimonth = "", termf1 = "", termf2 = "";
                    if ($('#Checkbox13').is(':checked'))
                    {  computermonth = $('#txtcompmonth')[0].value; }
                    if ($('#Checkbox18').is(':checked'))
                    {  tuimonth = $('#txtnoofmonth')[0].value; }

                    //            var check = $("input[name='feetype']:checked").val();
                    var Exam = "";
                    if ($('#Checkbox16').prop('checked') == true || $('#Checkbox16').is(':checked') && $('#Checkbox15').prop('checked') == true || $('#Checkbox15').is(':checked'))
                    { Exam = "1, 2"; }
                    else if ($('#Checkbox15').is(':checked') && $('#Checkbox15').prop('checked') == true)
                    { Exam = 1; }
                    else if ($('#Checkbox16').is(':checked') && $('#Checkbox16').prop('checked') == true)
                    { Exam = 2; }

                    if ($('#Checkbox19').is(':checked')) {
                         termf1 = parseFloat($('#HiddenTermFeeI')[0].value);
                    }
                    if ($('#Checkbox14').is(':checked')) {
                         termf2 = parseFloat($('#HiddenTermFee')[0].value);
                    }
                    $.ajax({
                        type: "post",
                        data: "{txtmonthfee:'" + txtmonthfee + "',txttermfee:'" + txttermfee + "',txtexamfee:'" + txtexamfee + "',txtinstallment:'" + txtinstallment + "',computermonth:'" + computermonth + "',tuimonth:'" + tuimonth + "',Exam:'" + Exam + "',termf1:'" + termf1 + "',termf2:'" + termf2 + "',hiddenmonth:'" + hiddenmonth + "',pageno1:'" + pageno1 + "'  }",
                        url: "Feeentryforstudent.aspx/session",
                        contentType: "application/json; charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                          


                        },
                        Error: function (msg) {
                        }

                    });
                }
        function payemnt() {
            debugger;
            $('#btnNext').attr('disabled', 'disabled');
         
            fngetbankname();
            var txtmonthfee = $('#txtmonthfee')[0].value;

             var strTest = txtmonthfee; 
             


         
//            window.parent.location = "../ParentsLogin/Payment.aspx";
//           
//           // var string_url = "https://biz.aggrepaypayments.com/archana?StudentCode=" + $('#txtapplicant')[0].value + "&FeePaid=" + $('#txtpaidfee')[0].value + "&Receipt_No=" + $('#Hiddenreceipt')[0].value;

            //           //   window.location = string_url;
           
           
             var amt = $("#txtpaidfee")[0].value;
             $('#btnNext').attr('disabled', 'disabled');
            window.location = 'PaymentConfirmation.aspx?Amount=' + amt + '';


        }

        function getExcelFile(FileId) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");

            fileName.value = 0; //encodeURI(FileId);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");
            debugger; fileName.value = encodeURI(FileId);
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
            var frameWindow = window.frames["fileFrame"];
            var content = "<form id='frmFile' method='post' enctype='application/data' action='Downloadforreceipt.ashx?FileName=FeeReceiptonline.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
        function fnradiopayment(ratio) {
            debugger;
            if (ratio.value == "1") {
                $('#cheque').hide();
                $('#cash').show();
                $('#txtnotecurrency').show();
                $('#CardDetails').hide();
            }
            if (ratio.value == "3") {
                $('#cheque').hide();
                $('#cash').hide();
                $('#tdbranch').hide();

                $('#txtnotecurrency').hide();
                $('#CardDetails').show();
            }
            if (ratio.value == "2") {
                $('#CardDetails').hide();
                $('#cheque').show();
                $('#txtnotecurrency').hide();
                $('#cash').hide();
                //  $('#txtnotecurrency').show();
            }
        }

    </script>
    <input type="hidden" id="HiddenMobile" enableviewstate="true" />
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
      <input type="hidden" id="HiddenTotalmonth" enableviewstate="true" />
     <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a>
        <a  id="myfancymail"
            style="display: none;" href="../Email/Single_MAIL.aspx">
        </a>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Fee Payment Entry >> <b><b><input type="hidden" value="9"  name="pageno1" id="pageno" enableviewstate="true" />Fee Entry</b></b> </span>
    <div class="header" style="background-color: #D6E5F5; color: #050D14;    display: none;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;UPDATION
    </div>
    <div class="form">
        <table id="table2" class="data-table">
            <tr  style="display:none;">
                <td class="col-sm-2" align="right" style="width: 15%">
                    Date
                </td>
                <td style="height: 5px; width: 138px;" colspan="2">
                    <input id="txtdate" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                <td align="center" rowspan="2" style="color:Red;font-weight:bold;" id="tdbalance"></td>
                   <td align="left" colspan="2" rowspan="2" id="change" style="    display: none;">
                    <div class="summary-sky-color" style="font-weight: bold; width:80%; font-size: 12px; text-align: center;">
                      <%--  Enter student id for existing student details in applicant textbox.</div>--%>
                     <span style="font-size:medium;"> Enter</span> <span style="color:Green; font-size:medium;"> Student Code </span>   <span style="font-size:medium;"> for </span><span style="color:blue; font-size:medium;"> Existing Student Details </span><span style="font-size:medium;"> in </span> <span style="color:Red; font-size:medium;"> Applicant Textbox </span></div>
              
                </td>
                 <td align="left" colspan="2" rowspan="2" id="change1">
                    <div class="summary-sky-color" style="font-weight: bold; width:80%; font-size: 12px; text-align: center;    display: none;">
                      <%--  Enter student id for existing student details in applicant textbox.</div>--%>
                     <span style="font-size:medium;"> Enter</span> <span style="color:Green; font-size:medium;"> Receipt No</span>   <span style="font-size:medium;"> for </span><span style="color:blue; font-size:medium;"> Receipt Information </span></div>
              
                </td>
            </tr>
            <tr  style="display:none;">
                <td class="col-sm-2" align="right" style="width: 15%">
                    Receipt No
                </td>
                <td style="height: 5px; width: 138px;" colspan="2">
                    <input id="txtreceiptno" onfocus="DoFocus(this);" style="width: 145px;" onblur="onBlurvalidation(this);"
                        class="form-control input-sm" readonly="readonly" value="000" />
                </td>
            </tr>
            <tr style="display:none;">
                <td class="col-sm-2" align="right" style="width: 15%">
                    Applicant
                </td>
                <td style="width: 138px" colspan="2">
                    <input id="txtapplicant" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" value="" />
                </td>
                <td style="width: 270px" align="center">
                    <input id="txtsurname" onfocus="DoFocus(this);" class="form-control input-sm" onblur="DoBlur(this);"
                        style="width: 200px; background-color: #FFFFCC;" disabled="disabled" />
                </td>
                <td style="width: 270px" align="center">
                    <input id="txtname" onfocus="DoFocus(this);" class="form-control input-sm" onblur="DoBlur(this);"
                        style="width: 200px; background-color: #FFFFCC;" disabled="disabled" />
                </td>
                <td align="center" style="width: 270px;">
                    <input id="txtfathername" onfocus="DoFocus(this);" class="form-control input-sm"
                        onblur="DoBlur(this);" style="width: 200px; background-color: #FFFFCC;" disabled="disabled" />
                </td>
            </tr>
            <tr  style="display:none;">
                <td class="col-sm-2" align="right" style="width: 15%">
                    Section
                </td>
                <td style="width: 138px" colspan="2">
                    <input id="txtbatchno" onfocus="DoFocus(this);" style="width: 145px;" disabled="disabled"
                        class="form-control input-sm" />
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
                            <td align="center" style="width: 770px">
                                <span>
                                      <span style="display: inline-block;">
                                    <input type="checkbox" id="Checkbox6" value="6" name="chkmonth" disabled="disabled" />Jun&emsp;
                                  
                                        <input type="checkbox" id="Checkbox7" value="7" name="chkmonth" disabled="disabled" />Jul&emsp;
                                       <%-- <span style="display: inline-block;">--%>
                                            <input type="checkbox" id="Checkbox8" value="8" name="chkmonth" disabled="disabled" />Aug&emsp;
                                         <%--   <span style="display: inline-block;">--%>
                                                <input type="checkbox" id="Checkbox9" value="9" name="chkmonth" disabled="disabled" />Sep &emsp;
                                                 <%--<span style="display: inline-block;">--%>
                                                  <input type="checkbox" id="Checkbox10" value="10" name="chkmonth" disabled="disabled" />Oct&emsp;
                                 <%--   <span style="display: inline-block;">--%>
                                        <input type="checkbox" id="Checkbox11" value="11" name="chkmonth" disabled="disabled" />Nov
                                           </span></span> <%-- </span></span></span></span>--%>
                            </td>
                        </tr>
                    
                        <tr>
                            <td align="center" style="width: 770px">
                                <span>
                                <span style="display: inline-block;">
                                            <input type="checkbox" id="Checkbox12" value="12" name="chkmonth" disabled="disabled" />Dec&emsp;
                                           <%-- <span style="display: inline-block;">--%>
                                                <input type="checkbox" id="Checkbox1" value="1" name="chkmonth" disabled="disabled" />Jan&emsp;

                                    <input type="checkbox" id="Checkbox2" value="2" name="chkmonth" disabled="disabled" />Feb&emsp;
                                   <%-- <span style="display: inline-block;">--%>
                                        <input type="checkbox" id="Checkbox3" value="3" name="chkmonth" disabled="disabled" />Mar&emsp;
                                        <%--<span style="display: inline-block;">--%>
                                            <input type="checkbox" id="Checkbox4" value="4" name="chkmonth" disabled="disabled" />Apr&emsp;
                                           <%-- <span style="display: inline-block;">--%>
                                                <input type="checkbox" id="Checkbox5" value="5" name="chkmonth" disabled="disabled" />MAy
                                          </span></span><%--  </span></span></span></span>--%>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="  width: 15%">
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
                    TUITION
                </td>
                <td style="width: 138px" align="left" colspan="2">
                    <input onclick="OnclickCheckbox(this);" name="feetype" type="checkbox" value="9"
                        id="Checkbox18">
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Tuition Fee&nbsp;<span style="display: inline-block;">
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
            <tr style="display:none;">
                <td class="col-sm-2" align="right" style="width: 15%">
                    COMPUTER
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
                        <input id="txtcompmonth" disabled="disabled" value="1" onfocus="DoFocus(this);" style="width: 145px;"
                            onblur="onblurCalculation(this);" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" />
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Previous Month&nbsp;<span style="display: inline-block;">
                        <input id="txtpreviouscom" disabled="disabled" onfocus="DoFocus(this);" style="width: 145px;"
                            onblur="onblurCalculation(this);" value="0" class="form-control input-sm" onkeydown="fnNumericvalidation(this);" />
                    </span></span>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    TERM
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
                <td class="col-sm-2" align="right" style="width: 270px; display: none;">
                    <span>Late Fee&nbsp;<span style="display: inline-block;">
                        <input id="txtlatefee" value="0" onfocus="DoFocus(this);" style="width: 145px;" onblur="onblurCalculation(this);"
                            class="form-control input-sm" onkeydown="fnNumericvalidation(this);" />
                    </span></span>
                </td>
               
                  <td class="col-sm-2" align="right" style="width: 270px;display: none;">
                   <input type="checkbox" id="chkdiscount" value="1" name="radiobutton1" onclick="EnableDisableTextBox(this)"/><span>Concession&nbsp;<span style="display: inline-block;">
                        <input id="txtdiscount" value="0" onfocus="DoFocus(this);" style="width: 145px;" onblur="onblurCalculation(this);"
                            class="form-control input-sm" onkeydown="fnNumericvalidation(this);" disabled="disabled" />
                    </span></span>
                </td>
                <%--<td class="col-sm-2" align="right" style="width: 270px">
                    <span>Roll No&nbsp;<span style="display: inline-block;"> </span></span>
                </td>--%>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    EXAM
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
               
             <td style="text-align: center;  display:none;" colspan="2">
                        <input type="radio" id="rdcash" value="1"   style="display: none;" disabled="disabled" name="radiobutton1" onclick="fnradiopayment(this)"
                             />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                          
                            <input type="radio" id="rdcheque"
                                value="2" name="radiobutton1" style="display: none;"  disabled="disabled" onclick="fnradiopayment(this)" />&nbsp;&nbsp;&nbsp;&nbsp;

                                <input type="radio" id="rdcard" checked="checked"
                                value="3" name="radiobutton1" onclick="fnradiopayment(this)" />Online
             </td>
             <td colspan="2"></td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 15%">
                    INSTALLMENT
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
                    <span>Installment Fee&nbsp;<span style="display: inline-block;">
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
                    Total Fee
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
                <td class="col-sm-2" align="right" style="width: 270px;    display: none;">
                    <span>Balance&nbsp;<span style="display: inline-block;">
                        <input id="txtbalance" onfocus="DoFocus(this);" disabled="disabled" style="width: 145px;"
                            onblur="DoBlur(this);" class="form-control input-sm" />
                    </span></span>
                </td>
            </tr>

              <tr id="CardDetails" style="display:none;">
                <td class="col-sm-2" align="right" style="width: 15%" >
                   Refrence No.
                </td>
                <td style="width: 138px" colspan="2">
                    <input id="txtchequeno" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" maxlength="16" />
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Date&nbsp;<span style="display: inline-block;">
                        <input id="txtchequedate" onfocus="DoFocus(this);" maxlength="10" style="width: 145px;" placeholder="dd/mm/yyyy"
                            onblur="DoBlur(this);" class="form-control input-sm" />
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Bank&nbsp;<span style="display: inline-block;">
                        <input id="txtbankname" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" />

                <%--             <select id="txtbankname"  style="width:150px;">
                        </select>--%>
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px" id="tdbranch">
                    <span>Branch&nbsp;<span style="display: inline-block;">
                        <input id="txtCbranch" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" />
                    </span></span>
                </td>
            </tr>



        
            <tr id="Tr1" style="display:none;">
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
                    <%--<input id="txtbankname" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" />--%>

                             <select id="Select1"  style="width:150px;">
                        </select>
                    </span></span>
                </td>
                <td class="col-sm-2" align="right" style="width: 270px">
                    <span>Branch&nbsp;<span style="display: inline-block;">
                        <input id="Text7" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" />
                    </span></span>
                </td>
               </tr>
               <tr id="txtnotecurrency"   style="display:none;">
                    <td class="col-sm-2" align="right" style="width: 18%">
                       Currency
                    </td>
                    <td style="width: 275px;" align="left" colspan="3">
                        <textarea id="txtCurrency" style="width: 300" class="form-control input-sm"></textarea>
                    </td>
                   
                     <td style="width: 250px;" align="left">
                        <textarea id="Textarea1" style="width: 250px;" class="form-control input-sm"></textarea>
                    </td>
                    </tr>
           
                        

            <tr>
                <td colspan="6" align="center" style="padding-left: 0%">
     <%--  <input class="not-allowed" id="btnsubmit"  value="Submit" type="button" onclick="fninsertFeesDetails();" style="  background-color : green;width: 82px;height: 35px;    color: white; font-size: 14px;">--%>
       <input class="context-menu" id="btnNext"   value="Next" type="button" onclick="payemnt();" style="background-color:  coral;width: 82px;height: 35px;  
             color: white;font-size: 14px;">

       <input class="not-allowed" id="btnview"  disabled="disabled" value="Receipt" type="button" onclick="ShowmodaldialogueBox();"  style="width: 130px;background-color: olivedrab;width: 82px;height: 35px;  font-size: 14px;  color: white;">
       <input class="context-menu" id="btnclear"  value="Back" type="button" onclick="window.location='../ParentsLogin/Pendingfeedetails.aspx'" style="background-color: darkorange;width: 82px;height: 35px;  font-size: 14px;  color: white;">
                     
               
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

