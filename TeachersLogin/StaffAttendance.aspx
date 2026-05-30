<%@ Page Title="" Language="C#" MasterPageFile="~/TeachersLogin/TeacherMaster.master" AutoEventWireup="true" CodeFile="StaffAttendance.aspx.cs" Inherits="TeachersLogin_StaffAttendance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <link href="../bower_components/bootstrap/dist/css/bootstrap.min.css" rel="stylesheet"
        type="text/css" />
    <script src="../bower_components/jquery/jquery.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.min.js" type="text/javascript"></script>
    <script src="../bower_components/bootstrap/dist/js/bootstrap.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <title></title>

    <style type="text/css">
        .btn.outline
        {
            background: none;
            padding: 12px 22px;
        }
        
        .btn-primary.outline
        {
            border: 2px solid #0099cc;
            color: #0099cc;
        }
        .btn-primary.outline:hover, .btn-primary.outline:focus, .btn-primary.outline:active, .btn-primary.outline.active, .open > .dropdown-toggle.btn-primary
        {
            color: #33a6cc;
            border-color: #33a6cc;
        }
        .btn-primary.outline:active, .btn-primary.outline.active
        {
            border-color: #007299;
            color: #007299;
            box-shadow: none;
        }
        .height
        {
            height: 100px;
            width: 200px;
        }
        .container
        {
            height: 10em;
            position: relative;
        }
        .container.p
        {
            position: absolute;
            top: 50%;
            left: 50%;
            margin-right: -50%;
            transform: translate(-50%, -50%);
            bottom: 111px;
            margin-left: 0;
            margin-top: 0;
            margin-bottom: 0;
        }
        .col
        {
            background-color: #E74C3C;
            font-family: "Times New Roman" , Times, serif;
            font-size: 14px;
            font-weight: bold;
            font-variant: normal;
            color: #ffffff;
        }
        .orange-circle-button
        {
            box-shadow: 2px 4px 0 2px rgba(0,0,0,0.1);
            margin: auto;
            border-radius: 20px;
            height: 8em;
            width: 12em;
            position: relative;
        }
        .orange-circle-button:hover
        {
            color: Navy;
            text-decoration: none;
            border-color: #ff7536;
        }
        #btnsubmit
        {
            background-color:#E74C3C;
        }
    </style>
 
 <%--==============================================================Javascript===============================================================================--%> 
 <script type="text/javascript">

     $(document).ready(function () {
         debugger;

         getAttDetail();

         $('#autotable').hide();

     });

     function getAttDetail() {
         debugger;
         $.ajax({
             type: "POST",
             data: "{}",
             url: "StaffAttendance.aspx/getAttDetail",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 assignval(msg);
             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                 });
                 return;
             }

         });
     }


     function assignval(msg) {
         //$("#totalJan").html(JSON.parse(msg.d)[0].TotalDays);
         
         $("#totalJan").html(JSON.parse(msg.d)[0].TotalDays);
         $("#PJan").html(JSON.parse(msg.d)[0].PresentDays + ' Present');
         $("#AJan").html(JSON.parse(msg.d)[0].AbsentDays + ' Absent');


         $("#totalFeb").html(JSON.parse(msg.d)[1].TotalDays);
         $("#PFeb").html(JSON.parse(msg.d)[1].PresentDays + ' Present');
         $("#AFeb").html(JSON.parse(msg.d)[1].AbsentDays + ' Absent');

         $("#totalMar").html(JSON.parse(msg.d)[2].TotalDays);
         $("#PMar").html(JSON.parse(msg.d)[2].PresentDays + ' Present');
         $("#AMar").html(JSON.parse(msg.d)[2].AbsentDays + ' Absent');


         $("#totalApr").html(JSON.parse(msg.d)[3].TotalDays);
         $("#PApr").html(JSON.parse(msg.d)[3].PresentDays + ' Present');
         $("#AApr").html(JSON.parse(msg.d)[3].AbsentDays + ' Absent');


         $("#totalMay").html(JSON.parse(msg.d)[4].TotalDays);
         $("#PMay").html(JSON.parse(msg.d)[4].PresentDays + ' Present');
         $("#AMay").html(JSON.parse(msg.d)[4].AbsentDays + ' Absent');


         $("#totalJun").html(JSON.parse(msg.d)[5].TotalDays);
         $("#PJun").html(JSON.parse(msg.d)[5].PresentDays + ' Present');
         $("#AJun").html(JSON.parse(msg.d)[5].AbsentDays + ' Absent');

         $("#totalJul").html(JSON.parse(msg.d)[6].TotalDays);
         $("#PJul").html(JSON.parse(msg.d)[6].PresentDays + ' Present');
         $("#AJul").html(JSON.parse(msg.d)[6].AbsentDays + ' Absent');


         $("#totalAug").html(JSON.parse(msg.d)[7].TotalDays);
         $("#PAug").html(JSON.parse(msg.d)[7].PresentDays + ' Present');
         $("#AAug").html(JSON.parse(msg.d)[7].AbsentDays + ' Absent');


         $("#totalSep").html(JSON.parse(msg.d)[8].TotalDays);
         $("#PSep").html(JSON.parse(msg.d)[8].PresentDays + ' Present');
         $("#ASep").html(JSON.parse(msg.d)[8].AbsentDays + ' Absent');

         $("#totalOct").html(JSON.parse(msg.d)[9].TotalDays);
         $("#POct").html(JSON.parse(msg.d)[9].PresentDays + ' Present');
         $("#AOct").html(JSON.parse(msg.d)[9].AbsentDays + ' Absent');

         $("#totalNov").html(JSON.parse(msg.d)[10].TotalDays);
         $("#PNov").html(JSON.parse(msg.d)[10].PresentDays + ' Present');
         $("#ANov").html(JSON.parse(msg.d)[10].AbsentDays + ' Absent');


         $("#totalDec").html(JSON.parse(msg.d)[11].TotalDays);
         $("#PDec").html(JSON.parse(msg.d)[11].PresentDays + ' Present');
         $("#ADec").html(JSON.parse(msg.d)[11].AbsentDays + ' Absent');
     }

     function GetRecord(control) {
         debugger;
         $('#autotable').show();
         var abc = control.id;

         $.ajax({
             type: "POST",
             data: "{id:" + abc + "}",
             url: "StaffAttendance.aspx/getDetailedData",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 if (msg.d.length > 0) {
                     debugger;
                     addTableRow('#autotable', msg);
                 }
             },
             error: function (msg) {
                 alert('Error Occured');
             }
         });
     }


     function addTableRow(jQtable, msg) {
         deleteRow('autotable');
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

                 for (var i = 0; i < n; i++) {
                     debugger;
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


 </script>

 <%--==============================================================HTML===============================================================================--%> 
    <table style="width:100%;color:Black;font-weight:bold;margin-top:50px;" id="table1" align="center"
        border="0" cellspacing="2">
     
     <%--==============================================================row 1===============================================================================--%> 
      <tr align="center">

      <td>
      <table style="width:35%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="1" align="center"
      border="0" onclick="GetRecord(this);">  
      <tr>
      <td align="center" >Jan</td>
      <td align="center" id="totalJan"></td>
      </tr>
      <tr>
      <td align="center" id="PJan"></td>
      <td align="center" id="AJan"></td>      
      </tr>
      </table>
      </td>

      <td>
      <table style="width: 35%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="2" align="center"
      border="0" onclick="GetRecord(this);">  
      <tr>
      <td align="center">Feb</td>
      <td align="center" id="totalFeb"></td>
      </tr>
      <tr>
      <td align="center" id="PFeb"></td>
      <td align="center" id="AFeb"></td>         
      </tr>
      </table>
      </td>

      <td>
      <table style="width: 35%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="3" align="center"
      border="0" onclick="GetRecord(this);">  
      <tr>
      <td align="center">Mar</td>
      <td align="center" id="totalMar"></td>
      </tr>
      <tr>
      <td align="center" id="PMar"></td>
      <td align="center" id="AMar"></td>      
      </tr>
      </table>
      </td>

      <td>
      <table style="width: 35%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="4" align="center"
      border="0" onclick="GetRecord(this);">  
      <tr>
      <td align="center">Apr</td>
      <td align="center" id="totalApr"></td>
      </tr>
      <tr>
      <td align="center" id="PApr"></td>
      <td align="center" id="AApr"></td>      
      </tr>
      </table>
      </td>

      </tr>

    
<%--==============================================================row 2===============================================================================--%> 

 <tr align="center">

      <td>
      <table style="width: 35%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="5" align="center"
      border="0" onclick="GetRecord(this);">  
      <tr>
      <td align="center">May</td>
      <td align="center" id="totalMay"></td>
      </tr>
      <tr>
      <td align="center" id="PMay"></td>
      <td align="center" id="AMay"></td>      
      </tr>
      </table>
      </td>

      <td>
      <table style="width: 35%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="6" align="center"
      border="0" onclick="GetRecord(this);">  
      <tr>
      <td align="center">Jun</td>
      <td align="center" id="totalJun"></td>
      </tr>
      <tr>
      <td align="center" id="PJun"></td>
      <td align="center" id="AJun"></td>      
      </tr>
      </table>
      </td>

      <td>
      <table style="width: 35%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="7" align="center"
      border="0" onclick="GetRecord(this);">  
      <tr>
      <td align="center">July</td>
      <td align="center" id="totalJul"></td>
      </tr>
      <tr>
      <td align="center" id="PJul"></td>
      <td align="center" id="AJul"></td>      
      </tr>
      </table>
      </td>

      <td>
      <table style="width: 35%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="8" align="center"
      border="0" onclick="GetRecord(this);">  
      <tr>
      <td align="center">Aug</td>
      <td align="center" id="totalAug"></td>
      </tr>
      <tr>
      <td align="center" id="PAug"></td>
      <td align="center" id="AAug"></td>      
      </tr>
      </table>
      </td>

      </tr>

<%--==============================================================row 3===============================================================================--%> 



 <tr align="center">

      <td>
      <table style="width: 35%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="9" align="center"
      border="0" onclick="GetRecord(this);">  
      <tr>
      <td align="center">Sep</td>
      <td align="center" id="totalSep"></td>
      </tr>
      <tr>
      <td align="center" id="PSep"></td>
      <td align="center" id="ASep"></td>      
      </tr>
      </table>
      </td>

      <td>
      <table style="width: 35%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="10" align="center"
      border="0" onclick="GetRecord(this);">  
      <tr>
      <td align="center">Oct</td>
      <td align="center" id="totalOct"></td>
      </tr>
      <tr>
      <td align="center" id="POct"></td>
      <td align="center" id="AOct"></td>      
      </tr>
      </table>
      </td>

      <td>
      <table style="width: 35%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="11" align="center"
      border="0" onclick="GetRecord(this);">  
      <tr>
      <td align="center">Nov</td>
      <td align="center" id="totalNov"></td>
      </tr>
      <tr>
      <td align="center" id="PNov"></td>
      <td align="center" id="ANov"></td>      
      </tr>
      </table>
      </td>

      <td>
      <table style="width: 35%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="12" align="center"
      border="0" onclick="GetRecord(this);">  
      <tr>
      <td align="center">Dec</td>
      <td align="center" id="totalDec"></td>
      </tr>
      <tr>
      <td align="center" id="PDec"></td>
      <td align="center" id="ADec"></td>      
      </tr>
      </table>
      </td>

      </tr>




    </table>


       <table style="width: 40%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="autotable" align="center"
      border="0">  
      <tr>
      <td>Sr No.</td>
      <td>Date</td>
      <td>Attendance</td>
      </tr>
       </table>
 <%--==============================================================HTML Ends Here===============================================================================--%>   
</asp:Content>





