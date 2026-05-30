<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="StockReport.aspx.cs" Inherits="Stock_StockReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script type="text/javascript">


    $(document).ready(function () {
        debugger;
         fngepurchaseentry();
        GetProductName();
        $('#ddlProductName').on('change', function () {
            debugger;
            fngepurchaseentry();
        });




    });



    function GetProductName() {
        debugger;
        $.ajax({
            type: "POST",
            data: "{}",
            url: "PurchaseEntry.aspx/GetProductName1",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                $("#ddlProductName").empty();
                $("#ddlProductName").append("<option value='0'>YYY</option>");
                $.each(JSON.parse(msg.d), function (index, obj) {
                    $("#ddlProductName").append("<option value='" + obj.Id + "'>" + obj.ProductName + "</option>");
                });
            },
            error: function (msg) {
                jAlert('Product cannot be added. Try again.', 'Error Message', function (r) {
                });
            }
        });
    }










    function fngepurchaseentry() {
        $('#wait').show();
        debugger;
        $.ajax({
            type: "POST",
            url: "StockReport.aspx/GetavailableStocks",
            data: "{Id:'" + $('#ddlProductName').val() + "'}",
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;

                if (msg.d.length > 0) {
                    deleteRow('autocompleteTable');
                    $('#autocompleteTable').show();
                    $('#wait').hide();
                    addTableRow('#autocompleteTable', msg);
                    $('#autocompleteTable').show();

                }
                else {
                    deleteRow('autocompleteTable');
                    $('#autocompleteTable').hide();
                    $('#wait').hide();
                    AssignvalueTextBoxes(msg.d[0]);
                }
            },

            error: function () {

                jAlert('Loading error', 'Error message', function () {
                    $('#txtstartdate').focus();
                    $('#wait').hide();
                    return;
                });
            }

        });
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



    function addTableRow(jQtable, msg) {
        debugger;

        var table = document.getElementById(jQtable.replace('#', ''));
        jQtable = $(jQtable);

        for (var z = 0; z < msg.d.length; z++) {

            var count = table.rows.length;
            jQtable.each(function () {
                var $table = $(this);
                // Number of td's in the last table row         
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
                        //                        case 1: 
                        //                            tds += "<td style='width:25%;'align='center' >"; 
                        //                            tds += msg.d[z].strClass; 
                        //                            tds += "</td>"; 
                        //                            break; 
                        case 1:
                            tds += "<td style='width:25%;'align='left' >";
                            tds += msg.d[z].StationTo;
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:25%;'align='right' >";
                            tds += msg.d[z].Name ;
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:25%;'align='right' >";
                            tds += msg.d[z].totalbounce;
                            tds += "</td>";
                            break;
                        case 4:
                            tds += "<td style='width:25%;'align='right' >";
                            tds += msg.d[z].UserCount ;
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
            })

        }
    }
        



</script>


<%-- <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Stock >> Stock Report</span>--%>
    <div class="header" style="padding-left: 0%; background-color: #060613; display:none;">
        <table align="center" style="font-size: 16px;">
        </table>
    </div>
<table style="width: 100%;" class="data-table" id="tableAddition" align="center" border="0">
         <tr>
         <td style="vertical-align: middle; text-align: right; width: 7%;">
               Product :
                <label style="color:Red; font-size:small; vertical-align:middle;">*</label>
            </td>
            <td style="vertical-align: middle; text-align: right;width: 10%;">
                     <select style=" width:30%;" class="form-control input-sm" id="ddlProductName">
                    <option value="0" selected>YYY</option>
                </select>
            </td>
    </table>
     <table id="autocompleteTable" class="table table-condensed table-bordered data-table"   align="center" style="width: 80%; font-family:Book Antiqua; display: none;">
        <thead>
            <tr style="color:Blue; font-weight:bold;">
                <td style="width: 5%;" align="center">
                    Sr No.
                </td>
             <%--   <td style="width: 5%;" align="center">
                  Product ID
                </td>--%>
               <td style="width: 5%;" align="left">
                  Product Name
                </td>
                 <td style="width: 5%;" align="left">
                   Total Quantity
                </td>
                <td style="width: 5%;" align="left">
                   Issued Quantity
                </td>
                 <td style="width: 5%; color:Red" align="left">
                   Available Quantity
                </td>
                
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
      <div align="center" id="wait" style="display: none;">
        <div  style="text-align: center;width: 2px; vertical-align: middle;height: 5px; font-family: Verdana; color: #000000;
            position: absolute; top: 45%; left: 40%;right: 40%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../img/loading_wait.gif"  width="420" height="200" alt="Processing" />

        </div>
    </div>
</asp:Content>
