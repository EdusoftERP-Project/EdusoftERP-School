<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="collectionreport.aspx.cs" Inherits="Reports_collectionreport" %>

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
                 url: "collectionReport.aspx/ViewFile",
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
        function fngetdata() {
            debugger;
            $('#wait').show();
            preprimary99(1);
            primary(2);
            secondary(3);
            kindergarden(4);
            
                                   //preprimary(1);
                                   
                           
                                    final();
                                    $('#tabletotal').hide();
                                    $('#btnview').prop('disabled', null);
                                    $('#btndownload').prop('disabled', null);
                                    $('#btnsubmit').prop('disabled', 'disabled');
                                 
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
                           tds += "<td style='width:10%;' align='left' >";
                           tds += msg.d[z].Date;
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
                           tds += msg.d[z].Code;
                           tds += "</td>";
                           break;
                       case 5:
                           tds += "<td style='width:10%;display:none;' align='right' >";
                           tds += msg.d[z].ExamType;
                           tds += "</td>";
                           break;
                       case 6:
                           tds += "<td style='width:10%;'align='right' >";
                           tds += msg.d[z].DanceType;
                           tds += "</td>";
                           break;
                       case 7:
                           tds += "<td style='width:10%;'align='right' >";
                           tds += msg.d[z].TotalBatchFee;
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
                                tds += "<td style='width:10%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:10%;' align='left' >";
                                tds += msg.d[z].Date;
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
                                tds += msg.d[z].Code;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;display:none;' align='right' >";
                                tds += msg.d[z].ExamType;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:10%;'align='right' >";
                                tds += msg.d[z].DanceType;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:10%;'align='right' >";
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
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>CHEQUE/DD&emsp;&nbsp;" + (msg.d[msg.d.length - 1].TotalNoofMonth) + ".00";
                            tds += "</td>";
                            break;
                        
                        case 3:
                            tds += "<td style='font-weight:bold;display:none;' colspan='1' align='center'>DD&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='font-weight:bold;' colspan='1' align='center'>UPI&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandDance) + ".00";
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
                                tds += "<td style='width:10%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:10%;' align='left' >";
                                tds += msg.d[z].Date;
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
                                tds += "<td style='width:10%;display:none;'align='right' >";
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
                            tds += "<td style='font-weight:bold;display:none;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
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
                                tds += "<td style='width:10%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:10%;' align='left' >";
                                tds += msg.d[z].Date;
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
                                tds += "<td style='width:10%;display:none;'align='right' >";
                                tds += msg.d[z].ExamType;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='right' >";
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
                            tds += "<td style='font-weight:bold;display:none;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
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
                                tds += "<td style='width:10%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:10%;' align='left' >";
                                tds += msg.d[z].Date;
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
                                tds += "<td style='width:10%;display:none;'align='right' >";
                                tds += msg.d[z].ExamType;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='right' >";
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
                            tds += "<td style='font-weight:bold;display:none;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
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
                                tds += "<td style='width:10%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:10%;' align='left' >";
                                tds += msg.d[z].Date;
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
                                tds += "<td style='width:10%;display:none;'align='right' >";
                                tds += msg.d[z].ExamType;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='right' >";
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
                            tds += "<td style='font-weight:bold;display:none;' colspan='1' align='right'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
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
                                tds += "<td style='width:10%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;

                            case 1:
                                tds += "<td style='width:10%;' align='left' >";
                                tds += msg.d[z].Date;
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
                                tds += "<td style='width:10%;display:none;'align='right' >";
                                tds += msg.d[z].ExamType;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='right' >";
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
                            tds += "<td style='font-weight:bold;display:none;' colspan='1' align='center'>&emsp;&nbsp;" + (msg.d[msg.d.length - 1].GrandExam) + ".00";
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
                url: "collectionreport.aspx/getpreprimary",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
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
                        //$('#btndownload').attr('disabled', 'disabled');
                        //$('#btnview').attr('disabled', 'disabled');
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
                url: "collectionreport.aspx/getfinal",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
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
                    //else {
                    //    $('#btndownload').attr('disabled', 'disabled');
                    //    $('#btnview').attr('disabled', 'disabled');
                    //    $('#primary').hide();
                    //    deleteRow('primary');
                    //    $('#wait').hide();
                    //}
                    else {
                        jAlert('Record not found.', 'Information Message', function (r) {
                            $('#wait').hide();
                            $('#btnsubmit').attr('disabled', false);
                            $('#btndownload').attr('disabled', 'disabled');
                            $('#btnview').attr('disabled', 'disabled');
                            $('#primary').hide();
                            deleteRow('primary');
                        });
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
                url: "collectionreport.aspx/getprimary",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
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
                        //$('#btndownload').attr('disabled', 'disabled');
                        //$('#btnview').attr('disabled', 'disabled');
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
                url: "collectionreport.aspx/getsecondary",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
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
                        //$('#btndownload').attr('disabled', 'disabled');
                        //$('#btnview').attr('disabled', 'disabled');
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
                url: "collectionreport.aspx/getpreprimary",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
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
                        //$('#btndownload').attr('disabled', 'disabled');
                        //$('#btnview').attr('disabled', 'disabled');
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
                url: "collectionreport.aspx/getkinder",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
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
                        //$('#btndownload').attr('disabled', 'disabled');
                        //$('#btnview').attr('disabled', 'disabled');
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
            window.location = "collectionreport.aspx?Heading=Collection Report&Name=Collection Reports";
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
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Reports >> Total Collection Report </span>--%>
    <div class="header" style="padding-left: 38%; background-color: #060613; display:none;">
    </div>
    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 20%;">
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
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <%--<td>
                </td>--%>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="fngetdataexcel();"
                        disabled="disabled" />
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
                <td style="width: 10%; text-align: left; color:Blue;">
                    <b>Date</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
                    <b>Cash</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
                    <b>Cheque/DD</b>
                </td>
                   
                <td style="width: 10%; text-align: right; color:Blue;display:none;">
                    <b>DD</b>
                </td>
                   <td style="width: 10%; text-align: right; color:Blue;">
                    <b>UPI</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
                    <b>Online</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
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
                <td style="width: 10%; text-align: left; color:Blue;">
                    <b>Date</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
                    <b>Cash</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
                    <b>Cheque/DD</b>
                </td>
                   
                  <td style="width: 10%; text-align: right; color:Blue;display:none;">
                    <b>DD</b>
                </td>
                   <td style="width: 10%; text-align: right; color:Blue;">
                    <b>UPI</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
                    <b>Online</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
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
                <td style="width: 10%; text-align: left; color:Blue;">
                    <b>Date</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
                    <b>Cash</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
                    <b>Cheque/DD</b>
                </td>
                 
                <td style="width: 10%; text-align: right; color:Blue;display:none;">
                    <b>DD</b>
                </td>
                 <td style="width: 10%; text-align: right; color:Blue;">
                    <b>UPI</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
                    <b>Online</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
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
                <td style="width: 10%; text-align: left; color:Blue;">
                    <b>Date</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
                    <b>Cash</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
                    <b>Cheque/DD
                    </b>
                </td>
                   
                 <td style="width: 10%; text-align: right; color:Blue;display:none;">
                    <b>DD</b>
                </td>
                   <td style="width: 10%; text-align: right; color:Blue;">
                    <b>UPI</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
                    <b>Online</b>
                </td>
                <td style="width: 10%; text-align: right; color:Blue;">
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
      <td colspan="1" align="right" style='font-weight:bold;'>CHEQUE/DD</td><td colspan="1" id="tdcheque" align="left"  style='font-weight:bold;'></td>
       <td colspan="1" align="right" style='font-weight:bold;display:none;'>DD</td><td colspan="1" id="tddd" align="left"  style='font-weight:bold;display:none;'></td>
       <td colspan="1" align="right" style='font-weight:bold;'>UPI</td><td colspan="1" id="tdcard" align="left"  style='font-weight:bold;'></td>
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
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>


</asp:Content>

