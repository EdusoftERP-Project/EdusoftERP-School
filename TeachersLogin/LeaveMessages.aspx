<%@ Page Title="" Language="C#" MasterPageFile="~/TeachersLogin/TeacherMaster.master" AutoEventWireup="true" CodeFile="LeaveMessages.aspx.cs" Inherits="TeachersLogin_LeaveMessages" %>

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
 
<%--===============================================================JavaScript===================================================================================--%>

<script type="text/javascript" language="javascript">

    $(document).ready(function () {

        getMessageDetails();

    });


    function getMessageDetails() {
    debugger;
        $.ajax({
          type: "POST",
             data: "{}",
             url: "LeaveMessages.aspx/getMessages",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 deleteRow('tblmssg');
                 if (msg.d.length > 0) {
                     addTableRow('#tblmssg', msg);
                 }
                 else {
                     jAlert('Record Not Found', 'Error Message', function (r) {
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


     function addTableRow(jQtable, msg) {
         deleteRow('tblmssg');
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
//                 if (((count) % 2) === 0)
//                     tds = "<tr class='odd'>";
//                 else
//                     tds = "<tr class='even'>";

                 tds = "<tr>";
                 for (var i = 0; i < n; i++) {
                     switch (i) {
                         case 0:
                           
                             if (msg.d[z].MotherName == "1") {
                                 tds += "<td style='width:100%;'align='left' class='odd' id='" + msg.d[z].Applicant + "_" + msg.d[z].Name + "' onclick='ShowMessage(this);' title='Click to view Full Message'>Leave has been Granted From &emsp;" + msg.d[z].subject1 + "&emsp; Till &emsp;" + msg.d[z].subject2 + " ";
                                // tds += msg.d[z].Name;
                                 tds += "</td>";
                             }
                             else {
                                 tds += "<td style='width:100%;'align='left' class='even' id='" + msg.d[z].Applicant + "_" + msg.d[z].Name + "' onclick='ShowMessage(this);' title='Click to view Full Message'>Leave has been Cancelled ";
                               //  tds += msg.d[z].Name;
                                 tds += "</td>";
                             }
                             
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

     function ShowMessage(control) {
         debugger;
         var id = control.id;
         var string = id.split('_');
         jAlert('' + string[1] + '', 'Message', function (r) {
             // Function to update View Status
             $.ajax({
             type: "POST",
             data: "{ID:'"+string[0]+"'}",
             url: "LeaveMessages.aspx/UpdateViewStatus",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
             },
             error:function(msg)
                {
                }
            });
         });
         return;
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


</script>

<%--===============================================================HTML===================================================================================--%>

<table style="width: 70%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="tblmssg" align="center"
        border="0">
        <tr>
        <td align="center">Messages</td>
        </tr>
</table>

</asp:Content>

