<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master"
    AutoEventWireup="true" CodeFile="Collection_Statement.aspx.cs" Inherits="Account_Collection_Statement" %>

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
           .data-table
        {
            font-family:Book Antiqua;
        }
   
      .table table-condensed
        {
            font-family:Book Antiqua;
        }

    </style>
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        $(document).ready(function () {
            GetAY();
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtendate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $("#txtstartdate")[0].value = fngetDate();
            $("#txtendate")[0].value = fngetDate();
            //            $('#ddlBank').on('change', function () {
            //                GetBranches();
            //            });

            GetBankList();

            $("#btnSumit").click(function () {

                deleteRow('tblDisplayAccount');
                deleteRow('tabletotal');
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{StartDate:'" + $('#txtstartdate')[0].value + "',Enddate:'" + $('#txtendate')[0].value + "', BankId: '" + $("#ddlBank").val() + "', AccountId: '" + $("#ddlAccountNo").val() + "',section: '" + $("#ddlsection").val() + "'}",
                    url: "Collection_Statement.aspx/GetAccountsDetails",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        if (msg.d != "null" && msg.d != null && msg.d != [] && msg.d != "[]") {
                            if (msg.d != "null" && msg.d != null) {
                                if (msg.d.length > 0) {
                                    $('#btnview').prop('disabled', null);
                                    $('#btndownload').prop('disabled', null);
                                    var data = JSON.parse(msg.d);
                                    $('#tabletotal').show();
                                    var TotalBalance = 0;
                                    //                        var closingBalance = 0;
                                    //                        var count = 0;
                                    //                        var ciunt1 = count + 1;
                                    $("#tblDisplayAccount").find("tbody").empty();
                                    $.each(data, function (index, obj) {

                                        debugger;

                                        //                            var Openingbal = 0;
                                        //                            // var ciunt1 = count + 2;
                                        //                            var debitAmount = (obj.TransactionType == "1" ? 0 : (obj.Amount));
                                        //                            var creditAmount = (obj.TransactionType == "1" ? (obj.Amount) : 0)
                                        //                            if (ciunt1 == 1) {
                                        //                                var Openingbal = (obj.TransactionType == "1" ? (obj.OpeningBalance) : 0)
                                        //                                ciunt1 += 1;
                                        //                            }
                                        //                            var currBalance = 0;
                                        //                            if (debitAmount > creditAmount) {
                                        //                                currBalance = Math.abs(debitAmount - creditAmount);
                                        //                                closingBalance = closingBalance - currBalance;
                                        //                            }
                                        //                            else {
                                        //
                                        //                                currBalance = Math.abs(debitAmount - creditAmount);
                                        //                                closingBalance = closingBalance + currBalance + Openingbal;
                                        //       

                                        //  }
                                        $("#tblDisplayAccount").find("tbody").append("<tr><td>" + (index + 1) + "</td><td>" + obj.TransactionDate + "</td><td style='text-transform:capitalize;'>" + obj.Description + "</td><td>" + obj.PARTICULARS + "</td><td>" + obj.ChequeNo + "</td><td style='text-align:right;'>" + obj.Amount.toFixed(2) + "</td></tr>");
                                        TotalBalance += (obj.Amount);

                                    });
                                    //$("#tdamount").append("<td style='font-size:13px;'>" + TotalBalance.toFixed(2) + "</td>")
                                    $('#tdamount')[0].innerHTML = TotalBalance.toFixed(2);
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
            });

            $("#ddlBank").on("change", function () {
                debugger;
                $.ajax({
                    type: "POST",
                    data: "{BankId: '" + $("#ddlBank").val() + "', BranchId: '" + $("#ddlBranch").val() + "'}",
                    url: "Collection_Statement.aspx/GetAccountNumbers",
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $("#ddlAccountNo").empty();
                        $("#ddlAccountNo").append("<option value='-1'>--SELECT--</option>");
//                        $("#ddlAccountNo").append("<option value='0'>YYY</option>");
//                        $("#ddlBank").append("<option value='0'>YYY</option>");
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
            debugger;
            $.ajax({
                type: "POST",
                data: "{BankId: '" + $("#ddlBank").val() + "'}",
                url: "Collection_Statement.aspx/GetBranchList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $("#ddlBranch").empty();
                    $("#ddlBranch").append("<option value='-1'>--SELECT--</option>");
//                    $("#ddlBranch").append("<option value='0'>YYY</option>");
                    var branch = JSON.parse(msg.d);
                    $.each(branch, function (index, obj) {
                        $("#ddlBranch").append("<option value='" + obj.Id + "'>" + obj.Branch + "</option>");
                    });
                },
                error: function (msg) {
                    console.log(msg);
                }
            });
        }

        function GetAY() {
            debugger;
            $.ajax({
                type: "POST",   
                data: "{}",
                url: "Collection_Statement.aspx/DropdownlistForAcademic",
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


        function ShowmodaldialogueBox() {
            $('#wait').show();
            debugger;
            $.ajax({
                type: "POST",
                url: "Collection_Statement.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    $('#wait').hide();
                    window.open('../Reports/ReportViewer.aspx?FileName=Bank_Statement.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

                },
                error: function () {

                    $('#btndownload').attr('disabled', 'disabled');
                    //$('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }
        function ShowmodaldialogueBox() {
            $('#wait').show();
            debugger;
            $.ajax({
                type: "POST",
                url: "Collection_Statement.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    $('#wait').hide();
                    window.open('../Reports/ReportViewer.aspx?FileName=Collection_Statement.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

                },
                error: function () {

                    $('#btndownload').attr('disabled', 'disabled');
                    //$('#btnview').attr('disabled', 'disabled');
                    $('#wait').hide();
                }
            });
        }

        function GetBankList() {
            debugger;
            $.ajax({
                type: "POST",
                data: "{}",
                url: "Collection_Statement.aspx/GetBankList",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {

                    $("#ddlBank").empty();
                    $("#ddlBank").append("<option value='-1'>--SELECT--</option>");
//                    $("#ddlBank").append("<option value='0'>YYY</option>");
                    $("#ddlAccountNo").append("<option value='-1'>--SELECT--</option>");
                    $("#ddlAccountNo").append("<option value='0'>YYY</option>");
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

//        function FnGetSection() {
//            debugger;
//            $.ajax({
//                type: "POST",
//                data: "{}",
//                url: "TransactionEntry.aspx/Getsection",
//                contentType: "application/json;charset=utf-8",
//                dataType: "json",
//                success: function (msg) {

//                    debugger;
//                    $("#ddlsection").empty();
//                    $("#ddlsection").append("<option value='0'>--All--</option>");
//                    $.each(JSON.parse(msg.d), function (index, obj) {
//                        debugger;
//                        $("#ddlsection").append("<option value='" + obj.PettyCashType + "'>" + obj.PettyCashType + "</option>");
//                    });
//                },
//                error: function (msg) {
//                    jAlert('Section cannot be added. Try again.', 'Error Message', function (r) {
//                    });
//                }
//            });
//        }
//        FnGetSection();
        
        
        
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
        function fnBatchDisplay() {
            $.ajax({
                type: "POST",
                url: "Collection_Statement.aspx/createhtml",
                data: JSON.stringify({ dtsb: ($('#tblDisplayAccount').html() + $('#tabletotal').html()), FileName: 'Collection_Statement', HearderName: 'Collection Statement' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=Collection_Statement.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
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
                url: "Collection_Statement.aspx/createExcel",
                data: JSON.stringify({ dtsb: ($('#tblDisplayAccount').html() + $('#tabletotal').html()), FileName: 'Collection_Statement', HearderName: 'Collection Statement' }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function () { window.open('../reportfiles/Collection_Statement.xls', '_blank'); },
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
       <input type="hidden" id="hiddenCode" enableviewstate="true" />
    <input type="hidden" value="Account" class="pageHead" />
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Account >> Collection Statement </span>
 <div id="collectionstatement" class="tab-section">
   <table width="100%" class="data-table" id="Displaypage">

        <tr>
                               <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; width: 25%; text-transform:capitalize;">
                        Start Date&nbsp;&nbsp;
                        
                    </td>
                    <td>
                        <input id="txtstartdate" placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm dateInput" style="width: 145px">
                    </td>
                  <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%; text-transform:capitalize;">
                        End Date&nbsp;&nbsp;
                    </td>
                    <td colspan="1" style="padding-right: 362px;">
                        <input id="txtendate" placeholder="DD/MM/YYYY" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm dateInput" style="width: 145px">
                    </td>
                </tr>
           <tr>
              <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;
                width: 25%; text-transform:capitalize;">
                Bank Name
              </td>
              <td style="width: 200px;">
                <select id="ddlBank" class="form-control input-sm" style="width: 150px; >
                </select>
               </td>
               <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize;">
                Branch Name
               </td>
             <%--  <td style="width: 200px;">
                  <select id="ddlBranch" class="form-control input-sm" style="width: 150px;">
                  </select>
              </td>--%>
               <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px; text-transform:capitalize;">
                Account No
                </td>
                 <td colspan="2" style="width: 200px;">
                   <select id="ddlAccountNo" class="form-control input-sm" style="width: 150px;">
                   </select>
                  </td>
            </tr>


            <tr style=" display:none;">
               <td class="style1" style="vertical-align: middle; text-align: right; padding-right: 10px;">
                Section
                </td>
                <td colspan="2" style="width: 200px;">
                   <select id="ddlsection" class="form-control input-sm" style="width: 150px;">
                   </select>
                  </td>
              </tr>




                <tr>
                    <td align="center" colspan="4">
                        <input type="button" value="Submit"  id="btnSumit"  class="btn btn-primary" />                     
                         <input class="btn btn-primary" id="btnview" value="Display Records" type="button" disabled="disabled" onclick="fnBatchDisplay();"/>                  
                         <input class="btn btn-primary" id="btndownload" value="Download File" type="button" onclick="fnBatchExcel();" disabled="disabled"/>  
                        <input type="button" value="Clear" id="btnclear" onclick="Clear()" class="btn btn-warning" />
                        <input class="btn btn-danger" id="btnExit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                    </td>
                </tr>
            </table>
     <table class="data-table table-striped" style="width: 90%;" align="center"
        id="tblDisplayAccount">
        <thead>
           <tr style="width: 70%; color:Blue;">
                <td style="text-transform:capitalize;">
                    Sr.No
                </td>
                 <td style="text-transform:capitalize;">
                   Date
                </td>
                <td style="text-transform:capitalize;">
                   Description
                </td>
                
                <td style="text-transform:capitalize;">
                    Particulars
                </td>

                 <td style="text-transform:capitalize;">
                    Cheque
                </td>
                <td style="text-transform:capitalize;">
                    Closing Amount
                </td>
            </tr>
        </thead>
        <tbody>
        </tbody>
    </table>
        
     <table style="display: none; float: center;" id="tabletotal">
            <tr> <td colspan="6" style="width: 1%;text-align:center; font-weight: bold; font-size: normal; text-transform:capitalize;  font-family:Book Antiqua;">
                    Total Amount&nbsp;:&nbsp;<span id="tdamount" style="color:green;">&nbsp; 0</span>
                </td>
                
            </tr>
        </table>

        </div>
</asp:Content>

                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          