<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" 
AutoEventWireup="true" CodeFile="Resignation.aspx.cs" Inherits="HR_Resignation" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
   <script src="../Javascript/json2.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
   <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
   <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
   <script src="../Javascript/json2.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
   <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
   <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
   <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
   <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
   <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
   <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
   <style type="text/css">
      .style1
      {
         width: 18%;
      }
      .style2
      {
         text-transform: uppercase;
         width: 10%;
      }
      .style3
      {
         position: relative;
         min-height: 1px;
         float: left;
         text-transform: uppercase;
         width: 18%;
         padding-left: 15px;
         padding-right: 15px;
         margin-left: 20px;
      }
      
      .ui-menu
      {
         list-style: none;
         padding: 2px;
         margin: 0;
         display: block;
         float: left;
      }
      .ui-menu .ui-menu
      {
         margin-top: -3px;
      }
      .ui-menu .ui-menu-item
      {
         margin: 0;
         padding: 0;
         zoom: 1;
         float: left;
         clear: left;
         width: 100%;
      }
      .ui-menu .ui-menu-item a
      {
         text-decoration: none;
         display: block;
         padding: .2em .4em;
         line-height: 1.5;
         zoom: 1;
      }
      .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
      {
         font-weight: normal;
         margin: -1px;
      }
       .even{background-color:#E5E4E2}
   </style>
   

<%--===============================================================================JavaSCript========================================================================--%>

   <script type="text/javascript">
       $(document).ready(function () {
           $('#txtdate')[0].value = fngetDate();

           $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
           $("#txtLastDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

           $('#txtName').bind('keyup', function (e) {
               fnStaffDetails($('#txtName'));
           });


       });

       function fnStaffDetails(control) {
           debugger;
           $.ajax({
               type: "POST",
               url: "Resignation.aspx/GetStaffName",
               data: "{Name:'" + $(control)[0].value + "'}",
               contentType: "application/json; charset=utf-8",
               dataType: "json",
               success: function (msg) {

                   $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {

                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#StaffID')[0].value = LTrim(RTrim(loc_array[7]));
                            $('#txtName')[0].value = LTrim(RTrim(loc_array[0]));
                            $('#txtPost')[0].value = LTrim(RTrim(loc_array[8]));

                            if ($("input[name='Chknewupdate']:checked").val() == "2") {
                                getUpdateData();
                            }
                            return false;
                        }
                    });
               },
               error: function (msg) {
                   jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                   });
                   return;
               }
           });
       }

       function Clear() {
           $("#txtName")[0].value = "";
           $("#StaffID")[0].value = "";
           $("#txtPost")[0].value = "";
           $("#txtLastDate")[0].value = "";
           $("#txtReason")[0].value = "";
           $("#txtApprovedBy")[0].value = "";
           $("#txtRemark")[0].value = "";
           $("#resign").prop('checked', false);
       }

       function InsertUpdate() {
           debugger;
           if ($("#StaffID")[0].value == "") {
               jAlert('Staff Not found.Plaese try again', 'Error Message', function (r) {
               });
               return false;
           }
           if ($("#txtLastDate")[0].value == "") {
               jAlert('Plaese enter last date', 'Error Message', function (r) {
               });
               return false;
           }
           if ($("#txtReason")[0].value == "") {
               jAlert('Plaese enter reason to leave', 'Error Message', function (r) {
               });
               return false;
           }
           if ($("#txtApprovedBy")[0].value == "") {
               jAlert('Plaese enter approved by', 'Error Message', function (r) {
               });
               return false;
           }
           if ($("#txtRemark")[0].value == "") {
               jAlert('Plaese Remark', 'Error Message', function (r) {
               });
               return false;
           }
           var checked = 1;
           if($("#resign").prop('checked', true))
           {
           checked=0;
           }

       var addList = [
           $("input[name='Chknewupdate']:checked").val(),
           $("#StaffID")[0].value,
           $("#txtLastDate")[0].value,
           $("#txtReason")[0].value,
           $("#txtApprovedBy")[0].value,
           $("#txtRemark")[0].value,
           $("#txtdate")[0].value,
           checked                  //7
           ]
       
       var jsonText = JSON.stringify({ ilist: addList });

       $.ajax({
           type: "POST",
           url: "Resignation.aspx/InserUpdateResignation",
           data: jsonText,
           contentType: "application/json; charset=utf-8",
           dataType: "json",
           success: function (msg) {
               if (msg.d == null) {
                   jAlert('Error occured. Please try again', 'Error Message', function (r) {
                   });
                   return false;
               }
               else if (msg.d == "10") {
                   jAlert('Record inserted successfully', 'Information Message', function (r) {
                   });
                   return false;
               }
               else if (msg.d == "-10") {
                   jAlert('Record not inserted','Error Message', function (r) {
                   });
                   return false;
               }
               else if (msg.d == "100") {
                   jAlert('updated succesfully','Information Message', function (r) {
                   });
                   return false;
               }
               else if (msg.d == "-100") {
                   jAlert('Record not updated', 'Error Message', function (r) {
                   });
                   return false;
               }
               else {
                   jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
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

       function getUpdateData() {
           $.ajax({
               type: "POST",
               url: "Resignation.aspx/GetEditData",
               data: "{ID:'" + $("#StaffID")[0].value + "'}",
               contentType: "application/json; charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   if (msg.d == "[]") {
                       jAlert('Record Not Found', 'Error Message', function (r) {
                           Clear();
                       });
                       return;
                   }
                   else {
                       $("#txtdate").val(JSON.parse(msg.d)[0].Resignation_Date);
                       $("#txtLastDate").val(JSON.parse(msg.d)[0].Last_Date);
                       $("#txtReason").val(JSON.parse(msg.d)[0].Reason);
                       $("#txtApprovedBy").val(JSON.parse(msg.d)[0].Approved_By);
                       $("#txtRemark").val(JSON.parse(msg.d)[0].Remark);
                       if (JSON.parse(msg.d)[0].IsResigned == "0") {
                           $("#resign").prop('checked', true);
                       }
                       else if (JSON.parse(msg.d)[0].IsResigned == "1") {
                           $("#resign").prop('checked', false);
                       }
                   }
               },
               error: function (msg) {
                   jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                   });
                   return;
               }
           });
       }

       function onRadioClick() {
           if ($("input[name='Chknewupdate']:checked").val() == "1") {
               $("#btnSubmit")[0].value = "SUBMIT";
           }
           if ($("input[name='Chknewupdate']:checked").val() == "2") {
               $("#btnSubmit")[0].value = "UPDATE";
           }
       }

   </script>

<%--===============================================================================HTML========================================================================--%>

   <input type="hidden" value="HR" class="pageHead" />
  <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Resignation Letter </span>--%>
    
    <table style="width: 70%;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio" onclick="onRadioClick();"
                    name="Chknewupdate" />
                ADDITION &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" onclick="onRadioClick();"/>UPDATION
            </td>
        </tr>
    </table>
   
    <table style="width: 70%;" class="data-table" id="tableAdd" align="center"
        border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 90px;" id="txtdate" placeholder="DD/MM/YYYY" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 25%;">
                Name
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input id="txtName" onfocus="DoFocus(this);" class="form-control input-sm" style="width:300px;" />
            </td>
        </tr>
        <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                ID
            </td>
            <td>
                <input type="text" style="width: 50px;" class="form-control input-sm" id="StaffID" readonly="readonly" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 25%;">
                Post
            </td>
            <td>
                <input type="text" style="width: 300px;" class="form-control input-sm" id="txtPost" readonly="readonly" />
            </td>
        </tr>
        <tr>
            
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Last Date
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 90px;" id="txtLastDate"
                    placeholder="DD/MM/YYYY"/>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Reason
                 <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <textarea class="form-control input-sm" style="width: 300px;" rows="2" id="txtReason"></textarea>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Approved By
                 <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 220px;" id="txtApprovedBy" />
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Remarks
                 <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 220px;" id="txtRemark" />
            </td>
        </tr>
        <tr>
             <td class="style1" style="vertical-align: middle; text-align: left; padding-right: 10px;" colspan='2'>
                Resignation Approved
            </td>
            <td>
                <input type='checkbox' id='resign' style='height:20px;' />
            </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary" id="btnSubmit" value="SUBMIT" onclick="InsertUpdate();"/>
                <input type="button" class="btn btn-primary" id="btnClear" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-primary" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
</asp:Content>

