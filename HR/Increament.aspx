<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Increament.aspx.cs" Inherits="HR_Increament" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

  <script type="text/javascript" language="javascript">

      $(document).ready(function () {
          $('#txtempid').hide();
          $('#empidd').hide();
          $('#autocompleteTable').hide();

          $('#txtdate').mask('99/99/9999', { placeholder: 'dd/mm/yyyy' });
          $('#txtdate')[0].value = fngetDate();

          $('#txtname').bind('keyup', function (e) {
              if ($('#txtname')[0].value != "") {
                  if ($('#txtname')[0].value.length >= 1) {

                      getname($('#txtname'));
                  }
              }
          });

      });

      function getname(control) {
          debugger;
          $.ajax({
              type: "post",
              url: "Increament.aspx/getname",
              data: "{ProfessorName:'" + $('#txtname')[0].value + "'}",
              contentType: "application/json; charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  debugger;
                  $('#txtname').autocomplete
				({
				    source: msg.d,
				    select: function (event, ui) {
				        var loc_array = ui.item.value.split('|');
				        $('#txtname')[0].value = LTrim(RTrim(loc_array[0]));
				        $('#txtapprovedby')[0].value = LTrim(RTrim(loc_array[1]));
				        $('#txtjoiningdate')[0].value = LTrim(RTrim(loc_array[2]));
				        $('#txtgross')[0].value = LTrim(RTrim(loc_array[3]));
				        $('#txtbasic')[0].value = LTrim(RTrim(loc_array[4]));
				        $('#txthra')[0].value = LTrim(RTrim(loc_array[5]));
				        $('#txtConvey')[0].value = LTrim(RTrim(loc_array[6]));
				        $('#txtbook')[0].value = LTrim(RTrim(loc_array[7]));
				        $('#txtcca')[0].value = LTrim(RTrim(loc_array[8]));
				        $('#txtchildedu')[0].value = LTrim(RTrim(loc_array[9]));
				        $('#txtmedium')[0].value = LTrim(RTrim(loc_array[10]));
				        $('#txttelephone')[0].value = LTrim(RTrim(loc_array[11]));
				        $('#txtbus')[0].value = LTrim(RTrim(loc_array[12]));
				        $('#txtother')[0].value = LTrim(RTrim(loc_array[13]));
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


      //  $('#txtid')[0].innerHTML,
      //  $('input[name=radiobutton]:checked').val(),
      //		$('#ddlyear option:selected').text(), //6
      function inserdata() {
          var ListDetails = [

		 $('#txtdate')[0].value,
		 $('#txtname')[0].value,
		 $('#txtjoiningdate')[0].value,
		 $('#txtapprovedby')[0].value,


		$('#txtgross')[0].value,
		$('#txtbasic')[0].value,

        $('#txthra')[0].value,
        $('#txtConvey')[0].value,
        $('#txtbook')[0].value,

        $('#txtcca')[0].value,
        $('#txtchildedu')[0].value,
        $('#txtmedium')[0].value,

        $('#txttelephone')[0].value,
        $('#txtbus')[0].value,
        $('#txtother')[0].value,
        $('#txtnewgross')[0].value,
        $('#txtincreament')[0].value,
        $('#txtapproved')[0].value,
         $('input[name=radiobutton]:checked').val(),
         $('#hiddenId')[0].value

		];
          var jsonText = JSON.stringify({ ilist: ListDetails });

          $.ajax({
              type: "POST",
              url: "Increament.aspx/CreateFile",
              data: jsonText,
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  debugger;
                  if (msg != null) {
                      if (msg.d != null && msg.d != "") {
                          if (msg.d == "100") {
                              jAlert('Data Updated Successfully.', 'Information Message', function (r) {

                              });
                          }
                          if (msg.d == "-2") {
                              jAlert('Record Already Exist.', 'Information Message', function (r) {

                                  //                              
                              });
                          }
                          else {
                              jAlert('Data Updated Successfully.', 'Information Message', function (r) {

                                  //                                  
                              });
                          }

                      }
                  }
              },
              error: function (msg) {
                  jAlert('Error while creating file.', 'Error Message', function (r) {
                      $('#btnsubmit').focus();
                  });
              }
          });

      }



      function fnGetExistingDetails(code) {
          debugger;
          $.ajax
        ({
            type: "POST",
            url: "Increament.aspx/GetExistingDetailss",
            data: "{code:'" + code + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0) {
                    if (code == "0") {
                        deleteRow('autocompleteTable');
                        $('#autocompleteTable').show();
                        addTableRow('#autocompleteTable', msg);
                        $('#autocompleteTable').show();
                        $('#table1').hide();
                    }
                    else {
                        debugger;
                        deleteRow('autocompleteTable');
                        $('#autocompleteTable').hide();
                        AssignvalueTextBoxes(msg.d[0]);
                    }
                }
                else {
                    jAlert('Record not found', 'Information Message', function (r) {
                    });
                }
            },
            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { });
            }
        });
      }
      function AssignvalueTextBoxes(item) {
          $('#txtname')[0].value = item.Name;
          $('#txtjoiningdate')[0].value = item.Date;
          $('#table1').show();
          $('#hiddenId')[0].value = item.ID;
          $('#txtapprovedby')[0].value = item.Applicant;
          $('#txtgross')[0].value = item.audiovisualfee;
          $('#txtnewgross')[0].value = item.balanceamount;
          $('#txtgross')[0].value = item.audiovisualfee;
          $('#txtbasic')[0].value = item.Aug;
          $('#txthra')[0].value = item.April;
          $('#txtcca')[0].value = item.BookSet;
          $('#txtbus')[0].value = item.Colnum;
          $('#txtother')[0].value = item.Oct;
          $('#txtincreament')[0].value = item.Feb;
          $('#txtbook')[0].value = item.ChildCount;
          $('#txtmedium')[0].value = item.Class;
          $('#txtchildedu')[0].value = item.BookSetNo;
          $('#txtConvey')[0].value = item.Busmonth;
          $('#txttelephone')[0].value = item.num;
          $('#txtapproved')[0].value = item.March;


      }




      function addTableRow(jQtable, msg) {
          debugger;
          var table = document.getElementById(jQtable.replace('#', ''));
          jQtable = $(jQtable);
          for (var z = 0; z < msg.d.length; z++) {
              var count = table.rows.length;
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
                              tds += "<td style='width:20%;'align='left' >";
                              tds += msg.d[z].Name;
                              tds += "</td>";
                              break;
                          case 2:
                              tds += "<td style='width:20%;'align='left' >";
                              tds += msg.d[z].Date;
                              tds += "</td>";
                              break;
                          case 3:
                              tds += "<td style='width:20%;'align='left' >";
                              tds += msg.d[z].Applicant;
                              tds += "</td>";
                              break;
                          case 4:
                              tds += "<td style='width:20%;'align='left' >";
                              tds += msg.d[z].audiovisualfee;
                              tds += "</td>";
                              break;

                          case 5:
                              tds += "<td style='width:20%;'align='left' >";
                              tds += msg.d[z].balanceamount;
                              tds += "</td>";
                              break;

                          case 6:
                              tds += "<td style='width:5%;'align='center' >";
                              var Access = '<%= Session["Access"] %>';
                              var username = '<%= Session["UserName"] %>'

                              if ($('input[name=radiobutton]:checked').val() == "2") {
                                  if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")

                                      tds += "<a href='#' onclick='fnGetExistingDetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>&emsp;<span class='glyphicon glyphicon-edit'></span></a>"
                              }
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



      function OnRadioClick(control) {
          debugger;
          if (control.value == 2) {
              $('#table1').hide();
              $('#autocompletetable').show();
              fnGetExistingDetails("0");
              $('#btnsubmit')[0].value = "Update";

          }
          else {
              $('#txtname')[0].value = "";
              $('#txtjoiningdate')[0].value = "";
              $('#txtapprovedby')[0].value = "";
              $('#txthra')[0].value = "";
              $('#txtcca')[0].value = "";
              $('#txtbus')[0].value = "";
              $('#txtother')[0].value = "";
              $('#txtgross')[0].value = "";

              $('#txtincreament')[0].value = "";
              $('#table1').show();
              $('#autocompleteTable').hide();

          }
      }




      function onblurCalculation(fld) {
          debugger;
          fld.className = 'normalfld';
          if (fld.value == "")
              fld.value = "0";
          var totalamount = 0;
          totalamount =
                     (parseInt($('#txtbasic')[0].value)
                   + parseInt($('#txthra')[0].value)
                   + parseInt($('#txtConvey')[0].value)
                   + parseInt($('#txtbook')[0].value)
                   + parseInt($('#txtcca')[0].value)
                   + parseInt($('#txtchildedu')[0].value)
                   + parseInt($('#txtmedium')[0].value)
                   + parseInt($('#txttelephone')[0].value)
                   + parseInt($('#txtbus')[0].value)
                   + parseInt($('#txtother')[0].value)
                   );



          $('#txtnewgross')[0].value = totalamount;

          if ($('#txtnewgross')[0].value.indexOf('.') == -1) {
              $('#txtnewgross')[0].value = totalamount + ".00";
          }
          if (fld.id != "txtbus")
              if (fld.value.indexOf('.') == -1) {
                  //                    fld.value = fld.value + ".00";

              }


      }



</script>



 <input type="hidden" id="hiddenId" enableviewstate="true" />

<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
    HR >> Increament Letter</span>--%>
         <div class="header" style="background-color: #060613; color: FloralWhite;">
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;<input type="radio"
                value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATION
                </div>
                <div class=form>
                 <table id="table1" class="data-table" style="width: 100%;">
                 <tr>
                 <td class="Label" align="right" style="width: 352px">
                 Date

                 </td>
               
                  <td style="width: 70px" class="modal-sm">
                        <input id="txtdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                            style="width:209px"   />
                    </td>
                 
                 </tr>
                 <tr>
                 <td class="Label" align="right" style="width: 352px">
                 Name
                 </td>
                 <td style="width: 70px" class="modal-sm">
                        <input id="txtname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                            style="width:246px" 
                             />
                    </td>
                    <td class="Label" id="empidd" align="right" style="width: 359px">
                     Emp_ID&nbsp;&nbsp;
                        <input id="txtempid" onfocus="DoFocus(this);" 
                               class="inputText"  />
                    </td>
                 </tr>
                     <tr>
                     <td class="Label" align="right" style="width: 352px">
                      Cofirmation Date&nbsp;&nbsp;
                        </td>
                        <td style="width: 70px" class="modal-sm">
                        <input id="txtjoiningdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                            style="width:209px"   />
                    </td>
                    <td class="Label" align="right" style="width: 359px">
                      ApprovedBy&nbsp;&nbsp;
                    
                      
                        <input id="txtapprovedby"  onfocus="DoFocus(this);" 
                              class="inputText" />
                    </td>
                </tr>
                  <tr>
                     <td class="Label" align="right" style="width: 352px">
                      Gross Salary&nbsp;&nbsp;
                        </td>
                        <td style="width: 70px" class="modal-sm">
                        <input id="txtgross" onfocus="DoFocus(this);" disabled="disabled" onblur="DoBlur(this);" class="inputText"
                            style="width:209px"   />
                    </td>

                     <tr>
                     <td class="Label" align="right" style="width: 352px">
                      Basic&nbsp;&nbsp;
                        </td>
                        <td style="width: 70px" class="modal-sm">
                        <input id="txtbasic" onfocus="DoFocus(this);"  class="inputText"
                            style="width:208px" onkeydown="fnNumericvalidation(this);" onblur="onblurCalculation(this);"  />
                    </td>
                    <td class="Label" align="right" style="width: 359px">
                      HRA&nbsp;&nbsp;
                        <input id="txthra" onfocus="DoFocus(this);" onkeydown="fnNumericvalidation(this);" onblur="onblurCalculation(this);"
                              class="inputText"  />
                    </td>
                </tr>

                   <tr>
                     <td class="Label" align="right" style="width: 352px">
                      Convey&nbsp;&nbsp;
                        </td>
                        <td style="width: 70px" class="modal-sm">
                        <input id="txtConvey" onfocus="DoFocus(this);" onblur="onblurCalculation(this);" class="inputText" onkeydown="fnNumericvalidation(this);"
                            style="width:209px"   />
                    </td>
                    <td class="Label" align="right" style="width: 359px">
                      Book&nbsp;&nbsp;
                        <input id="txtbook" onfocus="DoFocus(this);" onkeydown="fnNumericvalidation(this);" onblur="onblurCalculation(this);"
                              class="inputText"  />
                    </td>
                </tr>
                <tr>
                     <td class="Label" align="right" style="width: 352px">
                      CCA&nbsp;&nbsp;
                        </td>
                        <td style="width: 70px" class="modal-sm">
                        <input id="txtcca" onfocus="DoFocus(this);" onblur="onblurCalculation(this);" class="inputText" onkeydown="fnNumericvalidation(this);"
                            style="width:209px"  />
                    </td>
                    <td class="Label" align="right" style="width: 359px">
                      Child Edu&nbsp;&nbsp;
                        <input id="txtchildedu" onfocus="DoFocus(this);" onkeydown="fnNumericvalidation(this);" onblur="onblurCalculation(this);"
                               class="inputText"  />
                    </td>
                </tr>

                <tr>
                     <td class="Label" align="right" style="width: 352px">
                      Medical&nbsp;&nbsp;
                        </td>
                        <td style="width: 70px" class="modal-sm">
                        <input id="txtmedium" onfocus="DoFocus(this);" onblur="onblurCalculation(this);" class="inputText" onkeydown="fnNumericvalidation(this);"
                             style="width:209px"   />
                    </td>
                    <td class="Label" align="right" style="width: 359px">
                      Telephone&nbsp;&nbsp;
                        <input id="txttelephone" onfocus="DoFocus(this);"  onblur="onblurCalculation(this);"
                              class="inputText"  />
                    </td>
                </tr>

                <tr>
                     <td class="Label" align="right" style="width: 352px">
                      Bus&nbsp;&nbsp;
                        </td>
                        <td style="width: 70px" class="modal-sm">
                        <input id="txtbus" onfocus="DoFocus(this);" onblur="onblurCalculation(this);" class="inputText" onkeydown="fnNumericvalidation(this);"
                             style="width:209px"  />
                    </td>
                    <td class="Label" align="right" style="width: 359px">
                      Other&nbsp;&nbsp;
                        <input id="txtother" onfocus="DoFocus(this);" 
                              class="inputText"  />
                    </td>
                </tr>

                <tr>
                               
                    <td class="Label" align="right" style="width: 352px">
                      Increament&nbsp;&nbsp;
                      </td>
                       <td style="width: 70px" class="modal-sm">
                        <input id="txtincreament" onfocus="DoFocus(this);" onkeydown="fnNumericvalidation(this);" onblur="onblurCalculation(this);"
                               class="inputText"  />
                    </td>    
                        <td class="Label" align="right" style="width: 359px">
                      New Gross&nbsp;&nbsp;
                      
                      
                        <input id="txtnewgross" disabled="disabled" onfocus="DoFocus(this);" 
                            style="width:209px" />
                    </td>

                </tr>

                <tr>
                     <td class="modal-sm" style="width: 352px"></td>
                       <td class="Label" align="right" style="width: 70px">
                      Leave Approved&nbsp;&nbsp;
                        </td> 
                    <td class="Label" align="left" style="width: 359px">
                        <input id="txtapproved" onfocus="DoFocus(this);" 
                               class="inputText"  />
                    </td>

                    <td></td>
                </tr>

               
               <tr>
                <td colspan="5" align="center">
             
                    <input class="button" id="btnsubmit" value="Generate" type="button" onclick="inserdata();" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(this);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                  <%--    <asp:Button ID="Button1" runat="server"  name="Download" Text="Button" OnClick="btndownload_Click"
                        CssClass="downloadofferLetter" />--%>
                </td>
            </tr>

          
                

                </table>
              
              <table id="autocompleteTable" align="center" class="data-table" style="width: 80%;">
              <tr>
              <td>
               <b>Sr No</b>
              </td>
              <td>
              <b>Name</b>
              </td>
              <td>
              <b>Joining Date</b>
              </td>
              <td>
              <b>Approved By</b>
              </td>
              <td>
              <b>Gross Salary</b>
              </td>
              <td>
              <b>New Gross Salary</b>
              </td>
              <td>
              <b>Update</b>
              
              </td>
              </tr>
              </table>
           

                </div>




</asp:Content>

