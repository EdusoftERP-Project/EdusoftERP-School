<%@ Page Language="C#" AutoEventWireup="true" CodeFile="StudentDetails.aspx.cs" Inherits="RecordRetrieval_StudentDetails" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
   


  <link rel="stylesheet" href="css/bootstrap.min.css" />
    <script type="text/javascript" src="Javascript/jquery-1.7.1.min.js"></script>
    <script type="text/javascript" src="Javascript/jquery.alerts.js"></script>
    <link rel="stylesheet" type="text/css" href="App_Themes/jquery.alerts.css" />
    <link href="bower_components/style.css" rel="stylesheet" type="text/css" />
     <link rel="stylesheet" href="css/font-awesome.min.css">
    <script src="Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <style type="text/css">
        .downloadButtonHiddent
        {
            display: none;
        }
    </style>
    <script language="javascript" type="text/javascript">

        $(document).ready(function () {
            debugger;
            $("#btnsubmit").show();
            $("#btnautocompleteTable").hide();
            $("#btnDownload").hide();
           $("#imgt").hide();
           $("#outerDiv").hide();
           $("#outerDiv").hide();
           $('#trremarks').hide()
            
            $("#closeOuterDiv").click(function () {
                $("#outerDiv").hide();
            });
      
            $("#img1").click(function () {
                debugger;
                $("#outerDiv").show();
                $("#InnerImageDiv").css('background-image', 'url("' + $("#img1").attr("src") + '")');
                $("#InnerImageDiv").css({ "width": "250px", "height": "250px" });
                $("#InnerImageDiv").css("background-repeat", "no-repeat");
                $("#InnerImageDiv").show();
                $("#InnerAdmissionForm").hide();
                $("#InnerLeavingCertificate").hide();
                $("#InnerBirthCertificate").hide();
                $("#InnerImageDiv").css("background-size", "100%");
            });

            $("#img2").click(function () {
                debugger;
                $("#outerDiv").show();
                $("#InnerAdmissionForm").css('background-image', 'url("' + $("#img2").attr("src") + '")');
                $("#InnerAdmissionForm").css({ "width": "80%", "height": "1500px" });
                $("#InnerAdmissionForm").css("background-repeat", "no-repeat");
                $("#InnerImageDiv").hide();
                $("#InnerAdmissionForm").show();
                $("#InnerLeavingCertificate").hide();
                $("#InnerBirthCertificate").hide();
                $("#InnerAdmissionForm").css("background-size", "100%");
                //                $("#outerDiv").css("width", $("#InnerAdmissionForm").attr("width"));
            });

            $("#img3").click(function () {
                debugger;
                $("#outerDiv").show();
                $("#InnerLeavingCertificate").css('background-image', 'url("' + $("#img3").attr("src") + '")');
                $("#InnerLeavingCertificate").css({ "width": "250px", "height": "250px" });
                $("#InnerLeavingCertificate").css("background-repeat", "no-repeat");
                $("#InnerImageDiv").hide();
                $("#InnerAdmissionForm").hide();
                $("#InnerLeavingCertificate").show();
                $("#InnerBirthCertificate").hide();
            });

            $("#img4").click(function () {
                debugger;
                $("#outerDiv").show();
                $("#InnerBirthCertificate").css('background-image', 'url("' + $("#img4").attr("src") + '")');
                $("#InnerBirthCertificate").css({ "width": "250px", "height": "250px" });
                $("#InnerBirthCertificate").css("background-repeat", "no-repeat");
                $("#InnerImageDiv").hide();
                $("#InnerAdmissionForm").hide();
                $("#InnerLeavingCertificate").hide();
                $("#InnerBirthCertificate").show();
            });

            $("#outerDiv").click(function () {
                $("#outerDiv").hide();
            });

            $('#tabs li a:not(:first)').addClass('inactive');
            $('#tabs li a').click(function () {
                debugger;
                var t = $(this).attr('href');
                var s = $(this).attr('href');
                if ($(this).hasClass('inactive')) {
                    debugger; //added to not animate when active
                    $('#tabs li a').addClass('inactive');
                    $(this).removeClass('inactive');
                    $('.tab-section:visible').hide();
                    $(this.hash).show();
                    $('#trremarks').hide()
                    $('#Message').hide();
                    $('#btnDownload').hide();
                    switch (t) {

                        case "#personal":
                            $('#imgt').show();
                            getPersonalDetail($('#hdreceipt')[0].value);
                            //$('#imgt').show();
                            $('#imgt').hide();
                            $('#Attendencepresentt').hide();  
                            $('#AttendenceAbsenttt').hide();
                            $('#AttendenceTotal').hide();
                            $('#trremarks').hide()
                            break;
                        case "#fee":
                            getFeeDetails($('#hdstudentcode')[0].value, $('#hdyear')[0].value);
                            $('#imgt').hide();
                            $('#Attendencepresentt').hide();
                            $('#AttendenceAbsenttt').hide();
                            $('#AttendenceTotal').hide();
                            $('#trremarks').hide()
                            break;
                        case "#Pending":
                            getPendingFeeDetails($('#hdstudentcode')[0].value, $('#hdyear')[0].value);
                            $('#imgt').hide();
                            $('#Attendencepresentt').hide();
                            $('#AttendenceAbsenttt').hide();
                            $('#AttendenceTotal').hide();
                            $('#trremarks').hide()
                            break;
                        case "#Attendence":
                            AllPresent($('#hdstudentcode')[0].value, $('#hdyear')[0].value);
                            $('#imgt').hide();
                            $('#trremarks').hide()
                            break;
                        case "#PersonalRemaks":
                            PersonalRemarks($('#hdstudentcode')[0].value, $('#hdyear')[0].value);
                            $('#imgt').hide();
                            $('#Attendencepresentt').hide();
                            $('#AttendenceAbsenttt').hide();
                            $('#AttendenceTotal').hide();
                            $('#trremarks').hide()
                            break;
                        case "#GradeCard":
                            fngetsem_($('#hdstudentcode')[0].value, $('#hdyear')[0].value);
                            $('#imgt').hide();
                            $('#Attendencepresentt').hide();
                            $('#AttendenceAbsenttt').hide();
                            $('#AttendenceTotal').hide();
                            $('#trremarks').hide()
                            break;

                        case "#PrintDocuments":
                            Getprint($('#hdstudentcode')[0].value, $('#hdyear')[0].value);
                            // GetPrintDocuments($('#hdstudentcode')[0].value, $('#hdyear')[0].value);
                            $('#imgt').hide();
                            $('#Attendencepresentt').hide();
                            $('#AttendenceAbsenttt').hide();
                            $('#AttendenceTotal').hide();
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
            debugger;
            deleteRow('autocompletePending');
            deleteRow('autocompletePendingbusdance');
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
                            $('#btnDownload').hide();
                            $('#fee').hide();
                            addTableRowPending('#autocompletePending', msg);
                            addTableRowPendingbusdance('#autocompletePendingbusdance', msg);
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
            debugger;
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

                    for (var i = 0; i < n; i++) {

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
                                    tds += msg.d[z].TermFee1.toFixed(2);
                                    tds += "</td>";
                                }
                                break;
                            case 7:
                                if (parseInt(msg.d[z].num) != 1) {
                                    tds += "<td style='width:5%;'align='right' >";
                                    tds += msg.d[z].TermFee2.toFixed(2);
                                    tds += "</td>";
                                }
                                break;
                            case 8:

                                if (parseInt(msg.d[z].num) != 1) {
                                    tds += "<td style='width:5%;'align='right' >";
                                    tds += msg.d[z].InstallmentFee.toFixed(2);
                                    tds += "</td>";
                                }
                                break;
                            case 9:
                                if (parseInt(msg.d[z].num) != 1) {
                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].ExamType;
                                    tds += "</td>";
                                }
                                break;
                            //                            case 10:   
                            //                                if (parseInt(msg.d[z].num) != 1) {   
                            //                                    tds += "<td style='width:10%;'align='left' >";   
                            //                                    tds += msg.d[z].Destination;   
                            //                                    tds += "</td>";   
                            //                                }   
                            //                                break;   
                            //                            case 11:   
                            //                                if (parseInt(msg.d[z].num) != 1) {   
                            //                                    tds += "<td style='width:10%;'align='left' >";   
                            //                                    tds += msg.d[z].Source;   
                            //                                    tds += "</td>";   
                            //                                }   
                            //                                break;   
                            case 10:
                                if (parseInt(msg.d[z].num) != 1) {
                                    tds += "<td style='width:10%;'align='right' >";
                                    tds += msg.d[z].GrandTotal.toFixed(2);
                                    Totalfee += msg.d[z].GrandTotal;
                                    tds += "</td>";
                                }
                                break;
                            //case 11:
                            //                                    if (parseInt(msg.d[z].num) != 1) {   
                            //                                        tds += "<td style='width:10%;'align='left' >";   
                            //                                        tds += msg.d[z].Source;   
                            //                                        tds += "</td>";   
                            //                                    }   
                            //                                    break; 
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

        function addTableRowPendingbusdance(jQtable, msg) {
            debugger;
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

                    for (var i = 0; i < n; i++) {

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
                                if (parseInt(msg.d[z].num) != 1) {
                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].Destination;
                                    tds += "</td>";
                                }
                                break;
                            case 5:
                                if (parseInt(msg.d[z].num) != 1) {
                                    tds += "<td style='width:10%;'align='left' >";
                                    tds += msg.d[z].Source;
                                    tds += "</td>";
                                }
                                break;
                            case 6:
                                if (parseInt(msg.d[z].num) != 1) {
                                    tds += "<td style='width:10%;'align='right' >";
                                    tds += msg.d[z]._StuSchool;
                                    tds += "</td>";
                                }
                                break;
                            case 7:
                                if (parseInt(msg.d[z].num) != 1) {
                                    tds += "<td style='width:10%;'align='right' >";
                                    tds += msg.d[z].GrandBalance;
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
                                $('#btnDownload').hide();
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
                        debugger;
                        if (msg.d != "null") {
                            debugger;
                            if (msg.d.length > 0) {
                                debugger;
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
                                $('#Td1')[0].innerHTML = msg.d[0].Uid;
                                $('#Td2')[0].innerHTML = msg.d[0].HandicapId;
                                $('#date')[0].innerHTML = msg.d[0].Date;


                                $('#userida')[0].innerHTML = msg.d[0].StudentCode;
                                $('#passd')[0].innerHTML = msg.d[0].LeaveReason;

                                $('#tdapaar')[0].innerHTML = msg.d[0].apaarID;
                                $('#tdpen')[0].innerHTML = msg.d[0].pen;

                                $('#btnDownload').prop('disabled', null);
                                $('#btnDownload').hide();
                                document.body.style.cursor = "default";


//                                $("#imgt").show();


//                                if (msg.d[0].Imagepath !== "" && msg.d[0].Imagepath != null && msg.d[0].Imagepath != "NULL") {
//                                    $('#img1')[0].src = msg.d[0].Imagepath;
//                                }

//                                if (msg.d[0].AC != "" && msg.d[0].AC != null && msg.d[0].AC != "NULL") {
//                                    $('#img2')[0].src = msg.d[0].AC;
//                                }

//                                if (msg.d[0].Author != "" && msg.d[0].Author != null && msg.d[0].Author != "NULL") {
//                                    $('#img3')[0].src = msg.d[0].Author;
//                                }

//                                if (msg.d[0].ATD != "" && msg.d[0].ATD != null && msg.d[0].ATD != "NULL") {
//                                    $('#img4')[0].src = msg.d[0].ATD;
//                                }

//                                if (msg.d[0].ISBN !== "" && msg.d[0].ISBN != null && msg.d[0].ISBN != "NULL") {
//                                    $('#img5')[0].src = msg.d[0].ISBN;
//                                }
//                                if (msg.d[0].institute !== "" && msg.d[0].institute != null && msg.d[0].institute != "NULL") {
//                                    $('#img6')[0].src = msg.d[0].institute;
//                                }
//                                if (msg.d[0].institute !== "" && msg.d[0].institute != null && msg.d[0].institute != "NULL") {
//                                    $('#img7')[0].src = msg.d[0].EmailAddress;
//                                }
//                                if (msg.d[0].institute !== "" && msg.d[0].institute != null && msg.d[0].institute != "NULL") {
//                                    $('#img8')[0].src = msg.d[0]._StuAddress;
//                                }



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
            });
                //                window.open("PersonalDetailsCrystalReportViewer.aspx");
            }
            else {
                $("#btnDownloadServer").click();
            }

        }
        function ViewAcadmicyeardetails(objstr) {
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
            window.open("../Retrieval/StudentDetails?ReceiptNo=" + Receipt + "&AccountId=" + AcadmicCode);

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
                                tds += "<font style='font-family: Book Antiqua; color: Blue;'><a href='#' style='color:Blue' onclick='ShowmodaldialogueBox(" + count + ");'>View</a></font>";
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
                                $('#btnDownload').hide();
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
                                tds += "<td style='width:25%;'align='right' class='Label'>";
                                tds += msg.d[z].TotalFeeNEW.toFixed(2) == "0.00" ? "-" : msg.d[z].TotalFeeNEW.toFixed(2);
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='right' class='Label'>";
                                tds += msg.d[z].DiscountFee.toFixed(2) == "0.00" ? "-" : msg.d[z].DiscountFee.toFixed(2);
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='right' class='Label'>";
                                tds += msg.d[z].Amount.toFixed(2) == "0.00" ? "-" : msg.d[z].Amount.toFixed(2);
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='right' class='Label'>";
                                tds += msg.d[z].PaidFee.toFixed(2);
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='right' class='Label'>";
                                tds += msg.d[z].LateFee.toFixed(2) == "0.00" ? "-" : msg.d[z].LateFee.toFixed(2); ;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='right' class='Label'>";
                                tds += msg.d[z].City;

                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='center' class='Label'>";
                                var res = msg.d[z].Category.length < 14 ? msg.d[z].Category : msg.d[z].Category.substring(0, 14);
                                if (res == "CHEQUE BOUNCED") {
                                    tds += "<p style='color:red'>" + msg.d[z].Category + "</p>";
                                }
                                else
                                    tds += msg.d[z].Category;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='left' class='Label'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='left' class='Label'>";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 14:
                                if (msg.d[z].Remarks.toLowerCase() == "rte")
                                    tds += "<td style='width:5%;color:red;font-weight:bold;' align='center' class='Label'>";
                                else
                                    tds += "<td style='width:5%;'align='center' class='Label'>";
                                tds += msg.d[z].Remarks;
                                tds += "</td>";
                                break;
                            case 15:
                                tds += "<td style='width:10%;'align='left' style='color:navy;' class='Label'>";
                                tds += msg.d[z].Remark1;
                                tds += "</td>";
                                break;
                            case 16:
                                debugger;                             
                                if (msg.d[z].PaidFee.toFixed(2) != "0.00") {
                                    tds += "<td style='background-color:yellowgreen; width:5%;' align='center'>";
                                    tds += "<a href='#' id=moti onclick=getReceipt(" + msg.d[z].ReceiptNo + ",'"+ msg.d[z].Remarks + "') class='btn btn-primary hidden-print'><span class='glyphicon glyphicon-print' aria-hidden='true'></span><b>Receipt</b></a>"
                                }
                                else {
                                    tds += "<td align='center'>";
                                    tds += "<font style='font-family: Verdana; color: Blue;'></font>";
                                }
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
                            tds += "<td colspan='8' style='font-weight:bold; font-family:Book Antiqua;font-size:14px; text-align:center;'>TOTAL FEES</td>";
                            break;

                        case 6:
                            tds += "<td style='width:2%; font-family:Book Antiqua; font-size:14px;'align='right' ><strong>";
                            tds += msg.d[count].TotalFee.toFixed(2);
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
        function getReceipt(moti,abc) {
            $.ajax({
                type: "POST",
                url: "StudentDetails.aspx/ViewFile",
                data: "{ReceiptNo:'" + moti + "',moti:'" + abc + "',Year:'" + $('#hdyear')[0].value +"'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../Retrieval/ReceiptViewer.aspx?FileName=otherfeereceipt.txt', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');                    
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');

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
                                tds += "<td style='width:5%;'align='right' class='Label'>";
                                tds += msg.d[z].PaidFee.toFixed(2);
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
//                            case 10:
//                                tds += "<td style='width:10%;'align='left' style='color:navy;' class='Label'>";
//                                tds += msg.d[z].Remark1;
//                                tds += "</td>";
//                                break;                            
                            case 10:
                                debugger;
                                if (msg.d[z].PaidFee.toFixed(2) != "0.00") {
                                    tds += "<td style='background-color:yellowgreen; width:5%;' align='center'>";
                                    tds += "<a href='#' id=moti onclick=getReceiptmis(" + msg.d[z].ReceiptNo + ",'" + msg.d[z].Remarks + "') class='btn btn-primary hidden-print'><span class='glyphicon glyphicon-print' aria-hidden='true'></span><b>Receipt</b></a>"
                                }
                                else {
                                    tds += "<td align='center'>";
                                    tds += "<font style='font-family: Verdana; color: Blue;'></font>";
                                }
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
                            tds += "<td colspan='5' style='font-weight:bold; font-family:Book Antiqua;font-size:14px; text-align:center;'>TOTAL FEES</td>";
                            break;

                        case 6:
                            tds += "<td style='width:2%; font-family:Book Antiqua; font-size:14px;'align='right' ><strong>";
                            tds += msg.d[count].TotalFee.toFixed(2);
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
        function getReceiptmis(moti, abc) {
            $.ajax({
                type: "POST",
                url: "StudentDetails.aspx/ViewFile1",
                data: "{ReceiptNo:'" + moti + "',moti:'" + abc + "',Year:'" + $('#hdyear')[0].value+"'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../Retrieval/ReceiptViewer.aspx?FileName=FeeReceipt.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');                    
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');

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

            document.body.style.cursor = "wait";

            $.ajax
            ({
                type: "POST",
                url: "StudentDetails.aspx/CreateStudentListinHtml",
                data: "{}",

                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {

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

            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId1");
            fileName.value = 0;
            var frm = frmWindow.document.getElementById("frmFile1");
            frm.submit();
        }
        function getExcelFilep(FileId, DocName) {

            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId1");
            var docName = frmWindow.document.getElementById("docName1");

            fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);
            var frm = frmWindow.document.getElementById("frmFile1");
            frm.submit();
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
            ifr = "";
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
            var content = "";
            if (Type == "2")
                content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=StudentRecordDetails.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            else if (Type == "1")
                content = "<form id='frmFile1' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=StudentPersonalDetails.html'><input type='text' id='fileId1' name='fileId1' /><input type='text' id='docName1' name='docName1' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }

        //----------------------- Attendence ----------------------------

        function AllPresent(studentCode, AcadmicCode) {
            debugger;
            deleteRow('autocompleteTable');
            var AcadmicCode = $("#hiddenyear")[0].value;
            $('#hdyear')[0].value = AcadmicCode;

            $.ajax({
                type: "POST",
                data: "{studentCode:'" + studentCode + "',AcadmicCode:'" + AcadmicCode + "'}",
                url: "StudentDetails.aspx/AllAttendence",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        Assignattendence(msg);
                        //  addTableRow('#Attendencedetails', msg);
                    }
                },
                error: function (msg) {
                    alert('Error Occured');
                    //  $('#Attendencedetails').hide();
                }
            });
        }

        function Assignattendence(msg) {
            debugger;
            $('#TJan').html(JSON.parse(msg.d)[0].Total);
            $('#PJan').html(JSON.parse(msg.d)[0].Present);
            $('#AJan').html(JSON.parse(msg.d)[0].Absent);
            var AvgJan = 0;
            if (JSON.parse(msg.d)[0].Total != 0) {
                AvgJan = Math.round(parseFloat(JSON.parse(msg.d)[0].Present / JSON.parse(msg.d)[0].Total) * 100)
            }
            $('#AvgJan').html(AvgJan + '%');
            //$('#AvgJan').html(JSON.parse(msg.d)[0].Absent);

            $('#TFeb').html(JSON.parse(msg.d)[1].Total);
            $('#PFeb').html(JSON.parse(msg.d)[1].Present);
            $('#AFeb').html(JSON.parse(msg.d)[1].Absent);
            var AvgFeb = 0;
            if (JSON.parse(msg.d)[1].Total != 0) {
                AvgFeb = Math.round(parseFloat(JSON.parse(msg.d)[1].Present / JSON.parse(msg.d)[1].Total) * 100)
            }
            $('#AvgFeb').html(AvgFeb + '%');
            //$('#AvgFeb').html(JSON.parse(msg.d)[1].Absent);

            $('#TMar').html(JSON.parse(msg.d)[2].Total);
            $('#PMar').html(JSON.parse(msg.d)[2].Present);
            $('#AMar').html(JSON.parse(msg.d)[2].Absent);
            var AvgMar = 0;
            if (JSON.parse(msg.d)[2].Total != 0) {
                AvgMar = Math.round(parseFloat(JSON.parse(msg.d)[2].Present / JSON.parse(msg.d)[2].Total) * 100)
            }
            $('#AvgMar').html(AvgMar + '%');
            //$('#AvgMar').html(JSON.parse(msg.d)[2].Absent);

            $('#TApri').html(JSON.parse(msg.d)[3].Total);
            $('#PApri').html(JSON.parse(msg.d)[3].Present);
            $('#AApri').html(JSON.parse(msg.d)[3].Absent);
            var AvgApr = 0;
            if (JSON.parse(msg.d)[3].Total != 0) {
                AvgApr = Math.round(parseFloat(JSON.parse(msg.d)[3].Present / JSON.parse(msg.d)[3].Total) * 100)
            }
            $('#AvgApri').html(AvgApr + '%');
            //$('#AvgApri').html(JSON.parse(msg.d)[3].Absent);

            $('#TMay').html(JSON.parse(msg.d)[4].Total);
            $('#PMay').html(JSON.parse(msg.d)[4].Present);
            $('#AMay').html(JSON.parse(msg.d)[4].Absent);
            var AvgMay = 0;
            if (JSON.parse(msg.d)[4].Total != 0) {
                AvgMay = Math.round(parseFloat(JSON.parse(msg.d)[4].Present / JSON.parse(msg.d)[4].Total) * 100)
            }
            $('#AvgMay').html(AvgMay + '%');
            //$('#AvgMay').html(JSON.parse(msg.d)[4].Absent);

            $('#TJun').html(JSON.parse(msg.d)[5].Total);
            $('#PJun').html(JSON.parse(msg.d)[5].Present);
            $('#AJun').html(JSON.parse(msg.d)[5].Absent);
            var AvgJun = 0;
            if (JSON.parse(msg.d)[5].Total != 0) {
                AvgJun = Math.round(parseFloat(JSON.parse(msg.d)[5].Present / JSON.parse(msg.d)[5].Total) * 100)
            }
            $('#AvgJun').html(AvgJun + '%');
            //$('#AvgJun').html(JSON.parse(msg.d)[5].Absent);

            $('#TJul').html(JSON.parse(msg.d)[6].Total);
            $('#PJul').html(JSON.parse(msg.d)[6].Present);
            $('#AJul').html(JSON.parse(msg.d)[6].Absent);
            var Avgjul = 0;
            if (JSON.parse(msg.d)[6].Total != 0) {
                Avgjul = Math.round(parseFloat(JSON.parse(msg.d)[6].Present / JSON.parse(msg.d)[6].Total) * 100)
            }
            $('#AvgJul').html(Avgjul + '%');
            //$('#AvgJul').html(JSON.parse(msg.d)[6].Absent);

            $('#TAug').html(JSON.parse(msg.d)[7].Total);
            $('#PAug').html(JSON.parse(msg.d)[7].Present);
            $('#AAug').html(JSON.parse(msg.d)[7].Absent);
            var AvgAug = 0;
            if (JSON.parse(msg.d)[7].Total != 0) {
                AvgAug = Math.round(parseFloat(JSON.parse(msg.d)[7].Present / JSON.parse(msg.d)[7].Total) * 100)
            }
            $('#AvgAug').html(AvgAug + '%');
            //$('#AvgAug').html(JSON.parse(msg.d)[7].Absent);

            $('#TSep').html(JSON.parse(msg.d)[8].Total);
            $('#PSep').html(JSON.parse(msg.d)[8].Present);
            $('#ASep').html(JSON.parse(msg.d)[8].Absent);
            var AvgSep = 0;
            if (JSON.parse(msg.d)[8].Total != 0) {
                AvgSep = Math.round(parseFloat(JSON.parse(msg.d)[8].Present / JSON.parse(msg.d)[8].Total) * 100)
            }
            $('#AvgSep').html(AvgSep + '%');
            //$('#AvgSep').html(JSON.parse(msg.d)[8].Absent);

            $('#TOct').html(JSON.parse(msg.d)[9].Total);
            $('#POct').html(JSON.parse(msg.d)[9].Present);
            $('#AOct').html(JSON.parse(msg.d)[9].Absent);
            var AvgOct = 0;
            if (JSON.parse(msg.d)[9].Total != 0) {
                AvgOct = Math.round(parseFloat(JSON.parse(msg.d)[9].Present / JSON.parse(msg.d)[9].Total) * 100)
            }
            $('#AvgOct').html(AvgOct + '%');


            $('#TNov').html(JSON.parse(msg.d)[10].Total);
            $('#PNov').html(JSON.parse(msg.d)[10].Present);
            $('#ANov').html(JSON.parse(msg.d)[10].Absent);
            var AvgNov = 0;
            if (JSON.parse(msg.d)[10].Total != 0) {
                AvgNov = Math.round(parseFloat(JSON.parse(msg.d)[10].Present / JSON.parse(msg.d)[10].Total) * 100)
            }
            $('#AvgNov').html(AvgNov + '%');
            //$('#AvgNov').html(JSON.parse(msg.d)[10].Absent);

            $('#TDec').html(JSON.parse(msg.d)[11].Total);
            $('#PDec').html(JSON.parse(msg.d)[11].Present);
            $('#ADec').html(JSON.parse(msg.d)[11].Absent);
            var AvgDec = 0;
            if (JSON.parse(msg.d)[11].Total != 0) {
                AvgDec = Math.round(parseFloat(JSON.parse(msg.d)[11].Present / JSON.parse(msg.d)[11].Total) * 100)
            }
            //$('#AvgDec').html(JSON.parse(msg.d)[11].Absent);
            $('#AvgDec').html(AvgDec + '%');

        }

        // ---------- Attendence Present  ---------------
        function GetRecord(control) {
            debugger;
            deleteRow('AttendencePresent');
            deleteRow('AttendenceAbsent');
            deleteRow('Attendencetotal');

            //            $('AttendencePresent').show();
            //            $('AttendenceAbsent').hide();
            //            $('Attendencetotal').hide();

            var abc = control.id;
            //var a=0 , b=0 , c=0, d=0, e=0, f=0, g=0, h=0 ,i=0 ,j=0;
            var a = 0;
            if (abc == "PJan") {
                a = 1;
            }
            else if (abc == 'PFeb') {
                a = 2;
            }
            else if (abc == 'PMar') {
                a = 3;
            }
            else if (abc == 'PApri') {
                a = 4;
            }
            else if (abc == 'PMay') {
                a = 5;
            }
            else if (abc == 'PJun') {
                a = 6;
            }
            else if (abc == 'PJul') {
                a = 7;
            }
            else if (abc == 'PAug') {
                a = 8;
            }
            else if (abc == 'PSep') {
                a = 9;
            }
            else if (abc == 'POct') {
                a = 10;
            }
            else if (abc == 'PNov') {
                a = 11;
            }
            else if (abc == 'PDec') {
                a = 12;
            }


            $.ajax({
                type: "POST",
                //  $('#hdstudentcode')[0].value, $('#hdyear')[0].value
                data: "{id:'" + a + "',studentcode:'" + $('#hdstudentcode')[0].value + "',year:'" + $('#hdyear')[0].value + "' }",
                url: "StudentDetails.aspx/getPresent",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        // deleteRow('AttendencePresent');
                        $('#AttendenceAbsent ').hide();
                        $('#Attendencetotal ').hide();

                        $('#AttendencePresent ').show();
                        addTableRowPresent('#AttendencePresent', msg);
                    }
                },
                error: function (msg) {
                    alert('Error Occured');
                    $('#AttendencePresent').hide();
                }
            });
        }

        function addTableRowPresent(jQtable, msg) {
            // deleteRow('AttendencePresent');
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                debugger;
                var count = table.rows.length;
                jQtable.each(function () {
                    debugger;
                    var $table = $(this);
                    // Number of td's in the last table row         
                    var n = $('tr:last td', this).length + 1;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";

                    for (var i = 0; i <= n; i++) {
                        //                    for (var i = 1; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += z + 1;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Name;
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
        // ---------- Attendence Present  End---------------

        // ---------- Attendence Absent  ---------------

        function GetRecord1(control) {
            debugger;
            deleteRow('AttendencePresent');
            deleteRow('AttendenceAbsent');
            deleteRow('Attendencetotal');

            //            $('AttendencePresent').hide;
            //            $('AttendenceAbsent').show;
            //            $('Attendencetotal').hide;

            var abc = control.id;
            var b = 0;
            if (abc == "AJan") {
                b = 1;
            }
            else if (abc == 'AFeb') {
                b = 2;
            }
            else if (abc == 'AMar') {
                b = 3;
            }
            else if (abc == 'AApri') {
                b = 4;
            }
            else if (abc == 'AMay') {
                b = 5;
            }
            else if (abc == 'AJun') {
                b = 6;
            }
            else if (abc == 'AJul') {
                b = 7;
            }
            else if (abc == 'AAug') {
                b = 8;
            }
            else if (abc == 'ASep') {
                b = 9;
            }
            else if (abc == 'AOct') {
                b = 10;
            }
            else if (abc == 'ANov') {
                b = 11;
            }
            else if (abc == 'ADec') {
                b = 12;
            }

            $.ajax({
                type: "POST",
                // data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',radiobtn:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                data: "{id:'" + b + "',studentcode:'" + $('#hdstudentcode')[0].value + "',year:'" + $('#hdyear')[0].value + "' }",
                url: "StudentDetails.aspx/getAbsent",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        // deleteRow('AttendenceAbsent');
                        $('#AttendencePresent').hide();
                        $('#Attendencetotal').hide();

                        $('#AttendenceAbsent').show();
                        addTableRowPresent('#AttendenceAbsent', msg);
                    }
                },
                error: function (msg) {
                    alert('Error Occured');
                    $('#AttendenceAbsent').hide();
                }
            });

            function addTableRowPresent(jQtable, msg) {
                // deleteRow('AttendenceAbsent');
                debugger;
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                for (var z = 0; z < msg.d.length; z++) {
                    debugger;
                    var count = table.rows.length;
                    jQtable.each(function () {
                        debugger;
                        var $table = $(this);
                        // Number of td's in the last table row         
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i <= n; i++) {
                            //                    for (var i = 1; i < n; i++) {
                            debugger;
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += z + 1;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].Date;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].Name;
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
        }



        // ---------- Attendence Absent  End---------------


        // ---------- Attendence Total  ---------------

        function GetRecord2(control) {
            debugger;
            deleteRow('AttendencePresent');
            deleteRow('AttendenceAbsent');
            deleteRow('Attendencetotal');

            //            $('AttendencePresent').hide();
            //            $('AttendenceAbsent').hide();
            //            $('Attendencetotal').show();

            var abc = control.id;
            var c = 0;
            if (abc == "TJan") {
                c = 1;
            }
            else if (abc == 'TFeb') {
                c = 2;
            }
            else if (abc == 'TMar') {
                c = 3;
            }
            else if (abc == 'TApri') {
                c = 4;
            }
            else if (abc == 'TMay') {
                c = 5;
            }
            else if (abc == 'TJun') {
                c = 6;
            }
            else if (abc == 'TJul') {
                c = 7;
            }
            else if (abc == 'TAug') {
                c = 8;
            }
            else if (abc == 'TSep') {
                c = 9;
            }
            else if (abc == 'TOct') {
                c = 10;
            }
            else if (abc == 'TNov') {
                c = 11;
            }
            else if (abc == 'TDec') {
                c = 12;
            }

            $.ajax({
                type: "POST",
                // data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',radiobtn:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
                data: "{id:'" + c + "',studentcode:'" + $('#hdstudentcode')[0].value + "',year:'" + $('#hdyear')[0].value + "' }",
                url: "StudentDetails.aspx/getTotalAttendence",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        //                        deleteRow('Attendencetotal');
                        $('#AttendencePresent').hide();
                        $('#AttendenceAbsent').hide();

                        $('#Attendencetotal').show();
                        addTableRowTotal('#Attendencetotal', msg);
                    }
                },
                error: function (msg) {
                    alert('Error Occured');
                    $('#Attendencetotal').hide();
                }
            });

            function addTableRowTotal(jQtable, msg) {
                // deleteRow('AttendenceAbsent');
                debugger;
                var table = document.getElementById(jQtable.replace('#', ''));
                jQtable = $(jQtable);

                for (var z = 0; z < msg.d.length; z++) {
                    debugger;
                    var count = table.rows.length;
                    jQtable.each(function () {
                        debugger;
                        var $table = $(this);
                        // Number of td's in the last table row         
                        var n = $('tr:last td', this).length + 1;
                        var tds;
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";

                        for (var i = 0; i <= n; i++) {
                            //                    for (var i = 1; i < n; i++) {
                            debugger;
                            switch (i) {
                                case 0:
                                    tds += "<td style='width:5%;'align='center'>";
                                    tds += z + 1;
                                    tds += "</td>";
                                    break;
                                case 1:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].Date;
                                    tds += "</td>";
                                    break;
                                case 2:
                                    tds += "<td style='width:5%;'align='left' >";
                                    tds += msg.d[z].Name;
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
        }



        // ---------- Attendence Total  End---------------


        //-----------------------End Attendence ----------------------------

         //-----------------------PrintDocuments ----------------------------
        function Getprint(studentCode, AcadmicCode) {
            debugger;            
            deleteRow('autoPrintDocuments');
            //  var ReceiptNo = $("#hiddenreceipt")[0].value;
            var AcadmicCode = $("#hiddenyear")[0].value;
            $('#hdyear')[0].value = AcadmicCode;


            $.ajax({
                type: "POST",
                data: "{studentCode:'" + studentCode + "',AcadmicCode:'" + AcadmicCode + "'}",
                url: "StudentDetails.aspx/getprintdocument",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        debugger;
                        addTableRowPrintDocuments('#autoPrintDocuments', msg);
                    }
                },
                error: function (msg) {
                    alert('Error Occured');
                    $('#autoPrintDocuments').hide();
                }
            });
        }


        function addTableRowPrintDocuments(jQtable, msg) {
            debugger;
            var Access = '<%= Session["Access"] %>';
            $('#btnDownloadServer').hide();
            $('#fee').hide();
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
                                tds += z + 1;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;


                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;

                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 5:
                                if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                {
                                    tds += "<td  style='background-color:#33a2ffad; width:20%;' align='center' >";
                                    tds += "<a href='#'  id=moti  onclick='printmotiBC(" + msg.d[z].StudentCode + ");'class='btn btn-primary hidden-print'><span class='glyphicon glyphicon-print' aria-hidden='true'></span><b>Bonafied Certificate</b></a>"
                                    tds += "</td>";
                                    tds += "<td style='background-color:#33a2ffad; width:20%;' align='center'>";
                                    tds += "<a href='#'  id=moti onclick='printmotiLC(" + msg.d[z].StudentCode + ");'class='btn btn-primary hidden-print'><span class='glyphicon glyphicon-print' aria-hidden='true'></span><b>Leaving Certificate</b></a>"
                                    tds += "</td>";
                                    tds += "<td style='background-color:#33a2ffad; width:20%;' align='center'>";
                                    tds += "<a href='#'  onclick='printmotiNOC(" + msg.d[z].StudentCode + ");'class='btn btn-primary hidden-print'><span class='glyphicon glyphicon-print' aria-hidden='true'></span><b> No objection Certificate</b></a>"
                                    tds += "</td>";
                                }
                                else
                                {
                                    tds += "<td  style='background-color:#33a2ffad; width:20%;' align='center' >";
                                    tds += "<a href='#'  id=moti  onclick='printmotiBC(" + msg.d[z].StudentCode + ");'class='btn btn-primary hidden-print'><span class='glyphicon glyphicon-print' aria-hidden='true'></span><b>Bonafied Certificate</b></a>"
                                    tds += "</td>";
                                    tds += "<td style='background-color:#33a2ffad; width:20%;' align='center'>";
                                    tds += "<a href='#'  id=moti onclick='printmotiLC(" + msg.d[z].StudentCode + ");'class='btn btn-primary hidden-print'><span class='glyphicon glyphicon-print' aria-hidden='true'></span><b>Leaving Certificate</b></a>"
                                    tds += "</td>";
                                    tds += "<td style='background-color:#33a2ffad; width:20%;' align='center'>";
                                    tds += "<a href='#'  onclick='printmotiNOC(" + msg.d[z].StudentCode + ");'class='btn btn-primary hidden-print'><span class='glyphicon glyphicon-print' aria-hidden='true'></span><b> No objection Certificate</b></a>"
                                    tds += "</td>";
                                }

                                break;

                            //                             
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
        //------------------------------Bonafied Certificate----------------\\
        function printmotiBC(moti) {
            $.ajax({
                type: "POST",
                data: "{student:'" + moti + "',Year:'" + AcadmicCode + "'}",
                url: "StudentDetails.aspx/getmotiBC",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        if (msg.d == "my_moti") {                           
                            printmotiBC124(moti);
                        }
                        if (msg.d == "jaishreeram") {
                            getmyheart1(moti);                           
                        }
                    }
                    else {
                        get();                  
                    }
                },
                error: function (msg) {
                }
            });
        }
        function getmyheart1(moti) {
            jConfirm('You want to take Bonafied Certificate ?', 'Alert', function (r) {
                if (r) {
                    window.location = '../Certificates/BonafiedCertificate.aspx?jaanu=' + moti;
                }
            });
        }
        function printmotiBC124(moti) {
            $.ajax({
                type: "POST",
                url: "StudentDetails.aspx/CreateBonafiedCertificateForm",
                data: "{studentcode:'" + moti + "',AcadmicCode:'" + AcadmicCode + "' }",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "Error") {
                        jAlert('something went wrong', 'Alert', function (r) {
                        });
                    }
                    {
                        window.open('../Retrieval/ReceiptViewer.aspx?FileName=BonafideCertificate.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');                      
                    }
                },
                error: function () {
                    jAlert('Sorry Technical Issue,Please inform administrator', 'Error', function (r) {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');

                    });
                }

            });

        }
        function get() {
            jAlert('😔 No Menu Access Issue,Please contact administrator 😔', 'Alert', function (r) {
            });
        }
      //------------------------------ Leaving Certificate-----------------------------\\       

        function printmotiLC(moti) {
            var Access = '<%= Session["Access"] %>';
            $.ajax({
                type: "POST",
                data: "{student:'" + moti + "',Year:'" + AcadmicCode + "'}",
                url: "StudentDetails.aspx/getmotiLC",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {
                            if (msg.d == "my_moti") {

                                window.location = '../Certificates/LeavingCertificate.aspx?moticode=' + moti;
                            }
                            if (msg.d == "jaishreeram") {

                                getmyheart(moti);
                            }
                        }
                        else {
                            get();
                        }
                    }
                    
                },
                error: function (msg) {                  
                }
            });
        }
        function getmyheart(moti) {
            jConfirm('You want to take Leaving Certificate ?', 'Alert', function (r) {
                if (r) {                    
                    window.location = '../Certificates/LeavingCertificate.aspx?jaanu=' + moti;
                }
            });
        }
      
           //------------------------------ N.O.C  Certificate-----------------------------\\       
        function printmotiNOC(moti) {
            $.ajax({
                type: "POST",
                data: "{student:'" + moti + "',Year:'" + AcadmicCode + "'}",
                url: "StudentDetails.aspx/getmotiNOC",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        if (msg.d == "my_moti") {
                            printmotiNOC124(moti); //already taken noc
                        }
                        if (msg.d == "jaishreeram") {
                            getmyheart10(moti);//new taken noc
                        }
                        //if (msg.d == "my_moti") {
                        //   
                        //    window.location = '../Certificates/NocLetter.aspx?moticode=' + moti;
                        //}
                        //if (msg.d == "jaishreeram") {
                        //    //new taken noc
                        //    getmyheart10(moti);
                        //}
                    }                    
                },
                error: function (msg) {
                }
            });
        }
        function getmyheart10(moti) {
            jConfirm('You want to take  No Objection Certificate ?', 'Alert', function (r) {
                if (r) {
                    window.location = '../Certificates/NocLetter.aspx?jaanu=' + moti;
                }
            });
        }
        
        function printmotiNOC124(studentCode) {
            debugger;
            document.body.style.cursor = "wait";
            $('#btndownload').attr('disabled', 'disabled');
            $.ajax({
                type: "POST",
                url: "StudentDetails.aspx/CreateMarksheet",
                data: "{StudentCode:'" + studentCode + "',Year:'" + AcadmicCode + "'}",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != null) {
                        if (msg.d != null && msg.d != "") {
                            debugger;
                            document.body.style.cursor = "default";
                            if (msg.d == "Success")
                            {
                                    getExcelFile143(0);                               
                            }
                            if (msg.d == "-2") {
                                jAlert('File Created.', 'Information Message', function (r) {
                                    $('#btndownload').prop('disabled', null);
                                    $('#btndownload').focus();

                                });
                            }                          
                        }
                    }
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btndownload').prop('disabled', null);
                        $('#btndownload').focus();
                    });
                }
            });
        }
        function getExcelFile143(FileId) {

            var frmWindow = getIFrameWindowNOC();
            var fileName = frmWindow.document.getElementById("fileId");

            fileName.value = 0; //encodeURI(FileId);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFile143(FileId, DocName) {
            var frmWindow = getIFrameWindowNOC();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");
            debugger; fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getIFrameWindowNOC() {
            var ifr = document.getElementById("fileFrame");
            if (!ifr) {
                createFrameNOC();
            }
            var wnd = window.frames["fileFrame"];
            return wnd;
        }
        function createFrameNOC() {
            var frame = document.createElement("iframe");
            frame.name = "fileFrame";
            frame.id = "fileFrame";

            document.body.appendChild(frame);
            generateIFrameContentNOC();
            frame.style.width = "0px";
            frame.style.height = "0px";
            frame.style.border = "0px";
        }
        function generateIFrameContentNOC() {
            var frameWindow = window.frames["fileFrame"];
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=NocLetter.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }


        //----------  Personal Remark ----------------
        function PersonalRemarks(studentCode, AcadmicCode) {
            debugger;
            deleteRow('autoPersonalRemaks');
            //  var ReceiptNo = $("#hiddenreceipt")[0].value;
            var AcadmicCode = $("#hiddenyear")[0].value;
            $('#hdyear')[0].value = AcadmicCode;


            $.ajax({
                type: "POST",
                data: "{studentCode:'" + studentCode + "',AcadmicCode:'" + AcadmicCode + "'}",
                url: "StudentDetails.aspx/getPersonalRemarks",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        addTableRowPersonalRemarks('#autoPersonalRemaks', msg);
                    }
                },
                error: function (msg) {
                    alert('Error Occured');
                    $('#autoPersonalRemaks').hide();
                }
            });
        }



        function addTableRowPersonalRemarks(jQtable, msg) {
            debugger;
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

                    for (var i = 0; i < n; i++) {

                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:6%;'align='left' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].School;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z]. Subject;
                                tds += "</td>";
                                break;

                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z]._EnqDate;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Name;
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

        //----------  Personal Remark ----------------


        //--------------grade cast start---------------

        function fnGreesheet(studentCode, AcadmicCode, semester) {
            debugger;
            $('#btnDownload').hide();
            $('#Button1').attr('disabled', 'disabled');
            $('#GradeCardTable').empty();
            var AcadmicCode = $("#hiddenyear")[0].value;
            $('#hdyear')[0].value = AcadmicCode;
            $.ajax({
                type: "POST",
                url: "StudentDetails.aspx/GetResultDetailsJunior",
                data: "{studentCode:'" + studentCode + "',AcadmicCode:'" + AcadmicCode + "',semester:'" + $('#ddlsemester option:selected').val() + "',semesterName:'" + $('#ddlsemester option:selected').text() +"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",

                success: function (msg) {
                    debugger;
                    if (msg != null) {
                        if (msg.d != null) {
                            $('#GradeCardTable').append(msg.d);
                        }
                        else {

                        }
                    }
                    else {

                    }
                },
                error: function (msg) {
                    $('#Button1').attr('disabled', 'disabled');
                    return;
                }
            });
        }
        function addTableRowgreadecard(jQtable, msg) {
            debugger;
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

                    for (var i = 0; i < n + 1; i++) {
                        switch (i) {
                            case 0:
                                tds += "<td style='width:5%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].RollNumber == msg.d[z - 1].RollNumber)
                                        tds += "";
                                    else
                                        tds += msg.d[z].RollNumber;
                                }
                                else
                                    tds += msg.d[z].RollNumber;
                                //tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].StudentCode == msg.d[z - 1].StudentCode)
                                        tds += "";
                                    else
                                        tds += msg.d[z].StudentCode;
                                }
                                else
                                    tds += msg.d[z].StudentCode;
                                //tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:20%;'align='left' >";
                                if (z > 0) {
                                    if (msg.d[z].Name == msg.d[z - 1].Name)
                                        tds += "";
                                    else
                                        tds += msg.d[z].Name;
                                }
                                else
                                    tds += msg.d[z].Name;
                                tds += "</td>";
                                break;                      
                            case 4:
                                tds += "<td style='width:5%;'align='left' >";
                                
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:15%;'align='left' >";
                                tds += msg.d[z].Title;
                                tds += "</td>";
                                break;
                            
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].DDO;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].OW;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].PE;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].AC;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].PRO;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].TOB;
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].HCW;
                                tds += "</td>";
                                break;
                            case 13:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].OTH;
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].THE;
                                tds += "</td>";
                                break;
                            case 15:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ORAL;
                                tds += "</td>";
                                break;
                            case 16:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Marks;
                                tds += "</td>";
                                break;
                            case 17:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].grades;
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



        function fnClearsubjectocde() {
            debugger;
            if ($('#ddlbatch option:selected').val() != "0")
                $('#ddlclass').focus();
            else
                $('#ddlsemester').focus();
        }


        function fndownload() {            
            getExcelFileLC(0);
        }

        function getExcelFileLC(FileId) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");

            fileName.value = 0; //encodeURI(FileId);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getExcelFileLC(FileId, DocName) {
            debugger;
            var frmWindow = getIFrameWindow();
            var fileName = frmWindow.document.getElementById("fileId");
            var docName = frmWindow.document.getElementById("docName");
            debugger; fileName.value = encodeURI(FileId);
            docName.value = encodeURI(DocName);

            var frm = frmWindow.document.getElementById("frmFile");
            frm.submit();
        }
        function getIFrameWindow() {
            var ifr = null;
            //var ifr = document.getElementById("fileFrame");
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

            var today = new Date();
            var dd = today.getDate();
            var mm = today.getMonth() + 1; //January is 0!

            var yyyy = today.getFullYear();
            if (dd < 10) {
                dd = '0' + dd;
            }
            if (mm < 10) {
                mm = '0' + mm;
            }
            var today = dd + '/' + mm + '/' + yyyy;


            //var docname = "PrimaryResult" + today;
            var docname = "PrimaryResult";

            debugger;
            var frameWindow = window.frames["fileFrame"];
            var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=" + $('#Report_card_Name').val() + ".html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";

            frameWindow.document.open();
            frameWindow.document.write(content);
            frameWindow.document.close();
        }
           
        function fngetsem_(code,year) {
            debugger;
            $.ajax({
                type: "POST",
                url: "StudentDetails.aspx/fngetsem_",
                data: "{StudentCode:'" + code + "',Year:'" + year + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlsemester').children('option').remove();
                        $("#ddlsemester").append("<option >SELECT</option>");
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlsemester").append("<option value ='" + msg.d[i].ID + "'>" + (msg.d[i].Exam).toUpperCase() + "</option>");
                        }

                    }


                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                    });
                    return;
                }
            });

        }
        //--------------grade cast end---------------

        function fnGreesheet1(studentCode, standard, Format, div) {
            debugger;
            $('#wait').show();
            var stand = "";
            var url = "";
            $('#Report_card_Name').val('Annual_Report_card');

            url = "../Examination/Annual_Report_card.aspx/GetResultDetailsPrimary";

            $.ajax({
                type: "POST",
                data: "{BatchId:'',studentCode:'" + studentCode + "',standard:'" + standard + "',division:'" + div+"',batchcode:'' , reopen:'',curdate:'',Format:'" + Format+"'}",
                url: url,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#wait').hide();
                                fndownload();
                             
                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    //disabled download button
                                    $('#btndownload').attr('disabled', 'disabled');
                                    $('#btnview').attr('disabled', 'disabled');
                                    $('#wait').hide();
                                }); return;
                            }
                        }
                        else {

                            jAlert('result not ready.', 'Information Message', function (r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                            }); return;


                        }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            //disabled download button
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            $('#wait').hide();
                        }); return;
                    }
                },
                error: function (msg) {
                    jAlert('Error while generating result.', 'Error generation', 'Error Message', function (r) {
                        //disabled download button
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                        $('#wait').hide();
                    });
                    return;
                }
            });
        }


        function fnGreesheet2(studentCode, standard, Format, div) {
            debugger;
            $('#wait').show();
            $('#Report_card_Name').val('marksheet');
            var url = "";
            url = "../Examination/ResultSecondaryX.aspx/GetResultDetailsPrimary";
            
            $.ajax({
                type: "POST",
                data: "{BatchId:'',studentCode:'" + studentCode + "',standard:'" + standard + "',division:'" + div + "',semester:'" + $('#ddlsemester option:selected').val() + "',batchcode:'',stand:1 , reopen:'',curdate:''}",
                url: url,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != null) {
                        if (msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#btndownload').prop('disabled', null);
                                $('#btnview').prop('disabled', null);
                                $('#autocompleteTable').hide();
                                $('#wait').hide();

                                jAlert('MARKSHEET GENRATED', 'Information Message', function (r) {


                                });
                                fndownload();
                                debugger;




                            }
                            else {
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    //disabled download button
                                    $('#btndownload').attr('disabled', 'disabled');
                                    $('#btnview').attr('disabled', 'disabled');
                                    $('#wait').hide();
                                }); return;
                            }
                        }
                        else {

                            jAlert('result not ready.', 'Information Message', function (r) {
                                //disabled download button
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $('#wait').hide();
                            }); return;


                        }
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            //disabled download button
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            $('#wait').hide();
                        }); return;
                    }
                },
                error: function (msg) {
                    jAlert('Error while generating result.', 'Error generation', 'Error Message', function (r) {
                        //disabled download button
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                        $('#wait').hide();
                    });
                    return;
                }
            });
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
           <input type="hidden" id="Report_card_Name" enableviewstate="true" />
    <input type="hidden" id="hiddenreceipt" runat="server" />
    <input type="hidden" id="hiddenyear" runat="server" />
    <input id="hdreceipt" type="hidden" />
    <input id="hdyear" type="hidden" />
    <input id="hdstudentcode" type="hidden" />
    <div class="app-body" id="divdetails">
        <center>
            <ul id="tabs">
                <li><a href="#personal">Personal Details</a></li>
                <li><a href="#fee">Fee Details </a></li>
                <li><a href="#Pending">Pending Fee Details</a></li>
                <%---------- NEW Attendence -------------%>
                <li><a href="#Attendence">Attendence Details</a></li>
                 <li><a href="#PersonalRemaks">Personal Remarks</a></li>
                  <li><a href="#GradeCard">Grade Card</a></li>
                 <li><a href="#PrintDocuments">Print Documents</a></li>
                <%---------- NEW Attendence -------------%>
            </ul>

<%--            PrintDocuments--%>
           <%--  <div id="PrintDocuments" class="tab-section" style="display: none;">
          <table id="autoPrintDocuments" class="data-table" style="width: 100%;">
          
          <tr>  
           <td colspan="12" style="font-weight: 700; text-align: center;background-color: LIGHTSEAGREEN;">
                    CLICK ON BUTTON TP GET THE PRINT FILE </td>
                    
                    </tr>
           
           <tr>
                <td style="width: 5%;" class="Label">
                    <b> Sr No</b>

                </td>
                 <td style="width: 7%;" class="Label">
                    <b> Student Code</b>
                </td>
              
                <td style="width: 5%;" class="Label">
                  <b> Standard/Division</b>
                </td>
               
                <td style="width: 5%;" class="Label">
                  <b> Roll No</b> 
                </td>
               
                
                <td style="width: 25%;" class="Label" align="center">
                  <b> Name</b> 
                </td>
                  <td colspan="3" align="center" style="width: 20%; font-size: 15pt;" class="Label">
                 <b>Print </b> 
                </td>
               
                </tr>
               </table>  
               

         </div>--%>
            <div id="PrintDocuments" class="tab-section" style="display: none;">
          <table id="autoPrintDocuments" class="data-table" style="width: 100%;">
              <%-- <tr>  
           <td colspan="12" style="font-weight: 700; text-align: center;background-color: LIGHTSEAGREEN;">
                    CLICK ON BUTTON TP GET THE PRINT FILE </td>
                    
                    </tr>--%>

           <tr style="background-color:LIGHTSEAGREEN;">
                         <td style="width: 5%;" class="Label">
                    <b> Sr No</b>

                </td>
                 <td style="width: 7%;" class="Label">
                    <b> Student Code</b>
                </td>
              
                <td style="width: 5%;" class="Label">
                  <b> Standard/Division</b>
                </td>
               
                <td style="width: 5%;" class="Label">
                  <b> Roll No</b> 
                </td>
               
                
                <td style="width: 25%;" class="Label" align="center">
                  <b> Name</b> 
                </td>
                  <td colspan="3" align="center" style="width: 20%; font-size: 15pt;" class="Label">
                 <b>Print </b> 
                </td>
                        
                    </tr>


          </table>
       </div>
         


            <%--personal remark--%>

                     <div id="PersonalRemaks" class="tab-section" style="display: none;">
          <table id="autoPersonalRemaks" class="data-table" style="width: 100%;">


           <tr style="background-color:#0000ff4f;">
                        <td style="width: 5%;" align="center" class="Label">
                            SrNo
                        </td>
                        <td style="width: 9%;" align="center" class="Label">
                           Date
                        </td>
                            <td style="width: 10%;" id="Td5" align="center" class="Label">
                        Day
                        </td>
                          <td style="width: 10%;" id="Td4" align="center" class="Label">
                       Subject
                        </td>
                        <td style="width: 47%;" id="Td3" align="center" class="Label">
                        Description
                        </td>
                         <td style="width: 10%;" id="login" align="center" class="Label">
                        User
                        </td>
                        
                    </tr>


          </table>
       </div>

            <%--personal remark--%>

            <%--Grade Card--%>

               
          <div id="GradeCard" class="tab-section" style="display: none;">
               


               
               <table id="GradeCardTable11" class="data-table" style="width: 100%; ">
               <tr>
                <td class="Label" align="center">
                  Semester&nbsp;&nbsp;  
                </td>
                <td colspan="" style="">
                    <select class="form-control input-sm" id="ddlsemester" style="width: 150px;" ">              
                    
                    </select>
                </td>
                </tr>
                
                 
                  <tr><td></td><td  align="left">
                   <input class="button" id="btnsubmit" value="Submit" type="button" onclick=" fnGreesheet($('#hdstudentcode')[0].value, $('#hdyear')[0].value, $('#ddlsemester option:selected').val());" />
                  </td></tr>
                </table>
               
                <table id="GradeCardTable" class="data-table" style="width: 100%;">
              
              
                </table>
                <div>
    
                 <td>  
                 <input class="btn btn-primary" id="Button1" value="DownLoad File" type="button" style="width: 10%; background-color: #3393FF;display:none;" onclick="fndownload();"/>
                 </td>
                </div>
                </div>

            <%--Grade Card--%>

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
                            Standard/Division:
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
                            <%--Self Mobile Number:--%>
                            Father Mobile Number:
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
                            <%--Father Mobile Number:--%>
                            Mother Mobile Number:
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
                            <%--Mother Mobile Number:--%>
                            Self Mobile Number:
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
                        <td style="width: 20%; text-transform:lowercase;" id="Email" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                            Blood Group:
                        </td>
                        <td style="width: 20%;" id="Blood" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                            Saral ID No:
                        </td>
                        <td style="width: 20%;" id="Td1" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                             Religion:
                        </td>
                        <td style="width: 20%;" id="Td2" align="left" class="Label">
                        </td>
                    </tr>



                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                            User Id:
                        </td>
                        <td style="width: 20%;" id="userida" align="left" class="Label">

                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                            Password:
                        </td>
                        <td style="width: 20%;" id="passd" align="left" class="Label">
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 10%;" align="right" class="Label">
                            Apaar ID:
                        </td>
                        <td style="width: 20%;" id="tdapaar" align="left" class="Label">
                        </td>
                        <td style="width: 10%;" align="right" class="Label">
                            PEN:
                        </td>
                        <td style="width: 20%;" id="tdpen" align="left" class="Label">
                        </td>
                    </tr>



                </table>
            </div>
        </center>
        <div id="imgt">
            <table border="0px" align="center">
                <tr>
                    <td>
                        <center>
                            <b>Student Photo</b></center>
                    </td>
                    <td style='width: 50px;'>
                    </td>
                    <td>
                        <center>
                            <b>Admission Form</b></center>
                    </td>
                    <td style='width: 50px;'>
                    </td>
                    <td>
                        <center>
                            <b>Leaving Certificate</b></center>
                    </td>
                    <td style='width: 50px;'>
                    </td>
                    <td>
                        <center>
                            <b>Birth Certificate</b></center>
                    </td>
                </tr>
                <tr>
                    <td>
                        <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                            alt="" id="img1" />
                    </td>
                    <td>
                    </td>
                    <td>
                        <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                            alt="" id="img2" />
                    </td>
                    <td>
                    </td>
                    <td>
                        <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                            alt="" id="img3" />
                    </td>
                    <td>
                    </td>
                    <td>
                        <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                            alt="" id="img4" />
                    </td>
                </tr>
                <br />
                <tr>
                    <td>
                        <center>
                            <b>Father Photo</b></center>
                    </td>
                    <td style='width: 50px;'>
                    </td>
                    <td>
                        <center>
                            <b>Mother Photo</b></center>
                    </td>
                    <td style='width: 50px;'>
                    </td>
                    <td>
                        <center>
                            <b>Adhar Card</b></center>
                    </td>
                    <td style='width: 50px;'>
                    </td>
                    <td>
                        <center>
                            <b>Address Proof</b></center>
                    </td>
                </tr>
                <tr>
                    <td>
                        <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                            alt="" id="img5" />
                    </td>
                    <td>
                    </td>
                    <td>
                        <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                            alt="" id="img6" />
                    </td>
                    <td>
                    </td>
                    <td>
                        <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                            alt="" id="img7" />
                    </td>
                    <td>
                    </td>
                    <td>
                        <img src="../Images/Student/NoPhoto.jpg" style="width: 200px; height: 200px; border: 1px dotted #1593c7;"
                            alt="" id="img8" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <%---------- NEW Attendence -------------%>
    
    <div id="Attendence" class="tab-section" style="display: none;">
        <table class="style1" border="1" width="100%" id="Attendencedetails">
            <tr>
                <td colspan="5" style="font-weight: 700; text-align: center">
                    ATTENDENCE DETAILS</td>
            </tr>
             <tr style="background-color:yellow">
                <td style="font-weight: 700; text-align: center">
                    Month</td>
                <td style="font-weight: 700; text-align: center">
                    Total Days</td>
                <td style="font-weight: 700; text-align: center">
                    Present</td>
                <td style="font-weight: 700; text-align: center">
                    Absent</td>
                <td style="font-weight: 700; text-align: center">
                    Average</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    June</td>
                <td style="font-weight: 700; text-align: center; " id="TJun" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="PJun" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AJun" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="AvgJun"> 
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    July</td>
                <td style="font-weight: 700; text-align: center; " id="TJul" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="PJul" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="AJul" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="AvgJul">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    August</td>
                <td style="font-weight: 700; text-align: center;" id="TAug" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="PAug" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="AAug" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="AvgAug">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    September</td>
                <td style="font-weight: 700; text-align: center;" id="TSep" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="PSep" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="ASep" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AvgSep">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    October</td>
                <td style="font-weight: 700; text-align: center; " id="TOct" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="POct" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="AOct" onclick="GetRecord1(this);"> 
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AvgOct">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    November</td>
                <td style="font-weight: 700; text-align: center;" id="TNov" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="PNov" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="ANov" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="AvgNov">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    December</td>
                <td style="font-weight: 700; text-align: center; " id="TDec" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="PDec" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="ADec" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AvgDec">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    January</td>
                <td style="font-weight: 700; text-align: center; " id="TJan" onclick="GetRecord2(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="PJan" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AJan" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AvgJan">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    Feburary</td>
                <td style="font-weight: 700; text-align: center; " id="TFeb" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="PFeb" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AFeb" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AvgFeb">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    March</td>
                <td style="font-weight: 700; text-align: center; " id="TMar" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="PMar" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AMar" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="AvgMar">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    April</td>
                <td  style="font-weight: 700; text-align: center; " id="TApri" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="PApri" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AApri" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AvgApri">
                    &nbsp;</td>
            </tr>
            <tr>
                <td style="font-weight: 700; text-align: center;background-color:#338DFF">
                    May</td>
                <td style="font-weight: 700; text-align: center; " id="TMay" onclick="GetRecord2(this);">>
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="PMay" onclick="GetRecord(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center;" id="AMay" onclick="GetRecord1(this);">
                    &nbsp;</td>
                <td style="font-weight: 700; text-align: center; " id="AvgMay">
                    &nbsp;</td>
            </tr>
        </table>
    <span style="color: red;font-size: 14pt;">&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;&emsp;  Click On The Number To View In Detail..  </span>
    </div>
    <div id="Attendencepresentt">
     <table style="width: 40%;color:Black;font-weight:bold;margin-top:50px; display:none;" class="data-table" id="AttendencePresent" align="center" border="0">  
      <tr><td colspan="3" style="width: 40%;color:Black;font-weight:bold;text-align: center;" >Present</td></tr>
      <tr>
      <td>Sr No.</td>
      <td>Date</td>
      <td>Present</td>
      </tr>
       </table>
    </div>

    <div id="AttendenceAbsenttt">
     <table style="width: 40%;color:Black;font-weight:bold;margin-top:50px; display:none;" class="data-table" id="AttendenceAbsent" align="center" border="0">  
      <tr><td colspan="3" style="width: 40%;color:Black;font-weight:bold;text-align: center;">Absent</td></tr>
      <tr>
      <td>Sr No.</td>
      <td>Date</td>
      <td>Absent</td>
      </tr>
       </table>
    </div>

    <div id="AttendenceTotal">
     <table style="width: 40%;color:Black;font-weight:bold;margin-top:50px; display:none;" class="data-table" id="Attendencetotal" align="center" border="0">  
      <tr><td colspan="3" style="width: 40%;color:Black;font-weight:bold;text-align: center;">Total Days</td></tr>
      <tr>
      <td>Sr No.</td>
      <td>Date</td>
      <td>Status</td>
      </tr>
       </table>
    </div>

    <%---------- NEW Attendence -------------%>
    <div id="fee" class="tab-section" style="display: none;">
        <table style="width: 100%;">
            <tr align="left">
                <td align="left" class="header">
                    <%--Student Fee Details--%>
                      ACADEMIC FEES DETAILS
                </td>
            </tr>
        </table>
       <%-- <strong>FEE = Tuition Fee/Computer Fee/Term-II Fee/Exam Fee/Installment Fee</strong>--%>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%;" class="Label">
                    Sr No
                </td>
                <td style="width: 5%;" class="Label">
                    Standard/Division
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
                    Concession Amount
                </td>
                <td style="width: 10%;" class="Label">
                    Total Amount
                </td>
                <td style="width: 10%;" class="Label">
                    Received Amount
                </td>
                <td style="width: 10%;" class="Label">
                    Late Fees
 <td style="width: 10%;" class="Label">
                   Cheque Bounced
                </td>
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
                 Print 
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
                    Standard/Division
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
                  <td style="width: 5%;" class="Label">
                 Print 
                </td>   
            </tr>
        </table>
    </div>
    
    <div id="Pending" class="tab-section" style="display: none;">
        <table style="width: 100%;">
            <tr align="left">
                <td align="left" class="header">

                 <%--   PrintDocuments--%>
         <%--            <tr>
                <td colspan="5" style="font-weight: 700; text-align: center">
                    ATTENDENCE DETAILS</td>
            </tr>--%>

                    <%--Student Fee Details--%>
                   PENDING OF ACADEMIC FEES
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
                <td style="width: 6%;">
                    <b>Roll No</b>
                </td>
                <td style="width: 5%;">
                    <b>Standard/Division</b>
                </td>
                <td style="width: 10%;">
                    <b>Tuition</b>
                </td>
                <td style="width: 10%;">
                    <b>Computer</b>
                </td>
                <td style="width: 7%;">
                    <b>Term I</b>
                </td>
                <td style="width: 7%;">
                    <b>Term II</b>
                </td>
                <td style="width: 5%;">
                    <b>Installment</b>
                </td>
                <td style="width: 10%;">
                    <b>Exam</b>
                </td>
                <%--<td style="width: 10%;">
                    <b>Bus</b>
                </td>
                <td style="width: 10%;">
                    <b>Day Boarding</b>
                </td>--%>
                <td style="width: 10%;">
                    <b>Total Pending</b>
                </td>
            </tr>
        </table>
        <br />
        <br />
        <table style="width: 100%;">
            <tr align="left">
                <td align="left" class="header">
                   PENDING FEES-BUS,DAYCARE,OTHER
                </td>
            </tr>
        </table>
        <table id="autocompletePendingbusdance" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 19%;">
                    <b>Student Name</b>
                </td>
                <td style="width: 6%;">
                    <b>Roll No</b>
                </td>
                <td style="width: 5%;">
                    <b>Standard/Division</b>
                </td>
                <td style="width: 12%;">
                    <b>Bus Fees</b>
                </td>
                <td style="width: 12%;">
                    <b>	Day Care Fees</b>
                </td>
               
                <td style="width: 12%;">
                    <b>Other Fees</b>
                </td>
                <td style="width: 10%;">
                    <b>	Total Pending</b>
                </td>
            </tr>
        </table>
    </div>




    <asp:Button ID="btnDownloadServer" CssClass="downloadButtonHiddent" OnClick="Button1_Click"
        runat="server" Text="Button" />
    <input class="button" id="btnDownload" value="DownLoad File" type="button" onclick="fnPersonalDetailOfStudent()" />
    <div id="acadmic" class="data-table">
        <table style="width: 100%;">
            <tr align="left">
                <td align="left" class="header">
                    Student Details
                </td>
            </tr>
        </table>
        <table id="autocompleteTable1" class="data-table" style="width: 100%;">
            <tr style=" color:Blue;">
                <td style="width: 5%;color:Blue; font-weight:bold;" class="Label">
                    Sr No
                </td>
                <td style="width: 7%;color:Blue;font-weight:bold;" class="Label">
                    Student Code
                </td>
                <td style="width: 25%;color:Blue;font-weight:bold;" class="Label">
                    Name
                </td>
                <td style="width: 15%;color:Blue;font-weight:bold;" class="Label">
                    Acadmic Year
                </td>
            </tr>
        </table>
    </div>
    </form>
    <div id="outerDiv" style="position: absolute; top: 10px; width: 100%; height: 98%;
        z-index: 1; background: rgba(0,0,0,0.5);">
        <div style="width: 50%; height: 250px; position: relative; top: 100px; margin: 0 auto;
            border: 10px ridge white;" id="InnerImageDiv">
        </div>
        <div style="width: 50%; height: 250px; position: relative; top: 100px; margin: 0 auto;
            border: 10px outset white;" id="InnerAdmissionForm">
        </div>
        <div style="width: 50%; height: 250px; position: relative; top: 100px; margin: 0 auto;
            border: 10px outset white;" id="InnerLeavingCertificate">
        </div>
        <div style="width: 50%; height: 250px; position: relative; top: 100px; margin: 0 auto;
            border: 10px outset white;" id="InnerBirthCertificate">
        </div>
    </div>
</body>
</html>

