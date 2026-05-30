<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="OverAllExpenseReport.aspx.cs" Inherits="Account_OverAllExpenseReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-1.7.1.min.js" type="text/javascript"></script>
    <script src="../Javascript/jquery-ui-1.8.9.custom.min.js" type="text/javascript"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script src="../Javascript/jquery.ajax_upload.0.6.min.js" type="text/javascript"></script>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />   
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <script src="../Javascript/jquery.inputmask.js" type="text/javascript"></script>

<link href="http://code.jquery.com/ui/1.10.2/themes/smoothness/jquery-ui.css" rel="Stylesheet"></link>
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
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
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

            $('#wait').hide();
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();

            // GetBankList();



            $("#ddlsection").on("change", function () {
                debugger;
                if ($("#ddlsection").val() != "0") {
                    $.ajax({
                        type: "POST",
                        data: "{BankId: '" + $('#ddlsection option:selected').val() + "'}",
                        url: "OverAllExpenseReport.aspx/GetExpList",
                        contentType: "application/json;charset=utf-8",
                        dataType: "json",
                        success: function (msg) {
                            debugger;
                           // $("#ddlBank").find("option").empty();
                            $('#ddlBank').empty();
                            $('#ddlBank').append("<option value='0'>YYY</option>");
                            var branch = JSON.parse(msg.d);
                            $.each(branch, function (index, obj) {
                                $("#ddlBank").append("<option value='" + obj.Expenditure_code + "'>" + obj.Expenditure_Name + "</option>");
                            });
                        },
                        error: function (msg) {
                            console.log(msg);
                        }
                    });
                }
            });





        });







        function addTableRow(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length - 1; z++) {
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
                            case 1:
                                tds += "<td style='width:5%;'align='left'>";
                                tds += msg.d[z].CollgCode;
                                tds += "</td>";
                                break;

                            case 2:
                                tds += "<td style='width:25%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:5%;color:green;'align='right' >";
                                tds += msg.d[z].Amount.toFixed(2);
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
                            case 1:
                                tds += "<td style='width:50%;'align='left'>";
                                tds += msg.d[z].CollgCode;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:25%;text-transform: uppercase;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:5%;color:green;'align='right' >";
                                tds += msg.d[z].Amount.toFixed(2);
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
        function fngetdata() {
            debugger;
            $('#wait').show();
            deleteRow('autocompleteTable');
            $('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" +  $('#txtenddate')[0].value + "', BankName:'"   + $('#ddlBank option:selected').val()   + "',Section:'" + $('#ddlsection option:selected').val() + "'}",
                url: "OverAllExpenseReport.aspx/GetFeeReceipt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    // $('#autocompleteTable').dataTable().fnClearTable();
                    if (msg.d != "null" && msg.d != null && msg.d != [] && msg.d != "[]") {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                $('#btnview').prop('disabled', null);
                                $('#btndownload').prop('disabled', null);
                                $('#tabletotal').show();
                                $('#autocompleteTable').show();
                                addTableRow('#autocompleteTable', msg);
                                $('#tdamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee.toFixed(2);
                                $('#wait').hide();
                                // $('#btnview').attr('disabled' false)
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
                    $('#wait').hide();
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
        function ShowmodaldialogueBox() {
            debugger;
            $('#wait').show();
            $.ajax({
                type: "POST",
                data: "{feetype:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                url: "PaidfeeReport.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    if ($('input[name="Chknewupdate"]:checked').val() == "1")
 
            ($('input[name="Chknewupdate"]:checked').val() == "11")
                        window.open('../Reports/ReportViewer.aspx?FileName=BusPaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }



        function GetBankList1() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "OverAllExpenseReport.aspx/GetExpList1",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlsection").find("option").empty();
                    $("#ddlsection").find("option").append("<option value='0'>--All--</option>");
                    var banks = JSON.parse(msg.d);
                    $.each(banks, function (index, obj) {
                        $("#ddlsection").append("<option value='" + obj.ID + "'>" + obj.PettyCashType + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        };

        GetBankList1();



        function ShowmodaldialogueBox() {
            debugger;
            $('#wait').show();
            $.ajax({
                type: "POST",
                data: "{}",
                url: "OverAllExpenseReport.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {

                    window.open('../Reports/ReportViewer.aspx?FileName=DancePaidfeeRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function () {
                    //$('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }



        function fnBatchDisplay() {
            $.ajax({
                type: "POST",
                url: "OverAllExpenseReport.aspx/createhtml",
                data: JSON.stringify({ dtsb: ($('#autocompleteTable').html() + $('#tabletotal').html()), FileName: 'OverAllExpenseReport', HearderName: 'OverAllExpense Report' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=OverAllExpenseReport.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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
                url: "OverAllExpenseReport.aspx/createExcel",
                data: JSON.stringify({ dtsb: ($('#autocompleteTable').html() + $('#tabletotal').html()), FileName: 'OverAllExpenseReport', HearderName: 'OverAllExpense Report' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () { window.open('../reportfiles/OverAllExpenseReport.xls', '_blank'); },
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
    <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >>Expense Report (Overall) </span>
        <br />
         <br />

         <table class="data-table" style="width: 80%;" id="table1" align="center">
            
            <tr>
                <td align="right" style="text-transform: capitalize;width:32%; font-family: Book Antiqua;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="" onblur="" class="form-control input-sm" style="width: 150px;" />
                </td>
                <td align="right" style="text-transform: capitalize; font-family: Book Antiqua;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="" onblur="" class="form-control input-sm" style="width: 150px;" />
                </td>
            </tr>
            <tr>
                 <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                    text-transform: capitalize; font-family: Book Antiqua;">
                    Account Holder
                </td>
                <td>
                    <select class="form-control input-sm" id="ddlsection" style="width: 150px; text-transform: capitalize;">
                        <option value="0">YYY</option>
                    </select>
                </td>


                <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                    text-transform: capitalize; font-family: Book Antiqua;">
                    Expense Type
                </td>
                <td>
                    <select class="form-control input-sm" id="ddlBank" style="width: 150px; text-transform: capitalize;">
                        <option value="0">YYY</option>
                    </select>
                </td>
   
            </tr>
                        <tr>              
                <td colspan="4" align="center">
                    <input class="btn btn-github" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                     <input class="btn btn-primary" id="btnview" value="Display Records" type="button" disabled="disabled" onclick="fnBatchDisplay();"/>                  
                    <input class="btn btn-primary" id="btndownload" value="Download File" type="button" onclick="fnBatchExcel();" disabled="disabled"/>  
                    <input class="btn btn-github" id="btnclear" value="Clear" type="button" onclick="window.location.reload();" />
                    <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
            </table>

             <table id="autocompleteTable" class="data-table" style="width: 70%;">
             <tr style="width: 70%; color:Blue;">
                <td style="width: 2%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="center">
                    Sr No
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="center">
                    Expense Type
                </td>
                   <td style="width: 5%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="center">
                   Section Name
                </td>

                <td style="width: 5%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="center">
                   Amount
                </td>
            </tr>
        </table>

                 <table style="display: none; float: center;" id="tabletotal">
            <tr> <td colspan="4" style="width: 10.8%;text-align:center; font-weight: bold; font-size: normal; text-transform:capitalize;  font-family:Book Antiqua;">
                    Total Amount&nbsp;:&nbsp;<span id="tdamount" style="color:green;">&nbsp; 0</span>
                </td>
                
            </tr>
        </table>


</asp:Content>

