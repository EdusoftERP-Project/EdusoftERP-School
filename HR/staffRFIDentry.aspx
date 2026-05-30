<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="staffRFIDentry.aspx.cs" Inherits="HR_staffRFIDentry" %>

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
 <script type="text/javascript">
     $(document).ready(function () {
         debugger;
         $('#ddlgroup').focus();
         fngetgrop();


     });

     function fngetgrop() {

         $.ajax
             ({
                 type: "POST",
                 url: "staffRFIDentry.aspx/fngetgrop",
                 data: "{group:'" + $('#ddlgroup option:selected').text() + "'}",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     $("#ddlgroup").empty();
                     $("#ddlgroup").append("<option value='0'>YYY</option>");
                     $.each(JSON.parse(msg.d), function (index, obj) {

                         $("#ddlgroup").append("<option value='" + obj.Departmentcode + "'>" + obj.Department + "</option>");

                         $('#btnsubmit').focus();
                     });
                 },
                 error: function (msg) {
                     jAlert('Loading Error', 'Error Message', function (r) {
                         $('#ddlgroup').focus();
                     });
                     return;
                 }
             });
     }

     function fngetgropdetails() {
         debugger;
         $.ajax
             ({
                 type: "POST",
                 url: "staffRFIDentry.aspx/fngetgropdetails",
                 data: "{group:'" + $('#ddlgroup option:selected').text() + "',radio:'" + $('input[name=radiobutton]:checked').val() + "'}",
                 //                data: "{}",
                 contentType: "application/json; charset=utf-8",
                 dataType: "json",
                 success: function (msg) {
                     if (msg.d != "[]") {
                         if (msg.d != "null" && msg.d != null) {
                             if (msg.d.length > 0) {
                                 $('#autocompleteTable').show();
                                 addTableRowDetails('#autocompleteTable', msg);
                                 $("div#moti").dialog({
                                     autoOpen: true
                                 });
                                 //  AssignvalueTextBoxes(msg.d[0]);
                                 $('#ddlgroup').focus();
                                 $('#btnsubmit').prop('disabled', true);
                                 $('#btndownload').prop('disabled', false);
                             }
                             else {

                                 jAlert('No data found !', 'Information Message', function (r) {
                                 });
                             }
                         } else {

                             jAlert('No data found !', 'Information Message', function (r) {
                             });
                         }
                     }
                 },
                 error: function (msg) {
                     jAlert('Loading Error', 'Error Message', function (r) {
                         $('#btnsubmit').focus();
                     });
                     return;
                 }
             });
     }



     function AssignvalueTextBoxes(item) {
         debugger;

         $('#txtdate')[0].value = item.rfidno;
     }

     function addTableRowDetails(jQtable, msg) {
         debugger;
         deleteRow('autocompleteTable');
         var Access = '<%= Session["Access"] %>';
         var table = document.getElementById(jQtable.replace('#', ''));
         jQtable = $(jQtable);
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
                     switch (i) {
                         case 0:
                             tds += "<td style='width:5%;'align='center'>";
                             tds += count;
                             tds += "</td>";
                             break;
                         case 1:
                             tds += "<td style='width:5%;'align='center'>";
                             tds += msg.d[z].Author;
                             tds += "</td>";
                             break;
                         case 2:
                             tds += "<td style='width:7%;'align='left' >";
                             tds += msg.d[z].Destination;
                             tds += "</td>";
                             break;
                         case 3:
                             tds += "<td style='width:5%;'align='left' >";
                             tds += msg.d[z].StudentCode;
                             tds += "</td>";
                             break;
                         case 4:
                             tds += "<td style='width:5%;'align='center' >";
                             if (Access.toLowerCase() == "f" || Access.toLowerCase() == "m") {

                                 tds += "<input name='rfentry' id='txt_" + msg.d[z].StudentCode + "_" + msg.d[z].Name + "_" + msg.d[z].Author + "' type='text'  class='form-control input-sm' style='width:281px;'  maxlength='10' value='" + msg.d[z].BankName + "'/></td>";
                             }
                             else
                                 tds += "<input name='rfentry' id='txt_" + msg.d[z].StudentCode + "_" + msg.d[z].Name + "_" + msg.d[z].Author + "' type='text'   class='form-control input-sm' style='width:281px;'  maxlength='10' value='" + msg.d[z].BankName + "'/></td>";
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
         $('#autocompleteTable input:text').each(function (index) {
             var textbox = $(this)[0];
             keypress(textbox);
             fnkeydown(textbox);

         });
     }

     //        function keypress(control) {
     //            $(control).bind('keydown', function (e) {
     //                var key = e.which;
     //                if (key != 13) {
     //                    if
     //				    (
     //					    (key == 65) || (key == 80) ||
     //					    (key == 70)) {
     //                        return true;
     //                    }
     //                    else {
     //                        return false;
     //                    }
     //                }
     //            });
     //        }
     function fnkeydown(control) {
         $(control).bind('keydown', function (e) {
             var key = e.which;

             if (key == 13) {
                 var splitValue = control.id.split('_');
                 if (control.value != "") {
                     fninsertmarks(splitValue[1], splitValue[2], splitValue[3], control.value, control);
                 }
             }
         });
     }
     function fninsertmarks(StudentCode, name, StudentCode1, Remark, control) {
         debugger;
         //            if ($('#ddlgroup option:selected').val() == "0") {
         //                jAlert('Please select division', 'Information Message', function (r) {
         //                    $('#ddlbatch').focus();
         //                });
         //                return;
         //            }
         var ListDetails = [$('#ddlgroup option:selected').text(),
             StudentCode,
             name, //2
             StudentCode1,
             Remark, //3
         $('input[name=radiobutton]:checked').val(),
         ];

         var jsonText = JSON.stringify({ ilist: ListDetails });
         $.ajax({
             type: "POST",
             data: jsonText,
             url: "staffRFIDentry.aspx/InsertupdatestaffDetails",
             contentType: "application/json; charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 if (msg.d != "null" && msg.d != null && msg.d != "Error") {
                     if (msg.d == "1") {
                         jAlert('Information  inserted', 'Information Message', function (r) {
                         });
                         $('#' + control.id).focusNextInputField();
                     }
                     else if (msg.d == "2") {

                         jAlert('Information Not  inserted', 'Information Message', function (r) {
                         });
                     }
                     else if (msg.d == "3") {

                         jAlert('Information Updated', 'Information Message', function (r) {
                         });
                         $('#' + control.id).focusNextInputField();
                     }
                     if (msg.d == "50") {
                         jAlert('Information Not Updated.', 'Information Message', function (r) {
                         });
                     }
                     else {
                         switch ($('input[name=radiobutton]:checked').val()) {
                             case "1":
                                 $('#' + control.id).focusNextInputField();
                                 $(control).css("background-color", "#ffffcc");
                                 break;
                             case "2":
                                 $('#' + control.id).focusNextInputField(); //$('#txtcode').focus();  
                                 $(control).css("background-color", "#ffffcc");
                                 break;
                             default:
                                 jAlert('Details not updated.', 'Information Message', function (r) {
                                 });
                                 break;
                         }
                     }
                 }
                 else {
                 }
             },
             error: function (msg) {
                 jAlert('Error Description: ' + msg.d, 'Error Message', function (r) {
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


     $.fn.focusNextInputField = function () {
         return this.each(function () {
             var fields = $(this).parents('form:eq(0),body').find('input');
             var index = fields.index(this);
             if (index > -1 && (index + 1) < fields.length) {
                 if (fields.eq(index + 1)[0].disabled == false)
                     fields.eq(index + 1).focus();
             }
             return false;
         });
     };
     function OnRadioClick(ratio) {
         $('#ddlgroup').val("0");

         deleteRow('autocompleteTable');
         $('#autocompleteTable').hide();
         $('#btnsubmit').prop('disabled', null);
         $('#rbtexisting').prop('checked', null);
         $('#rbtnew').prop('checked', 'checked');
         if (ratio.value == "2") {
             $('#rbtexisting').prop('checked', 'checked');
             $('#rbtnew').prop('checked', null);
         }
         $('#ddlgroup').focus();
         $('#autocompleteTable').show();
         fngetgrop();
     }


 </script>

 <a data-fancybox-type="iframe" id="myfancy" class="fancybox" style="display: none;"
        href="../SMS/Single_SMS.aspx"></a>
        <a  id="myfancymail"
            style="display: none;" href="../Email/Single_MAIL.aspx">
        </a>
      <%--<span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
    HR >> ASSIGN RFID NUMBER</span>--%>
    <div style="float: left; margin-top: -5px; margin-left: -5px; width: 30px; z-index: 9;">
    </div>
    <%--<div style="float: left; margin-top: -5px; margin-left: 30px; width: 100%; z-index: 9;">--%>
    <div class="header" style=" color: FloralWhite;">
    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <td align="center" class="pageheader" colspan="5" valign="middle" style="width: 268435424px">
            <input type="radio" value="1" id="rbtnew" checked="checked" class="inputRadio" onclick="OnRadioClick(this);"
                name="radiobutton" />&nbsp;&nbsp;ADD&nbsp;&nbsp;<input type="radio" value="2"
                    id="rbtexisting" class="inputRadio" onclick="OnRadioClick(this);" name="radiobutton" />&nbsp;&nbsp;UPDATE
        </td>
    </div>
     <div class="form">
        <table class="data-table" width="100%" id="table1">
     <tr>
              
               <%--<td class="Label" align="center" style=' padding-left:80px;'>
                    DEPARTMENT&nbsp;&nbsp;
                </td>
             
                <td class="Label" align="center">
                    <select id="ddlgroup" style="width: 140px;">
                        <option value="0">YYY</option>
                    </select>
                </td>--%>

                <td align="center">
                <span style="display:inline-block;">Group&nbsp;&nbsp;</span>
                <span style="display:inline-block;"><select id="ddlgroup" style="width: 140px;">
                        <option value="0">YYY</option>
                    </select></span>
                    </td>
            </tr>
            <tr></tr><tr></tr>
             <tr>
                <td colspan="3" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="fngetgropdetails();" />
                   <%-- <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" style="display: none;" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" disabled="disabled"
                        onclick="fnListOfStudent();" />--%>
                    <input class="button btn-danger" id="btnclear" value="Clear" type="button" onclick="OnRadioClick();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    <%-- <input class="button btn-success " id="btnsave" value="save" type="button" 
                        onclick="fninsert();" />--%>
                </td>
            </tr>
            <table id="autocompleteTable" class="data-table" align="center" style="width: 90%;">
                <tr>
                    <td align="center" style="font-weight: bold; width:5%; color: Blue;font-family:Book Antiqua;font-weight:bold;">
                        SrNo
                    </td>
                      <td align="center" style="font-weight: bold; width:5%;color: Blue;font-family:Book Antiqua;font-weight:bold;">
                        Staff ID
                    </td>
                    <td align="left"  style="font-weight: bold; width: 10%;color: Blue;font-family:Book Antiqua;font-weight:bold;">
                       Designation
                    </td>
                    <td align="left"  style="font-weight: bold; width: 20%;color: Blue;font-family:Book Antiqua;font-weight:bold;">
                       Name
                    </td>
                    <td align="center"  style="font-weight: bold; width: 15%;color: Blue;font-family:Book Antiqua;font-weight:bold;">
                       RFID No
                    </td>
                </tr>
            </table>
        </table>
    </div>
    <div id="moti" title="Note" class="moti"  style="display:none";>
	<p>It is very important to press <samp style="color:red"> ENTER BUTTON </samp> when you write   <samp style="color:red">RFID No</samp>  textbox then press  <samp style="color:red">ENTER</samp> </p>
	</div>
</asp:Content>

