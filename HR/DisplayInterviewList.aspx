<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="DisplayInterviewList.aspx.cs" Inherits="HR_DisplayInterviewList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript" language=javascript>
    $(document).ready(function () {
        debugger;
        $('#txtstartdate').mask('99/99/9999', { placeholder: 'dd/mm/yyyy' });
        $('#txtenddate').mask('99/99/9999', { placeholder: 'dd/mm/yyyy' });
        $('#txtstartdate')[0].value = fngetDate();
        $("#txtenddate")[0].value = fngetDate();

        fngetpost();

    });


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





    function fngetpost() {
        debugger;
        $.ajax({
            type: "POST",
            url: "DisplayInterviewList.aspx/getdetails",
            data: "{}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
               	$('#ddlpost').get(0).options.length=0
               	$('#ddlpost').get(0).options[0] = new Option("Select", "0");
              	$('#ddlpost').get(0).options[1] = new Option("YYY",  "1");
				   $.each(msg.d, function(index, item) {
						$('#ddlpost').get(0).options[$('#ddlpost').get(0).options.length] = new Option(item.LeaveReason, item.ID);
					});
                
            },
            error: function (msg) {
                jAlert("Loading error", "Information message", function (r) {
                    $('#txtstartdate').focus();
                });
            }

        });
    }


    function getrecord() {
        $.ajax({
            type: "POST",

            url: "DisplayInterviewList.aspx/showlist",
            data: "{}",
            data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "', post: '" + $('#ddlpost option:selected').text() + "',selected:'" + $('#ddlisselected option:selected').text() + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                if (msg.d.length > 0) {
                    deleteRow('autocomplete');
                    $('#autocomplete').show();
                    addTableRow('#autocomplete', msg);
                }

                else {
                    jAlert("Data Not Found", "Information Message", function (r) {
                        $('#txtstartdate').focus();
                    });
                }

            },
            error: function () {
            }

        });
    }







    function addTableRow(jQtable, msg) {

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
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].Date;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].page;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].Email;
                            tds += "</td>";
                            break;


                        case 5:
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].ContactNo;
                            tds += "</td>";
                            break;

                        case 6:
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].SeatNumber;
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


    function Display() {
        debugger;
        $.ajax({
            type: "post",
            url: "DisplayInterviewList.aspx/View",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                window.open("../Reports/ReportViewer.aspx?FileName=DisplayInterviewList.html", null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
            },
            error: function () {
            }


        });
    }



</script>




<%--<span style="color:Maroon; font-family:Book Antiqua; font-size:medium;" id="spantitle">HR>>Interview List</span>--%>
<div class="header" style="background-color:#060613;color:FloralWhite;">

</div>
<div class="form">
<table class="table table-striped table-condensed data-table" id="table1" style="width:100%">
<tr>
<td align="right" class="col-sm-1"; style="width:30%">
Start Date
</td>
<td>
<input id="txtstartdate" type="text"  class="form-control input-sm"  style="width:150px; height:28px;" />
</td>
</tr>
<tr>
<td align="right" class="col-sm-1"; style="width:30%">
End Date
</td>
<td>
<input id="txtenddate" type="text"  class="form-control input-sm" style="width:150px; height:28px;" />
</td>
</tr>
<tr>
<td align="right" class="col-sm-1"; style="width:30%">
IsSelected
</td>
<td>
<select id="ddlisselected" style="width: 150px; height:30px ">
                        <option value="0">Select</option>
                        <option value="1">Y</option>
                        <option value="2">N</option>
                    </select>
</td>
</TR>
<TR>

<td align="right" class="col-sm-1"; style="width:30%">
Post
</td>
<td>
<select id="ddlpost" style="width: 150px; height:30px">
                        <option value="0">Select</option>
                    </select>
</td>
</tr>
<tr>
<td colspan="3" align="center">
<input id="Submit1" class="btn btn-primary" type="button" value="submit" onclick="getrecord();" />
<input id="download" class="btn btn-primary" type="button"style="background-color:orange" value="Display" onclick="Display();"/>
</td>
</tr>
</table>
</div>    
<table id="autocomplete" class="data-table" style="width:100%">
<tr>
<td>
Sr No.
</td>
<td>
Interview Date
</td>
<td>
Name
</td>
<td>
Post
</td>
<td>
Email ID
</td>
<td>
Contact
</td>
<td>
Selected
</td>
</tr>
</table>
</asp:Content>

