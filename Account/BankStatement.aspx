<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
    AutoEventWireup="true" CodeFile="BankStatement.aspx.cs" Inherits="Accounts_BankStatement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        .style1
        {
            width: 18%;
        }
        .style2
        {
            text-transform: uppercase;
            width: 10%;
        }
        .style3
        {
            position: relative;
            min-height: 1px;
            float: left;
            text-transform: uppercase;
            width: 18%;
            padding-left: 15px;
            padding-right: 15px;
            margin-left: 20px;
        }
        .ui-menu
        {
            list-style: none;
            padding: 2px;
            margin: 0;
            display: block;
            float: left;
        }
        .ui-menu .ui-menu
        {
            margin-top: -3px;
        }
        .ui-menu .ui-menu-item
        {
            margin: 0;
            padding: 0;
            zoom: 1;
            float: left;
            clear: left;
            width: 100%;
        }
        .ui-menu .ui-menu-item a
        {
            text-decoration: none;
            display: block;
            padding: .2em .4em;
            line-height: 1.5;
            zoom: 1;
        }
        .ui-menu .ui-menu-item a.ui-state-hover, .ui-menu .ui-menu-item a.ui-state-active
        {
            font-weight: normal;
            margin: -1px;
        }
         .even{background-color:#E5E4E2}
         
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

    </style>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            GetAY();
           GetBankList();

            $('#ddlBank').on('change', function () {
                GetBranches();
            });


            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            // $('#tabletotal').show();


            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();
            $("#btnDisplay").click(function () {
                debugger;
                if ($('#ddlBank').val() == "0" || $('#ddlBank').val() == 0) {
                    jAlert('Bank name not selected', 'Alert!!', function (r) {
                        $('#ddlBank').focus();
                    });
                    return;
                }
                if ($("#ddlBranch").val() == "0") {
                    jAlert('Branch name required.', 'Alert!!', function (r) {
                        $('#ddlBranch').focus();
                    });
                    return;
                }
                if ($("#ddlAccountNo").val() == "0") {
                    jAlert('Account Number  required.', 'Alert!!', function (r) {
                        $('#ddlAccountNo').focus();
                    });
                    return;
                }
                deleteRow('tblDisplayAccount');
                deleteRow('tabletotal');                
                $.ajax({
                    type: "POST",
                    data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "', BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $("#ddlBranch").val() + "', AccountId: '" + $("#ddlAccountNo").val() + "'}",
                    url: "BankStatement.aspx/GetAccountsDetails",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {

                        if (msg.d != "null" && msg.d != null && msg.d != [] && msg.d != "[]") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    $('#btnview').prop('disabled', null);
                                    $('#btndownload').prop('disabled', null);                                    
                                    var data = JSON.parse(msg.d);
                                    var closingBalance = 0;
                                    var count = 0;
                                    var total = 0;
                                    var total1 = 0;
                                    var total2 = 0;
                                    var creditAmount = 0;
                                    var TotalPreviousBalacne2 = 0;
                                    var ciunt1 = count + 1;
                                    $("#tblDisplayAccount").find("tbody").empty();
                                    $('#tabletotal').show();
                                    //   $('#tdamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee;
                                    var countpp = 1;
                                    $.each(data, function (index, obj) {

                                        debugger;
                                        var Openingbal = 0;
                                        if (countpp == "1") {
                                            var pp = (obj.totalamountpp);
                                            countpp++;
                                        }
                                        else {
                                            var pp = 0;
                                        }
                                        // var ciunt1 = count + 2;
                                        var debitAmount = (obj.TransactionType == "1" ? 0 : (obj.Amount));
                                        creditAmount = (obj.TransactionType == "1" ? (obj.Amount) : 0);

                                        if (ciunt1 == 1) {
                                            var Openingbal = (obj.TransactionType == "1" ? (obj.OpeningBalance) : 0)
                                            ciunt1 += 1;
                                        }
                                        var currBalance = 0;
                                        if (debitAmount > creditAmount) {
                                            currBalance = Math.abs(debitAmount - creditAmount);
                                            closingBalance = closingBalance - currBalance + pp;
                                            total2 += currBalance
                                            total = total1 - total2

                                        }
                                        else {

                                            currBalance = Math.abs(debitAmount - creditAmount);
                                            closingBalance = closingBalance + currBalance + pp
                                            total1 += currBalance;
                                            // total += closingBalance;
                                            total = total1 - total2

                                        }
                                        debugger;

                                        var paymentmode = "";


                                        if (obj.TransactionType == "1" && obj.TransactionMode == "-1") {
                                            paymentmode = (obj.TransactionType == "1" ? ((obj.TransactionMode == "-1" ? "-" : " By Cheque")) :
                                                (obj.TransactionType == "1" ? ((obj.TransactionMode == "1" ? "By Cash" : "BY Cheque")) :
                                                    (obj.TransactionType == "3" ? ((obj.TransactionMode == "1" ? "(Trf) By Cash" : "(Trf) By Cheque")) :
                                                        ((obj.TransactionMode == "1" ? "By Cash" : "By Cheque")))));
                                        }

                                        else if (obj.TransactionType == "1" && obj.TransactionMode == "3") {
                                            paymentmode = (obj.TransactionType == "1" ? ((obj.TransactionMode == "3" ? "By Online" : "By Cheque")) :
                                                ((obj.TransactionMode == "1" ? "By Cheque" : "By Cheque")));
                                        }

                                        else if (obj.TransactionType == "1" && obj.TransactionMode == "4") {
                                            paymentmode = (obj.TransactionType == "1" ? ((obj.TransactionMode == "4" ? "By Transfer" : "By Cheque")) :
                                                ((obj.TransactionMode == "1" ? "By Cheque" : "By Cheque")));
                                        }
                                        else if (obj.TransactionType == "5" && obj.TransactionMode == "5") {
                                            paymentmode = ("By Transfer");
                                        }
                                        else {

                                            paymentmode = (obj.TransactionType == "1" ? ((obj.TransactionMode == "1" ? "By Cash" : "By Cheque")) :
                                                (obj.TransactionType == "3" ? ((obj.TransactionMode == "1" ? "(Trf) By Cheque" : "(Trf) By Cheque")) :
                                                    ((obj.TransactionMode == "1" ? "By Cheque" : "By Cheque"))));
                                        }


                                        //                            if (obj.TransactionType == "1" && obj.TransactionMode == "-1") {
                                        //                                paymentmode = (obj.TransactionType == "1" ? ((obj.TransactionMode == "-1" ? "-" : " By Cheque")) :
                                        //                              (obj.TransactionType == "1" ? ((obj.TransactionMode == "1" ? "By Cash" : "BY Cheque")) :
                                        //                              (obj.TransactionType == "3" ? ((obj.TransactionMode == "1" ? "(Trf) By Cash" : "(Trf) By Cheque")) :
                                        //                              ((obj.TransactionMode == "1" ? "By Cash" : "By Cheque")))));
                                        //                            }
                                        //                            else {
                                        //                                paymentmode = (obj.TransactionType == "1" ? ((obj.TransactionMode == "1" ? "By Cash" : "By Cheque")) :
                                        //                              (obj.TransactionType == "3" ? ((obj.TransactionMode == "1" ? "(Trf) By Cheque" : "(Trf) By Cheque")) :
                                        //                              ((obj.TransactionMode == "1" ? "By Cheque" : "By Cheque"))));
                                        //                            }




                                        $("#tblDisplayAccount").find("tbody").append("<tr><td style='text-align:right'>" +
                                            (index + 1) +
                                            "</td><td style='text-align:right'>" + obj.TransactionDate +
                                            "</td><td style='text-align:left;'>" + obj.Description +
                                            "</td><td style='text-align:right;'>" + obj.AccountNo +
                                            "</td><td style='text-align:right;'>" + obj.ChequeNo +
                                            "</td><td  style='text-transform:capitalize; font-family:Book Antiqua; text-align:right'>"
                                            +
                                            paymentmode
                                            +
                                            "</td><td style='color:red; text-align:right;'>" + (obj.TransactionType == "1" ? "-" : (obj.Amount.toFixed(2))) +
                                            "</td><td style='color:green; text-align:right;'>" + (obj.TransactionType == "1" ? (obj.Amount.toFixed(2)) : "-") +
                                            "</td><td style='text-align:right;'>" + closingBalance.toFixed(2) + "</td></tr>");
                                    });

                                    $("#tblDisplayAccount").find("tbody").append("<tr ><td colspan='6' style='font-size:13px; text-align:right' >TOTAL </td> <td style='color:red; text-align:right'>" + total2.toFixed(2) + "</td> <td style='color:green; text-align:right'>" + total1.toFixed(2) + "</td> <td style='text-align:right' >" + closingBalance.toFixed(2) + "</td>  </tr>");
                                    debugger;
                                    
                                    //$("#tdamount").append("<td style='color:green; font-size:13px;'>" + closingBalance.toFixed(2) + "</td>");
                                    $('#tdamount')[0].innerHTML = closingBalance.toFixed(2);
                                } else {
                                    jAlert('Record not found', 'Information Message', function (r) {
                                        
                                    });
                                }
                            } else {
                                jAlert('Record not found', 'Information Message', function (r) {
                                    
                                });
                            }
                        } else {
                            jAlert('Record not found', 'Information Message', function (r) {
                                
                            });
                        }
                    },
                    error: function (msg) {
                        console.log(msg);
                    }
                });
                $('#btnDisplay').prop('disabled', false);
            });

            $("#ddlBranch").on("change", function () {
                $.ajax({
                    type: "POST",
                    data: "{BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $("#ddlBranch").val() + "'}",
                    url: "BankStatement.aspx/GetAccountNumbers",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $("#ddlAccountNo").empty();
                        $("#ddlAccountNo").append("<option value='0'>--SELECT--</option>");
                        var branch = JSON.parse(msg.d);
                        $.each(branch, function (index, obj) {
                            $("#ddlAccountNo").append("<option value='" + obj.Id + "'>" + obj.AccountNo + "</option>");
                        });
                    },
                    error: function (msg) {
                        console.log(msg);
                    }
                });
            });

        });

        function GetBranches() {
            $.ajax({
                type: "POST",
                data: "{BankId: '" + $("#ddlBank option:selected").text() + "'}",
                url: "BankStatement.aspx/GetBranchList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlBranch").empty();
                    $("#ddlBranch").append("<option value='0'>--SELECT--</option>");
                    var branch = JSON.parse(msg.d);
                    $.each(branch, function (index, obj) {
                        $("#ddlBranch").append("<option value='" + obj.Id + "'>" + obj.Branch + "/" + obj.Id + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function GetAY() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "BankStatement.aspx/DropdownlistForAcademic",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlAcademic").append("<option value='" + obj.CompanyCode + "'>" + obj.acadmicyear + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Academic year cannot be added. Try again.', 'Error Message', function (r) {
                    });
                }
            });
        }

        function Clear() {

            location.reload();
        }

        function fnBatchDisplay() {
            $.ajax({
                type: "POST",
                url: "BankStatement.aspx/createhtml",
                data: JSON.stringify({ dtsb: ($('#tblDisplayAccount').html() + $('#tabletotal').html()), FileName: 'BankStatement', HearderName: 'Bank Statement' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=BankStatement.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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
                url: "BankStatement.aspx/createExcel",
                data: JSON.stringify({ dtsb: ($('#tblDisplayAccount').html() + $('#tabletotal').html()), FileName: 'BankStatement', HearderName: 'Bank Statement' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () { window.open('../reportfiles/BankStatement.xls', '_blank'); },
                error: function (xhr, status, error) {
                    console.error("Error:", error);
                    console.log("Response:", xhr.responseText);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $('#btnsubmit').attr('disabled', 'disabled');
                }
            });
        }
        function ShowmodaldialogueBox() {
            debugger;
            $('#wait').show();
            $.ajax({
                type: "POST",
                data: "{feetype:'" + $('input[name="Chknewupdate"]:checked').val() + "'}",
                url: "BankStatement.aspx/ViewFile",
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

        function GetBankList() {
            $.ajax({
                type: "POST",
                data: "{}",
                url: "TransactionEntry.aspx/GetBankList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#ddlBank").empty();
                    $("#ddlBank").append("<option value='0'>--SELECT--</option>");
                    $("#ddlBranch").append("<option value='0'>--SELECT--</option>");
                    $("#ddlAccountNo").append("<option value='0'>--SELECT--</option>");
                    $.each(JSON.parse(msg.d), function (index, obj) {
                        $("#ddlBank").append("<option value='" + obj.Id + "'>" + obj.BankName + "</option>");
                    });
                },
                error: function (msg) {
                    jAlert('Bank cannot be added. Try again.', 'Error Message', function (r) {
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

    </script>
    <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="Account" class="pageHead" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >> Bank Statement </span>
    <table style="width: 70%;" class="data-table" id="tableAdd" align="center"
        border="0">
        <tr>
             <td  align="right" style="text-transform:capitalize; font-family:Book Antiqua;">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" placeholder="DD/MM/YYYY" onfocus="" onblur="" class="form-control input-sm dateInput"  
                     style="width:150px;"/>
                </td>
                <td  align="right" style="width: 20%; text-transform:capitalize; font-family:Book Antiqua; ">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" placeholder="DD/MM/YYYY" onfocus="" onblur="" class="form-control input-sm dateInput"
                        style="width:150px;"/>
                </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%;  text-transform:capitalize; font-family:Book Antiqua;">
                Bank Name
            </td>
            <td style="width: 200px;">
                <select id="ddlBank" class="form-control input-sm" style="width: 150px;">
                </select>
            </td>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize; font-family:Book Antiqua;">
                Branch Name
            </td>
            <td style="width: 200px;">
                <select id="ddlBranch" class="form-control input-sm" style="width: 150px;">
                </select>
            </td>
        </tr>
        <tr>
            <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;  text-transform:capitalize; font-family:Book Antiqua;">
                Account No
            </td>
            <td style="width: 200px;">
                <select id="ddlAccountNo" class="form-control input-sm" style="width: 150px;">
                </select>
            </td>
            <td colspan="2">
            </td>
        </tr>
        <tr>
            <td colspan="4" style="text-align: center;">
                <input type="button" class="btn btn-primary" id="btnDisplay" value="Get Detealis"  />
                
                <input class="btn btn-primary" id="btnview" value="Display Records" type="button" disabled="disabled" onclick="fnBatchDisplay();"/>                  
                     <input class="btn btn-primary" id="btndownload" value="Download File" type="button" onclick="fnBatchExcel();" disabled="disabled"/>  
                <input type="button" class="button is-primary is-rounded" id="btnclear" value="Clear" onclick="location.reload();" />
                <input type="button" class="btn btn-warning" id="btnexit" value="Exit" onclick="window.location='../Home/HomeDashboard'"/>
            </td>
        </tr>
    </table>
    <br />
    <table class="data-table table-striped" style="width: 85%;" align="center"
        id="tblDisplayAccount">
        <thead>
           <tr style="width: 70%; color:Blue;  ">
                <td style="text-transform:capitalize; font-family:Book Antiqua; text-align:right;">
              Sr.No
                </td>
                 <td style="text-transform:capitalize; font-family:Book Antiqua; text-align:center; width:90px">
                    Date
                </td>
                <td style="text-transform:capitalize; font-family:Book Antiqua; text-align:center; width:380px ">
                    Description
                </td>
                   <td style="text-transform:capitalize; font-family:Book Antiqua;text-align:center;width:120px ">
                   Account No
                </td>
                <td style="text-transform:capitalize; font-family:Book Antiqua; text-align:center; width:90px">
                    Cheque
                </td>
                  
                <td style="text-transform:capitalize; font-family:Book Antiqua; text-align:center; width:117px">
                    Payment Mode
                </td>
                <td style="text-transform:capitalize; font-family:Book Antiqua; text-align:center;width:100px">
                    Debit   
                </td>
                <td style="text-transform:capitalize; font-family:Book Antiqua; text-align:center; width:100px">
                    Credit
                </td>
                <td style="text-transform:capitalize;  font-family:Book Antiqua; text-align:center;">
                  Amount
                </td>

 
            
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
    <%-- <table style="display: none; float: center;" id="tabletotal">
            <tr> <td style=" padding-left: 405px;"></td><td></td><td></td>
                <td style="width: 25%; font-weight: bold; font-size: normal; text-transform:capitalize;  font-family:Book Antiqua;">
                    Total Amount:
                </td>
                <td  id="tdamount">
                </td>
            </tr>
        </table>--%>
     <table style="display: none; float: center;" id="tabletotal">
            <tr> <td colspan="9" style="width: 1%;text-align:center; font-weight: bold; font-size: normal; text-transform:capitalize;  font-family:Book Antiqua;">
                    Total Amount&nbsp;:&nbsp;<span id="tdamount" style="color:green;">&nbsp; 0</span>
                </td>
                
            </tr>
        </table>

</asp:Content>
