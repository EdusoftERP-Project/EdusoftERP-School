<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Announcement.aspx.cs" Inherits="Home_Announcement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
     <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script> 	
    <script type="text/javascript" src="../Javascript/jquery.maskedinput.min.js"></script>  
  <script type="text/javascript" language="javascript">
      $(document).ready(function () {
          $('#wait').hide();
          $('#chkisselected').prop('checked', true);
          $('#txtdate')[0].value = fngetDate();

          $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

          $("#txtdate").click(function () {
              return validateDate($("#txtdate")[0].value, "#txtdate");
          });
          $("#txtdate").blur(function () {

              if ($("#txtdate")[0].value != "")
                  return validateDate($("#txtdate")[0].value, "#txtdate");
              else
                  $("#txtdate").focus();
          });

          //fngetbatchcode("3");
          fngetbatchcode("5");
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
          //Aru
          $('#tblnoticeupdate').show();
          $('#btnsubmit')[0].value = "Update";
          $('#tableAdd').hide();
          getexistingnews();
          //Aruend

      });


      function fngetStudentCode(control) {
          $.ajax({
              type: "POST",
              //                url: "../MasterPage/Default.aspx/GetStudentCode",
              //                data: "{isCondition:1}",
              url: "Announcement.aspx/GetStudentCode_Newwithstudencode",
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

      //      var IsActive = 0;
      //      if ($('#chkisselected')[0].checked == true) {

      //          IsActive = 1;
      //      }




      debugger;
      //var notice = $('#txtnoticearea')[0].text();

      //      function fngetdata() {
      //          debugger;
      //          $('#wait').show();
      //          $.ajax({
      //              type: "post",
      //              url: "Announcement.aspx/insertnotice",
      //              data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "', ClassID:'" + $('#ddlclass option:selected').text() + "' , Division:'" + $('#ddldivision option:selected').text() + "' , student:'" + $('#txtapplicant')[0].value + "',IsActive:'" + IsActive + "',date:'" + $('#txtdate')[0].value + "', Notice:'" + $('#txtnoticearea').val() + "',Isupdate:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
      //              contentType: "application/json;charset=utf-8",
      //              dataType: "json",
      //              success: function (msg) {
      //                  debugger;
      //                  //  if (msg.d != -100) {
      //                  //  if (msg.d == 3) {

      //                  if (msg.d == 1) {
      //                      debugger;

      //                      jAlert(' Record Inserted Successfully', 'Information Message', function (r) {
      //                          $('#txtdate').focus();
      //                      });
      //                  }
      //                  else if (msg.d == 2) {

      //                      jAlert('Record Updated Successfully ', 'Information Message', function (r) {
      //                      });
      //                  }
      //                  else {

      //                      jAlert(' Record Already Exists', 'Information Message', function (r) {
      //                      });
      //                  }

      //              },
      //              error: function () {
      //              }
      //          });
      //        }


      function fngetdata() {
          debugger;
          if ($('#ddlbatch option:selected').val() == "-1") {
              //jAlert('You do not have permission to send data for "All". Please select a specific section to proceed.', 'Access Denied', function (r) {
              //    $('#ddlbatch').focus();
              //});
              return;
          }
          var IsActive = "0";
          if ($('#txtdate')[0].value == "" && $('#txtdate')[0].value == null) {
              jAlert('Please enter date.', 'Information Message', function (r) {
                  $('#txtdate').focus();
              });
              return;
          }          
          if (!$.trim($("#txtnoticearea").val())) {
              jAlert('Please enter Announcement', 'Information Message', function (r) {
                  $('#txtnoticearea').focus();
              });
              return;
          }
          if ($('#chkisselected').is(':checked')) {

              var IsActive = "1";
          }
          else {
              var IsActive = "1";
          }
          $('#wait').show();
          var ListDetails = [
        $('#txtdate')[0].value, //0
        $('#ddlbatch option:selected').text(), //1
        $('#ddlclass option:selected').text(), //2
        $('#ddldivision option:selected').text(), //3
        $('#txtapplicant')[0].value, //4
        $('#txtnoticearea')[0].value, //5
         IsActive, //6
        $('input[name=Chknewupdate]:checked').val()//7

        ];
          var jsonText = JSON.stringify({ ilist: ListDetails });
          $.ajax({
              type: "POST",
              data: jsonText,
              url: "Announcement.aspx/insertnotice",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  debugger;
                  if (msg.d == 143) {
                      debugger;
                      $('#btnsubmit').prop('disabled', 'disabled');
                      $('#wait').hide();
                      jAlert(' Message Successfully', 'Information Message', function (r) {
                          window.location.reload();
                          $('#txtdate').focus();
                      });
                  }
                  else if (msg.d == 766) {
                      $('#btnsubmit').prop('disabled', 'disabled');
                      $('#wait').hide();
                      jAlert('Message Updated Successfully ', 'Information Message', function (r) {
                          window.location.reload();
                      });
                  }
                  else {

                      $('#wait').hide();
                      jAlert(' Message Already Exists', 'Information Message', function (r) {
                      });
                  }

              },
              error: function () {

                  $('#wait').hide();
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


      function OnRadioClick(radio) {
          debugger;

          if (radio.value == 1) {
              $('#tableAdd').show();
              $('#tblnoticeupdate').hide();
              $('#btnsubmit')[0].value = "Submit";              
              cleartext();
              $('#txtdate')[0].value = fngetDate();

              $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

              $("#txtdate").click(function () {
                  return validateDate($("#txtdate")[0].value, "#txtdate");
              });
              $("#txtdate").blur(function () {

                  if ($("#txtdate")[0].value != "")
                      return validateDate($("#txtdate")[0].value, "#txtdate");
                  else
                      $("#txtdate").focus();
              });

          }
          else {
              debugger;
              $('#tblnoticeupdate').show();
              $('#btnsubmit')[0].value = "Update";
              $('#tableAdd').hide();
              getexistingnews();
          }
      }

      function getexistingnews() {
          debugger;
          $.ajax({
              type: "POST",
              url: "Announcement.aspx/getdetails",
              data: "{}",
              contentType: "application/json; charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  if (msg !== "") {
                      if (msg.d != "" && msg.d != null) {
                          $('#tblnoticeupdate').find("tr:gt(0)").remove();
                          $.each(msg.d, function (index, item) {
                              if (item.AccountId == "1") {
                                  var status = "Active";
                              }
                              else {
                                  var status = "De-Active";
                              }
                              $('#tblnoticeupdate').append("<tr><td align='center'>" + parseInt(parseInt(index) + 1) + "</td><td align='center'>" + (item.Date).toUpperCase() + "</td><td align='center'>" + (item.Time).toUpperCase() + "</td><td align='center'>" + (item.Subject).toUpperCase() + "</td><td>" + (item.School).toUpperCase() + "</td><td>" + (item.Applicant).toUpperCase() + "</td><td>" + item.GRNumber + "</td><td align='center'><button type='button' class='btn btn-primary' style='width:70px' onclick='updateannouncenews(" + item.ID + ")'>Update</button></td><td align='center'><button type='button' class='btn btn-danger' style='width:70px' onclick='ConfirmDelete(" + item.ID + ")'>Delete</button></td></tr>");
                          });
                      }
                      else {
                          jAlert('Record not found', 'Information Message');
                      }
                  }
                  else {
                      jAlert('Record not found', 'Information Message');
                  }
              },
              error: function (msg) {
                  jAlert('Error Describe', 'Error Message');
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
              url: "Announcement.aspx/DeleteMssg",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  if (msg.d == "100") {
                      jAlert("Record deleted Successfully", "Message", function () {
                          window.location.reload();
                          getexistingnews();
                      });
                  }
                  else {
                      jAlert("Error Occured.Please try again", "Message", function () {
                          getexistingnews();
                      });
                  }
              },
              error: function (msg) {
                  jAlert("Error Occured", "Message", function () {
                  });
              }
          });
      }

      function updateannouncenews(code) {
          debugger;
          $('#tblnoticeupdate').hide();
          $('#tableAdd').show();
          $('#rbtexisting').attr('checked', 'checked');
          $.ajax({
              type: "POST",
              url: "Announcement.aspx/fetchdetails",
              data: "{Id:" + code + "}",
              contentType: "application/json; charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  if (msg.d.length > 0) {
                      debugger;
                      $('#txtdate')[0].value = msg.d[0].Date;
                      $('#ddlbatch')[0].text = msg.d[0].Time;
                      $('#ddlclass')[0].text = msg.d[0].Subject;
                      $('#ddldivision')[0].text = msg.d[0].School;
                      $('#txtapplicant')[0].value = msg.d[0].Applicant;
                      $('#txtnoticearea')[0].value = msg.d[0].GRNumber;
                      if (msg.d[0].AccountId == "1") {
                          $('#chkisselected').attr('checked', 'checked');
                      }
                      else {
                          $('#chkisselected').attr('checked', 'checked');
                      }
                      $('#btnsubmit')[0].value = "Update";
                  }
              },
              error: function () {
                  jAlert('Error Description', 'Information Message');
              }
          });
      }

      function cleartext() {
          debugger;
          $('#txtdate')[0].value = "",
          $('#ddlbatch option:selected').val(),
          $('#ddlclass option:selected').val(),
          $('#ddldivision option:selected').val(),
          $('#txtnoticearea')[0].value = "";
          //$('#txtapplicant')[0].value = "";

      }
  </script>
        
        


<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
 Mobile App >> Announcement
</span>

 <div class="header" style="color:White;padding-left:0px;font-family:Book Antiqua">
       <center> <label for="rbtnew">
            <input type="radio" value="1" id="rbtnew"  class="inputRadio" onclick="OnRadioClick(this);"
                name="Chknewupdate" />&nbsp;&nbsp;CREATE&nbsp;&nbsp;</label><label for="rbtexisting"><input
                    type="radio" value="2" id="rbtexisting" checked="checked" style="display:none;" class="inputRadio" onclick="OnRadioClick(this);"
                    name="Chknewupdate" /><%--&nbsp;&nbsp;UPDATE--%></label></center>
    </div>

<table style="width: 90%; font-family:Book Antiqua" class="table table-bordered" id="tableAdd" align="center"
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
            <td colspan="2" style=" font-family:Book Antiqua; font-size:large; color:Red; text-align:center;">Announcement&nbsp;<span style="color:red">*</span>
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
                <td  rowspan="3"><textarea class="input-sm" style="width: 500px; height:150px;" rows="3" id="txtnoticearea"></textarea>
                </td>
            </tr>
         
            <tr>
                <td align="right" class="Label" style="width: 44%;">
                    Standard
                </td>
                <td>
                    <select id="ddlclass" style="width: 140px;" class="form-control input-sm">
                        <option value="0">All</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 44%;">
                    Division
                </td>
                <td>
                    <select id="ddldivision" style="width: 140px;" class="form-control input-sm">
                        <option value="0">All</option>
                    </select>
                </td>
            </tr>
              <tr>
                <td align="right" class="Label" style="width: 44%;">
                    Student Code
                </td>
                <td style="width: 66px; height: 31px;">
                    <input id="txtapplicant" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="ALL"
                        class="form-control input-sm" class="inputText" style="width: 140px" />
                </td>
                <td id="txtname" align="left" style="height: 31px">

                </td>
            </tr>
             <tr style="display:none;">
             <td align="right" class="Label" style="width: 44%;">
                    IsActive
                </td>
                 <td>
                <input type="checkbox" id="chkisselected" name="active"/>
            </td>
             <td align="left" style="height: 31px">

                </td>
            </tr>
     
          
              <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="fngetdata()" />
                 
                    <%--<input class="button" id="btndownload" value="DownLoad File" type="button" onclick="getdeatils();"
                        disabled="disabled" />--%>
                    <input type="button" value="Clear" class="button" id="btnclear" onclick="window.location='../Home/Announcement.aspx'" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>

        </table>
          <table id="tblnoticeupdate" class="table table-bordered" style="display: none; font-family:Book Antiqua">
        <tr style=" color:Blue;  font-weight:bold;">
            <td align="center">
                Sr.no
            </td>
            <td align="center">
                Date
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
                StudentCode
            </td>
             <td align="center" style="width:200px; height:30px;">
                Notice
            </td>
            <td align="center">
                Update
            </td>
            <td>
            Delete
            </td>
        </tr>
    </table>
    <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>



</asp:Content>

