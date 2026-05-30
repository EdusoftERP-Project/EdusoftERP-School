<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="RFIDAttendenceRegister.aspx.cs" Inherits="Reports_RFIDAttendenceRegister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script type="text/javascript" language="javascript">

     $(document).ready(function () {
         $('#wait').hide();
         fngetbatchcode("3");
         $('#txtstartdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
         $('#txtendate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

         $("#txtstartdate")[0].value = fngetDate();
         $("#txtendate")[0].value = fngetDate();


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
     });

     function fngetsummary() {
         $('#wait').show();
         $('#btnsubmit').attr('disabled', 'disabled');
         deleteRow('searchnew');
         debugger;
         $.ajax({
             type: "POST",
             url: "RFIDAttendenceRegister.aspx/fnshowDetails",
             data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtendate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
             contentType: "application/json;charset=utf-8",
             datatype: "json",
             success: function (msg) {
                 if (msg.d.length > 0) {
                     debugger;
                     $('#searchnew').show();
                     AddTableRow('#searchnew', msg);
                     $('#wait').hide();
                 }
                 else {
                     $('#wait').hide();
                     jAlert('Record Not Found', 'Information Message', function (r) {
                        
                     });
                 }
             },
             error: function (msg) {
                 alert(msg.d);
                 $('#wait').hide();
             }
         });
     }

     function AddTableRow(jQtable, msg) {
         debugger;
         var table = document.getElementById(jQtable.replace('#', ''));
         jQtable = $(jQtable);
         debugger;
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
                             tds += "<td align='center'  style='width:7%;'>";
                             tds += count;
                             tds += "</td>";
                             break;
                             break;
                         case 1:
                             tds += "<td align='center'  style='width:13%;'>";
                             tds += msg.d[z].CreatedDate;
                             tds += "</td>";
                             break;
                         case 2:
                             tds += "<td align='center'  style='width:8%;' >";
                             tds += msg.d[z].ColUserName;
                             tds += "</td>";
                             break;
                         case 3:
                             tds += "<td align='center'   style='width:13%;'>";
                             tds += msg.d[z].Applicant;
                             tds += "</td>";
                             break;
                         case 4:
                             tds += "<td align='center'  style='width:25%;' >";
                             tds += msg.d[z].Name;
                             tds += "</td>";
                             break;
                         case 5:
                             tds += "<td  align='center' style='width:20%;' >";
                             tds += msg.d[z].StartTime;
                             tds += "</td>";
                             break;

                         case 6:
                             tds += "<td align='center' style='width:19%;' >";
                             tds += msg.d[z].EndTime;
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
             window.location = 'RFIDAttendenceRegister.aspx?Heading=Student List Register&Name=Student List For ALL Batches';
             $('#wait').hide();
         }
         else
             window.location = 'RFIDAttendenceRegister.aspx?Heading=Student List Register&Name=Student List';
         $('#wait').hide();
     }                    
    </script>
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> RFID Daily Attendence</span>
           <div class="header" style=" color: FloralWhite;padding-left:0px;">
     <%--   <input type="radio" value="1" id="rbtnew"  class="inputRadio" onclick="window.open('AttendanceRegister.aspx','_self');"
            name="Chknewupdate" />&nbsp;&nbsp;Daily Attendence&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" checked="checked" onclick="OnRadioClick(this);" name="Chknewupdate" />&nbsp;&nbsp; Monthly Attendence--%>
                   <center><input type="radio" value="1" id="rbtnew"  class="inputRadio"  onclick="window.open('AttendanceRegister.aspx','_self');"
            name="Chknewupdate" />&nbsp;&nbsp;Daily Attendence&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio"  name="Chknewupdate"  onclick="window.open('monthlyattendacerepot.aspx','_self');" />&nbsp;&nbsp; Monthly Attendence
                &nbsp;&nbsp;<input type="radio" value="3"
                id="Radio1" class="inputRadio"  name="Chknewupdate" checked="checked"  onclick="window.open('RFIDAttendenceRegister.aspx','_self');" />RFID Daily Attendence </center>
        </div>
          <div class="form">
        <table class="data-table" style="width: 100%" id="table1">
         <tr>
                <td class="Label" align="right" style="width: 30%;">
                    start Date
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 145px">
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    End Date
                </td>
                <td align="left">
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
                <td class="Label" align="right" style="width: 20%;">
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
                <td class="Label" align="right" style="width: 20%;">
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
                    <input type="button" value="Clear" class="button" id="btnclear" onclick="window.location='../Reports/RFIDAttendenceRegister.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>

         <div style="font-size: small; width: auto; height: auto; overflow: scroll;">
        <table id="searchnew" class="data-table" style="width: 100%;">
            <tr>
                <td align='center'  style="color:#2A11CB; font-weight:bold; >
                    Sr.No
                </td>
                <td align='center'  style="color:#2A11CB; font-weight:bold; >
                    Date
                </td>
              <td align='center'  style="color:#2A11CB; font-weight:bold; >
                    Standard
                </td>
               <td align='center'  style="color:#2A11CB; font-weight:bold; >
                   Roll No
                </td>
                <td align='center'  style="color:#2A11CB; font-weight:bold; >
                  Student Name
                </td>
                <td align='center'  style="color:#2A11CB; font-weight:bold; >
                 In Time
                </td>
                <td align='center'  style="color:#2A11CB; font-weight:bold; >
                   Out Time
                </td>
           </tr>
        </table>
        </div>
    </div>

       <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="270" height="200" alt="Processing" />

        </div>
    </div>

</asp:Content>

