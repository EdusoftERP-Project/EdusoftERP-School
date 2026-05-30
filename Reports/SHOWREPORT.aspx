<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="SHOWREPORT.aspx.cs" Inherits="Reports_SHOWREPORT" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<%--=============================================================javascript=================================================================================--%>
<script type="text/javascript">
    $(document).ready(function () {
        fninsert();
        fngetbatchcode("3");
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

    });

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



    function fngetStudentCode(control) {
        $.ajax({
            type: "POST",
            url: "../Home/Announcement.aspx/GetStudentCode_Newwithstudencode",
            data: "{isCondition:24,surname:'" + control + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
             
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');

                            $('#ddlbatch').children('option').remove();
                            $("#ddlbatch").append("<option>" + (LTrim(RTrim(loc_array[7]))).toUpperCase() + "</option>");

                            $('#ddlclass').children('option').remove();
                            $("#ddlclass").append("<option>" + (LTrim(RTrim(loc_array[6]))).toUpperCase() + "</option>");

                            $('#ddldivision').children('option').remove();
                            $("#ddldivision").append("<option>" + (LTrim(RTrim(loc_array[8]))).toUpperCase() + "</option>");
                            return false;
                        }
                    });
            },
            error: function (msg) {
                jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                });
                return;
            }
        });
    }


    //function fninsert() {
    //    debugger;
    //    $('#wait').show();
    //    $.ajax({
    //        type: "POST",
    //        data: "{Section:'" + $('#ddlbatch option:selected')[0].value + "',Standard:'" + $('#ddlclass option:selected')[0].value + "'}",
    //        url: "SHOWREPORT.aspx/InsertUpdate",
    //        contentType: "application/json; charset=utf-8",
    //        dataType: "json",
    //        success: function (msg) {
    //            debugger;
    //            if (msg != "null" && msg != null) {
    //                if (msg.d != "null" && msg.d != null) {
    //                    if (msg.d.length > 0) {
    //                        deleteRow('autocompleteTable1');
    //                        addTableRow('#autocompleteTable1', msg);
    //                        $("#wait").hide();
    //                    }
    //                    else {
    //                        $("#wait").hide();
    //                        jAlert('Record not found.', 'Information Message', function (r) {
                              
    //                        });
    //                    }
    //                }
    //            }
    //        },
    //        error: function (msg) {
    //            alert(msg.d);
    //            $("#wait").hide();
    //        }
    //    });
    //}
    function fninsert() {
        debugger;
        $('#wait').show();
        $.ajax({
            type: "POST",
            data: "{}",
            url: "SHOWREPORT.aspx/InsertUpdate",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                if (msg != "null" && msg != null) {
                    if (msg.d != "null" && msg.d != null) {
                        if (msg.d.length > 0) {
                            deleteRow('autocompleteTable1');
                            addTableRow('#autocompleteTable1', msg);
                            $("#wait").hide();
                        }
                        else {
                            $("#wait").hide();
                            jAlert('Record not found.', 'Information Message', function (r) {

                            });
                        }
                    }
                }
            },
            error: function (msg) {
                alert(msg.d);
                $("#wait").hide();
            }
        });
    }
    function addTableRow(jQtable, msg) {
        debugger;
        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);
        for (var z = 0; z < msg.d.length; z++) {
            var count = table.rows.length;
            jQtable.each(function () {
                var $table = $(this);
                var n = 12;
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
                            tds += "<td style='width:8%;'align='center' >";
                            tds += msg.d[z].Date;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:8%;'align='center' >";
                            if (count == '1')
                            tds += msg.d[z].BatchCode; 
                            else{
                               tds += '-'; 
                               }
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:7%;'align='center' >";
                            if (count == '1')
                                tds += msg.d[z].ClassFor;
                            else {
                                tds += '-';
                            }

                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:8%;'align='center' >";
                            tds += msg.d[z].Semester;
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:7%;'align='center' >";
                            tds += msg.d[z].Division;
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

</SCRIPT>
<%--=============================================================html=================================================================================--%>
 <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
            Mobile App >> Hide Show Result Report </span>


     <div class="header" style="padding-left:0px;color:White; " >
     <center>
  <input type="radio" value="1" id="Radio1"  class="inputRadio"  onclick="window.open('../Entry/ShowResult.aspx','_self');"name="Chknewupdate" />
  &nbsp;&nbsp;ASSIGN&nbsp;&nbsp;&nbsp;&nbsp;
 
         <input type="radio" value="2"
                id="Radio5" class="inputRadio" checked="checked"  onclick="window.open('../Reports/SHOWREPORT.aspx','_self');" name="Chknewupdate" />&nbsp;&nbsp; 
        REPORT&nbsp;&nbsp;&nbsp;&nbsp;</center>
        </div>

              <table class="data-table" id="table1" style="display:none;">
            <tr>
               <td class="Label" align="right" style="width: 40%; ">
                  <b> Section</b>&nbsp;&nbsp;<br />
                  </td>
                <td>
                    <select id="ddlbatch" class="form-control input-sm" style="width: 140px;">
                     <option value="select">Select</option>
                    </select>
                </td>
                </tr>
                  <tr>
               <td class="Label" align="right" style="width: 40%; ">
                  <b> Standard</b>&nbsp;&nbsp;<br />
                    </td>
                <td>
                    <select id="ddlclass" class="form-control input-sm" style="width: 140px;">
                     <option value="select">Select</option>
                    </select>
                </td>
                </tr>
                
                </table>
                    <table class="data-table" id="table5" style="display:none;">
                    <tr id="trbutton">
                    <td colspan="4" align="center">
                    <input type="button" id="btnSubmit" class="btn btn-primary" value="Submit" onclick="fninsert();"/>
                    <input type="button" id="btnClear" class="btn btn-info" value="Clear" onclick="window.location.reload();"/>
                    <input type="button" id="btnexit" class="btn btn-danger" value="Exit" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
             <table class="data-table" id="autocompleteTable1" style=" text-align:center;">
             <tr style=" text-align:center; font-weight:bold; color:Blue;">
             <td> Sr No</td>
               <td>Date</td>
             <td>Section</td>
             <td>Class</td>
             <td>Semester</td>
             <td>Is Show</td>
             
             </tr>
             </table>
</asp:Content>

