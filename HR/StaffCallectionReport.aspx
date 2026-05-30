<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffCallectionReport.aspx.cs" Inherits="HR_StaffCallectionReport" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<%--
======================================javascript===================================================--%>
 <script type="text/javascript">

     $(document).ready(function () {
         debugger;
         $('#wait').hide();
         $('#txtfrom')[0].value = fngetDate();
         $("#txtfrom").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

         $('#txtto')[0].value = fngetDate();
         $("#txtto").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });


     });




     function fninsert() {
         $('#wait').show();
         $.ajax({
             type: "POST",
             url: "StaffCallectionReport.aspx/InsetMethod",
             data: "{startdate:'" + $("#txtfrom")[0].value + "',enddate:'" + $("#txtto")[0].value + "'}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 $("#btnsubmit").attr('disabled', true);
                 $("#btnview").attr('disabled', false);
                 $("#btndownload").attr('disabled', false);
                 
                 if (msg.d.length > 0) {
                     deleteRow('autocompleteTable1');
                     addTableRow('#autocompleteTable1', msg);
                     $('#wait').hide();
                 }
                 else {
                     jAlert('Record not found.', 'Message', function (r) {
                         $('#wait').hide();
                     });
                 }
             },
             error: function (msg) {
                 jAlert('Error Occured', 'Message', function (r) {
                     $('#wait').hide();
                 });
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

                 for (var i = 0; i <= n; i++) {
                     switch (i) {
                         case 0:
                             tds += "<td style='width:5%;'align='center'>";
                             tds += count;
                             tds += "</td>";
                             break;
                        
                         case 1:
                             tds += "<td style='width:10%;'align='left' >";
                             tds += msg.d[z].Date;
                             tds += "</td>";
                             break;
                         case 2:
                             tds += "<td style='width:5%;'align='left' >";
                             tds += msg.d[z].ID;
                             tds += "</td>";
                             break;
                         case 3:
                             tds += "<td style='width:10%;'align='left' >";2
                             tds += msg.d[z].Destination;
                             tds += "</td>";
                             break;
                         case 4:
                             tds += "<td style='width:20%;'align='left' >";
                             tds += msg.d[z].Name;
                             tds += "</td>";
                             break;
                         case 5:
                             tds += "<td style='width:40%;'align='left' >";
                             tds += msg.d[z].Remarks;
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

     function ShowmodaldialogueBox() {
         window.open('../reports/ReportViewer.aspx?FileName=StaffLeftReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
     }

  

    </script>
<%--
===========================================html================================================================--%>

   <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         HR >> Staff Left/Cancellation List  </span>--%>
    <div>
       <table style="width: 90%; font-family:Book Antiqua;" class="table table-bordered" id="table1" align="center" border="0" >
              <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
              Start Date
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtfrom"
                    placeholder="DD/MM/YYYY" />
            </td>
   
            <td class="style1" style="vertical-align: middle; text-align: center; padding-right: 10px;">
                  End Date
                <label style="color: Red; font-size: small; vertical-align: middle;"></label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 170px;" id="txtto"
                    placeholder="DD/MM/YYYY" />
            </td>

            </tr>
             <tr>
            <td colspan="5" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fninsert();" />
                    <input class="btn btn-primary" id="btnview" value="Print" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                       <input class="btn btn-primary" id="btndownload" value="Excel" type="button" onclick="window.location='StaffCallectionReport.aspx?Heading=Staff Cancellation Report&Name=Staff Cancellation Report'"
                        disabled="disabled" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="window.location.reload()='../HR/StaffCallectionReport.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            </table>
                    
            </div>

             <table id="autocompleteTable1" class="data-table" style="width: 90%; font-family:Book Antiqua;">
           <tr style="color:Blue;">
                <td style="width: 5%; display :none;">
                    <input id="Checkbox1" type="checkbox" />
                </td>
                <td style="width: 1%; font-weight: bold; font-size: small;">
                    Sr No
                </td>
               
                <td style="width: 10%; font-weight: bold; font-size: small;">
                   Date
                </td>
                <td style="width: 6%; font-weight: bold; font-size: small;">
                    Staff ID
                </td>
                <td style="width: 20%; font-weight: bold; font-size: small;">
                Designation
                </td>
                 <td style="width: 10%; font-weight: bold; font-size: small;">
                   Staff Name
                </td>            
                <td style="width: 30%; font-weight: bold; font-size: small;">
                Reason For Left
                </td>
                
            </tr>
        </table>
             
         <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: #000000;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>
    </div>
</asp:Content>

