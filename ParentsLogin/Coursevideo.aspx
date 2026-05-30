<%@ Page Title="" Language="C#" MasterPageFile="~/ParentsLogin/Student.master" AutoEventWireup="true" CodeFile="Coursevideo.aspx.cs" Inherits="ParentsLogin_Coursevideo" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
  <link href="../App_Themes/datepicker.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../App_Themes/Theme1/datePickerCalender.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css"></link>
<script type="text/javascript" language="javascript">
    $(document).ready(function () {
        debugger;
        existhlydetail("0");


    });


    function fndownload(id) {
        debugger;
        $.ajax({
            type: "POST",
            data: "{ID:'" + id + "'}",
            url: "Coursevideo.aspx/existholydetail11111111",
            contentType: "application/json; charset=utf-8",
            datatype: "json",
            success: function (msg) {
                debugger;
                
            },

            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgid').focus(); });
            }
        });
    }


    function existhlydetail(id) {
        debugger;
        $.ajax({
            type: "POST",
            data: "{ID:'" + id + "'}",
            url: "Coursevideo.aspx/existholydetail",
            contentType: "application/json; charset=utf-8",
            datatype: "json",
            success: function (msg) {
                debugger;
                if (msg.d.length > 0) {
                    deleteRow("autocompleteTable");
                    $('#autocompleteTable').show();
                    addTableRowDetails('#autocompleteTable', msg);
                }
            },

            error: function () {
                jAlert('Loading Error', 'Error Message', function (r) { $('#txtorgid').focus(); });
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
//                        case 0:
//                            tds += "<td style='width:5%;' align='center'>";
//                            tds += count;
//                            tds += "</td>";
//                            break;

                        case 1:
                            tds += "<td style='width:5%;' align='center' >";
                            tds += msg.d[z].Stream;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;' align='center' >";
                            tds += msg.d[z].BatchFor;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;' align='center' >";
                            tds += msg.d[z].ClassFor;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;' align='center' >";
                            tds += "<label  onclick='fndownload(" + msg.d[z].Stream + ")' style='color: blue;font-size: 19px;'>Download</label>";
                            tds += "</td>";
                            break;
                        case 5:
                            tds += "<td style='width:5%;' align='center' >";
                            tds += msg.d[z].Unifomrsize;
                            tds += "</td>";
                            break;
                        case 6:
                            tds += "<td style='width:25%;' align='center' >";
                            tds += msg.d[z].size;
                            tds += "</td>";
                            break;
                        case 7:
                            tds += "<td style='width:25%;' align='center' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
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
    <table align="center" class="table table-condensed table-bordered data-table" style="width: 80%;"
        id="autocompleteTable">
        <tr>
            <td style="width: 5%;" align="center">
                Sr.No.
            </td>
       
            <td style="width: 5%;" align="center">
                File Name
            </td>
            <td style="width: 5%;" align="center">
                File Formate
            </td>
          
          <td style="width: 5%;" align="center">
                Download
            </td>
             <td style="width: 5%;" align="center">
                Standard
            </td>
             <td style="width: 25%;" align="center">
               Class Name
            </td>
        
        </tr>
    </table>
</asp:Content>

