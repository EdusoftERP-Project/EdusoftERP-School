<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="BankMaster.aspx.cs" Inherits="Master_BankMaster_" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
      a
      {
      	color:#E8FAFA;
      }
      a:hover 
      {
      	color:#ABD5DA;
      	text-decoration:none;
      }
    </style>
      <script type="text/javascript" language="javascript">
          $(document).ready(function () {
              fngetdataOnBatchCodeEnter();
              $('#btnsubmit')[0].value = "Update";
              $('#txtfeetype').focus();
          

              //change disabeled if full rigths user not login.
              var Controlarr = new Array("#btnsubmit", "#rbtexisting", "#rbtdeletion", "", "");
              fnAccessApply(Controlarr);

          });

          function OnRadioClick(ratio) {
              debugger;
              if (ratio.value == "checked") {
                  deleteRow('autocompleteTable');
              }
              else {
                   $('#table1').show();
                   $('#txtfeetype')[0].value = "";
                   $('#btnsubmit').show;
                  $('#autocompleteTable').hide();
                  $('#hiddenID')[0].value = "";

//                  $('#table1 input:text').each(function (index) {
//                      var textbox = $(this)[0];
//                      if (textbox.alt == "")
//                          textbox.value = "";
//                      else
//                          textbox.value = "000";
//                  });
                 
//                  var Access = '<%= Session["Access"] %>';
//                  if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
//                      $('#btnsubmit').prop('disabled', null);

                  if (ratio.value == "2") {
                      debugger;
                      $('#rbtexisting').attr('checked', 'checked');
                      $('#rbtnew').prop('checked', null);

                      $('#btnsubmit')[0].value = "Update";
                      fngetdataOnBatchCodeEnter()
                      $('#autocompleteTable').show();
                     // deleteRow('autocompleteTable');
                   
                  }
                  else {
                      $('#btnsubmit')[0].value = "Submit";
//                      $('#btnsubmit').prop('disabled', null);
                      $('#rbtnew').attr('checked', 'checked');
                      $('#rbtexisting').prop('checked', null);
                  }
                  $('#txtfeetype').focus();
              }
          }

          function getmenusdetails() {
              var arr = [];
              $.ajax({
                  type: 'post',
                  datatype: 'json',
                  contenttype: 'application/json',
                  url: "../masterpage/default.aspx/getsubmmenuaccess",
                  data: '{type: "' + 41 + '"}',
                  success: function (msg) {
                      if (msg.d.length > 0) {
                          var id = "", pre = 0, pri = 0;
                          for (var i = 0; i < msg.d.length; i++) {
                              var ad = [msg.d[i].menuid];
                              arr.push(ad);
                              if (parseint(ad) == "41")
                                  pre = 1;
                              if (parseint(ad) == "42")
                                  pri = 1;
                          }
                          if (parseint(msg.d.length) > "1" && parseint(pre) == "1") {
                              for (var k = 41; k < 43; k++) {
                                  var b = true;
                                  for (var p = 0; p < arr.length; p++) {
                                      if (k == arr[p]) {
                                          b = false;
                                          var id = "#g" + k;
                                          $(id).show();
                                      }
                                  }
                                  if (b) {
                                      var id = "#g" + k;
                                      $(id).hide();
                                  }
                              }
                          }
                          var data = document.location.pathname.match(/[^\/]+$/)[0];
                          if (data == "bankmaster.aspx" && parseint(pre) == "1")
                              return false;
                          if (parseint(pre) == "1")
                              window.parent.location = "../master/bankmaster.aspx";
                          else if (parseint(pre) != "1" && parseint(pri) == "1")
                              window.parent.location = "../master/bankmaster.aspx";
                      }
                      else {
                          for (var k = 41; k < 43; k++) {
                              var id = "#g" + k;
                              $(id).show();
                          }
                      }
                  },
                  error: function () {
                      jalert('error occured.', 'error message', function (r) {
                      });
                  }
              });
          }
          function fninsertBatch() {
              debugger;


              if ($('#txtfeetype')[0].value == "") {
                  jAlert('Please Enter Bank name ', 'Information Message', function (r) {
                      $('#txtfeetype').focus();
                  });
                  return;
              }


              var ListDetails = [

               $('#txtfeetype')[0].value,

               $('input[name=radiobutton]:checked').val(),
               $('#hiddenID')[0].value
               ];
//              $('#btnsubmit').prop('disabled', 'disabled');
              var jsonText = JSON.stringify({ ilist: ListDetails });

              //call ajax methode to update
              $.ajax({
                  type: "POST",
                  data: jsonText,
                  url: "BankMaster.aspx/InsertupdateBankName",
                  contentType: "application/json; charset=utf-8",
                  dataType: "json",
                  success: function (msg) {
                      debugger;
                      if (msg.d != "") {
                          if (msg.d != "Error") {
                              switch (msg.d) {
                                  case "33":
                                      jAlert('Bank Name  already existed.', 'Information Message', function (r) {
                                          //$('#hiddenBatchID')[0].value="";
                                          $('#btnsubmit').prop('disabled', null);
                                          $('#txtfeetype').focus();
                                      });
                                      break;
                                  case "15":
                                      jAlert('Bank Name cannot be updated.\n&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Fee assign to this type.', 'Information Message', function (r) {
                                          $('#btnsubmit').prop('disabled', null);
                                          $('#txtfeetype').focus();
                                      });
                                      break;
                                  case "10":
                                      jAlert('Bank Name Inserted.', 'Information Message', function (r) {
                                          window.location.reload();
                                          $('#txtfeetype').focus();
                                      });
                                      break;
                                  case "5":
                                      jAlert('Bank Name Updated.', 'Information Message', function (r) {
                                          window.location.reload();
                                          $('#txtfeetype').focus();

                                      });
                                      break;
                                  default:
                                      jAlert('Bank Name not Updated.', 'Information Message', function (r) {
                                          $('#txtfeetype').focus();
                                      });
                                      break;
                              }
                          }
                          else {
                              jAlert('Error occured while inserting Bank Name', 'Error Message', function (r) {
                                  $('#txtfeetype').focus();
                              });
                              return;
                          }
                      }
                      else {
                          jAlert('Operation not executed, contact to administrator..', 'Information Message', function (r) {
                              $('#txtfeetype').focus();
                          });
                          return;
                      }
                  },
                  error: function (msg) {
                      jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                      });
                      return;
                      return;
                  }
              });
          }

        

          function AssignvalueTextBoxes(item) {
              $('#hiddenID')[0].value = item.ID;
              $('#txtfeetype')[0].value = item.Remarks;
              $('#txtfeetype').focus();
          }

          function fngetdataOnBatchCodeEnter() {
              debugger;
              $('#table1').hide();
              $('#autocompleteTable').show();
              deleteRow('autocompleteTable');


              $.ajax({
                  type: "POST",
                  url: "BankMaster.aspx/GetExistingOtherDetailsOnEnter",
                  data: "{}",
                  contentType: "application/json; charset=utf-8",
                  dataType: "json",
                  success: function (msg) {
                      debugger;
                      if (msg != "null" && msg != null) {
                          if (msg.d != "null" && msg.d != null) {
                              if (msg.d.length > 0) {
                                  addTableRow('#autocompleteTable', msg);
                              } else {
                                  jAlert('Record not found.', 'Information Message', function (r) {

                                  });
                              }
                          }
                      }
                  },
                  error: function (msg) {
                      alert(msg.d);
                      $('#autocompleteTable').hide();
                      $(control).focus();
                  }
              });
          }               



          
          //add /del col in table
          function addTableRow(jQtable, msg) {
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
                                  tds += msg.d[z].Remarks;
                                  tds += "</td>";
                                  break;

                              case 2:
                                  var Access = '<%= Session["Access"] %>';
                                  tds += "<td style='width:5%;'align='center' >";
                                  if ($('input[name=radiobutton]:checked').val() == "2") {
                                      if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                          tds += "<a href='#' onclick='fnGetExistingotherDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Update</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                                      tds += "<td style='width:5%;'align='center' >";
                                      tds += "&nbsp&nbsp<a href='#' onclick='fndeletebatch(" + msg.d[z].ID + ")' class='btn btn-danger btn-xs'><b>Delete</b>&emsp;<span class='glyphicon glyphicon-trash'></span>"
                                      tds += "</td>";
                                  }
                                  else {
                                      if (Access.toLowerCase() == "f")
                                          tds += "<a href='#' onclick='PromptAlert(" + msg.d[z].ID + ")' class='table-delete'></a>"
                                  }
                                  tds += "</td>";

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

          function fnGetExistingotherDetails(ID) {
              $.ajax({
                  type: "POST",
                  url: "BankMaster.aspx/GetExistingotherpefeetyDetails",
                  data: "{ID:'" + ID + "'}",
                  contentType: "application/json; charset=utf-8",
                  dataType: "json",
                  success: function (msg) {
                      if (msg.d.length > 0) {
                          $('#table1').show();
                          $('#autocompleteTable').hide();
                          AssignvalueTextBoxes(msg.d[0]);
                      }
                      else {
                          jAlert('Record not found', 'Information Message', function (r) { $('#txtfeetype').focus(); });

                      }
                  },
                  error: function () {
                      jAlert('Loading Error', 'Error Message', function (r) { $('#txtfeetype').focus(); });
                  }
              });
          }
         
          function deleteRow(tableID) {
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

          function PromptAlert(ID) {
              jConfirm('Are you sure, you want to delete this Bank type', 'Alert', function (r) {
                  if (r) {
                      fndeletebatch(ID);
                  }
              });
          }
          debugger;
          function fndeletebatch(ID) {
              $.ajax(
               {
                   type: "POST",
                   url: "BankMaster.aspx/Deletebatch",
                   data: "{ID:'" + ID + "'}",
                   contentType: "application/json; charset=utf-8",
                   dataType: "json",
                   success: function (msg) {
                       switch (msg.d) {
                           case "":
                               jAlert('Bank Name Deleted Successfully', 'Record Deleted', function (r) {
                                   location.reload("BankMaster.aspx");
                               });
                               break;
                           case "50":
                               jAlert('Bank type not deleted, Section have students.', 'Record not Deleted', function (r) { $('#txtbatchcode').focus() });
                               break;
                           case "0":
                           case "-1":
                               jAlert('Bank Name not deleted.', 'Record not Deleted', function (r) {
                                   location.reload("BankMaster.aspx");
                               });
                               break;
                       }
                   },
                   error: function () {
                       jAlert('Error occured while deleting record.' + msg, 'Error occured', function (r) { });
                   }
               });
          } 


          function validateUPI() {
              let upi = document.getElementById("txtUPI_ID").value.trim();
              let pattern = /^[a-zA-Z0-9.\-_]{2,256}@[a-zA-Z]{2,64}$/;
              if (!pattern.test(upi)) {
                  $("#txtUPI_ID").css("border", "1px solid red");
                  $('#btnsubmit').prop("disabled",true);
                  return false;
              } else {
                  $("#txtUPI_ID").css("border", "1px solid green");
                  $('#btnsubmit').prop("disabled", false);
                  return true;
              }
          }

      </script>

     <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenID" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Masters >> Create Bank Name </span>--%>
   <div class="header" style="color: floralwhite; font-family:Book Antiqua;padding-left:0px;">
   <center>
        <input type="radio" value="1" id="rbtnew"  class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;+CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" checked="checked" name="radiobutton" onclick="OnRadioClick(this);" style="display:none;"/><%--&nbsp;&nbsp;UPDATE--%>
       <%--<input
                    type="radio" value="3" id="rbtdelelation" class="inputRadio" name="radiobutton"
                    onclick="OnRadioClick(this);" />&nbsp;&nbsp;DELETION--%>
                    </center>
   </div>
   <div class="form">
        <table class=" data-table " width="100%" id="table1" style="font-family:Book Antiqua">
            <tr>
                <td colspan="2" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                Bank Name &nbsp;<span style="color:red">*</span>
                </td>
                <td>
                    <input id="txtfeetype"  class="form-control input-sm"  onKeyPress="return ValidateAlpha(event);" style="width:350px;" />
                </td></td>
                  <td class="Label" align="left" rowspan="1">
                    &nbsp;<span style="color:Red">*Note:Bank Name will use In Fees Entry Page.</span> </td>
                
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                UPI ID&nbsp;<span style="color:red">*</span>
                </td>
                <td>
                   <input id="txtUPI_ID" class="form-control input-sm" style="width:350px;text-transform:none;" onblur="validateUPI()" />
                </td>
            </tr>
            <tr>
                <td colspan="3" align="center">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                    <input class="btn btn-danger" id="btnclear" value="Refresh" type="button" onclick="location.reload();" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
           </table>
           <table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:70%;display: none;font-family:Book Antiqua">
            <tr>
                <td style="width: 5%; color:blue; " >
                    <b>Sr No</b>
                </td>
                <td style="width: 45%; color:blue; ">
                    <b>Bank Name</b>
                </td>
                <td style="width: 5%; color:blue; " align="center">
                <b>Update</b>
                </td>
                 <td style="width: 5%; color:blue; " align="center">
                <b>Delete</b>
                </td>
            </tr>
        </table>
    </div>


</asp:Content>

    