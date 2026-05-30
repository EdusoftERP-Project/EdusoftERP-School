<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="HostelRegistrationNew.aspx.cs" Inherits="Hostel_HostelRegistrationNew" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
   <%-- <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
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
    </style>

<%--=======================================================================JavaScript====================================================================--%>
     <script type="text/javascript">
         $(document).ready(function () {
             debugger;
             $('#txtapplicant').focus();

             $('#txtDate')[0].value = fngetDate();
             $("#txtDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

             $("#refundRow").hide();
             $("#MessFeeRow").hide();
             $("#MessButton").hide();

             GetRoomNo();

             $('#txtapplicant').bind('keydown', function (e) {
                 debugger;
                 var key = e.which;
                 if (key == 13) {
                     e.preventDefault();
                         if ($('#txtapplicant')[0].value != "" && $('#txtapplicant')[0].value != "NEW") {
                             GetDetailsOnStudentCode($('#txtapplicant'));
                         }
                 }
             });


                 $('#ddlRoomNo').on('change', function () {
                     debugger;
                     GetRoomDetails();
                 });


         });


         function checkRadio() {
             debugger;
             if ($("#radiohostel").is(':checked')) {
                 $("#MessFeeRow").hide();

                 $("#HostelButton").show();
                 $("#MessButton").hide();

                 $("#HostelFeeRow").show();
                 $("#HostelFeeRow1").show();

                 $("#roomno1").show();
                 $("#ddlRoomNo").show();

                 $("#vacancy").show();
             }
             else if ($('#radiomess').is(':checked')) {                 
                 $("#MessFeeRow").show();

                 $("#HostelButton").hide();
                 $("#MessButton").show();

                 $("#HostelFeeRow").hide();
                 $("#HostelFeeRow1").hide();

                 $("#roomno1").hide();
                 $("#ddlRoomNo").hide();

                 $("#vacancy").hide();
             }
         }

         function checkUpdate() {
             if ($("#radioAddition").is(':checked')) {
                 $("#refundRow").hide();
                 $("#btnSubmit")[0].value = "SUBMIT";
                 $("#btnSubmit1")[0].value = "SUBMIT";
             }
             else if ($("#radioUpdation").is(':checked')) {
                 $("#refundRow").show();
                 $("#btnSubmit")[0].value = "UPDATE";
                 $("#btnSubmit1")[0].value = "UPDATE";
             }
         }

         function GetRoomNo() {
             debugger;
             $.ajax({
                 type: "POST",
                 data: "{}",
                 url: "HostelRegistrationNew.aspx/GetRoomNo",
                 contentType: "application/json;charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     debugger;
                     $("#ddlRoomNo").empty();
                     $("#ddlRoomNo").append("<option value='0'>--SELECT--</option>");
                     $.each(JSON.parse(msg.d), function (index, obj) {
                         $("#ddlRoomNo").append("<option value='" + obj.ID + "'>" + obj.RoomNo + "</option>");
                     });

                 },
                 error: function (msg) {
                     jAlert('Error Occured.Please Try again.', 'Error Message', function (r) {
                     });
                 }
             });
         }

         function GetDetailsOnStudentCode(control) {
             debugger;
             $.ajax({
                 type: "POST",
                 data: "{ID:'" + $(control)[0].value + "'}",
                 url: "HostelRegistrationNew.aspx/GetStudentOnCodeEnter",
                 contentType: "application/json;charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     if (msg.d == "-10") {
                         jAlert('Record Not Found', 'Information Message', function (r) {
                         });
                     }
                     else {
                         $("#txtsurname").val(JSON.parse(msg.d)[0].SurName);
                         $('#txtname').val(JSON.parse(msg.d)[0].Name);
                         $('#txtfathername').val(JSON.parse(msg.d)[0].Father_Name);

                         $('#txtBatchCode').val(JSON.parse(msg.d)[0].BatchCOde);
                         $('#txtRollNo').val(JSON.parse(msg.d)[0].roll_number);
                         if (JSON.parse(msg.d)[0].Gender == "1") {

                             $('#rdoboy').attr('checked', true);
                             //$('#rdoboy').val(1);
                         }
                         else if (JSON.parse(msg.d)[0].Gender == "2") {
                             $('#rdogirl').attr('checked', true);
                            // $('#rdogirl').val(1);

                         }
                         $('#rdoboy').attr('disabled', true);
                         $('#rdogirl').attr('disabled', true);
                     }
                 },
                 error: function (msg) {
                     jAlert('Error Occured.Please Try again.', 'Error Message', function (r) {
                     });
                 }
             });
             
         }

         function GetRoomDetails() {
         debugger;
         $.ajax({
             type: "POST",
             data: "{RoomNO:'" + $("#ddlRoomNo option:selected").text() + "',Gender:'" + $("input[name='rbgirlboy']:checked").val() + "'}",
             url: "HostelRegistrationNew.aspx/GetRommDetails",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
             },
             error: function (msg) {
             }
         });             
         }

      </script>   
<%--=======================================================================HTML====================================================================--%>
<input type="hidden" id="vacancyID" />
<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Hostel >> Hostel Registration </span>
     <table style="width: 80%;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
          <td colspan="5" align="center">
                <input type="radio" value="1" id="radiohostel" checked="checked" class="inputRadio" name="Fees" onclick="checkRadio();"/>
                <label for="radioAddition">Hostel</label>&emsp;&emsp;
                <input type="radio" value="2" id="radiomess" class="inputRadio" name="Fees" onclick="checkRadio();"/>
                <label for="radioAddition">Mess</label>
           </td>
         </tr>
         <tr>
            <td colspan="5" align="center">
                <input type="radio" value="3" id="radioAddition" checked="checked" class="inputRadio" name="Chknewupdate" onclick="checkUpdate();"/>
                <label for="radioAddition">Addition</label>&emsp;&emsp;
                <input type="radio" value="4" id="radioUpdation" class="inputRadio" name="Chknewupdate" onclick="checkUpdate();"/>
                <label for="radioUpdation">Updation</label>
            </td>
         </tr>


         <tr>
         <td  style="vertical-align: middle; text-align: right; width: 35%;">Date :</td>
         <td style="vertical-align: middle; text-align: right;">
            <input type="text" class="form-control input-sm" id="txtDate"/>
         </td>
         <td id="tdVisitorID" style="vertical-align: middle; text-align: right; width: 35%;" >Registration ID:</td>
             <td  id="tdVisitorID2" style="vertical-align: middle; text-align: right;">
                <input type="text" class="form-control input-sm" id="txtID" disabled="disabled"   text-align:"left;" />
         </td>
         <td><span style='Color:Red;font-weight:bold;' id='vacancy'>Vacancy: 0</span></td>
         </tr>
         <tr>
                <td class="style1" style="padding-left: 2%; text-align:right;">
                    Applicant
                </td>
                <td class="style2">
                      <input id="txtapplicant" onfocus="DoFocus(this);" class="form-control input-sm" />
                </td>
                <td>
                    <input id="txtsurname" style="min-width: 200px; background-color: #FFFFCC;" class="form-control input-sm" disabled="disabled" />
                </td>
                <td>
                    <input id="txtname" style="min-width: 200px; background-color: #FFFFCC;" class="form-control input-sm" disabled="disabled" />
                </td>
                <td>
                    <input id="txtfathername" style="min-width: 200px; background-color: #FFFFCC;" class="form-control input-sm" disabled="disabled" />
                </td>
            </tr>
            <tr>
                <td class="style1" style="padding-left: 2%">
                </td>
                <td class="style2">
                </td>
                <td align="center">
                    SurName
                </td>
                <td align="center">
                    Student Name
                </td>
                <td align="center">
                    Father Name
                </td>
            </tr>
            <tr>
                <td></td>
                <td style="vertical-align: middle; text-align: right; width: 15%;">Batch Code:</td>
                <td style="width:15px;">
                    <input type="text" class="form-control input-sm" id="txtBatchCode" style="width:200px; text-align:left; text-transform: uppercase;" readonly="readonly" />
                </td>
                <td style="vertical-align: middle; text-align: right; width: 15%;">Roll No :</td>
                <td style="width:15%;">
                    <input type="text" class="form-control input-sm" id="txtRollNo" style="width:200px; text-align:left; text-transform: uppercase;" readonly="readonly" />
                </td>
           </tr> 
           <tr>
            <td></td>
            <td style="vertical-align: middle; text-align: center; width: 15%;" colspan='2'>
                <input type="radio" value="1" id="rdoboy" class="inputRadio1" checked="checked" name="rbgirlboy"  />&nbsp;Boy
                <input type="radio" value="2" id="rdogirl" class="inputRadio1" name="rbgirlboy"  />&nbsp;Girl
            </td>
            <td style="vertical-align: middle; text-align: right; width: 15%;" id="roomno1">
               Room  No :
            </td>
             <td style="vertical-align: middle; text-align: right; width: 20px;">
                <select class="form-control input-sm" id="ddlRoomNo" style="width: 20px;">
                    <option value="0">--SELECT--</option>
                </select>
             </td>
           </tr>  
           <tr id='refundRow'>
                <td style="vertical-align: middle; text-align: center; width: 15%;" colspan='3'>Cancel Registration&nbsp;&nbsp;
                    <input type="checkbox" id="Radio1" class="inputRadio1" name="rbgirlboy"  />
                </td>
                <td style="vertical-align: middle; text-align: right; width: 15%;">Refund Amount</td>
                <td style="width:15%;">
                    <input type="text" class="form-control input-sm" id="txtRefund" style="width:200px; text-align:left;" value='0' readonly="readonly" />
                </td>
           </tr>      
           <tr id='HostelFeeRow'>
                <td></td>
                <td style="vertical-align: middle; text-align: right; width: 15%;">Hostel Fee</td>
                <td style="width:15px;">
                    <input type="text" class="form-control input-sm" id="txtHostel" style="width:200px; text-align:left; text-transform: uppercase;" readonly="readonly" />
                </td>
                <td style="vertical-align: middle; text-align: right; width: 15%;">Security Deposit</td>
                <td style="width:15%;">
                    <input type="text" class="form-control input-sm" id="Text2" style="width:200px; text-align:left; text-transform: uppercase;" readonly="readonly" />
                </td>
           </tr> 
           <tr id='HostelFeeRow1'>
                <td colspan='3'></td>
                <td style="vertical-align: middle; text-align: right; width: 15%;">Total Fee</td>
                <td style="width:15%;">
                    <input type="text" class="form-control input-sm" id="Text6" style="width:200px; text-align:left; text-transform: uppercase;" readonly="readonly" />
                </td>
           </tr> 
           <tr id='MessFeeRow'>
                <td></td>
                <td style="vertical-align: middle; text-align: right; width: 15%;">Mess Fee</td>
                <td style="width:15px;">
                    <input type="text" class="form-control input-sm" id="Text3" style="width:200px; text-align:left; text-transform: uppercase;" readonly="readonly" />
                </td>
                <td style="vertical-align: middle; text-align: right; width: 15%;">Total Fee</td>
                <td style="width:15%;">
                    <input type="text" class="form-control input-sm" id="Text4" style="width:200px; text-align:left; text-transform: uppercase;" readonly="readonly" />
                </td>
           </tr> 
           <tr id='HostelButton'>
            <td colspan="5" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit" value="SUBMIT" />
                <input type="button" class="btn btn-danger btn-sm" id="btnClear" value="CLEAR" onclick="location.reload();" />
                <input type="button" style="background-color:grey;" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
          </tr>
          <tr id='MessButton'>
            <td colspan="5" style="text-align: center;">
                <input type="button" class="btn btn-primary btn-sm" id="btnSubmit1" value="SUBMIT" />
                <input type="button" class="btn btn-danger btn-sm" id="btnClear1" value="CLEAR" onclick="location.reload();" />
                <input type="button" style="background-color:grey;" id="btnExit1" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
          </tr>
    </table>

</asp:Content>

