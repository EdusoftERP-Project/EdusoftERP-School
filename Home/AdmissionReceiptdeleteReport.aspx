<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="AdmissionReceiptdeleteReport.aspx.cs" Inherits="Reports_AdmissionReceiptdeleteReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../fancyapps/lib/jquery.mousewheel-3.0.6.pack.js" type="text/javascript"></script>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5" media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            -box-shadow: 0 0 50px #222;
        }
    </style>
   
   <script language="javascript" type="text/javascript">


       $(document).ready(function () {
           debugger;
           $('#displaydetail').show();
           viewdata();
       });

       function viewdata() {
           debugger;
           //            var ListDetails = [$('#txtstudentCode')[0].value];
           //            var jsonText = JSON.stringify({ ilist: ListDetails });
           //          
           $.ajax
            ({
                type: "POST",
                url: "AdmissionReceiptdeleteReport.aspx/DisplayData",
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg != "null" && msg != null) {
                        debugger;
                        $('#displaydetail').show();
                        addData('#displaydetail', msg);
                    }
                }
            });


       }


       function addData(jQtable, msg) {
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
//                           case 3:
//                               tds += "<td align='center'   style='width:13%;'>";
//                               tds += msg.d[z].Applicant;
//                               tds += "</td>";
//                               break;
                           case 4:
                               tds += "<td align='center'  style='width:25%;' >";
                               tds += msg.d[z].Name;
                               tds += "</td>";
                               break;

                           case 5:
                               tds += "<td  align='center' style='width:20%;' >";
                               tds += msg.d[z].ReceiptNo;
                               tds += "</td>";
                               break;
                           case 6:
                               tds += "<td  align='center' style='width:20%;' >";
                               tds += msg.d[z].Classname;
                               tds += "</td>";
                               break;

//                           case 6:
//                               tds += "<td align='center' style='width:19%;' >";
//                               tds += msg.d[z].ContactNo;
//                               tds += "</td>";
//                               break;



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

   
   function fnListOfStudent() {
            debugger;

     

            $.ajax
            ({
                type: "POST",
                url: "AdmissionReceiptdeleteReport.aspx/CreateStudentListinHtml",
                data: "{}",
               
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    // getExcelFile(0);
                    // window.open('../reports/ReportViewer.aspx?FileName=BonafideCertificate.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    window.open('../reportfiles/Admin/StudentsList1.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (msg) {
                    jAlert('Error while creating file.', 'Error Message', function (r) {
                        $('#btnsubmit').focus();
                    });
                   // document.body.style.cursor = "default";
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnbtndownload').attr('disabled', 'disabled');
                }
            });
        }
   
   </script>

   <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Reports >> Admission Receipt Deleted Reports </span>
<div style="padding-left: 5%; background-color: #060613; height: 30px">
</div>

  <div style="padding-left: 5%; background-color: #060613; height: 30px">
        <table style="width: 80%; font-size: 16px;">
            <tr align="center">
          <td id="g6" style="width:50%; text-align:right; color:White; " >
                    <a href="AdmissionReceiptdeleteReport.aspx">
                        <input type="radio" value="1" id="rbtcomputer"  class="inputRadio"
                            name="menu" onclick="window.open('AdmissionReceiptdeleteReport.aspx','_self');" checked />&nbsp;&nbsp;Admission Fees&nbsp;&nbsp;</a>
                </td>
                <td id="g6"  style="width:50%; text-align:left; color:White; ">
                    <a href="installmentReceiptDeleteReport.aspx">
                        <input type="radio" value="2" id="rbtadditional" class="inputRadio" name="menu" onclick="window.open('installmentReceiptDeleteReport.aspx','_self');" />&nbsp;&nbsp;Installment Fees</a>&nbsp;&nbsp;
                </td>
              
              
            </tr>
        </table>
    </div>
<br />
         <table class="nav-justified" id="displaydetail" border="1">
             <tr>
                  <td align="center" >
                               Sr No</td>
                               <td align="center" >
                              Date</td>
                              <td align="center" >
                               User Name</td>
                           <%--<td align="center">
                               Student Code</td>--%>
                            <td align="center"  >
                              Student Name</td>
                              <td align="center"  >
                              Receipt No</td>
                            <td align="center"  >
                             Standard</td>
                          <%--  <td align="center"  >
                              Contact</td>--%>
               </tr>
         </table><br />
         <table> 
         <tr>
         <td style="padding-left:220%;">
         <input class="button btn-success" id="btndownload" value="Display" type="button" onclick=" fnListOfStudent();"/></td>
         </tr > 
         </table>

</asp:Content>

