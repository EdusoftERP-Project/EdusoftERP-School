<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="LoanIncomeReport.aspx.cs" Inherits="Account_LoanIncomeReport" %>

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


            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();

            GetBankList();

        });


        function GetBankList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "LoanIncomeReport.aspx/GetBankList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlBank").find("option").empty();
                    $("#ddlBank").find("option").append("<option value='0'>--All--</option>");
                    var banks = JSON.parse(msg.d);
                    $.each(banks, function (index, obj) {
                        $("#ddlBank").append("<option value='" + obj.id + "'>" + obj.name + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        };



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
                                tds += "<td style='width:5%;'align='center'>";
                                tds += msg.d[z].CollgCode;
                                tds += "</td>";
                                break;


                            case 2:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;

                            case 3:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Amount.toFixed(2);
                                tds += "</td>";
                                break;

                            case 4:
                                tds += "<td style='width:5%;  text-transform:capitalize;  font-family:Book Antiqua;'align='center' >";
                                tds += msg.d[z].SurName;
                                tds += "</td>";
                                break;


                            case 5:
                                tds += "<td style='width:5%;  text-transform:capitalize;  font-family:Book Antiqua;'align='center' >";
                                tds += msg.d[z].FatherName;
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
            // deleteRow('autocompleteTable');
            //$('#tabletotal').hide();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "', BankName:'" + $('#ddlBank')[0].value + "'}",
                url: "LoanIncomeReport.aspx/GetFeeReceipt",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    debugger;
                    // $('#autocompleteTable').dataTable().fnClearTable();
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {

                            $('#autocompleteTable').show();
                            addTableRow('#autocompleteTable', msg);
                            $('#btnview').attr('disabled', false);
                        }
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
                url: "LoanIncomeReport.aspx/ViewFile",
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








       </script>
    <input type="hidden" id="hiddenbatchid" enableviewstate="true" />
    <input type="hidden" value="Reports" class="pageHead" /> 
    <br />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >> Loan & Income(Assets) Report </span>
          <table class="data-table">
            <tr>
                <td align="center" class="pageheader" colspan="3" valign="middle">
                 <input type="radio" value="3" id="Radio1"  class="inputRadio1" name="radiobutton1"
                 onclick="window.location='../Account/LoansAdvancesRecivabalReport.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Loan Expense Report</span>&nbsp&nbsp<input type="radio"
                   value="4" id="Radio2"  class="inputRadio1" checked="checked"  name="radiobutton2"  onclick="window.location='../Account/LoanIncomeReport.aspx'" />&nbsp;&nbsp;<span style=" font-family:Book Antiqua; text-transform:capitalize;">Loan Income Report</span>
                </td>
            </tr>
        </table>

         <table class="data-table" style="width: 90%;" id="table1" align="center">
            
            <tr>
                <td align="right" style="text-transform: capitalize; font-family: Book Antiqua;">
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
                    Loan A/C No.
                </td>
                <td>
                    <select class="form-control input-sm" id="ddlBank" style="width: 150px; text-transform: capitalize;">
                        <option value="0">ALL</option>
                    </select>
                </td>
                <td></td>
                 <td></td>
            </tr>
                        <tr>
                <td>
                </td>
                <td colspan="3" align="center">
                    <input class="btn btn-github" id="btnsubmit" value="Submit" type="button" onclick="fngetdata();" />
                    <input class="btn btn-github" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="btn btn-github" id="btnclear" value="Clear" type="button" onclick="window.location='../Account/LoanIncomeReport.aspx'" />
                    <input class="btn btn-github" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomPg.aspx'" />
                </td>
            </tr>
            </table>

             <table id="autocompleteTable" class="table table-condensed" style="width: 100%;">
             <tr style="width: 70%; color:Blue;">
                <td style="width: 2%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="center">
                    Sr No
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="center">
                    Loan A/C No
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="center">
                   Name
                </td>
                <td style="width: 5%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="center">
                    Loan Amount
                </td>
                
                <td style="width: 8%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="center">
                  Received
                </td>

                <td style="width: 8%; font-weight: bold; font-size: small; text-transform:capitalize;  font-family:Book Antiqua;" align="center">
                  Balance
                </td>

                
            </tr>
        </table>

</asp:Content>

