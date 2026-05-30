<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ClassStander.aspx.cs" Inherits="Enquiry_ClassStander" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

   <script type="text/javascript">
       $(function () {
           $("#table1").hide();
           getExistingDetails("0");
           $("#table2").show();
           $("#txthandicap").focus();
       });

       function radioClick(control) {
           if (control.value == "1") {
               $("#table1").show();
               $("#table2").hide();
               $('#btnSubmit').html("Submit");
               $("#txthandicap")[0].value = "";
               $("#txthandicap").focus();
           }
           else {
               $("#table1").hide();
               getExistingDetails("0");
               $("#table2").show();
           }
       }

       function fnInsert() {
           debugger;
           if ($("#txthandicap")[0].value == "" || $("#txthandicap")[0].value == "null" || $("#txthandicap")[0].value == "undefined") {
               jAlert("Please Add Content To Insert Data", "Information Message", function (i) {
                   $("#txthandicap")[0].value = "";
                   $("#txthandicap").focus();
                   return false;
               });
           }
           $('#btnsubmit').prop('disabled', 'disabled');
           var ListItem = [
                   $("#txthandicap")[0].value,
                   $('input[name=radio]:checked').val(),
                   $("#hiddenhandicapid")[0].value
                    ];
           debugger;
           var jsonText = JSON.stringify({ ilist: ListItem });

           $.ajax({
               type: "POST",
               url: "ClassStander.aspx/InserUpdate",
               data: jsonText,
               dataType: "json",
               contentType: "application/json; charset=utf-8",
               success: function (data) {
                   debugger;
                   if (data.d = "10") {
                       debugger;
                       jAlert("Record Inserted Successfully", "Information Message", function (r) {
                           $("#txthandicap")[0].value = "";
                           $("#txthandicap").focus();
                           window.location.reload();
                       });
                   }
                   else if (data.d == "-10") {
                       jAlert("Record Already Exists", "Information Message");
                       window.location.reload();
                   }
                   else if (data.d == "20") {
                       jAlert("Record UPdated  Successfully", "Information Message");
                       window.location.reload();
                   }
                   else if (data.d == "-20") {
                       jAlert("Record Not Updated ", "Information Message");
                       $("#rbtaddition").attr("checked", "checked");
                       $("#txthandicap")[0].value = "";
                       $("#txthandicap").focus();
                       window.location.reload();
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
               url: "ClassStander.aspx/GetExistingDetails",
               success: function (msg) {
                   if (msg.d.length > 0) {
                       if (Id == "0") {
                           $("#table2 tr:not(:first)").remove();
                           $.each(msg.d, function (index, item) {
                               $('#table2').append("<tr><td style='width:10%;'>" + parseInt(index + 1) + "</td><td style='width:50%;'>" + item.HelperName + "</td><td style='width:20%; text-align:center;'><button class='btn btn-primary text-capitalize' type='button' id='#btn" + item.ID + "' onclick=getExistingDetails(" + item.ID + ")>EDIT</button></td><td style='width:20%; text-align:center;'><button class='btn btn-danger text-capitalize' type='button' id='#btn" + item.ID + "' onclick=ConfirmDelete(" + item.ID + ")>DELETE</button></td></tr>");
                           });
                       }

                       else {
                           $('#table1').show();
                           $('#table2').hide();
                           $('#btnSubmit').html("Update");
                           $('#txthandicap')[0].value = msg.d[0].HelperName;
                           $('#hiddenhandicapid')[0].value = msg.d[0].ID;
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
               url: "ClassStander.aspx/DeleteMssg",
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




  <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Enquiry  >> Class/ Standard Master  </span>--%>
    <div class="header" style="color: White;font-family: Book Antiqua;padding-left:0px;">
       <center> <label for="rbtaddition">
            <input type="radio" value="1" name="radio" id="rbtaddition"  onclick="radioClick(this)" />&nbsp;+CREATE</label>
        <label for="rbtupdation">
            <input type="radio" value="2" name="radio" id="rbtupdation" style="display:none;" checked="checked" onclick="radioClick(this)" /><%--&nbsp;UPDATE--%></label></center>
    </div>
    <div>
        <input type="hidden" id="hiddenhandicapid" value="0" />
        <table class="table table-bordered" id="table1" align="center" style="width: 70%;
            margin: 0px;">
            <tr>
                <td class="col-lg-2" style="height: 53px">
                     &emsp; &emsp;&emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; <label for="txthandicap"  align="center">
                        Class/Standard Name</label>
                </td>
                <td class="col-lg-2" style="height: 53px">
                    <input type="text" onkeypress="return ValidateAlpha(event);" class="form-control" id="txthandicap" />
                </td>
            </tr>
            <tr>
                 &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp;<td colspan="2" align="center">
                     &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp; &emsp;<button type="button" id="btnSubmit" class="btn btn-primary text-capitalize" onclick="fnInsert();">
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
style="color:Blue; font-family:Book Antiqua;font-weight:bold;">
                    Sr. No.
                </td>
                <td class="col-lg-2" 
style="color:Blue; font-family:Book Antiqua;font-weight:bold;">
                    Class/Standar Name
                </td>
                <td class="col-sm-2" 
style="color:Blue; font-family:Book Antiqua;font-weight:bold; text-align:center;">
                   UPDATE
                </td>
                 <td class="col-sm-2" 
style="color:Blue; font-family:Book Antiqua;font-weight:bold; text-align:center;">
                   DELETE
                </td>
            </tr>
        </table>
    </div>
</asp:Content>



