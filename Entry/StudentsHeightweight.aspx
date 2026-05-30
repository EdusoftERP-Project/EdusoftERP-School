<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StudentsHeightweight.aspx.cs" Inherits="Entry_StudentsHeightweight" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" language="javascript">
      $(document).ready(function () {
          debugger;
          var $jq = jQuery.noConflict();
          var array;

          $('#ddlbatch').bind('change', function () {
//              deleteRow('autocompleteTable');
              if ($(this).val() != "0") {
                  fngetStandard($('#ddlbatch option:selected').text());
              }
          });

          fngetbatchcode("1");
          var Controlarr = new Array("", "#rbtexisting", "", "", "");
          fnAccessApply(Controlarr);

          $('#ddlclass').bind("change", function () {
              if ($(this).val() != "0") {
                  fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
              }
          });





 });

      function fngetdataforgrnumber() {
          debugger;
          var rbtdata = "", rbturl = "";
        
              if ($('#ddlbatch option:selected').val() == "0") {
                  jAlert('Please enter Section', 'Information Message', function (r) {
                      $('#ddlbatch').focus();
                  });
                  return;
              }
              if ($('#ddlclass option:selected').text() == "0" || $('#ddlclass option:selected').text() == "Select") {
                  jAlert('Please select class', 'Information Message', function (r) {
                      $('#ddlclass').focus();
                  });
                  return;
              }
              if ($('#ddldivision option:selected').text() == "0" || $('#ddldivision option:selected').text() == "Select") {
                  jAlert('Please select division', 'Information Message', function (r) {
                      $('#ddldivision').focus();
                  });
                  return;
              }

//          deleteRow('autocompleteTable');
          $('#autocompleteTable').show();
          $.ajax({
              type: "POST",
              url: "StudentsHeightweight.aspx/GetStudents",
              data: "{batchcode :'" + $('#ddlbatch option:selected').text() + "' , standard : '" + $('#ddlclass option:selected').text() + "',Division:'" + $('#ddldivision option:selected').text() + "', IsUpdate:'" + $('input[name=Chknewupdate]:checked').val() + "'}",
              contentType: "application/json; charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  debugger;
                  if (msg.d.length > 0 && msg.d[0] != "") {
                      addTableRowwithvalue($("#ContactDetailsTable"), msg);
                  }
              },
              error: function (msg) {
                  jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                  });
                  return;
              }

          });
     }


     function addTableRowwithvalue(jQtable, msg) {
         debugger;
         deleteRow('ContactDetailsTable');
         jQtable.each(function () {
             debugger;
             var $table = $(this);
             var n = $('tr:last td', this).length + 1;
             for (var z = 0; z < msg.d.length; z++) {
                 //                 var data = msg.d[z].split("|");
                 //                 var tds;
                 var data;
                 if (((z + 1) % 2) === 0)
                     tds = "<tr class='odd'>";
                 else
                     tds = "<tr class='even'>";
                 for (var i = 0; i < n; i++) {
                     switch (i) {
                         case 0:
                             tds += "<td style='width:5%;'align='center' >";
                             tds += (z + 1);
                             tds += "</td>";
                             break;
                         case 1:
                             tds += "<td style='width:5%;'align='left' >";
                             tds += msg.d[z].StudentCode
                             tds += "<input type='hidden' name='studentcode' id='studentcode_" + z + "' value=" + msg.d[z].StudentCode + ">"
                             tds += "</td>";
                             break;
                         case 2:
                             tds += "<td style='width:25%;'align='left' >";
                             tds += msg.d[z].Name;
                             tds += "</td>";
                             break;

                         case 3:
                             var a = z + 1;
                             tds += "<td style='width:5%;'align='left' >";
                             tds += msg.d[z].Division;
                             tds += "</td>";
                             break;
                         case 4: //  status
                             tds += "<td style='width:13%;'align='center' >";
                             var studentno = LTrim(RTrim(msg.d[z].Height)) == "" || LTrim(RTrim(msg.d[z].Height)) == "0" ? "" : LTrim(RTrim(msg.d[z].Height));
                             tds += "<input style='width:120px' type='text' maxlength='10'   onblur='fnphonenumbervalidate(this)' class='form-control input-sm' onkeypress='fnphonekeypress(this,event)' name='studentno' id='txtstudentno_" + z + "' value='" + studentno + "'>";
                             tds += "</td>";
                             break;
                         case 5:
                             debugger;
                             tds += "<td style='width:13%;'align='left';'>";
                             var fatherno = LTrim(RTrim(msg.d[z].Weight)) == "" || LTrim(RTrim(msg.d[z].Weight)) == "0" ? "" : LTrim(RTrim(msg.d[z].Weight));
                             tds += "<input style='width:120px' type='text' maxlength='10'   onblur='fnphonenumbervalidate(this)' class='form-control input-sm' onkeypress='fnphonekeypress(this,event)' name='fatherno' id='txtfatherno_" + z + "' value='" + fatherno + "'>";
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
             }
         });
         $('#ContactDetailsTable input:text').each(function (index) {
             var textbox = $(this)[0];

         });
     }

     function fnphonekeypress(obj, event)
      {
         debugger;
         var phonno = $(obj)[0].value;
         var firstchar = phonno.charAt(0)
         if (firstchar == 0) {
             if (phonno.length == 1)
                 $(obj)[0].value = "";
             else
                 $(obj)[0].value = phonno.substring(1);
         }
        // if ($(obj)[0].value.length > 9) {
             debugger;
             var key = event.charCode ? event.charCode : event.keyCode ? event.keyCode : 0;
             if (key == 13) {
               
                 var id1 = obj.id.split("_");
                 var id = "#studentcode_" + id1[1];
                 var height = "#txtstudentno_" + id1[1];
                 var weight = "#txtfatherno_" + id1[1];
                 var studentcode = $(id)[0].value;
                 var height1 = $(height)[0].value;
                 var weight1 = $(weight)[0].value;
                 $.ajax({
                     type: "POST",
                     url: "StudentsHeightweight.aspx/UpdateStudentMobile",
                     data: "{studentcode:'" + studentcode + "',Height:'" + height1 + "',weight:'" + weight1 + "'}",
                     contentType: "application/json; charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         debugger;
                         if (msg.d == "100") {
                             var x = document.getElementById("ContactDetailsTable").rows.length;
                             var id2 = obj.id.split("_");
                             if (obj.id == "txtstudentno_" + id2[1]) {
                                 $(obj).css('background-color', 'MistyRose');
                                 $("#txtfatherno_" + id2[1]).focus();
                                

                             }
                             else {

                                 $(obj).css('background-color', 'MistyRose');
                                 var string = "txtstudentno_" + (parseInt(id1[1]) + 1);
                                 $('#' + string).focus();
                            
                             }
                   }
                         else {
                             jAlert('Error while Updating contact details', 'Error Message', function (r) {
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
               //  }
             }
        // }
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
         } catch (e) {
             alert(e);
         }
     }












  </script>
  <input type="hidden" id="hiddenReceiptNo" enableviewstate="true" />
    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       
        Entry >> Student's Height & Weight</span>
<%--           <div class="header" style="background-color: #060613; color: FloralWhite;">
        <label for="rbtnew">
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;</label><label for="rbtexisting"><input
                    type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
                    name="Chknewupdate" />&nbsp;&nbsp;UPDATION</label>
    </div>--%>
    <div class="form">
        <table class="table table-striped table-condensed data-table" style="width: 100%;">
                       <tr>
                <td class="col-sm-2" align="right" style="width: 45%;">
                    Section&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <select id="ddlbatch" style="width: 145px; text-align: right;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td align="left">
                    &nbsp;
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 45%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="col-sm-2" align="right" style="width: 45%;">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" colspan="2">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
                   <table width="100%">
            <tr>
                <td align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetdataforgrnumber();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="Button1" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
      </table>
              <table class="data-table" id="ContactDetailsTable" style="width:100%;font-size: 13px;">
            <tr>
                <td class="Label" style="width:8%" id="tdSr">
                  <b>  Sr No</b>
                </td>
                <td class="Label" style="width:8%">
                   <b> Student Code</b>
                </td>
                <td class="Label" style="width:8%">
                   <b> Student Name</b>
                </td>
                <%--<td class="Label" style="width:3%">
                    Class
                </td>--%>
                <td class="Label" align="center" style="width:8%">
                   <b> Div/
                    RollNo.</b>
                </td>
                <td class="Label" style="width:8%">
                    <b>Height</b>
                </td>
                <td class="Label" style="width:8%">
                   <b>Weight</b>
                </td>
               
            </tr>
        </table>

    </div>



</asp:Content>

