<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="Profitandlossstatment.aspx.cs" Inherits="Account_Profitandlossstatment" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>
    <link href="http://code.jquery.com/ui/1.10.2/themes/smoothness/jquery-ui.css" rel="Stylesheet">
    </link>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <link href="../App_Themes/StyleSheet.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jquery.maskedinput/1.4.1/jquery.maskedinput.js"></script>
    <style>
        .data-table
        {
            font-family: Book Antiqua;
        }
        
        .table table-condensed
        {
            font-family: Book Antiqua;
        }
    </style>
    <style type="text/css">
        .fancybox-custom .fancybox-skin
        {
            box-shadow: 0 0 50px #222;
        }
        .style1
        {
            width: 15%;
        }
    </style>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            // $('#tabletotal').show();


            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();

            GetBankList();

        });


        function GetBankList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "Profitandlossstatment.aspx/GetExpList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlBank").find("option").empty();
                    $("#ddlBank").find("option").append("<option value='0'>--SELECT--</option>");
                    var banks = JSON.parse(msg.d);
                    $.each(banks, function (index, obj) {
                        $("#ddlBank").append("<option value='" + obj.ID + "'>" + obj.PettyCashType + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        };




       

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

            }
        }



        function addTableRow(jQtable, msg) {
            debugger;
            var name = "Expense Amount";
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
                                tds += "<td style='width:5%;'align='left'>";
                                tds += msg.d[z].CollgCode;
                                tds += "</td>";
                                break;
                            case 1:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].FatherOccupation;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Name1;
                                tds += "</td>";
                                break
                            case 4:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].Address;
                                tds += "</td>";
                                break
                            case 5:
                                tds += "<td style='width:5%;'align='right' >";
                                tds += msg.d[z].FatherName;
                                tds += "</td>";
                                break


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
        function fngetdata() {
            debugger;
            if ($('#ddlBank').val() == "0" || $('#ddlBank').val() == 0) {
                jAlert('Section not selected', 'Alert!!', function (r) {
                    $('#ddlBank').focus();
                });
                return;
            }
            $('#wait').show();
            deleteRow('autocompleteTable');           
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "', BankName:'" + $('#ddlBank option:selected').val() + "'}",
                url: "Profitandlossstatment.aspx/GetFeeReceipt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != "null" && msg.d != null && msg.d != [] && msg.d != "[]") {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#wait').hide();
                                $('#btnview').prop('disabled', null);
                                $('#btndownload').prop('disabled', null);                            
                                $('#autocompleteTable').show();
                                addTableRow('#autocompleteTable', msg);                                                           
                                $("#btnview").attr("disabled", false);
                            } else {
                                jAlert('Record not found', 'Information Message', function (r) {
                                    $('#wait').hide();
                                });
                            }
                        } else {
                            jAlert('Record not found', 'Information Message', function (r) {
                                $('#wait').hide();
                            });
                        }
                    } else {
                        jAlert('Record not found', 'Information Message', function (r) {
                            $('#wait').hide();
                        });
                    }
                },
                error: function (msg) {

                }
            });
        }


        function ShowmodaldialogueBox() {
            debugger;
            $('#wait').show();
            $.ajax({
                type: "POST",
                data: "{feetype:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                url: "Profitandlossstatment.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    if ($('input[name="Chknewupdate"]:checked').val() == "1")
                        ($('input[name="Chknewupdate"]:checked').val() == "11")
                    window.open('../Reports/ReportViewer.aspx?FileName=profitandlossRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }


        function fngetdataexcel() {
            $('#wait').show();
            debugger;
            window.location = 'Profitandlossstatment.aspx?Heading=Profit And Loss Statement&Name=Profit And Loss Statement';
            $('#wait').hide();
        }

        function fnBatchDisplay() {
            $.ajax({
                type: "POST",
                url: "Profitandlossstatment.aspx/createhtml",
                data: JSON.stringify({ dtsb: $('#autocompleteTable').html(), FileName: 'Profitandlossstatment', HearderName: 'Profit And Loss Statement' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=Profitandlossstatment.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (xhr, status, error) {
                    console.error("Error:", error);
                    console.log("Response:", xhr.responseText);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function fnBatchExcel() {
            $.ajax({
                type: "POST",
                url: "Profitandlossstatment.aspx/createExcel",
                data: JSON.stringify({ dtsb: $('#autocompleteTable').html(), FileName: 'Profitandlossstatment', HearderName: 'Profit And Loss Statement' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () { window.open('../reportfiles/Profitandlossstatment.xls', '_blank'); },
                error: function (xhr, status, error) {
                    console.error("Error:", error);
                    console.log("Response:", xhr.responseText);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#btnsubmit').attr('disabled', 'disabled');
                }
            });
        }

    </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <input type="hidden" value="Reports" class="pageHead" />    
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >>Profit & Loss Statement </span>  
    <table class="data-table" style="width: 80%;" id="table1" align="center">
        <tr>
            <td align="right" style="text-transform: capitalize;width:32%; font-family: Book Antiqua;">
                Start Date&nbsp;&nbsp;
            </td>
            <td style="width: 10%;">
                <input id="txtstartdate" onfocus="" onblur="" class="form-control input-sm dateInput" style="width: 150px;" />
            </td>
            <td align="left" style="text-transform: capitalize; font-family: Book Antiqua;">
                End Date&nbsp;&nbsp;
            </td>
            <td style="width:44%;">
                <input id="txtenddate" onfocus="" onblur="" class="form-control input-sm dateInput" style="width: 150px;" />
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                text-transform: capitalize; font-family: Book Antiqua;">
                Section
            </td>
            <td>
                <select class="form-control input-sm" id="ddlBank" style="width: 150px; text-transform: capitalize;">
                    <option value="0">--SELECT--</option>
                </select>
            </td>          
        </tr>
        <tr>           
            <td colspan="4" align="center">
                <input class="btn btn-github" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                <input class="btn btn-primary" id="btnview" value="Display Records" type="button" disabled="disabled" onclick="fnBatchDisplay();"/>                  
                    <input class="btn btn-primary" id="btndownload" value="Download File" type="button" onclick="fnBatchExcel();" disabled="disabled"/>             
                <input class="btn btn-github" id="btnclear" value="Clear" type="button" onclick="window.location.reload();" />
                <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
            </td>
        </tr>
    </table>
    <table id="autocompleteTable" class="data-table" style="width: 100%;">
        <tr style="width: 100%; color: Blue;">
            <td style="width: 2%; font-weight: bold; font-size: small; text-transform: capitalize;
                font-family: Book Antiqua;" align="center">
                Expense
            </td>
            <td style="width: 5%; font-weight: bold; font-size: small; text-transform: capitalize;
                font-family: Book Antiqua;" align="center">
                Expense SubTotal
            </td>
            <td style="width: 5%; font-weight: bold; font-size: small; text-transform: capitalize;
                font-family: Book Antiqua;" align="center">
                Expense Total
            </td>
            <td style="width: 2%; font-weight: bold; font-size: small; text-transform: capitalize;
                font-family: Book Antiqua;" align="center">
                Incomes 
            </td>
            <td style="width: 5%; font-weight: bold; font-size: small; text-transform: capitalize;
                font-family: Book Antiqua;" align="center">
                Incomes SubTotal
            </td>
            <td style="width: 5%; font-weight: bold; font-size: small; text-transform: capitalize;
                font-family: Book Antiqua;" align="center">
                Incomes Total
            </td>
        </tr>
    </table>
</asp:Content>
