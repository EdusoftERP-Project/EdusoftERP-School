<%@ Page Title="" Language="C#" MasterPageFile="~/TeachersLogin/TeacherMaster.master" AutoEventWireup="true" CodeFile="NewLeaveManagement.aspx.cs" Inherits="TeachersLogin_NewLeaveManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <%--=================================================================JavaScript=================================================================================--%>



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
   <%--================================================================For JAlert Design============================================================--%>
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>

    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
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
   <%--================================================================For JAlert Design============================================================--%> 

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
    
   
    <%--==============================================================For DatePicker===============================================================================--%> 
  <link rel="stylesheet" href="//code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css">
  <link rel="stylesheet" href="/resources/demos/style.css">
  <script src="https://code.jquery.com/jquery-1.12.4.js"></script>
  <script src="https://code.jquery.com/ui/1.12.1/jquery-ui.js"></script>
  
  <%--<script>
      $(function () {
          $("#txtapplyfrom").datepicker();
          $("#txtapplytill").datepicker();
      });
  </script>--%>


  <script>
      $(function () {


          $("#txtapplyfrom").datepicker({
            dateFormat: "dd/mm/yy"
        });

        $("#txtapplytill").datepicker({
            dateFormat: "dd/mm/yy"
        });

        $("#cancelfrom").datepicker({
            dateFormat: "dd/mm/yy"
        });

        $("#canceltill").datepicker({
            dateFormat: "dd/mm/yy"
        });


    });
  </script>

 <%--==============================================================Javascript===============================================================================--%> 
 <script type="text/javascript">

     $(document).ready(function () {
         debugger;
         getBalLeave();

         getAutoTableData();

         $('#tblCancel').hide();

         $('#adjusting').bind('keyup', function (e) {
             if ($('#adjusting')[0].value != "") {
                 if ($('#adjusting')[0].value.length >= 1) {
                     fnGetName($('#adjusting'));
                 }
             }
         });
                
     });


     function getAutoTableData() {
         debugger;
         $.ajax({
             type: "POST",
             data: "{}",
             url: "NewLeaveManagement.aspx/getAutoTableData",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 deleteRow('autoTable');
                 if (msg.d.length > 0) {
                     addTableRow('#autoTable', msg);
                 }
             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                 });
                 return;
             }

         });
     }




     function addTableRow(jQtable, msg) {
         deleteRow('autoTable');
         debugger;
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
                             tds += "<td style='width:5%;'align='left' >";
                             tds += msg.d[z].MotherName;
                             tds += "</td>";
                             break;
                         case 2:
                             tds += "<td style='width:5%;'align='center' >";
                             tds += msg.d[z].CreatedDate;
                             tds += "</td>";
                             break;
                         case 3:
                             tds += "<td style='width:5%;'align='center' >";
                             tds += msg.d[z].Date;
                             tds += "</td>";
                             break;
                         case 4:
                             tds += "<td style='width:5%;'align='center' >";
                             tds += msg.d[z].Datenew;
                             tds += "</td>";
                             break;
                         case 5:
                             tds += "<td style='width:18%;'align='center' >";
                             tds += msg.d[z].Address;
                             tds += "</td>";
                             break;
                         case 6:
                             tds += "<td style='width:5%;'align='center' >";
                             tds += msg.d[z].FilledDate;
                             tds += "</td>";
                             break;
                         case 7:
                             tds += "<td style='width:5%;'align='center' >";
                             tds += msg.d[z].DueDate;
                             tds += "</td>";
                             break;
                         case 8:
                             tds += "<td style='width:5%;'align='center' >";
                             // tds += msg.d[z].StudentCode;
                             if (msg.d[z].StudentCode == '0') {
                                 tds += "Approved";
                             }
                             else if (msg.d[z].StudentCode == '1') {
                                 tds += "Pending";
                             }
                             else if (msg.d[z].StudentCode == '2') {
                                 tds += "Cancelled";
                             }
                             tds += "</td>";
                             break;
                         case 9:
                             tds += "<td style='width:18%;'align='center' >";
                             tds += msg.d[z].CompanyAddress;
                             tds += "</td>";
                             break;
                         case 10:
                             tds += "<td style='width:5%;'align='center' >";
                             //tds += msg.d[z].Applicant;
                             if (msg.d[z].Applicant == '0') {
                                 tds += "Approved";
                             }
                             else if (msg.d[z].Applicant == '1') {
                                 tds += "Pending";
                             }
                             else if (msg.d[z].Applicant == '2') {
                                 tds += "Cancelled";
                             }
                             tds += "</td>";
                             break;
                         case 11:
                             tds += "<td style='width:18%;'align='center' >";
                             tds += msg.d[z].LocalAddress;
                             tds += "</td>";
                             break;
                         case 12:
                             tds += "<td style='width:5%;'align='center' >";
                             tds += msg.d[z].Author;
                             tds += "</td>";
                             break;
                        case 13:
                             tds += "<td style='width:5%;'align='center' >";
                             if(msg.d[z].FatherName=="Canceled")
                             {
                             tds += "<a href='#' onclick='Cancel(this);' id='Cancel_" + msg.d[z].AccountNo + "_"+msg.d[z].MotherName+"' class='btn btn-primary' disabled><b>REQUEST CANCELLATION</b></a>"
                             }
                             else{
                             tds += "<a href='#' onclick='Cancel(this);' id='Cancel_" + msg.d[z].AccountNo + "_"+msg.d[z].MotherName+"' class='btn btn-primary'><b>REQUEST CANCELLATION</b></a>"
                             }
                             tds += "</td>";
                             break;
//                         case 8:
//                             tds += "<td style='width:18%;'align='center' >";
//                             tds += msg.d[z].CompanyAddress;
//                             tds += "</td>";
//                             break;
//                         case 9:
//                             tds += "<td style='width:18%;'align='center' >";
//                             tds += msg.d[z].LocalAddress;
//                             tds += "</td>";
//                             break;
//                         case 10:
//                             tds += "<td style='width:5%;'align='center' >";
//                             // tds += msg.d[z].StudentCode;
//                             if (msg.d[z].StudentCode == '0') {
//                                 tds += "Approved";
//                             }
//                             else if (msg.d[z].StudentCode == '1') {
//                                 tds += "Pending";
//                             }
//                             else if (msg.d[z].StudentCode == '2') {
//                                 tds += "Cancelled";
//                             }
//                             tds += "</td>";
//                             break;
//                         case 11:
//                             tds += "<td style='width:5%;'align='center' >";
//                             //tds += msg.d[z].Applicant;
//                             if (msg.d[z].Applicant == '0') {
//                                 tds += "Approved";
//                             }
//                             else if (msg.d[z].Applicant == '1') {
//                                 tds += "Pending";
//                             }
//                             else if (msg.d[z].Applicant == '2') {
//                                 tds += "Cancelled";
//                             }
//                             tds += "</td>";
//                             break;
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
         debugger;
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




     function getBalLeave() {
         debugger;
         $.ajax({
             type: "POST",
             data: "{}",
             url: "NewLeaveManagement.aspx/GetBalLeave",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 $("#EL").val(JSON.parse(msg.d)[0].EL);
                 $("#CL").val(JSON.parse(msg.d)[0].CL);
                 $("#ML").val(JSON.parse(msg.d)[0].ML);
                 $("#SL").val(JSON.parse(msg.d)[0].SL);
                 $("#DL").val(JSON.parse(msg.d)[0].DL);
                 $("#OL").val(JSON.parse(msg.d)[0].OL);
                 $("#TotalLeave").val(JSON.parse(msg.d)[0].TotalLeave);

                 $("#BalEL").val(JSON.parse(msg.d)[0].BalEL);
                 $("#BalCL").val(JSON.parse(msg.d)[0].BalCL);
                 $("#BalML").val(JSON.parse(msg.d)[0].BalML);
                 $("#BalSL").val(JSON.parse(msg.d)[0].BalSL);
                 $("#BalDL").val(JSON.parse(msg.d)[0].BalDL);
                 $("#BalOL").val(JSON.parse(msg.d)[0].BalOL);
                 $("#BalTotalLeave").val(JSON.parse(msg.d)[0].BalTotalLeave);

             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                 });
                 return;
             }

         });
     }

     function autocomplete(control, array) {
     debugger;
         $(control).autocomplete({ source: array, selectFirst: true });
     }


     function fnGetName(control) {
         $.ajax({
             type: "POST",
             url: "NewLeaveManagement.aspx/GetName",
             data: "{Name:'" + $(control)[0].value + "'}",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
             debugger;
                 $(control).autocomplete({ source: msg.d,
                     select: function (event, ui) {
                         var loc_array = ui.item.value.split('|');
                         if (loc_array.length > 0) {
                         debugger;
                             $(control)[0].value = LTrim(RTrim(loc_array[0]));
                             $('#adjustid')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                         }
                         return false;
                     }
                 });
             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                     control.focus();
                 });
                 return;
             }
         });
     }


     function applyforleave() {
         debugger;
//         //alert('this' + control.id);
//         var abc = control.id;
//         var btnval = abc.substring(3).toLowerCase();

//         var fromdate = '#' + btnval + 'from';
//         var tilldate = '#' + btnval + 'till';
//         var baldate = '#bal' + btnval;

//         var today = new Date();
//         var time = today.getHours();

//         var from = $(fromdate).val().split("/");
//         var f = new Date(from[2], from[1] - 1, from[0]);

//         var till = $(tilldate).val().split("/");
//         var t = new Date(till[2], till[1] - 1, till[0]);


         if ($("#ddlType").val() == "0") {
             jAlert('Please Select Leave type', 'Error Message', function (r) {
                 $("#ddlType").focus();
             });
             return;
         }
         else if ($("#adjusting").val() == "") {
             jAlert('Please enter Name of Adjusting Person', 'Error Message', function (r) {
                 $("#adjusting").focus();
             });
             return;
         }
         else if ($("#reason").val() == "") {
             jAlert('Please enter Reason to apply leave', 'Error Message', function (r) {
                 $("#reason").focus();
             });
             return;
         }
         else if ($("#txtapplyfrom").val() == "") {
             jAlert('Please enter starting date', 'Error Message', function (r) {
                 $("#reason").focus();
             });
             return;
         }
         else if ($("#reason").val() == "") {
             jAlert('Please enter end date', 'Error Message', function (r) {
                 $("#reason").focus();
             });
             return;
         }

         var baldate = "#Bal" + $("#ddlType option:selected").text();
         var btnval = $("#ddlType option:selected").text();

         var today = new Date();
         var time = today.getHours();

         var from = $("#txtapplyfrom").val().split("/");
         var f = new Date(from[2], from[1] - 1, from[0]);

         var till = $("#txtapplytill").val().split("/");
         var t = new Date(till[2], till[1] - 1, till[0]);


         var tp = t - f;
         var diffDays = Math.ceil(tp / (1000 * 3600 * 24));
         diffDays = diffDays + 1;

         var applydate = f - today;
         var applydatediff = Math.ceil(applydate / (1000 * 3600 * 24));

         var baldays = $(baldate)[0].value;
         if (diffDays < 0 || applydatediff < 0) {
             jAlert("Please Check date", "Error Message", function (r) {
             });
             return false;
         }
         else if ((parseFloat(baldays) - parseFloat(diffDays)) < 0) {
             jAlert("Leave is exceeding than balance", "Error Message", function (r) {
             });
             return false;
         }
         else if (f>t) {
            jAlert('Please Check the date', 'Error Message', function (r) {
             });
             return false;
         }
//         else if (time > 12) {
//             jAlert('Leave should be applied before 1PM', 'Error Message', function (r) {
//             });
//             return false;
//         }
         else if ($("#ddlType option:selected").val() == "EL") {
             if (applydatediff < 7) {
                 jAlert('Leave should be applied before 7 days For EL', 'Error Message', function (r) {
                 });
                 return false;
             }
             else if (diffDays < 3) {
                 jAlert('Leave should be applied for mininmum 3 days For EL', 'Error Message', function (r) {
                 });
                 return false;
             }
         }
         else if ($("#ddlType option:selected").val() == "CL") {
             if (applydatediff < 2) {
                 jAlert('Leave should be applied before 2 days For CL', 'Error Message', function (r) {
                 });
                 return false;
             }
             else if (diffDays > 4) {
                 jAlert('Leave should be applied for maximum 3 days For CL', 'Error Message', function (r) {
                 });
                 return false;
             }
         }
         

         var adjustidval = $('#adjusting')[0].value.split('|');
         adjustidval = adjustidval[1];

         var ListDetails=[
         btnval,
         $("#txtapplyfrom")[0].value,
         $("#txtapplytill")[0].value,
         diffDays,
         baldays,
         $('#reason')[0].value,
         adjustidval
         ];

         var jsonText = JSON.stringify({ ilist: ListDetails });

         $.ajax({
             type: "POST",
             data:jsonText,
             url: "NewLeaveManagement.aspx/SendRequest",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 if (msg.d == "100") {
                     jAlert('Leave request has been sent', 'Success Message', function (r) {
                     });
                     return;
                 }
                 else if (msg.d == "-100") {
                     jAlert('Error Occured Please Try Again', 'Error Message', function (r) {
                     });
                     return;
                 }
                 else {
                     jAlert('Error Occured PLease Try Again', 'Error Message', function (r) {
                     });
                     return;
                 }
             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                 });
                 return;
             }
         });
     }


     function lblmssg() {
         debugger;
         if ($("#ddlType option:selected").val() == "EL") {
             $("#lbl").html("Apply before 7 days ; For Minimum 3 days.");
         }
         else if ($("#ddlType option:selected").val() == "CL") {
             $("#lbl").html("Apply before 2 days ; For Maximum 3 days.");
         }
         else if ($("#ddlType option:selected").val() == "ML") {
             $("#lbl").html("Medical certificate is required for more than 2 days.");
         }
         else {
             $("#lbl").html("");
         }
     }


     function CalcDays() {
         debugger;
         var today = new Date();
         var time = today.getHours();

         var from = $("#txtapplyfrom").val().split("/");
         var f = new Date(from[2], from[1] - 1, from[0]);

         var till = $("#txtapplytill").val().split("/");
         var t = new Date(till[2], till[1] - 1, till[0]);

         var tp = t - f;
         var diffDays = Math.ceil(tp / (1000 * 3600 * 24));
         diffDays = diffDays + 1;

         $("#days")[0].value = diffDays;
     }


     function Cancel(control){
     debugger;
        $('#tblAction').hide();
        $('#autoTable').hide();
        $('#tblCancel').show();
       // getData(control);
        var str=control.id.split('_');
        $('#requestcancelid')[0].value=str[1].toString();
        $('#canceltype')[0].value=str[2].toString();
     }

     function CalCancel() {
         debugger;
         var today = new Date();
         var time = today.getHours();

         var from = $("#cancelfrom").val().split("/");
         var f = new Date(from[2], from[1] - 1, from[0]);

         var till = $("#canceltill").val().split("/");
         var t = new Date(till[2], till[1] - 1, till[0]);

         var tp = t - f;
         var diffDays = Math.ceil(tp / (1000 * 3600 * 24));
         diffDays = diffDays + 1;

         $("#canceldays")[0].value = diffDays;
     }

     function confirmcancellation(){
     jConfirm('Are you sure you want to Cancel this request?', 'Confirm Cancellation', function (r) {
                    if (r) {
                        SendCancellation();
                    }
                });
     }

     function SendCancellation(){
         var from = $("#cancelfrom").val().split("/");
         var f = new Date(from[2], from[1] - 1, from[0]);

         var till = $("#canceltill").val().split("/");
         var t = new Date(till[2], till[1] - 1, till[0]);

     if ($("#cancelreason").val() == "") {
             jAlert('Please enter Reason to cancel leave', 'Error Message', function (r) {
                 $("#cancelreason").focus();
             });
             return;
         }
     else if ($("#cancelfrom").val() == "") {
             jAlert('Please enter starting date', 'Error Message', function (r) {
                 $("#cancelfrom").focus();
             });
             return;
         }
     else if (f>t) {
            jAlert('Please Check the date', 'Error Message', function (r) {
             });
             return false;
         }
     else if ($("#canceltill").val() == "") {
             jAlert('Please enter End date', 'Error Message', function (r) {
                 $("#canceltill").focus();
             });
             return;
         }    
     debugger;
     $.ajax({
             type: "POST",
             data: "{ReqID:'"+$('#requestcancelid')[0].value+"',Type:'"+$('#canceltype')[0].value+"',CancelFrom:'"+$('#cancelfrom')[0].value+"',CancelTill:'"+$('#canceltill')[0].value+"',Days:'"+$('#canceldays')[0].value+"',CancelReason:'"+$('#cancelreason')[0].value+"'}",
             url: "NewLeaveManagement.aspx/ApplyCancellation",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
              if (msg.d == "100") {
                     jAlert('Leave Cancellation request has been sent', 'Success Message', function (r) {
                     });
                     return;
                 }
                 else if (msg.d == "-100") {
                     jAlert('Cancel Request Already Exists', 'Error Message', function (r) {
                     });
                     return;
                 }
                 else {
                     jAlert('Error Occured PLease Try Again', 'Error Message', function (r) {
                     });
                     return;
                 }
             },
            error:function(msg){
            }
            });
     }

<%--==============================================================Select AutoComplete===============================================================================--%> 


        $(function () {
            $('ul.dropdown-menu [data-toggle=dropdown]').on('click', function (event) {
            debugger;
                event.preventDefault();
                event.stopPropagation();
                $(this).parent().siblings().removeClass('open');
                $(this).parent().toggleClass('open');
            });
        });
        $(function () {
        debugger;
            $('input').bind('keypress', function (event) {
                var regex = new RegExp("^[a-zA-Z0-9._%+-@ ]+$");
                var key = String.fromCharCode(!event.charCode ? event.which : event.charCode);
            });
            $('#tabs li a').click(function () {
                var t = $(this).attr('href');
                if ($(this).hasClass('inactive')) {
                debugger;
                    $('#tabs li a').addClass('inactive');
                    $(this).removeClass('inactive');
                }
                $(this).addClass('active');
            });
        });
        




         $(function () {
            var $inp = $('input:text');
            $(':input:enabled:visible:first').focus();
            $inp.bind('keydown', function (e) {
                var key = e.which;
                if (key == 13) {
                    e.preventDefault();
                    var nxtIdx = $inp.index(this) + 1;
                    if ($(":input:text:eq(" + nxtIdx + ")").length > 0) {
                        if ($(":input:text:eq(" + nxtIdx + ")")[0].disabled == false)
                            $(":input:text:eq(" + nxtIdx + ")").focus();
                        else {
                            nxtIdx = $inp.index(this) + 2;
                            if ($(":input:text:eq(" + nxtIdx + ")").length > 0) {
                                if ($(":input:text:eq(" + nxtIdx + ")")[0].disabled == false)
                                    $(":input:text:eq(" + nxtIdx + ")").focus();
                                else {
                                    nxtIdx = $inp.index(this) + 3;
                                    if ($(":input:text:eq(" + nxtIdx + ")").length > 0) {
                                        if ($(":input:text:eq(" + nxtIdx + ")")[0].disabled == false)
                                            $(":input:text:eq(" + nxtIdx + ")").focus();
                                    }
                                    else {
                                        nxtIdx = $inp.index(this) + 4;
                                        if ($(":input:text:eq(" + nxtIdx + ")").length > 0) {
                                            if ($(":input:text:eq(" + nxtIdx + ")")[0].disabled == false)
                                                $(":input:text:eq(" + nxtIdx + ")").focus();
                                        }
                                        else {
                                            nxtIdx = $inp.index(this) + 5;
                                            if ($(":input:text:eq(" + nxtIdx + ")").length > 0) {
                                                if ($(":input:text:eq(" + nxtIdx + ")")[0].disabled == false)
                                                    $(":input:text:eq(" + nxtIdx + ")").focus();
                                            }
                                            else {
                                                nxtIdx = $inp.index(this) + 6;
                                                if ($(":input:text:eq(" + nxtIdx + ")").length > 0) {
                                                    if ($(":input:text:eq(" + nxtIdx + ")")[0].disabled == false)
                                                        $(":input:text:eq(" + nxtIdx + ")").focus();
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            });
        });



 </script>

 <%--==============================================================HTML===============================================================================--%> 
    <input type="hidden" id="adjustid" />
    <input type="hidden" id="requestcancelid" />

    <table style="width: 100%;color:Black;" class="data-table" id="tblAction" align="center"
      border="0">
      
      <tr>
      <td></td>
      <td>EL</td>
      <td>CL</td>
      <td>ML</td>
      <td>SL</td>
      <td>DL</td>
      <td>OL</td>
      <td>Total</td>
      </tr>

      <tr>
      <td>Alloted</td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="EL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="CL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="ML" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="SL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="DL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="OL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="TotalLeave" disabled="disabled"/></td>
      </tr>
      
      <tr>
      <td>Balance</td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalEL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalCL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalML" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalSL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalDL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalOL" disabled="disabled"/></td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="BalTotalLeave" disabled="disabled"/></td>
      </tr>

      <tr>
      <td></td>
      <td>Leave Type</td>
      <td>
                <select class="form-control input-sm" id="ddlType" style="width: 100px;" onchange='lblmssg();'>
                    <option value="0" selected>--SELECT--</option>
                    <option value="EL">EL</option>
                    <option value="CL">CL</option>
                    <option value="ML">ML</option>
                    <option value="SL">SL</option>
                    <option value="DL">DL</option>
                    <option value="OL">OL</option>
                </select>
      </td>
      <td colspan='4'> <label style="color: Red; font-size: small; vertical-align: middle;" id="lbl"></label><br/>Note: All the leaves should be applied before 1 PM</td>
      </tr>

      <tr>
      <td></td>
      <td>Adjusting With</td>
      <td colspan='6'><input type="text" style="width: 550px;" class="form-control input-sm" id="adjusting"/></td>
      </tr>


      <tr>
      <td></td>
      <td>Apply From</td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="txtapplyfrom" placeholder="Click to select date" onblur='CalcDays();' onclick='CalcDays();'/></td>
      <td>Apply Till</td>
      <td><input type="text" style="width: 100px;" class="form-control input-sm" id="txtapplytill" placeholder="Click to select date" onblur='CalcDays();' onclick='CalcDays();'/></td>
      <td>Days</td>
      <td colspan='2'><input type="text" style="width: 100px;" class="form-control input-sm" id="days" value='0' disabled="disabled"/></td>
      </tr>

      <tr>
      <td></td>
      <td>Reason</td>
      <td colspan='6'>
      <textarea rows='5' id='reason' style="width:550px;" onblur='CalcDays();' onclick='CalcDays();'></textarea>
      </td>
      </tr>

      <tr>
      <td colspan='8' align="center"><input type="button" class="btn btn-primary" id="btnApply" value="APPLY" onclick="applyforleave();" /></td>
      </tr>

  </table>
 <%--==============================================================HTML For AutoTable===============================================================================--%>   
 
    <table style="width:130%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="autoTable" align="center"
        border="0">
        <tr>
        <td style="width:5%;">SR No.</td>
        <td style="width:5%;">Leave Type</td>
        <td style="width:5%;">Applied On</td>
        <td style="width:5%;">Applied From</td>
        <td style="width:5%;">Applied Till</td>
        <td style="width:18%;">Reason Of Leave</td>
        <td style="width:5%;">Approved From</td>
        <td style="width:5%;">Approved Till</td>
        <td style="width:5%;">HOD Status</td>
        <td style="width:18%;">Messgae HOD</td>
        <td style="width:5%;">Principal/ Director Status</td>
        <td style="width:18%;">Message Principal</td>
        <td style="width:5%;">Adjusting Faculty Status</td>
        <td style="width:5%;"></td>
        </tr>
        </table>

       <table style="width:80%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="tblCancel" align="center"
       border="0">

       <tr>
       <td>Leave Type</td>
       <td><input type="text" style="width: 100px;" class="form-control input-sm" id="canceltype" disabled="disabled"/></td>
       <td colspan='4'></td>
       </tr>

       <tr>
            <td>Cancel From</td>
            <td><input type="text" style="width: 100px;" class="form-control input-sm" id="cancelfrom" placeholder="Click to select date" onblur='CalCancel();' onclick='CalcDays();'/></td>
            <td>Cancel Till</td>
            <td><input type="text" style="width: 100px;" class="form-control input-sm" id="canceltill" placeholder="Click to select date" onblur='CalCancel();' onclick='CalcDays();'/></td>
            <td>Days</td>
            <td colspan='2'><input type="text" style="width: 100px;" class="form-control input-sm" id="canceldays" value='0' disabled="disabled"/></td>
      </tr>

      <tr>
            <td>Reason</td>
            <td colspan='6'>
            <textarea rows='5' id='cancelreason' style="width:550px;" onblur='CalcCancel();' onclick='CalCancel();'></textarea>
            </td>
      </tr>

      <tr>
      <td colspan='8' align="center"><input type="button" class="btn btn-primary" id="cancel" value="SUBMIT" onclick="confirmcancellation();" /></td>
      </tr>

        </table>
    

</asp:Content>

