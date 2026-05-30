<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StudentsRemarksForResult.aspx.cs" Inherits="Master_StudentsRemarksForResult" %>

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

              $('#txtfeetype').focus();
             // GetMenusDetails();

              //change disabeled if full rigths user not login.
              var Controlarr = new Array("#btnsubmit", "#rbtexisting", "#rbtdeletion", "", "");
              fnAccessApply(Controlarr);

          });


          function OnMenuRadioClick(ratio1) {
              debugger;
              if (ratio1.value == "11") {
                  $('#Radio1').attr('checked', 'checked');
              }
              else if (ratio1.value == "22") {
                  $('#Radio2').attr('checked', 'checked');
              }
              else {
                  $('#Radio3').attr('checked', 'checked');
              }
          }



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

                

                  if (ratio.value == "2") {
                      debugger;
                      $('#wait').show();
                      $('#rbtexisting').attr('checked', 'checked');
                      $('#rbtnew').prop('checked', null);
                      $('#btnsubmit')[0].value = "Update";
                      fngetdataOnBatchCodeEnter()
                      $('#autocompleteTable').show();
                      //$('#wait').hide();

                  }
                  else {
                      $('#btnsubmit')[0].value = "Submit";
                      $('#rbtnew').attr('checked', 'checked');
                      $('#rbtexisting').prop('checked', null);
                     // $('#wait').hide();
                  }
                  $('#txtfeetype').focus();
                 // $('#wait').hide();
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
                          if (data == "StudentsRemarksForResult.aspx" && parseint(pre) == "1")
                              return false;
                          if (parseint(pre) == "1")
                              window.parent.location = "../master/StudentsRemarksForResult.aspx";
                          else if (parseint(pre) != "1" && parseint(pri) == "1")
                              window.parent.location = "../master/StudentsRemarksForResult.aspx";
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
                  jAlert('Please Enter Remarks. ', 'Information Message', function (r) {
                      $('#txtfeetype').focus();
                  });
                  return;
              }


              var ListDetails = [
        
               $('#txtfeetype')[0].value,

               $('input[name=radiobutton]:checked').val(),
               $('#hiddenID')[0].value,
                $('input[name=radiobutton1]:checked').val()
               ];
            
              var jsonText = JSON.stringify({ ilist: ListDetails });

              //call ajax methode to update
              $.ajax({
                  type: "POST",
                  data: jsonText,
                  url: "StudentsRemarksForResult.aspx/InsertupdateRemark",
                  contentType: "application/json; charset=utf-8",
                  dataType: "json",
                  success: function (msg) {
                      debugger;
                      if (msg.d != "") {
                          if (msg.d != "Error") {
                              switch (msg.d) {
                                  case "33":
                                      jAlert('Remark already existed.', 'Information Message', function (r) {
                                        
                                          $('#btnsubmit').prop('disabled', null);
                                          $('#txtfeetype').focus();
                                      });
                                      break;
                                  case "15":
                                      jAlert('Remark cannot be updated.\n&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;Fee assign to this type.', 'Information Message', function (r) {
                                          $('#btnsubmit').prop('disabled', null);
                                          $('#txtfeetype').focus();
                                      });
                                      break;
                                  case "10":
                                      jAlert('Remark Inserted.', 'Information Message', function (r) {
                                          $('#txtfeetype').focus();
                                      });
                                      break;
                                  case "5":
                                      jAlert('Remark Updated.', 'Information Message', function (r) {
                                          $('#txtfeetype').focus();

                                      });
                                      break;
                                  default:
                                      jAlert('Remark not Updated.', 'Information Message', function (r) {
                                          $('#txtfeetype').focus();
                                      });
                                      break;
                              }
                          }
                          else {
                              jAlert('Error occured while inserting Remark', 'Error Message', function (r) {
                                  $('#txtfeetype').focus();
                              });
                              return;
                          }
                      }
                      else {
                          jAlert('Operation not executed, contact to administrator..', 'Error Message', function (r) {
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
              $('#wait').show();
              debugger;
              $('#table1').hide();
              $('#autocompleteTable').show();
              deleteRow('autocompleteTable');


              $.ajax({
                  type: "POST",
                  url: "StudentsRemarksForResult.aspx/GetExistingOtherDetailsOnEnter",
                  data: "{id:" +$('input[name=radiobutton1]:checked').val()+"}",
                  contentType: "application/json; charset=utf-8",
                  dataType: "json",
                  success: function (msg) {
                      debugger;
                      if (msg != "null" && msg != null) {
                          if (msg.d != "null" && msg.d != null) {
                              if (msg.d.length > 0) {
                                  addTableRow('#autocompleteTable', msg);
                                  $('#wait').hide();
                              } else {
                                  jAlert('Record not found.', 'Information Message', function (r) {
                                      $('#wait').hide();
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
                                          tds += "<a href='#' onclick='fnGetExistingotherDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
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
                  url: "StudentsRemarksForResult.aspx/GetExistingotherpefeetyDetails",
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
              jConfirm('Are you sure, you want to delete this other type', 'Prompt for deletion', function (r) {
                  if (r) {
                      fndeletebatch(ID);
                  }
              });
          }
         


     </script>

     <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenID" enableviewstate="true" />
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Examination >>STUDENTS REMARKS FOR RESULTS</span>

           <div  style="     text-align: center;    font-family: Book Antiqua; font-size: 17px;   background-color: #20b2aa;    color: #050D14;">

  <input type="radio" value="11" id="Radio1"  name="radiobutton1" checked="checked" onclick="OnMenuRadioClick(this);" />&nbsp;&nbsp;SPECIAL PROGRESS&nbsp;&nbsp;
   
    <input type="radio" value="22" id="Radio2"  name="radiobutton1" onclick="onmenuradioclick(this);" />&nbsp;&nbsp;INTEREST/HOBBIES&nbsp;&nbsp;
    
    <input type="radio" value="33"  id="Radio3" name="radiobutton1" onclick="OnMenuRadioClick(this);" />&nbsp;&nbsp;IMPROVEMENT NEEDED
    <%-- <input type="radio" value="11" id="Radio1"  name="radiobutton1" checked="checked" onclick="OnMenuRadioClick(this);" />&nbsp;&nbsp;REMARKS&nbsp;&nbsp;
   
    <input type="radio" value="22" id="Radio2"  name="radiobutton1" onclick="onmenuradioclick(this);" />&nbsp;&nbsp;CONDUCT/HOBBIES&nbsp;&nbsp;
    
    <input type="radio" value="33"  id="Radio3" name="radiobutton1" onclick="OnMenuRadioClick(this);" />&nbsp;&nbsp;APPLICANT/GENERAL OBSERVATION--%>
   </div>

   <div class="header" style="background-color:#D6E5F5;color:#050D14;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;CREATE&nbsp;&nbsp;<input type="radio" value="2"
                id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE
   </div>
   <div class="form">
        <table class="table table-striped table-condensed" width="100%" id="table1">
            <tr>
                <td colspan="2" style="height: 5px;">
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 35%;">
                Enter Remark :&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtfeetype"  class="form-control input-sm"  onKeyPress="return ValidateAlpha(event);" maxlength='70' style="width:350px;" />
                </td>
                  <td class="Label" align="left" rowspan="2">
                    &nbsp;</td>
                
            </tr>
            <tr>
                <td colspan="3" align="center">
                    <input class="btn btn-primary" id="btnsubmit" value="Submit" type="button" onclick="fninsertBatch();" />
                    <input class="btn btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(rbtnew);" />
                    <input class="btn btn-primary" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
           </table>
           <table id="autocompleteTable" class="table table-condensed table-bordered data-table" align="center" style="width:70%;display: none; font-family:Book Antiqua">
            <tr style="color:Blue">
                <td style="width: 5%;">
                    <b>Sr No</b>
                </td>
                <td style="width: 50%;">
                    <b>Remarks</b>
                </td>
                <td style="width: 5%;">
                <b>Update</b>
                </td>
            </tr>
        </table>
    </div>

 <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>

