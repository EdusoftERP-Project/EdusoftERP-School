<%@ Page Title="" Language="C#" MasterPageFile="~/Students_Login/StudentMaster.master" AutoEventWireup="true" CodeFile="Student_Details.aspx.cs" Inherits="Students_Login_StudentDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    
    <style type="text/css">
        .form_label
        {
            text-transform: capitalize;
            text-align: right;
            color: #3773AF;
            font-family: Verdana;
            font-size: 0.95em;
            font-weight:bold;
        }
        .form_value
        {
            text-transform: uppercase;
            font-family: Verdana;
            font-size: 0.95em;
            color: black;
        }
        .table_value
        {
            text-transform: capitalize;
            text-align: center;
            font-family: Verdana;
            font-size: 0.95em;
            font-weight:bold;
        }
        .table_label
        {
            text-transform: uppercase;
            font-family: Verdana;
            font-size: 0.95em;
        }
        table
        {
            border-collapse: collapse;
        }
    </style>



    <script language="javascript" type="text/javascript">

        $(document).ready(function () {
        debugger;
             var studcode = <%=Session["StudentCode"]%>;
            var AcadmicCode = <%=Session["Year"]%>;

            GetPersonalInformation(studcode,AcadmicCode);
      });

    function GetPersonalInformation(studcode,AcadmicCode) {
    debugger;
            //Code to get student personal information
            $.ajax({
                type: "POST",
                url: "Student_Details.aspx/GetPersonal",
                data: "{StudentCode:'" + studcode + "', AcadmicYearCode: '" + AcadmicCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                cache: true,
                success: function(msg) {
                    if (msg != null) {
                        if (msg.d != "null") {
                            if (msg.d.length > 0) {
                                $('#autoCompleteStudentPersonal').show();
                                displayPersonal(msg);
                            }
                        }
                    }
                },
                error: function(msg) {
                    alert('Error: ' + msg);
                }
            });
        }



         function displayPersonal(msg) {
            debugger;
            $('#studCode')[0].innerHTML = msg.d[0].StudentCode;
            $('#studName')[0].innerHTML = msg.d[0].Name;
           // $('#studCode2')[0].innerHTML = msg.d[0].StudentCode;
            //$('#studCode2')[0].innerHTML = msg.d[0].StudentCode + " - " + msg.d[0].Name;
            $('#studMotherName')[0].innerHTML = msg.d[0].MotherName;
            $('#studLocalAddress')[0].innerHTML = msg.d[0].LocalAddress;
            $('#studNativeAddress')[0].innerHTML = msg.d[0].Address;
            $('#studCaste')[0].innerHTML = msg.d[0].Caste;
            $('#studSubCaste')[0].innerHTML = msg.d[0].SubCaste;
            $('#studCategory')[0].innerHTML = msg.d[0].Category;
            $('#studDateOfBirth')[0].innerHTML = msg.d[0].BirthDate;
            $('#studPlaceOfBirth')[0].innerHTML = msg.d[0].BirthPlace;
            $('#studGender')[0].innerHTML = msg.d[0].Gender;
            $('#studMobile')[0].innerHTML = msg.d[0].SelfMobile;
            $('#studFatherMobile')[0].innerHTML = msg.d[0].FatherMobile;
            $('#studResidenceContact')[0].innerHTML = msg.d[0].MotherMobile;
            $('#studEmail')[0].innerHTML = msg.d[0].SelfMail;
            $('#studFatherEmail')[0].innerHTML = msg.d[0].FatherMail;
            $('#studMotherEmail')[0].innerHTML = msg.d[0].MotherMail;
            $('#studGRNumber')[0].innerHTML = msg.d[0].gr_number;
            $('#studPRNNumber')[0].innerHTML = msg.d[0].PRNNumber;
            $('#studStream')[0].innerHTML = msg.d[0].Stream;

            $('#studBatch')[0].innerHTML = msg.d[0].Remarks;
            $('#studRollNo')[0].innerHTML = msg.d[0].LeaveReason;
            $('#studAdmissionDate')[0].innerHTML = msg.d[0].MSTDate;

            $('#studBoard')[0].innerHTML = msg.d[0].Board;
            $('#studSchoolName')[0].innerHTML = msg.d[0].School;
            //$('#studStatus')[0].innerHTML = msg.d[0].Status;
            if (msg.d[0].Status == "ACTIVE") {
                $('#studStatus')[0].innerHTML = "<span style='color: green;'>" + msg.d[0].Status + "</span>"
            }
            else {
                $('#studStatus')[0].innerHTML = "<span style='color: red;'>" + msg.d[0].Status + "</span>"
            }
          //$('#ddlAcadyear option[value=' + msg.d[0].YY + ']').attr("selected", "selected");

            /*
            Get fees details for the selected year
            */
            //GetFeesInformation(msg.d[0].StudentCode, msg.d[0].YY);
            //GetAddnlFeesInformation(msg.d[0].StudentCode, msg.d[0].YY);  
        }

    </script>
    
        <!-- Displaying student personal details of student-->
        <table class="data-table" style="width: 100%;" id="autoCompleteStudentList" style='color:Black;'>
            <tr>
                <td colspan="5" style="background-color: Silver; height: 20px; text-transform: uppercase;
                    color: White;" >
                    Personal Information
                </td>
                <td style="background-color: Silver; height: 20px; text-transform: uppercase; text-align: right;
                    color: White;">
                    <span id="backPersonal">&lt;&nbsp;Back</span>
                </td>
            </tr>
            <tr>
                <td class="form_label">
                    Student Code
                </td>
                <td class="form_value">
                    <span id="studCode"></span>
                </td>
                <td>
                </td>
                <td>
                </td>
                <td class="form_label">
                    Status
                </td>
                <td class="form_value">
                    <span id="studStatus"></span>
                </td>
            </tr>
            <tr>
                <td class="form_label">
                    Student Name
                </td>
                <td class="form_value" colspan="4">
                    <span id="studName"></span>
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td class="form_label">
                    Mother Name
                </td>
                <td class="form_value" colspan="4">
                    <span id="studMotherName"></span>
                </td>
                <td>
                </td>
            </tr>
            <tr>
                <td class="form_label">
                    Local Address
                </td>
                <td class="form_value" colspan="5">
                    <span id="studLocalAddress"></span>
                </td>
            </tr>
            <tr>
                <td class="form_label">
                    Native Address
                </td>
                <td class="form_value" colspan="5">
                    <span id="studNativeAddress"></span>
                </td>
            </tr>
            <tr>
                <td class="form_label">
                    Caste
                </td>
                <td class="form_value">
                    <span id="studCaste"></span>
                </td>
                <td class="form_label">
                    Sub-Caste
                </td>
                <td class="form_value">
                    <span id="studSubCaste"></span>
                </td>
                <td class="form_label">
                    Category
                </td>
                <td class="form_value">
                    <span id="studCategory"></span>
                </td>
            </tr>
            <tr>
                <td class="form_label">
                    Date of Birth
                </td>
                <td class="form_value">
                    <span id="studDateOfBirth"></span>
                </td>
                <td class="form_label">
                    Place of Birth
                </td>
                <td class="form_value">
                    <span id="studPlaceOfBirth"></span>
                </td>
                <td class="form_label">
                    Gender
                </td>
                <td class="form_value">
                    <span id="studGender"></span>
                </td>
            </tr>
            <tr>
                <td class="form_label">
                    Student Mobile
                </td>
                <td class="form_value">
                    <span id="studMobile"></span>
                </td>
                <td class="form_label">
                    Father Mobile
                </td>
                <td class="form_value">
                    <span id="studFatherMobile"></span>
                </td>
                <td class="form_label">
                    Residence Contact No.
                </td>
                <td class="form_value">
                    <span id="studResidenceContact"></span>
                </td>
            </tr>
            <tr>
                <td class="form_label">
                    Student Email
                </td>
                <td class="form_value" style="text-transform: lowercase;">
                    <span id="studEmail"></span>
                </td>
                <td class="form_label">
                    Father Email
                </td>
                <td class="form_value" style="text-transform: lowercase;">
                    <span id="studFatherEmail"></span>
                </td>
                <td class="form_label">
                    Mother Email
                </td>
                <td class="form_value" style="text-transform: lowercase;">
                    <span id="studMotherEmail"></span>
                </td>
            </tr>
            <tr>
                <td class="form_label">
                    GR Number
                </td>
                <td class="form_value">
                    <span id="studGRNumber"></span>
                </td>
                <td class="form_label">
                    PRN Number
                </td>
                <td class="form_value">
                    <span id="studPRNNumber"></span>
                </td>
                <td class="form_label">
                    Stream
                </td>
                <td class="form_value">
                    <span id="studStream"></span>
                </td>
            </tr>
            <tr>
                <td class="form_label">
                    Batch
                </td>
                <td class="form_value">
                    <span id="studBatch"></span>
                </td>
                <td class="form_label">
                    Roll No
                </td>
                <td class="form_value">
                    <span id="studRollNo"></span>
                </td>
                 <td class="form_label">
                    Admission Date
                </td>
                <td class="form_value">
                    <span id="studAdmissionDate"></span>
                </td>
            </tr>

            <tr>
                <td class="form_label">
                    Board
                </td>
                <td class="form_value" colspan="2">
                    <span id="studBoard"></span>
                </td>
                <td class="form_label">
                    School Name
                </td>
                <td class="form_value" colspan="2">
                    <span id="studSchoolName"></span>
                </td>
            </tr>
        </table>

        <%--<div style="text-align: right;">
            <input type="button" id="btnPersonal" value="Download" style="background-color: #254B71;
                color: #FFFFFF; padding: 10px; font-family: Verdana; text-transform: uppercase;"
                onclick="downloadPersonal()" />
        </div>--%>

</asp:Content>

