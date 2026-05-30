<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="GenerationInformation.aspx.cs" Inherits="Document_GenerationInformation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<style>
.oddd{
     background-color:#D1F2EB;
}
.evenn
{
    background-color:#FADBD8;
}
</style>
<script type="text/javascript" language="javascript">


    $(document).ready(function () {
        $('#wait').hide();
        fngetbatchcode("3");
        $('#ddlbatch').bind('change', function () {
            $('#ddlclass').val("0");
            if ($(this).val() != "0") {

                fngetStandard($('#ddlbatch option:selected').text());
            }
        });

        $('#ddlclass').bind('change', function () {
            if ($(this).val() != "0") {
                fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
            }
        });

    });


    //Display Information
    function insertdata() {
        $('#wait').show();
        debugger;
        $.ajax({
            type: "post",
            url: "GenerationInformation.aspx/studentlist",
            data: "{Batch:'" + $('#ddlbatch option:selected').text() + "',standard:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "',student:'" + $('#txtstudent')[0].value + "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                    deleteRow('autocompletetable');
                    addTableRow('#autocompletetable', msg);
                    $('#autocompletetable').show();
                    $('#wait').hide();
                }
            },

            error: function (msg) {
                $('#wait').hide();
                jAlert('Information Message','Records Not Found', function (r) {
                  
                });
            }

        });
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

function addTableRow(jQtable, msg) {
    debugger;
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
                        tds += "<td style='width:5%;' align='center'>";
                        tds += count;
                        tds += "</td>";
                        break;
                    case 1:
                        tds += "<td style='width:5%;' align='center'>";
                        tds += msg.d[z].grades;
                        tds += "</td>";
                        break;
                    case 2:
                        tds += "<td style='width:5%;' align='center'>";
                        tds += msg.d[z].Friday;
                        tds += "</td>";
                        break;
                    case 3:
                        tds += "<td style='width:5%;' align='center'>";
                        tds += msg.d[z].FirstUnitMax;
                        tds += "</td>";
                        break;
                    case 4:
                        tds += "<td style='width:5%;' align='center'>";
                        tds += msg.d[z].FirstUnitMin;
                        tds += "</td>";
                        break;
                    case 5:
                        tds += "<td style='width:5%;' align='center'>";
                        tds += msg.d[z].FormNumber;
                        tds += "</td>";
                        break;
                    case 6:
                        tds += "<td style='width:5%;' align='center'>";
                        tds += msg.d[z].FirstSemMarks;
                        tds += "</td>";
                        break;
                    case 7:
                        tds += "<td style='width:5%;' align='center'>";
                        tds += msg.d[z].FirstSemesterMin;
                        tds += "</td>";
                        break;
                    case 8:
                        tds += "<td style='width:30%;' align='left'>";
                        tds += msg.d[z].FirstSemesterMax;
                        tds += "</td>";
                        break;

                    case 9:
                        tds += "<td style='width:5%;' align='left'>";
                        tds += msg.d[z].NoteBookName;
                        tds += "</td>";
                        break;
                    case 10:
                        tds += "<td style='width:5%;' align='left'>";
                        tds += msg.d[z].NoteBook_quantity;
                        tds += "</td>";
                        break;
                    case 11:
                        tds += "<td style='width:20%;' align='left'>";
                        tds += msg.d[z].NotebookRate;
                        tds += "</td>";
                        break;

                    case 12:
                        tds += "<td style='width:5%;' align='center'>";
                        tds += msg.d[z].AC;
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


function display() {
    $.ajax({
        type: "post",
        url: "GenerationInformation.aspx/viewfile",
        data: "{standard:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "'}",
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        success: function () {
            window.open('../Reports/ReportViewer.aspx?FileName=GenerationInformation.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
        },
        Error: function () {
            alert("Information Message", "Please Contact Admin", function () {
            });
        }
    });
}



</script>

<%--<span style="color:Purple; font-family:book Aparajita; font-size:larger; " class="bg-info"  id="span1">
Documents >> General Information Of Student
</span>--%>
 <span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
        Documents >> General Information Of Student</span>
<div>
<table class="data-table" style="width: 100%;" id="table2">
<tr>
 <td class="Label" align="right" style="width: 40%;">
                    <b>Section</b> &nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select id="ddlbatch" style="width: 160px;">
                     <option value="0">Select</option>
                    </select>
                </td>
</tr>
<tr>
 <td class="Label" align="right" style="width: 40%;">
                    <b>Standard</b> &nbsp;&nbsp;
                </td>
                <td style="width: 184px">
                    <select id="ddlclass" style="width: 160px;">
                     <option value="0">Select</option>
                    </select>
                </td>
</tr>

<tr>
<td class="Label" align="right" style="width: 40%;">
<b>Division</b>&nbsp;&nbsp;
</td>
<td style="width: 184px">
                    <select id="ddldivision" style="width: 160px;">
                     <option value="0">Select</option>
                    </select>
</td>
</tr>
<tr>
<td class="Label" align="right" style="width: 40%;">
<b>student</b>&nbsp;&nbsp;
</td>
<td style="width : 184px">
<input id="txtstudent" type="text" value="YYY" class="inputText" style= "width: 21%;" />
</td>
</tr>
<tr>
<td colspan="10" align="center">
    <input id="btnsubmit" type="button" value="Submit" class="btn-primary" onclick="insertdata();" />
    <input id="btndisplay" type="button"style="background-color:orange" value="Display" class="button" onclick="display();" />
    <input id="tblclear" type="button" value="Exit" class="btn-danger" onclick="window.location='../Home/HomeDashboard'" />
</td>
</tr>

</table>

<table id="autocompletetable" class="table-bordered table-condensed" style="width:100%; display:none;">
<tr >
<td style="width:5%; color:#2A11CB;font-weight: bold "align="center"  >
<b>Sr No</b>
</td>
<td style="width:5%; color:#2A11CB;font-weight: bold " align="center">
<b>G.R. Number</b>
</td>
<td style="width:5%; color:#2A11CB;font-weight: bold " align="center">
<b>Date of Birth</b>
</td>
<td style="width:5%; color:#2A11CB;font-weight: bold " align="center">
<b>Date Of Admission</b>
</td>
<td style="width:5%; color:#2A11CB;font-weight: bold " align="center">
<b>Caste with Sub Caste</b>
</td>
<td style="width:5%; color:#2A11CB;font-weight: bold " align="center">
<b>Aadhaar Card no</b>
</td>
<td style="width:5%;color:#2A11CB;font-weight: bold " align="center">
<b>Height</b>
</td>
<td style="width:5%;color:#2A11CB;font-weight: bold  " align="center">
<b>weight</b>
</td>
<td style="width:30%; color:#2A11CB;font-weight: bold " align="center">
<b>Full Name Beginning With Surname</b>
</td>
<td style="width:5%; color:#2A11CB;font-weight: bold " align="center">
<b>Mother Name</b>
</td>
<td style="width:20%; color:#2A11CB;font-weight: bold " align="center">
<b>Home Address</b>
</td>
<td style="width:20%; color:#2A11CB;font-weight: bold " align="center">
<b>Occupation of Parents/with Address</b> 
</td>
<td style="width:5%;color:#2A11CB;font-weight: bold " align="center">
<b>Telelphone no.</b>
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

