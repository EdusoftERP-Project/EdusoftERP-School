<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffAttendanceRegister.aspx.cs" Inherits="HR_StaffAttendanceRegister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
<%--    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1
        {
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
            width: 10%;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
        }
        
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
         .even{background-color:#E5E4E2}
    </style>
   <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
<%--======================================================JavaScript Starts==================================================================================================--%>
 <script type="text/javascript">
     $(document).ready(function () {

         $("#daterow").show();
         $("#monthrow").hide();
         $("#automonthwise").hide();

         GetStaffList();
         GetPostList();

         $('#txtdate')[0].value = fngetDate();
         $('#txtdate').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

         $('#startdate')[0].value = fngetDate();
         $('#startdate').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

         $('#enddate')[0].value = fngetDate();
         $('#enddate').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

     });

     function GetStaffList() {
         debugger;
         $.ajax({
             type: "POST",
             data: "{}",
             url: "StaffAttendanceRegister.aspx/GetStaffList",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 $("#ddlStaff").empty();
//                 $("#ddlStaff").append("<option value='-1'>Select</option>");
                 $("#ddlStaff").append("<option value='0'>YYY</option>");
                 $.each(JSON.parse(msg.d), function (index, obj) {
                     $("#ddlStaff").append("<option value='" + obj.Staff_Id + "'>" + obj.Staff_Id + "</option>");
                 });
             },
             error: function (msg) {
                 jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                 });
             }
         });
     }


     function GetPostList() {
         $.ajax({
             type: "POST",
             data: "{}",
             url: "StaffAttendanceRegister.aspx/GetPostList",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 $("#ddlPost").empty();
//                 $("#ddlPost").append("<option value='-1'>Select</option>");
                 $("#ddlPost").append("<option value='0'>YYY</option>");
                 $.each(JSON.parse(msg.d), function (index, obj) {
                     $("#ddlPost").append("<option value='" + obj.DepartmentCode + "'>" + obj.Department + "</option>");
                 });
             },
             error: function (msg) {
                 jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                 });
             }
         });
     }

     function radiocheck() {
         debugger;
         if ($("#rbtAddition").is(":checked")) {
             $("#monthrow").hide();
             $("#automonthwise").hide();

             $("#daterow").show();
             $("#autodatewise").show();
         }
         else {
             $("#daterow").hide();
             $("#autodatewise").hide();

             $("#monthrow").show();
             $("#automonthwise").show();
         }
     }


     function getAttendanceRecord() {
         debugger;
         deleteRow('autodatewise');
         deleteRow('automonthwise');
        var radioval = 0;
        if($("#rbtAddition").is(":checked"))
        {
        radioval=1;
        }
        else
        {
        radioval=2;
    }

         debugger;
         $.ajax({
             type: "POST",
             data: "{radioval:'" + radioval + "',startdate:'" + $('#startdate')[0].value + "',enddate:'" + $('#enddate')[0].value + "',month:'" + $('#ddlmonth option:selected').val() + "',post:'" + $('#ddlPost option:selected').text() + "',Eid:'" + $('#ddlStaff option:selected').text() + "'}",
             url: "StaffAttendanceRegister.aspx/GetAttendanceRecord",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 if (msg != "null" && msg != null) {
                     if (msg.d != "null" && msg.d != null) {
                         if (msg.d.length > 0) {


                             if (radioval == 1) {
                                 $.each(JSON.parse(msg.d), function (index, obj) {
                                     $("#autodatewise").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.DateofAttendance + "</td> <td>" + obj.Name + " </td><td>" + obj.StaffAttendanceId + " </td><td>" + obj.Post + "</td><td>" + obj.Present + "</td></tr>");
                                 });

                             }
                             if (radioval == 2) {
                                 $.each(JSON.parse(msg.d), function (index, obj) {
                                     $("#automonthwise").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Name + " </td><td>" + obj.StaffAttendanceID + " </td><td>" + obj.Post + "</td><td>" + obj.TotalDays + "</td><td>" + obj.PresentDays + "</td><td>" + obj.AbsentDays + "</td></tr>");
                                 });
                             }

                             $('#btnDisplay').prop("disabled", false);

                         }
                     }
                 }
             },
             error: function (msg) {
                 jAlert('Error occured.', 'Error Message', function (r) {
                 });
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

     function displayFile() {
         window.open('../reports/ReportViewer.aspx?FileName=StaffAttendanceRegister.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
     }

   </script>
<%--======================================================HTML Starts==================================================================================================--%>
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       HR >>Staff Attendance Register </span>--%>
    <table style="width: 70%;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio" onclick="radiocheck()"
                    name="Chknewupdate" />Date Wise &emsp;&emsp;&emsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" onclick="radiocheck()" />Month Wise
            </td>
        </tr>
    </table>

     <table style="width: 70%;" class="data-table" id="tabledatewise" align="center"
        border="0">
        <tr id="daterow">
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Start Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 90px;" id="startdate"
                    placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               End Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 90px;" id="enddate"
                    placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
        </tr>

        <tr id="monthrow">
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 50px;" id="txtdate"
                    placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
<td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Month
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlmonth" style="width: 200px" >
                    <option value="1" selected>January</option>
                    <option value="2">February</option>
                    <option value="3">March</option>
                    <option value="4">April</option>
                    <option value="5">May</option>
                    <option value="6">June</option>
                    <option value="7">July</option>
                    <option value="8">August</option>
                    <option value="9">September</option>
                    <option value="10">October</option>
                    <option value="11">November</option>
                    <option value="12">December</option>
                </select>
            </td>
        </tr>

        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Post
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;">
                    <option>YYY</option>
                </select>
            </td>
              <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Saff Id
            </td>
            <td style="width: 200px;">
                <select id="ddlStaff" class="form-control input-sm" style="width: 200px;">
                <option>YYY</option>
                </select>
            </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                  <input type="button" class="btn btn-primary" id="btnSubmit" value="Submit" onclick="getAttendanceRecord()" />
                  <input type="button" class="btn btn-primary" id="btnDisplay" value="DisplayFile" onclick="displayFile()" disabled="disabled"/>
                  <input type="button" class="btn btn-primary" id="btnClear" value="CLEAR" onclick="Clear()" />
                  <input type="button" class="btn btn-primary" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
   
    <table id="autodatewise" class="data-table" style="width: 100%;">
        <thead>
            <tr>
                <td style="width: 1%;">
                    Sr.No
                </td>
                <td style="width: 2%;">
                AttendanceDate
                </td>
                <td style="width: 2%;">
                    Name
                </td>
                <td style="width: 2%;">
                    Employee ID
                </td>
               <td style="width: 2%;">
                    Post
                </td>
                <td style="width: 2%;">
                Attendance(P/A)
                </td>
              </tr>
        </thead>
        <tbody>
        </tbody>
    </table>


    <table id="automonthwise" class="data-table" style="width: 100%;">
        <thead>
            <tr>
                <td style="width: 1%;">
                    Sr.No
                </td>
                <td style="width: 2%;">
                    Name
                </td>
                <td style="width: 2%;">
                    Employee ID
                </td>
               <td style="width: 2%;">
                    Post
                </td>
                <td style="width: 2%;">
               Total Days
                </td>
                <td style="width: 2%;">
               Total Present
                </td>
                <td style="width: 2%;">
               Total Absent
                </td>
              </tr>
        </thead>
        <tbody>
        </tbody>
    </table>

<%--======================================================HTML Ends==================================================================================================--%>
</asp:Content>

