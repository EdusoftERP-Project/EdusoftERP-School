<%@ Page Title="" Language="C#" MasterPageFile="~/NonTeacherLogin/NonTeacherMaster.master" AutoEventWireup="true" CodeFile="NonTeacherLeaveManagement.aspx.cs" Inherits="NonTeacherLogin_NonTeacherLeaveManagement" %>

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
 
 <%--==============================================================Javascript===============================================================================--%> 
 <script type="text/javascript">

     $(document).ready(function () {
         debugger;
         applymask();

         //getMessages();

         getBalLeave();

         getAutoTableData();
     });


     function getAutoTableData() {
         debugger;
         $.ajax({
             type: "POST",
             data: "{}",
             url: "NonTeacherLeaveManagement.aspx/getAutoTableData",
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
                             tds += "<td style='width:18%;'align='center' >";
                             tds += msg.d[z].CompanyAddress;
                             tds += "</td>";
                             break;
                         case 9:
                             tds += "<td style='width:18%;'align='center' >";
                             tds += msg.d[z].LocalAddress;
                             tds += "</td>";
                             break;
                         case 10:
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
                         case 11:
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
                         //                         case 6: 
                         //                             tds += "<td style='width:10%;'align='center' >"; 
                         //                             if (msg.d[z].StudentCode == '1') { 
                         //                                 tds += "Pending at HOD"; 
                         //                             } 
                         //                             else if (msg.d[z].StudentCode == '2') { 
                         //                                 tds += "Cancelled By HOD"; 
                         //                             } 
                         //                             else if (msg.d[z].Applicant == '1') { 
                         //                                 tds += "Pending At Principal/Director"; 
                         //                             } 
                         //                             else if (msg.d[z].Applicant == '2') { 
                         //                                 tds += "Cancelled by Pricipal/HOD"; 
                         //                             } 
                         //                             //  tds += msg.d[z].Address; 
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
             url: "NonTeacherLeaveManagement.aspx/GetBalLeave",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 $("#balelpl").val(JSON.parse(msg.d)[0].BalELPL);
                 $("#balcl").val(JSON.parse(msg.d)[0].BalCL);
                 $("#balmlsl").val(JSON.parse(msg.d)[0].BalMLSL);
                 $("#balsl").val(JSON.parse(msg.d)[0].BalSL);
                 $("#baldl").val(JSON.parse(msg.d)[0].BalDL);
                 $("#balol").val(JSON.parse(msg.d)[0].BalOL);
             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                 });
                 return;
             }

         });
     }

     function applymask() {

         $('#elplfrom')[0].value = fngetDate();
         $('#elplfrom').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

         $('#elpltill')[0].value = fngetDate();
         $('#elpltill').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });



         $('#clfrom')[0].value = fngetDate();
         $('#clfrom').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

         $('#cltill')[0].value = fngetDate();
         $('#cltill').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });




         $('#mlslfrom')[0].value = fngetDate();
         $('#mlslfrom').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

         $('#mlsltill')[0].value = fngetDate();
         $('#mlsltill').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });





         $('#slfrom')[0].value = fngetDate();
         $('#slfrom').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

         $('#sltill')[0].value = fngetDate();
         $('#sltill').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });




         $('#dlfrom')[0].value = fngetDate();
         $('#dlfrom').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

         $('#dltill')[0].value = fngetDate();
         $('#dltill').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });




         $('#olfrom')[0].value = fngetDate();
         $('#olfrom').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

         $('#oltill')[0].value = fngetDate();
         $('#oltill').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });
     }



     function applyforleave(control) {
         debugger;
         //alert('this' + control.id);
         var abc = control.id;
         var btnval = abc.substring(3).toLowerCase();

         var fromdate = '#' + btnval + 'from';
         var tilldate = '#' + btnval + 'till';
         var baldate = '#bal' + btnval;

         var today = new Date();
         var time = today.getHours();

         var from = $(fromdate).val().split("/");
         var f = new Date(from[2], from[1] - 1, from[0]);

         var till = $(tilldate).val().split("/");
         var t = new Date(till[2], till[1] - 1, till[0]);

         var tp = t - f;
         var diffDays = Math.ceil(tp / (1000 * 3600 * 24));
         diffDays = diffDays + 1;

         var applydate = f - today;
         var applydatediff = Math.ceil(applydate / (1000 * 3600 * 24));

         var baldays = $(baldate)[0].value;
         if (diffDays < 0) {
             jAlert("Please Check date", "Error Message", function (r) {
             });
             return false;
         }
         else if ((parseFloat(baldays) - parseFloat(diffDays)) < 0) {
             jAlert("Leave is exceeding than balance", "Error Message", function (r) {
             });
             return false;
         }
         else if ($("#reason").val() == "") {
             jAlert('Please enter Reason to apply leave', 'Error Message', function (r) {
                 $("#reason").focus();
             });
             return;
         }

         $.ajax({
             type: "POST",
             data: "{btnid:'" + btnval + "',from:'" + $(fromdate)[0].value + "',till:'" + $(tilldate)[0].value + "',days:'" + diffDays + "',baldays:'" + baldays + "',mssg:'" + $('#reason')[0].value + "'}",
             url: "NonTeacherLeaveManagement.aspx/SendRequest",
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


     function focusreason(control) {
         $("#reason").focus();
     }

 </script>

 <%--==============================================================HTML===============================================================================--%> 
    
    <table style="width: 100%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="table1" align="center"
        border="0">
       
        <tr>
            <td align="right" colspan='7' id='Img1' style="display:none;">
                <%--<img src="../Images/letterbox.png" style="width:100px;height:100px;" align="right"  />--%>
               <a href="LeaveMessages.aspx" > Click to see Messages</a>
            </td>
        </tr>
       

        <tr>
            <td align="center">Leave Type</td>
            <td align="center">Balance Leave</td>
            <td align="center">From</td>
            <td align="center">Till</td>
            <td align="center"></td>
            <td align="center"></td>
            <td align="center"></td>
        </tr>
        <tr>
            <td align="center">EL/PL</td>
            <td><input type="text" style="width: 100px;" class="form-control input-sm" id="balelpl" readonly="readonly" /></td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="elplfrom" placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="elpltill" placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="focusreason(this)" />
            </td>
            <td rowspan='6' valign="top">
            <textarea rows='5' style="width: 200px;height:250px" class="form-control input-sm" placeholder='Reason For Leave' id='reason'></textarea>
            </td>
            <td><input type="button" class="btn btn-primary" id="btnELPL" value="APPLY" onclick="applyforleave(this)"/></td>
            <td class="style1" style="vertical-align: middle; text-align: left; padding-right: 10px;color:green;">Apply before 7 days ; For Minimum 3 days.</td>
        </tr>
        <tr>
            <td align="center">CL</td>
            <td><input type="text" style="width: 100px;" class="form-control input-sm" id="balcl" readonly="readonly" /></td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="clfrom" placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="cltill" placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="focusreason(this)" />
            </td>
            <td><input type="button" class="btn btn-primary" id="btnCL" value="APPLY" onclick="applyforleave(this)" /></td>
            <td class="style1" style="vertical-align: middle; text-align: left; padding-right: 10px;color:blue;">Apply before 2 days ; For Maximum 3 days.</td>
        </tr>
        <tr>
            <td align="center">ML/SL</td>
            <td><input type="text" style="width: 100px;" class="form-control input-sm" id="balmlsl" readonly="readonly" /></td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="mlslfrom" placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="mlsltill" placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="focusreason(this)" />
            </td>
            <td><input type="button" class="btn btn-primary" id="btnMLSL" value="APPLY" onclick="applyforleave(this)" /></td>
            <td class="style1" style="vertical-align: middle; text-align: left; padding-right: 10px;color:orange;">Medical certificate is required for more than 2 days.</td>
        </tr>
        <tr>
            <td align="center">SL</td>
            <td><input type="text" style="width: 100px;" class="form-control input-sm" id="balsl" readonly="readonly" /></td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="slfrom" placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="sltill" placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="focusreason(this)" />
            </td>
            <td><input type="button" class="btn btn-primary" id="btnSL" value="APPLY" onclick="applyforleave(this)" /></td>
             <td rowspan='3' class="style1" style="vertical-align: middle; text-align: left; padding-right: 10px;color:black;">Note: All the leaves should be applied before 1 PM</td>
        </tr>
        <tr>
            <td align="center">DL</td>
            <td><input type="text" style="width: 100px;" class="form-control input-sm" id="baldl" readonly="readonly" /></td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="dlfrom" placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="dltill" placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="focusreason(this)" />
            </td>
            <td><input type="button" class="btn btn-primary" id="btnDL" value="APPLY" onclick="applyforleave(this)" /></td>
        </tr>
        <tr>
            <td align="center">OL</td>
            <td><input type="text" style="width: 100px;" class="form-control input-sm" id="balol" readonly="readonly" /></td>
            <td>
                <input type="text" class="form-control input-sm date" style="width: 100px;" id="olfrom" placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 100px;" id="oltill" placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="focusreason(this)" />
            </td>
            <td><input type="button" class="btn btn-primary" id="btnOL" value="APPLY" onclick="applyforleave(this)" /></td>
        </tr>

    </table>
 <%--==============================================================HTML For AutoTable===============================================================================--%>   
 
    <table style="width: 100%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="autoTable" align="center"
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
        <td style="width:18%;">Messgae HOD</td>
        <td style="width:18%;">Message Principal</td>
        <td style="width:5%;">HOD Status</td>
        <td style="width:5%;">Principal/Director Status</td>
        </tr>
        </table>
</asp:Content>

