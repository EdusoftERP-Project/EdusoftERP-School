<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StaffAttendanceStatusRegister.aspx.cs" Inherits="HR_StaffAttendanceStatusRegister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
<%--    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1
        {
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
            width: 10%;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
        }
        
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
         .even{background-color:#E5E4E2}
    </style>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
      <script type="text/javascript">
          $(document).ready(function () {
              $("#tableUpdate").hide();
              $('#txtdate')[0].value = fngetDate();
              $('#txtdate').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

              $('#txtdate')[0].value = fngetDate();
              onBlurDate($('#ddlmonth')[0].value);

              $('#name').bind('keyup', function (e) {
                  if ($('#name')[0].value != "") {
                      if ($('#name')[0].value.length >= 1) {
                          fnGetName($('#name'));
                      }
                  }
              });
              //$("#ddlPost").append("<option value='0'>--SELECT--</option>");

          });

          function fnGetName(control) {
              debugger;
              $.ajax({
                  type: "POST",
                  url: "Emp_attendance_report.aspx/GetName",
                  data: "{Name:'" + $(control)[0].value + "'}",
                  contentType: "application/json; charset=utf-8",
                  dataType: "json",
                  success: function (msg) {
                      $(control).autocomplete({ source: msg.d,
                          select: function (event, ui) {
                              var loc_array = ui.item.value.split('|');
                              $(control)[0].value = LTrim(RTrim(loc_array[0]));
                              return false;
                          }
                      });
                  },
                  error: function (msg) {
                      jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                          control.focus();
                      });
                      return;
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

          var month;
          var year;

          function onBlurDate(fld) {
              if ($('#txtdate')[0].value != "" && $('#txtdate')[0].value != "dd/mm/yyyy") {
                  var arr = $('#txtdate')[0].value.split('/');
                  if (arr.length > 0) {
                      var day = fnGetWeekDay(arr[1] + "/" + arr[0] + "/" + arr[2])
                      var date = parseInt(arr[1]);
                      $('#ddlmonth')[0].value = date;
                  }
              }
          }

          function changedate() {
              if ($('#txtdate')[0].value != "" && $('#txtdate')[0].value != "dd/mm/yyyy") {
                  var arr = $('#txtdate')[0].value.split('/');
                  if (arr.length > 0) {
                      var day = fnGetWeekDay(arr[1] + "/" + arr[0] + "/" + arr[2])
                      var date = parseInt(arr[1]);
                      $('#ddlmonth')[0].value = date;
                  }
              }
          }

          function Clear() {
              location.reload();
          }
          function GetAttendance() {
              debugger;
              var urlstring = "";
              if ($("#ddlmonth").val() == 1 || $("#ddlmonth").val() == 3 || $("#ddlmonth").val() == 5 || $("#ddlmonth").val() == 7 || $("#ddlmonth").val() == 8 || $("#ddlmonth").val() == 10 || $("#ddlmonth").val() == 12) {
                  urlstring = "Emp_attendance_report.aspx/GetAttendanceDetails";
              }
              if ($("#ddlmonth").val() == 4 || $("#ddlmonth").val() == 6 || $("#ddlmonth").val() == 9 || $("#ddlmonth").val() == 11) {
                  urlstring = "Emp_attendance_report.aspx/GetAttendanceDetails1";
              }
              if ($("#ddlmonth").val() == 2) {
                  urlstring = "Emp_attendance_report.aspx/GetAttendanceDetails2";
              }

              $.ajax({
                  type: "POST",
                  data: "{month:'" + $("#ddlmonth").val() + "',post:'" + $("#ddlPost option:selected").text() + "',year:'" + $("#ddlYear option:selected").text() + "',name:'" + $("#name").val() + "'}",
                  url: urlstring,
                  contentType: "application/json;charset=utf-8",
                  dataType: "json",
                  success: function (msg) {
                      if (msg != "null" && msg != null) {
                          if (msg.d != "null" && msg.d != null) {
                              if (msg.d.length > 0) {
                                  if ($("#ddlmonth").val() == 1 || $("#ddlmonth").val() == 3 || $("#ddlmonth").val() == 5 || $("#ddlmonth").val() == 7 || $("#ddlmonth").val() == 8 || $("#ddlmonth").val() == 10 || $("#ddlmonth").val() == 12) {
                                      $("#tableUpdate").show();
                                      addTableRow('#tableUpdate', msg);
                                  }
                                  
                              } else {

                                  jAlert('Record not found.', 'Information Message', function (r) {
                                      
                                  });
                              }
                          }
                      }
                  },
                  error: function (msg) {
                      jAlert('Error occured.', 'Error Message', function (r) {
                      });
                  }
              });
          }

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
                                  tds += "<td style='width:2%;'align='center'>";
                                  tds += msg.d[z].SeatNumber;
                                  tds += "</td>";
                                  break;
                              case 1:
                                  tds += "<td style='width:20%;'align='left' >";
                                  tds += msg.d[z].Code
                                  tds += "</td>";
                                  break;
                              case 2:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].SurName;
                                  tds += "</td>";
                                  break;
                              case 3:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].FatherName;
                                  tds += "</td>";
                                  break;
                              case 4:
                                  tds += "<td style='width:5%;'align='right' >";
                                  //if(msg.d[z].Exam==1)
                                  tds += msg.d[z].FormNumber;
                                  tds += "</td>";
                                  break;
                              case 5:
                                  tds += "<td style='width:5%;'align='left' >";
                                  //if(msg.d[z].Exam==2)
                                  tds += msg.d[z].subject1;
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
          }

          function ShowmodaldialogueBox() {
              window.open('../reports/ReportViewer.aspx?FileName=AttendanceReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
          }



          function fndownload() {
              debugger;
              window.location = 'Downloadfile_EmpAttendance.aspx?month=' + $('#ddlmonth option:selected').val() + '&post=' + $('#ddlPost option:selected').text() + '&name=degree&year=' + $("#ddlYear option:selected").text();
          }
          
    </script>
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="HR" class="pageHead" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >>Staff Attendance Status </span>--%>
  
    <table style="width: 70%;" class="data-table" id="tableAdd" align="center"
        border="0">
        <tr id="hiddendemo">
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 50px;" id="txtdate"
                    placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
        </tr>
     
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary" id="btnSubmit" value="SUBMIT" onclick="GetAttendance()" />
                <input class="button" id="btndisplay" value="Display" type="button"style="background-color:orange" 
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad" type="button" 
                        onclick="fndownload();" />
                <input type="button" class="btn btn-primary" id="btnClear" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-primary" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
    <table id="tableUpdate" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 1%;">
                    SR. NO.
                </td>
                <td style="width: 15%;">
                    TEACHER'S NAME
                </td>
                <td style="width: 15%;">
                    DUTY TIMING
                </td>
                <td style="width: 5%;">
                    DESIGNATION
                </td>
                <td style="width: 5%;">
                    CLASS TEACHER
                </td>
                <td style="width: 25%;">
                    ATTENDENCE STATUS
                </td>
            </tr>
    </table>
     
</asp:Content>

