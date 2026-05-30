<%@ Page Title="" Language="C#" MasterPageFile="~/TeachersLogin/TeacherMaster.master" AutoEventWireup="true" CodeFile="StudentNotification.aspx.cs" Inherits="TeachersLogin_StudentNotification" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
         <style type="text/css">
        .form_label
        {
            text-transform: capitalize;
            text-align: right;
            color: #3773AF;
            font-family: Verdana;
            font-size: 0.95em;
            font-weight:bold;
        }
        .form_value
        {
            text-transform: uppercase;
            font-family: Verdana;
            font-size: 0.95em;
            color: black;
        }
        .table_value
        {
            text-transform: capitalize;
            text-align: center;
            font-family: Verdana;
            font-size: 0.95em;
            font-weight:bold;
            color: black;
        }
        .table_label
        {
            text-transform: uppercase;
            font-family: Verdana;
            font-size: 0.95em;
        }
        table
        {
            border-collapse: collapse;
        }
    </style>
<script type="text/javascript" language="javascript">

    $(document).ready(function () {
        debugger;
           //  var studcode = <%=Session["StudentCode"]%>;
          //  var AcadmicCode = <%=Session["Year"]%>;
        existhlydetail("0");
    });


    function existhlydetail(id) {
        debugger;
        $.ajax({
            type: "POST",
            data: "{ID:'" + id + "'}",
            url: "StudentNotification.aspx/existholydetail",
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
                    tds = "<tr class='odd' >";
                else
                    tds = "<tr class='even'>";

                for (var i = 0; i < n; i++) {
                    switch (i) {
                        case 0:
                            tds += "<td style='width:5%;' align='center' class='table_value'>";
                            tds += count;
                            tds += "</td>";
                            break;
                        case 1:
                            tds += "<td style='width:5%;' align='center' class='table_value'>";
                            tds += msg.d[z].BatchFor;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;' align='center' class='table_value'>";
                            tds += msg.d[z].Access;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;' align='center'  class='table_value'>";
                            tds += msg.d[z].ClassGroup;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:5%;' align='center' class='table_value' >";
                            tds += msg.d[z].Name;
                            tds += "</td>";
                            break;

                        case 5:
                            tds += "<td style='width:5%;' align='center' class='table_value'  >";
                            tds += msg.d[z].Address;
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
<html>
<table align="center" class="table table-condensed table-bordered data-table" style="width: 80%;"
        id="autocompleteTable">
        <tr  style="text-align: center; background-color: Silver; color: #000000; height: 20px;"
                class="table_label">
            <td style="width: 5%;" align="center">
                Sr.No.
            </td>
            <td style="width: 5%;" align="center">
               Date
            </td>
            <td style="width: 10%;" align="center">
                Standard
            </td>
            <td style="width: 10%;" align="center"> 
                Division
            </td>
            <td style="width: 10%;" align="center">
                Student Code
            </td>
           <td style="width: 10%;" align="center">
                 Notice
            </td>
              
          
        </tr>
    </table></html>
    
</asp:Content>
