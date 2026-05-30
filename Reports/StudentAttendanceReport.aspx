<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StudentAttendanceReport.aspx.cs" Inherits="Reports_StudentAttendanceReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script type="text/javascript" language="javascript">

     $(document).ready(function () {
         $('#wait').hide();
         fngetbatchcode("4");
         $('#txtstartdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
         $('#txtendate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

         $("#txtstartdate")[0].value = fngetDate();
         $("#txtendate")[0].value = fngetDate();
         // fngetsummary();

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
         $('#txtstudent').bind('keyup', function (e) {
             if ($('#txtstudent')[0].value != "") {
                 if ($('#txtstudent')[0].value.length >= 1) {
                     //                        fngetStudentCode($('#txtstudent')[0].value);
                 }
             }
         });
         $("#txtstartdate").blur(function () {
             if ($("#txtstartdate")[0].value == "") {
                 jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                     $("#txtstartdate").focus();
                 });
             }
             else {
                 return validateDate($("#txtstartdate")[0].value, $("#txtstartdate"));
             }
         });
         $("#txtstartdate").focus();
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
     function fngetsummary() {
         debugger;
         //deleteRow('autocompleteTable');
         if ($('#txtstartdate')[0].value == "") {
             jAlert('Please enter date', 'Information Message', function (r) {
                 $('#txtstartdate').focus();
             });
             return;
         }
         //if ($('#txtendate')[0].value == "") {
         //    jAlert('Please enter date', 'Information Message', function (r) {
         //        $('#txtendate').focus();
         //    });
         //    return;
         //}
         //if ($('#ddlbatch option:selected').text().toLowerCase() == "YYY" || $('#ddlbatch option:selected').val() == "0") {
         //    jAlert('Please Select Section', 'Information Message', function (r) {
         //        $('#ddlbatch').focus();
         //    });
         //    return;
         //}
         //if ($('#ddlclass option:selected').text().toLowerCase() == "select" || $('#ddlclass option:selected').val() == "0") {
         //    jAlert('Please Select Standard', 'Information Message', function (r) {
         //        $('#ddlclass').focus();
         //    });
         //    return;
         //}
         //if ($('#ddldivision option:selected').text().toLowerCase() == "select" || $('#ddldivision option:selected').val() == "0") {
         //    jAlert('Please Select Division', 'Information Message', function (r) {
         //        $('#ddldivision').focus();
         //    });
         //    return;
         //}
         deleteRow('autocompleteTable');
         $('#wait').show();
         $.ajax({
             type: "POST",
             url: "StudentAttendanceReport.aspx/fnshowDetails",
             data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtendate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}", dataType: "json",
             contentType: "application/json;charset=utf-8", success: function (msg) {
                 debugger;
                 if (msg != "null" && msg != null) {
                     if (msg.d.length > 0) {
                         deleteRow('autocompleteTable');
                         
                         $('#autocompleteTable').show();
                         addTableRow('#autocompleteTable', msg);
                         // setArrayList('#autocompleteTable', msg);
                         //		                $('#btnsubmit').attr('disabled', true);
                         $('#btndownload').attr('disabled', null);
                         $('#autocompleteTable').show();
                         $('#wait').hide();
                     }
                     else {
                         $('#autocompleteTable').show();
                         $('#btndownload').attr('disabled', 'disabled');
                         jAlert('Record not found.', 'Information Message', function (r) {
                             $('#txtstartdate').focus();
                             $('#wait').hide();
                         });
                     }
                 }
             },
             error: function (msg) {
                 alert(msg.d);
                 $('#btndownload').attr('disabled', 'disabled');
                 $('#wait').hide();
             }
         });
     }



     function addTableRow(jQtable, msg, item) {
         debugger;
         $('#btnaddmobile').css('display', 'inline');
         $('#btnaddemail').css('display', 'inline');
         var table = document.getElementById(jQtable.replace('#', ''));
         jQtable = $(jQtable);
         for (var z = 0; z < msg.d.length; z++) {
             var count = table.rows.length;
             jQtable.each(function () {
                 var $table = $(this);
                 var n = $('tr:last td', this).length + 1;
                 var tds;
                 if (z == 0) {
                     if (((count) % 2) === 0)
                         tds = "<tr class='odd'>";
                     else
                         tds = "<tr class='even'>";
                 }
                 else {
                     if (msg.d[z].Name != msg.d[z - 1].Name) {
                         debugger;
                         if (((count) % 2) === 0)
                             tds = "<tr class='odd'>";
                         else
                             tds = "<tr class='even'>";
                     }
                 }
                 for (var i = 0; i < 8; i++) {
                     if (z == 0) {
                         //                         if (i == 0) {
                         //                             tds += "<td style='width:2%;text-align: center;' align='left' >";
                         //                             tds += msg.d[z].RollNumber;
                         //                             tds += "</td>";
                         //                         }
                         if (i == 0) {
                             tds += "<td style='width:3%;text-align: center;'align='center' >";
                             tds += count;
                             tds += "</td>";
                         }
                         else if (i == 1) {
                             tds += "<td style='width:5%;text-align: center;' align='left' >";
                             tds += msg.d[z].StudentCode;
                             tds += "</td>";
                         }
                         else if (i == 2) {
                             tds += "<td style='width:15%;' align='left' >";
                             tds += msg.d[z].Name;
                             tds += "</td>";
                         }
                         else if (i == 3) {
                             tds += "<td style='width:10%;text-align: center;' align='left' >";
                             tds += msg.d[z].subject3;
                             tds += "</td>";
                         }
                         else if (i == 4) {
                             tds += "<td style='width:3%;text-align: center;' align='left' >";
                             tds += msg.d[z].RollNumber;
                             tds += "</td>";
                         }
                         else if (i == 5) {
                             if (msg.d[z].BatchCode == "WORKING DAY/P") {
                                 tds += "<td style='width:5%;text-align: center;color:#0aab59'align='left' >";
                                 tds += "PRESENT";
                                 tds += "</td>";
                             }
                             else if (msg.d[z].BatchCode == "WORKING DAY/A") {
                                 tds += "<td style='width:5%;text-align: center;color:red'align='left' >";
                                 tds += "ABSENT";
                                 tds += "</td>";
                             }
                             else if (msg.d[z].BatchCode == "HOLIDAY/H") {
                                 tds += "<td style='width:5%;text-align: center;color:#ff0000f0;'align='left' >";
                                 tds += "HOLIDAY";
                                 tds += "</td>";
                             }
                             else if (msg.d[z].BatchCode == "HOLIDAY/P") {
                                 tds += "<td style='width:5%;text-align: center;color:#0aab59;'align='left' >";
                                 tds += "PRESENT";
                                 tds += "</td>";
                             }
                             else if (msg.d[z].BatchCode == "UN-INSTRUCTIONAL DAY") {
                                 tds += "<td style='width:5%;text-align: center;color:#ff8000;'align='left' >";
                                 tds += "UN-INSTRUCTIONAL DAY";
                                 tds += "</td>";
                             }
                             else if (msg.d[z].BatchCode == "SUNDAY/S") {
                                 tds += "<td style='width:5%;text-align: center;color:ORANRGE;'align='left' >";
                                 tds += "SUNDAY";
                                 tds += "</td>";
                             }
                             else if (msg.d[z].BatchCode == "SUNDAY/P") {
                                 tds += "<td style='width:5%;text-align: center;color:0aab59;'align='left' >";
                                 tds += "PRESENT";
                                 tds += "</td>";
                             }
                             else {
                                 tds += "<td style='width:5%;text-align: center;color:red;'align='left' >";
                                 tds += "ABSENT";
                                 tds += "</td>";
                             }
                         }
                         else if (i == 6) {
                             tds += "<td style='width:5%;text-align: center;' align='left' >";
                             tds += msg.d[z].subject1;
                             tds += "</td>";
                         }
                         else if (i == 7) {
                             tds += "<td style='width:5%;text-align: center;' align='left' >";
                             tds += msg.d[z].subject2;
                             tds += "</td>";
                             tds += '</tr>';
                         }

                     }

                     else {
                         if (msg.d[z].Name != msg.d[z - 1].Name) {
                             //                             if (i == 0) {
                             //                                 tds += "<td style='width:5%;text-align: center;' align='left' >";
                             //                                 tds += msg.d[z].RollNumber;
                             //                                 tds += "</td>";
                             //                             }
                             if (i == 0) {
                                 tds += "<td style='width:3%;text-align: center;'align='center' >";
                                 tds += count;
                                 tds += "</td>";
                             }
                             else if (i == 1) {
                                 tds += "<td style='width:3%;text-align: center;' align='left' >";
                                 tds += msg.d[z].StudentCode;
                                 tds += "</td>";
                             }
                             else if (i == 2) {
                                 tds += "<td style='width:15%;' align='left' >";
                                 tds += msg.d[z].Name;
                                 tds += "</td>";
                             }
                             else if (i == 3) {
                                 tds += "<td style='width:10%;text-align: center;' align='left' >";
                                 tds += msg.d[z].subject3;
                                 tds += "</td>";
                             }
                             else if (i == 4) {
                                 tds += "<td style='width:3%;text-align: center;' align='left' >";
                                 tds += msg.d[z].RollNumber;
                                 tds += "</td>";
                             }
                             else if (i == 5) {
                                 if (msg.d[z].BatchCode == "WORKING DAY/P") {
                                     tds += "<td style='width:5%;text-align: center;color:#0aab59;'align='left' >";
                                     tds += "PRESENT";
                                     tds += "</td>";
                                 }
                                 else if (msg.d[z].BatchCode == "WORKING DAY/A") {
                                     tds += "<td style='width:5%;text-align: center;color:red'align='left' >";
                                     tds += "ABSENT";
                                     tds += "</td>";
                                 }
                                 else if (msg.d[z].BatchCode == "HOLIDAY/H") {
                                     tds += "<td style='width:5%;text-align: center;color:#ff0000f0;'align='left' >";
                                     tds += "HOLIDAY";
                                     tds += "</td>";
                                 }
                                 else if (msg.d[z].BatchCode == "HOLIDAY/P") {
                                     tds += "<td style='width:5%;text-align: center;color:#0aab59;'align='left' >";
                                     tds += "PRESENT";
                                     tds += "</td>";
                                 }
                                 else if (msg.d[z].BatchCode == "UN-INSTRUCTIONAL DAY") {
                                     tds += "<td style='width:5%;text-align: center;color:#ff8000;'align='left' >";
                                     tds += "UN-INSTRUCTIONAL DAY";
                                     tds += "</td>";
                                 }
                                 else if (msg.d[z].BatchCode == "SUNDAY/S") {
                                     tds += "<td style='width:5%;text-align: center;color:ORANRGE;'align='left' >";
                                     tds += "SUNDAY";
                                     tds += "</td>";
                                 }
                                 else if (msg.d[z].BatchCode == "SUNDAY/P") {
                                     tds += "<td style='width:5%;text-align: center;color:#0aab59;'align='left' >";
                                     tds += "PRESENT";
                                     tds += "</td>";
                                 }
                                 else {
                                     tds += "<td style='width:5%;text-align: center;color:red;'align='left' >";
                                     tds += "ABSENT";
                                     tds += "</td>";
                                 }
                             }
                             else if (i == 6) {
                                 tds += "<td style='width:5%;text-align: center;' align='left' >";
                                 tds += msg.d[z].subject1;
                                 tds += "</td>";
                             }
                             else if (i == 7) {
                                 tds += "<td style='width:5%;text-align: center;' align='left' >";
                                 tds += msg.d[z].subject2;
                                 tds += "</td>";
                                 tds += '</tr>';
                             }
                         }
                         else {
                             debugger;
                             var viku = count - 1;
                             $("#time_" + viku + "")[0].innerText = msg.d[z].Time;

                         }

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


     function fnclear() {
         $('#txtstartdate')[0].value = "";
         $('#txtendate')[0].value = "";
         $('#ddlbatch').val("0");
         $('#ddlclass').val("0");
         $('#ddldivision').val("0");
         $('#txtstudent')[0].value = "";
     }
     function fngetexcel() {
         $('#wait').show();
         debugger;
         if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
             window.location = 'StudentAttendanceReport.aspx?Heading=Student Attendance Report&Name=Student Attendance Report';
             $('#wait').hide();
         }
         else
             window.location = 'StudentAttendanceReport.aspx?Heading=Student Attendance Report&Name=Student Attendance Report';
         $('#wait').hide();
     }
 </script>
          <div class="form">
        <table class="data-table" style="width: 100%" id="table1">
         <tr>
                <td class="Label" colspan="2" align="right" style="width: 30%;">
                    Date
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 145px">
                </td>
                <td class="Label" align="right" style="width: 20%; display:none;">
                    End Date
                </td>
                <td align="left" style="display:none;">
                    <input id="txtendate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 145px">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Section
                </td>
                <td style="width: 10%;">
                    <select id="ddlbatch" style="width: 145px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 10%;">
                    Standard
                </td>
                <td align="left">
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Division
                </td>
                <td style="width: 10%;">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 10%;">
                    Student Code
                </td>
                <td align="left">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="form-control input-sm" style="width: 145px" />
                </td>
            </tr>
            <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="fngetsummary()" />

                      <input class="button" id="btndownload" value="DownLoad" type="button" onclick="fngetexcel();" />
                 <%--  <input class="button" id="btndownload" value="DownLoad" type="button" onclick="window.location = 'Downloadfile.aspx?Heading=Student Attendance Report&Name=Student Attendance Report'" />--%>
                    <input type="button" value="Clear" class="button" id="btnclear" onclick="window.location = '../Reports/StudentAttendanceReport.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
                </td>
            </tr>
        </table>
   <div id="name" style="width: 100%; height: 100%; overflow: scroll;">
       <table class="data-table" id="autocompleteTable" style="font-weight: bold;">
            <tr>
                <td class="Label" style="font-weight: bold;text-align: center;color:Blue;font-family:Book Antiqua;font-weight:bold;">
                        Sr No
                    </td>
                <td class="Label" style="font-weight: bold;text-align: center;color:Blue;font-family:Book Antiqua;font-weight:bold;">
                    Student Code
                </td>
               <td class="Label" style="font-weight: bold;width:5%;text-align: left;color:Blue;font-family:Book Antiqua;font-weight:bold;">
                    Student Name
                </td>
               <td class="Label" style="font-weight: bold;text-align: center;color:Blue;font-family:Book Antiqua;font-weight:bold;">
                  Standard/Div
                </td>
               <td class="Label" style="font-weight: bold;text-align: center;color:Blue;font-family:Book Antiqua;font-weight:bold;">
                   Roll No
                </td>                
               <td class="Label" style="font-weight: bold;text-align: center;color:Blue;font-family:Book Antiqua;font-weight:bold;">
                   Status
                </td>
               <td class="Label" style="font-weight: bold;text-align: center;color:Blue;font-family:Book Antiqua;font-weight:bold;">
                   In-Time
                </td>
              <td class="Label" style="font-weight: bold;text-align: center;color:Blue;font-family:Book Antiqua;font-weight:bold;">
                   Out-Time
                </td>
           </tr>
        </table>
        </div>
    </div>

     <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>

</asp:Content>

