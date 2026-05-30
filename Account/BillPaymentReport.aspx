<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="BillPaymentReport.aspx.cs" Inherits="Accounts_BillPaymentReport" %>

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
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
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


    <script type="text/javascript">
        $(document).ready(function () {

            //$("#ddlsemester").attr("disabled", true);

            $('#wait').hide();

            getExpenditure();
            var offset = 220;
            var duration = 500;
            jQuery(window).scroll(function () {
                if (jQuery(this).scrollTop() > offset) {
                    jQuery('.back-to-top').fadeIn(duration);
                } else {
                    jQuery('.back-to-top').fadeOut(duration);
                }
            });

            jQuery('.back-to-top').click(function (event) {
                event.preventDefault();
                jQuery('html, body').animate({ scrollTop: 0 }, duration);
                return false;
            });


            var offset1 = 220
            var duration1 = 500;

            var scrollBottom = $("#test").position();
            jQuery(window).scroll(function () {
                if (jQuery(this).scrollTop() > offset1) {
                    jQuery('.goto-to-bottom').fadeIn(duration1);
                } else {
                    jQuery('.goto-to-bottom').fadeOut(duration1);
                }
            });

            jQuery('.goto-to-bottom').click(function (event) {
                event.preventDefault();
                var scrollBottom = $("#test").position();
                jQuery('html, body').animate({ scrollTop: scrollBottom.top }, duration1);
                return false;
            });

            //$("#txtstartdate").focus();
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtDate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtstatus").bind("keyup", function (e) {
                var code = e.keyCode || e.which;
                if (code == 13) {
                    if ($("#txtstatus")[0].value.length >= 1) {
                        if ($("#txtstatus")[0].value == "p" || $("#txtstatus")[0].value == "P") {
                            $("#txtstatus")[0].value = "PAID";
                        }
                        else if ($("#txtstatus")[0].value == "UN" || $("#txtstatus")[0].value == "un") {
                            $("#txtstatus")[0].value = "UNPAID";
                        }
                    }

                }
            });


           



            $('#txtcompanyname').bind('keyup', function (e) {
                if ($('#txtcompanyname')[0].value != "") {
                    if ($('#txtcompanyname')[0].value.length >= 1) {
                        fngetCompany_NameOnKeyPress1($('#txtcompanyname'));
                    }
                }
            });
            $('#txtbank').bind('keyup', function (e) {
                if ($('#txtbank')[0].value != "") {
                    if ($('#txtbank')[0].value.length >= 1) {
                        fngetbankname($('#txtbank'));
                    }
                }
            });
            $('#txtexpendituretype').bind('keyup', function (e) {
                if ($('#txtexpendituretype')[0].value != "") {
                    if ($('#txtexpendituretype')[0].value.length >= 1) {
                        fngetExpenditureTypeOnKeyPress1($('#txtexpendituretype'));
                    }
                }
            });

            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            $('#txtcompanyname').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#txtcompanyname')[0].value == "") {
                        jAlert('Please enter company name', 'Warning Message', function (r) {
                            $('#txtcompanyname').focus();
                        });
                        return;
                    }
                    else {
                        if ($('#txtcompanyname')[0].value.length < 5) {
                            fngetdataOnCompanyNameEnter();
                            $('#btnsubmit').focus();
                        }
                    }
                }
            });

            $('#ddlexpendituretype').bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    if ($('#ddlexpendituretype option:selected').val() == "") {
                        jAlert('Please enter expenditure name', 'Warning Message', function (r) {
                            $('#txtexpendituretype').focus();
                        });
                        return;
                    }
                    else {
                        if ($('#ddlexpendituretype option:selected').val().length < 5) {
                            fngetdataOnExpenditureTypeEnter();
                            $('#btnsubmit').focus();
                        }
                    }
                }
            });

        });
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

        function fngetbankname(control) {
            $.ajax({
                type: "POST",
                url: "BillPaymentReport.aspx/Getbankname",
                data: "{bankname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $(control).autocomplete({
                        source: msg.d,
                        selectFirst: true,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $(control)[0].value = loc_array[1];
                            $('#hiddenbankcode')[0].value = loc_array[0];
                            return false;
                        }
                    });

                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        control.focus();
                    });
                    return;
                }
            });
        }

        function getExpenditure() {
            $.ajax({
                type: "POST",
                url: "BillPaymentReport.aspx/getExpenditure",
                data: "",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlexpendituretype option").remove();
                    $("#ddlexpendituretype").append("<option value='0'>YYY</option>");
                    for (var i = 0; i < msg.d.length; i++) {
                        var data = msg.d[i].split("|");
                        $("#ddlexpendituretype").append("<option value=" + data[0] + ">" + data[1] + "</option>");
                    }
                },
                error: function (err) {
                }
            });
        }

        function getExpenditureOnChange() {
            $.ajax({
                type: "POST",
                url: "BillPaymentReport.aspx/getExpenditureOnChange",
                data: "{Expenditure_Name:'" + $("#ddlexpendituretype option:selected").text() + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    var data = msg.d[0].split('|');
                    $('#hiddenExpenditureType')[0].value = data[0];
                },
                error: function (err) {
                }
            });
        }

        function fngetdata(control) {
            $('#wait').show();
            if ($('#ddlexpendituretype option:selected').text() == "YYY" || $('#ddlexpendituretype option:selected').text() == "") {
                $('#hiddenExpenditureType')[0].value = "0";
            }
            if ($('#txtcompanyname')[0].value == "YYY" || $('#txtcompanyname')[0].value == "") {
                $('#txtcompanyname')[0].value = "YYY";
                $('#hiddenCompanyCode')[0].value = "0";
            }
            if ($('#txtbank')[0].value == "YYY" || $('#txtbank')[0].value == "") {
                $('#txtbank')[0].value = "YYY";
                $('#hiddenbankcode')[0].value = "0";
            }
            var status1 = $('#txtstatus')[0].value;
            if ($('#txtstatus')[0].value == "PAID" || $('#txtstatus')[0].value == "paid") {
                status1 = 'P';
            }
            if ($('#txtstatus')[0].value == "unpaid" || $('#txtstatus')[0].value == "UNPAID") {
                status1 = 'UN';
            }

            if ($('#ddlsemester option:selected').val() == "" || $('#ddlsemester option:selected').val() == "1") {
                $('#wait').hide();
                jAlert('Please select proper mode or YYY', 'Warning Message', function (r) {
                    $('#txtexpendituretype').focus();
                });
                return;
            }

            if ($('#ddlforcollegeschool option:selected').val() == "") {
                $('#wait').hide();
                jAlert('Please select proper mode or YYY', 'Warning Message', function (r) {
                    $('#txtenddate').focus();
                });
                return;
            }
            var url;
            if ($('input[name="radiobutton"]:checked').val() == "1") {
                url = "BillPaymentReport.aspx/GetBillPaymentDetails";
            }
            else if ($('input[name="radiobutton"]:checked').val() == "2") {
                url = "BillPaymentReport.aspx/GetBillPaymentDetailsExpenditure";
            }
            else {
                url = "BillPaymentReport.aspx/GetBillPaymentDetailsCompanyWise";
            }

            $.ajax({
                type: "POST",
                data: "{detailsummary:'" + $('input[name="radiobutton"]:checked').val() + "',startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',companyCode:" + $('#hiddenCompanyCode')[0].value + ",expenditureCode:" + $('#hiddenExpenditureType')[0].value + ",CompanyName:'" + $('#txtcompanyname')[0].value + "',Expenditurename:'" + $('#ddlexpendituretype option:selected').text() + "',status:'" + status1 + "',isChequeCash:'" + $('#ddlsemester option:selected').val() + "',collegeSchool:'" + $('#ddlforcollegeschool option:selected').val() + "',bankname:'" + $('#txtbank')[0].value + "',bankcode:" + $('#hiddenbankcode')[0].value + "}",
                url: url,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            if ($('input[name="radiobutton"]:checked').val() == "1") {
                                if (($('#txtcompanyname')[0].value == "YYY" || $('#txtcompanyname')[0].value == "") && ($('#ddlexpendituretype option:selected').text() != "YYY")) {
                                    deleteRow('tblallExpenditure');
                                    $('#tblallExpenditure').show();
                                    addTableRowExpenditure('#tblallExpenditure', msg);
                                    $('#wait').hide();
                                    $('#autocompleteTable').hide();
                                    $('#btndownload2').prop('disabled', null);
                                    $('#tblchkPayment').hide();
                                    $('#tblcashPayment').hide();
                                }
                                else ($('#ddlexpendituretype option:selected').text() != "YYY" || $('#ddlexpendituretype option:selected').text() != "")
                                {
                                    if ($('#ddlsemester option:selected').val() == "2") {
                                        deleteRow('autocompleteTable');
                                        $('#autocompleteTable').show();
                                        addTableRow('#autocompleteTable', msg);
                                        $('#wait').hide();
                                        $('#tblallExpenditure').hide();
                                        $('#btndownload2').prop('disabled', null);
                                        $('#tblchkPayment').hide();
                                        $('#tblcashPayment').hide();


                                    }
                                    else if ($('#ddlsemester option:selected').val() == "3") {
                                        deleteRow('tblchkPayment');
                                        $('#tblchkPayment').show();
                                        addTableRow1('#tblchkPayment', msg);
                                        $('#wait').hide();
                                        $('#tblallExpenditure').hide();
                                        $('#autocompleteTable').hide();
                                        $('#tblcashPayment').hide();

                                    }
                                    else {
                                        deleteRow('tblcashPayment');
                                        $('#tblcashPayment').show();
                                        addTableRow2('#tblcashPayment', msg);
                                        $('#wait').hide();
                                        $('#tblallExpenditure').hide();
                                        $('#autocompleteTable').hide();
                                        $('#tblchkPayment').hide();
                                    }
                                }
                            }
                            else if ($('input[name="radiobutton"]:checked').val() == "2") {
                                deleteRow('tblexpenditure');
                                $('#tblexpenditure').show();
                                addTableRowExpenditure1('#tblexpenditure', msg);
                                $('#wait').hide();

                            }
                            else {
                                deleteRow('tblCompanyWise');
                                $('#tblCompanyWise').show();
                                addTableRowCompanyWise('#tblCompanyWise', msg);
                                $('#wait').hide();
                            }

                            //$('#btnsubmit').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', null);
                            $('#btndownload').attr('disabled', null);
                        }
                        else {
                            $('#wait').hide();
                            jAlert('Record Not Found', 'Information Message', function (r) {
                                deleteRow('autocompleteTable');
                                deleteRow('tblallExpenditure');

                                deleteRow('tblchkPayment');
                                deleteRow('tblcashPayment');

                                deleteRow('tblexpenditure');
                            });
                        }
                    }

                },
                error: function (msg) {
                    $('#wait').hide();
                    $('#btndownload2').attr('disabled', null);
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                        control.focus();
                    });
                    return;
                }
            });
        }

        function fngetCompany_NameOnKeyPress1(control) {
            if ($('#txtcompanyname')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtcompanyname').focus();
                });
                return;
            }
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",

                    url: "BillPaymentReport.aspx/GetCompany_NamewithDetails",
                    data: "{CompanyExpense_Name:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');

                                $('#hiddenCompanyCode')[0].value = loc_array[0];
                                $(control)[0].value = loc_array[1];
                                return false;
                            }
                        });

                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }


        function addTableRowExpenditure(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            var amt = 0;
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
                                tds += "<td style='width:3%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Bill_No;
                                tds += "</td>";

                                break;
                            case 2:
                                tds += "<td style='width:13%;'align='left' >";
                                tds += msg.d[z].CompanyExpense_Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td align='left' >";
                                tds += msg.d[z].Bill_Invoice_No;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].CreatedDate;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='max-width:40px;' >";
                                if (msg.d[z].Particulars.length > 25)
                                    tds += addNewlines(msg.d[z].Particulars);
                                else
                                    tds += "" + String(msg.d[z].Particulars);
                                tds += "</td>";

                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].AmountToPay;
                                tds += "</td>";
                                amt += msg.d[z].AmountToPay;
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Is_BillPaid_UnPaid1;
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

            jQtable.each(function () {
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;
                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";

                for (var i = 0; i <= n; i++) {
                    switch (i) {
                        case 8:
                            tds += "<td colspan='6' align='right'>TOTAL";
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += amt;
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td style='width:5%;'align='center' >";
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


        function addTableRowExpenditure1(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            var amt = 0;
            var cashTotal = 0, ChequeTotal = 0, ecsTotal = 0;
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;

                    if (((count) % 2) === 0)
                        tds += "<tr class='odd'>";
                    else
                        tds += "<tr class='even'>";

                    for (var i = 0; i < n; i++) {
                        switch (i) {

                            case 0:
                                tds += "<td style='width:3%;' align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td>";
                                if (z == 0)
                                    tds += msg.d[z].Expenditure_Type;
                                else if (msg.d[z].Expenditure_Type != msg.d[z - 1].Expenditure_Type)
                                    tds += msg.d[z].Expenditure_Type;
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td align='right'>";
                                if (msg.d[z].PreviousTotalPaidFee == 0) {
                                    tds += "-";
                                }
                                else {
                                    tds += msg.d[z].PreviousTotalPaidFee;
                                }
                                cashTotal += msg.d[z].PreviousTotalPaidFee;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td align='right'>";
                                if (msg.d[z].AdmissionFee == 0) {
                                    tds += "-";
                                }
                                else {
                                    tds += msg.d[z].AdmissionFee;
                                }
                                ChequeTotal += msg.d[z].AdmissionFee;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td align='right'>";
                                if (msg.d[z].TutionFee == 0) {
                                    tds += "-";
                                }
                                else {
                                    tds += msg.d[z].TutionFee;
                                }
                                ecsTotal += msg.d[z].TutionFee;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td align='right'>";
                                if (msg.d[z].totalbounce == 0) {
                                    tds += "-";
                                }
                                else {
                                    tds += msg.d[z].totalbounce;
                                }
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td align='right'>";
                                if (msg.d[z].AmountToPay == 0) {
                                    tds += "-";
                                }
                                else {
                                    tds += msg.d[z].AmountToPay;
                                    amt += msg.d[z].AmountToPay;
                                }
                                tds += "</td>";
                                break;

                        }
                    }
                    tds += "</tr>";
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }

                });
            }

            jQtable.each(function () {
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;

                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";

                for (var i = 0; i <= n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td colspan='2' align='center'> TOTAL";
                            tds += "</td>";
                            break;

                        case 1:
                            tds += "<td style='width:5%;'align='center'>" + cashTotal;
                            tds += "</td>";

                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='center' >" + ChequeTotal;
                            tds += "</td>";

                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='center' >" + ecsTotal;
                            tds += "</td>";
                            tds += "<td style='width:5%;'align='center' ></td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += amt.toFixed(2);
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




        function addTableRowCompanyWise(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            var amt = 0;
            var PaidTotal = 0, BillTotal = 0;
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;

                    if (((count) % 2) === 0)
                        tds += "<tr class='odd'>";
                    else
                        tds += "<tr class='even'>";

                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:20%;'>";
                                tds += msg.d[z].CompanyExpense_Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td align='center' style='width:10%;'>";
                                tds += msg.d[z].Company_Expense_Code;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td align='left' style='width:25%;'>";
                                tds += msg.d[z].CompanyAddress;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td align='left' style='width:20%;'>";
                                tds += msg.d[z].Bill_Invoice_No;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td align='center' style='width:10%;'>";
                                tds += msg.d[z].TotalFee;
                                PaidTotal += msg.d[z].TotalFee;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td align='center' style='width:10%;'>";
                                tds += msg.d[z].PaidFee;
                                BillTotal += msg.d[z].PaidFee;
                                tds += "</td>";
                                break;

                        }
                    }
                    tds += "</tr>";
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }

                });
            }

            jQtable.each(function () {
                var $table = $(this);
                var n = $('tr:last td', this).length + 1;
                var tds;

                if (((count) % 2) === 0)
                    tds = "<tr class='odd'>";
                else
                    tds = "<tr class='even'>";

                for (var i = 0; i <= n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td colspan='6' align='right'> TOTAL";
                            tds += "</td>";
                            break;
                        //                        case 1: 
                        //                            tds += "<td style='width:5%;'align='center'>" + PaidTotal; 
                        //                            tds += "</td>"; 
                        //                            break; 
                        case 1:
                            tds += "<td style='width:5%;'align='center' >" + BillTotal;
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





        function addTableRow(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            var amt = 0, paidAmt = 0, Grossamount = 0, Grossamount1 = 0, CGSTAmount = 0, CGSTAmount1 = 0, SGSTAmount = 0,
             SGSTAmount1 = 0, TDSAmount = 0, TDSAmount1 = 0, TotalAmount = 0, TotalAmount1 = 0, TotalIGST = 0, TotalIGST1 = 0;
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var prev = 1;
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:3%;'align='left' >";
                                tds += msg.d[z].Bill_No;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:16%;'align='left' >";
                                tds += msg.d[z].CompanyExpense_Name;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td align='left'  >";
                                if (msg.d[z].Bill_Invoice_No.length > 17)
                                    tds += addNewlines_invoice(msg.d[z].Bill_Invoice_No)
                                else
                                    tds += msg.d[z].Bill_Invoice_No;
                                tds += "</td>";
                                break;

                            case 4:

                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].CreatedDate;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td>";
                                if (msg.d[z].Particulars.length > 25)
                                    tds += addNewlines(msg.d[z].Particulars);
                                else
                                    tds += "" + String(msg.d[z].Particulars);
                                tds += "</td>";

                                break;

                            case 6:
                                var ranjeet = msg.d[z].Expenditure_Type.split(',');
                                tds += "<td style='width:5%;'align='center' >";
                                for (var j = 0; j < ranjeet.length; j++) {
                                    tds += ranjeet[j] + "<br/>";
                                }
                                tds += "</td>";

                                break;
                            case 7:
                                var ranjeet1 = msg.d[z].Name.split(',');
                                tds += "<td style='width:5%;'align='center' >";
                                for (var j = 0; j < ranjeet1.length; j++) {
                                    tds += ranjeet1[j] + "<br/>";
                                    if (z == "0") {
                                        Grossamount += parseFloat(ranjeet1[j]);
                                    }
                                    else if (msg.d[z].Bill_Invoice_No == msg.d[z - 1].Bill_Invoice_No) {
                                        Grossamount += 0;
                                    }
                                    else {
                                        Grossamount += parseFloat(ranjeet1[j]);
                                    }
                                }
                                tds += "</td>";
                                Grossamount1 = Grossamount;
                                break;

                            case 8:
                                if (msg.d[z].state == "MAHARASHTRA") {
                                    var ranjeet2 = msg.d[z].Name1.split(',');
                                    tds += "<td style='width:5%;'align='center' >";
                                    for (var j = 0; j < ranjeet2.length; j++) {
                                        tds += ranjeet2[j] + "<br/>";
                                        if (z == "0") {
                                            CGSTAmount += parseFloat(ranjeet2[j]);
                                        }
                                        else if (msg.d[z].Bill_Invoice_No == msg.d[z - 1].Bill_Invoice_No) {
                                            CGSTAmount += 0;
                                        }
                                        else {
                                            CGSTAmount += parseFloat(ranjeet2[j]);
                                        }
                                    }
                                    tds += "</td>";
                                    CGSTAmount1 = CGSTAmount;

                                }

                                else {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += "--";
                                    tds += "</td>";
                                }
                                break;
                            case 9:
                                if (msg.d[z].state == "MAHARASHTRA") {
                                    if (msg.d[z].ParentName != "") {
                                        var ranjeet3 = msg.d[z].ParentName.split(',');
                                        tds += "<td style='width:5%;'align='center' >";
                                        for (var j = 0; j < ranjeet3.length; j++) {
                                            tds += ranjeet3[j] + "<br/>";
                                            if (z == "0") {
                                                SGSTAmount += parseFloat(ranjeet3[j]);
                                            }
                                            else if (msg.d[z].Bill_Invoice_No == msg.d[z - 1].Bill_Invoice_No) {
                                                SGSTAmount += 0;
                                            }
                                            else {
                                                SGSTAmount += parseFloat(ranjeet3[j]);
                                            }
                                        }
                                        tds += "</td>";
                                        SGSTAmount1 = SGSTAmount;
                                    }
                                }
                                else {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += "--";
                                    tds += "</td>";
                                }
                                break;
                            case 10:
                                if (msg.d[z].state != "MAHARASHTRA") {
                                    var ranjeet2 = msg.d[z].Name1.split(',');
                                    tds += "<td style='width:5%;'align='center' >";
                                    for (var j = 0; j < ranjeet2.length; j++) {
                                        tds += ranjeet2[j] + "<br/>";
                                        if (z == "0") {
                                            TotalIGST += parseFloat(ranjeet2[j]);
                                        }
                                        else if (msg.d[z].Bill_Invoice_No == msg.d[z - 1].Bill_Invoice_No) {
                                            TotalIGST += 0;
                                        }
                                        else {
                                            TotalIGST += parseFloat(ranjeet2[j]);
                                        }
                                    }
                                    tds += "</td>";
                                    TotalIGST1 = TotalIGST;
                                }
                                else {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += "--";
                                    tds += "</td>";
    
                                }
                                break;

                            case 11:
                                var ranjeet4 = msg.d[z].ProjectName.split(',');
                                tds += "<td style='width:5%;'align='center' >";
                                for (var j = 0; j < ranjeet4.length; j++) {
                                    tds += ranjeet4[j] + "<br/>";
                                    if (z == "0") {
                                        TDSAmount += parseFloat(ranjeet4[j]);
                                    }
                                    else if (msg.d[z].Bill_Invoice_No == msg.d[z - 1].Bill_Invoice_No) {
                                        TDSAmount += 0;
                                    }
                                    else {
                                        TDSAmount += parseFloat(ranjeet4[j]);
                                    }
                                }
                                tds += "</td>";
                                TDSAmount1 = TDSAmount;
                                break;
                            case 12:
                                var ranjeet5 = msg.d[z].Sector_Name.split(',');
                                tds += "<td style='width:5%;'align='center' >";
                                for (var j = 0; j < ranjeet5.length; j++) {
                                    tds += ranjeet5[j] + "<br/>";
                                    if (z == "0") {
                                        TotalAmount += parseFloat(ranjeet5[j]);
                                    }
                                    else if (msg.d[z].Bill_Invoice_No == msg.d[z - 1].Bill_Invoice_No) {
                                        TotalAmount += 0;
                                    }
                                    else {
                                        TotalAmount += parseFloat(ranjeet5[j]);
                                    }
                                }
                                tds += "</td>";
                                TotalAmount1 = TotalAmount;
                                break;
                            case 13:
                                debugger;
                                tds += "<td style='width:5%;'align='center' >";
                                //tds += msg.d[z].AmountToPay;
                                if (z != 0) {
                                    if (msg.d[z].AmountToPay == msg.d[z - 1].AmountToPay && msg.d[z].Bill_Invoice_No == msg.d[z - 1].Bill_Invoice_No) {
                                        tds += "- -";
                                    }
                                    else {
                                        tds += msg.d[z].AmountToPay.toFixed(2); ;
                                        amt += msg.d[z].AmountToPay;
                                    }

                                }
                                else {
                                    tds += msg.d[z].AmountToPay.toFixed(2); ;
                                    amt += msg.d[z].AmountToPay;
                                };

                                tds += "</td>";

                                break;
                            case 14:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PaidFee.toFixed(2); ;
                                tds += "</td>";
                                paidAmt += msg.d[z].PaidFee;
                                break;
                            case 15:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].status1;
                                tds += "</td>";
                                break;
                            case 16:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PERCENT;
                                tds += "</td>";
                                break;
                            case 17:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].result;
                                tds += "</td>";
                                break;
                            //                            case 11:               
                            //                                tds += "<td style='width:5%;'align='center' >";               
                            //                                tds += msg.d[z].VoucherNo;               
                            //                                tds += "</td>";               
                            //                                break;               
                            case 18:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Is_BillPaid_UnPaid1;
                                tds += "</td>";
                                break;

                            case 19:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PNRStatus;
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
                        case 8:
                            tds += "<td colspan='7' align='right'>TOTAL";
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += Grossamount1.toFixed(2);
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += CGSTAmount1.toFixed(2);
                            tds += "</td>";
                            break;
                        case 11:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += SGSTAmount1.toFixed(2);
                            tds += "</td>";
                            break;

                        case 12:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += TotalIGST1.toFixed(2);
                            tds += "</td>";
                            break;

                        case 13:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += TDSAmount1.toFixed(2);
                            tds += "</td>";
                            break;
                        case 14:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += TotalAmount1.toFixed(2);
                            tds += "</td>";
                            break;
                        case 15:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += amt.toFixed(2);
                            tds += "</td>";
                            break;
                        case 16:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += paidAmt.toFixed(2);
                            tds += "</td>";
                            break;


                        case 17:
                            tds += "<td style='width:5%;'align='center' colspan='6'>";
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
        function addNewlines(str) {
            var result = '';
            while (str.length > 0) {
                result += str.substring(0, 25) + '\n';
                str = str.substring(25);
            }
            return result;
        }
        function addNewlines_invoice(str) {
            var result = '';
            while (str.length > 0) {
                result += str.substring(0, 17) + '\n';
                str = str.substring(17);
            }
            return result;
        }
        function ClearForm() {
            deleteRow('autocompleteTable');
            deleteRow('tblallExpenditure');

            deleteRow('tblchkPayment');
            deleteRow('tblcashPayment');

            deleteRow('tblexpenditure');
            deleteRow('tblCompanyWise');


            $('#btnsubmit').attr('disabled', null);
            $('#btnview').attr('disabled', 'disabled');
            $('#btndownload').attr('disabled', 'disabled');
            $('#btndownload2').attr('disabled', null);


            $('#txtcompanyname')[0].value = "YYY";

            $('#ddlexpendituretype').val("0");
            $('#ddlyear').focus();
            $('#txtstatus')[0].value = "YYY";
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            $('#ddlforcollegeschool').val("0");
            $('#ddlsemester').val("2");
            $('#txtbank')[0].value = "YYY";

            $('#autocompleteTable').hide();
            $('#tblallExpenditure').hide();
            $('#tblchkPayment').hide();
            $('#tblcashPayment').hide();
            $('#tblexpenditure').hide();
        }

        function deleteRow(tableID) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 1; i < rowCount; i++) {
                    var row = table.rows[i];

                    table.deleteRow(i);
                    rowCount--;
                    i--;
                }
            }
            catch (e) {
                alert(e);
            }
        }
        function fngetExpenditureTypeOnKeyPress1(control) {
            if ($('#ddlexpendituretype option:selected').text() == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtexpendituretype').focus();
                });
                return;
            }
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",
                    url: "BillPaymentReport.aspx/GetExistingExpenditureDetails",
                    data: "{Expenditure_Name:'" + $('#ddlexpendituretype option:selected').text() + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');
                                $('#hiddenExpenditureType')[0].value = LTrim(RTrim(loc_array[0]));
                                $(control)[0].value = LTrim(RTrim(loc_array[1]));
                                return false;
                            }
                        });

                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }
        function fnDownload() {
            if ($('input[name="radiobutton"]:checked').val() == "1") {
                var company = $("#txtcompanyname")[0].value;

                var exp_type = $("#ddlexpendituretype option:selected").text();
                if (company == "YYY" || company == "yyy" || company == "") {

                    if (exp_type == "YYY" || exp_type == "yyy" || exp_type == "") {
                        window.open("BillPaymentCrystalReportall.aspx?Condn=all", "_blank");
                    }
                    else {
                        window.open("BillPaymentCrystalReportall.aspx?Condn=exp", "_blank");
                    }

                }
                else {
                    window.open("BillPaymentCrystalReportall.aspx?Condn=one", "_blank");
                }
            }
            else {
                window.open("BillPaymentCrystalReportall.aspx?condn=exp1", "_blank");
            }

        }

        function addTableRow1(jQtable, msg) {
            debugger;

            var table = document.getElementById(jQtable.replace('#', ''));
            var amt = 0, paidAmt = 0, Grossamount = 0, Grossamount1 = 0, CGSTAmount = 0, CGSTAmount1 = 0,
   SGSTAmount = 0, SGSTAmount1 = 0, TDSAmount = 0, TDSAmount1 = 0, TotalAmount = 0, TotalAmount1 = 0, TotalIGST = 0, TotalIGST1 = 0;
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
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:3%;'align='left' >";
                                tds += msg.d[z].Bill_No;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:16%;'align='left' >";
                                tds += msg.d[z].CompanyExpense_Name;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td align='left'  >";
                                if (msg.d[z].Bill_Invoice_No.length > 17)
                                    tds += addNewlines_invoice(msg.d[z].Bill_Invoice_No)
                                else
                                    tds += msg.d[z].Bill_Invoice_No;
                                tds += "</td>";
                                break;

                            case 4:

                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].CreatedDate;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td>";
                                if (msg.d[z].Particulars.length > 25)
                                    tds += addNewlines(msg.d[z].Particulars);
                                else
                                    tds += "" + String(msg.d[z].Particulars);
                                tds += "</td>";

                                break;

                            case 6:
                                var ranjeet = msg.d[z].Expenditure_Type.split(',');
                                tds += "<td style='width:5%;'align='center' >";
                                for (var j = 0; j < ranjeet.length; j++) {
                                    tds += ranjeet[j] + "<br/>";
                                }
                                tds += "</td>";
                                break;

                            case 7:
                                var ranjeet1 = msg.d[z].Name.split(',');
                                tds += "<td style='width:5%;'align='center' >";
                                for (var j = 0; j < ranjeet1.length; j++) {
                                    tds += ranjeet1[j] + "<br/>";
                                    if (z == "0") {
                                        Grossamount += parseFloat(ranjeet1[j]);
                                    }
                                    else if (msg.d[z].Bill_Invoice_No == msg.d[z - 1].Bill_Invoice_No) {
                                        Grossamount += 0;
                                    }
                                    else {
                                        Grossamount += parseFloat(ranjeet1[j]);
                                    }
                                }
                                tds += "</td>";
                                Grossamount1 = Grossamount;
                                break;

                            case 8:
                                if (msg.d[z].state == "MAHARASHTRA") {
                                    var ranjeet2 = msg.d[z].Name1.split(',');
                                    tds += "<td style='width:5%;'align='center' >";
                                    for (var j = 0; j < ranjeet2.length; j++) {
                                        tds += ranjeet2[j] + "<br/>";
                                        if (z == "0") {
                                            CGSTAmount += parseFloat(ranjeet2[j]);
                                        }
                                        else if (msg.d[z].Bill_Invoice_No == msg.d[z - 1].Bill_Invoice_No) {
                                            CGSTAmount += 0;
                                        }
                                        else {
                                            CGSTAmount += parseFloat(ranjeet2[j]);
                                        }
                                    }
                                    tds += "</td>";
                                    CGSTAmount1 = CGSTAmount;

                                }

                                else {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += "--";
                                    tds += "</td>";
                                }
                                break;
                            case 9:
                                if (msg.d[z].state == "MAHARASHTRA") {
                                    if (msg.d[z].ParentName != "") {
                                        var ranjeet3 = msg.d[z].ParentName.split(',');
                                        tds += "<td style='width:5%;'align='center' >";
                                        for (var j = 0; j < ranjeet3.length; j++) {
                                            tds += ranjeet3[j] + "<br/>";
                                            if (z == "0") {
                                                SGSTAmount += parseFloat(ranjeet3[j]);
                                            }
                                            else if (msg.d[z].Bill_Invoice_No == msg.d[z - 1].Bill_Invoice_No) {
                                                SGSTAmount += 0;
                                            }
                                            else {
                                                SGSTAmount += parseFloat(ranjeet3[j]);
                                            }
                                        }
                                        tds += "</td>";
                                        SGSTAmount1 = SGSTAmount;
                                    }
                                }
                                else {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += "--";
                                    tds += "</td>";
                                }
                                break;
                            case 10:
                                if (msg.d[z].state != "MAHARASHTRA") {
                                    var ranjeet2 = msg.d[z].Name1.split(',');
                                    tds += "<td style='width:5%;'align='center' >";
                                    for (var j = 0; j < ranjeet2.length; j++) {
                                        tds += ranjeet2[j] + "<br/>";
                                        if (z == "0") {
                                            TotalIGST += parseFloat(ranjeet2[j]);
                                        }
                                        else if (msg.d[z].Bill_Invoice_No == msg.d[z - 1].Bill_Invoice_No) {
                                            TotalIGST += 0;
                                        }
                                        else {
                                            TotalIGST += parseFloat(ranjeet2[j]);
                                        }
                                    }
                                    tds += "</td>";
                                    TotalIGST1 = TotalIGST;
                                }
                                else {
                                    tds += "<td style='width:5%;'align='center' >";
                                    tds += "--";
                                    tds += "</td>";

                                }
                                break;

                            case 11:
                                var ranjeet4 = msg.d[z].ProjectName.split(',');
                                tds += "<td style='width:5%;'align='center' >";
                                for (var j = 0; j < ranjeet4.length; j++) {
                                    tds += ranjeet4[j] + "<br/>";
                                    TDSAmount += parseFloat(ranjeet4[j]);
                                }
                                tds += "</td>";
                                TDSAmount1 = TDSAmount;
                                break;
                            case 12:
                                var ranjeet5 = msg.d[z].Sector_Name.split(',');
                                tds += "<td style='width:5%;'align='center' >";
                                for (var j = 0; j < ranjeet5.length; j++) {
                                    tds += ranjeet5[j] + "<br/>";
                                    TotalAmount += parseFloat(ranjeet5[j]);
                                }
                                tds += "</td>";
                                TotalAmount1 = TotalAmount;
                                break;
                            case 13:
                                debugger;
                                tds += "<td style='width:5%;'align='center' >";
                                //tds += msg.d[z].AmountToPay;
                                if (z != 0) {
                                    if (msg.d[z].AmountToPay == msg.d[z - 1].AmountToPay && msg.d[z].Bill_Invoice_No == msg.d[z - 1].Bill_Invoice_No) {
                                        tds += "- -";
                                    }
                                    else {
                                        tds += msg.d[z].AmountToPay.toFixed(2); ;
                                        amt += msg.d[z].AmountToPay;
                                    }
                                }
                                else {
                                    tds += msg.d[z].AmountToPay.toFixed(2); ;
                                    amt += msg.d[z].AmountToPay;
                                };

                                tds += "</td>";

                                break;
                            case 14:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PaidFee.toFixed(2); ;
                                tds += "</td>";
                                paidAmt += msg.d[z].PaidFee;
                                break;
                            case 15:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].status1;
                                tds += "</td>";
                                break;
                            case 16:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PERCENT;
                                tds += "</td>";
                                break;
                            case 17:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].result;
                                tds += "</td>";
                                break;
                            //                            case 11:               
                            //                                tds += "<td style='width:5%;'align='center' >";               
                            //                                tds += msg.d[z].VoucherNo;               
                            //                                tds += "</td>";               
                            //                                break;               
                            case 18:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Is_BillPaid_UnPaid1;
                                tds += "</td>";
                                break;

                            case 19:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PNRStatus;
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
                        case 8:
                            tds += "<td colspan='7' align='right'>TOTAL";
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += Grossamount1.toFixed(2);
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += CGSTAmount1.toFixed(2);
                            tds += "</td>";
                            break;
                        case 11:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += SGSTAmount1.toFixed(2);
                            tds += "</td>";
                            break;
                        case 12:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += TDSAmount1.toFixed(2);
                            tds += "</td>";
                            break;
                        case 13:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += TotalAmount1.toFixed(2);
                            tds += "</td>";
                            break;
                        case 14:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += amt.toFixed(2);
                            tds += "</td>";
                            break;
                        case 15:
                            tds += "<td style='width:6%;'align='center' >";
                            tds += paidAmt.toFixed(2);
                            tds += "</td>";
                            break;
                        case 17:
                            tds += "<td style='width:5%;'align='center' colspan='6'>";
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


        function addTableRow2(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            var amt = 0;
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
                                tds += "<td style='width:3%;'align='left' >";
                                tds += msg.d[z].Bill_No;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:16%;'align='left' >";
                                tds += msg.d[z].CompanyExpense_Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td align='left'  >";

                                if (msg.d[z].Bill_Invoice_No.length > 17)
                                    tds += addNewlines_invoice(msg.d[z].Bill_Invoice_No)
                                else
                                    tds += msg.d[z].Bill_Invoice_No;

                                tds += "</td>";
                                break;

                            case 4:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].CreatedDate;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td>";
                                if (msg.d[z].Particulars.length > 25)
                                    tds += addNewlines(msg.d[z].Particulars);
                                else
                                    tds += "" + String(msg.d[z].Particulars);
                                tds += "</td>";

                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].AmountToPay;
                                tds += "</td>";
                                amt += msg.d[z].AmountToPay;
                                break;

                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Is_BillPaid_UnPaid1;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Expenditure_Type;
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
                        case 8:
                            tds += "<td colspan='6' align='right'>TOTAL";
                            tds += "</td>";
                            break;
                        case 9:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += amt.toFixed(2);
                            tds += "</td>";
                            break;
                        case 10:
                            tds += "<td style='width:5%;'align='center' >";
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

        function OnRadioClick() {
            ClearForm();
        }

        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "BillPaymentReport.aspx/ViewFile",
                data: "{detailsummary:'" + $('input[name="radiobutton"]:checked').val() + "',Expenditurename:'" + $('#ddlexpendituretype option:selected').text() + "',CompanyName:'" + $('#txtcompanyname')[0].value + "',isChequeCash:'" + $('#ddlsemester option:selected').val() + "',startdate:'" + $("#txtstartdate")[0].value + "',enddate:'" + $("#txtenddate")[0].value + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    getExcelFile(0);
                },
                error: function () {

                    $('#btndownload2').attr('disabled', null);
                    $('#btnview').attr('disabled', 'disabled');

                }
            });
        }

        function getExcelFile(FileId) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");

            fileName.value = 0;

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");
            fileName.value = encodeURI(FileId);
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
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=BillPaymentReport.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }


        function disableMode() {
            if ($("#txtcompanyname")[0].value == "YYY" || $("#txtcompanyname")[0].value == "yyy") {
                $("#ddlsemester").attr("disabled", true);
            }
            else {
                $("#ddlsemester").attr("disabled", false);
            }
        }

        function DownloadExcel() {
            debugger;
            //window.location = 'Downloadfile.aspx?Heading=Bill Payment Report&column=5&RadioVal=' + $('input[name="radiobutton"]:checked').val() + ''
            window.location = 'Downloadfile.aspx?Heading=Bill Payment Report&column=5&RadioVal=' + $('input[name="radiobutton"]:checked').val() + '&StartDate=' + $("#txtstartdate")[0].value + '&EndDate=' + $("#txtenddate")[0].value + ''
        }
        function fnBatchDisplay() {
            $.ajax({
                type: "POST",
                url: "BillPaymentReport.aspx/createhtml",
                data: JSON.stringify({ dtsb: $('#autocompleteTable').html(), FileName: 'BillPaymentReport', HearderName: 'Bill Payment Report' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=BillPaymentReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (xhr, status, error) {
                    console.error("Error:", error);
                    console.log("Response:", xhr.responseText);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function fnBatchExcel() {
            $.ajax({
                type: "POST",
                url: "BillPaymentReport.aspx/createExcel",
                data: JSON.stringify({ dtsb: $('#autocompleteTable').html(), FileName: 'BillPaymentReport', HearderName: 'Bill Payment Report' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () { window.open('../reportfiles/BillPaymentReport.xls', '_blank'); },
                error: function (xhr, status, error) {
                    console.error("Error:", error);
                    console.log("Response:", xhr.responseText);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#btnsubmit').attr('disabled', 'disabled');
                }
            });
        }

    </script>

    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <input type="hidden" id="hiddenCompanyCode" enableviewstate="true" />
    <input type="hidden" id="hiddenExpenditureType" enableviewstate="true" />
    <input type="hidden" id="hiddenbankcode" enableviewstate="true" />  
    <input type="hidden" value="Account" class="pageHead" />
      <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Purchase >>Purchase Payment Report</span>
    <a href="#" class="goto-to-bottom" onmouseover=' this.style.color="#006699"' onmouseout=' this.style.color="rgba(68, 150, 197, 0.45)"'>
   
   
    <i class="fa fa-arrow-circle-down fa-4x"></i></a>  
 <%--   <form id="Form1" runat="server">--%>
    <div>
      
        <table class="data-table" width="100%" id="table1">
            <tr>
                <td style="color: black;" align="center" class="pageheader" valign="middle" colspan="8">
                    <input type="radio" value="1" id="rbtnew" checked="checked" name="radiobutton" onclick="OnRadioClick(this)"/>&nbsp;&nbsp;IN DETAIL&nbsp&nbsp
<%--                    <input type="radio" value="2" id="rbtexisting" name="radiobutton" onclick="OnRadioClick(this)"/>&nbsp;&nbsp;EXPENDITURE WISE&nbsp&nbsp--%>
<%--                    <input type="radio" value="3" id="rbtcomp" name="radiobutton" onclick="OnRadioClick(this)"/>&nbsp;&nbsp;COMPANY WISE&nbsp&nbsp--%>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" placeholder="DD/MM/YYYY" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td class="Label" align="left" style="width: 7%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 27%;" placeholder="DD/MM/YYYY" onblur="DoBlur(this);" class="form-control input-sm"  />
                </td>
              
            </tr>
            <tr style=" display:none;">
                <td class="Label" align="right">
                    For College/School&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlforcollegeschool" class="inputText" style="width:auto">
                        <option value="">--SELECT--</option>
                        <option value="0" selected>YYY</option>
                        <option value="1">ARUNODAYA UNIVERSITY</option>
                    </select>
                </td>
                <td align="left">
                    SELECT &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;COLLEGES
                </td>
               
            </tr>
            <tr>
                <td class="Label" align="right">
                    For Vendor&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtcompanyname" onfocus="DoFocus(this);" onblur="disableMode();" class="form-control input-sm"
                        value="YYY" />
                </td>
                <td align="left" colspan="12">
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;VENDORS
                </td>
               
            </tr>
            <tr style=" display:none;">
                <td class="Label" align="right">
                    For Expenditure Type&nbsp;&nbsp;
                </td>
                <td>
                    <select id="ddlexpendituretype" class="inputText" style="width:auto" onchange="getExpenditureOnChange();">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td align="left">
                    SELECT &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;TYPES
                </td>
              
            </tr>
            <tr>
                <td class="Label" align="right">
                    Mode Of Payment&nbsp;&nbsp;
                </td>
                <td>
                    <select class="form-control input-sm" id="ddlsemester" style="width: 200px;">
                        <option value="1">--Select--</option>
                        <option value="2" selected>YYY</option>
                        <option value="3">Cheque</option>
                       <%-- <option value="4">Cash</option>--%>
                        <option value="5">Transfer</option>
                    </select>
                </td>
                <td align="left" colspan="12">
                    SELECT &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;TYPES
                </td>
                
               
            </tr>
            <tr>
                <td class="Label" align="right">
                    Status&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtstatus" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        value="YYY" />
                </td>
                <td align="left" colspan="12">
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;P:PAID&nbsp;&nbsp;UN:UNPAID
                </td>
               
                
            </tr>
            <tr style=" display:none;">
                <td class="Label" align="right">
                    For Bank&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtbank" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        value="YYY" />
                </td>
                <td align="left" style="width: 40%">
                    ENTER &nbsp;&nbsp;YYY&nbsp;&nbsp; FOR&nbsp;&nbsp;ALL&nbsp;&nbsp;BANKS&nbsp;&nbsp;&&nbsp;&nbsp;ACCOUNTS
                </td>               
            </tr>
            
            <tr>               
                <td colspan="12" align="center">
                    <input class="button" id="btnsubmit" value="SUBMIT" type="button" onclick="fngetdata(this);" />                            
                      <input class="btn btn-primary" id="btnview" value="Display Records" type="button" disabled="disabled" onclick="fnBatchDisplay();"/>                  
                    <input class="btn btn-primary" id="btndownload" value="Download File" type="button" onclick="fnBatchExcel();" disabled="disabled"/>                                        
                    <input class="button" id="btnclear" value="CLEAR" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="EXIT" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
                
            </tr>
            
        </table>
        
        <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;  " >
                        <tr style='color:Blue;font-weight:bold;text-align:center;'>
                            <td>
                                Sr No
                            </td>
                            <td>
                                Bill Serial No
                            </td>
                            <td>
                                Vendor Name
                            </td>
                            <td>
                                Bill/Invoice No
                            </td>
                            <td>
                                Date
                            </td>
                            <td style='width: 90px; overflow: scroll'>
                                Particulars
                            </td>

                            <td>
                                Expenditure Type
                            </td>

                             <td>
                                Gorss Amount
                            </td>

                             <td id="CGST">
                                CGST Amount
                            </td>

                             <td id="SGST">
                               SGST Amount
                            </td>

                            <td id="IGST">
                               IGST Amount
                            </td>

                             <td>
                                TDS Amount
                            </td>

                            <td>
                                Total Amount
                            </td>

                            <td>
                                Bill Amount
                            </td>
                            <td>
                                Paid Amount
                            </td>
                            <td>
                                Mode of Payment
                            </td>
                            <td>
                                Bank Name
                            </td>
                            <td>
                                Cheque No
                            </td>
<%--                            <td>
                                Voucher No
                            </td>--%>
                            <td>
                                Status
                            </td>

                            <td>
                                Account No
                            </td>
                        </tr>
                    </table>
                    
        <table id="tblallExpenditure" class="data-table" style="width: 100%; display: none;">
                        <tr style='color:Blue;font-weight:bold;text-align:center;'>
                            <td>
                                Sr No
                            </td>
                            <td>
                                Bill Sr.No
                            </td>
                            <td>
                                Vendor Name
                            </td>
                            <td>
                                Bill/Invoice No
                            </td>
                            <td>
                                Date
                            </td>
                            <td>
                                Particulars
                            </td>
                            <td>
                                Bill Amount
                            </td>
                            <td>
                                Status
                            </td>
                        </tr>
                    </table>
                    
        <table id="tblchkPayment" class="data-table" style="width: 100%; display: none;">
                       
                            <tr style='color:Blue;font-weight:bold;text-align:center;'>
                            <td>
                                Sr No
                            </td>
                            <td>
                                Bill Serial No
                            </td>
                            <td>
                                Vendor Name
                            </td>
                            <td>
                                Bill/Invoice No
                            </td>
                            <td>
                                Date
                            </td>
                            <td style='width: 90px; overflow: scroll'>
                                Particulars
                            </td>

                            <td>
                                Expenditure Type
                            </td>

                             <td>
                                Gorss Amount
                            </td>

                             <td id="Td1">
                                CGST Amount
                            </td>

                             <td id="Td2">
                               SGST Amount
                            </td>

                            <td id="Td3">
                               IGST Amount
                            </td>

                             <td>
                                TDS Amount
                            </td>

                            <td>
                                Total Amount
                            </td>

                            <td>
                                Bill Amount
                            </td>
                            <td>
                                Paid Amount
                            </td>
                            <td>
                                Mode of Payment
                            </td>
                            <td>
                                Bank Name
                            </td>
                            <td>
                                Cheque No
                            </td>
<%--                            <td>
                                Voucher No
                            </td>--%>
                            <td>
                                Status
                            </td>

                            <td>
                                Account No
                            </td>
                        </tr>
                    </table>
                    
        <table id="tblcashPayment" class="data-table" style="width: 100%; display: none;">
                        
                        <tr style='color:Blue;font-weight:bold;text-align:center;'>
                            <td>
                                Sr No
                            </td>
                            <td>
                                Bill Serial No
                            </td>
                            <td>
                                Vendor Name
                            </td>
                            <td>
                                Bill/Invoice No
                            </td>
                            <td>
                                Date
                            </td>
                            <td style='width: 90px; overflow: scroll'>
                                Particulars
                            </td>
                            <td>
                                Bill Amount
                            </td>
                                                     
                            <td>
                                Status
                            </td>
                            <td>
                                Expenditure Type
                            </td>
                        </tr>
                    </table>
            
        <table id="tblexpenditure" class="data-table" style="width: 100%; display: none;">
                <tr style='color:Blue;font-weight:bold;text-align:center;'>
                    <td>Sr No</td>
                    <td>Expenditure's Name</td>
                    <td>Cash</td>
                    <td>Cheque</td>
                    <td>Transfer</td>
                    <td>Balance</td>
                    <td >Total</td>
                </tr>
        </table>


        <table id="tblCompanyWise" class="data-table" style="width: 100%; display: none;">
                <tr style='color:Blue;font-weight:bold;text-align:center;'>
                    <td style='width:5%;'>Sr No</td>
                    <td style='width:20%;'>Vendor Name</td>
                    <td style='width:10%;'>Vendor Code</td>
                    <td style='width:25%;'>Address</td>
                    <td style='width:20%;'>Bill Serial No</td>
                    <td style='width:10%;'>Total Bills</td>
                    <td style='width:10%;'>Total Amount Paid <br/> To The Company</td>
                </tr>
        </table>



         <div id="test">
        </div>
        
    </div>
<%--    <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color:blue;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: transparent" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>
        </div>--%>
</asp:Content>
