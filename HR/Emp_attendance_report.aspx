<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Emp_attendance_report.aspx.cs" Inherits="HR_Emp_attendance_report" %>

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
              $("#tableUpdate1").hide();
              $("#tableUpdate2").hide();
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
          var urlstring="";
          if ($("#ddlmonth").val() == 1 || $("#ddlmonth").val() == 3 ||  $("#ddlmonth").val() == 5 ||  $("#ddlmonth").val() == 7 ||  $("#ddlmonth").val() == 8 ||  $("#ddlmonth").val() == 10 ||  $("#ddlmonth").val() == 12)
          {
          urlstring=  "Emp_attendance_report.aspx/GetAttendanceDetails";
          }
          if ($("#ddlmonth").val() == 4 || $("#ddlmonth").val() == 6 ||  $("#ddlmonth").val() == 9 ||  $("#ddlmonth").val() == 11) {
          urlstring=  "Emp_attendance_report.aspx/GetAttendanceDetails1";
          }
          if ($("#ddlmonth").val() == 2){
          urlstring= "Emp_attendance_report.aspx/GetAttendanceDetails2";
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
                              if ($("#ddlmonth").val() == 4 || $("#ddlmonth").val() == 6 || $("#ddlmonth").val() == 9 || $("#ddlmonth").val() == 11) {
                                  $("#tableUpdate1").show();
                                  addTableRow1('#tableUpdate1', msg);
                              }
                              if ($("#ddlmonth").val() == 2) {
                                  $("#tableUpdate2").show();
                                  addTableRow2('#tableUpdate2', msg);
                              }
                              //enable download button
                              //                                  $('#btndownload').attr('disabled', null);
                              //                                  $('#btnview').attr('disabled', null);

                          } else {

                              //                                  $('#btndownload').attr('disabled', 'disabled');
                              //                                  $('#btnview').attr('disabled', 'disabled');
                              jAlert('Record not found.', 'Information Message', function (r) {
                                  //                                      $('#txtstartdate').focus();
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
                              case 6:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject2;
                                  tds += "</td>";
                                  break;
                              case 7:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject3;
                                  tds += "</td>";
                                  break;
                              case 8:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject4;
                                  tds += "</td>";
                                  break;
                              case 9:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject5;
                                  tds += "</td>";
                                  break;
                              case 10:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].Saturday;
                                  tds += "</td>";
                                  break;
                              case 11:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject6;
                                  tds += "</td>";
                                  break;
                              case 12:
                                  tds += "<td style='width:5%;'align='right' >";
                                  //if(msg.d[z].Exam==1)
                                  tds += msg.d[z].subject7 ;
                                  tds += "</td>";
                                  break;
                              case 13:
                                  tds += "<td style='width:5%;'align='left' >";
                                  //if(msg.d[z].Exam==2)
                                  tds += msg.d[z].subject8;
                                  tds += "</td>";
                                  break;
                              case 14:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject9;
                                  tds += "</td>";
                                  break;
                              case 15:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject10;
                                  tds += "</td>";
                                  break;
                              case 16:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].Caste;
                                  tds += "</td>";
                                  break;
                              case 17:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].SubCaste;
                                  tds += "</td>";
                                  break;
                              case 18:
                                  tds += "<td style='width:5%;'align='left' >";
                                  //if(msg.d[z].Exam==2)
                                  tds += msg.d[z].Category;
                                  tds += "</td>";
                                  break;
                              case 19:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].BirthDate;
                                  tds += "</td>";
                                  break;
                              case 20:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].BirthPlace;
                                  tds += "</td>";
                                  break;
                              case 21:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].Board;
                                  tds += "</td>";
                                  break;
                              case 22:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].BookName;
                                  tds += "</td>";
                                  break;
                              case 23:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].BranchName;
                                  tds += "</td>";
                                  break;
                              case 24:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].Classname;
                                  tds += "</td>";
                                  break;
                              case 25:
                                  tds += "<td style='width:5%;'align='right' >";
                                  //if(msg.d[z].Exam==1)
                                  tds += msg.d[z].ColAddress;
                                  tds += "</td>";
                                  break;
                              case 26:
                                  tds += "<td style='width:5%;'align='left' >";
                                  //if(msg.d[z].Exam==2)
                                  tds += msg.d[z].ColContactNo;
                                  tds += "</td>";
                                  break;
                              case 27:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].ColEmail;
                                  tds += "</td>";
                                  break;
                              case 28:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].ColFirstName;
                                  tds += "</td>";
                                  break;
                              case 29:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].ColGrouDescription;
                                  tds += "</td>";
                                  break;
                              case 30:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].ColGroupName;
                                  tds += "</td>";
                                  break;
                              case 31:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].ColLastName;
                                  tds += "</td>";
                                  break;
                              case 32:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].CollgCode;
                                  tds += "</td>";
                                  break;
                              case 33:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].DayStatus;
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

          function addTableRow1(jQtable, msg) {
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
                              case 6:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject2;
                                  tds += "</td>";
                                  break;
                              case 7:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject3;
                                  tds += "</td>";
                                  break;
                              case 8:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject4;
                                  tds += "</td>";
                                  break;
                              case 9:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject5;
                                  tds += "</td>";
                                  break;
                              case 10:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].Saturday;
                                  tds += "</td>";
                                  break;
                              case 11:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject6;
                                  tds += "</td>";
                                  break;
                              case 12:
                                  tds += "<td style='width:5%;'align='right' >";
                                  //if(msg.d[z].Exam==1)
                                  tds += msg.d[z].subject7;
                                  tds += "</td>";
                                  break;
                              case 13:
                                  tds += "<td style='width:5%;'align='left' >";
                                  //if(msg.d[z].Exam==2)
                                  tds += msg.d[z].subject8;
                                  tds += "</td>";
                                  break;
                              case 14:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject9;
                                  tds += "</td>";
                                  break;
                              case 15:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject10;
                                  tds += "</td>";
                                  break;
                              case 16:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].Caste;
                                  tds += "</td>";
                                  break;
                              case 17:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].SubCaste;
                                  tds += "</td>";
                                  break;
                              case 18:
                                  tds += "<td style='width:5%;'align='left' >";
                                  //if(msg.d[z].Exam==2)
                                  tds += msg.d[z].Category;
                                  tds += "</td>";
                                  break;
                              case 19:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].BirthDate;
                                  tds += "</td>";
                                  break;
                              case 20:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].BirthPlace;
                                  tds += "</td>";
                                  break;
                              case 21:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].Board;
                                  tds += "</td>";
                                  break;
                              case 22:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].BookName;
                                  tds += "</td>";
                                  break;
                              case 23:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].BranchName;
                                  tds += "</td>";
                                  break;
                              case 24:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].Classname;
                                  tds += "</td>";
                                  break;
                              case 25:
                                  tds += "<td style='width:5%;'align='right' >";
                                  //if(msg.d[z].Exam==1)
                                  tds += msg.d[z].ColAddress;
                                  tds += "</td>";
                                  break;
                              case 26:
                                  tds += "<td style='width:5%;'align='left' >";
                                  //if(msg.d[z].Exam==2)
                                  tds += msg.d[z].ColContactNo;
                                  tds += "</td>";
                                  break;
                              case 27:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].ColEmail;
                                  tds += "</td>";
                                  break;
                              case 28:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].ColFirstName;
                                  tds += "</td>";
                                  break;
                              case 29:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].ColGrouDescription;
                                  tds += "</td>";
                                  break;
                              case 30:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].ColGroupName;
                                  tds += "</td>";
                                  break;
                              case 31:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].ColLastName;
                                  tds += "</td>";
                                  break;
                              case 32:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].DayStatus;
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


          function addTableRow2(jQtable, msg) {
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
                              case 6:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject2;
                                  tds += "</td>";
                                  break;
                              case 7:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject3;
                                  tds += "</td>";
                                  break;
                              case 8:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject4;
                                  tds += "</td>";
                                  break;
                              case 9:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject5;
                                  tds += "</td>";
                                  break;
                              case 10:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].Saturday;
                                  tds += "</td>";
                                  break;
                              case 11:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject6;
                                  tds += "</td>";
                                  break;
                              case 12:
                                  tds += "<td style='width:5%;'align='right' >";
                                  //if(msg.d[z].Exam==1)
                                  tds += msg.d[z].subject7;
                                  tds += "</td>";
                                  break;
                              case 13:
                                  tds += "<td style='width:5%;'align='left' >";
                                  //if(msg.d[z].Exam==2)
                                  tds += msg.d[z].subject8;
                                  tds += "</td>";
                                  break;
                              case 14:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject9;
                                  tds += "</td>";
                                  break;
                              case 15:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].subject10;
                                  tds += "</td>";
                                  break;
                              case 16:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].Caste;
                                  tds += "</td>";
                                  break;
                              case 17:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].SubCaste;
                                  tds += "</td>";
                                  break;
                              case 18:
                                  tds += "<td style='width:5%;'align='left' >";
                                  //if(msg.d[z].Exam==2)
                                  tds += msg.d[z].Category;
                                  tds += "</td>";
                                  break;
                              case 19:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].BirthDate;
                                  tds += "</td>";
                                  break;
                              case 20:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].BirthPlace;
                                  tds += "</td>";
                                  break;
                              case 21:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].Board;
                                  tds += "</td>";
                                  break;
                              case 22:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].BookName;
                                  tds += "</td>";
                                  break;
                              case 23:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].BranchName;
                                  tds += "</td>";
                                  break;
                              case 24:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].Classname;
                                  tds += "</td>";
                                  break;
                              case 25:
                                  tds += "<td style='width:5%;'align='right' >";
                                  //if(msg.d[z].Exam==1)
                                  tds += msg.d[z].ColAddress;
                                  tds += "</td>";
                                  break;
                              case 26:
                                  tds += "<td style='width:5%;'align='left' >";
                                  //if(msg.d[z].Exam==2)
                                  tds += msg.d[z].ColContactNo;
                                  tds += "</td>";
                                  break;
                              case 27:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].ColEmail;
                                  tds += "</td>";
                                  break;
                              case 28:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].ColFirstName;
                                  tds += "</td>";
                                  break;
                              case 29:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].ColGrouDescription;
                                  tds += "</td>";
                                  break;
                              case 30:
                                  tds += "<td style='width:5%;'align='left' >";
                                  tds += msg.d[z].DayStatus;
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
//          function GetPostList() {
//              $.ajax({
//                  type: "POST",
//                  data: "{}",
//                  url: "OfferLetter.aspx/GetPostList",
//                  contentType: "application/json;charset=utf-8",
//                  dataType: "json",
//                  success: function (msg) {

//                      $("#ddlPost").empty();
//                      $("#ddlPost").append("<option value='0'>--SELECT--</option>");
//                      $.each(JSON.parse(msg.d), function (index, obj) {
//                          $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
//                      });
//                  },
//                  error: function (msg) {
//                      jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
//                      });
//                  }
//              });
//          }
//          GetPostList();
    </script>
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="HR" class="pageHead" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
     
    HR >>Staff Attendance Report Biomatric </span> --%>
  
    <table style="width: 70%;" class="data-table" id="tableAdd" align="center"
        border="0">
        <tr id="hiddendemo">
           <%-- <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                ID
            </td>
            <td>
                <input type="text" style="width: 50px;" class="form-control input-sm" id="txtid"
                    readonly="readonly" />
            </td>--%>

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 90px;" id="txtdate"
                    placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
            <td>
          Year
            </td>
            <td>
            <select class="form-control input-sm" id="ddlYear" style="width: 200px" >
                    <option value="1">2018</option>
                    <option value="2">2019</option>
                    <option value="3">2020</option>
                    <option value="4">2021</option>
                    <option value="5">2022</option>
                    <option value="6">2023</option>
                    <option value="7">2024</option>
                    <option value="8">2025</option>
                    </select>
            </td>
        </tr>
        <tr>
           
           <%-- <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Day
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddldays" style="width: 200px;">
                    <option value="1">WORKING</option>
                    <option value="2">HOLIDAY</option>
                    <option value="3">UN-INSTRUCTIONAL DAY</option>
                </select>
            </td>--%>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Month
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlmonth" style="width: 200px" >
                    <option value="1">January</option>
                    <option value="2">February</option>
                    <option value="3">March</option>
                    <option value="4">April</option>
                    <option value="5">May</option>
                    <option value="6">June</option>
                    <option value="7">July</option>
                    <option value="8">August</option>
                    <option value="9">September</option>
                    <option value="10">October</option>
                    <option value="11">November</option>
                    <option value="12">December</option>
                </select>
            </td>
            <td>
           Nature Of Appointment
            </td>
            <td>
             <select id="ddlPost" class="form-control input-sm" style="width: 200px;DISPLAY:inline;">
             <option value='0'>YYY</option>
             <option value="1">ADMIN</option>
             <option value="2">FULL TIME FACULTY</option>
             <option value="3">PART TIME FACULTY</option>
             <option value="4">VISITING FACULTY</option>
                </select>
            </td>
        </tr>
        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
       Name
        </td>
        <td colspan='3'>
        <input type="text" class="form-control input-sm" style="width: 400px;" id="name" value="YYY"/>
        </td>
        </tr>
      <%--  <tr>
           
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Post
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;">
                    <option>YYY</option>
                </select>
            </td>
              <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
               Saff Id
            </td>
            <td style="width: 200px;">
                <select id="ddlStaff" class="form-control input-sm" style="width: 200px;">
                    <option>YYY</option>
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                display: none;">
                Id
            </td>
            <td>
                <input type="text" style="width: 200px; display: none" class="form-control input-sm"
                    id="txtupdateid" readonly="readonly" />
            </td>
        </tr>--%>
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
                <td style="width: 5%;">
                    NAME
                </td>
                <td style="width: 5%;">
                    01
                </td>
                <td style="width: 5%;">
                    02
                </td>
                <td style="width: 5%;">
                    03
                </td>
                <td style="width: 5%;">
                    04
                </td>
                <td style="width: 5%;">
                    05
                </td>
                <td style="width: 5%;">
                    06
                </td>
                <td style="width: 5%;">
                    07
                </td>
                <td style="width: 5%;">
                    08
                </td>
                <td style="width: 5%;">
                    09
                </td>
                <td style="width: 5%;">
                    10
                </td>
                <td style="width: 5%;">
                    11
                </td>
                <td style="width: 5%;">
                    12
                </td>
                <td style="width: 5%;">
                    13
                </td>
                <td style="width: 5%;">
                    14
                </td>
                <td style="width: 5%;">
                    15
                </td>
                <td style="width: 5%;">
                    16
                </td>
                <td style="width: 5%;">
                    17
                </td>
                <td style="width: 5%;">
                    18
                </td>
                <td style="width: 5%;">
                    19
                </td>
                <td style="width: 5%;">
                    20
                </td>
                <td style="width: 5%;">
                    21
                </td>
                <td style="width: 5%;">
                    22
                </td>
                <td style="width: 5%;">
                    23
                </td>
                <td style="width: 5%;">
                    24
                </td>
                <td style="width: 5%;">
                    25
                </td>
                <td style="width: 5%;">
                    26
                </td>
                <td style="width: 5%;">
                    27
                </td>
                <td style="width: 5%;">
                    28
                </td>
                <td style="width: 5%;">
                    29
                </td>
                <td style="width: 5%;">
                    30
                </td>
                <td style="width: 5%;">
                    31
                </td>
                <td style="width: 5%;">
                    TOTAL
                </td>
            </tr>
    </table>
     <table id="tableUpdate1" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 1%;">
                    SR. NO.
                </td>
                <td style="width: 5%;">
                    NAME
                </td>
                <td style="width: 5%;">
                    01
                </td>
                <td style="width: 5%;">
                    02
                </td>
                <td style="width: 5%;">
                    03
                </td>
                <td style="width: 5%;">
                    04
                </td>
                <td style="width: 5%;">
                    05
                </td>
                <td style="width: 5%;">
                    06
                </td>
                <td style="width: 5%;">
                    07
                </td>
                <td style="width: 5%;">
                    08
                </td>
                <td style="width: 5%;">
                    09
                </td>
                <td style="width: 5%;">
                    10
                </td>
                <td style="width: 5%;">
                    11
                </td>
                <td style="width: 5%;">
                    12
                </td>
                <td style="width: 5%;">
                    13
                </td>
                <td style="width: 5%;">
                    14
                </td>
                <td style="width: 5%;">
                    15
                </td>
                <td style="width: 5%;">
                    16
                </td>
                <td style="width: 5%;">
                    17
                </td>
                <td style="width: 5%;">
                    18
                </td>
                <td style="width: 5%;">
                    19
                </td>
                <td style="width: 5%;">
                    20
                </td>
                <td style="width: 5%;">
                    21
                </td>
                <td style="width: 5%;">
                    22
                </td>
                <td style="width: 5%;">
                    23
                </td>
                <td style="width: 5%;">
                    24
                </td>
                <td style="width: 5%;">
                    25
                </td>
                <td style="width: 5%;">
                    26
                </td>
                <td style="width: 5%;">
                    27
                </td>
                <td style="width: 5%;">
                    28
                </td>
                <td style="width: 5%;">
                    29
                </td>
                <td style="width: 5%;">
                    30
                </td>
                <td style="width: 5%;">
                    TOTAL
                </td>
            </tr>
    </table>
     <table id="tableUpdate2" class="data-table" style="width: 100%;">
            <tr>
                <td style="width: 1%;">
                    SR. NO.
                </td>
                <td style="width: 5%;">
                    NAME
                </td>
                <td style="width: 5%;">
                    01
                </td>
                <td style="width: 5%;">
                    02
                </td>
                <td style="width: 5%;">
                    03
                </td>
                <td style="width: 5%;">
                    04
                </td>
                <td style="width: 5%;">
                    05
                </td>
                <td style="width: 5%;">
                    06
                </td>
                <td style="width: 5%;">
                    07
                </td>
                <td style="width: 5%;">
                    08
                </td>
                <td style="width: 5%;">
                    09
                </td>
                <td style="width: 5%;">
                    10
                </td>
                <td style="width: 5%;">
                    11
                </td>
                <td style="width: 5%;">
                    12
                </td>
                <td style="width: 5%;">
                    13
                </td>
                <td style="width: 5%;">
                    14
                </td>
                <td style="width: 5%;">
                    15
                </td>
                <td style="width: 5%;">
                    16
                </td>
                <td style="width: 5%;">
                    17
                </td>
                <td style="width: 5%;">
                    18
                </td>
                <td style="width: 5%;">
                    19
                </td>
                <td style="width: 5%;">
                    20
                </td>
                <td style="width: 5%;">
                    21
                </td>
                <td style="width: 5%;">
                    22
                </td>
                <td style="width: 5%;">
                    23
                </td>
                <td style="width: 5%;">
                    24
                </td>
                <td style="width: 5%;">
                    25
                </td>
                <td style="width: 5%;">
                    26
                </td>
                <td style="width: 5%;">
                    27
                </td>
                <td style="width: 5%;">
                    28
                </td>
                <td style="width: 5%;">
                    TOTAL
                </td>
            </tr>
    </table>
</asp:Content>

