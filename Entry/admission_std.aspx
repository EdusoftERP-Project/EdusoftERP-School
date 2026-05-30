<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="admission_std.aspx.cs" Inherits="Entry_admission_std" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script type="text/javascript" language="javascript">
     $(document).ready(function () {
         $('#wait').hide();
         fngetbatchcode("3");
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
         debugger;
         $('#wait').show();
         deleteRow('autocompleteTable');
         $.ajax({
             type: "post",
             url: "admission_std.aspx/getstudent",
             data: "{batch: '" + $('#ddlbatch option:selected').text() + "', standard: '" + $('#ddlclass option:selected').text() + "', division:'" + $('#ddldivision option:selected').text() + "',studentcode:'" + $('#txtstudentcode')[0].value + "', isupdate:'" + $('input[name="radioname"]:checked').val() + "'}",
             contentType: "application/json;charset=utf-8",
             dataType: "json",
             success: function (msg) {
                 debugger;
                 if (msg.d.length > 0) {
                     deleteRow('autocompleteTable');
                     addTableRowDetails('#autocompleteTable', msg);
                     $('#wait').hide();
                 }
                 else {
                     jAlert('Record Is Not There.', 'Alert !', function (r) {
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
                     switch (i) {
                         case 0:
                             tds += "<td style='width:3%;' align='center'>";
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
                             tds += "<td style='width:5%;' align='center' >";
                             //							
                             tds += "<input name='grnumer' id='txtattendence_" + msg.d[z].RollNumber + "_" + msg.d[z].StudentCode + "' type='text' onkeypress='return trimTextBox(this);' onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText form-control input-sm' style='width:auto;'   value='" + msg.d[z].admissionstd + " '/></td>";
                             $("#txtattendence_").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
                             break;
//                         case 5:
//                             tds += "<td style='width:5%;' align='center' >";
//                             tds += "<input name='stdnumber' id='txtattendence_" + msg.d[z].RollNumber + "_" + msg.d[z].StudentCode + "' type='text' onkeypress='return trimTextBox(this);' onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' style='width:100px;'   value='" + msg.d[z].admissionstd + " '/></td>";
//                             tds += "</td>";
//                             break;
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
         });
     }
     function fninsertdate() {
         debugger;
         $('#wait').show();

         var table = document.getElementById('autocompleteTable');

         var count = table.rows.length;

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
             var admissionstd = "";
             $(this).children("td").each(function () {
                 debugger;
                 if (this.childNodes.length > 0) {
                     if (this.childNodes[0].type == "text") {
                         debugger;
                         if (this.childNodes[0].name == "grnumer") {
                             debugger;
                             admissiondate = this.childNodes[0].value;
                             var splitValue = this.childNodes[0].id.split('_');
                             if (admissiondate == "") {
                                 debugger;
                                 jAlert('PLEASE ENTER  ADMISSION STANDARD:', 'Information Message', function (r) {
                                     this.childNodes[0].focus();
                                 });
                                 return;
                             }
                         }
                         //                         if (this.childNodes[0].name == "stdnumber") {
                         //                             debugger;
                         //                             admissionstd = this.childNodes[0].value;
                         //                             var splitValues = this.childNodes[0].id.split('_'); 
                         //                             if (admissionstd == "") {
                         //                                 debugger;
                         //                                 jAlert('PLEASE ENTER  ADMISSION STANDARD:', 'Information Message', function (r) {
                         //                                     this.childNodes[0].focus();
                         //                                 });
                         //                                 return;
                         //                             }
                         //                         }

                         var ListDetails = [$('#ddlbatch option:selected').text(),  //0
                                               $('#ddlclass option:selected').text(),
                                               $('#ddldivision option:selected').text(),
                                               admissiondate,                   //3
								               splitValue[1],
								               splitValue[2],
								               ,                                //6
                                              $('#txtstudentcode')[0].value,
                         //admissionstd                     //8

										];

                         $('#btnSave').prop('disabled', 'disabled');
                         var jsonText = JSON.stringify({ ilist: ListDetails });
                         $.ajax
						({
						    type: "POST",
						    data: jsonText,
						    url: "admission_std.aspx/InsertupdateMarkDetails",
						    contentType: "application/json; charset=utf-8",
						    dataType: "json",
						    success: function (msg) {
						        debugger;
						        if (msg.d != "") {
						            if (msg.d != "Error") {
						                if (msg.d != "null" && msg.d != null) {
						                    if (msg.d == "1") {

                                             if (index == count - 2) {
						                        jAlert('Admission Standard Inserted', 'Information Message', function (r) {
						                        });
						                        $('#wait').hide();
						                    }

						                    }


						                }
						            }
						        }
						    },
						    error: function (msg) {
						        jAlert('Admission Standard Inserted', 'Information Message', function (r) {
						            //					   $(control).focus(); 
						        });
						        $('#wait').hide();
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
             deleteRow('tab');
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
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Entries >> Update Admission Standard For LC </span>
    <%--<div class="header" style="color: #050D14; display:none">
    <label id="Radio1">
        <input id="Radio1" type="radio" checked="checked" value="1" name="radioname" onclick="rdoclick(this);" />&nbsp;&nbsp;Date</label>&nbsp;&nbsp;&nbsp;
        <label id="Radio2">
        <input id="Radio2" type="radio" name="radioname" value="2" onclick="rdoclick(this);" />&nbsp;&nbsp;Stabndard</label>&nbsp;&nbsp;&nbsp;
    </div>
    <div class="form">
        <table class="data-table" style="width: 100%;" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select id="ddlbatch" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="txtbatchfor" align="left" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Standard &nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select id="ddlclass" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="Td1" align="left" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Division &nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select id="ddldivision" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" id="Td2" align="left" colspan="2">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 40%;">
                    Student Code &nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtstudentcode" style="width: 148px;" value="YYY" class="form-control input-sm" />
                </td>
            </tr>
            <tr>
                <td colspan="3" align="center">
                    <input id="Button1" type="button" class="btn-primary"value="Submit" onclick="getdetails();" onclick="return Button1_onclick()" />
                    <input id="Button2" type="button"class="btn-danger" value="Clear" onclick="location.reload();" />
                    <input id="Button3" type="button" style="background-color:lightgrey"value="Exit" onclick="window.location='../Home/HomeDashboard'" />
                    <input id="Button4" type="button"class="btn-success" value="Save" onclick="fninsertdate();" onclick="return Button4_onclick()" />
                </td>
            </tr>
        </table>--%>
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
                     <input id="Button1" type="button" class="btn-primary"value="Submit" onclick="getdetails();"   />
                    <input id="Button2" type="button"class="btn-danger" value="Clear" onclick="location.reload();" />
                    <input id="Button3" type="button" style="background-color:lightgrey"value="Exit" onclick="window.location = '../Home/HomPg.aspx'" />
                    <input id="Button4" type="button"class="btn-success" value="Save" onclick="fninsertdate();" />
                </td>
            </tr>
        </table>
        <table align="center" class="table table-condensed table-bordered data-table" style="width: 80%;"
            id="autocompleteTable" >
            <tr>
                 <td style="width: 3%;  font-weight:bold; color:Blue;" align="center">
                    Sr No.
                </td>
                <td style="width: 20%; font-weight:bold; color:Blue;" align="left">
                   Student Name
                </td>
                <td style="width: 10%; font-weight:bold; color:Blue;" align="center">
                    Standard
                </td>
                <td style="width: 10%; font-weight:bold; color:Blue;" align="center">
                    Roll No
                </td>
                <td style="width: 10%; font-weight:bold; color:Blue;" align="center">
                    Admission Standard
                </td>
            </tr>
        </table>       
        
    </div>
    <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Book Antiqua; color: #000000;
            position: absolute; top: 45%; left: 38%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>

