<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StudentAddress.aspx.cs" Inherits="Master_AadharCard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

 <script type="text/javascript" language="javascript">


    $(document).ready(function () {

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
        $.ajax({
            type: "POST",
            url: "StudentAddress.aspx/getstudent",
            data: "{batch: '" + $('#ddlbatch option:selected').text() + "', standard: '" + $('#ddlclass option:selected').text() + "', division:'" + $('#ddldivision option:selected').text() + "',studentcode:'" + $('#txtstudentcode')[0].value+ "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                    deleteRow('autocompleteTable');
                    addTableRowDetails('#autocompleteTable', msg);
                    $('#Button1').prop('disabled', 'disabled');
                }

            },
            error: function () {
            }
        });
    }


    function fnkeydown(control) {
        debugger;
        $(control).bind('keydown', function (e){
            var key = e.which;

            if (key == 13) {
                var splitValue = control.id.split('_');
                if (control.value != "") {
                    fninsertdate();
                }
            }
        });
    }        



    function fnGetStudentRef() {
        debugger;
        //alert('crap');
        $.ajax({
            type: "POST",
            url: "AllFeeEntry.aspx/GetStudentCodeFromRef",
            data: "{RefNO:'" + $("#txtapplicant")[0].value + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d == "-10") {
                    jAlert('Record Not Found', 'ERROR MESSAGE', function (r) {
                    });
                }
                else {
                    var studentcode = msg.d;
                    $('#txtapplicant')[0].value = studentcode;
                    fngetdataOnStudentCodeEnter();
                }
            },
            error: function (msg) {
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

                for (var i = 0; i <= n; i++) {
                    debugger;
                    switch (i) {
                        case 0:
                            tds += "<td style='width:10%;' align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:10%;' align='left' >";
                            tds += msg.d[z].Status;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;' align='center' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;' align='center' >";
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:20%;' align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;


                        case 5:
                            tds += "<td style='width:40%;' align='center' >";
                            //							
                            tds += "<input name='grnumer' id='txtattendence_" + msg.d[z].RollNumber + "_" + msg.d[z].StudentCode + "' type='text' onkeypress='return trimTextBox(this);' onfocus='DoFocus(this);' onblur='DoBlur(this);'  style='width:718px;height: 37px; font-size: smaller;font-weight: 700;text-transform: uppercase;'   value='" + msg.d[z].Date + " '/></td>";
                            $("#txtattendence_").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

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
            debugger;
            var textbox = $(this)[0];
            fnkeydown(textbox);
        });
    }

    function trimTextBox(cnnntr) {
    }

    function fninsertdate() {
        debugger;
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
                        $.ajax
						({
						    type: "POST",
						    data: jsonText,
						    url: "StudentAddress.aspx/InsertupdateMarkDetails",
						    contentType: "application/json; charset=utf-8",
						    dataType: "json",
						    success: function (msg) {
						        if (msg.d != "") {
						            if (msg.d != "Error") {
						                if (msg.d != "null" && msg.d != null) {
						                    if (msg.d == "1") {
//						                        jAlert('Student Address Details Submitted', 'Information Message', function (r) {
//						                        });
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
            $('#Button1').val('UPDATE').html;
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
<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
 ENTRY >> UPDATE STUDENT ADDRESS
</span>
<%--<div class="header" style="background-color: #D6E5F5; color: #050D14;">
<input id="Radio1" type="radio" checked="checked" value="1" name="radioname" onclick="rdoclick(this);" />&nbsp;&nbsp;Addition&nbsp;&nbsp;&nbsp;
<input id="Radio2" type="radio" name="radioname" value="2" onclick="rdoclick(this);" />&nbsp;&nbsp;Updation&nbsp;&nbsp;&nbsp;
</div>--%>
<div class="form">
<%--<table class="data-table" style="width: 100%;" id="table2">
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
<td class="Label" align="right"  style="width: 40%;">
                    Student Code &nbsp;&nbsp;
                </td>
<td>
<input id="txtstudentcode" style="width:148px;" value="YYY" 
        class="form-control input-sm" />
</td>
</tr>
<tr>
<td colspan="3" align="center">
<input id="Button1" type="button"class="btn-primary" value="Submit" onclick="getdetails();"/>
<input id="Button2" type="button"" class="btn-danger"value="Clear" onclick="rdoclick(1);"/>
<input id="Button3" type="button" style="background-color:Yellow; color:Black;"value="Exit" onclick="window.location='../Home/HomeDashboard'" />
<input id="Button4" type="button"class="btn-success" value="Save" onclick="fninsertdate();" />

</td>
</tr>
</table>--%>

<table class="data-table" style="width: 100%;" id="table2">
            <tbody><tr>
                <td class="Label" align="right" style="width: 35%;">
                    Section &nbsp;&nbsp;
                </td>
                <td style="width: 15%;">
                    <select id="ddlbatch" style="width: 150px;">
                        <option value="0">Select</option>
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
                    For Student&nbsp;&nbsp;
                </td>
                <td class="Label" align="left" style="width: 35px;">
                    <input id="txtstudentcode" style="width:148px;" value="YYY" 
        class="form-control input-sm" />
                </td>
            </tr>


            <tr>
                <td align="center" colspan="6">
                <input id="Button1" type="button"class="btn-primary" value="Submit" onclick="getdetails();"/>
<input id="Button2" type="button"" class="btn-danger"value="Clear" onclick="rdoclick(1);"/>
<input id="Button3" type="button" style="background-color:Yellow; color:Black;"value="Exit" onclick="window.location='../Home/HomeDashboard'" />
<input id="Button4" type="button"class="btn-success" value="Save" onclick="fninsertdate();" />
                  
                </td>
            </tr>
            </tbody>
            </table>



<table align="center" class="table table-condensed table-bordered data-table" style="width: 100%;" id="autocompleteTable">
<tr>
<td style="width:10%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="left">
Sr No.
</td>
<td style="width:10%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="left">
Standard/Div
</td>
<td style="width:10%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="left">
Roll No
</td>
<td style="width:10%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="center">
Student Code
</td>
<td style="width:20%;color:#2A11CB ;ont-family:Book Antiqua;font-weight:bold;" align="left">
Student Name
</td>
<td style="width:40%;color:#2A11CB ;font-family:Book Antiqua;font-weight:bold;" align="left">
Student Address
</td>
</tr>
</table>
</div>

 
</asp:Content>
