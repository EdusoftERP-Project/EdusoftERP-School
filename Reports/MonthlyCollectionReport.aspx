<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="MonthlyCollectionReport.aspx.cs" Inherits="Reports_MonthlyCollectionReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script type="text/javascript" src="../Javascript/dateInputmask.js"></script>
    <script type="text/javascript" src="../Javascript/jquery.alerts.js"></script>
    <script type="text/javascript" language="javascript">

        $(document).ready(function () {
            //           
            $('#wait').hide(); 
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#preprimary').hide();
            $('#preprimary99').hide();
            $('#primary').hide();
            $('#total').hide();
            $('#tdcash').empty();
            $('#tdcheque').empty();
            $('#tdonline').empty();
            $('#tddd').empty();
            $('#tdcard').empty();
            $('#tdtotal').empty();
            $('#secondary').hide();
            $('#kindergarden').hide();
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            fngetbatchcode("3");
            fngetbatchcode("3");
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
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
            $("#txtenddate").blur(function () {
                if ($("#txtenddate")[0].value != "") {
                    if ($("#txtstartdate")[0].value == "") {
                        jAlert('Please Enter start date', 'Enter Start Date', function (r) {
                            $("#txtstartdate").focus();
                        });
                    }
                    else {
                        return validateDate($("#txtenddate")[0].value, $("#txtenddate"));
                    }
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

        function ShowmodaldialogueBox() {
            $('#wait').show();
            debugger;
             $.ajax({
               type: "POST",
               data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
               url: "MonthlyCollectionReport.aspx/ViewFile",
                 contentType: "application/json;charset=utf-8",
                 dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=collectionRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                 },
                 error: function () {
                     // alert(msg.d);
                     $('#btndownload').attr('disabled', 'disabled');
                     $('#btnview').attr('disabled', 'disabled');
                     $('#wait').hide();
                 }
             });
         }
        function fngetdata1() {
            debugger;
            $('#wait').show();
            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                preprimary99(1);
                primary(2);
                secondary(3);
                kindergarden(4);

                //preprimary(1);


                final();
            }

            else {

            }
                                    $('#tabletotal').hide();
                                    $('#btnview').prop('disabled', null);
                                    $('#btndownload').prop('disabled', null);
                                    $('#btnsubmit').prop('disabled', 'disabled');
                                 
   }


   function fngetdata() {
      

       debugger;

       if ($("#ddlmonthfrom")[0].value == "0") {
           jAlert('Please select Month From', 'Select Month From', function (r) {
               $("#ddlmonthfrom").focus();
           });
       }

       else if ($("#ddlmonthto")[0].value == "0") {
           jAlert('Please select Month To', 'Select Month To', function (r) {
               $("#ddlmonthto").focus();
           });
       }

       else {
           $('#wait').show();
           deleteRow('autocompleteTable');

           $('#tabletotal').hide();
           $.ajax({
               type: "POST",
               data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',MonthFrom:'" + $('#ddlmonthfrom').val() + "',MonthTo:'" + $('#ddlmonthto').val() + "'}",
               url: "MonthlyCollectionReport.aspx/getfinal",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   debugger;
                   if (msg != "null" && msg != null) {
                       if (msg.d != "null" && msg.d != null) {
                           if (msg.d.length > 0) {
                               if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                                   preprimary99(1);
                                   primary(2);
                                   secondary(3);
                                   kindergarden(4);
                                   final();
                                   $('#tabletotal').hide();
                                   $('#autocompleteTable').hide();
                                   $('#btnview').prop('disabled', null);
                                   $('#btndownload').prop('disabled', null);
                                   $('#wait').hide();
                               }
                               else {

                                   addTableRow('#autocompleteTable', msg);
                                   $('#wait').hide();
                                   $('#tabletotal').hide();
                                   //$('#tdamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee + ".00";
                                   $('#preprimary99').hide();
                                   $('#jrcollege').hide();
                                   $('#primary').hide();
                                   $('#secondary').hide();
                                   $('#kindergarden').hide();
                                   $('#total').hide();
                                   // fngetdataofRefund();
                                   //enable download button
                                   $('#btndownload').prop('disabled', null);
                                   $('#btnview').prop('disabled', null);
                                   //  $('#wait').hide();
                               }


                           } else {

                               $('#tabletotal').hide();
                              // $('#tdamount')[0].innerHTML = "";

                               $('#btndownload').attr('disabled', 'disabled');
                               $('#btnview').attr('disabled', 'disabled');
                               $('#wait').hide();
                               jAlert('Record is not there.', 'Information Message', function (r) {
                                   $('#txtstartdate').focus();

                               });
                           }
                       }
                       else {

                           $('#tabletotal').hide();
                           $('#tdamount')[0].innerHTML = "";

                           $('#btndownload').attr('disabled', 'disabled');
                           $('#btnview').attr('disabled', 'disabled');
                           $('#wait').hide();
                           jAlert('Record is not there.', 'Information Message', function (r) {
                               $('#txtstartdate').focus();

                           });
                       }
                   }
               },

               error: function (msg) {
                   alert(msg.d);
                   $('#btndownload').attr('disabled', 'disabled');
                   $('#btnview').attr('disabled', 'disabled');
                   //   $('#wait').hide();
               }
           });
       }
   }

   function addTableRow(jQtable, msg) {
       debugger;
       //            $('#btnaddmobile').css('display', 'inline');
       //            $('#btnaddemail').css('display', 'inline');
       var table = document.getElementById(jQtable.replace('#', ''));
       jQtable = $(jQtable);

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
                           tds += "<td style='width:10%;'align='center'>";
                           tds += count;
                           tds += "</td>";
                           break;

                       case 1:
                           tds += "<td style='width:20%;' align='left' >";
                           tds += msg.d[z].Date + "-" + msg.d[z].PassYear;
                           tds += "</td>";
                           break;
                       case 2:
                           tds += "<td style='width:10%;' align='right' >";
                           tds += msg.d[z].Source;
                           tds += "</td>";
                           break;
                       case 3:
                           tds += "<td style='width:10%;'align='right' >";
                           tds += msg.d[z].Destination;
                           tds += "</td>";
                           break;
                       case 4:
                           tds += "<td style='width:10%;'align='right' >";
                           tds += msg.d[z].ExamType;
                           tds += "</td>";
                           break;
                       case 5:
                           tds += "<td style='width:10%;' align='right' >";
                           tds += msg.d[z].DanceType;
                           tds += "</td>";
                           break;
                       case 6:
                           tds += "<td style='width:10%;'align='right' >";
                           tds += msg.d[z].Code;
                           tds += "</td>";
                           break;
                       case 7:
                           tds += "<td style='width:10%;'align='right' >";
                           tds += msg.d[z].TotalBatchFee + ".00";
                           tds += "</td>";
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
                       tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;";
                       tds += "</td>";
                       break;
                   case 1:
                       tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].Total_Month_Fee) + ".00";
                       tds += "</td>";
                       break;
                   case 2:
                       tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalNoofMonth) + ".00";
                       tds += "</td>";
                       break;

                   case 3:
                       tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                       tds += "</td>";
                       break;
                   case 4:
                       tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
                       tds += "</td>";
                       break;
                   case 5:
                       tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandAdmission) + ".00";
                       tds += "</td>";
                       break;
                   case 6:
                       tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFeeNEW) + ".00";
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
         
            function addTableRowTotal(jQtable, msg) {
            debugger;
            //            $('#btnaddmobile').css('display', 'inline');
            //            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length-1;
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
                                tds += "<td style='width:5px;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Date + "-" + msg.d[z].PassYear;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                            
                            case 4:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].ExamType;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].DanceType;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:9px;'align='right' >";
                                tds += msg.d[z].Code;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:9px;'align='right' >";
                                     tds += msg.d[z].TotalBatchFee + ".00";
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;";
                            tds += "</td>";
                            break;
                        
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>CASH&emsp;&nbsp;" + (msg.d[msg.d.length - 1].Total_Month_Fee) + ".00";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>CHEQUE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalNoofMonth) + ".00";
                            tds += "</td>";
                            break;
                        
                        case 3:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>PAY ORDER&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>CARD&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>ONLINE&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandAdmission) + ".00";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>TOTAL&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFeeNEW) + ".00";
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


        function addTableRowprimary(jQtable, msg) {
            debugger;
            //            $('#btnaddmobile').css('display', 'inline');
            //            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length - 1;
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
                                tds += "<td style='width:5px;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Date + "-" + msg.d[z].PassYear;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].ExamType;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].DanceType;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].Code;
                                tds += "</td>";
                                break;

                            case 7:
                                tds += "<td style='width:9px;'align='right' >";
                                tds += msg.d[z].TotalBatchFee + ".00";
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].Total_Month_Fee) + ".00";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalNoofMonth) + ".00";
                            tds += "</td>";
                            break;
                        
                        case 3:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandAdmission) + ".00";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFeeNEW) + ".00";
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
        
            
            function addTableRowkindergarden(jQtable, msg) {
            debugger;
            //            $('#btnaddmobile').css('display', 'inline');
            //            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) { 
                var count = table.rows.length-1;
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
                                tds += "<td style='width:5px;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Date + "-" + msg.d[z].PassYear;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].ExamType;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].DanceType;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].Code;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:9px;'align='right' >";
                                  tds += msg.d[z].TotalBatchFee + ".00";
                                tds += "</td>";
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].Total_Month_Fee) + ".00";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalNoofMonth) + ".00";
                            tds += "</td>";
                            break;
                        
                        case 3:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandAdmission) + ".00";
                            tds += "</td>";
                            break; 
                        case 6:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFeeNEW) + ".00";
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



        function addTablepreprimary99(jQtable, msg) {
            debugger;
            //            $('#btnaddmobile').css('display', 'inline');
            //            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length - 1;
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
                                tds += "<td style='width:5px;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Date + "-" + msg.d[z].PassYear;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].ExamType;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].DanceType;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].Code;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:9px;'align='right' >";
                                tds += msg.d[z].TotalBatchFee + ".00";
                                tds += "</td>";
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].Total_Month_Fee) + ".00";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalNoofMonth) + ".00";
                            tds += "</td>";
                            break;
                        
                        case 3:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandAdmission) + ".00";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFeeNEW) + ".00";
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










           function addTableRowsecondary(jQtable, msg) {
            debugger;
            //            $('#btnaddmobile').css('display', 'inline');
            //            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) { 
                var count = table.rows.length-1;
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
                                tds += "<td style='width:5px;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Date + "-" + msg.d[z].PassYear;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].ExamType;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].DanceType;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].Code;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:9px;'align='right' >";
                                tds += msg.d[z].TotalBatchFee + ".00";
                                tds += "</td>";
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].Total_Month_Fee) + ".00";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalNoofMonth) + ".00";
                            tds += "</td>";
                            break;
                        
                        case 3:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandAdmission) + ".00";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='font-weight:bold;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFeeNEW) + ".00";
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
            function addTableRowpreprimary(jQtable, msg) {
            debugger;
            //            $('#btnaddmobile').css('display', 'inline');
            //            $('#btnaddemail').css('display', 'inline');
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                debugger;
                var count = table.rows.length - 1;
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
                                tds += "<td style='width:5px;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:60px;' align='left' >";
                                tds += msg.d[z].Date + "-" + msg.d[z].PassYear;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5px;' align='right' >";
                                tds += msg.d[z].Source;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].Destination;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].ExamType;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].DanceType;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10px;'align='right' >";
                                tds += msg.d[z].Code;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:9px;'align='right' >";
                                tds += msg.d[z].TotalBatchFee + ".00";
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
          
//            var table = document.getElementById(jQtable.replace('#', ''));
//            jQtable = $(jQtable);

//            for (var z = 0; z < msg.d.length; z++) {
//                var count = table.rows.length-1;
//                jQtable.each(function () {
//                    var $table = $(this);
//                    var n = $('tr:last td', this).length + 1;
//                    var tds;
//                    if (((count) % 2) === 0)
//                        tds = "<tr class='odd'>";
//                    else
//                        tds = "<tr class='even'>";
//                    for (var i = 0; i < n; i++) {
//                        switch (i) {
//                            case 0:
//                                tds += "<td style='width:5px;'align='center'>";
//                                tds += count;
//                                tds += "</td>";
//                                break;

//                            case 1:
//                                tds += "<td style='width:60px;' align='right' >";
//                                tds += msg.d[z].Date;
//                                tds += "</td>";
//                                break;
//                            case 2:
//                                tds += "<td style='width:5px;' align='right' >";
//                                tds += msg.d[z].Source;
//                                tds += "</td>";
//                                break;
//                            case 3:
//                                tds += "<td style='width:10px;'align='right' >";
//                                tds += msg.d[z].Destination;
//                                tds += "</td>";
//                                break;
//                            case 4:
//                                tds += "<td style='width:10px;'align='right' >";
//                                tds += msg.d[z].Code;
//                                tds += "</td>";
//                                break;
//                            case 5:
//                                tds += "<td style='width:9px;'align='right' >";
//                                tds += msg.d[z].TotalBatchFee + ".00";
//                                tds += "</td>";
//                                break;
////                           
//                        }
//                    }
//                    tds += '</tr>';

//                    if ($('tbody', this).length > 0) {
//                        $('tbody', this).append(tds);
//                    }
//                    else {
//                        $(this).append(tds);
//                    }
//                });
            }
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
                            tds += "<td style='font-weight:bold;' colspan='2' align='center'>TOTAL&emsp;&nbsp;";
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].Total_Month_Fee) + ".00";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalNoofMonth) + ".00";
                            tds += "</td>";
                            break;
                        
                        case 3:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandMonth) + ".00";
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalFeeNEW) + ".00";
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
       
             function preprimary(chk) {
                 debugger;
                 deleteRow('preprimary');
            $.ajax({
                type: "POST",
                url: "MonthlyCollectionReport.aspx/getpreprimary",
              //  data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                data: "{ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',MonthFrom:'" + $('#ddlmonthfrom').val() + "',MonthTo:'" + $('#ddlmonthto').val() + "'}",
               
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {

                        $('#kindergarden').show();
                        //$('#total').show();
                        //$('#autocompleteTable').hide();
                        addTableRowpreprimary('#kindergarden', msg);
                        $('#btndownload').attr('disabled', false);
                        $('#btnview').attr('disabled', false);                   
                    }
                    else {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                        deleteRow('preprimary');
                        $('#preprimary').hide();
                    }
                },
                error: function (msg) {
                    deleteRow('preprimary');
                }
            });
        }

        function final() {
            $.ajax({
                type: "POST",
                url: "MonthlyCollectionReport.aspx/getfinal",
              //  data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',MonthFrom:'" + $('#ddlmonthfrom').val() + "',MonthTo:'" + $('#ddlmonthto').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#tabletotal').show();
                        $('#tdcash')[0].innerHTML = (msg.d[msg.d.length - 1].Total_Month_Fee) + ".00";
                        $('#tdcheque')[0].innerHTML = (msg.d[msg.d.length - 1].TotalNoofMonth) + ".00";
                        $('#tdonline')[0].innerHTML = (msg.d[msg.d.length - 1].GrandAdmission) + ".00";
                        $('#tddd')[0].innerHTML = (msg.d[msg.d.length - 1].GrandExam) + ".00";
                        $('#tdcard')[0].innerHTML = (msg.d[msg.d.length - 1].GrandDance) + ".00";

                        $('#tdtotal')[0].innerHTML = (msg.d[msg.d.length - 1].TotalFeeNEW) + ".00";
                        $('#btndownload').attr('disabled', false);
                        $('#btnview').attr('disabled', false);
                        $('#wait').hide();
                    }
                    else {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                        $('#primary').hide();
                        deleteRow('primary');
                        $('#wait').hide();
                    }
                },
                error: function (msg) {
                    deleteRow('primary');
                    $('#wait').hide();
                }
            });
        }

   
        function primary(chk) {
            $.ajax({
                type: "POST",
                url: "MonthlyCollectionReport.aspx/getprimary",
               // data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                data: "{ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',MonthFrom:'" + $('#ddlmonthfrom').val() + "',MonthTo:'" + $('#ddlmonthto').val() + "'}",
               
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#primary').show();
                        $('#total').show();
                        $('#autocompleteTable').hide();
                        addTableRowprimary('#primary', msg);
                        $('#btndownload').attr('disabled', false);
                        $('#btnview').attr('disabled', false);
                        //deleteRow('primary');
                    }
                    else {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                        $('#primary').hide();
                        deleteRow('primary');
                    }
                },
                error: function (msg) {
                    deleteRow('primary');
                 }
            });
        }
        function secondary(chk) {
            debugger;
            $.ajax({
                type: "POST",
                url: "MonthlyCollectionReport.aspx/getsecondary",
               // data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                data: "{ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',MonthFrom:'" + $('#ddlmonthfrom').val() + "',MonthTo:'" + $('#ddlmonthto').val() + "'}",
               
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#secondary').show();
                      //  $('#total').show();
                      //  $('#autocompleteTable').hide();
                        addTableRowsecondary('#secondary', msg);
                        $('#btndownload').attr('disabled', false);
                        $('#btnview').attr('disabled', false);
                        //deleteRow('secondary');
                    }
                    else {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                        $('#secondary').hide();
                        deleteRow('secondary');
                    }
                },
                error: function (msg) {
                    deleteRow('secondary');
                }
            });
        }


        function preprimary99(chk) {
            debugger;
            $.ajax({
                type: "POST",
                url: "MonthlyCollectionReport.aspx/getpreprimary",
              //  data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                data: "{ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',MonthFrom:'" + $('#ddlmonthfrom').val() + "',MonthTo:'" + $('#ddlmonthto').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#preprimary99').show();
                        //  $('#total').show();
                        //  $('#autocompleteTable').hide();
                        addTablepreprimary99('#preprimary99', msg);
                        $('#btndownload').attr('disabled', false);
                        $('#btnview').attr('disabled', false);
                        //deleteRow('secondary');
                    }
                    else {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                        $('#preprimary99').hide();
                        deleteRow('preprimary99');
                    }
                },
                error: function (msg) {
                    deleteRow('preprimary99');
                }
            });
        }


        function kindergarden(chk) {
            debugger;
            $.ajax({
                type: "POST",
                url: "MonthlyCollectionReport.aspx/getkinder",
              //  data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
                data: "{ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "',MonthFrom:'" + $('#ddlmonthfrom').val() + "',MonthTo:'" + $('#ddlmonthto').val() + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        $('#kindergarden').show();
                        $('#autocompleteTable').hide();
                        $('#kindergarden').show();
                        addTableRowkindergarden('#kindergarden', msg);
                        $('#btndownload').attr('disabled', false);
                        $('#btnview').attr('disabled', false);
                        //deleteRow('kindergarden');
                    }
                    else {
                        $('#btndownload').attr('disabled', 'disabled');
                        $('#btnview').attr('disabled', 'disabled');
                        $('#kindergarden').hide();
                        deleteRow('kindergarden');
                    }
                },
                error: function (msg) {
                    deleteRow('kindergarden');
                }
            });
        }
        function fngetdataexcel() {
            if ($('#ddlbatch option:selected').text() == "YYY" || $('#ddlbatch option:selected').text() == "Select") {
                window.location = "MonthlyCollectionReport.aspx?Heading=Monthly Collection Report&Name=Monthly Collection Reports (ALL)";
            }
            else {
                window.location = "MonthlyCollectionReport.aspx?Heading=Monthly Collection Report&Name=Monthly Collection Reports";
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
<input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Reports >> Monthly Collection Report </span>
    <div class="header" style="padding-left: 38%; background-color: #060613">
    </div>
    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr style="display:none;">
                <td class="Label" align="right" style="width: 30%;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
            </tr>

            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Section
                </td>
                <td style="width: 10%;">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    Standard
                </td>
                <td align="left">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
            </tr>
            <tr style="display:none;">
                <td align="right" class="Label" style="width: 30%;">
                    Division
                </td>
                <td>
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                 
            </tr>

             <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Month From 
                </td>
                <td style="width: 10%;">
                    <select id="ddlmonthfrom" style="width: 140px;"  class="form-control input-sm">
                        <option value="0">SELECT</option>
                        <option value="06">June</option>
                        <option value="07">July</option>
                        <option value="08">August</option>
                        <option value="09">September</option>
                        <option value="10">October</option>
                        <option value="11">November</option>
                        <option value="12">December</option>
                        <option value="01">January</option>
                        <option value="02">February</option>
                        <option value="03">March</option>
                        <option value="04">April</option>
                        <option value="05">May</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    Month To
                </td>
                <td align="left">
                    <select id="ddlmonthto" style="width: 140px;" class="form-control input-sm">
                        <option value="0">SELECT</option>
                        <option value="06">June</option>
                        <option value="07">July</option>
                        <option value="08">August</option>
                        <option value="09">September</option>
                        <option value="10">October</option>
                        <option value="11">November</option>
                        <option value="12">December</option>
                        <option value="01">January</option>
                        <option value="02">February</option>
                        <option value="03">March</option>
                        <option value="04">April</option>
                        <option value="05">May</option>
                    </select>
                </td>
            </tr>


            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />

                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"  onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="fngetdataexcel();"  disabled="disabled" />

                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
             <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
       <%-- <p style="padding-left: 85px; font-weight: bold;">
            TU/CM/T-II/EX/IN = Tuition/Computer/Term-II/Exam/Installment</p>--%>

        
        <%-- <div>--%>
      
         <%--<table id="preprimary" class="data-table" align="center" style="width: 90%;">
            <tr>
                <td align="center" colspan="9" style="background-color: #D6E5F5;">
                    <strong>PREPRIMARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 10%; text-align: center;">
                    <b>Sr No</b>
                </td>
                <td style="width: 20%; text-align: center;">
                    <b>Date</b>
                </td>
                <td style="width: 20%; text-align: center;">
                    <b>Cash</b>
                </td>
                <td style="width: 20%; text-align: center;">
                    <b>Cheque</b>
                </td>
                   <td style="width: 10%; text-align: center;">
                    <b>Online</b>
                </td>
                <td style="width: 20%; text-align: center;">
                    <b>Total</b>
                </td>
                 </tr>
        </table>--%>

         <table id="autocompleteTable" class="data-table" align="center" style="width: 90%;">
            
            <tr>
         <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Sr No</b>
                </td>
                <td style="width: 20%; text-align: center; color:Blue;">
                    <b>Month</b>
                </td>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Cash</b>
                </td>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Cheque</b>
                </td>
                   
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Pay Oder</b>
                </td>
                   <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Card</b>
                </td>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Online</b>
                </td>
                <td style="width: 20%; text-align: center; color:Blue;">
                    <b>Total</b>
                </td>
                 </tr>
        </table>
        <br />

           <table id="preprimary99" class="data-table" align="center" style="width: 90%;">
            <tr>
                <td align="center" colspan="9" style="background-color: #D6E5F5;">
                    <strong>PRE-PRIMARY</strong>
                </td>
            </tr>
            <tr>
         <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Sr No</b>
                </td>
                <td style="width: 20%; text-align: center; color:Blue;">
                    <b>Month</b>
                </td>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Cash</b>
                </td>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Cheque</b>
                </td>
                   
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Pay Oder</b>
                </td>
                   <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Card</b>
                </td>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Online</b>
                </td>
                <td style="width: 20%; text-align: center; color:Blue;">
                    <b>Total</b>
                </td>
                 </tr>
        </table>
        <br />
         <table id="primary" class="data-table" align="center" style="width: 90%;">
            <tr>
                <td align="center" colspan="9" style="background-color: #D6E5F5;">
                    <strong>PRIMARY</strong>
                </td>
            </tr>
            <tr>
         <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Sr No</b>
                </td>
                <td style="width: 20%; text-align: center; color:Blue;">
                    <b>Month</b>
                </td>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Cash</b>
                </td>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Cheque</b>
                </td>
                   
                  <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Pay Oder</b>
                </td>
                   <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Card</b>
                </td>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Online</b>
                </td>
                <td style="width: 20%; text-align: center; color:Blue;">
                    <b>Total</b>
                </td>
                 </tr>
        </table>
        <br />
         <table id="secondary" class="data-table" align="center" style="width: 90%;">
            <tr>
                <td align="center" colspan="9" style="background-color: #D6E5F5;">
                    <strong>SECONDARY</strong>
                </td>
            </tr>
            <tr>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Sr No</b>
                </td>
                <td style="width: 20%; text-align: center; color:Blue;">
                    <b>Month</b>
                </td>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Cash</b>
                </td>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Cheque</b>
                </td>
                 
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Pay Oder</b>
                </td>
                 <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Card</b>
                </td>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Online</b>
                </td>
                <td style="width: 20%; text-align: center; color:Blue;">
                    <b>Total</b>
                </td>
                 </tr>
        </table>
       
        <br />
        <table id="kindergarden" class="data-table" align="center" style="width: 90%;">
            <tr>
                <td align="center" colspan="9" style="background-color: #D6E5F5;">
                    <strong>JR COLLEGE</strong>
                </td>
            </tr>
            <tr>
       <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Sr No</b>
                </td>
                <td style="width: 20%; text-align: center; color:Blue;">
                    <b>Month</b>
                </td>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Cash</b>
                </td>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Cheque</b>
                </td>
                   
                 <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Pay Oder</b>
                </td>
                   <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Card</b>
                </td>
                <td style="width: 10%; text-align: center; color:Blue;">
                    <b>Online</b>
                </td>
                <td style="width: 20%; text-align: center; color:Blue;">
                    <b>Total</b>
                </td>
                 </tr>
        </table>
        <%--</div>--%>
        <br />
        <table style="display: none;width:90%;" class="data-table" align="center"id="tabletotal">
            <tr>
                <td align="center" colspan="12" style="background-color: #D6E5F5;">
                    <strong>TOTAL</strong>
                </td>
            </tr>
      <tr>
      <td colspan="1" align="right" style='font-weight:bold;'>CASH</td><td colspan="1" id="tdcash" align="left"  style='font-weight:bold;'></td>
      <td colspan="1" align="right" style='font-weight:bold;'>CHEQUE</td><td colspan="1" id="tdcheque" align="left"  style='font-weight:bold;'></td>
       <td colspan="1" align="right" style='font-weight:bold;'>PAY ORDER</td><td colspan="1" id="tddd" align="left"  style='font-weight:bold;'></td>
       <td colspan="1" align="right" style='font-weight:bold;'>CARD</td><td colspan="1" id="tdcard" align="left"  style='font-weight:bold;'></td>
         <td colspan="1" align="right" style='font-weight:bold;'>ONLINE</td><td colspan="1" id="tdonline" align="left"  style='font-weight:bold;'></td>
     
      <td colspan="1" align="right" style='font-weight:bold;'>TOTAL</td><td colspan="1" id="tdtotal" align="left" style='font-weight:bold;'></td>
      </tr>
        </table>
          <%-- <table id="total" class="data-table" align="center" style="width: 100%;">
            <tr>
                <td align="center" colspan="10" style="background-color: #D6E5F5;">
                    <strong>TOTAL</strong>
                </td>
            </tr>
      <tr>
       <td colspan="1" align="right" style='font-weight:bold;'>CHEQUE</td><td colspan="2" id="tdcheque" align="left"  style='font-weight:bold;'></td>
       <td colspan="1" align="right" style='font-weight:bold;'>CASH</td><td colspan="2" id="tdcash" align="left"  style='font-weight:bold;'></td>
      <td colspan="1" align="right" style='font-weight:bold;'>TOTAL</td><td colspan="2" id="tdtotal" align="left" style='font-weight:bold;'></td>
      </tr>
        </table>--%>
             </div>

      <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>
    </div>


</asp:Content>

