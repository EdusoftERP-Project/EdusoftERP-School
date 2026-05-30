<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="NotificationTeachersEntry.aspx.cs" Inherits="Entry_NotificationTeachersEntry" %>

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
<%--======================================================JavaScript Starts==================================================================================================--%>
 <script type="text/javascript">
     $(document).ready(function () {
         debugger;

         $('#wait').hide();
         $('#txtdate')[0].value = fngetDate();
         $('#txtdate').mask('99/99/9999', { placeholder: 'DD/MM/YYYY' });

         $("#tblUpdate").hide();
         fngetbatchcode('7');
         //$("#ddlPost").append("<option value='0'>--Select--</option>");
         $("#ddlPost").append("<option value='0'>YYY</option>");
         GetPostList();
         //fnImagesave();
         $('#txtStaff').bind('keyup', function (e) {
             debugger;
             if ($('#txtStaff')[0].value != "") {
                 if ($('#txtStaff')[0].value.length >= 1) {
                     fngetStaff($('#txtStaff'));
                 }
             }
         });
         // 1️⃣ Image click → file chooser
         $('#img1').on('click', function () {
             $('#fileUpload').click();
         });

     });

     function fnImagesave1() {
         debugger;

         $("#img1").attr("src", "../img/load.gif").show();

         var fileInput = document.getElementById("fileUpload");
         var selectedFile = fileUpload.files[0];
         var fileName = selectedFile.name;
         var extension = fileName.split('.').pop().toLowerCase();        
         var allowedExt = ["png", "jpeg", "jpg"];
         if ($.inArray(extension, allowedExt) === -1) {
             jAlert("Only png, jpg files are allowed", "Warning Message", function () {
             });
             return false;
         }
         if (!fileInput || fileInput.files.length === 0) {
             //alert("Please select file");
             jAlert("Please select file", "Warning Message", function () {
                 $("#img1").focus();
             });
             return;
         }
         var formData = new FormData();
         formData.append("FileType", "3");   // Notice
         formData.append("FileTypeN", "2");  // Staff
         formData.append("file", fileInput.files[0]);

         $.ajax({
             url: "https://api.edusofterp.co.in/api/Teacher/UploadAruDriveFile",
             type: "POST",
             data: formData,
             contentType: false,
             processData: false,
             success: function (res) {
                 debugger;
                 if (res.msg === "Success") {
                     var driveId = res.DriveLink.split("/d/")[1].split("/")[0];
                     var imageUrl = "https://drive.google.com/thumbnail?id=" + driveId;
                     $("#img1").attr("src", imageUrl).show();
                     $("#HiddenimagePathPhoto").val(imageUrl);
                     $("#hiddenFileNameimg").val(res.FileName);
                 }
                 else {
                     alert(res.Desc);
                 }
             },
             error: function (xhr, status, error) {
                 console.log("STATUS:", status);
                 console.log("ERROR:", error);
                 console.log("RESPONSE:", xhr.responseText);
                 alert("Upload failed");
             }
         });
     }

     function fnImagesave() {
         $("#img1").attr("src", "../img/load.gif").show();
         var fileInput = document.getElementById("fileUpload");
         if (!fileInput || fileInput.files.length === 0) {
             jAlert("Please select file", "Warning Message");
             $("#img1").attr("src", "../Images/Upload.png").show();
             return false;
         }
         var selectedFile = fileInput.files[0];
         var fileName = selectedFile.name;
         var extension = fileName.split('.').pop().toLowerCase();
         var allowedExt = ["png", "jpeg", "jpg"];
         if ($.inArray(extension, allowedExt) === -1) {
             jAlert("Only png, jpg, jpeg files are allowed", "Warning Message");
             $("#img1").attr("src", "../Images/Upload.png").show();
             return false;
         }
         var formData = new FormData();
         formData.append("file", selectedFile);
         formData.append("action", "uploadSNoticeImage");
         $.ajax({
             url: "NotificationTeachersEntry.aspx",
             type: "POST",
             data: formData,
             contentType: false,
             processData: false,
             success: function (res) {
                 debugger;
                 if (res.msg === "Success") {
                     var driveId = res.url.split("/d/")[1].split("/")[0];
                     var imageUrl = "https://drive.google.com/thumbnail?id=" + driveId;
                     $("#img1").attr("src", imageUrl).show();
                     $("#HiddenimagePathPhoto").val(imageUrl);
                     $("#hiddenFileNameimg").val(res.fileName);                    
                 }
                 else {
                     alert(res.msg);
                     $("#img1").attr("src", "../img/uploadfailed.jpg").show();
                 }
             },
             error: function () {
                 alert("Upload failed");
             }
         });
     }

     function fnImagesaveold() {
         debugger;
         var button = $('#img1'), interval;
         $.ajax_upload(button,
        {
            action: 'FileHandlerStudentNotice.ashx',
            name: 'myfile',
            onSubmit: function (file, ext) {
            },
            onComplete: function (file, response) {
                button.removeClass('hover');
                debugger;
                window.clearInterval(interval);
                $('#img1').show();
                $('#img1')[0].src = "../TeacherAssigment/Homework/" + file;
                $('#HiddenimagePathPhoto')[0].value = "../TeacherAssigment/Homework/" + file;
                $("#hiddenFileNameimg")[0].value = file;
            }
        });
     }

     function GetPostList() {
         $.ajax({
             type: "POST",
             data: "{}",
             url: "NotificationTeachersEntry.aspx/GetPostList",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlPost").append("<option value='" + obj.designationcode + "'>" + obj.designation + "</option>");
                 });
             },
             error: function (msg) {
                 jAlert('Post cannot be added. Try again.', 'Information Message', function (r) {
                 });
             }
         });
     }


     function fngetStaff(control) {
         debugger;
         if ($(control)[0].value != "") {
             $.ajax({
                 type: "POST",
                 url: "NotificationTeachersEntry.aspx/GetStaffName",
                 data: "{StaffName:'" + $(control)[0].value + "',Department:'" + $("#ddlPost option:selected").text() + "'}",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     $(control).autocomplete({ source: msg.d, selectFirst: true,
                         select: function (event, ui) {
                             var loc_array = ui.item.value.split('|');
                             $(control)[0].value = LTrim(RTrim(loc_array[1]));
                             $("#ForStaff")[0].value = LTrim(RTrim(loc_array[0]));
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
     }


     function radiocheck() {
         debugger;
         $('#tblUpdate input:text,textarea').each(function (index) {
             var textbox = $(this)[0];
             textbox.value = "";
             //$('#img1')[0].src = "../Images/boy_100x100.jpg"
             $('#img1')[0].src = "../Images/Upload.png"
         });
         $('#HiddenimagePathPhoto')[0].value = "";
         if ($("#rbtAddition").is(":checked")) {
             $("#tblUpdate").hide();
             $("#tblAdd").show();
         }
         else {
             $("#tblAdd").hide();
             $("#tblUpdate").show();
             showNotification();
         }
     }


     function insertrRecord() {
         debugger;
         $('#wait').show();

         var radioval = 0;
         var checkval = 0;
         if ($("#rbtAddition").is(":checked")) {
             radioval = 1;
         }
         else {
             radioval = 2;
         }

         if ($("#ischeck").is(":checked")) {
             checkval = 1;
         }
         else {
             checkval = 1;
         }
         //fnImagesave();
         debugger;
         $.ajax({
             type: "POST",
             data: "{radioval:'" + radioval + "',checkval:'" + checkval + "',sub:'" + $('#txtSub')[0].value + "',msg:'" + $('#txtMsg')[0].value + "',id:'" + $('#hiddenID')[0].value + "',ForStaff:'" + $("#ForStaff")[0].value + "',ForDepartment:'" + $("#ddlPost option:selected").text() + "',HiddenimagePathPhoto:'" + $('#HiddenimagePathPhoto')[0].value + "',hiddenFileNameimg:'" + $('#hiddenFileNameimg')[0].value + "'}",
             url: "NotificationTeachersEntry.aspx/InsertNotification",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 if (msg.d != null) {
                     if (msg.d == "100") {
                         $('#wait').hide();
                         $('#btnSubmit').prop('disabled', 'disabled');
                         jAlert('Notification inserted', 'Success Message', function (r) {
                             window.location.reload();
                         });
                         return;
                     }
                     else if (msg.d == "-100") {
                         $('#wait').hide();
                         jAlert('Error Occured Please Try Again', 'Error Message', function (r) {
                         });
                         return;
                     }
                     else if (msg.d == "200") {
                         $('#wait').hide();
                         jAlert('Record Updated Succesfully', 'Information Message', function (r) {
                             window.location.reload();
                         });
                         return;
                     }
                     else if (msg.d == "-200") {
                         $('#wait').hide();
                         jAlert('Error Occured Please Try Again', 'Error Message', function (r) {
                         });
                         return;
                     }
                     else {
                         $('#wait').hide();
                         jAlert('Error Occured Conatact Administrator', 'Error Message', function (r) {
                         });
                         return;
                     }
                 }
             },
             error: function (msg) {
                 $('#wait').hide();
                 jAlert('Error occured.', 'Error Message', function (r) {
                 });
             }
         });
     }

     function showNotification() {
         debugger;
         deleteRow('tblUpdate');
         $.ajax({
             type: "POST",
             data: "{}",
             url: "NotificationTeachersEntry.aspx/GetNotification",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 if (msg.d.length >0) {
                     debugger;
                     addTableRow('#tblUpdate', msg);
                 }
                 else {
                     jAlert('Record not found', 'Information Message');
                 }
             },
             error: function (msg) {
                 jAlert("Error Occured", "Error Message", function (r) {
                 });
                 return;
             }
         });
     }

     function Clear() {
         $('#txtSub')[0].value = '';
         $('#txtMsg')[0].value = '';
         $('#ischeck').prop("checked", false);
     }


     function addTableRow(jQtable, msg) {
        deleteRow('tblUpdate');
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
                             tds += "<td style='width:3%;'align='center'>";
                             tds += count;
                             tds += "</td>";
                             break; 
                         case 1:
                             tds += "<td style='width:5%;'align='center' >";
                             tds += msg.d[z].Date;
                             tds += "</td>";
                             break;
                         case 2:
                             tds += "<td style='width:10%;'align='left' >";
                             tds += msg.d[z].Subject;
                             tds += "</td>";
                             break;
                         case 3:
                             tds += "<td style='width:10%;'align='left' >";
                             tds += msg.d[z].FatherMail;
                             tds += "</td>";
                             break;
                        case 4:
                            tds += "<td style='width:10%;'align='center' >";
                             tds += msg.d[z].GroupName;
                             tds += "</td>";
                             break;
                        case 5:
                            tds += "<td style='width:10%;'align='center' >";
                             tds += msg.d[z].Name;
                             tds += "</td>";
                             break;
                        case 6:
                            tds += "<td style='width:5%;'align='center' >";
                             tds += "<input type='button' value='Edit' class='btn btn-primary' id='" + msg.d[z].ID + "' onclick='getEdit(this)'>";
                             tds += "</td>";
                             tds += "<td style='width:5%;'align='center' >";
                             tds += "<input type='button' value='Delete'  class='btn btn-danger' id='" + msg.d[z].ID + "' onclick='ConfirmDelete(this)'>";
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

     function getEdit(control) {
         debugger;
         var id = control.id;
         $.ajax({
             type: "POST",
             data: "{id:" + id + "}",
             url: "NotificationTeachersEntry.aspx/GetEditData",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 $("#tblUpdate").hide();
                 $("#tblAdd").show();
                 // $("#ddlPost option:selected").text()

                 $.each(JSON.parse(msg.d), function (index, obj) {
                     $("#ddlPost").append("<option selected='selected' value='" + obj.ID + "'>" + obj.forDepartment + "</option>");
                 });

               

               //  $("#txtStaff").append("<option value='" + JSON.parse(msg.d)[0].ID + "'>" + JSON.parse(msg.d)[0].ForStaff + "</option>");
            

               $("#txtStaff")[0].value = JSON.parse(msg.d)[0].ForStaff;
//                 $("#ddlPost")[0].value = JSON.parse(msg.d)[0].forDepartment;
                 //$("#txtSub").val(JSON.parse(msg.d)[0].Name); --ONe more way to do this
                 $("#txtSub")[0].value = JSON.parse(msg.d)[0].Subject;
                 $("#txtMsg")[0].value = JSON.parse(msg.d)[0].messg;
                 $("#hiddenID")[0].value = JSON.parse(msg.d)[0].ID;
                 debugger;
                 if (JSON.parse(msg.d)[0].image_Path != null && JSON.parse(msg.d)[0].image_Path != "null" && JSON.parse(msg.d)[0].image_Path != "NULL" && JSON.parse(msg.d)[0].image_Path != "")
                     $('#img1')[0].src = JSON.parse(msg.d)[0].image_Path;
                 $('#HiddenimagePathPhoto')[0].value = JSON.parse(msg.d)[0].image_Path;
                 $('#hiddenFileNameimg')[0].value = JSON.parse(msg.d)[0].image_name;
                 if (JSON.parse(msg.d)[0].IsActive == "1")
                     {
                     $('#ischeck').prop("checked", true);
                     }
                 else
                     {
                     $('#ischeck').prop("checked", false);
                     }

             },
             error: function (msg) {
                 jAlert("Error Occured", "Error Message", function (r) {
                 });
                 return;
             }

         });
     }

     function Checkddl() {
         //alert('gg');
         if ($("#ddlPost option:selected").text() != "--Select--") {
             $("#ForStaff")[0].value = "YYY";
             $("#txtStaff")[0].value = "YYY";
            // $("#txtStaff").attr('disabled', true);
         }
         else {
            // $("#txtStaff").attr('disabled', false);
         }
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
         var id = control.id;
         $.ajax({
             type: "POST",
             data: "{ID:" + id + "}",
             url: "NotificationTeachersEntry.aspx/DeleteMssg",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 if (msg.d == "100") {
                     jAlert("Record deleted Successfully", "Message", function () {
                         showNotification();
                     });
                 }
                 else {
                     jAlert("Error Occured.Please try again", "Message", function () {
                         showNotification();
                     });
                 }
             },
             error: function (msg) {
                 jAlert("Error Occured", "Message", function () {
                 });
             }
         });
     }

 </script>
<%--======================================================HTML Starts==================================================================================================--%>
    <input type="hidden" id="ForStaff" value='YYY'/>
    <input type="hidden" id="HiddenimagePathPhoto" enableviewstate="true" />
    <input type="hidden" id="hiddenFileNameimg" enableviewstate="true" /> 
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Mobile App >> Give Notice To Staffs</span>
        <input type="hidden" id="hiddenID" enableviewstate="true" />

        <div class="header" style="color:White;padding-left:0px;font-family:Book Antiqua;">
            <center><table id="table1">
        <tr>
            <td colspan="4" >
                <input type="radio" value="1" id="rbtAddition" checked="checked" class="inputRadio" onclick="radiocheck()"
                    name="Chknewupdate" />ADD&emsp;
                <input type="radio" value="2" id="rbtUpdation" class="inputRadio" name="Chknewupdate" onclick="radiocheck()" />PREVIOUS MESSAGES
            </td>
        </tr>
    </table>    </center>
        </div>
    

     <table style="width: 60%; font-family:Book Antiqua" class="data-table" id="tblAdd" align="center"
        border="0">
       
        <tr>
             <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Date
            </td>
            <td>
                <input type="text" class="form-control input-sm" style="width: 89px;" id="txtdate"
                    placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="changedate(this)" />
            </td>
           <%-- <td rowspan="5" style="width: 275px;" align="center">                 
                <img style="width: 130px; height: 130px; border: 1px dotted #1593c7;" alt="" id="img1" src="../Images/Upload.png" />
                 <input type="file" name="myfile" style="position: absolute; margin: 0px; padding: 0px; width: 220px; opacity: 0; top: 108.375px; left: -113px;" />

          </td>--%>
           <td rowspan="5" style="width: 275px;" align="center">    
             <img id="img1"  src="../Images/Upload.png" style="width:130px;height:130px;border:1px dotted #1593c7;" referrerpolicy="no-referrer" />
            <input type="file" id="fileUpload" name="myfile"style="display:none;position: absolute; margin: 0px; padding: 0px; width: 220px; opacity: 0; top: 108.375px; left: -113px;"onchange="fnImagesave();" />
           </td>
        </tr>

        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                For Department
            </td>
            <td>
                <select id="ddlPost" class="form-control input-sm" style="width: 200px;" onchange='Checkddl();'>
                </select>
            </td>            
        </tr>

        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                For Staff
            </td>
            <td>
                <input type="text"  style="width: 400px;" id="txtStaff" value='YYY'/>
            </td>
        </tr>

        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Subject
            </td>
            <td>
                <input type="text"  style="width: 400px;" id="txtSub"/>
            </td>
        </tr>

        <tr>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Message
            </td>
            <td>
                <textarea  style="width: 400px;" id="txtMsg" rows='4'></textarea>
            </td>
        </tr>

        <tr style='display:none;'>
        <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Active
            </td>
            <td>
                <input type="checkbox" id='ischeck' checked="checked"/>
            </td>
        </tr>


     <tr>
            <td colspan="2" style="text-align: center;">
                  <input type="button" class="btn btn-primary" id="btnSubmit" value="Submit" onclick="insertrRecord()" />
                  <input type="button" class="btn btn-info" id="btnclear" value="CLEAR" onclick="location.reload();" />
                  <input type="button" class="btn btn-warning" id="btnExit" value="EXIT" onclick="window.location='../Home/HomeDashboard'" />
            </td>
        </tr>
    </table>
   
    <table id="tblUpdate" class="data-table" style="width: 90%;background-color: antiquewhite; font-family:Book Antiqua">
        <thead>
            <tr style='text-align:center; color:Blue'> 
                <td style="width: 3%;">
                    Sr.No
                </td>
                 <td style="width: 5%;">
                Date
                </td>
                <td style="width: 10%;">
                Subject
                </td>
                <td style="width: 10%;">
                    Message
                </td>
                <td style="width: 10%;">
                    For Department
                </td>
               <td style="width: 10%;">
                    For Staff
                </td>
                <td>Edit</td>
                 <td>Delete</td>
              </tr>
        </thead>
        <tbody>
        </tbody>
    </table>

   
     <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>

<%--======================================================HTML Ends==================================================================================================--%>
</asp:Content>

