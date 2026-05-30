<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="staffcancellation.aspx.cs" Inherits="HR_staffcancellation" %>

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
           $('#txtName').focus();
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
               url: "staffcancellation.aspx/GetStaffName",
               data: "{Name:'" + $(control)[0].value + "', IsChecked:'" + $("input[name='Chknewupdate']:checked").val() + "'}",
               contentType: "application/json; charset=utf-8",
               dataType: "json",
               success: function (msg) {

                   $(control).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {

                            var loc_array = ui.item.value.split('|');
                            debugger;
                            $('#StaffID')[0].value = LTrim(RTrim(loc_array[1]));
                            var name = LTrim(RTrim(loc_array[0]));
                            //var selectedValue = jQuery(name).val().replace("'", "&#39;");

                          name = name.replace(/[\\]/gi, '');
                            $('#txtName')[0].value = name;
                            $('#txtPost')[0].value = LTrim(RTrim(loc_array[2]));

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
           $("#txtRemark")[0].value = "";
           $("#resign").prop('checked', false);
       }

       function InsertUpdate() {
           debugger;
           if ($("#StaffID")[0].value == "") {
               jAlert('Staff Not found.Plaese try again', 'Information Message', function (r) {
               });
               return false;
           }
          

           if ($("#txtRemark")[0].value == "") {
               jAlert('Plaese enter reason', 'Information Message', function (r) {
               });
               return false;
           }
           var checked = 0;
           if ($("#resign").is(':checked')) {
               checked = 1;
           }
           else {
               checked = 0;
           }

           var addList = [
           $("input[name='Chknewupdate']:checked").val(),
           $("#StaffID")[0].value,
           $("#txtRemark")[0].value,
           $("#txtdate")[0].value,
           checked                  //4
           ]

           var jsonText = JSON.stringify({ ilist: addList });

           $.ajax({
               type: "POST",
               url: "staffcancellation.aspx/InserUpdateResignation",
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
                           window.location.reload();
                       });
                       return false;
                   }
                   else if (msg.d == "-10") {
                       jAlert('Record not inserted', 'Information Message', function (r) {
                       });
                       return false;
                   }
                   else if (msg.d == "100") {
                       jAlert('Record updated succesfully', 'Information Message', function (r) {
                           window.location.reload();
                       });
                       return false;
                   }
                   else if (msg.d == "-100") {
                       jAlert('Record not updated', 'Information Message', function (r) {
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
           debugger;
           $.ajax({
               type: "POST",
               url: "staffcancellation.aspx/GetEditData",
               data: "{ID:'" + $("#StaffID")[0].value + "'}",
               contentType: "application/json; charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   if (msg.d == "[]") {
                       jAlert('Record Not Found', 'Information Message', function (r) {
                           Clear();
                       });
                       return;
                   }
                   else {
                       $("#txtdate").val(JSON.parse(msg.d)[0].CancelledDate);
                       $("#txtRemark").val(JSON.parse(msg.d)[0].Cancelledremarks);

                       if (JSON.parse(msg.d)[0].iscancelled == "0") {
                           $("#resign").prop('checked', false);
                       }
                       else if (JSON.parse(msg.d)[0].iscancelled == "1") {
                        //   $("#resign").prop('checked', true);
                           $('#resign').prop('checked', 'checked');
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
               $('#txtName').focus();
               $("#btnSubmit")[0].value = "UPDATE";
           }
       }

   </script>

<%--===============================================================================HTML========================================================================--%>

   <input type="hidden" value="HR" class="pageHead" />
 <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Staff Left/Cancellation  </span>--%>
    
    <table style="width: 100%;" class="data-table" id="table1" align="center"
        border="0">
        <tr style="display:none;">
            <td colspan="4" align="center">
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio" onclick="onRadioClick();"
                    name="Chknewupdate" />
                ADDITION &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" onclick="onRadioClick();"/>UPDATION
            </td>
        </tr>
    </table>
   
    <table style="width: 100%;" class="data-table" id="tableAdd" align="center"
        border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width:37%;">
                Date
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 50px;" id="txtdate" placeholder="DD/MM/YYYY" />
            </td>
            <td  style="width:100%; text-transform: none" >Enter Staff ID or <span style="color:Green; text-transform:capitalize">Staff Name in</span> <span style="color:Red; text-transform:capitalize">Applicant Text Box</span></td>
        </tr>
        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 25%;">
                Applicant Name
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td>
                <input id="txtName" onfocus="DoFocus(this);" class="form-control input-sm" style="width:300px;" />
            </td>
            <td  colspan="2" style="display:none;">
                <input type="text" class="form-control input-sm" style="width: 70%;"  disabled   />
            </td>
        </tr>
        <tr style="display:none;">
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
                Reson For Cancellation
                 <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td colspan="3">
                <input type="text" class="form-control input-sm" style="width: 32.5%; text-transform:uppercase" id="txtRemark" />
            </td>
        </tr>
        <tr style="display:none;">
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; " colspan='1'>
                isActive
            </td>
            <td >
                <input type='checkbox' id='resign' style='height:20px;' checked="checked" />
            </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary" id="btnSubmit" value="SUBMIT" onclick="InsertUpdate();"/>
                <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
               <%-- <input type="button" class="btn btn-primary" id="btnClear" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-primary" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />--%>
            </td>
        </tr>
    </table>
</asp:Content>

