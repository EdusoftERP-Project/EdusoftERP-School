<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="foodentryreports.aspx.cs" Inherits="HR_foodentryreports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
  <script type="text/javascript" language="javascript">
      $(document).ready(function () {


          $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
          $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
          $("#txtstartdate")[0].value = fngetDate();
          $("#txtenddate")[0].value = fngetDate();

          $('#txtUsername').bind('keyup', function (e) {
              debugger;
              if ($('#txtUsername')[0].value != "") {
                  if ($('#txtUsername')[0].value.length >= 1) {

                  }
              }
          });
      });



      function fngetdata() {
          deleteRow('autocompleteTable');

          $.ajax({
              type: "POST",
              data: "{START:'" + $('#txtstartdate')[0].value + "',END:'" + $('#txtenddate')[0].value + "'}",
              url: "foodentryreports.aspx/Getbookdetails",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  if (msg != "null" && msg != null) {
                      if (msg.d != "null" && msg.d != null) {
                          if (msg.d.length > 0) {
                              addTableRow('#autocompleteTable', msg);
                              $('#btnsubmit').attr('disabled', true);
                              //enable download button
                              $('#btndownload').attr('disabled', null);
                              $('#btnview').attr('disabled', null);

                          } else {

                              $('#btndownload').attr('disabled', 'disabled');
                              $('#btnview').attr('disabled', 'disabled');
                              jAlert('Record not found.', 'Information Message', function (r) {
                                  $('#txtstartdate').focus();
                              });
                          }
                      }
                  }
              },
              error: function (msg) {
                  alert(msg.d);
                  $('#btndownload').attr('disabled', 'disabled');
                  $('#btnview').attr('disabled', 'disabled');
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
                          //                            case 1: 
                          //                                tds += "<td style='width:5%;'align='left' >"; 
                          //                                tds += msg.d[z].BookName; 
                          //                                tds += "</td>"; 
                          //                                break; 
                          case 1:
                              tds += "<td style='width:10%;'align='left' >";
                              tds += msg.d[z].ID
                              tds += "</td>";
                              break;
                          case 2:
                              tds += "<td style='width:15%;'align='left' >";
                              tds += msg.d[z].Name;
                              tds += "</td>";
                              break;
                          case 3:
                              tds += "<td style='width:15%;'align='left' >";
                              tds += msg.d[z].balanceamount;
                              tds += "</td>";
                              break;
                       
                          case 4:
                              tds += "<td style='width:8%;'align='left' >";
                              tds += msg.d[z].BalanceFee;
                              tds += "</td>";
                              break;
                      
                          case 5:
                              tds += "<td style='width:5%;'align='left' >";
                              tds += msg.d[z].BalanceFeeNEW;
                              tds += "</td>";
                              break;

                          case 6:
                              tds += "<td style='width:5%;'align='left' >";
                              tds += msg.d[z].audiovisualfee;
                              tds += "</td>";
                              break;

                        

                      }
                  }
                  tds += '</tr>';
                  //total
                  if ($('tbody', this).length > 0) {
                      $('tbody', this).append(tds);
                  }
                  else {
                      $(this).append(tds);
                  }
              });
          }

          //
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


      function ShowmodaldialogueBox() {
          $.ajax({
              type: "POST",
              url: "foodentryreports.aspx/ViewFile",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function () {
                  window.open('../reports/ReportViewer.aspx?FileName=FOODREPORT.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
              },
              error: function () {
                  // alert(msg.d);
                  $('#btndownload').attr('disabled', 'disabled');
                  $('#btnview').attr('disabled', 'disabled');
              }
          });
      }

</script>
  <input type="hidden" id="hiddenbreakfast" enableviewstate="true" />
    <input type="hidden" id="hiddentotal" enableviewstate="true" />
  <input type="hidden" id="hiddenlunch" enableviewstate="true" />
  <input type="hidden" id="hiddendinner" enableviewstate="true" />
   <input type="hidden" id="hiddenamount" enableviewstate="true" />
<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       HR>> FoodEntryReports</span>--%>
        <div class="header" style="padding-left: 40%; background-color: #060613">
        <table style="font-size: 16px;">
            <tr>
                <td id="g43" <%--style="display: none;"--%>>
                    <a href="StaffFooding.aspx">
                        <input type="radio"  value="9" id="rbtmonth" class="inputRadio" name="menu" onclick="window.open('StaffFooding.aspx','_self');" />&nbsp;&nbsp;STAFF FOODING 
                        </a>&nbsp;&nbsp;
                </td>
                <td id="g44" <%--style="display: none;"--%>>
                    <a href="StaffFoodingEntry.aspx">
                        <input type="radio"  value="3" id="rbtcomputer" class="inputRadio" 
                            name="menu" onclick="window.open('StaffFoodingEntry.aspx','_self');" />&nbsp;&nbsp;STAFF FOODING ENTRY
                        </a>
                </td>
                <td id="g45">
                <a href="foodentryreports.aspx">
                <input type="radio" value="3" id="rbreport" class="inputRadio"  checked="checked"
                  name="menu" onclick="window.open('foodentryreports.aspx','_self');"/>STAFF FOODING REPORT
                </a>
                </td>
            </tr>
        </table>
    </div>
    <div class="form">
        <table width="50%" id="tbladdition" class="table table-striped table-condensed" border='0'>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 110px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                <td class="Label" align="right">
                    End Date&nbsp;&nbsp;
                </td>
                 <td>
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 110px;" onblur="DoBlur(this);" class="form-control input-sm" />
                </td>
                
            </tr>
            <tr>
                <td colspan="6" align="center">
                    <input class="button btn-primary" id="btnSubmit" type="button" value="Submit" onclick="fngetdata()" />&nbsp;
                   
                    <input class="button" id="btnDisplay" type="button"style="background-color:orange" value="Print" onclick="ShowmodaldialogueBox()"
                        />&nbsp;
                  <%--  <input class="button btn-danger" style="background-color:red" id="btnClear" type="button" value="Clear" onclick="location.href='../HR/StaffFoodingEntry.aspx'" />&nbsp;--%>
                  <%--  <input class="button" id="Button1" type="button" style="background-color:lightgrey" value="Save" onclick="fninsertrollno()" />--%>
                    <input class="button" id="btnclear" type="button" style="background-color:lightgrey" value="Exit" onclick="location.href='../Home/HomPg.aspx'" />
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td>
                    Sr No
                </td>
                <td>
                   Name
                </td>
               
                <td>
                  ID
                </td>
                <td>
                  BreakFast
                </td>
                <td>
                   Lunch
                </td>
                 <td>
                   Dinner
                </td>
                <td>
                 Total Amount
                </td>
            </tr>
        </table>
    </div>

</asp:Content>

