<%@ Page Language="C#" AutoEventWireup="true" CodeFile="StudentDetails.aspx.cs" Inherits="RecordRetrieval_StudentDetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>JES ENGLISH SCHOOL</title>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .downloadButtonHiddent
        {
            display: none;
        }
    </style>
    <script language="javascript" type="text/javascript">

        $(document).ready(function () {
        debugger;
        $('#hdstudentcode')[0].value=<%=Session["StudentCode"]%>;
            $('#tabs li a:not(:first)').addClass('inactive');
            $('#tabs li a').click(function () {
                var t = $(this).attr('href');
                var s = $(this).attr('href');
                if ($(this).hasClass('inactive')) { //added to not animate when active
                    $('#tabs li a').addClass('inactive');
                    $(this).removeClass('inactive');
                    $('.tab-section:visible').hide();
                    $(this.hash).show();
                    $('#Message').hide();
                    $('#btnDownload').show();
                    switch (t) {                   
                        case "#personal":
                            getPersonalDetail($('#hdreceipt')[0].value);
                            break;
                        case "#fee":
                            getFeeDetails($('#hdstudentcode')[0].value, $('#hdyear')[0].value);
                            break;
                        case "#Pending":
                            getPendingFeeDetails($('#hdstudentcode')[0].value, $('#hdyear')[0].value);
                            break;
                    }
                    switch (s) {
                        case "#acadmic":
                            ViewAcadmicyeardetails($('#hdstudentcode')[0].value);
                            break;
                    }
                }
                return false;
            }); //end click         
        });
        var Type = 0;
        function getPendingFeeDetails(studentCode, AcadmicCode) {
            deleteRow('autocompletePending');
            var ReceiptNo = $("#hiddenreceipt")[0].value;
            var AcadmicCode = $("#hiddenyear")[0].value;
            $('#hdyear')[0].value = AcadmicCode;
            $.ajax({
                type: "POST",
                url: "StudentDetails.aspx/PendingFeeDetails",
                data: "{studentCode:'" + studentCode + "',ReceiptNo:'" + ReceiptNo + "',AcadmicCode:'" + AcadmicCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null && msg.d != "null") {
                        if (msg.d.length > 0) {
                            $('#btnDownload').show();
                            $('#fee').hide();
                            addTableRowPending('#autocompletePending', msg);
                            $('#Pending').show();
                            document.body.style.cursor = "default";
                        }
                    }
                    else {
                        $('#Pending').hide();
                        $('#Message').show();
                        $('#Message')[0].innerHTML = "Record not found.";
                        $('#btnDownload').hide();
                        document.body.style.cursor = "default";
                    }
                },
                error: function () {
                    $('#Pending').hide();
                    $('#Message').show();
                    $('#btnDownload').hide();
                    $('#Message')[0].innerHTML = "Record not found.";
                    document.body.style.cursor = "default";
                }
            });
        }
        function addTableRowPending(jQtable, msg) {
            $('#btnDownload').hide();
            $('#btnDownloadServer').hide();
            $('#fee').hide();
            var table = document.getElementById(jQtable.replace('#', ''));
            var Totalfee = 0;
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    debugger;
                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {

                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:21%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                if (parseInt(msg.d[z].num) == 1)
                                    tds += "<td style='width:65%;color:red;font-weight:bold;' colspan='8' align='center' >RTE";
                                else
                                    tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].uniform;
                                tds += "</td>";
                                break;
                            case 5:
                                if (parseInt(msg.d[z].num) != 1) {
                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].BookName;
                                    tds += "</td>";
                                }
                                break;
                            case 6:
                                if (parseInt(msg.d[z].num) != 1) {
                                    tds += "<td style='width:5%;'align='right' >";
                                    tds += msg.d[z].TermFee2;
                                    tds += "</td>";
                                }
                                break;
                            case 7:
                                if (parseInt(msg.d[z].num) != 1) {
                                    tds += "<td style='width:5%;'align='right' >";
                                    tds += msg.d[z].InstallmentFee;
                                    tds += "</td>";
                                }
                                break;
                            case 8:
                                if (parseInt(msg.d[z].num) != 1) {
                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].ExamType;
                                    tds += "</td>";
                                }
                                break;
                            case 9:
                                if (parseInt(msg.d[z].num) != 1) {
                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].Destination;
                                    tds += "</td>";
                                }
                                break;
                            case 10:
                                if (parseInt(msg.d[z].num) != 1) {
                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].Source;
                                    tds += "</td>";
                                }
                                break;
                            case 11:
                                if (parseInt(msg.d[z].num) != 1) {
                                    tds += "<td style='width:10%;'align='right' >";
                                    tds += msg.d[z].GrandTotal;
                                    Totalfee += msg.d[z].GrandTotal;
                                    tds += "</td>";
                                }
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
        function getFeeDetails(studentCode, AcadmicCode) {
            deleteRow('autocompleteTable');
            var ReceiptNo = $("#hiddenreceipt")[0].value;
            var AcadmicCode = $("#hiddenyear")[0].value;
            $('#hdyear')[0].value = AcadmicCode;
            $.ajax({
                type: "POST",
                url: "StudentDetails.aspx/FeeDetails",
                data: "{studentCode:'" + studentCode + "',ReceiptNo:'" + ReceiptNo + "',AcadmicCode:'" + AcadmicCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != "null") {
                            if (msg.d.length > 0) {
                                $('#btnDownload').show();
                                addTableRow('#autocompleteTable', msg);
                                //                                $('#btnautocompleteTable').show();
                                $('#btnDownloadServer').hide();
                                $('#btnDownload').hide();
                                $('#fee').show();
                                AdditionalFees();
                                document.body.style.cursor = "default";
                            }
                            else {
                                $('#fee').hide();
                                $('#Message').show();
                                $('#Message')[0].innerHTML = "Record not found.";
                                $('#btnDownload').hide();
                                document.body.style.cursor = "default";
                            }
                        }
                        else {
                            $('#fee').hide();
                            $('#Message').show();
                            $('#Message')[0].innerHTML = "Record not found.";
                            $('#btnDownload').hide();
                            document.body.style.cursor = "default";
                        }
                    }
                    else {
                        $('#fee').hide();
                        $('#Message').show();
                        $('#Message')[0].innerHTML = "Record not found.";
                        $('#btnDownload').hide();
                        document.body.style.cursor = "default";
                        //$('#btnDownload').attr('disabled', 'disabled');
                    }
                },
                error: function () {
                    $('#fee').hide();
                    $('#Message').show();
                    $('#btnDownload').hide();
                    $('#Message')[0].innerHTML = "Record not found.";
                    //$('#btnDownload').attr('disabled', 'disabled');
                    document.body.style.cursor = "default";
                }
            });
        }

        function getPersonalDetail(data) {
            ReceiptNo = $("#hiddenreceipt")[0].value;
            AcadmicCode = $("#hiddenyear")[0].value;
            $('#personal').show();
            $('#hdreceipt')[0].value = ReceiptNo;
            $('#hdyear')[0].value = AcadmicCode;
            $.ajax({
                type: "POST",
                url: "StudentDetails.aspx/PersonalDetails",
                data: "{Receipt:'" + ReceiptNo + "',AcadmicCode:'" + AcadmicCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != "null") {
                            if (msg.d.length > 0) {
                                $('#acadmic').hide();
                                $('#hdstudentcode')[0].value = msg.d[0].StudentCode;
                                $('#STD')[0].innerHTML = msg.d[0].strClass;
                                $('#roll')[0].innerHTML = msg.d[0].RollNumber;
                                $('#grno')[0].innerHTML = msg.d[0].GRNumber;
                                $('#form')[0].innerHTML = msg.d[0].FormNumber;
                                $('#name')[0].innerHTML = msg.d[0].Name;
                                $('#tdselfmobile')[0].innerHTML = msg.d[0].SelfMobile;
                                $('#tdfathername')[0].innerHTML = msg.d[0].FatherName;
                                $('#tdfathermobile')[0].innerHTML = msg.d[0].FatherMobile;
                                $('#mother')[0].innerHTML = msg.d[0].MotherName;
                                $('#tdmothermobile')[0].innerHTML = msg.d[0].MotherMobile;
                                //$('#MotherName')[0].innerHTML = msg.d[0].MotherName;
                                $('#ResAddress')[0].innerHTML = msg.d[0].LocalAddress;
                                $('#PerAddress')[0].innerHTML = msg.d[0].Address;
                                $('#gender')[0].innerHTML = msg.d[0].Gender;
                                $('#BD')[0].innerHTML = msg.d[0].BirthDate;
                                $('#BP')[0].innerHTML = msg.d[0].BirthPlace;
                                //$('#Addr')[0].innerHTML = msg.d[0].Address;
                                $('#tdyear')[0].innerHTML = msg.d[0].Acadmicyear;
                                $('#tdcaste')[0].innerHTML = msg.d[0].Caste;
                                $('#tdsubcaste')[0].innerHTML = msg.d[0].SubCaste;
                                $('#height')[0].innerHTML = msg.d[0].Height;
                                $('#weight')[0].innerHTML = msg.d[0].Weight;
                                $('#MT')[0].innerHTML = msg.d[0].MotherTongue;
                                $('#aadhar')[0].innerHTML = msg.d[0].Remark1;

                                $('#Email')[0].innerHTML = msg.d[0].Email;
                                $('#Blood')[0].innerHTML = msg.d[0].BloodGroup;
                                $('#code')[0].innerHTML = msg.d[0].StudentCode;
                                $('#date')[0].innerHTML = msg.d[0].Date;
                                $('#btnDownload').prop('disabled', null);
                                $('#btnDownload').focus();
                                document.body.style.cursor = "default";
                            }
                            else {
                                $('#personal').hide();
                                $('#Message').show();
                                $('#Message')[0].innerHTML = "Record not found.";
                                $('#btnDownload').attr('disabled', 'disabled');
                                $('#btnDownload').hide();
                                document.body.style.cursor = "default";
                            }
                        }
                        else {
                            $('#personal').hide();
                            $('#Message')[0].innerHTML = "Record not found.";
                            $('#Message').show();

                            $('#btnDownload').attr('disabled', 'disabled');
                            $('#btnDownload').hide();
                            document.body.style.cursor = "default";
                        }
                    }
                    else {
                        $('#personal').hide();
                        $('#Message').show();
                        $('#Message')[0].innerHTML = "Record not found.";
                        $('#btnDownload').attr('disabled', 'disabled');
                        $('#btnDownload').hide();
                        document.body.style.cursor = "default";
                    }
                },
                error: function () {
                    $('#personal').hide();
                    $('#Message').show();

                    $('#btnDownload').hide();
                    $('#btnDownload').attr('disabled', 'disabled');

                    document.body.style.cursor = "default";
                }
            });
        }
        function fnPersonalDetailOfStudent() {
            debugger;
            var id = $(".inactive").attr('href');
            if (id == "#fee") {
                document.body.style.cursor = "wait";
                $.ajax
            ({
                type: "POST",
                url: "StudentDetails.aspx/CreateStudentdeatilsinHtml",
                data: "{}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    debugger;
                    Type = 1;
                    getExcelFilep(0);
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                    });
                    document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
                }
            });                //                window.open("PersonalDetailsCrystalReportViewer.aspx");
            }
            else {
                $("#btnDownloadServer").click();
            }
        }
        function ViewAcadmicyeardetails(objstr) {
        debugger;
            deleteRow('autocompleteTable1');
            $('#dvheader').hide();
            $("#divdetails").hide();
            $("#family").show();
            $.ajax({
                type: "POST",
                url: "StudentDetails.aspx/ViewStudentAcadmicyeardetails",
                data: "{StudentCode:'" + objstr + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        $('#dvheader').show();

                        addTableRow1('#autocompleteTable1', msg);
                        $('#autocompleteTable').hide();
                        $('#autocompleteTable1').show();
                        document.body.style.cursor = "default";
                        
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#dvheader').hide();
                            document.body.style.cursor = "default";
                        });
                    }
                }
            });
        }
        function ShowmodaldialogueBox(cnt) {
            var AcadmicCode = $("#hiddenacadmic_" + cnt)[0].value;
            var Receipt = $("#hiddenreceipt_" + cnt)[0].value;
            var acadmic_id = $("#hdyear")[0].value;
            window.open("StudentDetails.aspx?ReceiptNo=" + Receipt + "&AccountId=" + AcadmicCode, null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

        }
        //Create table for existing index data
        function addTableRow1(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    // Number of td's in the last table row         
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
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:20%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Acadmicyear;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += "<input type='hidden' id='hiddenacadmic_" + count + "' name='Acadmic' value=" + msg.d[z].AccountId + ">";
                                tds += "<input type='hidden' id='hiddenreceipt_" + count + "' name='Receipt' value=" + msg.d[z].ReceiptNo + ">";
                                //$("#hdyear")[0].value = msg.d[z].AccountId;
                                //var data = msg.d[z].ReceiptNo + "_" + msg.d[z].AccountId;
                                // alert("DATA :::" + msg.d[z].Remark1);
                                //    tds += "<font style='font-family: Verdana; color: Blue;'><a href='#' style='color:Blue' onclick='ShowmodaldialogueBox(" +msg.d[z].ReceiptNo + ");'>View</a></font>";
                                tds += "<font style='font-family: Verdana; color: Blue;'><a href='#' style='color:Blue' onclick='ShowmodaldialogueBox(" + count + ");'>View</a></font>";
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
        function AdditionalFees(studentCode, AcadmicCode) {
            deleteRow('autocompleteTable2');
            var ReceiptNo = $("#hiddenreceipt")[0].value;
            var AcadmicCode = $("#hiddenyear")[0].value;
            $('#hdyear')[0].value = AcadmicCode;
            $.ajax({
                type: "POST",
                url: "StudentDetails.aspx/AdditionalFeeDetails",
                data: "{studentCode:'" + $('#hdstudentcode')[0].value + "',ReceiptNo:'" + ReceiptNo + "',AcadmicCode:'" + AcadmicCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != "null") {
                            if (msg.d.length > 0) {
                                $('#additional').show();
                                addTableRow2('#autocompleteTable2', msg);
                                document.body.style.cursor = "default";
                                $('#btnDownload').prop('disabled', null);
                                $('#btnDownload').focus();
                            }
                            else {
                                $('#fee').show();
                                $('#additional').hide();
                                $('#Message').show();
                                $('#Message')[0].innerHTML = "Record not found.";
                                //  $('#btnDownload').hide();
                                document.body.style.cursor = "default";
                                //$('#btnDownload').attr('disabled', 'disabled');
                            }
                        }
                        else {
                            $('#fee').hide();
                            $('#Message').show();
                            $('#Message')[0].innerHTML = "Record not found.";
                            $('#btnDownload').hide();
                            document.body.style.cursor = "default";
                            //$('#btnDownload').attr('disabled', 'disabled');
                        }
                    }
                    else {
                        $('#fee').hide();
                        $('#Message').show();
                        $('#Message')[0].innerHTML = "Record not found.";
                        $('#btnDownload').hide();
                        document.body.style.cursor = "default";
                        //$('#btnDownload').attr('disabled', 'disabled');
                    }
                },
                error: function () {
                    $('#fee').hide();
                    $('#Message').show();
                    $('#btnDownload').hide();
                    $('#Message')[0].innerHTML = "Record not found.";
                    //$('#btnDownload').attr('disabled', 'disabled');
                    document.body.style.cursor = "default";
                }
            });
        }
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='left' class='Label'>";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;' class='Label'>";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:25%;'align='left' class='Label'>";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:25%;'align='left' class='Label'>";
                                tds += msg.d[z].TotalFeeNEW == "0.0" ? "-" : msg.d[z].TotalFeeNEW;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].DiscountFee == "0.0" ? "-" : msg.d[z].DiscountFee;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].Amount == "0.0" ? "-" : msg.d[z].Amount;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].PaidFee;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                var res = msg.d[z].Category.length < 14 ? msg.d[z].Category : msg.d[z].Category.substring(0, 14);
                                if (res == "CHEQUE BOUNCED") {
                                    tds += "<p style='color:red'>" + msg.d[z].Category + "</p>";
                                }
                                else
                                    tds += msg.d[z].Category;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' class='Label'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='left' class='Label'>";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 12:
                                if (msg.d[z].Remarks.toLowerCase() == "rte")
                                    tds += "<td style='width:5%;color:red;font-weight:bold;' align='center' class='Label'>";
                                else
                                    tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:10%;'align='left' style='color:navy;' class='Label'>";
                                tds += msg.d[z].Remark1;
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:10%;'align='left' style='color:navy;' class='Label'>";
                                tds += msg.d[z].BalanceFee;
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
            var count = msg.d.length - 1;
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
                            tds += "<td colspan='8' style='font-weight:bold; font-family:verdana;font-size:14px; text-align:center;'>TOTAL FEES</td>";
                            break;

                        case 6:
                            tds += "<td style='width:2%; font-family:verdana; font-size:14px;'align='center' ><strong>";
                            tds += msg.d[count].TotalFee;
                            tds += "</strong></td>";
                            break;      
                    }
                }
                tds += '</tr>';
                //total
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
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:10%;'align='left' class='Label'>";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].GRNumber;
                                tds += "</td>";
                                break;       
                            case 3:
                                tds += "<td style='width:5%;' class='Label'>";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:25%;'align='left' class='Label'>";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;        
                            case 5:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].PaidFee;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='left' class='Label'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='left' class='Label'>";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:10%;'align='left' style='color:navy;' class='Label'>";
                                tds += msg.d[z].Remark1;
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
            var count = msg.d.length - 1;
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
                            tds += "<td colspan='5' style='font-weight:bold; font-family:verdana;font-size:14px; text-align:center;'>TOTAL FEES</td>";
                            break;

                        case 6:
                            tds += "<td style='width:2%; font-family:verdana; font-size:14px;'align='center' ><strong>";
                            tds += msg.d[count].TotalFee;
                            //tds += msg.d[msg.d.length-1].GrandTermI;
                            tds += "</strong></td>";
                            break;
                        //                    case 7:             
                        //                        tds += "<td style='width:2%;'align='center' >";             
                        //                        tds += totpendingbal;             
                        //                        //tds += msg.d[msg.d.length-1].GrandTermI;             
                        //                        tds += "</td>";             
                        //                        break;             
                    }
                }
                tds += '</tr>';
                //total
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });
        }
        function setvalfn(objstr) {
            ViewAcadmicyeardetails(objstr);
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
        function fnDownloadDetails() {
            debugger;
            document.body.style.cursor = "wait";
            $.ajax
            ({
                type: "POST",
                url: "StudentDetails.aspx/CreateStudentListinHtml",
                data: "{}",

                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    debugger;
                    Type = 2;
                    getExcelFile(0);
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                    });
                    document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
                }
            });
        }
        function getExcelFilep(FileId) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId1");
            fileName.value = 0;
            var frm = frmWindow.document.getElementById("frmFile1");
            frm.submit();
        }
        function getExcelFilep(FileId, DocName) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId1");
            var docName = frmWindow.document.getElementById("docName1");

            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);
            var frm = frmWindow.document.getElementById("frmFile1");
            frm.submit();
        }


        function getExcelFile(FileId) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            fileName.value = 0;
            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile(FileId, DocName) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");

            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);
            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }


        function getIFrameWindow() {
            debugger;
            var ifr = document.getElementById("fileFrame");
            ifr = "";
            if (!ifr) {
                createFrame();
            }
            var wnd = window.frames["fileFrame"];
            return wnd;
        }
        function createFrame() {
            debugger;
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
            debugger;
            var frameWindow = window.frames["fileFrame"];
            var content = "";
            if (Type == "2")
                content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=StudentRecordDetails.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            else if (Type == "1")
                content = "<form id='frmFile1' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=StudentPersonalDetails.html'><input type='text' id='fileId1' name='fileId1' /><input type='text' id='docName1' name='docName1' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <input type="hidden" id="hiddenreceipt" runat="server" />
    <input type="hidden" id="hiddenyear" runat="server" />
    <input id="hdreceipt" type="hidden" />
    <input id="hdyear" type="hidden" />
    <input id="hdstudentcode" type="hidden" />
    <div class="app-body" id="divdetails">
        <center>
            <ul id="tabs" style="display: none;">
                <li><a href="#personal" style="display:none;" id="personaldetails">Personal Details</a></li>
                <li><a href="#fee" style="display:none;" id="feesdetails">Fee Details </a></li>
              <li><a href="#Pending" style="display:none;" id="pendingfeedetails">Pending Fee Details</a></li>
            </ul>
            <div id="personal" class="tab-section" style="display: none;">
                <table id="Table1" class="data-table" style="width: 100%;">
                    <tr>
                        <td align="left" colspan="4" valign="middle" style="height: 5px;" class="header"
                            id="personaldetail">
                            PERSONAL DETAILS
                        </td>
                    </tr>
                     <tr>
                        <td style="width: 10%;" align="right" class="Label">
                            Student Code:
                        </td>
                        <td style="width: 20%; text-transform: capitalize" id="code" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                           Admission Date:
                        </td>
                        <td style="width: 20%;" id="date" align="left" class="Label">
                        </td>
                    </tr>
                    <tr align="center">
                        <td style="width: 10%;" align="right" class="Label">
                            STD:
                        </td>
                        <td style="width: 20%;" id="STD" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                            Roll Number:
                        </td>
                        <td style="width: 20%;" id="roll" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                            Gr No:
                        </td>
                        <td style="width: 20%;" id="grno" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                            Form Number:
                        </td>
                        <td style="width: 20%;" id="form" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                            Student Name:
                        </td>
                        <td style="width: 20%; text-transform: capitalize" id="name" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                            Self Mobile Number:
                        </td>
                        <td style="width: 20%;" id="tdselfmobile" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                            Father's Name:
                        </td>
                        <td style="width: 20%;" id="tdfathername" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                            Father Mobile Number:
                        </td>
                        <td style="width: 20%;" id="tdfathermobile" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                            Mother Name:
                        </td>
                        <td style="width: 20%;" id="mother" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                            Mother Mobile Number:
                        </td>
                        <td style="width: 20%;" id="tdmothermobile" align="left" class="Label">
                        </td>
                    </tr>
            <tr>
                <td style="width: 10%;" align="right" class="Label">
                    Residential Address:
                </td>
                <td style="width: 20%;" id="ResAddress" align="left" class="Label">
                </td>
                <td style="width: 10%;" align="right" class="Label">
                    Permanent Address:
                </td>
                <td style="width: 20%;" id="PerAddress" align="left" class="Label">
                </td>
            </tr>
            <tr>
                <td style="width: 10%;" align="right" class="Label">
                    Gender:
                </td>
                <td style="width: 20%;" id="gender" align="left" class="Label">
                </td>
                <td style="width: 10%;" align="right" class="Label">
                    Birth Date:
                </td>
                <td style="width: 20%;" id="BD" align="left" class="Label">
                </td>
            </tr>
            <tr>
                <td style="width: 10%;" align="right" class="Label">
                    Birth Place:
                </td>
                <td style="width: 20%;" id="BP" align="left" class="Label">
                </td>
                <td style="width: 10%;" align="right" class="Label">
                    Acadmic year:
                </td>
                <td style="width: 20%;" id="tdyear" align="left" class="Label">
                </td>
            </tr>
            <tr>
                <td style="width: 10%;" align="right" class="Label">
                    Caste:
                </td>
                <td style="width: 20%;" id="tdcaste" align="left" class="Label">
                </td>
                <td style="width: 10%;" align="right" class="Label">
                    Sub Caste:
                </td>
                <td style="width: 20%;" id="tdsubcaste" align="left" class="Label">
                </td>
            </tr>
            <tr>
                <td style="width: 10%;" align="right" class="Label">
                    Height:
                </td>
                <td style="width: 20%;" id="height" align="left" class="Label">
                </td>
                <td style="width: 10%;" align="right" class="Label">
                    Weight:
                </td>
                <td style="width: 20%;" id="weight" align="left" class="Label">
                </td>
            </tr>
            <tr>
                <td style="width: 10%;" align="right" class="Label">
                    Mother Tongue:
                </td>
                <td style="width: 20%;" id="MT" align="left" class="Label">
                </td>
                <td style="width: 10%;" align="right" class="Label">
                    Aadhaar Card:
                </td>
                <td style="width: 20%;" id="aadhar" align="left" class="Label">
                </td>
            </tr>
            <tr>
                <td style="width: 10%;" align="right" class="Label">
                    Email ID:
                </td>
                <td style="width: 20%;" id="Email" align="left" class="Label">
                </td>
                <td style="width: 10%;" align="right" class="Label">
                    Blood Group:
                </td>
                <td style="width: 20%;" id="Blood" align="left" class="Label">
                </td>
            </tr>
        </table>
        </div>
        </center>
    </div>
    <div id="fee" class="tab-section" style="display: none;">
        <table style="width: 100%;">
            <tr align="left">
                <td align="left" class="header">
                    Student Fee Details
                </td>
            </tr>
        </table>
        <strong>TU/CM/T-II/EX/IN = Tuition/Computer/Term-II/Exam/Installment</strong>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%;" class="Label">
                    Sr No
                </td>
                <td style="width: 5%;" class="Label">
                    Std
                </td>
                <td style="width: 5%;" class="Label">
                    Roll No
                </td>
                <td style="width: 5%;" class="Label">
                    Student Code
                </td>
                <td style="width: 25%;" class="Label">
                    Name
                </td>
                <td style="width: 10%;" class="Label">
                    Total Yearly Amount
                </td>
                <td style="width: 10%;" class="Label">
                    Discount Amount
                </td>
                <td style="width: 10%;" class="Label">
                    Total Amount
                </td>
                <td style="width: 10%;" class="Label">
                    Received Amount
                </td>
                <td style="width: 10%;" class="Label">
                    Payment Mode
                </td>
                <td style="width: 5%;" class="Label">
                    Date
                </td>
                <td style="width: 15%;" class="Label">
                    Receipt No
                </td>
                <td style="width: 5%;" class="Label">
                    Type
                </td>
                <td style="width: 5%;" class="Label">
                    Month
                </td>
                <td style="width: 5%;" class="Label">
                    Balance
                </td>
            </tr>
        </table>
        <table>
            <tr>
                <td>
                    <input class="button" id="btnautocompleteTable" value="DownLoad File" type="button"
                        onclick="fnDownloadDetails()" />
                </td>
            </tr>
        </table>
    </div>
    <div id="Message" class="header" style="display: none;">
        Record not Found
    </div>
    <div id="additional" class="tab-section" style="display: none;">
        <table style="width: 100%;">
            <tr align="left">
                <td align="left" class="header">
                    Additional Fee Details
                </td>
            </tr>
        </table>
        <table id="autocompleteTable2" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%;" class="Label">
                    Sr No
                </td>
                <td style="width: 5%;" class="Label">
                    Std
                </td>
                <td style="width: 5%;" class="Label">
                    Roll No
                </td>
                <td style="width: 5%;" class="Label">
                    Student Code
                </td>
                <td style="width: 25%;" class="Label">
                    Name
                </td>
                <td style="width: 10%;" class="Label">
                    Received Amount
                </td>
                <td style="width: 5%;" class="Label">
                    Date
                </td>
                <td style="width: 15%;" class="Label">
                    Receipt No
                </td>
                <td style="width: 5%;" class="Label">
                    Type
                </td>
            </tr>
        </table>
    </div>
    <div id="Pending" class="tab-section" style="display: none;">
        <table style="width: 100%;">
            <tr align="left">
                <td align="left" class="header">
                    Student Fee Details
                </td>
            </tr>
        </table>
        <table id="autocompletePending" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 19%;">
                    <b>Name</b>
                </td>
                <td style="width: 5%;">
                    <b>RN</b>
                </td>
                <td style="width: 5%;">
                    <b>Std</b>
                </td>
                <td style="width: 10%;">
                    <b>Tuition</b>
                </td>
                <td style="width: 10%;">
                    <b>Computer</b>
                </td>
                <td style="width: 5%;">
                    <b>Term II</b>
                </td>
                <td style="width: 5%;">
                    <b>Installment</b>
                </td>
                <td style="width: 10%;">
                    <b>Exam</b>
                </td>
                <td style="width: 10%;">
                    <b>Bus</b>
                </td>
                <td style="width: 10%;">
                    <b>Dance</b>
                </td>
                <td style="width: 10%;">
                    <b>Total Pending</b>
                </td>
            </tr>
        </table>
    </div>
    <asp:Button ID="btnDownloadServer" CssClass="downloadButtonHiddent" OnClick="Button1_Click"
        runat="server" Text="Button" />
    <input class="button" id="btnDownload" value="DownLoad File" type="button" onclick="fnPersonalDetailOfStudent()" style="display:none;" />
    <div id="acadmic" class="data-table">
        <table style="width: 100%; display:none;">
            <tr align="left">
                <td align="left" class="header">
                    Student Details
                </td>
            </tr>
        </table>
        <table id="autocompleteTable1" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%;" class="Label">
                    Sr No
                </td>
                <td style="width: 5%;" class="Label">
                    Student Code
                </td>
                <td style="width: 25%;" class="Label">
                    Name
                </td>
                <td style="width: 15%;" class="Label">
                    Acadmic Year
                </td>
            </tr>
        </table>
    </div>
    </form>
</body>
</html>
