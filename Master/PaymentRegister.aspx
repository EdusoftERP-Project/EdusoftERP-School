<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="PaymentRegister.aspx.cs" Inherits="PaymentRegister" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


<script type="text/javascript" language="javascript">

//    $(document).reday(function () {
//        $('#txtstartdate').mask('99/99/9999', { placeholder: 'dd/mm/yyyy' });
//        $('#txtenddate').mask('99/99/9999', { placeholder: 'dd/mm/yyyy' });
//        $('#txtstartdate')[0].value = fngetDate();
//        $('#txtenddate')[0].value = fngetDate();

//    });

    $(document).ready(function () {
        $('#txtstartdate').mask('99/99/9999', { placeholder: 'dd/mm/yyyy' });
        $('#txtenddate').mask('99/99/9999', { placeholder: 'dd/mm/yyyy' });
        $("#txtstartdate")[0].value = fngetDate();
        $('#txtenddate')[0].value = fngetDate();
    });
    function fnpaymentinsert() {
        debugger;
        $.ajax({
            type: "post",
            url: "PaymentRegister.aspx/paymentdisplay",
            data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "'}",
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                debugger;
                deleteRow('autocompleteTable');
                addTableRow('#autocompleteTable', msg);
            },
            error: function (msg) {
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
                            tds += (msg.d[z].Title).toUpperCase();
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].Date;
                            tds += "</td>";
                            break;

                        case 3:
                            tds += "<td style='width:20%;'align='left' >";
                            tds += msg.d[z].GrandTotal +'.00' ;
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




    function fndisplay() {
        debugger;
        $.ajax({
            type: "post",
            url: "PaymentRegister.aspx/fileview",

            contentType: "application/json;charset=utf-8",
            dataType: "json",
            success: function (msg) {
                window.open('../Reports/ReportViewer.aspx?filename=PaymentRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes'); 
            },
            error: function (msg) {
            }

        });

    }



</script>











<span style="color: maroon; font-family: Book Antiqua; font-size:medium;" id="SpanTitle">
         Reports >> Payment Register</span>
        <div class="header" style="padding-left:0%;background-color:#060613">
        <table align="center" style="font-size: 16px;">
        
           </table>
           </div>


<div class="form">
<table class="data-table" id="table1">
<tr>
<td class="Label" align="right" style="width: 40%;">
Start Date
</td>
<td align="left" style="width: 354px">
<input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText"
                        style="width: 133px" />
</td>
</tr>
<tr>
<td class="Label" align="right" style="width: 40%;">
End Date
</td>
<td align="left" style="width: 354px">
<input id="txtenddate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="inputText" style="width:133px"/>
</td>
</tr>



<tr>
<td colspan="4" align="center">

<input type="button" id="btnsubmit" class="button" value="Submit" onclick="fnpaymentinsert();"/>
<input type="button btn-danger" id="btnclear" class="button" value="clear" onclick="fnclear();" />
<input type="button"style="background-color:orange" id="btndisplay" class="button" value="display" onclick="fndisplay();"/>
<input type="button" id="btnexit" class="button" value="Exit" onclick="window.location='../Home/HomeDashboard'"/>
</td>
</tr>



</table>

<table id="autocompleteTable" class="data-table" style="width: 100%;">
<tr>
<td>
Sr No
</td>
<td>
Vendor Name
</td>
<td>
Date
</td>
<td>
Amount
</td>
</tr>
</table>

</div>


</asp:Content>

