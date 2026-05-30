<%@ Page Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="ExperianceCertificate.aspx.cs" Inherits="Document_ExperianceCertificate" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

     <script type="text/javascript" language="javascript">
         $(document).ready(function () {
             $('#txtlastdate').mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
             $('#txtname').bind('keyup', function (e) {

                 if ($('#txtname')[0].value != "") {
                     if ($('#txtname')[0].value.length >= 1) {
                         fngetTeacher($('#txtname')[0].value);
                     }
                 }
             });
             $("#txtacadmicyear1").mask("99/99/9999", { placeholder: 'DD/MM/YYYY' });
           
             $('#txtlecturerof').bind('keyup', function (e) {
                 if ($('#txtlecturerof')[0].value.length > 0) {
                     if ($('#txtlecturerof')[0].value != "") {
                         fngetsubject($('#txtlecturerof')[0].value);
                     }
                 }
             });
//          


         

             $('#txtname').focus();
         });
         function calyear() {
//             var startDate = '2000';
//             if ($('#txtacadmicyear1')[0].value == "" || $('#txtacadmicyear1')[0].value < startDate) {
//                 jAlert('Select proper year', 'Information Message', function (r) {
//                 });
//             }
//             if ($('#txtacadmicyear2')[0].value == "" || $('#txtacadmicyear2')[0].value <= $('#txtacadmicyear1')[0].value) {
//                 jAlert('Select proper year', 'Information Message', function (r) {
//                     $('#txtacadmicyear2')[0].value = "";
//                     $('#txtacadmicyear1').focus();
//                 });
//             }
         }
         function GetAcadmicyear() {
             $.ajax({
                 type: "POST",
                 url: "ExperianceCertificate.aspx/GetAcademic",
                 data: "{}",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     if (msg.d != "") {
                         if (msg.d.length > 0) {
                             var academic = msg.d[0].Acadmicyear;
                             var res = academic.replace("-", " ");
                             var res1 = res.split(" ", 4);
                             for (var i = 0; i < res1.length; i++) {
                                 if (i == "0")
                                     $("#txtacadmicyear1")[0].value = res1[i];
                                 if (i == "1")
                                     $("#txtacadmicyear2")[0].value = res1[i];
                             }
                         }
                     }
                     else {
                         jAlert('Record not found', 'Information Message', function (r) {
                         });
                         return;
                     }
                 },
                 error: function (msg) {
                     jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                     });
                     return;
                 }
             });
         }
         function fngetsubject(control) {
             if (control != "") {
                 $.ajax({
                     type: "POST",
                     url: "ExperianceCertificate.aspx/GetSubject",
                     data: "{subject:'" + control + "', Teacherid:'" + $('#hiddencode')[0].value + "', batch : '" + $('#ddlcollege option:selected').text() + "'}",
                     contentType: "application/json; charset=utf-8",
                     dataType: "json",
                     success: function (msg) {
                         debugger;
                         $('#txtlecturerof').autocomplete
				    ({
				        source: msg.d,
				        select: function (event, ui) {
				            var loc_array = ui.item.value.split('|');

				            $('#txtlecturerof')[0].value = LTrim(RTrim(loc_array[1]));
				            $('#hiddenCourse')[0].value = LTrim(RTrim(loc_array[0]));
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
         function fngetTeacher(control) {
             debugger;
             if (control != "") {
                 $.ajax({
                     type: "POST",
                     url: "ExperianceCertificate.aspx/GetProfessorName",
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
				            $('#ddlcollege')[0].value = LTrim(RTrim(loc_array[1]));
				            $('#txtlecturerof')[0].value = LTrim(RTrim(loc_array[2]));
				            $('#txtacadmicyear1')[0].value = LTrim(RTrim(loc_array[3]));
				            $('#ddlcollege').attr("disabled", "diasbled");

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
         function fngetbatch() {
             $.ajax({
                 type: "POST",
                 url: "ExperianceCertificate.aspx/GetStandard",
                 data: "{}",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     if (msg.d.length > 0 || msg.d[0] != "") {
                         $('#ddlcollege').children('option').remove();
                         $("#ddlcollege").append('<option value="0">----Select----</option>');
                         for (var i = 0; i < msg.d.length; i++) {
                             $("#ddlcollege").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                         }
                     }
                 },
                 error: function (msg) {
                     jAlert('Error Description:' + msg.d, 'Error Message', function (r) {

                     });
                     return;
                 }
             });

         }
         function fnCreateFile() {
             debugger;         
             $('#btndownload').attr('disabled', 'disabled');
             $('#Button3').attr('disabled', 'disabled');
             $.ajax({
                 type: "POST",
                 url: "ExperianceCertificate.aspx/CreateFile",
                 data: "{date:'" + $('#txtacadmicyear1')[0].value + "',Prefix:'" + $('#ddlprefix option:selected').text() + "',Name:'" + $('#txtname')[0].value + "',Teacherid:" + $('#ddlcollege')[0].value + ",lecture:'" + $('#txtlecturerof')[0].value + "',lastdate:'" + $('#txtlastdate')[0].value + "'}",
                 contentType: "application/json;charset=utf-8",
                 dataType: "json",
                 success: function (msg) {                     
                     document.body.style.cursor = "default";
                     if (msg != null) {
                         if (msg.d != null && msg.d != "") {
                             if (msg.d == "Success") {
                                 jAlert('Generated File Successfully.', 'Information Message', function (r) {
                                     getExcelFile(0);
                                     $('#btndownload').prop('disabled', null);
                                     $('#Button3').attr('disabled', 'disabled');
                                     $('#btndownload').focus();
                                 });
                             }
                             else {
                                 jAlert('Not Generated while file.', 'Information Message', function (r) {
                                     $('#btnsubmit').prop('disabled', null);
                                     $('#btnsubmit').focus();
                                 });
                             }
                         }
                     }
                     if (msg.d == "50") {
                         jAlert('Record is Already Exist', 'Information Message', function (r) {
                          }
                     );
                     }
                 },
                 error: function (msg) {
                     jAlert('something went wrong please try again after sometime', 'Alert!', function (r) {
                         $('#btnsubmit').focus();
                     });
                     document.body.style.cursor = "default";
                     $('#btndownload').attr('disabled', 'disabled');
                 }
             });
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
             var content = "<form id='frmFile' method='post' enctype='application/data' action='DownloadFileHandler.ashx?FileName=Experiancecertificate.doc'><input type='text' id='fileId' name='fileId' /><input type='text' id='docName' name='docName' /></form>";
             frameWindow.document.open();
             frameWindow.document.write(content);
             frameWindow.document.close();
         }
         function ClearForm() {
             $('#btndownload').attr('disabled', 'disabled');
             $('#Button3').attr('disabled', null);
             $('#txtname')[0].value = "";
             $('#txtlecturerof')[0].value = "";
             $('#txtname').focus();
         }



         function OnRadioClick(control) {
             debugger;
             if (control.value == 2) {
                 $('#table2').hide();
                 $('#autocompleteTable').show();
                 //                 GetExistingdetails("0");
                 update("0");
                 //$('#btnsubmit')[0].value = "Update";

             }
             else {
                 $('#table2').show();
                 $('#autocompleteTable').hide();
                 $('#ddlcategory').focus();
             }
         }


         function addTableRow(jQtable, msg) {
             debugger;
             var table = document.getElementById(jQtable.replace('#', ''));
             jQtable = $(jQtable);
             for (var z = 0; z < msg.d.length; z++) {
                 var count = table.rows.length;
                 jQtable.each(function () {
                     var $table = $(this);
                     var n = $('tr:last td', this).length - 1;
                     var tds;
                     if (((count) % 2) === 0)
                         tds = "<tr class='odd'>";
                     else
                         tds = "<tr class='even'>";
                     for (var i = 0; i <= n; i++) {
                         switch (i) {
                             case 0:
                                 tds += "<td style='width:5%;'align='center'>";
                                 tds += count;
                                 tds += "</td>";                                 
                                 break;
                             case 1:                                 
                                 tds += "<td style='width:5%;'align='center'>";
                                 tds += msg.d[z].strClass;
                                 tds += "</td>";
                                 break;
                             case 2:
                                 tds += "<td style='width:20%;'align='left' >";
                                 tds += msg.d[z].Name;
                                 tds += "</td>";
                                 break;
                             case 3:                                
                                 tds += "<td style='width:10%;'align='left' >";
                                 tds += msg.d[z].LeaveReason;
                                 tds += "</td>";
                                 break;
                             case 4:
                                 tds += "<td style='width:20%;'align='left' >";
                                 tds += msg.d[z].ContactNo;
                                 tds += "</td>";
                                 break;
                             case 5:
                                 tds += "<td style='width:20%;'align='left' >";
                                 tds += msg.d[z].page;
                                 tds += "</td>";
                                 break;
                             case 6:
                                 tds += "<td style='width:5%;' align='center'>";
                                 debugger;
                                 var Access = '<%= Session["Access"] %>';
                                 // if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m")
                                 tds += "<a href='#' onclick='GetExistingdetails(" + msg.d[z].ID + ")' class='btn btn-info btn-xs'><b>Edit</b>"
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



         function GetExistingdetails(srid) {
             debugger;
             deleteRow('autocompleteTable');
             $.ajax({
                 type: "POST",
                 url: "ExperianceCertificate.aspx/GetExistingDetails",
                 data: "{srd:'" + srid + "'}",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     debugger;
                     if (msg.d.length > 0) {
                         if (srid == "0") {
                             deleteRow('#autocompleteTable');
                             $('#autocompleteTable').show();
                             addTableRow('#autocompleteTable', msg);
                             $('#autocompleteTable').show();
                             $('#table2').hide();
                         }
                         else {
                             debugger;
                             deleteRow('autocompleteTable');
                             $('#table2').show();
                             $('#autocompleteTable').hide();
                             AssignvalueTextBoxes(msg.d[0]);
                         }
                     }
                     else {
                         jAlert('Record not found', 'Information Message', function (r) {
                         });
                     }
                 },
                 error: function (msg) {
                     jAlert('Error Description:', 'Error Message', function (r) {

                     });
                     return;
                 }
             });
         }


//         function GetExistingdetails(srid) {
//             debugger;

//             $.ajax({
//                type: "POST",
//                url: "ExperianceCertificate.aspx/GetExistingDetails",
//                data: "{srd:'" + srid + "'}",
//                contentType: "application/json; charset=utf-8",
//                dataType: "json",
//                success: function (msg) {
//                    if (msg.d.length > 0) {
//                        if (code == "0") {
//                            deleteRow('autocompleteTable');
//                            $('#autocompleteTable').show();
//                            addTableRow('#autocompleteTable', msg);
//                            $('#autocompleteTable').show();
//                            $('#table2').hide();
//                        }
//                        else {
//                            debugger;
//                            deleteRow('autocompleteTable');
//                            $('#table2').show();
//                            $('#autocompleteTable').hide();
//                            AssignvalueTextBoxes(msg.d[0]);
//                        }
//                    }
//                    else {
//                        jAlert('Record not found', 'Information Message', function (r) {
//                        });
//                    }
//                },
//                error: function () {
//                    jAlert('Loading Error', 'Error Message', function (r) { });
//                }
//            });
//         }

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

         function AssignvalueTextBoxes(item) {
           //  $('#hidden1')[0].value = item.ID;
             $('#txtname')[0].value = item.Name;
             $('#ddlcollege')[0].value = item.ContactNo;
             $('#txtlecturerof')[0].value = item.page;
             $('#ddlcollege').attr("disabled","diasbled");
//             $('#txtreason')[0].value = item.LeaveReason;
             $('#txtacadmicyear1')[0].value = item.Date;
             $('#txtlastdate')[0].value = item.LCDate;
//             $('#txtapprovedby')[0].value = item.BankName;

         }

         function update(srid) {
             debugger;
            // deleteRow('#autocompleteTable');
             $.ajax
            ({
                type: "POST",
                url: "ExperianceCertificate.aspx/updaterecords",
                data: "{srd:'" + srid + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;

                    if (msg.d.length > 0) {



                        if (srid == "0") {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').show();
                            addTableRow('#autocompleteTable', msg);
                            $('#autocompleteTable').show();
                        }
                        else {
                            deleteRow('autocompleteTable');
                            $('#autocompleteTable').hide();
                            AssignvalueTextBoxes(msg.d[0]);
                        }
                    }
                    else {
                        jAlert('Records Not Found', 'Information Message', function (r) {
                            $('#txtdesignation').focus();
                        }
                        );
                    }
                },
                error: function (msg) {
                    jAlert('Records Not Found', 'Information Message', function (r) {
                        $('#txtdesignation').focus();
                    }
                        );

                }
            });
         }

                                     
     </script>
    <input type="hidden" enableviewstate="true" id="hiddencode" />
    <input type="hidden" enableviewstate="true" id="hiddenCourse" />
   <%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
                HR >> Experience Certificate </span>--%>
    <div class="header" style="background-color:#060613;color:FloralWhite; display:none;">
    </div>

      <div class="header" style="color: FloralWhite;padding-left:0px;"><center>
        <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" name="radiobutton"
            onclick="OnRadioClick(this);" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio"
                value="2" id="rbtexisting" class="inputRadio" name="radiobutton" onclick="OnRadioClick(this);" />&nbsp;&nbsp;UPDATE</center>
    </div>
    <div class="form">
        <table class="data-table" style="width: 100%;" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 30%; height: 37px;">
                    Canceled On&nbsp;&nbsp;
                </td>
                <td style="height: 37px">
                    <input id="txtacadmicyear1" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control"
                        style="width: 149px;" maxlength="4" disabled="disabled"/>
                  
                    
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Staff Name&nbsp;&nbsp;
                </td>
                <td colspan="2">
                    <select id="ddlprefix" style="width: 50px;height:26px;display:none;">
                        <option value="1">Mr.</option>
                        <option value="2">Ms.</option>
                        <option value="3">Mrs.</option>
                    </select><input id="txtname" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control"
                        style="width: 39%;" maxlength="25" />
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Staff ID&nbsp;&nbsp;
                </td>
               <%-- <td colspan="2">
                    <select id="ddlcollege" style="width: 130px;">
                        <option value="0">Select</option>
                    </select>
                </td>--%>
                <td>
                    <input id="ddlcollege" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control"
                        style="width: 21%;" disabled="disabled"/>
                </td>

            </tr>
            <tr>
                <td class="Label" align="right" style="width: 20%;">
                    Designation&nbsp;&nbsp;
                </td>
                <td style="width: 80%;">
                    <input id="txtlecturerof" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control"
                        style="width: 30%;" disabled="disabled"/>
                </td>
            </tr>
            <tr>
            <td class="Label" align="right" style="width: 20%;">
            Last Date&nbsp;&nbsp;
            </td>
            <td>
                <input id="txtlastdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control"
                        style="width: 21%;" />
            </td>
            </tr>
            <tr>
                <td align="center" colspan="3">
                     <input class="button" id="Button3" value="Generate" type="button" onclick="fnCreateFile();" />
                    <input class="button" id="Button4" value="DownLoad File" type="button" disabled="disabled"
                        onclick="getExcelFile(0);" style="display:none;"/>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="location.href='../Home/HomPg.aspx'"/>
                </td>
            </tr>
        </table>
          <table id="autocompleteTable" class="data-table" style="width: 100%; display: none;">
        <tr>
        <td style="width:5%" align="center">
        Sr No.
        </td>
        <td style="width:5%" align="center">
        Staff ID
        </td>
        <td style="width:20%">
        Staff Name
        </td>
        <td style="width:10%">
        Designation
        </td>
        <td style="width:10%">
       Join Date
        </td>
        <td style="width:10%">
       Last Date
        </td>
        <td>
        Update
        </td>
        
        </tr>
        </table>

    </div>
</asp:Content>
