<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PayorderReport.aspx.cs" Inherits="Entry_PayorderReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<%--====================================javascript============================================================--%>

<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        $('#txtstartdate')[0].value = fngetDate();
        $('#txtenddate')[0].value = fngetDate();
        $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
        $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

        fngetbatchcode("3");
          $('#ddlbatch').bind('change', function () {
              if ($(this).val() != "0") {
                  fngetStandard($('#ddlbatch option:selected').text());
              }
          });
          $('#ddlclass').bind("change", function () {
              if ($(this).val() != "0") {
                  fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
              }
          });
          $('#txtapplicant').bind('keyup', function (e) {
              if (($('#txtapplicant')[0].value).toLowerCase() != "yyy") {
                  fngetStudentCode($('#txtapplicant')[0].value);
              }
          });
      });


      function fnCheckDate() {
          debugger;
          $('#wait').show();
          $.ajax({
              type: "POST",
              data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',SECTION:'" + $('#ddlclass')[0].value + "',CLASS:'" + $('#ddlclass')[0].value + "',DIVISION:'" + $('#ddldivision')[0].value + "'}",
              url: "cheque_DD_NO.aspx/InsertUpdate",
              contentType: "application/json; charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  if (msg != "null" && msg != null) {
                      if (msg.d != "null" && msg.d != null) {
                          if (msg.d.length > 0) {
                              deleteRow('autocompleteTable1');
                              addTableRow('#autocompleteTable1', msg);
                              $('#tdrbillamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee + ".00";
                              $("#wait").hide();
                              $('#btnsubmit').prop('disabled', true);
                              $('#btndisplayandprint').prop('disabled', null);
                              $('#btnview').prop('disabled', null);

                          } else {
                              $('#tdrbillamount')[0].innerHTML = "";
                              $('#btndisplayandprint').attr('disabled', 'disabled');
                              $('#btnview').attr('disabled', 'disabled');
                              $("#wait").hide();
                              jAlert('Record not found.', 'Information Message', function (r) {
                                  $('#txtstartdate').focus();
                              });
                          }
                      }
                  }
              },
              error: function (msg) {
                  alert(msg.d);
                  $('#btndisplayandprint').attr('disabled', 'disabled');
                  $('#btnview').attr('disabled', 'disabled');
                  $("#wait").hide();
              }
          });
      }
      function addTableRow(jQtable, msg) {
          if ($("#txtcompanyname")[0].value.length == 2 || $("#txtcompanyname")[0].value.toLowerCase() == "yyy" || $("#txtcompanyname")[0].value.length == 3) {
              $("#tdbatch").show();
          }
          else {
              $("#tdbatch").hide();
          }

          var table = document.getElementById(jQtable.replace('#', ''));
          jQtable = $(jQtable);

          for (var z = 0; z < msg.d.length; z++) {
              var count = table.rows.length - 1;
              jQtable.each(function () {
                  var $table = $(this);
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
                              tds += "<td style='width:10%;'align='left' >";
                              tds += msg.d[z].CompanyExpense_Name;
                              tds += "</td>";
                              break;
                          case 2:
                              tds += "<td style='width:5%;'align='left' >";
                              tds += msg.d[z].Bill_Invoice_No
                              tds += "</td>";
                              break;
                          case 3:
                              tds += "<td style='width:5%;'align='left' >";
                              tds += msg.d[z].GovtNumber;
                              tds += "</td>";
                              break;
                          case 4:
                              tds += "<td style='width:5%;' >";
                              tds += msg.d[z].Date;
                              tds += "</td>";
                              break;
                          case 5:
                              tds += "<td style='width:5%;'align='center' >";
                              tds += msg.d[z].AmountToPay;
                              tds += "</td>";
                              break;
                          case 6:
                              tds += "<td style='width:5%;'align='center' >";
                              tds += msg.d[z].Rate;
                              tds += "</td>";
                              break;
                          case 7:
                              tds += "<td style='width:5%;'align='center' >";
                              tds += msg.d[z].Amount;
                              tds += "</td>";
                              break;
                          case 8:
                              tds += "<td style='width:5%;'align='center' >";
                              tds += msg.d[z].Status;
                              tds += "</td>";
                              break;

                          case 9:
                              tds += "<td style='width:5%;'align='center' >";
                              tds += msg.d[z].Caste;
                              tds += "</td>";
                              break;
                          case 10:
                              tds += "<td style='width:5%;'align='center' >";
                              tds += msg.d[z].BankName;
                              tds += "</td>";
                              break;
                          case 11:
                              tds += "<td style='width:5%;'align='center' >";
                              tds += msg.d[z].ChequeDate;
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

          //For Total
          // TOTAL DETAIL ROW
          jQtable.each(function () {
              var $table = $(this);
              var n = $('tr:last td', this).length + 1;
              var tds;
              if (((count) % 2) === 0)
                  tds = "<tr class='odd'>";
              else
                  tds = "<tr class='even'>";

              for (var i = 0; i < n; i++) {
                  switch (i) {
                      case 3:
                          if ($("#txtcompanyname")[0].value.length > 3) {
                              tds += "<td colspan='3' align='center'>TOTAL";
                              tds += "</td>";
                          }
                          else {
                              tds += "<td colspan='5' align='center'>TOTAL";
                              tds += "</td>";
                          }
                          break;
                      case 4:
                          tds += "<td style='width:5%;' align='center' >";
                          tds += msg.d[msg.d.length - 1].GrandTotalFee + '.00';
                          tds += "</td>";
                          break;
                      case 5:
                          tds += "<td style='width:5%;'align='center' >";
                          tds += "</td>";
                          break;
                      case 6:
                          tds += "<td style='width:5%;'align='center' >";
                          tds += msg.d[msg.d.length - 1].GrandTotalPaidFee;
                          tds += "</td>";
                          break;
                      //                     
                      case 7:
                          tds += "<td style='width:5%;'align='center' colspan='4' >";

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

      function deleteRow(tableID) {
          try {
              var table = document.getElementById(tableID);
              var rowCount = table.rows.length;

              for (var i = 2; i < rowCount; i++) {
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


            </script>
<%--====================================html============================================================--%>
  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Reports >> PAYORDER REPORT </span>
   
    <div class="form">
        <table width="100%" id="table1" class="data-table">
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td align="left">
                    <input id="txtenddate" onfocus="DoFocus(this);" style="width: 140px;" onblur="DoBlur(this);"
                        class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Section
                </td>
                <td style="width: 10%;">
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    Standard
                </td>
                <td align="left">
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 30%;">
                    Division
                </td>
                <td>
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td>
                </td>
                <td colspan="3" align="left">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
          <table id="autocompleteTable1" class="data-table" style="width: 100%;">
                        
                        <tr style='color:Blue;font-weight:bold;text-align:center;'>
                            <td>PAY ORDER</td>
                             <td> PAY DATE </td>
                            <td>BANK NAME</td>
                            <td>BRANCH NAME</td>
                             <td>AMOUNT</td>
                             </table>


</asp:Content>

