<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="Daybordingentry.aspx.cs" Inherits="ParentsLogin_Daybordingentry" %>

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
            debugger;
            $("#txtchequeno").attr("disabled", "disabled");

            $("#txtchequedate").attr("disabled", "disabled");
            $("#txtbankname").attr("disabled", "disabled");
            window.onload = function () {
                debugger;
                $("#change1").hide();
                document.getElementById("btnview").disabled = true;
                // $("#rdcash").checked(true);
                var studcode = '<%= Session["StudentCode"]%>';

                var AcadmicCode = '<%= Session["Year"]%>';
                var ReceiptNo = '<%= Session["Receipt_No"]%>';

                $('#rdcheque').prop('disabled', 'disabled');
                $('#rdcash').prop('disabled', 'disabled');
                $('#Radio1').prop('checked', 'checked');
                $("#txtdate").attr("disabled", "disabled");
                $("#txtreceiptno").attr("disabled", "disabled");
                $("#txtpaidfee").attr("disabled", "disabled");
                $("#txtapplicant").attr("disabled", "disabled");
                var countt = '<%= Session["myValue"]%>';

                var idddd = '<%= Session["idddd"]%>';
                if (idddd == '0') {
                    debugger;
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


                    var txtactualmonth = '<%=Session["txtactualmonth"]%>';


                    var txtdancefee = '<%=Session["txtdancefee"]%>';
                    var txtpreviouscom = '<%=Session["txtpreviouscom"]%>';
                    var txtnoofmonth = '<%=Session["txtnoofmonth"]%>';

                    var ddldancetype = '<%=Session["ddldancetype"]%>';

                    var termf2 = '<%=Session["txtnetfee"]%>';
                    var termf2 = '<%=Session["txtpaidfee"]%>';

                    if (txtdancefee == "" || txtnoofmonth == "0") {
                        $('#txtactualmonth').prop('disabled', 'disabled');
                        $('#txtactualmonth')[0].value = '0';
                        $('#txtprevious').prop('disabled', 'disabled');
                        $('#txtprevious')[0].value = '0';
                        $('#ddldancetype').prop('disabled', 'disabled');
                        $('#ddldancetype').children('option').remove();
                        $("#ddldancetype").append("<option>" + ('SELECT') + "</option>");
                        $('#txtdancefee').prop('disabled', 'disabled');
                        $('#txtdancefee')[0].value = '0';
                        $('#txtfeepaid').prop('disabled', 'disabled');
                        $('#txtfeepaid')[0].value = '0';
                        $('#txtnoofmonth').prop('disabled', 'disabled');
                        $('#txtnoofmonth')[0].value = '0';
                        $('#txtnetpayable').prop('disabled', 'disabled');
                        $('#txtnetpayable')[0].value = '0';

                    } else {
                        $('#txtactualmonth')[0].value = '<%= Session["txtactualmonth"]%>';
                        $('#txtprevious')[0].value = '<%= Session["txtpreviouscom"]%>';
                        $('#ddldancetype').children('option').remove();
                        $("#ddldancetype").append("<option>" + (ddldancetype) + "</option>");
                        $('#txtdancefee')[0].value = '<%= Session["txtdancefee"]%>';

                        $('#txtfeepaid')[0].value = '<%= Session["txtpaidfee"]%>';
                        $('#txtnoofmonth')[0].value = '<%= Session["txtnoofmonth"]%>';

                        $('#txtnetpayable')[0].value = '<%= Session["txtnetfee"]%>';
                    }

                } else {
                    $('#txtchequeno')[0].value = '';
                

                    $('#txtchequedate')[0].value = '';

                 
                    $('#txtbankname')[0].value = '';

                    $("#btnsubmit").attr("disabled", "disabled");



                }

                countt + 1;
                //                if ($('#txtapplicant')[0].value != "") {
                //                    fngetStudentCode($('#txtapplicant'));
                //                    fngetdataOnStudentCodeEnter();

                //                }
                if (studcode != "") {

                    fngetStudentCode(studcode);
                    fngetdataOnStudentCodeEnter();

                }
            }
            $('#cheque').hide();
            $('#cash').hide();
            $('#cheque').hide();
            $('#cheque1').hide();
            $('#cheque2').hide();
            $('#cheque3').hide();
            $('#cheque4').hide();
            $('#cheque5').hide();
            document.getElementById('txtchequeno').value = '';
            $('#cheque').hide();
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




            var jq = jQuery.noConflict();
            $('#txtfeepaid').prop('disabled', 'disabled');
            $('#txtchequedate')[0].value = fngetDate();
            var Controlarr = new Array("#btnsubmit", "#rbtexisting", "", "#btnview", "");
            $('#rbtexisting').prop('disabled', 'disabled');
            $('#rbtnew').prop('disabled', 'disabled');
            var array;

            array = new Array("A", "B", "C", "D");
            $('#txtbalance')[0].value = "0.00";
            $('#txtdate')[0].value = fngetDate();
            $('#txtapplicant')[0].value = '<%= Session["StudentCode"]%>';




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
                        jAlert('Please enter student code', 'Information Message', function (r) {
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

        function DoFocus() {
        }
        function DoBlur() {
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
            debugger;
            var namessssss = '<%= Session["StudentCode"]%>';
            $.ajax({
                type: "POST",
                data: "{student:'" + namessssss + "'}",
                url: "Daybordingentry.aspx/GetdetailsOnStudentEnter",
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

                                var idddddd = '<%= Session["idddd"]%>';
                                var countsssfd = '<%= Session["myValue"]%>';
                                var tuimonth = '<%= Session["tuimonth"]%>';
                                var hiddenmonth = '<%= Session["hiddenmonth"]%>';

                                var monthafterpay = parseInt(hiddenmonth) + parseInt(tuimonth);
                                if (idddddd == '0' && countsssfd == "1") {

                              
                                   fngetdataOn();

                                } else {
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

                                    $('#Hiddenreceipt')[0].value = msg.d[0].ReceiptNo;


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
                                        jAlert('Paid full Dance fee.', 'Information Message', function (r) {
                                            OnRadioClick($('#rbtnew')[0]);
                                        });
                                    }
                                    else
                                        $('#txtnoofmonth').focus();
                                }
                            }
                            else {
                                jAlert('Record not found', 'Information Message', function (r) {
                                    $('#txtapplicant').focus();
                                });
                                return;
                            }
                        }
                        else {
                            jAlert('Student not register for dance', 'Information Message', function (r) {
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
                    jAlert('Please enter student code', 'Information Message', function (r) {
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
            debugger;
            var studcodesss = '<%= Session["StudentCode"]%>';
            $.ajax({
                type: "POST",
                url: "Daybordingentry.aspx/GetStudentCode",
                data: "{surname:'" + studcodesss + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            //$(control)[0].value = LTrim(RTrim(loc_array[0]));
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
                url: "Daybordingentry.aspx/GetExistingFeeEntryDetails",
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
            $('#txtchequedate')[0].value = msg.d[0].ChequeDate;
            $('#txtchequeno')[0].value = msg.d[0].ChequeNo;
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
        function checkLength(el) {
            if (el[0].value.length != 6) {
                jAlert('Please enter 6 digit value.', 'Information Message', function (r) {
                    $('#txtchequeno').focus();
                });
                return;
            }
        }
        function InsertupdateDanceFee() {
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
                               $('#txtbankname')[0].value,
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
                url: "Daybordingentry.aspx/InsertupdateDanceFee",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "Error") {
                            if (msg.d != "null" && msg.d != null) {
                                switch ($('input[name=Chknewupdate]:checked').val()) {
                                    case "1":
                                        $('#txtreceiptno')[0].value = msg.d;
                                        $('#btnview').prop('disabled', 'disabled');                                          
                                   
                                   
                                        break;
                                    case "2":
                                            $('#btnview').focus();
                                      
                                        break;
                                    default:
                                        jAlert('Dance fee Details not updated.', 'Information Message', function (r) {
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
                jAlert(alerts, 'Information Message', function (r) {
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
                url: "Daybordingentry.aspx/DelDanceReceptCS",
                data: jsonText,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "") {
                        if (msg.d != "null" && msg.d != null) {
                            switch (msg.d) {
                                case "100":
                                    jAlert('Dance Fee receipt Deleted.', 'Information Message', function (r) {
                                        OnRadioClick($('#rbtnew')[0]);
                                    });
                                    break;
                                case "150":
                                    jAlert('Dance Fee receipt Not Deleted.', 'Information Message', function (r) {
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

        function fngetdataOn() {
            debugger;
            var Transationid = '<%= Session["Transationid"]%>';
            var idddd = '<%= Session["idddd"]%>';
            var countt = '<%= Session["myValue"]%>';

            if (Transationid == Transationid && idddd == '0' && countt == '1') {
                InsertupdateDanceFee();
                ShowmodaldialogueBox();

                countt += 1;
            }
            else {
                countt += 1;
            }
        }


        function ShowmodaldialogueBox() {
            debugger;
            var ReceiptNo = '<%= Session["strResult"] %>';

            $('#txtreceiptno')[0].value = ReceiptNo;

            $.ajax({
                type: "POST",
                url: "Daybordingentry.aspx/ViewFile",
                data: "{ReceiptNo:'" + $('#txtreceiptno')[0].value + "',month:'" + hiddenDateMonth + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../ParentsLogin/Receipt.aspx?FileName=DanceFeeReceiptonline.html', null, 'status:no;dialogWidth:470px;dialogHeight:500px;dialogHide:true;help:no;scroll:no');
                    getExcelFile(0);
                    window.parent.location = "../ParentsLogin/Pendingfeedetails.aspx";
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='Downloadforreceipt.ashx?FileName=DanceFeeReceiptonline.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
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
                        jAlert((parseInt($('#txtactualmonth')[0].value) - parseInt(hiddenprevious)) + ' no of months only pending.', 'Information Message', function (r) {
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
                    jAlert('Please enter full amount.', 'Information Message', function (r) {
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

        function fngetbankname11() {
            debugger;

            var txtactualmonth = $('#txtactualmonth')[0].value;
            var txtprevious = $('#txtprevious')[0].value;
            
            var ddldancetype =  $('#ddldancetype option:selected').text();

            var txtdancefee = $('#txtdancefee')[0].value;
            var txtnoofmonth = $('#txtnoofmonth')[0].value;


            var txttotalfee = $('#txtnetpayable')[0].value;
            var txtnetfee = $('#txtnetpayable')[0].value;
            var txtpaidfee = $('#txtfeepaid')[0].value;

            var pageno1 = $('#pageno')[0].value;
            var txtpreviouscom = parseInt($('#txtprevious')[0].value);
           
            $.ajax({
                type: "post",
                data: "{txtactualmonth:'" + txtactualmonth + "',txtdancefee:'" + txtdancefee + "',ddldancetype:'" + ddldancetype + "',txtnetfee:'" + txtnetfee + "',txtpaidfee:'" + txtpaidfee + "',pageno1:'" + pageno1 + "',txtprevious:'" + txtprevious + "',txtnoofmonth:'" + txtnoofmonth + "' }",
                url: "Daybordingentry.aspx/session",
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

            fngetbankname11();
 




            //            window.parent.location = "../ParentsLogin/Payment.aspx";
            //           
            //           // var string_url = "https://biz.aggrepaypayments.com/archana?StudentCode=" + $('#txtapplicant')[0].value + "&FeePaid=" + $('#txtpaidfee')[0].value + "&Receipt_No=" + $('#Hiddenreceipt')[0].value;

            //           //   window.location = string_url;
            var amt = $("#txtfeepaid")[0].value;
            $('#btnNext').attr('disabled', 'disabled');
            window.location = 'PaymentConfirmation.aspx?Amount=' + amt + '';


        }



        function fnradiopayment(ratio) {
            debugger;
            if (ratio.value == "1") {
                $('#cheque').hide();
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
            else {
                document.getElementById('txtchequeno').value = '';
                $('#cheque').hide();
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
             
    </script>
    <script type="text/javascript">

    </script>
     <input type="hidden" id="HiddenMobile" enableviewstate="true" />
    <input type="hidden" id="hiddenisbounce" enableviewstate="true" />
    <input type="hidden" id="hiddenbalance" enableviewstate="true" />
    <input type="hidden" id="hiddenamount" enableviewstate="true" />
    <input type="hidden" id="hiddeninsert" enableviewstate="true" />
    <input type="hidden" id="hiddencode" enableviewstate="true" />
    <input type="hidden" id="Hiddenreceipt" enableviewstate="true" />
    
         <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a>
        <a  id="myfancymail"
            style="display: none;" href="../Email/Single_MAIL.aspx">
        </a>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Fee Entry >> <b><input type="hidden" value="10"  name="pageno1" id="pageno" enableviewstate="true" />Day Boarding Fee</b></span>
 
    <div class="header" style="background-color: #D6E5F5; color: #050D14;display:none;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;&nbsp;ADDITION&nbsp;<input type="radio" value="2" id="rbtexisting"
                class="inputRadio" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp;UPDATION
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
                
                  <td align="left" colspan="2" rowspan="2" id="change" style="display:none;">
                    <div class="summary-sky-color" style="font-weight: bold; width:80%; font-size: 12px; text-align: center;">
                      <%--  Enter student id for existing student details in applicant textbox.</div>--%>
                     <span style="font-size:medium;"> Enter</span> <span style="color:Green; font-size:medium;"> Student Code </span>   <span style="font-size:medium;"> for </span><span style="color:blue; font-size:medium;"> Existing Student Details </span><span style="font-size:medium;"> in </span> <span style="color:Red; font-size:medium;"> Applicant Textbox </span></div>
              
                </td>
                 <td align="left" colspan="2" rowspan="2" id="change1" style="display:none;">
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
                        style="width: 200px; background-color: #FFFFCC;" disabled="disabled" />
                </td>
                <td style="width: 270px" align="center">
                    <input id="txtname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 200px; background-color: #FFFFCC;" disabled="disabled" />
                </td>
                <td style="width: 270px" align="center">
                    <input id="txtfathername" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 200px; background-color: #FFFFCC;" disabled="disabled" />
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
                            class="form-control input-sm" disabled="disabled" style="background-color: #FFFFCC;" />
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
                        class="form-control input-sm" disabled="disabled" value="0.00" style="background-color: #FFFFCC;"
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
                <td class="col-sm-2" align="right" style="width: 270px;display:none;">
                    <span>Balance Fee&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtbalance" onfocus="DoFocus(this);" onblur="DoColulationBlur(this);"
                            class="form-control input-sm" disabled="disabled" value="0.00" style="background-color: #FFFFCC;
                            width: 145px" onkeydown="fnNumericvalidation(this);" /></span></span>
                </td>
                 <tr>
                 <td style="text-align: center;" colspan="5">
                        <input type="radio" id="rdcash" value="1" style="display:none;" name="radiobutton1" disabled="disabled" onclick="fnradiopayment(this)"
                             />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                          
                            <input type="radio" id="rdcheque"
                                value="2" name="radiobutton1" style="display:none;" disabled="disabled"  onclick="fnradiopayment(this)" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                  <input type="radio" id="Radio1" value="3"  checked="checked" name="radiobutton1" onclick="fnradiopayment(this)"
                             />ONLINE
                             
             </td>
            </tr>
            <tr>
              <tr>
               <td class="col-sm-2" align="right" style="width: 15%" id="cheque">
                    Cheque / DD No&nbsp;
                </td>
                 <td class="col-sm-2" align="right" style="width: 15%" id="cheque1">
                    Refrence No&nbsp;
                </td>
                <td style="width: 138px" id="cheque2">
                    <input id="txtchequeno" style="width: 145px;" onfocus="DoFocus(this);" onblur="DoBlur(this);"
                        class="form-control input-sm" onkeydown="fnNumericvalidation(this);" maxlength="6" />
                </td>
                 <td class="col-sm-2" align="right" style="width: 270px" id="cheque3">
                    <span>Cheque Date&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtchequedate" onfocus="DoFocus(this);" style="width: 145px" onblur="DoBlur(this);"
                            class="form-control input-sm" /></span></span>
                </td>
                  <td class="col-sm-2" align="right" style="width: 270px" id="cheque4">
                    <span>Bank&nbsp;&nbsp;<span style="display: inline-block;">
                        <input id="txtbankname" onfocus="DoFocus(this);" style="width: 145px;" onblur="DoBlur(this);"
                            class="form-control input-sm" /></span></span>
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
                <td colspan="5" style="height: 5px; background-color: Silver; color: Red; font-weight: bold;
                    font-size: large;" align="center" id="tdremarks">
                </td>
            </tr>
            <tr>
                <td colspan="5" align="center">
                    <input class="not-allowed" id="btnsubmit" disabled="disabled" value="Submit" type="button" onclick="InsertupdateDanceFee();"style="background-color: green;width: 82px;height: 35px;    color: white; font-size: 14px;" />
                     <input class="context-menu" id="btnNext" value="Next" type="button" onclick="payemnt();"  style="background-color:  coral;width: 82px;height: 35px;    color: white; font-size: 14px;" />
                    <input class="not-allowed" id="btnview" disabled="disabled" value="Print" type="button" onclick="ShowmodaldialogueBox();"  style="width: 130px;background-color: olivedrab;width: 82px;height: 35px;    color: white; font-size: 14px;" />

                 

                     <input class="context-menu" id="btnclear" value="Back" type="button" onclick="window.location='../ParentsLogin/Pendingfeedetails.aspx'" style="background-color: darkorange;width: 82px;height: 35px;    color: white; font-size: 14px;"/>
                    <%--<input class="button" id="btnDelete" value="Delete" type="button" onclick="DeleteReceipt();"
                        disabled="disabled" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />--%>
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

