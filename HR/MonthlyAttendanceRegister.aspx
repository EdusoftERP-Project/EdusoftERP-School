<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" 
CodeFile="MonthlyAttendanceRegister.aspx.cs" Inherits="HR_MonthlyAttendanceRegister" %>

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
  <%-- <link href="../Content/css/JAlertUI.css" rel="stylesheet" type="text/css" />--%>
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
           GetStaffList();
           //           var elementName = $('.pageHead').val();
           //           $('#pageHead').text(elementName).attr("href", "../MENUS/HRMenu.aspx");
           //           $('#subHead').text('ATTENDANCE REPORT');

                      $('#ddlPost').on('change', function () {
                      
                          DisplayByPostInfo();
                      });

           $('#ddlStaff').on('change', function () {

               DisplayByStaffInfo();
           });

//           $('#txtdate')[0].value = fngetDate();
//           $('#txtEndDate')[0].value = fngetDate();
//           $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
//           $("#txtEndDate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

       });

              function DisplayByPostInfo() {
                debugger
                  deleteRow('tableUpdate');
                  $.ajax({
                      type: "POST",
                      url: "MonthlyAttendanceRegister.aspx/DisplayByPostInfo",
                      data: "{Month: '" + $("#ddlmonth option:selected").val() + "',Post:'" + $("#ddlPost option:selected").text() + "'}",
                      contentType: "application/json; charset=utf-8",
                      dataType: "json",
                      success: function (msg) {
                          debugger;
                          $.each(JSON.parse(msg.d), function (index, obj) {
                              $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Post + "</td> <td>" + obj.Name + " </td><td>" + obj.AttendanceDate + "</td><td>" + obj.Present + "</td></tr>");
                          });
                          $('#txtid').val(JSON.parse(msg.d)[0].Id);
                      },
                      error: function (result) {
                          alert("error");
                      }
                  });
              }

       function DisplayByStaffInfo() {
           debugger
           deleteRow('tableUpdate');
           $.ajax({
               type: "POST",
               url: "MonthlyAttendanceRegister.aspx/DisplayByStaffInfo",
               data: "{Staff_Id:'" + $("#ddlStaff option:selected").text() + "',Month: '" + $("#ddlmonth option:selected").val() + "'}",
               contentType: "application/json; charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   debugger;
                   $.each(JSON.parse(msg.d), function (index, obj) {
                       $("#tableUpdate").find("tbody").append("<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'><td>" + (index + 1) + "</td><td>" + obj.Post + "</td> <td>" + obj.Name + " </td><td>" + obj.AttendanceDate + "</td><td>" + obj.Present + "</td></tr>");
                   });
                   $('#txtid').val(JSON.parse(msg.d)[0].Id);
               },
               error: function (result) {
                   alert("error");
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

       function Clear() {
           $("#txtEndDate").val('');
           $("#txtdate").val('');
           $("#ddlPost").val('');
       }


       function GetStaffList() {
           debugger;
           $.ajax({
               type: "POST",
               data: "{}",
               url: "MonthlyAttendanceRegister.aspx/GetStaffList",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   $("#ddlStaff").empty();
                   $("#ddlStaff").append("<option value='-1'>Select</option>");
                   // $("#ddlStaff").append("<option value='0'>YYY</option>");
                   $.each(JSON.parse(msg.d), function (index, obj) {
                       $("#ddlStaff").append("<option value='" + obj.Staff_Id + "'>" + obj.Staff_Id + "</option>");
                   });
               },
               error: function (msg) {
                   jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                   });
               }
           });
       }

       function GetPostList() {
           $.ajax({
               type: "POST",
               data: "{}",
               url: "OfferLetter.aspx/GetPostList",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {

                   $("#ddlPost").empty();
                   $("#ddlPost").append("<option value='-1'>--SELECT--</option>");
                   $("#ddlPost").append("<option value='0'>YYY</option>");
                   $.each(JSON.parse(msg.d), function (index, obj) {
                       $("#ddlPost").append("<option value='" + obj.Id + "'>" + obj.Post + "</option>");
                   });
               },
               error: function (msg) {
                   jAlert('Post cannot be added. Try again.', 'Error Message', function (r) {
                   });
               }
           });
       }
       GetPostList();
       function fnCreateMarksheet() {
           debugger;
           //window.location='Downloadfile_Greensheet.aspx?semester='+$('#ddlsemester option:selected').val()+'&batchid='+$('#hiddenbatchid')[0].value;
           document.body.style.cursor = "wait";

           $('#btndownload').attr('disabled', 'disabled');

           $.ajax({
               type: "POST",
               url: "MonthlyAttendanceRegister.aspx/CreateMarksheet",
               data: "{}",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   debugger;
                   //getExcelFile(0);
                   document.body.style.cursor = "default";
                   if (msg != null) {
                       if (msg.d != null && msg.d != "") {
                           if (msg.d == "Success") {
                               jAlert('Employee List Created.', 'Information Message', function (r) {
                                   getExcelFile(0);
                                   // $('#btndownload').prop('disabled', null);
                                   $('#btnclear').focus();
                               });
                           }
                           else {
                               jAlert('Error while creating file.', 'Information Message', function (r) {
                                   $('#btndownload').prop('disabled', null);
                                   $('#btndownload').focus();
                               });
                           }
                       }
                   }
                   //window.open('../reports/ReportViewer.aspx?FileName=DailyCollectionRegister.xls', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
               },
               error: function (msg) {
                   jAlert('Error while creating file.', 'Error Message', function (r) {
                       $('#btnsubmit').focus();
                   });
                   document.body.style.cursor = "default";
                   $('#btndownload').attr('disabled', 'disabled');
               }
           });

       }
       function getExcelFile(FileId) {
           debugger;
           var frmWindow = getIFrameWindow();
           var fileName = frmWindow.document.getElementById("fileId");

           fileName.value = 0; //encodeURI(FileId);

           var frm = frmWindow.document.getElementById("frmFile");
           frm.submit();
       }
       function getExcelFile(FileId, DocName) {
           debugger;
           var frmWindow = getIFrameWindow();
           var fileName = frmWindow.document.getElementById("fileId");
           var docName = frmWindow.document.getElementById("docName");
           fileName.value = encodeURI(FileId);
           docName.value = encodeURI(DocName);

           var frm = frmWindow.document.getElementById("frmFile");
           frm.submit();
       }
       function getIFrameWindow() {
           debugger;
           var ifr = document.getElementById("fileFrame");
           if (!ifr) {
               createFrame();
           }
           var wnd = window.frames["fileFrame"];
           return wnd;
       }
       function createFrame() {
           debugger;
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
           debugger;
           var frameWindow = window.frames["fileFrame"];
           var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=\attendancereport.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
           frameWindow.document.open();
           frameWindow.document.write(content);
           frameWindow.document.close();
       }
   </script>

   <input type="hidden" value="HR" class="pageHead" />
 <%--  <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        HR >>Staff Attendance Register </span>--%>
   <table style="width: 100%" class="data-table" id="tableAdd" align="center"
        border="0">
          <tr>
           <td id="g43" align="center" colspan="4">
                <a href="AttendanceRegister.aspx" ><input type="radio" value="9" id="rbtmonth"  class="inputRadio"
                    name="menu" onclick="window.open('AttendanceRegister.aspx','_self');" />Daily Attendance Report</a>&nbsp;&nbsp;
                <a href="MonthlyAttendanceRegister.aspx"><input type="radio" value="3"  id="rbtcomputer" checked="checked" class="inputRadio" 
                   name="menu" onclick="window.open('MonthlyAttendanceRegister.aspx','_self');" />Monthly Attendance Report</a>
                </td>
            </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Month
                <label style="color: Red; font-size: small; vertical-align: middle;">
                </label>
            </td>
            <td>
                <select class="form-control input-sm" id="ddlmonth" style="width: 200px">
                 <option value="0">--SELECT--</option>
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
        </tr>
        <tr>
         <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Post
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;">
                <option>YYY</option>
                </select>
            </td>  
                 <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Staff Id
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td style="width: 200px;">
                <select id="ddlStaff" class="form-control input-sm" style="width: 200px;">
             <%--   <option>YYY</option>--%>
                </select>
            </td>        
        </tr>
    
         <tr>
            <td colspan="4" style="text-align: center;">
          <%--      <input type="button" class="btn btn-primary" id="btnDownload" value="DOWNLOAD FILE"/>--%>
           <input class="btn btn-github" id="btndownload" value="DownLoad File" type="button" onclick="fnCreateMarksheet();" />
                <input type="button" class="btn btn-primary" id="btnClear" value="CLEAR" onclick="Clear()" />
                <input type="button" class="btn btn-primary" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
        </table>
          <table id="tableUpdate" class="data-table" style="width: 100%;">
        <thead>
            <tr>
                <td style="width: 1%;">
                    Sr.No
                </td>
                <td style="width: 2%;">
                    Post
                </td>
                <td style="width: 2%;">
                    Name
                </td>
               <td style="width: 2%;">
                AttendanceDate
                </td>
                <td style="width: 2%;">
                Present(P/A)
                </td>
              </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
</asp:Content>


