<%@ Page Title="" Language="C#" MasterPageFile="~/TeachersLogin/TeacherMaster.master" AutoEventWireup="true" CodeFile="Salary.aspx.cs" Inherits="TeachersLogin_Salary" %>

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

 <script type="text/javascript" language="javascript">
     $(document).ready(function () {
         GetValues();
     });

     function GetValues() {
         $.ajax({
             type: "POST",
             data: "{}",
             url: "Salary.aspx/GetSalary",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 assignvalues(msg);
             },
             error: function (msg) {
                 jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                 });
                 return;
             }

         });
     }

     function assignvalues(msg) {
         $("#txtName").val(JSON.parse(msg.d)[0].Name);
         $("#txtPost").val(JSON.parse(msg.d)[0].Post);
         $("#anumsal").val(JSON.parse(msg.d)[0].AnumSalary);
         $("#txtBasic").val(JSON.parse(msg.d)[0].Basic);
         $("#txthra").val(JSON.parse(msg.d)[0].HRA);
         $("#txtConveyance").val(JSON.parse(msg.d)[0].Conveyance);  //5
         $("#txtspecial").val(JSON.parse(msg.d)[0].Special);
         $("#txttravel").val(JSON.parse(msg.d)[0].Travel);
         $("#txtMedical").val(JSON.parse(msg.d)[0].Medical);
         $("#txtPhone").val(JSON.parse(msg.d)[0].Phone);
         $("#txtAddOther").val(JSON.parse(msg.d)[0].AddOther);    //10
         $("#txtTotal").val(JSON.parse(msg.d)[0].GrossSalary);

       //  $("#txtName").val(JSON.parse(msg.d)[0].Name);        //12
      //   $("#txtSubOther").val(JSON.parse(msg.d)[0].TotalLess);
         $("#txtpf").val(JSON.parse(msg.d)[0].PF);
         $("#txtesi").val(JSON.parse(msg.d)[0].ESI);         //15
         $("#txtprotax").val(JSON.parse(msg.d)[0].ProTax);
         $("#txttds").val(JSON.parse(msg.d)[0].TDSIT);
         $("#txtlic").val(JSON.parse(msg.d)[0].LIC);
         $("#txtSubOther").val(JSON.parse(msg.d)[0].SubOther);
         $("#txtless").val(JSON.parse(msg.d)[0].TotalLess);        //20
         $("#txtnet").val(JSON.parse(msg.d)[0].NetSal);

         $("#txtelpl").val(JSON.parse(msg.d)[0].EL);        //22
         $("#txtcl").val(JSON.parse(msg.d)[0].CL);
         $("#txtmlsl").val(JSON.parse(msg.d)[0].ML);
         $("#txtsl").val(JSON.parse(msg.d)[0].SL);          //25
         $("#txtdl").val(JSON.parse(msg.d)[0].DL);
         $("#txtol").val(JSON.parse(msg.d)[0].OL);
         $("#txttotalleave").val(JSON.parse(msg.d)[0].TotalLeave);  //28
        
        
     }


 </script>
 
 <%--==============================================================HTML===============================================================================--%> 

<table style="width: 70%;color:Black;font-weight:bold;" class="data-table" id="tableAdd" align="center"
      border="0">
      <tr>
         <td colspan="3">
         </td>
         <td>
            <input type="text" style="width: 100px; display:none;" class="form-control input-sm" id="txtid"
               readonly="readonly" />
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
            width: 25%;">
            Post
            <label style="color: Red; font-size: small; vertical-align: middle;">
               *</label>
         </td>
         <td style="width: 200px;">
           <%-- <select id="ddlPost" class="form-control input-sm" style="width: 250px;">
            </select>--%>
             <input type="text" class="form-control input-sm" style="width: 250px;" id="txtPost" disabled="disabled"/>
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 20px;">
            Name
            <label style="color: Red; font-size: small; vertical-align: middle;">
               *</label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 300px;" id="txtName" disabled="disabled"/>
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Salary Per Anum
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="anumsal" value="0" disabled="disabled"/>
         </td>
         <td>
         </td>
         <td colspan="3">
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Basic
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtBasic" value="0" disabled="disabled"/>
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Provident Fund
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtpf" value="0" disabled="disabled"/>
         </td>
      </tr>
       <tr>
          <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            HRA
            <label style="color: Red; font-size: small; vertical-align: middle;">
            *</label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txthra" value="0" disabled="disabled" />
         </td>
          <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            E.S.I
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtesi" value="0" disabled="disabled" />
         </td>
      </tr>
     
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Conveyance
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtConveyance" value="0" disabled="disabled" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Professional Tax
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtprotax" value="0" disabled="disabled"/>
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Special
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtspecial" value="0" disabled="disabled" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            TDS/IT
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txttds" value="0" disabled="disabled"/>
         </td>
      </tr>
       <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Travel
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txttravel" value="0" disabled="disabled" />
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            LIC
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtlic" value="0" disabled="disabled" />
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Medical
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtMedical" value="0" disabled="disabled"/>
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Other
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtSubOther" value="0" disabled="disabled" />
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Phone
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtPhone" value="0" disabled="disabled" />
         </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Other
            <label style="color: Red; font-size: small; vertical-align: middle;">*
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtAddOther" value="0" disabled="disabled" />
         </td>
      </tr>
     
      <tr>
      <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Gross Salary
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
         <td>
            <input type="text" class="form-control input-sm" style="width: 250px;" id="txtTotal" value="0" disabled="disabled"/>
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Total Less
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtless" value="0" disabled="disabled"/>
            </td>
      </tr>
       <tr>
      <td>
           </td>
         <td>
         </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Net Salary
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtnet" value="0" disabled="disabled" />
            </td>
      </tr>
     

      <tr>
           <td colspan="4" style="height:30px;">Leave Management
         </td>
      </tr>


      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            EL/PL
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtelpl" value="0" disabled="disabled" />
            </td>
             <td colspan="2" class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;color:green;">Apply before 7 days ; For Minimum 3 days.
           </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            CL
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtcl" value="0" disabled="disabled" />
            </td>
             <td colspan="2" class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;color:blue;">
             Apply before 2 days ; For Maximum 3 days.
           </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            ML/SL
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtmlsl" value="0" disabled="disabled" />
            </td>
             <td colspan="2" class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;color:orange;">
             Medical certificate is required for more than 2 days.
           </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            SL
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtsl" value="0" disabled="disabled" />
            </td>
             <td colspan="2" rowspan='2' class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;color:black;">
             Note: All the leaves should be applied before 1 PM <br> (Leaves shown here are alloted leaves. To Check or <br/> Apply for Leave Please visit Leave Management)
           </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            DL
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtdl" value="0" disabled="disabled" />
            </td>
      </tr>
      <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            OL
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txtol" value="0" disabled="disabled" />
            </td>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
            Total
            <label style="color: Red; font-size: small; vertical-align: middle;">
            </label>
         </td>
            <td>
               <input type="text" class="form-control input-sm" style="width: 250px;" id="txttotalleave" value="0" disabled="disabled" />
            </td>
        
      </tr>
   </table>
</asp:Content>


