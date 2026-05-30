<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StudentUIDNO.aspx.cs" Inherits="Master_StudentUIDNO" %>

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
        $('#wait').show();
        deleteRow('autocompleteTable');
        debugger;
        $.ajax({
            type: "post",
            url: "StudentUIDNO.aspx/getstudent",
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
                    jAlert('Record not found.', 'Information Message !', function (r) {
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
                            tds += "<td style='width:10%;' align='center'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:10%;' align='left' >";
                            tds += msg.d[z].StudentCode;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:40%;' align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;' align='center' >";
                            tds += msg.d[z].Status;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:10%;' align='center' >";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                        //                        case 4:  
                        //                            tds += "<td style='width:10%;' align='center' >";  
                        //                            tds += msg.d[z].GRNumber;  
                        //                            tds += "</td>";  
                        //                            break;  


                        case 5:
                            tds += "<td style='width:30%;' align='center' >";
                            //	
                            //tds += "<input name='grnumer'  maxlength='26' id='txtattendence_" + msg.d[z].RollNumber + "_" + msg.d[z].StudentCode + "' type='text'  onfocus='DoFocus(this);' onblur='DoBlur(this);' class='inputText' style='width:200px;' onkeydown='fnNumericvalidation(this);'  value='" + msg.d[z].Date + "'/></td>";
                            //$("#txtattendence_").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
                            tds += "<input name='grnumer' id='txtattendence_" + msg.d[z].RollNumber + "_" + msg.d[z].StudentCode + "'  type='text'   class='form-control input-sm' style='width:200px;'  maxlength='26' value='" + msg.d[z].Date + "' /></td>";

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
                        //$("#ddlbatch").append('<option value="1">YYY</option>');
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
    function fninsertdate() {
        SaveStudentData(
            {
                url: "StudentUIDNO.aspx/InsertupdateMarkDetails",
                validationMessage: "Please Student Saral ID No",
                successMessage: "Saral Details Submitted",
                callback: function () {
                    getdetails();
                }
            },
            "autocompleteTable",
            "grnumer",
            "Uid"
        );
    }
    function fninsertdateAru() {
        var studentList = [];
        $("#autocompleteTable tr:gt(0)").each(function () {
            var row = $(this);
            var txtUid = row.find("input[name='grnumer']");
            var Uid = $.trim(txtUid.val());
            if (Uid == "") {
                return true;
            }
            var splitValue = txtUid.attr("id").split('_');
            studentList.push({ StudentCode: splitValue[2], Uid: Uid });
        });
        if (studentList.length == 0) {
            jAlert('Please Enter Student Saral ID No');
            return;
        }
        $('#wait').show();
        $.ajax({
            type: "POST",
            url: "StudentUIDNO.aspx/InsertupdateMarkDetailsAru",
            data: JSON.stringify({ studentList: studentList }),
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                $('#wait').hide();
                if (msg.d == "1") {
                    jAlert('Saral Details Submitted', 'Information Message', function () { getdetails(); });
                }
                else { jAlert(msg.d); }
            },
            error: function () {
                $('#wait').hide();
                jAlert('Technical Error');
            }
        });
    }

    function fninsertdate1() {
        debugger;
        var table = document.getElementById('autocompleteTable');

        var count = table.rows.length; var counter = 1;

        //if ($('#ddlbatch option:selected').val() == "0") {
        //    jAlert('Please select Section', 'Information Message', function (r) {
        //        $('#txtbatchCode').focus();
        //    });
        //}
        var result;
        var rows = $('#autocompleteTable tr:gt(0)'); $('#wait').show();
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
                                $('#wait').hide();
                                jAlert('Student Saral ID No', 'Information Message', function (r) {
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
						    url: "StudentUIDNO.aspx/InsertupdateMarkDetails",
						    contentType: "application/json; charset=utf-8",
						    dataType: "json",
                            success: function (msg) {
                                counter++;
						        if (msg.d != "") {
						            if (msg.d != "Error") {
                                        if (msg.d != "null" && msg.d != null) {
                                            if (msg.d == "1" && counter == count) {
                                                jAlert('Student Saral ID No', 'Information Message', function (r) {
                                                    window.location.reload();
                                                }); $('#wait').hide();
						                    }
						                }
						            }
						            else {
						                jAlert('Record not found', 'Information Message', function (r) {
                                            window.location.reload(); }); $('#wait').hide();
						            }
						        }
						        else
						        {
						            jAlert('Record not found', 'Information Message', function (r) {
                                        window.location.reload(); }); $('#wait').hide();
						        }
						    },
						    error: function (msg) {
						        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                                    window.location.reload();   $('#wait').hide();  //					   $(control).focus();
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
<%--<span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
Entries >> Update Student's Saral ID No
</span>--%>
<div class="header" style="color:FloralWhite; font-family:Book Antiqua;padding-left:0px;">
<center>                                                                                                     
<input id="Radio1" type="radio" checked="checked" value="1" name="radioname" onclick="rdoclick(this);" />&nbsp;&nbsp;ADD&nbsp;&nbsp;&nbsp;
<input id="Radio2" type="radio" name="radioname" value="2" onclick="rdoclick(this);" />&nbsp;&nbsp;UPDATE&nbsp;&nbsp;&nbsp;
</center>
</div>
<div class="form">
<table class="data-table" style="width: 100%; font-family:Book Antiqua`" id="table2">
            <tr>
                <td class="Label" align="right" style="width: 35%;">
                    Section &nbsp;&nbsp;
                </td>
                <td  style="width: 15%;">
                    <select id="ddlbatch" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
               
 <td class="Label" align="right"  style="width: 15%;">
                    Standard &nbsp;&nbsp;
                </td>
                <td  style="width: 35%;">
                    <select id="ddlclass" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
                
</tr>
<tr>
 <td class="Label" align="right" style="width: 35%;">
                    Division &nbsp;&nbsp;
                </td>
                <td style="width: 15%;">
                    <select id="ddldivision" style="width: 150px;">
                        <option value="0">Select</option>
                    </select>
                </td>
               

<td class="Label" align="right"  style="width: 15%;">
                    Student Code &nbsp;&nbsp;
                </td>
<td  style="width: 35%;">
<input id="txtstudentcode" style="width:148px;" value="YYY" 
        class="form-control input-sm" />
</td>
</tr>
<tr>
<td colspan="4" align="center">
<%--<input id="Button1" type="button" value="Submit" onclick="getdetails();"/>
<input id="Button2" type="button" value="Clear" onclick="location.reload();" style="background:red"/>
<input id="Button3" type="button" value="Exit" onclick="window.location='../Home/HomeDashboard'"  style="background:brown"/>--%>
  <input class="button" id="btnsubmit" value="Get Students" type="button" onclick="getdetails();" />
   <input class="button" id="btnclear" value="Refresh" type="button" onclick="location.reload();" />
   <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location = '../Home/HomPg.aspx'" />
<input id="Button4" type="button" value="Save" onclick="fninsertdate();" style="background:green"/>

</td>
</tr>
</table>

<table align="center" class="table table-condensed table-bordered data-table" style="width: 90%; font-family:Book Antiqua" id="autocompleteTable">
<tr>
<td class="Label" style="width: 10%; color:Blue; font-weight:bold;" align="center">
Sr No.
</td>
<td class="Label"  style="width: 10%; color:Blue; font-weight:bold;" align="left">
Student Code
</td>
<td class="Label"  style="width: 40%; color:Blue; font-weight:bold;" align="left">
Student Name
</td>
<td class="Label"  style="width: 10%; color:Blue; font-weight:bold;" align="center">
Standard/Division
</td>
<td class="Label"  style="width: 10%; color:Blue; font-weight:bold;" align="center">
Roll No
</td>
<%--<td style="width: 10%; color:Blue; font-weight:bold;" align="center">
Gr No
</td>--%>
<td class="Label"  style="width: 20%; color:Blue; font-weight:bold;" align="center">
Student Saral ID No
</td>
</tr>
</table>
</div>
      <div align="center" id="wait" style="display: none;">
        <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>
    </div>
</asp:Content>

