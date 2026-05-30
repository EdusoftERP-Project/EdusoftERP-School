<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" 
AutoEventWireup="true" CodeFile="EmployeeList.aspx.cs" Inherits="HR_EmployeeList" %>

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
//           var elementName = $('.pageHead').val();
//           $('#pageHead').text(elementName).attr("href", "../MENUS/HRMenu.aspx");
//           $('#subHead').text('EMPLOYEE LIST');
           $('#tableNew').hide();
           $('#isSection').hide();
           fngetbatchcode("8");
           var CheckSection = '<%= Session["AssignedSectionStatus"] %>';
           if (CheckSection == "0" || CheckSection == null) {
               DisplayEmployeeList();
           }
           //fngetbatchcodeSection();
           
           $('#ddlbatch').val("0");
           $('#tableNew').show();
           $('#ddlPost').on('change', function () {
               $('#tableNew').show();
               DisplayEmployeeList();
           });
           $('#ddlbatch').on('change', function () {
               $('#tableNew').show();
               DisplayEmployeeList();
           });
           $('#txtdate')[0].value = fngetDate();
           $("#txtdate").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });

       });

       function fngetbatchcodeSection() {
           debugger;
           $('#wait').show();
           $.ajax({
               type: "POST",
               url: "EmployeeList.aspx/GetBatchcodemaster",
               data: "{}",
               contentType: "application/json; charset=utf-8",
               dataType: "json",
               success: function (msg) {                  
                   if (msg.d.length > 0 || msg.d[0] != "") {

                       $('#ddlbatch').children('option').remove();
                       $("#ddlbatch").append('<option value="0">ALL</option>');
                       for (var i = 0; i < msg.d.length; i++) {
                           $("#ddlbatch").append('<option value="' + msg.d[i].BatchID + '">' + msg.d[i].BatchCode.toUpperCase() + '</option>');

                       }
                       
                   }
                   else {
                   }
                   $('#wait').hide();
               },
               error: function (msg) {
                   jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                   });
                   $('#wait').hide();
                   return;
               }
           });
       }       
       function DisplayEmployeeList() {
           deleteRow('tableNew', 0);
           debugger;
           $.ajax({
               type: "POST",
               url: "EmployeeList.aspx/DisplayEmployeeList",
               data: "{Post:'" + $("#ddlPost option:selected").text() + "',radio: '" + $('input[name=Chknewupdate]:checked').val() + "',BatchID:'" + $("#ddlbatch option:selected").val() + "'}",
               contentType: "application/json; charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   $.each(JSON.parse(msg.d), function (index, obj) {
                       var username = '<%=Session["Name"]%>';
                       
                       debugger;
                       $("#tableNew").find("tbody").append(
                           "<tr class='" + (index % 2 == 0 ? "even" : "odd") + "'>" +
                           "<td>" + (index + 1) + "</td>" +
                           "<td>" + obj.id + "</td>" +
                           "<td>" + obj.Name + "</td>" +
                           "<td>" + obj.Post + "</td>" +
                           "<td>" + obj.ContactNo + "</td>" +
                           "<td>" + obj.Email.toLowerCase() + "</td>" +
                           "<td>" + obj.DOB + "</td>" +
                           "<td>" + obj.Address + "</td>"
                       );

                       if (username.toLowerCase().trim() === "superadmin" || username.toLowerCase().trim() === "admin") {
                           $('#isSection').show();
                           /*var isDisabled = obj.GroupName.toLowerCase() == 'admin' ? 'disabled' : '';*/
                           var isDisabled = obj.GroupName.toLowerCase() == 'admin' ? '' : '';
                           var tds = "";
                           if (obj.AssignedSection != "-") {
                               GetCategoryUpdate(obj.id, obj.AssignedSection);
                               tds += "<td style='width:10%;'>";
                               tds += "<select class='form-control input-sm ddlCategory' type='select' name='category' id='ddlCategory_" + obj.id + "' onchange='TeacherData(this);' " + isDisabled + ">";
                               tds += "</select>";
                               tds += "</td>";
                           } else {
                               GetCategory(obj.id);
                               tds += "<td style='width:10%;'>";
                               tds += "<select class='form-control input-sm ddlCategory' type='select' name='category' id='ddlCategory_" + obj.id + "' onchange='TeacherData(this);' " + isDisabled + ">";
                               tds += "</select>";
                               tds += "</td>";
                           }                       
                           $("#tableNew").find("tbody tr:last").append(tds);
                       } else {
                           $('#isSection').hide();
                       }                     
            });
        },      
         error: function (result) {
                   jAlert("something went wrong please try again", "Information Message", function (r) { });
               }
    });
       }
       function GetCategoryUpdate(count, selectedUsername) {
           debugger;
           $.ajax({
               type: "POST",
               data: "{}",
               url: "EmployeeList.aspx/GetCategory",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   if (msg.d !== "[]") {
                       debugger;
                       var parsedData = JSON.parse(msg.d);
                       var $ddl = $("#ddlCategory_" + count);
                       $ddl.empty();
                       $ddl.append("<option value='0'>ALL</option>");
                       $.each(parsedData, function (index, obj) {
                           var selected = (obj.BatchId.toString().trim() === selectedUsername.toString().trim()) ? "selected" : "";
                           $ddl.append("<option value='" + obj.BatchId + "' " + selected + ">" + obj.BatchCode + "</option>");
                       });
                   }
               },
               error: function () {
                   jAlert("something went wrong please try again", "Information Message", function (r) { });
               }
           });
       }

       function GetCategory(count) {
           debugger;
           $.ajax({
               type: "POST",
               data: "{}",
               url: "EmployeeList.aspx/GetCategory",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   if (msg.d !== "[]") {
                       debugger;
                       var parsedData = JSON.parse(msg.d);
                       var $ddl = $("#ddlCategory_" + count);
                       $ddl.empty();
                       $ddl.append("<option value='0'>ALL</option>");
                       $.each(parsedData, function (index, obj) {
                           $ddl.append("<option value='" + obj.BatchId + "'>" + obj.BatchCode + "</option>");
                       });
                   } else {
                       jAlert("Please Assign Teacher First", "Error Message", function (r) { });
                   }
               },
               error: function (msg) {
                   jAlert("something went wrong please try again", "Information Message", function (r) { });
               }
           });
       }
       function TeacherData(control) {
           debugger;
           var id = control.id;
           var Aru = id.split('_');
           var selectedValue = $('#' + id).val();
           var selectedText = $('#' + id + ' option:selected').text();
           $.ajax({
               type: "POST",
               dataType: "json",
               contentType: "application/json; charset=utf-8",
               data: "{ID:'" + Aru[1] + "',Status:'" + selectedValue + "'}",
               url: "EmployeeList.aspx/UpdateVisibilitySection",
               success: function (msg) {
                   $('#' + id).css({ "background-color": "#ebcaca" });
               },
               error: function (msg) {
                   jAlert("something went wrong please try again", "Information Message", function (r) {
                       $("#wait").hide();
                   });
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
       
       function GetPostList() {
           $.ajax({
               type: "POST",
               url: "CreateUser.aspx/GetGroups",
               data: "{}",
               contentType: "application/json;charset=utf-8",
               dataType: "json",
               success: function (msg) {
                   if (msg != null && msg != "") {
                       if (msg.d != null && msg.d != "") {
                           if (msg.d.length > 0) {
                               $('#ddlPost').get(0).options.length = 0;
                               $('#ddlPost').get(0).options[0] = new Option("YYY", "0");                               
                               $.each(msg.d, function (index, item) {
                                   $('#ddlPost').get(0).options[$('#ddlPost').get(0).options.length] = new Option(item.GroupName, item.GroupId);

                               });                              
                           }
                       }
                   }
               },
               error: function (msg) {
                   jAlert('Group cannot be added. Try again.', 'Alert!', function (r) {
                   });
               }
           });
       }
      function GetPostList1() {
         $.ajax({
            type: "POST",
            data: "{}",
            url: "OfferLetter.aspx/GetPostList",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {

                $("#ddlPost").empty();
               //$("#ddlPost").append("<option value='-1'>Select</option>");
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
          //window.location='Downloadfile_Greensheet.aspx?semester='+$('#ddlsemester option:selected').val()+'&batchid='+$('#hiddenbatchid')[0].value;
          document.body.style.cursor = "wait";

          $('#btndownload').attr('disabled', 'disabled');

          $.ajax({
              type: "POST",
              url: "EmployeeList.aspx/CreateMarksheet",
              data: "{}",
              contentType: "application/json;charset=utf-8",
              dataType: "json",
              success: function (msg) {
                  //getExcelFile(0);
                  document.body.style.cursor = "default";
                  if (msg != null) {
                      if (msg.d != null && msg.d != "") {
                          if (msg.d == "Success") {
                              jAlert('Staff List Created.', 'Information Message', function (r) {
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
          var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=stafflist.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
          frameWindow.document.open();
          frameWindow.document.write(content);
          frameWindow.document.close();
      }
   </script>
      <input type="hidden" value="HR" class="pageHead" />
     <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
    HR >> Staff List </span>--%>
    <table style="width: 70%; display:none;" class="data-table" id="table1" align="center"
        border="0">
        <tr>
            <td colspan="4" align="center">
                <input type="radio" value="1" id="rbtPresent" checked="checked" class="inputRadio"
                    name="Chknewupdate" onclick="OnRadioClick(this);"/>
                PRESENT &nbsp;&nbsp;&nbsp;
                <input type="radio" value="2" id="rbtLeft" class="inputRadio" name="Chknewupdate" onclick="OnRadioClick(this);" />LEFT
            </td>
        </tr>
    </table>
      <table style="width: 70%;" class="data-table" id="tableAdd" align="center"
        border="0">
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 90px;" id="txtdate"
                    placeholder="DD/MM/YYYY" />
            </td>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Group
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td style="width: 200px;">
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;">
                <option  value='0'>YYY</option>                     
                </select>
            </td>

             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;">
                Section
                <label style="color: Red; font-size: small; vertical-align: middle;">*</label>
            </td>
            <td style="width: 200px;">
                <select id="ddlbatch" class="form-control input-sm" style="width: 200px;">
                <option  value='0'>ALL</option>                     
                </select>
            </td>
        </tr>

        <tr> <td colspan="12" align="center" style=" color:Red;"> Note: Please Select Group To Get Staff List.     </td> </tr>
       
             <tr>
            <td colspan="12" style="text-align: center;">
           <input class="btn btn-primary" id="btndownload" value="DownLoad File" type="button" onclick="fnCreateMarksheet();" />                               
                 <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
                <%--<input type="button" class="btn btn-primary" id="btnDownload" value="DOWNLOAD FILE" onclick="fnCreateMarksheet();  />--%>
               <%-- <input class="btn btn-github" id="btndownload" value="DownLoad File" type="button" onclick="fnCreateMarksheet();" />--%>
            </td>
        </tr>
        </table>
    <table id="tableNew" class="data-table" style="width: 100%;">
     <thead>
        <tr style=" color:Blue;">
            <td style="width:1%;">
                Sr.No
            </td>
           <td style="width:1%;">
                Staff ID
            </td>
           
            <td style="width: 4%;">
                Name
            </td>
             <td style="width:  2%;">
                Designation
            </td>
            <td style="width: 2%;">
                ContactNo
            </td>
            <td style="width: 2%;">
                Email
            </td>
            <td style="width: 2%;">
                DOB
            </td>
             <td style="width: 2%;">
                Address
            </td>
             <td id="isSection" style="width: 2%;">
                Assigned Section
            </td>             
        </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
</asp:Content>

