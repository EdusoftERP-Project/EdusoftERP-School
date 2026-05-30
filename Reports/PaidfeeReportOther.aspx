<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="PaidfeeReportOther.aspx.cs" Inherits="Reports_PaidfeeReportOther" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        $(document).ready(function () {
            $('#wait').hide();
            $('#ddlbatch').focus();
            $('#autocompleteTableMonth').hide();

            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            fngetbatchcode("3");
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#txtapplicant').bind('keyup', function (e) {
                if (($('#txtapplicant')[0].value).toLowerCase() != "yyy") {
                    fngetStudentCode($('#txtapplicant')[0].value);
                }
            });
          //  getadditiontype();
            $('#rbtmonth').prop('checked', null);
            $('#rbtbook').prop('checked', null);
            $('#rbtuniform').prop('checked', null);
            $('#rbtadditional').prop('checked', null);
            $('#rbtbus').prop('checked', null);
            $('#rbtdance').prop('checked', null);
            $('#rbtother').prop('checked', true);
            $('#ddlID').show();
            $('#typeid').show();
            getadditiontype();
        });
        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                //                url: "../MasterPage/Default.aspx/GetStudentCode",
                //                data: "{isCondition:1}",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:4,surname:'" + control + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $($('#txtapplicant')).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[0])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[5]));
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
        function fngetdata() {
            $('#wait').show();
            debugger;
            deleteRow('autocompleteTableMonth');

            var datas = "";
            if ($('input[name="Chknewupdate"]:checked').val() == "1")
                datas = "PaidfeeReportOther.aspx/GetFeeDetails";
            else if ($('input[name="Chknewupdate"]:checked').val() == "11") {
                datas = "PaidfeeReportOther.aspx/GetBusFeeDetails";
            }
            else if ($('input[name="Chknewupdate"]:checked').val() == "10") {
                datas = "PaidfeeReportOther.aspx/GetDanceFeeDetails";
            }
            else if ($('input[name="Chknewupdate"]:checked').val() == "3") {
                //        -----        datas = "PaidfeeReport.aspx/GetCompFeeDetails";
                datas = "PaidfeeReportOther.aspx/GetComputerFeeDetails";
            }
            else
                datas = "PaidfeeReportOther.aspx/GetFeeDetailsOthers";
            $.ajax({
                type: "POST",

                data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "' , Division:'" + $('#ddldivision option:selected').text() + "' , student:'" + $('#txtapplicant')[0].value + "',Isupdate:'" + $('input[name="Chknewupdate"]:checked').val() + "',Additionvalue:'" + $('#ddladditiontype option:selected').val() + "',startdate:'" + $('#txtstartdate')[0].value + "',endatate:'" + $('#txtenddate')[0].value + "', paymentmode:'" + $('#ddlpaymentmode option:selected').val() + "'}",
                                                                                                                                                                                                                                                                                                                                                        
                url: datas,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                if ($('input[name="Chknewupdate"]:checked').val() == "1") {
                                    $('#autoUnifromTable').hide();
                                    $('#autoBookTable').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#AutoOtherTable').hide();
                                    $('#AutoBusTable').hide();
                                    $('#AutoDanceTable').hide();
                                    $('#autocompleteTableMonth').show();
                                    addTableRowMonth('#autocompleteTableMonth', msg);
                                    $('#wait').hide();
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == "5") {
                                    $('#autocompleteTableMonth').hide();
                                    $('#autoBookTable').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#AutoOtherTable').hide();
                                    $('#AutoBusTable').hide();
                                    $('#AutoDanceTable').hide();
                                    $('#autoUnifromTable').show();
                                    addTableRowUniform('#autoUnifromTable', msg);
                                    $('#wait').hide();
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == "6") {
                                    $('#autocompleteTableMonth').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#AutoOtherTable').hide();
                                    $('#autoUnifromTable').hide();
                                    $('#AutoBusTable').hide();
                                    $('#AutoDanceTable').hide();
                                    $('#autoBookTable').show();
                                    addTableRowBook('#autoBookTable', msg);
                                    $('#wait').hide();
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == "7") {
                                    $('#AutoOtherTable').hide();
                                    $('#autocompleteTableMonth').hide();
                                    $('#autoBookTable').hide();
                                    $('#autoUnifromTable').hide();
                                    $('#AutoBusTable').hide();
                                    $('#AutoDanceTable').hide();
                                    $('#AutoAdditionalTable').show();
                                    addTableRowAdditional('#AutoAdditionalTable', msg);
                                    $('#wait').hide();
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == "14") {
                                    $('#autocompleteTableMonth').hide();
                                    $('#autoBookTable').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#autoUnifromTable').hide();
                                    $('#AutoBusTable').hide();
                                    $('#AutoDanceTable').hide();
                                    $('#AutoOtherTable').show();
                                    addTableRowOthers('#AutoOtherTable', msg);
                                    $('#wait').hide();
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == "11") {
                                    $('#autocompleteTableMonth').hide();
                                    $('#autoBookTable').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#autoUnifromTable').hide();
                                    $('#AutoOtherTable').hide();
                                    $('#AutoDanceTable').hide();
                                    $('#AutoBusTable').show();
                                    addTableRowBus('#AutoBusTable', msg);
                                    $('#wait').hide();
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == "10") {
                                    $('#autocompleteTableMonth').hide();
                                    $('#autoBookTable').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#autoUnifromTable').hide();
                                    $('#AutoOtherTable').hide();
                                    $('#AutoBusTable').hide();
                                    $('#AutoDanceTable').show();
                                    addTableRowDance('#AutoDanceTable', msg);
                                    $('#wait').hide();
                                }
                                else if ($('input[name="Chknewupdate"]:checked').val() == "3") {
                                    $('#autocompleteTableMonth').hide();
                                    $('#autoBookTable').hide();
                                    $('#AutoAdditionalTable').hide();
                                    $('#autoUnifromTable').hide();
                                    $('#AutoOtherTable').hide();
                                    $('#AutoDanceTable').hide();
                                    $('#AutoBusTable').hide();

                                    $('#AutoCompTable').show();
                                    addTableRowComp('#AutoCompTable', msg);
                                    $('#wait').hide();
                                }

                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                                $('#btnsubmit').attr('disabled', 'disabled');
                                $('#wait').hide();
                            }
                            else {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                //                            $('#btnaddmobile').css('display', 'inline');
                                //                            $('#btnaddemail').css('display', 'inline');
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#wait').hide();
                                    $('#ddlbatch').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function addTableRowMonth(jQtable, msg) {
            //            $('#btnaddemail').show();
            //            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var month = 0, alltuitionfee = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = 13;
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
                                tds += "<td style='width:3%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:3%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:3%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].TermFee2;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:8%;'align='right' >";
                                tds += msg.d[z].InstallmentFee;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].ExamType;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:9%;'align='left' >";
                                tds += msg.d[z].uniform;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:9%;'align='left' >";
                                tds += msg.d[z].BookName;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:12%;'align='right' >";
                                //                                month += parseFloat(msg.d[z].monthfee);
                                tds += parseInt(msg.d[z].GrandTotal) + ".00";
                                tds += "</td>";
                                break;
                        }
                    }
                    //total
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

                        case 0:
                            tds += "<td colspan='5' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 1:

                            tds += "<td align='right'>";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandMonth) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td align='right'>";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandComputer) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td align='right'>";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTermII) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td align='right'>";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandIDCard) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td align='right'>";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandExam) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td align='right'>";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandBus) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td align='right'>";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandDance) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 8:

                            tds += "<td align='right'>";
                            tds += "<b>" + (msg.d[msg.d.length - 1].TotalFee) + ".00</b>";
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
        function ShowmodaldialogueBox() {
            debugger;
            $('#wait').show();
            $.ajax({
                type: "POST",
                data: "{feetype:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                url: "PaidfeeReportOther.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    if ($('input[name="Chknewupdate"]:checked').val() == "1")
                        window.open('../Reports/ReportViewer.aspx?FileName=PaidFeesRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name="Chknewupdate"]:checked').val() == "6")
                        window.open('../Reports/ReportViewer.aspx?FileName=BookPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name="Chknewupdate"]:checked').val() == "5")
                        window.open('../Reports/ReportViewer.aspx?FileName=UniformPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name="Chknewupdate"]:checked').val() == "7")
                        window.open('../Reports/ReportViewer.aspx?FileName=AdditionalPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name="Chknewupdate"]:checked').val() == "14")
                        window.open('../Reports/ReportViewer.aspx?FileName=OtherPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name="Chknewupdate"]:checked').val() == "11")
                        window.open('../Reports/ReportViewer.aspx?FileName=BusPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name="Chknewupdate"]:checked').val() == "10")
                        window.open('../Reports/ReportViewer.aspx?FileName=DancePaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    else if ($('input[name="Chknewupdate"]:checked').val() == "3")
                        window.open('../Reports/ReportViewer.aspx?FileName=ComputerPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    
                    $('#wait').hide();
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }
        function getdeatils() {
            if ($('input[name="Chknewupdate"]:checked').val() == "1")
                window.location = 'Downloadfile.aspx/NormalExcelFilePaidFeeReg?Heading=Paid Fees Register&Name=StudentPaidFeesRegister&Type=All';
            else if ($('input[name="Chknewupdate"]:checked').val() == "6")
                window.location = 'Downloadfile.aspx?Heading=Book Paid Fee Register&Name=BookPaidFeeRegister&Type=Book';
            else if ($('input[name="Chknewupdate"]:checked').val() == "5")
                window.location = 'Downloadfile.aspx?Heading=Uniform Paid Fee Register&Name=UniformPaidFeeRegister&Type=Uniform';
            else if ($('input[name="Chknewupdate"]:checked').val() == "7")
                window.location = 'Downloadfile.aspx?Heading=Additional Paid Fee Register&Name=AdditionalPaidFeeRegister&Type=Additional';
            else if ($('input[name="Chknewupdate"]:checked').val() == "14")
                window.location = 'Downloadfile.aspx?Heading=Other Paid Fee Register&Name=OtherPaidFeeRegister&Type=Other';
            else if ($('input[name="Chknewupdate"]:checked').val() == "3")
                window.location = 'PaidfeeReportOther.aspx?Heading=Computer Paid Fee Register&Name=ComputerPaidFeeRegister&Type=Computer';

        }
        function OnRadioClick(ratio) {
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#txtapplicant')[0].value = "YYY";
            $('#btnsubmit').prop('disabled', null);
            deleteRow('autocompleteTableMonth');
            $('#autocompleteTableMonth').hide();
            if (ratio.value == 5) {
                $('#rbtmonth').prop('checked', null);
                $('#rbtadditional').prop('checked', null);
                $('#rbtbook').prop('checked', null);
                $('#rbtother').prop('checked', null);
                $('#rbtbus').prop('checked', null);
                $('#rbtdance').prop('checked', null);
                $('#rbtuniform').prop('checked', true);
                $('#ddlID').show();
                $('#typeid').show();
                getadditiontype();
            }
            else if (ratio.value == 6) {
                $('#rbtmonth').prop('checked', null);
                $('#rbtadditional').prop('checked', null);
                $('#rbtuniform').prop('checked', null);
                $('#rbtother').prop('checked', null);
                $('#rbtbus').prop('checked', null);
                $('#rbtdance').prop('checked', null);
                $('#rbtbook').prop('checked', true);
                $('#ddlID').show();
                $('#typeid').show();
                getadditiontype();
            }
            else if (ratio.value == 7) {
                $('#rbtmonth').prop('checked', null);
                $('#rbtbook').prop('checked', null);
                $('#rbtuniform').prop('checked', null);
                $('#rbtother').prop('checked', null);
                $('#rbtbus').prop('checked', null);
                $('#rbtdance').prop('checked', null);
                $('#rbtadditional').prop('checked', true);
                $('#ddlID').show();
                $('#typeid').show();
                getadditiontype();
            }
            else if (ratio.value == 14) {
                $('#rbtmonth').prop('checked', null);
                $('#rbtbook').prop('checked', null);
                $('#rbtuniform').prop('checked', null);
                $('#rbtadditional').prop('checked', null);
                $('#rbtbus').prop('checked', null);
                $('#rbtdance').prop('checked', null);
                $('#rbtother').prop('checked', true);
                $('#ddlID').show();
                $('#typeid').show();
                getadditiontype();
            }
            else if (ratio.value == 11) {
                $('#rbtmonth').prop('checked', null);
                $('#rbtbook').prop('checked', null);
                $('#rbtuniform').prop('checked', null);
                $('#rbtadditional').prop('checked', null);
                $('#rbtother').prop('checked', null);
                $('#rbtdance').prop('checked', null);
                $('#rbtbus').prop('checked', true);
                $('#ddlID').hide();
                $('#typeid').hide();
            }

            else if (ratio.value == 3) {
                debugger;
                $('#rbtmonth').prop('checked', null);
                $('#rbtbook').prop('checked', null);
                $('#rbtuniform').prop('checked', null);
                $('#rbtadditional').prop('checked', null);
                $('#rbtother').prop('checked', null);
                $('#rbtdance').prop('checked', null);
                $('#rbtbus').prop('checked', null);
                $('#rbtcomp').prop('checked', true);
                $('#ddlID').hide();
                $('#typeid').hide();
                $('#ddladditiontype').attr('disabled', 'disabled');
                //  getadditiontype();
            }

            else if (ratio.value == 10) {
                $('#rbtmonth').prop('checked', null);
                $('#rbtbook').prop('checked', null);
                $('#rbtuniform').prop('checked', null);
                $('#rbtadditional').prop('checked', null);
                $('#rbtother').prop('checked', null);
                $('#rbtbus').prop('checked', null);
                $('#rbtdance').prop('checked', true);
                $('#ddlID').show();
                $('#typeid').show();
                getadditiontype();
            }
            deleteRow('autoBookTable');
            deleteRow('autoUnifromTable');
            deleteRow('AutoAdditionalTable');
            deleteRow('AutoOtherTable');
            deleteRow('autocompleteTableMonth');
            deleteRow('AutoBusTable');
            deleteRow('AutoDanceTable');

            $('#autoBookTable').hide();
            $('#autoUnifromTable').hide();
            $('#AutoAdditionalTable').hide();
            $('#AutoOtherTable').hide();
            $('#autocompleteTableMonth').hide();
            $('#AutoBusTable').hide();
            $('#AutoDanceTable').hide();


            $('#btnaddemail').hide();
            $('#btnaddmobile').hide();
        }
        function addTableRowBook(jQtable, msg) {
            //            $('#btnaddemail').show();
            //            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var allbookfee = 0, allbookset = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = 10;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < 9; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:4%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:4%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].CreatedDate;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:13%;'align='left' >";
                                tds += msg.d[z].BookType;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:9%;'align='center' >";
                                allbookset += parseFloat(msg.d[z].NoofBookset);
                                tds += msg.d[z].NoofBookset;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:12%;'align='right' >";
                                allbookfee += parseFloat(msg.d[z].BookFee);
                                tds += parseInt(msg.d[z].BookFee) + ".00";
                                tds += "</td>";
                                break;
                        }
                    }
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
                        case 4:
                            tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%; font-weight:bold' align='center' >";
                            tds += parseInt(allbookset);
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:5%; font-weight:bold'align='right' >";
                            tds += "<b>" + parseInt(allbookfee) + ".00</b>";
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
        function addTableRowUniform(jQtable, msg) {
            //            $('#btnaddemail').show();
            //            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var alluniformfee = 0, alluniformset = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = 11;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < 10; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].CreatedDate;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].UniformTypeStr;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].size;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >"; //alluniformset
                                //                                alluniformset += parseFloat(msg.d[z].NoofUniformSet);

                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='right' >";
                                alluniformfee += parseFloat(msg.d[z].UniformFee);
                                tds += parseInt(msg.d[z].UniformFee) + ".00";
                                tds += "</td>";
                                break;
                        }
                    }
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
                        case 6:
                            tds += "<td colspan='9' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        //                        case 7:    
                        //                            tds += "<td style='width:5%; font-weight:bold'align='center' >";    
                        //                            tds += parseInt(alluniformset);    
                        //                            tds += "</td>";    
                        //                            break;    
                        case 8:
                            tds += "<td style='width:5%; font-weight:bold'align='right' >";
                            tds += parseInt(alluniformfee) + ".00";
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
        function addTableRowAdditional(jQtable, msg) {
            //            $('#btnaddemail').show();
            //            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var alladditionalfee = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = 11;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < 8; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].CreatedDate;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].AdditionalFeeTypeStr;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='right' >";
                                alladditionalfee += parseFloat(msg.d[z].AdditionalFee);
                                tds += (msg.d[z].AdditionalFee) + ".00";
                                tds += "</td>";
                                break;
                        }
                    }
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
                        case 5:
                            tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%; font-weight:bold'align='right' >";
                            tds += parseInt(alladditionalfee) + ".00";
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
        function addTableRowOthers(jQtable, msg) {
            //            $('#btnaddemail').show();
            //            $('#btnaddmobile').show();
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var allotherfee = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = 11;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < 9; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].CreatedDate;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].AdditionalFeeTypeStr;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='right' >";
                                allotherfee += parseFloat(msg.d[z].AdditionalFee);
                                tds += (msg.d[z].AdditionalFee) + ".00";
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='right' >";
                              //  allotherfee += parseFloat(msg.d[z].AdditionalFee);
                                tds += (msg.d[z].EnqDate) ;
                                tds += "</td>";
                                break;
                        }
                    }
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
                        case 5:
                            tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%; font-weight:bold'align='right' >";
                            tds += "<b>" + parseInt(allotherfee) + ".00</b>";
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
        function addTableRowBus(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var allbusfee = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    debugger;
                    var $table = $(this);
                    var n = 11;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < 9; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].BatchCode1
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Destination; 
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Date; 
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].Busfee + ".00";
                                tds += "</td>";
                                break;
                        }
                    }
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
            }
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
                        case 5:
                            tds += "<td colspan='8' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%; font-weight:bold'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTotal) + ".00</b>";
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

        function addTableRowComp(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var allbusfee = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    debugger;
                    var $table = $(this);
                    var n = 11;
                    var tds;
                    if (msg.d[z].BranchName == "True") {
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'  style='color:red;'>";
                        else
                            tds = "<tr class='even'  style='color:red;'>";
                    }
                    else {
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";
                    }
                    for (var i = 0; i < 9; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].BatchCode1;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 4:
                                if (msg.d[z].BranchName == "True") {
                                    tds += "<td style='width:20%;'align='left' >";
                                    tds += msg.d[z].Name + " (Cancelled)";
                                    tds += "</td>";
                                }
                                else {
                                    tds += "<td style='width:20%;'align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                }
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            //                            case 7:    
                            //                                tds += "<td style='width:8%;'align='right' >";    
                            //                                tds += msg.d[z].Mother_Office_Address;    
                            //                                tds += "</td>";    
                            //                                break;    
                            case 7:
                                tds += "<td style='width:8%;'align='right' >";
                                //----tds += msg.d[z].Busfee + ".00";
                                tds += msg.d[z].StuAge + ".00";
                                tds += "</td>";
                                break;

                        }
                    }
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
            }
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
                        case 5:
                            tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%; font-weight:bold'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTotal) + ".00</b>";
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


        function addTableRowDance(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var alldancefee = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    debugger;
                    var $table = $(this);
                    var n = 11;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < 8; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].BatchCode1
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].DanceType;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:20%;'align='right' >";
                                tds += msg.d[z].dancefee + ".00";
                                tds += "</td>";
                                break;

                        }
                    }
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
            }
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
                        case 5:
                            tds += "<td colspan='7' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:5%; font-weight:bold'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTotal) + ".00</b>";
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
        function getadditiontype() {
        debugger;
            $.ajax({
                type: "POST",
                data: "{type:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                url: "PaidfeeReportOther.aspx/additiontype",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                debugger;
                    if (msg.d.length > 0) {
                        $('#ddladditiontype').children('option').remove();
                      
                        $("#ddladditiontype").append('<option value="0">YYY</option>');
                        for (var i = 0; i < msg.d.length; i++) {                            
                            $('#ddladditiontype').append("<option value="+msg.d[i].ID+">" + (msg.d[i].AdditionalFeeTypeStr).toUpperCase() + "</option>")
                        }
                        
                        }
                    else {
                        jAlert('First Create Master', 'Information Message', function (r) {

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
        
    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Other >> Paid Fee Report Other </span>
    <div class="header" style="padding-left: 20%;color: FloralWhite;  height: 30px; display:none; ">
        <%-- <input type="radio" value="1" id="rbtmonth" checked="checked" class="inputRadio"
            onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;Tuition/Term-II..&nbsp;&nbsp;--%>
        <%--<input type="radio" value="2" id="rbtother" class="inputRadio" onclick="OnRadioClick(this);"
            name="Chknewupdate" />&nbsp;Book/Uniform..&nbsp;&nbsp;--%>
        <td>
            <input type="radio"  checked="checked" value="7" id="rbtadditional"  class="inputRadio" onclick="OnRadioClick(this);"
               name="Chknewupdate" />&nbsp;&nbsp; MISCELLANEOUS &nbsp;&nbsp;
        </td>
        <td>
            <input type="radio" value="3" id="rbtcomp" class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" />&nbsp;&nbsp;COMPUTER&nbsp;&nbsp;
        </td>
        <td>
            <input type="radio" value="14" id="rbtother" class="inputRadio" onclick="OnRadioClick(this);"
               checked="checked"   name="Chknewupdate" />&nbsp;&nbsp;OTHER&nbsp;&nbsp;
        </td>
        <td style="display:none;">
            <input type="radio" value="6" id="rbtbook" class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" />&nbsp;&nbsp;BOOK&nbsp;&nbsp;
        </td>
        <td style="display:none;">
            <input type="radio" value="5" id="rbtuniform" class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" />&nbsp;&nbsp;UNIFORM&nbsp;&nbsp;
        </td>
        <td style="display:none;">
            <input type="radio" value="11" id="rbtbus" class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" />&nbsp;&nbsp;BUS&nbsp;&nbsp;
        </td>
        <td style="display:none;">
            <input type="radio" value="10" id="rbtdance" class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" />&nbsp;&nbsp;DAY BOARDING&nbsp;&nbsp;
        </td>
    </div>
    <div class="form">
        <table class="data-table" style="width: 100%" id="table1">
       
       <tr>
        <td class="Label" align="right"  style="width: 25%;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 25%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 150px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td class="Label" align="right" style="width: 25%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td align="left"  style="width: 25%;">
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 150px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                </tr>





            <tr>
                <td align="right" class="Label" style="width: 25%;">
                    Section
                </td>
                <td  style="width: 25%;">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>

                 <td align="right" class="Label" style="width: 25%;">
                    Standard
                </td>
                <td  style="width: 25%;">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
       
            <tr>
                <td align="right" class="Label" style="width: 25%;">
                    Division
                </td>
                <td  style="width: 25%;">
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>

                 <td align="right" class="Label" style="width: 25%;">
                    Student Code
                </td>
                <td style="width: 25%; height: 31px;">
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="form-control input-sm" class="inputText" style="width: 140px" />
                </td>
            </tr>


            <tr style=" display:none;">
               
                <td id="txtname" align="left" colspan="2" style="height: 31px">
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 25%;" id="typeid">
                    Type
                </td>
                <td style="width:25%; height: 31px;" id="ddlID">
                    <select id="ddladditiontype" style="width: 140px;"  class="form-control input-sm">
                       
                    </select>
                </td>
              <td align="right" class="Label" style="width: 25%;">
                    Payment Mode
                </td>
                <td  style="width: 25%;">
                    <select id="ddlpaymentmode" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                          <option value="1">cash</option>
                            <option value="2">Cheque</option>
                              <option value="3">Online</option>
                                <option value="4">DD</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="fngetdata()" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="getdeatils();"
                        disabled="disabled" />
                    <input type="button" value="Clear" class="button" id="btnclear" onclick="OnRadioClick(0)" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTableMonth" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td style="width: 3%;" align="center">
                    <b>S.No</b>
                </td>
                <td style="width: 3%;" align="center">
                    <b>Code</b>
                </td>
                <td style="width: 20%;" align="center">
                    <b>Name</b>
                </td>
                <td style="width: 3%;" align="center">
                    <b>Std</b>
                </td>
                <td style="width: 3%;" align="center">
                    <b>RN</b>
                </td>
                <td style="width: 10%;" align="center">
                    <b>Tuition</b>
                </td>
                <td style="width: 10%;" align="center">
                    <b>Computer</b>
                </td>
                <td style="width: 5%;" align="center">
                    <b>Term-II</b>
                </td>
                <td style="width: 8%;" align="center">
                    <b>Installment</b>
                </td>
                <td style="width: 10%;" align="center">
                    <b>Exam</b>
                </td>
                <td style="width: 9%;" align="center">
                    <b>Bus</b>
                </td>
                <td style="width: 9%;" align="center">
                    <b>Dance</b>
                </td>
                <td style="width: 12%;" align="right">
                    <b>Total Paid</b>
                </td>
            </tr>
        </table>
        <table id="autoBookTable" class="data-table" align="center" style="width: 90%; display: none;">
            <tr>
                <td style="width: 5px;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5px;">
                    <b>Receipt</b>
                </td>
                <td style="width: 25px;">
                    <b>Name</b>
                </td>
                <td style="width: 5px;">
                    <b>Standard</b>
                </td>
                <td style="width: 5px;">
                    <b>RN</b>
                </td>
                <td style="width: 5px;">
                    <b>Date</b>
                </td>
                <td style="width: 15px;" align="center">
                    <b>Book Type</b>
                </td>
                <td style="width: 5px;" align="center">
                    <b>No. of
                        <br />
                        Book Set</b>
                </td>
                <td style="width: 5px;" align="right">
                    <b>Amount</b>
                </td>
                <%--<td style="width: 5px;">
                    Username
                </td>--%>
            </tr>
        </table>
        <table id="autoUnifromTable" class="data-table" align="center" style="width: 90%;
            display: none;">
            <tr>
                <td style="width: 5px;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5px;">
                    <b>Receipt</b>
                </td>
                <td style="width: 25px;">
                    <b>Name</b>
                </td>
                <td style="width: 5px;">
                    <b>Standard</b>
                </td>
                <td style="width: 5px;">
                    <b>RN</b>
                </td>
                <td style="width: 5px;">
                    <b>Date</b>
                </td>
                <td style="width: 50px;">
                    <b>Uniform type</b>
                </td>
                <td style="width: 5px;">
                    <b>Size</b>
                </td>
                <td style="width: 5px;">
                    <b>No. of<br />
                        Set</b>
                </td>
                <td style="width: 5px;" align="right">
                    <b>Amount</b>
                </td>
                <%--<td style="width: 5px;">
                    Username
                </td>--%>
            </tr>
        </table>
        <table id="AutoAdditionalTable" class="data-table" align="center" style="width: 90%;
            display: none;">
            <tr>
                <td style="width: 5px;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5px;">
                    <b>Receipt</b>
                </td>
                <td style="width: 25px;">
                    <b>Name</b>
                </td>
                <td style="width: 5px;">
                    <b>Standard</b>
                </td>
                <td style="width: 5px;">
                    <b>RN</b>
                </td>
                <td style="width: 5px;">
                    <b>Date</b>
                </td>
                <td style="width: 5px;">
                    <b>Additional Type</b>
                </td>
                <td style="width: 5px;" align="right">
                    <b>Amount</b>
                </td>
                <%-- <td style="width: 5px;">
                    Username
                </td>--%>
            </tr>
        </table>
        <table id="AutoOtherTable" class="data-table" align="center" style="width: 90%; display: none;">
            <tr>
                <td style="width: 5px;">
                    <b>Sr No</b>
                </td>
                <td style="width: 5px;">
                    <b>Receipt</b>
                </td>
                <td style="width: 25px;">
                    <b>Name</b>
                </td>
                <td style="width: 5px;">
                    <b>Standard</b>
                </td>
                <td style="width: 5px;">
                    <b>RN</b>
                </td>
                <td style="width: 5px;">
                    <b>Date</b>
                </td>
                <td style="width: 5px;">
                    <b>Other Type</b>
                </td>
                 
                <td style="width: 5px;" align="right">
                    <b>Amount</b>
                </td>
                <td style="width: 5px;">
                    
                    <b>Payment Mode</b>
                </td>
                <%--<td style="width: 5px;">
                    Username
                </td>--%>
            </tr>
        </table>
        <table id="AutoBusTable" class="data-table" align="center" style="width: 90%; display: none;">
            <tr>
                <td style="width: 5px;">
                    <b>Sr No</b>
                </td>
                <td style="width: 25px;">
                    <b>Name</b>
                </td>
                <td style="width: 5px;">
                    <b>Standard</b>
                </td>
                <td style="width: 5px;">
                    <b>RN</b>
                </td>
                <td style="width: 5px;">
                    <b>StudentCode</b>
                </td>
                <td style="width: 5px;">
                    <b>Source</b>
                </td>
                <td style="width: 5px;">
                    <b>Destination</b>
                </td>
                <td style="width: 5px;">
                    <b>Date</b>
                </td>
                <td style="width: 5px;" align="right">
                    <b>Bus Fees</b>
                </td>
                <%-- <td style="width: 5px;">
                    Username
                </td>--%>
            </tr>
        </table>
        <table id="AutoDanceTable" class="data-table" align="center" style="width: 90%; display: none;">
            <tr>
                <td style="width: 5px;">
                    <b>Sr No</b>
                </td>
                <td style="width: 25px;">
                    <b>Name</b>
                </td>
                <td style="width: 5px;">
                    <b>Standard</b>
                </td>
                <td style="width: 5px;">
                    <b>RN</b>
                </td>
                <td style="width: 5px;">
                    <b>StudentCode</b>
                </td>
                <td style="width: 5px;">
                    <b>Dance Type</b>
                </td>
                <td style="width: 5px;">
                    <b>Date</b>
                </td>
                <td style="width: 5px;" align="right">
                    <b>Dance Fees</b>
                </td>
                <%-- <td style="width: 5px;">
                    Username
                </td>--%>
            </tr>
        </table>

        <table id="AutoCompTable" class="data-table" align="center" style="width: 90%; display: none;">
            <tr>
                <td style="width: 5px; color:#2A11CB ;">
                    <b>Sr No</b>
                </td>
                 <td style="width: 5px; color:#2A11CB ;">
                    <b>Date</b>
                </td>
                   <td style="width: 5px; color:#2A11CB ;">
                    <b>Standard</b>
                </td>
                  <td style="width: 5px; color:#2A11CB ;">
                    <b>Roll No</b>
                </td>
                <td style="width: 25px; color:#2A11CB ;">
                    <b>Student Name</b>
                </td>
                <td style="width: 5px; color:#2A11CB ;">
                    <b>StudentCode</b>
                </td>
                 <td style="width: 5px;color:#2A11CB ;">
                    <b>Receipt_No</b>
                </td>
                <%-- <td style="width: 5px;color:#2A11CB ;">
                    <b>Month</b>
                </td>--%>
                <td style="width: 5px;color:#2A11CB ;" align="right">
                    <b>Amount</b>
                </td>
                
            </tr>
        </table>

    </div>
    <div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">
        <table style="width: 100%;">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    <input class="button" style="display: none;" id="btnaddmobile" value="SEND SMS" type="button"
                        onclick="addmobile('autocompleteTable',1);" />
                </td>
                <td>
                    &nbsp;&nbsp;
                    <input class="button" style="display: none;" id="btnaddemail" value="SEND E-MAIL"
                        type="button" onclick="addemail('autocompleteTable',1);" />
                </td>
            </tr>
        </table>
    </div>
    <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 54%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>
