<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StudentVerificationInDetails.aspx.cs" Inherits="OnlineAdmission_StudentVerificationInDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            box-shadow: 0 0 50px #222;
        }
        .style1
        {
            width: 15%;
        }
    </style>

    <script language="javascript" type="text/javascript">
        $(document).ready(function () {
            debugger;
            Getindexdetails();
            $('#table1').hide();
            $('#autocompleteTable').show();
            $('#Table2').hide(); 

            var $jq = jQuery.noConflict();
            $('#txtname').focus();

            $("#dateofjoining").blur(function () {
                return validateDate($("#dateofjoining")[0].value, $("#dateofjoining"));
            });

            $('#txtgprnumber').bind('keyup', function (e) {
                if (LTrim($('#txtgprnumber')[0].value) != "") {
                    if ($('#txtgprnumber')[0].value.length >= 1) {
                        fngetgrnumber();
                    }
                }

            });


            $('#txtFormNumber').bind('keyup', function (e) {
                if (LTrim($('#txtFormNumber')[0].value) != "") {
                    if ($('#txtFormNumber')[0].value.length >= 1) {
                        fngetformNumber();
                    }
                }

            });

            $('#txtname').bind('keyup', function (e) {
                debugger;
                if (($('#txtname')[0].value) != "") {
                    if ($('#txtname')[0].value.length >= 1) {
                        fngetName();
                    }
                }
            });

            $('#txtsurname').bind('keyup', function (e) {
                debugger;
                if (LTrim($('#txtsurname')[0].value) != "") {
                    if ($('#txtsurname')[0].value.length >= 1) {
                        fngetSurName($('#txtsurname'));
                    }
                }
            });

            $('#txtstudentcode').bind('keyup', function (e) {
                debugger;
                if ($('#txtstudentcode')[0].value != "") {
                    if ($('#txtstudentcode')[0].value.length >= 1) {
                        fngetStudentCode($('#txtstudentcode'));
                    }
                }
            });

            $('#txtPRN').bind('keyup', function (e) {
                if (LTrim($('#txtPRN')[0].value) != "") {
                    if ($('#txtPRN')[0].value.length >= 1) {
                        fngetPRN();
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
                        $(FieldName).focus();
                    });
                }
            }
        }

        function fngetgrnumber() {
            debugger;
            $.ajax({
                type: "POST",
                url: "StudentVerificationInDetails.aspx/getgrnumber",
                data: "{grnumber:'" + $('#txtgprnumber')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtgprnumber').autocomplete({ source: msg.d });
                },
                error: function () {
                    jAlert('Error occurred.', 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }


        function fngetformNumber() {
            debugger;
            $.ajax({
                type: "POST",
                url: "StudentVerificationInDetails.aspx/getFormNo",
                data: "{formno:'" + $('#txtFormNumber')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtFormNumber').autocomplete({ source: msg.d });
                },
                error: function () {
                    jAlert('Error occurred.', 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

        function fngetName() {
            $.ajax({
                type: "POST",
                url: "StudentVerificationInDetails.aspx/getName",
                data: "{name:'" + $('#txtname')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtname').autocomplete({ source: msg.d });
                },
                error: function () {
                    jAlert('Error occured while fetching details.', 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

        function fngetSurName() {
            debugger;
            $.ajax({
                type: "POST",
                url: "StudentVerificationInDetails.aspx/getSurName",
                data: "{surname:'" + $('#txtsurname')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtsurname').autocomplete({ source: msg.d });
                },
                error: function () {
                    jAlert('Error occured while fetching details.', 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }

        function fngetStudentCode(control) {
            debugger;
            $.ajax({
                type: "POST",
                url: "StudentVerificationInDetails.aspx/getStudentCode",
                // url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{surname:'" + $(control)[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtstudentcode').autocomplete({ source: msg.d });
                },
                error: function () {
                    jAlert('Error occurred.', 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
        function fngetPRN() {
            debugger;
            $.ajax({
                type: "POST",
                url: "StudentVerificationInDetails.aspx/getPRN",
                data: "{PRN_Numbers:'" + $('#txtPRN')[0].value + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtPRN').autocomplete({ source: msg.d });
                },
                error: function () {
                    jAlert('Error occurred.', 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
        function fnrequiredvalue() {
            debugger;
            var studentname = $('#txtname')[0].value;

            var student = $('#txtstudentcode')[0].value;
            var PRN = $('#txtPRN')[0].value;

            var GR = $('#txtgprnumber')[0].value;

            if (studentname == "" && student == "" && PRN == "" && GR == "") {
                jAlert('Please enter search value.', 'Information Message', function (r) {
                    $('#txtgprnumber').focus();
                });
                return;
            }
            else {
                Getindexdetails();
            }
        }

        function Getindexdetails() {
            debugger;
            //deleteRow('autocompleteTable');
            $('#dvheader').hide();
            $.ajax({
                type: "POST",
                url: "StudentVerificationInDetails.aspx/Getsearchdetails",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#dvheader').show();
                        //addTableRow('#autocompleteTable', msg);
                        displayPersonal(msg);
                        $('#autocompleteTable').show();
                        $('#Table2').show();
                        $('#btndownload').prop('disabled', null);
                        $('#btndownload').focus()
                        document.body.style.cursor = "default";
                    }
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#txtgprnumber').focus();
                            $('#dvheader').hide();
                            $('#btndownload').attr('disabled', 'disabled');
                            document.body.style.cursor = "default";
                        });
                    }
                }
            });
        }

        function displayPersonal(msg) {
            debugger;
            $('#tdadmissionno')[0].innerHTML = "OA" + msg.d[0].ReceiptNo;
            $('#tdregistrationdate')[0].innerHTML = msg.d[0].StudentCode;
            $('#tdstudentname')[0].innerHTML = msg.d[0].MotherMail;
            $('#tdfathername')[0].innerHTML = msg.d[0].CollgCode;
            $('#tdregisteredcontactno')[0].innerHTML = msg.d[0].Author;
            $('#tdacademicyear')[0].innerHTML = msg.d[0].Name;
            $('#tdclass')[0].innerHTML = msg.d[0].Date;
            $('#tdstream')[0].innerHTML = msg.d[0].Division;
            $('#tdgender')[0].innerHTML = msg.d[0].Stream;
            $('#tdbirthdate')[0].innerHTML = msg.d[0].BankName;
            $('#tdpermanantaddress')[0].innerHTML = msg.d[0].FatherMail;
            $('#tdnativeaddress')[0].innerHTML = msg.d[0].Mother_Email_Address;
            $('#tdreligion')[0].innerHTML = msg.d[0].Mother_Office_Address;
            $('#tdcaste')[0].innerHTML = msg.d[0].Mother_Qualification;
            $('#tdcategory')[0].innerHTML = msg.d[0].MotherMobile;
            $('#tdmothertongue')[0].innerHTML = msg.d[0].MotherName;
            $('#aadharcardno')[0].innerHTML = msg.d[0].MotherTongue;
            $('#emailid')[0].innerHTML = msg.d[0].MotherOccupation;

            $('#aadharcardfront')[0].innerHTML = msg.d[0].FatherOccupation;
            $('#aadharcardback')[0].innerHTML = msg.d[0].AgencyName;
            $('#applicantphoto')[0].innerHTML = msg.d[0].Father_Email_Address;
            $('#birthcertificate')[0].innerHTML = msg.d[0].Father_Office_Address;
            $('#tdmarksheet')[0].innerHTML = msg.d[0].Father_Qualification;
            $('#tdcastecertificate')[0].innerHTML = msg.d[0].FatherName;

//            $('#td7')[0].innerHTML = msg.d[0].J;
//            $('#td8')[0].innerHTML = msg.d[0].N;
//            $('#td9')[0].innerHTML = msg.d[0].P;
            $('#td10')[0].innerHTML = msg.d[0].J;
            $('#td11')[0].innerHTML = msg.d[0].N;
            $('#td13')[0].innerHTML = msg.d[0].P;
            $('#td12')[0].innerHTML = msg.d[0].TW;
            $('#td14')[0].innerHTML = msg.d[0].UT;
            $('#td15')[0].innerHTML = msg.d[0].YY;
            $('#td16')[0].innerHTML = msg.d[0].WRT;

            if (msg.d[0].AM == "") {
                $('#img1')[0].src = "../Images/NoPhoto.jpg";
            }
            else {
                $('#img1')[0].src = msg.d[0].AM;
            }

            if (msg.d[0].PRO == "") {
                $('#img2')[0].src = "../Images/NoPhoto.jpg";
            }
            else {
                $('#img2')[0].src = msg.d[0].PRO;
            }

            if (msg.d[0].PRO1 == "") {
                $('#img3')[0].src = "../Images/NoPhoto.jpg";
            }
            else {
                $('#img3')[0].src = msg.d[0].PRO1;
            }

            if (msg.d[0].PM == "") {
                $('#img4')[0].src = "../Images/NoPhoto.jpg";
            }
            else {
                $('#img4')[0].src = msg.d[0].PM;
            }

            if (msg.d[0].PRA == "") {
                $('#img5')[0].src = "../Images/NoPhoto.jpg";
            }
            else {
                $('#img5')[0].src = msg.d[0].PRA;
            }

            if (msg.d[0].PRA1 == "") {
                $('#img6')[0].src = "../Images/NoPhoto.jpg";
            }
            else {
                $('#img6')[0].src = msg.d[0].PRA1;
            }

            if (msg.d[0].Q == "") {
                $('#img7')[0].src = "../Images/NoPhoto.jpg";
            }
            else {
                $('#img7')[0].src = msg.d[0].Q;
            }

            if (msg.d[0].R == "") {
                $('#img8')[0].src = "../Images/NoPhoto.jpg";
            }
            else {
                $('#img8')[0].src = msg.d[0].R;
            }

            if (msg.d[0].SS == "") {
                $('#img9')[0].src = "../Images/NoPhoto.jpg";
            }
            else {
                $('#img9')[0].src = msg.d[0].SS;
            }
        }

        //Create table for existing index data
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
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].CollgCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;' align='center'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;

                            case 6:
                                tds += "<td style='width:2%; display:none;' align='center' >";
                                tds += msg.d[z].Stream;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += msg.d[z].Status;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                //tds += "<font style='font-family: Verdana; color: Blue;'><a href='#' style='color:Blue' onclick='ShowmodaldialogueBox(" + msg.d[z].ReceiptNo + ");'>View</a></font>";
                                tds += "<font style='font-family: Verdana; color: Blue;'><a href='#' style='color:Blue' onclick='ShowmodaldialogueBox(" + msg.d[z].StudentCode + ");' >View</a></font>";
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

        function ClearForm() {
            $('#txtstudentcode')[0].value = "";
            $('#txtname')[0].value = "";

            $('#txtsurname')[0].value = "";
            $('#txtgprnumber')[0].value = "";
            $('#txtPRN')[0].value = "";
            deleteRow('autocompleteTable');
            $('#txtgprnumber')[0].focus();
            $('#btndownload').attr('disabled', 'disabled');
            $('#dvheader').hide();
        }

        function ShowmodaldialogueBox(StudentCode) {
            //window.open('StudentDetails.aspx?ReceiptNo=' + Receipt, null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            window.open('StudentDetails.aspx?StudentCode=' + StudentCode);

        }

        function fnDownload() {
            window.location = 'Downloadfile.aspx?Heading=StudentRetrival';
        }

        function fnCheck(No) {
            debugger;
            fnSave(No);
        }

        function fnSave(No) {
            debugger;
            var List = [
        $('#tdadmissionno')[0].innerHTML   //0
        ]
            var jsonText = JSON.stringify({ ilist: List });

            $.ajax({
                type: "POST",
                data: jsonText,
                url: "StudentVerificationInDetails.aspx/InsertMother",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "100") {
                        if (No == "100") {
                            jAlert("Details Added Successfully", "Message", function (r) {
                                window.location.replace('../login.aspx');
                            });
                            return false;
                        }
                        else {
                            jAlert("Details Added Successfully", "Message", function (r) {
                                window.location.replace('BrotherAndSisterDetails.aspx');
                            });
                            return false;
                        }
                    }
                    else {
                        jAlert("Student Verified Successfully", "Message", function (r) {
                            $('#btnSubmit150').attr('disabled', 'disabled');
                            $('#Button3').attr('disabled', 'disabled');
                            $('#Button2').attr('disabled', 'disabled');
                           // $('#btnstudent').show();
                        });
                        return false;
                    }
                },
                error: function (msg) {
                    jAlert("Error Occured Load", "Error Message", function (r) {
                    });
                    return false;
                }
            });


        }

        function fnCheckreject(No) {
            debugger;
            fnSaveReject(No);
        }

        function fnSaveReject(No) {
            debugger;
            var List = [
        $('#tdadmissionno')[0].innerHTML   //0
        ]
            var jsonText = JSON.stringify({ ilist: List });

            $.ajax({
                type: "POST",
                data: jsonText,
                url: "StudentVerificationInDetails.aspx/InsertMotherReject",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg.d == "100") {
                        if (No == "100") {
                            jAlert("Details Added Successfully", "Message", function (r) {
                                window.location.replace('../login.aspx');
                            });
                            return false;
                        }
                        else {
                            jAlert("Details Added Successfully", "Message", function (r) {
                                window.location.replace('BrotherAndSisterDetails.aspx');
                            });
                            return false;
                        }
                    }
                    else {
                        jAlert("Student Rejected Successfully", "Message", function (r) {
                            $('#btnSubmit150').attr('disabled', 'disabled');
                            $('#Button3').attr('disabled', 'disabled');
                        });
                        return false;
                    }
                },
                error: function (msg) {
                    jAlert("Error Occured Load", "Error Message", function (r) {
                    });
                    return false;
                }
            });


        }

        function fnclicksanku() {
            debugger;
            window.location = '../Entry/OnlineAdmissionPage.aspx?formno=' + $('#tdadmissionno')[0].innerHTML;
        }
    </script>

    <input type="hidden" id="hiddenschool" enableviewstate="true" />   
    <input type="hidden" value="Reports" class="pageHead" />
    <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Administrator >> Student Records</span> 
    <a href="#" class="goto-to-bottom">Goto to Bottom</a>
    <div class="RightColumn">
        <table class="data-table" width="110%" id="table1">

            <tr>
                
                <td width="25%" class="" style="width: 35%; padding-left:70px;" align="left">
                    STUDENT NAME&nbsp;&nbsp;
                </td>

                 <td class="Label" align="left" width="25%">
                    <input style="width:300px;" id="txtname"  type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);"
                        class="form-control input-sm" />
                </td>

                <td class="" style="width: 40%; padding-left:70px;" align="left">
                    ADMISSION NO.&nbsp;&nbsp;
                </td>
                <td class="" align="left">
                    <input id="txtstudentcode" align="left" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>

            </tr>
            <tr>
               
                <td class="" style="width: 35%; padding-left:70px;" align="left">
                    ADMISSION FORM NO.&nbsp;&nbsp;
                </td>
                <td class="" align="left">
                    <input id="txtgprnumber" align="left" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td width="25%" class="" style="width: 40%; padding-left:70px;" align="left">
                    REGISTERED CONTACT NO.&nbsp;&nbsp;
                </td>

                <td class="Label" align="left" width="25%">
                    <input style="width:300px;" id="txtPRN"  type="text" onblur="DoBlur(this);" onfocus="DoFocus(this);"
                        class="form-control input-sm" />
                </td>
            </tr>

            <tr>
                <td align="center" colspan="5">
                    <input class="btn btn-primary" id="btnsearch" value="Search" type="button" onclick="fnrequiredvalue();" />
                    <input class="btn btn-primary" id="btnclear" value="Clear" type="button" onclick="window.location='../OnlineAdmission/onlinestudentretrival.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <br />
       <%-- <br />--%>
        <div style="text-align:center; font-size:18px;">
     <span style="color:Blue;">After Verify this Student, Please Click on </span> <span style="color:red;">Verification Confirm</span> <span style="color:Blue;">Button & for Rejection Click on <span style="color:red;"> Reject </span>Button at the bottom of this Page.</span>   
        </div>
              <div style="text-align:center;">
       <input type="button" class="btn btn-danger btn-sm" id="Button1" value="Back" onclick="window.location='../OnlineAdmission/newpagestudentverification.aspx'" />
        </div>
        <div style="display: none; background-color: Silver; font-weight: bold; font-size: larger;"
            id="dvheader" align="center">
            STUDENT INFORMATION - ONLINE REGISTRATION
        </div>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr align="center">
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Admission No.:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdadmissionno">
                   
                </td>
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Registration Date:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdregistrationdate">
                   
                </td>
            </tr>

                        <tr align="center">
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Class:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdclass">
                   
                </td>
                <td colspan="2"></td>
                <td style=" display:none; width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Stream:
                </td>
                 <td style="display:none;width: 35%; text-align:left;" id="tdstream">
                   
                </td>
            </tr>

            <tr align="center">
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Student Name:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdstudentname">
                   
                </td>
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Father's Name:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdfathername">
                   
                </td>
            </tr>

                   <tr align="center">
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Mother Name:
                </td>
                 <td style="width: 35%; text-align:left;" id="td14">
                    
                </td>

              <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Mother Tongue:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdmothertongue">
                    
                </td>
            </tr>

            <tr align="center">
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Registered Contact No.:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdregisteredcontactno">
                   
                </td>
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Academic Year:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdacademicyear">
                   
                </td>
            </tr>

            <tr align="center">
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Gender:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdgender">
                   
                </td>
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Birth Date:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdbirthdate">
                   
                </td>
            </tr>

            <tr style="display:none;" align="center">
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Girl of:
                </td>
                 <td style="width: 35%; text-align:left;" id="td15">
                   
                </td>
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Tehsil:
                </td>
                 <td style="width: 35%; text-align:left;" id="td16">
                    
                </td>
            </tr>

            <tr align="center">
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Permanant Address:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdpermanantaddress">
                   
                </td>
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Native Address:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdnativeaddress">
                    
                </td>
            </tr>

            <tr align="center">
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Religion:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdreligion">
                   
                </td>
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Caste:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdcaste">
                   
                </td>
            </tr>

            <tr align="center">
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Category:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdcategory">
                   
                </td>
  <td style=" width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                   
                </td>
                 <td style="width: 35%; text-align:left;" id="td17">
                    
                </td>
                

                <td style=" display:none;width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Sub Caste:
                </td>
                 <td style="display:none;width: 35%; text-align:left;" id="td12">
                    
                </td>
                
            </tr>

            <tr align="center">
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Aadhar Card No.:
                </td>
                 <td style="width: 35%; text-align:left;" id="aadharcardno">
                   
                </td>
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Email ID:
                </td>
                 <td style="width: 35%; text-align:left;" id="emailid">
                    
                </td>
            </tr>

            <tr align="center" style="display:none;">
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Aadhar Card Front:
                </td>
                 <td style="width: 35%; text-align:left;" id="aadharcardfront">
                   
                </td>
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Aadhar Card Back:
                </td>
                 <td style="width: 35%; text-align:left;" id="aadharcardback">
                    
                </td>
            </tr>

            <tr align="center">
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Applicant Photo:
                </td>
                 <td style="width: 35%; text-align:left;" id="applicantphoto">
                   
                </td>
                <td style="width: 15%;display:none; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Birth Certificate:
                </td>
                 <td style="width: 35%; display:none; text-align:left;" id="birthcertificate">
                    
                </td>
            </tr>

            <tr align="center"  style="display:none;">
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Marksheet:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdmarksheet">
                   
                </td>
                <td style="width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Caste Certificate:
                </td>
                 <td style="width: 35%; text-align:left;" id="tdcastecertificate">
                    
                </td>
            </tr>

            <tr align="center">
                <td style="display:none; width: 15%; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Student Signature:
                </td>
                 <td style="display:none;width: 35%; text-align:left;" id="td10">
                   
                </td>
                <td style="width: 15%;display:none; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Father Photo:
                </td>
                 <td style="width: 35%;display:none; text-align:left;" id="td11">
                    
                </td>
                  <td style="width: 15%;display:none; font-weight: bold; color:Blue; font-weight:bold; text-align:right;">
                    Mother Photo:
                </td>
                 <td style="width: 35%;display:none; text-align:left;" id="td13">
                    
                </td>
            </tr>

          

                 
        </table>

        <table id="Table2" class="data-table" style="width: 80%;">
            <tr align="center">
               
                <td style="width: 30%; text-align:center; display:none;" id="td8">
                   Father Photo<br />
                   <img style="width: 137px; font-family:Book Antiqua; height: 150px; border: 1px dotted #1593c7;" alt="Upload Photo" id="img8" src="../Images/NoPhoto.jpg" />
                </td>
                
                <td style="width: 30%; display:none; font-weight: bold; font-weight:bold; text-align:center;" id="td9">
                    Mother Photo<br />
                    <img style="width: 137px; font-family:Book Antiqua; height: 150px; border: 1px dotted #1593c7;" alt="Upload Photo" id="img9" src="../Images/NoPhoto.jpg" />
                </td>
                 <td style="width: 30%; font-weight: bold; font-weight:bold; text-align:center;" id="td1">
                Applicant Photo<br />
                    <img style="width: 137px;  font-family:Book Antiqua; height: 150px; border: 1px dotted #1593c7;" alt="Upload Photo" id="img1" src="../Images/NoPhoto.jpg" />
                </td>
            </tr>

            <tr align="center"  style="display:none; ">
            <td style="width: 30%; font-weight: bold; font-weight:bold; text-align:center;" id="td7">
                    Student Signature<br />
                    <img style="width: 137px; font-family:Book Antiqua; height: 150px; border: 1px dotted #1593c7;" alt="Upload Photo" id="img7" src="../Images/NoPhoto.jpg" />
                </td>
                                 <td style="width: 30%; text-align:center;" id="td2">
                   Aadhar Card Front<br />
                   <img style="width: 137px; font-family:Book Antiqua; height: 150px; border: 1px dotted #1593c7;" alt="Upload Photo" id="img2" src="../Images/NoPhoto.jpg" />
                </td>
                <td style="width: 30%; font-weight: bold; font-weight:bold; text-align:center;" id="td3">
                    Aadhar Card Back<br />
                    <img style="width: 137px; font-family:Book Antiqua; height: 150px; border: 1px dotted #1593c7;" alt="Upload Photo" id="img3" src="../Images/NoPhoto.jpg" />
                </td>

            </tr>
            <tr align="center" style="display:none;">
                            <td style="width: 30%; font-weight: bold; font-weight:bold; text-align:center;" id="td4">
                    Birth Certificate<br />
                    <img style="width: 137px; font-family:Book Antiqua; height: 150px; border: 1px dotted #1593c7;" alt="Upload Photo" id="img4" src="../Images/NoPhoto.jpg" />
                </td>
                 <td style="width: 30%; text-align:center; display:none; " id="td5">
                   Marksheet<br />
                   <img style="width: 137px; font-family:Book Antiqua; height: 150px; border: 1px dotted #1593c7;" alt="Upload Photo" id="img5" src="../Images/NoPhoto.jpg" />
                </td>
                <td style="width: 30%; font-weight: bold; font-weight:bold; display:none;  text-align:center;" id="td6">
                    Caste Certificate<br />
                    <img style="width: 137px; font-family:Book Antiqua; height: 150px; border: 1px dotted #1593c7;" alt="Upload Photo" id="img6" src="../Images/NoPhoto.jpg" />
                </td>
                
            </tr>

            <tr>
           <%-- <td></td>--%>
                <td style="text-align: center;">
                <input type="button" class="btn btn-success btn-sm" id="btnSubmit150" value="Verification Confirm" onclick="fnCheck();" />
                <input type="button" class="btn btn-danger btn-sm" id="Button3" value="Reject" onclick="fnCheckreject();" />
                <%--</td>
                <td style="text-align: center;">--%>
              <%--  <input type="button" class="btn btn-info btn-sm" id="Button2" value="Back" onclick="window.location='../OnlineAdmission/OnlineAdmissionPage.aspx'" />--%>

                <input class="button" id="btnstudent" value="SEND PAYMENT REQUEST" type="button"
                            onclick="fnclicksanku();" style="display: none;" />
                </td>
               <%-- <td></td>--%>
        </tr>
        </table>
    </div>


</asp:Content>

