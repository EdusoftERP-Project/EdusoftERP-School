<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="Heightweight.aspx.cs" Inherits="Entry_Heightweight" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">






    <script type="text/javascript" language="javascript">
     $(document).ready(function () {
         debugger;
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
     $.ajax({
     type:"POST",
     url:"Heightweight.aspx/getstudent",
     data: "{batch:'" + $('#ddlbatch option:selected').text() + "', standard:'" + $('#ddlclass option:selected').text() + "', division:'" + $('#ddldivision option:selected').text() + "',studentcode:'" + $('#txtstudentcode')[0].value + "',isupdate:'" + $('input[name=radioname]:checked').val() + "'}",
     //data: "",
     contentType: "application/json;charset=utf-8",
     dataType: "json",
     success: function (msg) {
               
                if (msg.d.length > 0) {
                    deleteRow('autocompleteTable');
                    addTableRowDetails('#autocompleteTable', msg);
                    $('#wait').hide();
                }
                else {
                    jAlert('Record not found ', 'Information Message', function (r) {
                    });
                    $('#wait').hide();
         }
         $('#wait').hide();
            },
         error: function () {
             $('#wait').hide();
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
                            tds += "<td style='width:5%;' align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            debugger;
                            tds += "<td style='width:5%;' align='center' >";
                            tds += msg.d[z].StudentCode;
                            tds += "<input name='studentcd' id='txtcode_" + z + "' type='text' style='display:none;' value='" + msg.d[z].StudentCode + "' />";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:20%;' align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;

                        case 3:
                            tds += "<td style='width:5%;' align='center' >";
                            tds += msg.d[z].GRNumber;
                            tds += "</td>";
                            break;
//                        case 4:
//                            tds += "<td style='width:5%;' align='center'>";
//                            tds += msg.d[z].Status;
//                            tds += "</td>";
//                            break;
                        case 4:
                            tds += "<td style='width:5%;' align='center'>";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                       

                        case 5:
                            debugger;
                            tds += "<td style='width:5%;' align='center' >";
                            if ($('#Radio2')[0].checked) {
                                m = 2;
                            }
                            else { m = 1; }
                            if (m == 2) {
                                tds += "<input name='height' id='txtheight_" + z + "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);'  class='inputText' style='width:100px;' value='" + msg.d[z].Date + "' /></td>";
                            }

                            tds += "<input name='height' id='txtheight_" + z + "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);'  class='inputText' style='width:100px;'/></td>";

                            // tds += "<input name='height' id='txtheight_" + msg.d[z] + "' type='text' onkeypress='return trimTextBox(this);' onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' style='width:100px;' /></td>";

                            break;

                        case 6:
                            debugger;
                            tds += "<td style='width:5%;' align='center' >";
                            if ($('#Radio2')[0].checked) {
                                m = 2;
                            }
                            else { m = 1; }
                            if (m == 2) {
                                tds += "<input name='weight' id='txtweight_" + z + "' type='text' onkeydown='fninsertdate(this);' onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' style='width:100px;' value='" + msg.d[z].institute + "' /></td>";
                            }
                            tds += "<input name='weight' id='txtweight_" + z + "' type='text' onkeydown='fninsertdate(this);' onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' style='width:100px;'  /></td>";

                            //  tds += "<input name='weight' id='txtweight_" + msg.d[z]+ "' type='text' onkeypress='return trimTextBox(this);' onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' style='width:100px;' /></td>"; 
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
        });
    }



    function fngetbatchcode(radio) {
        debugger;
        $.ajax({
            type: "POST",
            url: "../MasterPage/Default.aspx/GetBatchcodemaster",
            data: "{}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (parseInt(radio) == "1") {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlbatch').children('option').remove();
                        $("#ddlbatch").append('<option value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                        }
                    }
                }
                else if (parseInt(radio) == "2") {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlbatchcode').children('option').remove();
                        $("#ddlbatchcode").append('<option value="0">Select</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlbatchcode").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                        }
                    }
                }
                else if (parseInt(radio) == "3") {
                    if (msg.d.length > 0 || msg.d[0] != "") {
                        $('#ddlbatch').children('option').remove();
                        $("#ddlbatch").append('<option value="0">Select</option>');
                       // $("#ddlbatch").append('<option value="1">YYY</option>');
                        for (var i = 0; i < msg.d.length; i++) {
                            $("#ddlbatch").append("<option>" + (msg.d[i].BatchCode).toUpperCase() + "</option>");
                        }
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

    function fninsertdate(control) {
        debugger;
        var key = event.charCode ? event.charCode : event.keyCode ? event.keyCode : 0;
        if (key == 13 || key == 9 || key == 11) {

            var table = document.getElementById('autocompleteTable');
            var weightval = control.id.split("_");
            var weightvalue1 = "#txtweight_" + weightval[1];
            var Wvalue = $(weightvalue1)[0].value;

            // var heightval = control.id.split("_");
            var heightvalue1 = "#txtheight_" + weightval[1];
            var Hvalue = $(heightvalue1)[0].value;

            //  var schoolcodeval = control.id.split("_");
            var scvalue = "#txtcode_" + weightval[1];
            var scvaluecode = $(scvalue)[0].value;




            var ListDetails = [Wvalue,
                                Hvalue,
                               scvaluecode

        ];

            $('#btnSave').prop('disabled', 'disabled');
            var jsonText = JSON.stringify({ ilist: ListDetails });
            $.ajax
						({
						    type: "POST",
						    data: jsonText,
						    url: "Heightweight.aspx/Insertupdate",
						    contentType: "application/json; charset=utf-8",
						    dataType: "json",
						    success: function (msg) {
						        debugger;
						        if (msg.d != "") {
						            if (msg.d != "Error") {
						                if (msg.d != "null" && msg.d != null) {
                                            if (msg.d.length == "3") {
                                                $('#' + control.id).focusNextInputField();
                                                $(control).css("background-color", "#79B791");
						                        jAlert('hieght & wieght Details Submitted', 'Information Message', function (r) {						                          
						                        });
						                    }


						                }
						            }
						        }
						    },
						    error: function (msg) {

						    }
						});

        }
		else {
		 
        }
       

		}





		function rdoclick(ratio) {
		    debugger;
        if (ratio == "1") {
            $('#ddlbatch').val("0");
            $('#ddlstanderd').val("0");
            $('#ddldivision').val("0");
            deleterow("autocompleteTable");
            window.location.reload();
        }
        else {
            $('#ddldivision').val("0");
            $("#ddlbatch").val("0");
            $('#ddlstanderd').val("0");
            $('#button1').val('UPDATE').html;
            deleteRow("autocompleteTable");
        }
    }

    function deleteRow(tableID) {
        debugger;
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

 <%-- <span style="color:maroon; font-family:Book Antiqua;font-size:medium;" id="SpanTitle">
 Entries >> Update Height & Weight
</span>--%>
<div class="header" style="color:FloralWhite; padding-left:0px;">
<center>
<input id="Radio1" type="radio" checked="checked" value="1" name="radioname" onclick="rdoclick(this);" />&nbsp;&nbsp;ADD&nbsp;&nbsp;&nbsp;
<input id="Radio2" type="radio" name="radioname" value="2" onclick="rdoclick(this);" />&nbsp;&nbsp;UPDATE
</center>
</div>
<div class="form">
<table class="data-table" style="width: 100%;" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 15%">
                    <select id="ddlbatch" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
               <%-- <td class="Label" id="txtbatchfor" align="left" colspan="2">
                </td>
            </tr>
<tr>--%>
 <td class="Label" align="right" style="width: 15%;">
                    Standard &nbsp;&nbsp;
                </td>
                <td style="width: 35%">
                    <select id="ddlclass" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <%--<td class="Label" id="Td1" align="left" colspan="2">
                </td>--%>
</tr>
<tr>
 <td class="Label" align="right" style="width: 35%;">
                    Division &nbsp;&nbsp;
                </td>
                <td style="width: 15%">
                    <select id="ddldivision" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 15%;">
                    Student Code &nbsp;&nbsp;
                </td>
                <td style="width:35%;">
                    <input id="txtstudentcode" style="width: 148px;" value="YYY" class="form-control input-sm" />
                </td>

                <%--<td class="Label" id="Td2" align="left" colspan="2">
                </td>--%>
               
</tr>
<tr>
<td colspan="4"align=" center">
     <input class="button" id="btnsubmit" value="Get Students" type="button" onclick="getdetails();" />
                    <input class="button" id="btnclear" value="Refresh" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
</td>
</tr>
<tr>
<td colspan="4" align="center" style="color:Blue; font-weight:bold;">Put values in Height and Weight textbox and then press Enter Key</td>
</tr>
</table>
<table align="center" class="table table-condensed table-bordered data-table" style="width: 80%;" id="autocompleteTable">
<tr>
<td class="Label" style="width:4%;color:#2A11CB ;font-weight:bold;" align="center">
Sr No.
</td>
<td class="Label" style="width:8%;color:#2A11CB ;font-weight:bold;"align="center">
Student Code
</td>
<td class="Label" style="width:20%;color:#2A11CB ;font-weight:bold;"align="left">
Student Name
</td>
<td class="Label" style="width:10%;color:#2A11CB ;font-weight:bold;"align="center">
Standard / Division
</td>
<%--<td style="width:5%;color:#2A11CB ;"align="center">
Section
</td>--%>
<td class="Label" style="width:5%;color:#2A11CB ;font-weight:bold;"align="center">
Roll No.
</td>
<td class="Label" style="width:5%;color:#2A11CB ;font-weight:bold;"align="center">
Height
</td>
<td class="Label" style="width:5%;color:#2A11CB ;font-weight:bold;"align="center">
Weight
</td>
</tr>
</table>
</div>
     <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="400" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>

