<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PassandPromoted.aspx.cs" Inherits="Document_PassandPromoted" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script>
    $(document).ready(function (r) {
        fngetbatchcode("1");
        $('#ddlbatch').val("0");
        $('#ddlbatch').bind('change', function () {
          
            if ($(this).val() != "0") {
                fngetStandard($('#ddlbatch option:selected').text());
            }
        });
        $('#ddlclass').bind("change", function () {
            if ($(this).val() != "0") {
                fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
            }
        });

        $('#ddlbatch').focus();
     
    });

    function GetSdetails() {
        debugger;
        $.ajax({
            type: "POST",
            url: "PassandPromoted.aspx/getdetials",
            data: "{batch:'" + $('#ddlbatch option:selected').text() + "',std:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                    deleteRow('table2');
                    addTableRow('#table2', msg);
                    $('#table2').show();
                    $('#btndisplay').attr('disabled', false);
                    
                }


            },
            error: function (msg) { }
        });
    }

    function getoflastsemester() {
        debugger;
        $.ajax({
            type: "POST",
            url: "PassandPromoted.aspx/getoflastsemester",
            data: "{batch:'" + $('#ddlbatch option:selected').text() + "',std:'" + $('#ddlclass option:selected').text() + "',division:'" + $('#ddldivision option:selected').text() + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                    if (msg.d == "2") {
                        GetSdetails();
                    }
                   
                }

                else {
                    jAlert('Second Semester Result have not being declared', 'Information Message', function (r) {
                        $('#ddlbatch').focus();
                    });
                    return;
                }
            },
            error: function (msg) { }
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
                            tds += "<td style='width:10%;' align='center'>";
                            tds += msg.d[z].RollNumber;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:10%;' align='center'>";
                            tds += msg.d[z].GRNumber;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:10%;' align='left'>";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:20%;' align='center'>";
                            tds += msg.d[z].BirthDate;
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
        debugger;
        $.ajax({
            type: "POST",
            url: "PassandPromoted.aspx/View",

            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function () {
                debugger;

                window.open('../Reports/ReportViewer.aspx?FileName=PassedAndPromotedList.html', null, 'status:no;dialogWidth:1024px;dialogHeight:620px;dialogHide:true;help:no;scroll:yes');
            },
            error: function () {
     
                $('#btndispaly').attr('disabled', 'disabled');
            }
        });

    }
</script>
<input type="hidden" id="hiddenBatchID" enableviewstate="true" />
    <input type="hidden" id="hiddenSubjectCode" enableviewstate="true" />
    <span style="color:maroon; font-family:Book Antiqua;font-size:medium;" id="SpanTitle">Examination >> Passed And Promoted Student List</span>

    <div class="form">
    <table id="table1" class="data-table" style="width:100%; font-family:Book Antiqua">
    <tr>
    <td class="col-sm-2" align="right" style="width:45%;">
    Section&nbsp;&nbsp;
    </td>
              <td align="left" colspan="3">
                    <select id="ddlbatch" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
    </tr>
      <tr>
                <td class="col-sm-2" align="right" style="width: 45%;">
                    Standard&nbsp;&nbsp;
                </td>
                <td align="left" colspan="3">
                    <select id="ddlclass" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>

                <tr>
                <td class="col-sm-2" align="right" style="width: 45%;">
                    Division&nbsp;&nbsp;
                </td>
                <td align="left" colspan="3">
                    <select id="ddldivision" style="width: 150px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
                   <tr>
                <td colspan="4" align="center">
                    <input class="button" id="btnsubmit" value="Submit" type="button" onclick="getoflastsemester();" />
                    <input class="button" id="btndisplay" value="Display" type="button" onclick="display();" disabled="disabled" />
                    <input class="button" id="btnclear" value="Clear" type="button" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
    
    </table>
       <table class="data-table" id="table2" style="width:90%;font-size: 13px; display:none; font-family:Book Antiqua">
            <tr style="color:Blue">
                <td class="Label" style="width:5%;"align="center">
                  <b>  Sr No</b>
                </td>
                <td class="Label" style="width:5%"align="center">
                   <b>Roll NO</b>
                </td>
                <td class="Label" style="width:5%"align="center">
                   <b> G.R. NO</b>
                </td>
                <td class="Label" style="width:25%" align="center">
                   <b> Student's Name</b>
                </td>
         
                <td class="Label" style="width:13%" align="center">
                    <b>D.O.B</b>
                </td>
          
            </tr>
        </table>
    </div>
</asp:Content>

