<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="ResignationLetter.aspx.cs" Inherits="HR_ResignationLetter" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        $('#txtstartdate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
        $('#txtenddate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
        $('#txtstartdate')[0].value = fngetDate();
        $('#Button1').prop('disabled', true);

        //        $("#<%=Button1.ClientID %>")[0].hide();

        $('#txtname').bind('keyup', function (e) {
            if ($('#txtname')[0].value != "") {
                if ($('#txtname')[0].value.length >= 1) {
                    fngetTeacher($('#txtname')[0].value);
                }
            }
        });

    });



    function fngetTeacher(control) {
        debugger;
        if (control != "") {
            $.ajax({
                type: "POST",
                url: "ResignationLetter.aspx/GenerateLetter",
                data: "{ProfessorName:'" + control + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $('#txtname').autocomplete
				    ({
				        source: msg.d,
				        select: function (event, ui) {
				            var loc_array = ui.item.value.split('|');

				            $('#txtname')[0].value = LTrim(RTrim(loc_array[0]));
				            $('#txtempid')[0].value = LTrim(RTrim(loc_array[1]));
				            $('#txtpost')[0].value = LTrim(RTrim(loc_array[2]));

				            //				            $('#hiddencode')[0].value = LTrim(RTrim(loc_array[0]));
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
    }






    function inserdata() {
        debugger;

        var ListDetails = [$('#txtstartdate')[0].value,
                   $('#txtname')[0].value,
                   $('#txtempid')[0].value,
                   $('#txtpost')[0].value,
                    $('#txtenddate')[0].value,
                    $('#txtreason')[0].value,
                    $('#txtapprovedby')[0].value,
                   $('input[name=radiobutton]:checked').val(),
                   $('#hidden1')[0].value
        ];
          var jsonText = JSON.stringify({ ilist: ListDetails });
          $.ajax({
              type: "POST",
              data: jsonText,
              url: "ResignationLetter.aspx/insertrecords",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  if (msg != null) {
                      if (msg.d != null && msg.d != "") {
                          if (msg.d == "Success") {
                              jAlert('File Created.', 'Information Message', function (r) {

                              });
                          }
                          if (msg.d == "-2") {
                              jAlert('Record Already Exist.', 'Information Message', function (r) {
                               
                              

                              });
                          }
                          else {
                              jAlert('File Created..', 'Information Message', function (r) {
                                  debugger;
                                  $("#<%=Button1.ClientID %>")[0].click();
                                  $('#Button1').attr('disabled', 'disabled');
                              });
                          }

                      }
                  }

              },
              Error: function () {
              }
          });
      }


      function AssignvalueTextBoxes(item) {
          $('#hidden1')[0].value = item.ID;
          $('#txtname')[0].value = item.Name;
          $('#txtempid')[0].value = item.Alternateno;
          $('#txtpost')[0].value = item.Applicant;
          $('#txtreason')[0].value = item.LeaveReason;
          $('#txtstartdate')[0].value = item.Date;
          $('#txtenddate')[0].value = item.LCDate;
          $('#txtapprovedby')[0].value = item.BankName;

     }


      function fnGetExistingDetails(code) {
          debugger;
          $.ajax
        ({
            type: "POST",
            url: "ResignationLetter.aspx/GetExistingDetails",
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
                        $('#table1').show();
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



      function addTableRow(jQtable, msg) {
          var table = document.getElementById(jQtable.replace('#', ''));
          jQtable = $(jQtable);

          for (var z = 0; z < msg.d.length; z++) {
              var count = table.rows.length;
              var prefix = "";
              if (parseInt(msg.d[z].Source) == "0")
                  prefix = "Mr.";
              else if (parseInt(msg.d[z].Source) == "1")
                  prefix = "Ms.";
              else if (parseInt(msg.d[z].Source) == "2")
                  prefix = "Mrs.";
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
                              tds += "<td style='width:7%;'align='center'>";
                              tds += count;
                              tds += "</td>";
                              break;
                          case 1:
                              tds += "<td style='width:10%;'align='left'>";
                              tds += prefix + '' + msg.d[z].Name;
                              tds += "</td>";
                              break;
                          case 2:
                              tds += "<td style='width:10%;'align='left'>";
                              tds += msg.d[z].Applicant;
                              tds += "</td>";
                              break;
                          case 3:
                              tds += "<td style='width:10%;'align='left' >";
                              tds += msg.d[z].BankName;
                              tds += "</td>";
                              break;

                          case 5:
                              tds += "<td style='width:15%;' align='center'>";
                              var Access = '<%= Session["Access"] %>';
                              //if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                              tds += "<a href='#'  onclick='fnGetExistingDetails(" + msg.d[z].ID + ")' class='table-edits'> </a>Edit"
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


      function OnRadioClick(radio) {
          debugger;

          $('#txtname')[0].value = "";
          $('#txtempid')[0].value = "";
          $('#txtpost')[0].value = "";
          $('#txtreason')[0].value = "";
          $('#txtapprovedby')[0].value = "";
          $('#txtenddate')[0].value = "";

          $('#table1').show();

          $('#txtstartdate')[0].value = fngetDate();
//          $('#txtenddate')[0].value = fngetDate();


          deleteRow('autocompleteTable');
          $('#autocompleteTable').hide();

          $('#rbtnew').attr('checked', 'checked');
          if (radio.value == "2") {
              $('#txtname')[0].value = "";
              $('#table1').hide();

              $('#autocompleteTable').show();
              fnGetExistingDetails("0");
//              $('#txtdate')[0].value = fngetDate();
//              $('#txtenddate')[0].value = fngetDate();
              $('#rbtexisting').attr('checked', 'checked');
              $('#rbtnew').prop('checked', null);
              $('#btnsubmit').attr('disabled', null);
          }
          else
              $('#btnsubmit').attr('disabled', null);
      }







      </script>
         <input type="hidden" id="hidden1" enableviewstate="true" />

<input type="hidden" id="hiddenid" enableviewstate="true" />
  <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >> Resignation Letter</span>--%>
    <div class="header" style="background-color: #060613; color: FloralWhite; display:none;">
    </div>
    <div class="header" style="color:FloralWhite; padding-left:0px;">
    <center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADD&nbsp;&nbsp;
        <input type="radio" value="2" id="rbtexisting" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;VIEW
            </center>
    </div>

<div class="Form">
     <table id="table1" class="data-table" style="width: 100%;">
    <tr>
                <td class="Label" align="right" style="width: 20%;">
                    Date
                    </td>
                   
                    <td style="width: 15%;">
                        <input id="txtstartdate" onfocus="DoFocus(this);" style="width: 134px;" onblur="DoBlur(this);"
                            class="inputText" />
                    </td>
          
            
                <td class="Label" align="right" style="width: 20%;">
                   Name
                </td>
                <td style="width: 15%;">
                    <input id="txtname" onfocus="DoFocus(this);" style="width: 206px;" onblur="DoBlur(this);"
                        class="inputText" />
                </td>
                 <td class="Label" align="right" style="width: 15%;">
            Emp_ID

            </td>
          <td style="width: 20%;">
                    <input id="txtempid" onfocus="DoFocus(this);" disabled="disabled" style="width: 134px;" onblur="DoBlur(this);"
                        class="inputText" />
                </td>
            </tr>

            <tr>
           
                <td class="Label" align="right" >
                Post
                </td>
                <td>
            <input id="txtpost" onfocus="DoFocus(this);" style="width: 134px;" onblur="DoBlur(this);"
                        class="inputText" />
           </td> 
            <td class="Label" align="right">
                Last Date
                </td>
           <td>
           <input id="txtenddate" onfocus="DoFocus(this);" style="width: 134px;" onblur="DoBlur(this);"
                        class="inputText" />
           </td>        
            </tr>

            <tr>
                <td class="Label" align="right">
                    Reason
                    </td>
                   
                    <td>
                        <input id="txtreason" onfocus="DoFocus(this);" style="width: 134px;" onblur="DoBlur(this);"
                            class="inputText" />
                    </td>
          
            
                <td class="Label" align="right">
                   Approved By
                </td>
                <td>
                    <input id="txtapprovedby" onfocus="DoFocus(this);" style="width: 134px;" onblur="DoBlur(this);"
                        class="inputText" />
                </td>
            </tr>

             <tr>
                <td colspan="6" align="center">
                
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="inserdata();" />
                      <asp:Button ID="Button1" runat="server" style="display:none;"  name="Download"  OnClick="btndownload_Click"
                        CssClass="downloadofferLetter" />
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick(this);" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    
                      
                </td>
            </tr>

    </table>
    <table id="autocompleteTable" align="center" class="data-table" style="width:80%; display:none;">
    <tr style=" color:Blue;">
    <td style="width: 5%;">
                <b>Sr No.</b>
                </td>
                <td style="width:25%">
                <b>Name</b>
                </td>
                <td style="width:25%">
                <b> Post </b>
                 </td>
                <td style="width:25%">
                <b> Approved By </b>
                </td>
                <td style="width:25%">
                <b>
                Update
                </b>
                </td>
                
    </tr>
    </table>
    </div>

</asp:Content>

