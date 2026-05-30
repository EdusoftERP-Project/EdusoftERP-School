<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="RefNo.aspx.cs" Inherits="Entry_RefNo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <style>
.ui-moti-titlebar{background-color:#c2c2c2;}
.ui-moti .ui-moti-titlebar-close
{
  background-image: url(https://cdnjs.cloudflare.com/ajax/libs/aui/6.0.1/aui/css/icons/aui-icon-close.png);
  z-index:999999;
}
    .data-table
    {
        font-family: Book Antiqua;
    }
        
    .table table-condensed
    {
        font-family: Book Antiqua;
    }
</style>
 <script type="text/javascript" language="javascript">


     $(document).ready(function () {
         $('#wait').hide();
         fngetbatchcode("1");
         $("#txtattendence_").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

         $('#ddlbatch').bind('change', function () {
             fngetStandard($('#ddlbatch option:selected').text());
         });

         $('#ddlclass').bind("change", function () {
             if ($(this).val() != "0") {
                 fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
             }
         });
         $('#ddlbatch').focus();
     });

     function getdetails() {
         $('#wait').show();
         debugger;
         deleteRow('autocompleteTable');
         $.ajax({
             type: "POST",
             url: "RefNo.aspx/getstudent",
             data: "{batch: '" + $('#ddlbatch option:selected').text() + "', standard: '" + $('#ddlclass option:selected').text() + "', division:'" + $('#ddldivision option:selected').text() + "',studentcode:'" + $('#txtstudentcode')[0].value + "', isupdate:'" + $('input[name="radioname"]:checked').val() + "'}",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 if (msg.d.length > 0) {
                     deleteRow('autocompleteTable');
                     addTableRowDetails('#autocompleteTable', msg);
                     $("div#moti").dialog({
                         autoOpen: true
                     });
                     $('#wait').hide();
                 }
                 else {
                     jAlert('No data found ', 'Information Message', function (r) {
                         $('#wait').hide();
                     });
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
                 var $table = $(this);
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
                             tds += "<td style='width:5%;' align='center'>";
                             tds += count;
                             tds += "</td>";
                             break;
                         case 1:
                             tds += "<td style='width:15%;' align='left' >";
                             tds += msg.d[z].Name;
                             tds += "</td>";
                             break;
                         case 2:
                             tds += "<td style='width:10%;' align='left' >";
                             tds += msg.d[z].StudentCode;
                             tds += "</td>";
                             break;
                         case 3:
                             tds += "<td style='width:5%;' align='center' >";
                             tds += msg.d[z].Status;
                             tds += "</td>";
                             break;
                         case 4:
                             tds += "<td style='width:5%;' align='center' >";
                             tds += msg.d[z].RollNumber;
                             tds += "</td>";
                             break;
                         //                         case 4: 
                         //                             tds += "<td style='width:5%;' align='center' >"; 
                         //                             tds += msg.d[z].GRNumber; 
                         //                             tds += "</td>"; 
                         //                             break; 


                         case 5:
                             tds += "<td style='width:10%;' align='center' >";
                             //							
                             //tds += "<input name='grnumer' id='txtattendence_" + msg.d[z].RollNumber + "_" + msg.d[z].StudentCode + "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' style='width:140px;'   value='" + msg.d[z].Date + "' maxlength='16' /></td>";
                             tds += "<input name='grnumer' id='txtattendence_" + msg.d[z].RollNumber + "_" + msg.d[z].StudentCode + "' type='text'   class='form-control input-sm' style='width:140px;'  maxlength='16' value='" + msg.d[z].Date + "' /></td>";
                             // $("#txtattendence_").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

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
             keypress(textbox);
             fnkeydown(textbox);
         });
     }
     function keypress(control) {
         $(control).bind('keydown', function (e) {
             var key = e.which;
             if (key != 13) {
                 if 
				    (
                     (key >= 48 && key <= 57) || (key >= 96 && key <= 105) ||
                     (key == 8) || (key == 9) || (key == 12) || (key == 27) ||
                     (key == 37) || (key == 39) || (key == 46)) {
                     return true;
                 }
                 else {
                     return false;
                 }
             }
         });
     }
     function fnkeydown(control) {
         $(control).bind('keydown', function (e) {
             var key = e.which;

             if (key == 13) {
                 var splitValue = control.id.split('_');
                 if (control.value != "") {
                     fninsertmarks(splitValue[1], splitValue[2], control.value, control);
                 }
             }
         });
     }
     function fninsertdate1() {
         debugger;
         var table = document.getElementById('autocompleteTable');
         var count = table.rows.length;
         var counter = 1;
         if ($('#ddlbatch option:selected').val() == "0") {
             jAlert('Please select Section', 'Information Message', function (r) {
                 $('#txtbatchCode').focus();
             });
         }
         var result;
         var rows = $('#autocompleteTable tr:gt(0)');
         rows.each(function (index) {
             debugger;
             var admissiondate = "";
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
                         var ListDetails = [$('#ddlbatch option:selected').text(),
                                               $('#ddlclass option:selected').text(),
                                               $('#ddldivision option:selected').text(),
                                               admissiondate,
								               splitValue[1],
								               splitValue[2],

								               ,
                                              $('#txtstudentcode')[0].value

										];

                         $('#btnSave').prop('disabled', 'disabled');

                         var jsonText = JSON.stringify({ ilist: ListDetails });
                         $('#wait').show();
                         $.ajax
						({
						    type: "POST",
						    data: jsonText,
						    url: "RefNo.aspx/InsertupdateMarkDetails",
						    contentType: "application/json; charset=utf-8",
						    dataType: "json",
                            success: function (msg) {
                                counter++;
						        if (msg.d != "") {
						            if (msg.d != "Error") {
                                        if (msg.d != "null" && msg.d != null) {
                                            if (msg.d == "1" && counter == count) {
						                        jAlert('RFID Details Submitted', 'Information Message', function (r) {
						                            location.reload();
						                        });
						                    }

						                }
						            }
						        }
						    },
						    error: function (msg) {
						        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
						            //					   $(control).focus();
						        });
						        return;
						    }
						});
                     }
                 }
             });
         });
     }
     function fninsertdate() {
         var studentList = [];
         $("#autocompleteTable tr:gt(0)").each(function () {
             var row = $(this);
             var txtRefNo = row.find("input[name='grnumer']");
             var refNo = $.trim(txtRefNo.val());
             if (refNo == "") {
                 return true;
             }
             var splitValue =txtRefNo.attr("id").split('_');
             studentList.push({StudentCode: splitValue[2],RefNo: refNo});
         });
         if (studentList.length == 0) {
             jAlert('Please Enter RFID Number');
             return;
         }
         $('#wait').show();
         $.ajax({
             type: "POST",
             url: "RefNo.aspx/InsertupdateMarkDetails",
             data: JSON.stringify({studentList: studentList}),
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 $('#wait').hide();
                 if (msg.d == "1") {
                     jAlert('RFID Details Submitted','Information Message',function () { getdetails(); });
                 }
                 else {jAlert(msg.d);}
             },
             error: function () {
                 $('#wait').hide();
                 jAlert('Technical Error');
             }
         });
     }

     function rdoclick(ratio) {
         if (ratio == "1") {
             $('#ddldivision').val("0");
             $('#ddlbatch').val("0");
             $('#ddlclass').val("0");
             //                $('#txtstudentcode')[0].value = "";
             deleteRow('autocompleteTable');
             window.location.reload();
         }
         else {
             $('#ddldivision').val("0");
             $('#ddlbatch').val("0");
             $('#ddlclass').val("0");
             //                $('#txtstudentcode')[0].value = "";
             deleteRow('autocompleteTable');
            // getdetails();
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
<%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
Entries >> Rfid Number Entry
</span>--%>
<div class="header" style="background-color: #D6E5F5; color: #050D14;">
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<input id="Radio1" type="radio" checked="checked" value="1" name="radioname" onclick="rdoclick(this);" />&nbsp;&nbsp;ADD&nbsp;&nbsp;&nbsp;
<input id="Radio2" type="radio" name="radioname" value="2" onclick="rdoclick(this);" />&nbsp;&nbsp;UPDATE&nbsp;&nbsp;&nbsp;
</div>
<div class="form">
<table class="data-table" style="width: 100%;" id="table2">
            <tbody><tr>
                <td class="Label" align="right" style="width: 35%;">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 15%;">
                    <select id="ddlbatch" style="width: 150px;">
                        <option value="1" selected="selected">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" style="width: 15%; display:none;">
                </td>

                <td class="Label" align="right" style="width: 15%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                    <select id="ddlclass" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>

            <tr>
                <td class="Label" align="right">
                    Division&nbsp;&nbsp;
                </td>
                <td class="Label" align="left">
                    <select id="ddldivision" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>

                <td class="Label" align="right" style="width: 15px;">
                    FOR STUDENT&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                    <input id="txtstudentcode" style="width:148px;" value="YYY" 
        class="form-control input-sm" />
                </td>
            </tr>

             <tr>
                <td align="center" colspan="6">
              <%--      <input id="Button1" type="button"class="btn-primary" value="Submit" onclick="getdetails();"/>
<input id="Button2" type="button"" class="btn-danger" value="Clear" onclick="rdoclick(1);"/>
<input id="Button3" type="button" value="Exit" onclick="window.location='../Home/HomeDashboard'" style=" background-color:lightgrey; color:Black"/>--%>
                    <input class="button" id="btnsubmit" value="Get Students" type="button" onclick="getdetails();" />
 <input class="button" id="btnclear" value="Refresh" type="button" onclick="location.reload();" />
 <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
<input id="Button4" type="button"class="btn-success" value="Save" onclick="fninsertdate();" />
                </td>
            </tr>

            </tbody>
       </table>


<table align="center" class="table table-condensed table-bordered data-table" style="width: 90%;" id="autocompleteTable">
<tr>
<td style="width:5%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="center">
Sr No.
</td>
<td style="width:15%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="left">
 Student Name
</td>
<td style="width:10%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="left">
 Student Code
</td>
<td style="width:5%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="center">
Standard/Divsion
</td>
<td style="width:5%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="center">
Roll No
</td>
<%--<td style="width:5%;color:#2A11CB ;" align="center">
GR No
</td>--%>
<td style="width:10%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="center">
RFID No
</td>
</tr>
</table>
</div>
 <div align="center" id="wait" style="display: none;">
        <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>
     <div id="moti" title="Note" class="moti"  style="display:none";>
	<p>It is very important to press <samp style="color:red"> ENTER BUTTON </samp> when you write <samp style="color:red">RFID No in textbox</samp></p>
	</div>
</asp:Content>

