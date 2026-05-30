<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="OAPClassStander.aspx.cs" Inherits="Enquiry_OAPClassStander" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

   <script type="text/javascript">
       $(function () {
           $("#table1").hide();
           getExistingDetails("0");
           fngetStandard();
           $("#table2").show();
           $('#ddlclass option:selected').focus();
           $("#txtstartdate")[0].value = fngetDate();
           $("#txtenddate")[0].value = fngetDate();
           $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
           $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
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
       });
       function fngetStandard() {  //old
           debugger;
           $('#wait').show();
           $.ajax({
               type: "POST",
               url: "OAPClassStander.aspx/GetStandard",
               data: "",
               contentType: "application/json; charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   if (msg.d.length > 0 || msg.d[0] != "") {
                       $('#ddlclass').children('option').remove();
                       $("#ddlclass").append('<option value="0">SELECT</option>');
                       for (var i = 0; i < msg.d.length; i++) {
                           $("#ddlclass").append("<option>" + (msg.d[i].ClassFor).toUpperCase() + "</option>");
                       }
                   }
                   $('#wait').hide();
               },
               error: function (msg) {
                   jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                   });
                   $('#wait').hide();
                   return;
               }
           });
       }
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
       function radioClick(control) {
           if (control.value == "1") {
               debugger;
               $("#table1").show();
               $("#table2").hide();
               $('#btnSubmit').html("Submit");
               $("#ddlclass").focus();
               $('#rbtaddition').prop("checked", true); 
               $('#rbtupdation').prop("checked", false);
           }
           else {                        
               $('#rbtupdation').prop("checked", true);
               $('#rbtaddition').prop("checked", false);
               $("#table1").hide();
               getExistingDetails("0");
               $("#table2").show();
           }
       }

       function fnInsert() {
           debugger;
           if ($("#txtstartdate")[0].value == "" || $("#txtstartdate")[0].value == "null" || $("#txtstartdate")[0].value == "undefined") {
               jAlert("Please enter admission open date", "Alert!", function (i) {
                   $("#txtstartdate").focus();
                   return;
               });
           }
           if ($("#txtenddate")[0].value == "" || $("#txtenddate")[0].value == "null" || $("#txtenddate")[0].value == "undefined") {
               jAlert("Please enter admission closing date", "Alert!", function (i) {
                   $("#txtenddate").focus();
                   return;
               });
           }
           if ($('#ddlclass option:selected').text() == "0" || $('#ddlclass option:selected').text().toLowerCase() == "select") {
               jAlert('Please select standard.', 'Alert!', function (r) {
                   $('#ddlclass').focus();
               });
               return;
           }

           if ($("#txtRagistration")[0].value == "") {
               jAlert("Please enter Registration Fee", "Alert!", function (i) {
                   $("#txtRagistration").focus();
               });
               return;
           }

           var Isstatus = 0;
           if ($('#checkboxstatus')[0].checked)
               Isstatus = 1;
           $('#btnsubmit').prop('disabled', 'disabled');
           var ListItem = [
               $("#txtstartdate")[0].value,
               $("#txtenddate")[0].value,
               $('#ddlclass option:selected').text(),
               Isstatus,
                   $('input[name=radio]:checked').val(),
               $("#hiddenhandicapid")[0].value,
               $("#txtRagistration")[0].value
                    ];
           debugger;
           var jsonText = JSON.stringify({ ilist: ListItem });

           $.ajax({
               type: "POST",
               url: "OAPClassStander.aspx/InserUpdate",
               data: jsonText,
               dataType: "json",
               contentType: "application/json; charset=utf-8",
               success: function (data) {
                   debugger;
                   if (data.d == "10") {
                       debugger;
                       jAlert("Record Inserted Successfully", "Information Message", function (r) {
                           $('#ddlclass option:selected').focus();
                           window.location.reload();
                       });
                   }
                   else if (data.d == "-10") {
                       jAlert("Record Already Exists", "Information Message", function (r) {
                           $('#ddlclass option:selected').focus();
                           window.location.reload();
                       });                       
                   }
                   else if (data.d == "20") {
                       jAlert("Record Update  Successfully", "Information Message", function (r) {
                           $('#ddlclass option:selected').focus();
                           window.location.reload();
                       });                       
                   }
                   else if (data.d == "-20") {
                       jAlert("Record Not Update  Successfully", "Information Message", function (r) {
                           $('#ddlclass option:selected').focus();
                           window.location.reload();
                       });                      
                   }
               },
               error: function (r) {
                   jAlert("Error Description", "Information Message", r);
               }
           });

       }

       function getExistingDetails(Id) {
           debugger;
           $.ajax({
               type: "POST",
               data: "{Id:'" + Id + "'}",
               dataType: "json",
               contentType: "application/json; charset=utf-8",
               url: "OAPClassStander.aspx/GetExistingDetails",
               success: function (msg) {
                   if (msg.d.length > 0) {
                       if (Id == "0") {
                           $("#table2 tr:not(:first)").remove();
                           $.each(msg.d, function (index, item) {
                               //$('#table2').append("<tr><td style='width:10%;'>" + parseInt(index + 1) + "</td><td style='width:50%;'>" + item.HelperName + "</td><td style='width:5%;'>" + item.StartTime + "</td><td style='width:5%;'>" + item.EndTime + "</td><td style='width:5%;'>" + item.Isrule + "</td><td style='width:20%; text-align:center;'><button class='btn btn-primary text-capitalize' type='button' id='#btn" + item.ID + "' onclick=getExistingDetails(" + item.ID + ")>EDIT</button></td><td style='width:20%; text-align:center;'><button class='btn btn-danger text-capitalize' type='button' id='#btn" + item.ID + "' onclick=ConfirmDelete(" + item.ID + ")>DELETE</button></td></tr>");
                               $('#table2').append("<tr><td style='width:3%;text-align:center;'>" + parseInt(index + 1) + "</td>" +
                                   "<td style='width:50%;'>" + item.HelperName + "</td>" +
                                   "<td style='width:5%;text-align:center;'>" + item.StartTime + "</td>" +
                                   "<td style='width:5%;text-align:center;'>" + item.EndTime + "</td>" +
                                   "<td style='width:5%;text-align:center;'>" + (item.Isrule ? "<img src='../Images/LiveOAP.gif' alt='LiveOAP' style='width:45%; text-align:center;'>" : "<img src='../img/imglog/padlock.png' alt='padlock' style='width:30%; text-align:center;'>") + "</td>" +
                                   "<td style='width:10%; text-align:center;'><a href='#' onclick='getExistingDetails(" + item.ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a></td > " +
                                   "<td style='width:10%; text-align:center;'><a href='#' onclick='ConfirmDelete(" + item.ID + ")' class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></span></a></td > " +
                                   "</tr>");

                           });
                       }
                       else {
                           $('#table1').show();
                           $('#table2').hide();
                           $('#btnSubmit').html("Update");
                           $('#ddlclass')[0].value = msg.d[0].HelperName;
                           //$('#ddlclass option:selected').text() = msg.d[0].HelperName;
                           $('#hiddenhandicapid')[0].value = msg.d[0].ID;
                           $('#txtstartdate')[0].value = msg.d[0].StartTime;
                           $('#txtenddate')[0].value = msg.d[0].EndTime;
                           $('#txtRagistration')[0].value = msg.d[0].RegistrationFee;
                           debugger;
                           var isChecked = Boolean(msg.d[0].Isrule);
                           if (isChecked) {
                               $('#checkboxstatus').prop("checked", true);
                           } else {
                               $('#checkboxstatus').prop("checked", false);
                           }

                           
                           
                       }
                   }
               },
               error: function (r) {

               }

           });
       }

       function ConfirmDelete(control) {
           jConfirm("Are you sure you want to delete?", "Warning", function (r) {
               if (r) {
                   fnDelete(control);
               }
           });
       }

       function fnDelete(control) {
           debugger;

           $.ajax({
               type: "POST",
               data: "{ID:" + control + "}",
               url: "OAPClassStander.aspx/DeleteMssg",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   if (msg.d == "100") {
                       jAlert("Record deleted Successfully", "Message", function () {
                           window.location.reload();
                           deleteRow('autocompleteTable');
                           //getdetails();
                       });
                   }
                   else {
                       jAlert("Error Occured.Please try again", "Message", function () {
                           window.location.reload();
                           deleteRow('autocompleteTable');
                       });
                   }
               },
               error: function (msg) {
                   jAlert("Error Occured", "Message", function () {
                       window.location.reload();
                   });
               }
           });
       }
          
              
   </script>
    <div class="header" style="color: White;font-family: Book Antiqua;padding-left:0px;">
       <center> <label for="rbtaddition">
            <input type="radio" value="1" name="radio" id="rbtaddition"  onclick="radioClick(this)" />&nbsp;CREATE</label>
        <label for="rbtupdation">
            <input type="radio" value="2" name="radio" id="rbtupdation" style="display:none;" checked="checked" onclick="radioClick(this)" /><%--&nbsp;UPDATE--%></label></center>
    </div>
    <div>
        <input type="hidden" id="hiddenhandicapid" value="0" />
        <table class="table table-bordered" id="table1" align="center">


            <tr>
                <td class="Label" align="right" style="width: 30%;">
                  Class/Standard 
                </td>

                <td style="width: 10%;">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                  <%-- <input type="text" onkeypress="return ValidateAlpha(event);" class="form-control" id="txthandicap" />--%>
                </td>
                <td class="Label" align="left" style="width: 5%;">
                    Active for Admission  &nbsp;&nbsp;
                </td>
                <td align="left">
                   <input type="checkbox" id="checkboxstatus"/>
                </td>
                
               </tr>


                  <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Admission Open From&nbsp;&nbsp;
                </td>
                <td style="width: 20%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                <td class="Label" align="left" style="width: 15%;">
                    Admission Closing On&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                
               </tr>            
                
            
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                  Ragistration Fee
                </td>

                <td style="width: 10%;">
                   
                 <input id="txtRagistration" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
              
                
               </tr>          



            <tr>
               <td colspan="4" align="center">
                    <button type="button" id="btnSubmit" class="btn btn-primary text-capitalize" onclick="fnInsert();">
                    submit</button>
                    <button type="button" id="btnclear" class="btn btn-danger text-capitalize" onclick="location.reload();">
                        clear</button>
                    <button type="button" id="btnexit" class="btn btn-primary text-capitalize" onclick="window.location='../Home/HomeDashboard'">
                        exit</button>
                </td>
            </tr>
        </table>
        <table class="table table-bordered text-capitalize" id="table2" align="center" style="width: 100%;
            display: none; margin: 0px;">
            <tr>
                <td class="col-lg-1" 
style="color:Blue; font-family:Book Antiqua;font-weight:bold;text-align:center;">
                    Sr. No.
                </td>
                <td class="col-lg-2" 
style="color:Blue; font-family:Book Antiqua;font-weight:bold;">
                    Class/Standard Name
                </td>
                <td class="col-sm-2" 
style="color:Blue; font-family:Book Antiqua;font-weight:bold; text-align:center;">
                   Admission Open Date
                </td>
                <td class="col-sm-2" 
style="color:Blue; font-family:Book Antiqua;font-weight:bold; text-align:center;">
                   Admission Closing Date
                </td>
                <td class="col-sm-2" 
style="color:Blue; font-family:Book Antiqua;font-weight:bold; text-align:center;">
                   Active for Admission
                </td>                
                <td class="col-sm-2" 
style="color:Blue; font-family:Book Antiqua;font-weight:bold; text-align:center;">
                   Update
                </td>
                 <td class="col-sm-2" 
style="color:Blue; font-family:Book Antiqua;font-weight:bold; text-align:center;">
                   Delete
                </td>
            </tr>
        </table>
    </div>
</asp:Content>



