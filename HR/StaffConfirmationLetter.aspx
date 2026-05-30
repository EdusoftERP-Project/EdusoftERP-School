<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffConfirmationLetter.aspx.cs" Inherits="HR_StaffConfirmationLetter" %>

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
  <%-- <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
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

<%--================================================================================JavaScript=========================================================================--%>

<script type="text/javascript">
    $(document).ready(function () {
        $('#txtdate')[0].value = fngetDate();
        $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

        $(".disabled").attr("disabled", true);
        $(".disabled").attr("disabled", true);
        $("#btnDisplay").attr("disabled", true);
        $('#txtName').bind('keyup', function (e) {
            fnStaffDetails($('#txtName'));
        });

    });

       function fnStaffDetails(control) {
           debugger;
           $.ajax({
               type: "POST",
               url: "StaffConfirmationLetter.aspx/GetStaffName",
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
                            fnSalaryDetails($('#StaffID')[0].value);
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


       function fnSalaryDetails(id) {
           // alert(id);
          debugger;
          $.ajax({
              type: "POST",
              url: "StaffConfirmationLetter.aspx/GetStaffDetails",
              data: "{ID:'" + id + "',RadioVal:'" + $("input[name='Chknewupdate']:checked").val() + "'}",
              contentType: "application/json; charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  if (msg.d == "[]") {
                      jAlert('Record Not Found or Already Exists', 'Information Message', function (r) {
                      });
                      return;
                  }
                  $("#PrevBasic").val(JSON.parse(msg.d)[0].Basic);
                  $("#PrevHRA").val(JSON.parse(msg.d)[0].HRA);
                  $("#PrevCA").val(JSON.parse(msg.d)[0].Conveyance);
                  $("#PrevSpecial").val(JSON.parse(msg.d)[0].Special);
                  $("#PrevTravel").val(JSON.parse(msg.d)[0].Travel);
                  $("#PrevMedical").val(JSON.parse(msg.d)[0].Medical);
                  $("#PrevPhone").val(JSON.parse(msg.d)[0].Phone);
                  $("#PrevAddOther").val(JSON.parse(msg.d)[0].AddOther);
                  $("#PrevGross").val(JSON.parse(msg.d)[0].GrossSalary);

                  $("#PrevPF").val(JSON.parse(msg.d)[0].PF);
                  $("#PrevESI").val(JSON.parse(msg.d)[0].ESI);
                  $("#PrevProTax").val(JSON.parse(msg.d)[0].ProTax);
                  $("#PrevTDSIT").val(JSON.parse(msg.d)[0].TDSIT);
                  $("#PrevLIC").val(JSON.parse(msg.d)[0].LIC);
                  $("#PrevSubOther").val(JSON.parse(msg.d)[0].SubOther);
                  $("#PrevLess").val(JSON.parse(msg.d)[0].TotalLess);
                  $("#PrevAnumSal").val(JSON.parse(msg.d)[0].AnumSalary);
                  $("#PrevNet").val(JSON.parse(msg.d)[0].NetSal);

                  $("#PrevEL").val(JSON.parse(msg.d)[0].EL);
                  $("#PrevCL").val(JSON.parse(msg.d)[0].CL);
                  $("#PrevML").val(JSON.parse(msg.d)[0].ML);
                  $("#PrevSL").val(JSON.parse(msg.d)[0].SL);
                  $("#PrevDL").val(JSON.parse(msg.d)[0].DL);
                  $("#PrevOL").val(JSON.parse(msg.d)[0].OL);
                  $("#PrevTotalLeave").val(JSON.parse(msg.d)[0].TotalLeave);

                  //For Updation
                  if ($("input[name='Chknewupdate']:checked").val() == "2") {
                      $("#NewBasic").val(JSON.parse(msg.d)[0].Con_Basic);
                      $("#NewHRA").val(JSON.parse(msg.d)[0].Con_HRA);
                      $("#NewCA").val(JSON.parse(msg.d)[0].Con_Conveyance);
                      $("#NewSpecial").val(JSON.parse(msg.d)[0].Con_Special);
                      $("#NewTravel").val(JSON.parse(msg.d)[0].Con_Travel);
                      $("#NewMedical").val(JSON.parse(msg.d)[0].Con_Medical);
                      $("#NewPhone").val(JSON.parse(msg.d)[0].Con_Phone);
                      $("#NewAddOther").val(JSON.parse(msg.d)[0].Con_AddOther);
                      $("#NewGross").val(JSON.parse(msg.d)[0].Con_GrossSalary);

                      $("#NewPF").val(JSON.parse(msg.d)[0].Con_PF);
                      $("#NewESI").val(JSON.parse(msg.d)[0].Con_ESI);
                      $("#NewProTax").val(JSON.parse(msg.d)[0].Con_ProTax);
                      $("#NewTDSIT").val(JSON.parse(msg.d)[0].Con_TDSIT);
                      $("#NewLIC").val(JSON.parse(msg.d)[0].Con_LIC);
                      $("#NewSubOther").val(JSON.parse(msg.d)[0].Con_SubOther);
                      $("#NewLess").val(JSON.parse(msg.d)[0].Con_TotalLess);
                      $("#NewAnumSal").val(JSON.parse(msg.d)[0].Con_AnumSalary);
                      $("#NewNet").val(JSON.parse(msg.d)[0].Con_NetSal);

                      $("#NewEL").val(JSON.parse(msg.d)[0].Con_EL);
                      $("#NewCL").val(JSON.parse(msg.d)[0].Con_CL);
                      $("#NewML").val(JSON.parse(msg.d)[0].Con_ML);
                      $("#NewSL").val(JSON.parse(msg.d)[0].Con_SL);
                      $("#NewDL").val(JSON.parse(msg.d)[0].Con_DL);
                      $("#NewOL").val(JSON.parse(msg.d)[0].Con_OL);
                      $("#NewTotalLeave").val(JSON.parse(msg.d)[0].Con_TotalLeave);

                  }

              },
              error: function (msg) {
              }
          });
       }

       function Calc() {
           debugger;
           //$("#NewHRA")[0].value = parseFloat($("#NewBasic")[0].value *10) / 100;
           $("#NewHRA")[0].value = parseFloat($("#NewHRA")[0].value);
           $("#NewGross")[0].value = parseFloat($("#NewBasic")[0].value) + parseFloat($("#NewHRA")[0].value) + parseFloat($("#NewCA")[0].value) +
                                     parseFloat($("#NewSpecial")[0].value) + parseFloat($("#NewTravel")[0].value) + parseFloat($("#NewMedical")[0].value) +
                                     parseFloat($("#NewPhone")[0].value) + parseFloat($("#NewAddOther")[0].value);

           $("#NewLess")[0].value = parseFloat($("#NewPF")[0].value)+parseFloat($("#NewESI")[0].value)+parseFloat($("#NewProTax")[0].value)+parseFloat($("#NewTDSIT")[0].value)+
                                    parseFloat($("#NewLIC")[0].value) + parseFloat($("#NewSubOther")[0].value);

           $("#NewNet")[0].value = parseFloat($("#NewGross")[0].value) - parseFloat($("#NewLess")[0].value);

           $("#NewAnumSal")[0].value = 12 * parseFloat($("#NewGross")[0].value);

           $("#NewTotalLeave")[0].value = parseFloat($("#NewEL")[0].value) + parseFloat($("#NewCL")[0].value) + parseFloat($("#NewML")[0].value) + parseFloat($("#NewSL")[0].value) +
                                   parseFloat($("#NewDL")[0].value) + parseFloat($("#NewOL")[0].value);

       }

       function InsertUpdate() {
           debugger;

           if (LTrim(RTrim($('#txtName')[0].value)) == '') {
               jAlert('Please enter Staff Name', 'Information Message', function (r) {
                   $("#txtName")[0].value = "";
                   $('#txtName').focus();                   
               });
               return
           }

           var addList = [
                  $("input[name='Chknewupdate']:checked").val(),   //0

                  $("#NewBasic")[0].value,
                  $("#NewHRA")[0].value,
                  $("#NewCA")[0].value,
                  $("#NewSpecial")[0].value,
                  $("#NewTravel")[0].value,
                  $("#NewMedical")[0].value,
                  $("#NewPhone")[0].value,
                  $("#NewAddOther")[0].value,
                  $("#NewGross")[0].value,         //9

                  $("#NewPF")[0].value,
                  $("#NewESI")[0].value,
                  $("#NewProTax")[0].value,
                  $("#NewTDSIT")[0].value,
                  $("#NewLIC")[0].value,
                  $("#NewSubOther")[0].value,
                  $("#NewLess")[0].value,
                  $("#NewAnumSal")[0].value,
                  $("#NewNet")[0].value,       //18

                  $("#NewEL")[0].value,
                  $("#NewCL")[0].value,
                  $("#NewML")[0].value,
                  $("#NewSL")[0].value,
                  $("#NewDL")[0].value,
                  $("#NewOL")[0].value,
                  $("#NewTotalLeave")[0].value,     //25

                  $("#StaffID")[0].value,
                  $("#txtdate")[0].value
           ]
           var jsonText = JSON.stringify({ ilist: addList });

           $.ajax({
               type: "POST",
               url: "StaffConfirmationLetter.aspx/InserUpdateConfirmation",
               data: jsonText,
               contentType: "application/json; charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   debugger;
                   if (msg.d == "10") {
                       jAlert('Record Added Successfully', 'Information Message', function (r) {
                           $("#btnSubmit").attr("disabled", true);
                           $("#btnDisplay").attr("disabled", false);
                       });
                       return;
                   }
                   else if (msg.d == "-10") {
                       jAlert('Record Not Inserted', 'Information Message', function (r) {
                           $("#btnSubmit").attr("disabled", true);
                       });
                       return;
                   }
                   else if (msg.d == "100") {
                       jAlert('Record Updated Succesfully', 'Information Message', function (r) {
                           $("#btnSubmit").attr("disabled", true);
                           $("#btnDisplay").attr("disabled", false);
                       });
                       return;
                   }
                   else if (msg.d == "-100") {
                       jAlert('Record Not Updated', 'Information Message', function (r) {
                           $("#btnSubmit").attr("disabled", true);
                       });
                       return;
                   }
                   else if (msg.d == null) {
                       jAlert('Error Occured Please Try Again', 'Error Message', function (r) {
                           $("#btnSubmit").attr("disabled", true);
                       });
                       return;
                   }
                   else {
                       jAlert('Error Occured Please Try Again', 'Error Message', function (r) {
                           $("#btnSubmit").attr("disabled", true);
                       });
                       return;
                   }
               },
               error: function (msg) {
               }
           });

       }


       function DisplayFile() {
           $.ajax({
               type: "POST",
               url: "StaffConfirmationLetter.aspx/CreateConfirmationLetter",
               data: "{ID:'" + $("#StaffID")[0].value + "',Date:'" + $("#txtdate")[0].value + "'}",
               contentType: "application/json; charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   window.open('../reports/ReportViewer.aspx?FileName=ConfirmationLetter.html&Form=HTML', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
               },
               error: function (msg) {
               }
           });
       }

       function OnRadioClick(control) {
           if (control.value == "1") {
               $("#btnSubmit")[0].value = "SUBMIT";
           }
           else if (control.value == "2") {
               $("#btnSubmit")[0].value = "UPDATE";
           }
       }
</script>

<%--=====================================================================================HTML==============================================================================--%>
      <input type="hidden" id="StaffID" enableviewstate="true" />
     <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Confirmation Letter </span>--%>

    <div class="header" style="color:White;padding-left:0px;">
    <center>
    <table  id="table1" >
        <tr>
            <td colspan='3' >
                <input type="radio" value="1" id="rbtPresent" checked="checked" class="inputRadio"
                    name="Chknewupdate" onclick="OnRadioClick(this);"/>
                    ADD 
                <input type="radio" value="2" id="rbtLeft" class="inputRadio" name="Chknewupdate" onclick="OnRadioClick(this);" />VIEW 
            </td>
        </tr>
    </table></center>
    </div>
     
     <table style="width: 70%;" class="data-table" id="table2" align="center"
        border="0">
        <tr>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">Name:</td>
             <td><input type="text" class="form-control input-sm" style="width: 250px;" id="txtName"/></td>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">Date: </td>
             <td>
                <input type="text" class="form-control input-sm" style="width: 90px;" id="txtdate"
                    placeholder="DD/MM/YYYY" />
            </td>
        </tr>
        <tr>
            <td colspan='2'></td>
            <td class="style1" style="vertical-align: middle; text-align: center; padding-right: 10px;">Previous Record</td>
            <td class="style1" style="vertical-align: middle; text-align: center; padding-right: 10px;">Increment</td>
        </tr>
        <tr>
            <td colspan='2'>Basic :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevBasic"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewBasic" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2'><%--Grade Pay--%>HRA :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevCA"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewCA" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2'><%--House Rent Allowance--%>Conveyance :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevHRA"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewHRA" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2'>Special :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevSpecial"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewSpecial" value='0' onblur='Calc();'/></td>
        </tr>
        <tr style='display:none;'>
            <td colspan='2'>Travel Allowance :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevTravel"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewTravel" value='0' onblur='Calc();'/></td>
        </tr>
        <tr style='display:none;'>
            <td colspan='2'>Medical Allowance :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevMedical"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewMedical" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2'>Phone :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevPhone"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewPhone" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2'>Other :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevAddOther"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewAddOther" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2' align="right">Gross Salary :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevGross"/></td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="NewGross" value='0' onblur='Calc();'/></td>
        </tr>
        


        <tr>
        <td colspan='4'>Less Amount</td>
        </tr>
        <tr>
            <td colspan='2'>Provident Fund :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevPF"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewPF" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2'>E.S.I. :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevESI"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewESI" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2'>Professional Tax :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevProTax"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewProTax" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2'>TDS/IT :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevTDSIT"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewTDSIT" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2'>Insurance :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevLIC"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewLIC" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2'>Other :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevSubOther"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewSubOther" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2' align="right">Total Less :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevLess"/></td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="NewLess" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2' align="right">Salary Per Anum :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevAnumSal"/></td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="NewAnumSal" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2' align="right">Net Salary :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevNet"/></td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="NewNet" value='0' onblur='Calc();'/></td>
        </tr>
        


        <tr>
        <td colspan='4'>Leave Details</td>
        </tr>
        <tr>
            <td colspan='2'>PL :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevEL"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewEL" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2'>CL :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevCL"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewCL" value='0' onblur='Calc();'/></td>
        </tr>
        <tr style="display:none;">
            <td colspan='2'>ML :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevML"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewML" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2'>SL :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevSL"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewSL" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2'>ML :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevDL"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewDL" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2'>OL :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevOL"/></td>
            <td ><input type="text" class="form-control input-sm" style="width: 100px;" id="NewOL" value='0' onblur='Calc();'/></td>
        </tr>
        <tr>
            <td colspan='2' align="right">Total Leave :</td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="PrevTotalLeave"/></td>
            <td ><input type="text" class="form-control input-sm disabled" style="width: 100px;" id="NewTotalLeave" value='0' onblur='Calc();'/></td>
        </tr>



        <tr>  
             <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-success btn-sm" id="btnSubmit" value="Submit" onclick="InsertUpdate();"/>
                   <input type="button" class="btn btn-danger btn-sm" id="btnDisplay" value="Generate" onclick="DisplayFile();" />
                <input type="button" class="btn btn-warning btn-sm" id="btnclear" value="CLEAR" onclick="location.reload();" />
                <input type="button" class="btn" id="btnexit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
             
            </td> 
        </tr>
    
    </table>

</asp:Content>

