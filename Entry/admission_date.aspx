<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="admission_date.aspx.cs" Inherits="Entry_admission_date" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script type="text/javascript" language="javascript">
     $(document).ready(function () {
         $('#wait').hide();
         fngetbatchcode("3");
         //$("#txtattendence").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
         $('#btnsave').prop('disabled', 'disabled');
         $('#ddlbatch').bind('change', function () {
             fngetStandard($('#ddlbatch option:selected').text());
         });

         $('#ddlclass').bind("change", function () {
             if ($(this).val() != "0") {
                 fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
             }
         });
         $('#ddlbatch').focus();
         $("#txtattendence_").keypress(function () {
             debugger;
             if ($(this).val().length == 2) {
                 $(this).val($(this).val() + "/");
             } else if ($(this).val().length == 5) {
                 $(this).val($(this).val() + "/");
             }
             else if ($(this).val().length === 10) { return false; }
         });
     });

     function getdetails() {
         $('#wait').show();
         deleteRow('autocompleteTable');
         debugger;
         $.ajax({
             type: "post",
             url: "admission_date.aspx/getstudent",
             data: "{batch: '" + $('#ddlbatch option:selected').text() + "', standard: '" + $('#ddlclass option:selected').text() + "', division:'" + $('#ddldivision option:selected').text() + "',studentcode:'" + $('#txtstudentcode')[0].value + "', isupdate:'" + $('input[name="radioname"]:checked').val() + "'}",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 if (msg.d.length > 0) {
                     //deleteRow('autocompleteTable');
                     addTableRowDetails('#autocompleteTable', msg);
                     $('#btnsave').prop('disabled', null);
                     //$('#btnsubmit').prop('disabled', 'disabled');
                     $('#wait').hide();
                 }
                 else {
                     jAlert('Record is not there.', 'Information Message', function (r) {
                         $('#btnsubmit').prop('disabled', null); $('#wait').hide();
                     }); $('#wait').hide();
                 }

             },
             error: function () {
             }
         });
     }

     function addTableRowDetails(jQtable, msg) {
         debugger;
         var table = document.getElementById(jQtable.replace('#', ''));
         jQtable = $(jQtable);
         //            var Access = '<%= Session["Access"] %>';
         for (var z = 0; z < msg.d.length; z++) {
             var count = table.rows.length;
             jQtable.each(function () {
                 debugger;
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
                             tds += "<td style='width:5%;' align='center'>";
                             tds += count;
                             tds += "</td>";
                             break;
                         case 1:
                             tds += "<td style='width:20%;' align='left' >";
                             tds += msg.d[z].Name;
                             tds += "</td>";
                             break;
                         case 2:
                             tds += "<td style='width:5%;' align='center' >";
                             tds += msg.d[z].Status;
                             tds += "</td>";
                             break;
                         case 3:
                             tds += "<td style='width:5%;' align='center' >";
                             tds += msg.d[z].RollNumber;
                             tds += "</td>";
                             break;
                         //                         case 4: 
                         //                             tds += "<td style='width:5%;' align='center' >"; 
                         //                             tds += msg.d[z].GRNumber; 
                         //                             tds += "</td>"; 
                         //                             break; 
                         case 4:
                             tds += "<td style='width:8%;' align='center' >";
                             //							
                             tds += "<input name='grnumer' id='txtattendence_" + msg.d[z].RollNumber + "_" + msg.d[z].StudentCode + "' type='text' autocomplete='off' onkeypress='return trimTextBoxAru(this);' class='form-control input-sm' style='width:140px;' placeholder='dd/mm/yyyy'  value='" + msg.d[z].Date + "'/></td>";
                             //$("#txtattendence_").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
                             tds += "</td>";
                             break;
                         case 5:
                             tds += "<td style='width:5%;' align='center' >";                             					
                             tds += "<input name='grnumer1' id='txtattendence1_" + msg.d[z].RollNumber + "_" + msg.d[z].StudentCode + "' type='text' autocomplete='off' onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText form-control input-sm' style='width:auto;'  value='" + msg.d[z].admissionstd + "'/></td>";
                             tds += "</td>";
                             break;
                     }
                 }
                 tds += '</tr>';
                 if ($('tbody', this).length > 0)
                     $('tbody', this).append(tds);
                 else
                     $(this).append(tds);
             });

         }
         $('#autocompleteTable input:text').each(function (index) {
             var textbox = $(this)[0];
             if (textbox != null) {
                 //keypress(textbox);
                 //trimTextBox(textbox);
             }
         });
     }
     function validateDate(FromDate, FieldName) {
         if (FromDate != "" && FromDate != "dd/mm/yyyy") {
             var filter = new RegExp("(0[123456789]|10|11|12|13|14|15|16|17|18|19|20|21|22|23|24|25|26|27|28|29|30|31)([/])(0[123456789]|10|11|12)([/])([1-2][0-9][0-9][0-9])");
             if (filter.test(FromDate)) {
                 return true;
             }
             else {
                 jAlert('Please enter valid date', 'Information Message', function (r) {
                     $(FieldName)[0].value = "";
                     $(FieldName).mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
                     $(FieldName).focus();
                 });
                 return false;
             }
         }
     }
     function trimTextBoxAru(FieldName) {
         debugger;
         //if ($(FieldName)[0].id.indexOf('txtattendence') != -1) {
         //    $(FieldName).mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
         //    $(FieldName).click(function () {
         //        return validateDate($(FieldName)[0].value, FieldName);
         //    });
         //    $(FieldName).blur(function () {
         //        return validateDate($(FieldName)[0].value, FieldName);
         //    });
         //}           
         if ($(FieldName)[0].id.indexOf('txtattendence') != -1) {
             if ($(FieldName)[0].value.trim().length == 2) {                
                     $(FieldName).val($(FieldName).val() + '/');                 
             } else if ($(FieldName)[0].value.trim().length == 5) {
                 $(FieldName).val($(FieldName).val() + '/');
             }
             else if ($(FieldName)[0].value.trim().length === 10) { return false; }
             //});
         }
     }
     function fninsertdate() {

         debugger;

         var studentList = [];
         $("#autocompleteTable tr:gt(0)").each(function () {
             var row = $(this);
             var txtDate = row.find("input[name='grnumer']");
             var txtStd = row.find("input[name='grnumer1']");
             var admissiondate = $.trim(txtDate.val());
             var admissionstd = $.trim(txtStd.val());
             if (admissiondate == "" && admissionstd == "") {
                 return true;
             }
             var textboxId = txtDate.attr("id");
             if (textboxId == undefined || textboxId == "") {
                 return true;
             }
             var splitValue = textboxId.split('_');
             var rollNo = splitValue[1];
             var studentCode = splitValue[2];
             studentList.push({AdmissionDate: admissiondate,AdmissionStd: admissionstd, RollNo: rollNo, StudentCode: studentCode });
         });

         if (studentList.length == 0)
         {
             jAlert('Please Enter Atleast One Record','Information Message');
             return;
         }
         $('#wait').show();
         $('#btnsave').prop('disabled', true);
         $.ajax({
             type: "POST",
             url: "admission_date.aspx/InsertupdateMarkDetails",
             data: JSON.stringify({studentList: studentList}),
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 $('#wait').hide();
                 $('#btnsave').prop('disabled', false);
                 if (msg.d == "1") {
                     jAlert('Successfully Submitted', 'Information Message', function () {
                         getdetails();
                     });
                 }
                 else {jAlert(msg.d, 'Error Message');
                 }
             },
             error: function (xhr, status, error) {
                 $('#wait').hide();
                 $('#btnsave').prop('disabled', false);
                 jAlert('Technical Error : ' + error, 'Error Message');
             }

         });

     }     
     function fninsertdate1() {
         debugger;
         var table = document.getElementById('autocompleteTable');

         var count = table.rows.length;
         var counter = 1;
         if ($('#ddlbatch option:selected').val() == "0") {
             jAlert('Please select batch', 'Information Message', function (r) {
                 $('#txtbatchCode').focus();
             });
         }
         var result;
         var rows = $('#autocompleteTable tr:gt(0)');
         $('#wait').show();
         rows.each(function (index) {
             debugger;
             var admissiondate = "";
             var admissionstd = "";
             $(this).children("td").each(function () {
                 debugger;
                 if (this.childNodes.length > 0) {
                     if (this.childNodes[0].type == "text") {
                         debugger;
                         if (this.childNodes[0].name == "grnumer") {
                             admissiondate = this.childNodes[0].value;
                             var splitValue = this.childNodes[0].id.split('_');
                             if (admissiondate == "") {
                                 debugger;
                                 jAlert('PLEASE ENTER  ADMISSION DATE:', 'Information Message', function (r) {
                                     this.childNodes[0].focus();
                                 });
                                 return;
                             }
                         }
                         if (this.childNodes[0].name == "grnumer1") {
                             debugger;
                             admissionstd = this.childNodes[0].value;
                             var splitValue = this.childNodes[0].id.split('_');
                             if (admissionstd == "") {
                                 debugger;
                                 jAlert('PLEASE ENTER  ADMISSION STANDARD:', 'Information Message', function (r) {
                                     this.childNodes[0].focus();
                                 });
                                 return;
                             }
                         }
                         var ListDetails = [$('#ddlbatch option:selected').text(),
                                               $('#ddlclass option:selected').text(),
                                               $('#ddldivision option:selected').text(),
                                               admissiondate,
								               splitValue[1],
								               splitValue[2],

								               ,
                             $('#txtstudentcode')[0].value, admissionstd

										];

                         $('#btnSave').prop('disabled', 'disabled');
                         var jsonText = JSON.stringify({ ilist: ListDetails });
                         $.ajax
						({
						    type: "POST",
						    data: jsonText,
						    url: "admission_date.aspx/InsertupdateMarkDetails",
						    contentType: "application/json; charset=utf-8",
						    dataType: "json",
						    success: function (msg) {
                                debugger; counter++;
						        if (msg.d != "") {
						            if (msg.d != "Error") {
                                        if (msg.d != "null" && msg.d != null) {
                                            if (msg.d == "1" && counter == count) {
                                                jAlert('Successfully Submitted', 'Information Message', function (r) {
                                                    $('#wait').hide();
                                                    window.location.reload();
                                                    });
						                    }                                            
						                }
                                    }
                                } 
						    },
						    error: function (msg) {
                                jAlert('Successfully Submitted', 'Information Message', function (r) {
                                    $('#wait').hide(); window.location.reload();
                                }); 
						        return;
						    }
						});
                     }
                 }
             });
         });
     }

     function rdoclick(ratio) {
         if (ratio == "1") {
             $('#ddldivision').val("0");
             $('#ddlbatch').val("0");
             $('#ddlclass').val("0");
             //                $('#txtstudentcode')[0].value = "";
             deleteRow('autocompleteTable');
         }
         else {
             $('#ddldivision').val("0");
             $('#ddlbatch').val("0");
             $('#ddlclass').val("0");
             //                $('#txtstudentcode')[0].value = "";
             deleteRow('autocompleteTable');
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

 </script>
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
           Entries >> <B>Update Admission Date & Standard For LC </B> </span>--%>
    <div class="header" style=" color: #050D14; display:none;">
    <label id="Radio1">
        <input id="Radio1" type="radio" checked="checked" value="1" name="radioname" onclick="rdoclick(this);" />&nbsp;&nbsp;Addition</label>&nbsp;&nbsp;&nbsp;
        <label id="Radio2">
        <input id="Radio2" type="radio" name="radioname" value="2" onclick="rdoclick(this);" />&nbsp;&nbsp;Updation</label>&nbsp;&nbsp;&nbsp;
    </div>
    <div class="form">
        <table class="data-table" style="width: 100%;" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 32%;">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 18%">
                    <select id="ddlbatch" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>

                <td class="Label" align="right" style="width: 10%;">
                    Standard &nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select id="ddlclass" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>


            </tr>

            <tr>
                <td class="Label" align="right" style="width: 32%;">
                    Division &nbsp;&nbsp;
                </td>
                <td style="width: 18%">
                    <select id="ddldivision" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                                <td class="Label" align="right" style="width: 10%;">
                    Student Code &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtstudentcode" style="width: 148px;" value="YYY" class="form-control input-sm" />
                </td>

            </tr>

            <tr>
                <td colspan="4" align="center">
                  <%--  <input id="btnsubmit"class="btn btn-primary" type="button" value="Submit" onclick="getdetails();" />
                    <input id="btnclear"class="btn btn-danger" style="background-color:red" type="button" value="Clear" onclick="rdoclick(1);" />
                    <input id="btnexit" class="btn btn-primary" type="button" style="background-color:lightgrey; height: 24px;" value="Exit" 
                        onclick="window.location='../Home/HomeDashboard'" />
                    <input id="btnsave"class="btn btn-success" type="button" value="Save" onclick="fninsertdate();" />
--%>
                     <input id="btnsubmit" type="button" class="btn-primary"value="Submit" onclick="getdetails();"   />
                    <input id="btnclear" type="button" value="Refresh" onclick="window.location='../Entry/admission_date.aspx'" />
                    <input id="btnexit" type="button" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
                    <input id="btnsave" type="button"class="btn-success" value="Save" onclick="fninsertdate();" />
                </td>
            </tr>
        </table>
        <table align="center" class="table table-condensed table-bordered data-table" style="width:80%;" id="autocompleteTable">
            <tr>
                <td style="width: 5%;color:#2A11CB ; font-weight:bold;" align="center">
                    Sr No.
                </td>
                <td style="width: 20%;color:#2A11CB ; font-weight:bold;" align="center">
                    Student Name
                </td>
                <td style="width: 5%;color:#2A11CB ; font-weight:bold;" align="center">
                    Standard/Division
                </td>
                <td style="width: 5%;color:#2A11CB ; font-weight:bold;" align="center">
                    Roll No
                </td>
               
                <td style="width: 8%;color:#2A11CB ; font-weight:bold;" align="center">
                    Admission Date
                </td>
                 <td style="width: 10%; font-weight:bold; color:Blue;" align="center">
                    Admission Standard
                </td>
            </tr>
        </table>
    </div>
       <div align="center" id="wait" style="display: none;">     
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>
</asp:Content>




