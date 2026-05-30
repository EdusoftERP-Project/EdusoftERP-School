<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Greensheetsjunior.aspx.cs" Inherits="Reports_Greensheetsjunior" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            box-shadow: 0 0 50px #222;
        }
        .style1
        {
            width: 15%;
        }
     
      .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }
     

    </style>
  <script type="text/javascript" language="javascript">

      $(document).ready(function () {
          $('#wait').hide();
          $('#txtbatchcode').bind('keyup', function (e) {
              if ($('#txtbatchcode')[0].value != "") {
                  if ($('#txtbatchcode')[0].value.length >= 1) {
                      fngetBatchCode($('#txtbatchcode'));
                  }
              }
          });
          $('#btndownload').prop('disabled', null);
      });
      function fngetBatchCode(control) {
          $.ajax({
              type: "POST",
              url: "../MasterPage/Default.aspx/GetBatchCodeOnKeyEnterWithClass",
              data: "{BatchCode:'" + $(control)[0].value + "',Class:'11,12'}",
              contentType: "application/json; charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  $(control).autocomplete({ source: msg.d,
                      select: function (event, ui) {
                          var loc_array = ui.item.value.split('|');
                          $('#hiddenbatchid')[0].value = loc_array[2];
                          $(control)[0].value = LTrim(RTrim(loc_array[0]));
                          $('#tdbatchfor')[0].innerHTML = LTrim(RTrim(loc_array[1]));
                          $('#tdclassdivision')[0].innerHTML = LTrim((RTrim(loc_array[3])) + "/" + LTrim(RTrim(loc_array[4])));
                          return false;
                          $('#' + control.id).focusNextInputField();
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
      function fnGreesheet() {
          $('#wait').show();
          if ($('#txtbatchcode')[0].value == "") {
              jAlert('Please enter batch code', 'Message', function (r) {
                  $('#txtbatchcode').focus();
              });
              return;
          }
          $('#autocompleteTable').show();
          deleteRow('autocompleteTable');
          $.ajax({
              type: "POST",
              data: "{BatchId:'" + $('#hiddenbatchid')[0].value + "'}",
              url: "Greensheetsjunior.aspx/Getgreetsheetdetails",
              contentType: "application/json; charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  if (msg != null) {
                      if (msg.d != null) {
                          if (msg.d.length > 0) {
                              $('#wait').hide();
                              addTableRow('#autocompleteTable', msg);
                              $('#btndownload').prop('disabled', null);
                              $('#btnview').prop('disabled', null);
                          }
                          else {
                              jAlert('Record not found', 'Information Message', function (r) {
                                  $('#btndownload').attr('disabled', 'disabled');
                                  $('#btnview').attr('disabled', 'disabled');
                              }); return;
                          }
                      }
                      else {
                          $('#wait').hide();
                          jAlert('Record not found Or Please Genrate The BatchResult First', 'Information Message', function (r) {
                              $('#btndownload').attr('disabled', 'disabled');
                              $('#btnview').attr('disabled', 'disabled');
                          }); return;
                      }
                  }
                  else {
                      jAlert('Record not found Or Please Genrate The BatchResult First', 'Information Message', function (r) {
                          $('#btndownload').attr('disabled', 'disabled');
                          $('#btnview').attr('disabled', 'disabled');
                      }); return;
                  }
              },
              error: function (msg) {
                  jAlert('Error while green sheet', 'Error generation', 'Error Message', function (r) {
                      $('#btndownload').attr('disabled', 'disabled');
                      $('#btnview').attr('disabled', 'disabled');
                  });
                  return;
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
                              if (z == 0)
                                  tds += msg.d[z].StudentCode;
                              else
                                  if (msg.d[z].StudentCode != msg.d[z - 1].StudentCode)
                                      tds += msg.d[z].StudentCode;
                                  else
                                      tds += "-";

                              tds += "</td>";
                              break;
                          case 2:
                              tds += "<td style='width:20%;'align='left' >";
                              if (z == 0)
                                  tds += msg.d[z].Name;
                              else
                                  if (msg.d[z].Name != msg.d[z - 1].Name)
                                      tds += msg.d[z].Name;
                                  else
                                      tds += "-";
                              tds += "</td>";
                              break;
                          case 3:
                              tds += "<td style='width:5%;'align='center' >";
                              tds += msg.d[z].SubjectCode;
                              tds += "</td>";
                              break;
                          case 4:
                              tds += "<td style='width:20%;' >";
                              tds += msg.d[z].Title;
                              tds += "</td>";
                              break;
                          case 5:
                              tds += "<td style='width:5%;'align='center' >";
                              //if(msg.d[z].Exam==1)
                              tds += msg.d[z].FirstUnitMarks;
                              tds += "</td>";
                              break;
                          case 6:
                              tds += "<td style='width:5%;'align='center' >";
                              //if(msg.d[z].Exam==2)
                              tds += msg.d[z].FirstSemMarks;
                              tds += "</td>";
                              break;
                          case 7:
                              tds += "<td style='width:5%;'align='center' >";
                              //if(msg.d[z].Exam==2)
                              tds += msg.d[z].SecondUnitMarks;
                              tds += "</td>";
                              break;
                          case 8:
                              tds += "<td style='width:5%;'align='center' >";
                              //if(msg.d[z].Exam==2)
                              tds += msg.d[z].SecondSemMarks;
                              tds += "</td>";
                              break;
                          case 9:
                              tds += "<td style='width:5%;'align='center' >";
                              //if(msg.d[z].Exam==3)
                              tds += msg.d[z].PracticalMarks;
                              tds += "</td>";
                              break;
                          case 10:
                              tds += "<td style='width:5%;'align='center' >";
                              //if(msg.d[z].Exam==3)
                              tds += msg.d[z].PE;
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
      function ShowmodaldialogueBox() {
          //   window.open('../reports/ReportViewer.aspx?FileName=Greensheet.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
          $.ajax({
              type: "POST",
              url: "Greensheetsjunior.aspx/ViewFile",
              data: "{BatchId:'" + $('#hiddenbatchid')[0].value + "'}",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function () {
                  $('#btndownload').prop('disabled', null);
                  window.open('../reports/ReportViewer.aspx?FileName=Greensheet.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
              },
              error: function () {
                  // alert(msg.d);
                  $('#btndownload').attr('disabled', 'disabled');
                  $('#btnview').attr('disabled', 'disabled');
              }
          });
      }
      function ClearForm() {
          $('#txtbatchcode')[0].value = "";
          $('#btndownload').attr('disabled', 'disabled');
          $('#btnview').attr('disabled', 'disabled');
          deleteRow('autocompleteTable');
          $('#txtbatchcode').focus();
      }
      function fndownload() {

          //window.location='Downloadfile_Greensheet.aspx?semester='+$('#ddlsemester option:selected').val()+'&batchid='+$('#hiddenbatchid')[0].value;

          // getExcelFile(0);
          window.location = 'Downloadfile_Greensheet.aspx?semester=' + $('#ddlsemester option:selected').val() + '&batchid=' + $('#hiddenbatchid')[0].value + '&name=junior';

          //window.location='../Document/Demo_ofGreensheet.aspx';
      }

      function getExcelFile(FileId) {
          var frmWindow = getIFrameWindow();
          var fileName = frmWindow.document.getElementById("fileId");

          fileName.value = 0; //encodeURI(FileId);

          var frm = frmWindow.document.getElementById("frmFile");
          frm.submit();
      }
      function getExcelFile(FileId, DocName) {
          var frmWindow = getIFrameWindow();
          var fileName = frmWindow.document.getElementById("fileId");
          var docName = frmWindow.document.getElementById("docName");
          fileName.value = encodeURI(FileId);
          docName.value = encodeURI(DocName);

          var frm = frmWindow.document.getElementById("frmFile");
          frm.submit();
      }
      function getIFrameWindow() {
          var ifr = document.getElementById("fileFrame");
          if (!ifr) {
              createFrame();
          }
          var wnd = window.frames["fileFrame"];
          return wnd;
      }
      function createFrame() {
          var frame = document.createElement("iframe");
          frame.name = "fileFrame";
          frame.id = "fileFrame";

          document.body.appendChild(frame);
          generateIFrameContent();
          frame.style.width = "0px";
          frame.style.height = "0px";
          frame.style.border = "0px";
      }
      function generateIFrameContent() {
          var frameWindow = window.frames["fileFrame"];
          var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=Greensheet.html'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
          frameWindow.document.open();
          frameWindow.document.write(content);
          frameWindow.document.close();
      }
    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <input type="hidden" value="Reports" class="pageHead" /> 
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Exam >> Green Sheet Junior  </span> 
   <a href="#" class="goto-to-bottom" onmouseover=' this.style.color="#006699"' onmouseout=' this.style.color="rgba(68, 150, 197, 0.45)"'>
        <i class="fa fa-arrow-circle-down fa-4x"></i></a>
    <div class="RightColumn">
         <table class="data-table" width="90%" id="table1">
            <tr>
                <td align="center" class="pageheader" colspan="4" valign="middle" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Batch&nbsp;&nbsp;
                </td>
                <td style="width: 20%;">
                    <input id="txtbatchcode" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" />
                </td>
                <td class="Label" id="tdbatchfor" align="left" style="width: 20%; color:Red;">
                </td>
                <td class="Label" id="tdclassdivision" align="left" style="width: 20%; color:Red;">
                </td>
            </tr>
            <tr>
                <td colspan="4" style="height: 10px;">
                </td>
            </tr>
            <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fnGreesheet();" />
                    <input class="button" id="btnview" value="Display File" type="button" 
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" 
                        onclick="fndownload();" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="ClearForm();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='Reportmenu.aspx'" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                </td>
            </tr>
        </table>
        <table id="autocompleteTable" class="data-table" style="width: 100%;">
            <tr>
                <td align="center" style="width: 8%; font-weight:bold; color:Blue;">
                    Sr. no.
                </td>
                <td style="width: 10%; font-weight:bold; color:Blue;" align="center">
                    Student Code
                </td>
                <td style="width: 20%; font-weight:bold; color:Blue;" align="center">
                    Student Name
                </td>
                <td style="width: 10%; font-weight:bold; color:Blue;" align="center">
                    Course
                </td>
                <td style="width: 20%; font-weight:bold; color:Blue;" align="center">
                    Title
                </td>
                <td align="center" style="width: 5%; font-weight:bold; color:Blue;">
                    First Unit
                </td>
                <td align="center" style="width: 5%; font-weight:bold; color:Blue;">
                    First Sem
                </td>
                <td align="center" style="width: 5%; font-weight:bold; color:Blue;">
                    Second Unit
                </td>
                <td align="center" style="width: 5%; font-weight:bold; color:Blue;">
                    Second Sem
                </td>
                <td style="width: 5%; font-weight:bold; color:Blue;" align="center">
                    Practical
                </td>
                <td style="width: 5%; font-weight:bold; color:Blue;" align="center">
                    P.E.
                </td>
            </tr>
        </table>
        <div align="center" id="wait">
    <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: Blue; position: absolute; top: 50%; left: 50%; margin-left: -88px; font-size: small; background-color:Gray" id="dvProgress" runat="server">
Please Wait ...<img src="../images/load.gif"style="vertical-align: middle" alt="Processing" /></div>
    </div>
    </div>
</asp:Content>

