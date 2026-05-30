<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LCActivestudent.aspx.cs" Inherits="Home_LCActivestudent" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


<script type="text/javascript" language="javascript">

 $(document).ready(function () {
          $('#chkisselected').prop('checked', true);
          $('#txtdate')[0].value = fngetDate();

          $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

          $("#txtdate").click(function () {
              return validateDate($("#txtdate")[0].value, "#txtdate");
          });
//          $("#txtdate").blur(function () {

//              if ($("#txtdate")[0].value != "")
//                  return validateDate($("#txtdate")[0].value, "#txtdate");
//              else
//                  $("#txtdate").focus();
          //          });

          $('#chkselectall').bind('change', function (e) {
              var a;
              var cnt = $('input[class="checkbox1"]:checked').length;
              if ($("#chkselectall").is(':checked')) {
                  $('input[class="checkbox1"]').attr("checked", "checked");

              }
              else {
                  $('input[class="checkbox1"]').attr("checked", false);
              }
          });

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


      function addTableRow(jQtable, msg) {
          debugger;
          deleteRow('tblautotable');
          debugger;
          var table = document.getElementById(jQtable.replace('#', ''));
          jQtable = $(jQtable);

          for (var z = 0; z < msg.d.length; z++) {
              debugger;
              var count = table.rows.length;
              jQtable.each(function () {
                  debugger;
                  var $table = $(this);
                  // Number of td's in the last table row         
                  var n = $('tr:last td', this).length + 1;
                  var tds;
                  if (((count) % 2) === 0)
                      tds = "<tr class='odd'>";
                  else
                      tds = "<tr class='even'>";

                  for (var i = 0; i < n; i++) {
                      debugger;
                      switch (i) {
                          case 0:
                              tds += "<td style='width:5%;'align='center'>";
                              tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + parseInt(z + 1) + " id='chk_" + parseInt(z + 1) + "' value='' /> ";
                              tds += "<input type='hidden' id='hiddenphn_" + parseInt(z + 1) + "' value='" + msg.d[z].GroupName + "' enableviewstate='true' />"
                              tds += "<input type='hidden' id='hiddeemail_" + parseInt(z + 1) + "' value='" + msg.d[z].GroupName + "' enableviewstate='true' />"
                           
                              tds += "</td>";
                        
                          case 1:
                              tds += "<td style='width:5%;'align='center' >";
                              tds += msg.d[z].Address;
                              tds += "</td>";
                              break;
                          case 2:
                              tds += "<td style='width:7%;'align='left' >";
                              tds += msg.d[z].FatherMail;
                              tds += "</td>";
                              break;
                          case 3:
                              tds += "<td style='width:7%;'align='left' >";
                              tds += msg.d[z].BookName;
                              tds += "</td>";
                              break;
                          case 4:
                              tds += "<td style='width:7%;'align='center' >";
                              tds += msg.d[z].Author;
                              tds += "</td>";
                              break;
                          case 5:
                              tds += "<td style='width:7%;'align='center' >";
                              tds += msg.d[z].GroupName;
                              tds += "</td>";
                              break;
                          case 6:
                              tds += "<td style='width:30%;'align='center' >";
                              tds += msg.d[z].AgencyName;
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



      function addmobile(tableID, isCheck) {
          debugger;
          try {
              debugger;
              var table = document.getElementById(tableID);
              var rowCount = table.rows.length;
              var phn = "", Eml = "";
              for (var i = 1; i < rowCount; i++) {
                  var row = table.rows[i];
                  if (isCheck == 1) {
                      var chkbox = row.cells[0].childNodes[0];
                      if (null != chkbox && true == chkbox.checked) {
                          var array = chkbox.id.split("_");
                          var phnid = "#hiddenphn_" + array[1];
                          var phoneno = $(phnid)[0].value;
                          if (phn == "")
                              phn = phoneno;
                          else {
                              if (phoneno != "0")
                                  phn = phn + "," + phoneno;
                          }
                      }
                  }
              }
              for (var i = 1; i < rowCount; i++) {
                  var row = table.rows[i];
                  if (isCheck == 1) {
                      var chkbox = row.cells[0].childNodes[0];
                      if (null != chkbox && true == chkbox.checked) {
                          var array = chkbox.id.split("_");
                          var Emlid = "#hiddenphn_" + array[1];
                          var Emailid = $(Emlid)[0].value;
                          if (Eml == "")
                              Eml = Emailid;
                          else {
                              if (Emailid != "0")
                                  Eml = Eml + "," + Emailid;
                          }
                      }
                  }
              }
              if (phn == "" || phn == "0") {
                  jAlert('Please select student', 'Information Message', function (r) {
                  });
              }
              else {
                  $.ajax({
                      type: "POST",
                      url: "LCActivestudent.aspx/InsertStudentTransferDetails",
                      data: "{Code:'" + phn + "'}", 
                      contentType: "application/json; charset=utf-8",
                      dataType: "json",
                      success: function (msg) {
                          if (msg.d != "" && msg.d != "null") {
                              if (msg.d == "1") {
                                  jAlert('Student successfully Activated For This Acadmic year', 'Information Message', function (r) {
                                    
                                  });
                              }
                              else if (msg.d == "0") {
                                  jAlert('Record Not Found', 'Information Message', function (r) {
                                  });
                              }
                              
                          }
                      },
                      error: function () {
                          jAlert('Loading Error', 'Error Message', function (r) {
                          });
                      }
                  });
              }

          } catch (e) {
              alert(e);
          }
      }


  function cleartext() 
  {
            debugger;

            $('#ddlbatch option:selected').val(),
            $('#ddlclass option:selected').val(),
            $('#ddldivision option:selected').val(),
            $('#txtnoticearea')[0].value = "",
            $('#txtapplicant')[0].value = "";

        }

        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                //                url: "../MasterPage/Default.aspx/GetStudentCode",
                //                data: "{isCondition:1}",
                url: "../Home/Announcement.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:24,surname:'" + control + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $($('#txtapplicant')).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[0])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[5]));
                            $('#ddlbatch').children('option').remove();
                            $("#ddlbatch").append("<option>" + (LTrim(RTrim(loc_array[7]))).toUpperCase() + "</option>");

                            $('#ddlclass').children('option').remove();
                            $("#ddlclass").append("<option>" + (LTrim(RTrim(loc_array[6]))).toUpperCase() + "</option>");

                            $('#ddldivision').children('option').remove();
                            $("#ddldivision").append("<option>" + (LTrim(RTrim(loc_array[8]))).toUpperCase() + "</option>");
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

        function fngetdata() {
            debugger;
            var IsActive = "0";
            if ($('#txtdate')[0].value == "" && $('#txtdate')[0].value == null) {
                jAlert('Please enter date.', 'Information Message', function (r) {
                    $('#txtdate').focus();
                });
                return;
            }
      
            var ListDetails = [
        $('#txtdate')[0].value, //0
        $('#ddlbatch option:selected').text(), //1
        $('#ddlclass option:selected').text(), //2
        $('#ddldivision option:selected').text(), //3
        $('#txtapplicant')[0].value, //4

        $('input[name=Chknewupdate]:checked').val()//7

        ];
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax({
                type: "POST",
                data: jsonText,
                url: "LCActivestudent.aspx/getdata",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d.length > 0) {
                        debugger;
                        $('#btnsubmit').attr('disabled', true);
                        addTableRow('#tblautotable', msg);


                    }
                    else {
                        jAlert("Record Not Found", "Error Message", function (r) {
                        });
                        return;


                    }
                },
                error: function () {
                }
            });
        }
</script>

<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
 ADMINISTRATOR >>LC For Active Students
</span>

 <div class="header" style="background-color: #060613; color: FloralWhite; display:none;">
        <label for="rbtnew">
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" />&nbsp;&nbsp;ADDITION&nbsp;&nbsp;</label><label for="rbtexisting"><input
                    type="radio" value="2" id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);"
                    name="Chknewupdate" />&nbsp;&nbsp;UPDATION</label>
    </div>

<table style="width: 70%;" class="table table-bordered" id="tableAdd" align="center"
        border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                    *</label>
            </td>
            <td>
                <input type="text" class="input-sm form-control inputText" style="width: 120px;"
                    id="txtdate" placeholder="DD/MM/YYYY" />
            </td>
            <td ><%--colspan="2" style=" font-family:Book Antiqua; font-size:large; color:Red; text-align:center;"Notice--%>
            </td>
        </tr>
           <tr>
                <td align="right" class="Label" style="width: 44%;">
                    Student Code
                </td>
                <td style="width: 66px; height: 31px;">
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="form-control input-sm" class="inputText" style="width: 140px" />
                </td>
                <td id="txtname" align="left" style="height: 31px">

                </td>
            </tr>
         <tr>
                <td  align="right" class="Label" style="width: 44%;">
                    Section
                </td>
                <td>
                    <select id="ddlbatch" style="width: 140px;" name="D1" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td></td>
                <%--<td  rowspan="3"><textarea class="input-sm" style="width: 500px; height:150px;" rows="3" id="txtnoticearea"></textarea>
                </td>--%>
            </tr>
         
            <tr>
                <td align="right" class="Label" style="width: 44%;">
                    Standard
                </td>
                <td>
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td></td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 44%;">
                    Division
                </td>
                <td>
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">YYY</option>
                    </select>
                </td>
                <td></td>
            </tr>
           
        <%--     <tr style="display:none;">
             <td align="right" class="Label" style="width: 44%;">
                    IsActive
                </td>
                 <td>
                <input type="checkbox" id="chkisselected" name="active"/>
            </td>
             <td align="left" style="height: 31px">

                </td>
            </tr>--%>
     
          
              <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="fngetdata()" />
                  <input type="button" value="Active" class="button" id="btnactive"  onclick="addmobile('tblautotable',1);" style="Background-color:Green"; />
                    <%--<input class="button" id="btndownload" value="DownLoad File" type="button" onclick="getdeatils();"
                        disabled="disabled" />--%>
                    <input type="button" value="Clear" class="button" id="btnclear" onclick="window.location='../Home/LCActivestudent.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>

        </table>
          <table id="tblautotable" class="table table-bordered" >
        <tr>
         <td align="center" style="width: 5%; height: 32px;">
                    <input id="chkselectall" type="checkbox" />
                </td>
            <td align="center">
                Sr No.
            </td>
            <td align="center">
                Section
            </td>
            <td align="center">
                Standard
            </td>
            <td align="center">
                Division
            </td>
            <td align="center">
                Rollno 
            </td>
            <td align="center">
              StudentCode
            </td>
             <td align="center" style="width:400px; height:30px;">
                Name
            </td>
           </tr>
    </table>
</asp:Content>

