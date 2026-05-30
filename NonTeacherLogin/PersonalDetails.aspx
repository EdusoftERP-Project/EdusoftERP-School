<%@ Page Title="" Language="C#" MasterPageFile="~/NonTeacherLogin/NonTeacherMaster.master" AutoEventWireup="true" CodeFile="PersonalDetails.aspx.cs" Inherits="NonTeacherLogin_PersonalDetails" %>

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

         getDetail();
     });

     function getDetail() {
         debugger;
         $.ajax({
             type: "POST",
             data: "{}",
             url: "PersonalDetails.aspx/GetDetails",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 $("#txtName").val(JSON.parse(msg.d)[0].Name);
                 $("#txtDOB").val(JSON.parse(msg.d)[0].DOB);
                 $("#txtAddr").val(JSON.parse(msg.d)[0].Address);
                 $("#txtContact").val(JSON.parse(msg.d)[0].ContactNo);
                 $("#txtMail").val(JSON.parse(msg.d)[0].Email);
                 $("#txtGender").val(JSON.parse(msg.d)[0].Gender);
                 $("#txtMar").val(JSON.parse(msg.d)[0].MarritalStatus);
                 $("#txtEdu").val(JSON.parse(msg.d)[0].Education);
                 $("#txtBlood").val(JSON.parse(msg.d)[0].bloodgroup);
                 $("#txtRef").val(JSON.parse(msg.d)[0].Reference);
                 $("#txtAP").val(JSON.parse(msg.d)[0].Appointmentmode);
             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                 });
                 return;
             }

         });
     }


 </script>

 <%--==============================================================HTML===============================================================================--%> 
    <table style="width: 80%;color:Black;font-weight:bold;margin-top:50px;" class="data-table" id="table1" align="center"
        border="0">
      <tr>
      <td align="right">Name</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtName" readonly="readonly" /></td>
      <td align="right">DOB</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtDOB" readonly="readonly" /></td>      
      </tr>

      <tr>
      <td align="right">Address</td>
      <td colspan='3'><textarea rows="4" style="width: 350px;" class="form-control input-sm" id="txtAddr" readonly="readonly" ></textarea></td>
      </tr>

      <tr>
      <td align="right">ContactNo</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtContact" readonly="readonly" /></td>
      <td align="right">Email</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtMail" readonly="readonly" /></td>      
      </tr>

      <tr>
      <td align="right">Gender</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtGender" readonly="readonly" /></td>
      <td align="right">Marritial Status</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtMar" readonly="readonly" /></td>      
      </tr>

      <tr>
      <td align="right">Education</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtEdu" readonly="readonly" /></td>
      <td align="right">Blood Group</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtBlood" readonly="readonly" /></td>      
      </tr>

      <tr>
      <td align="right">Refrence</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtRef" readonly="readonly" /></td>
      <td align="right">Appointment Mode</td>
      <td><input type="text" style="width: 350px;" class="form-control input-sm" id="txtAP" readonly="readonly" /></td>      
      </tr>

    </table>
 <%--==============================================================HTML Ends Here===============================================================================--%>   
</asp:Content>


