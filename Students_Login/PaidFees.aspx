<%@ Page Title="" Language="C#" MasterPageFile="~/Students_Login/StudentMaster.master" AutoEventWireup="true" CodeFile="PaidFees.aspx.cs" Inherits="Students_Login_PaidFees" %>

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


    <script language="javascript" type="text/javascript">

        $(document).ready(function () {
        debugger;
             var studcode = <%=Session["StudentCode"]%>;
            var AcadmicCode = <%=Session["Year"]%>;

            $('#autoCompleteStudentFee').hide();
            $('#autoCompleteStudentFee2').hide();
            $('#autoCompleteStudentFee3').hide();
            $('#breakP1').hide();
            $('#breakP2').hide();
            $('#btnFees').hide();

            GetPersonalInformation(studcode,AcadmicCode);
      });

    function GetPersonalInformation(studcode,AcadmicCode) {
    debugger;
            //Code to get student personal information
            $.ajax({
                type: "POST",
                url: "PaidFees.aspx/GetPersonal",
                data: "{StudentCode:'" + studcode + "', AcadmicYearCode: '" + AcadmicCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                cache: true,
                success: function(msg) {
                    if (msg != null) {
                        if (msg.d != "null") {
                            if (msg.d.length > 0) {
                                $('#autoCompleteStudentPersonal').show();
                                displayPersonal(msg);
                            }
                        }
                    }
                },
                error: function(msg) {
                    alert('Error: ' + msg);
                }
            });
        }



         function displayPersonal(msg) {
            debugger;
             $('#studCode2')[0].innerHTML = msg.d[0].StudentCode + " - " + msg.d[0].Name;
             $('#ddlAcadyear option[value=' + msg.d[0].YY + ']').attr("selected", "selected");

            /*
            Get fees details for the selected year
            */
          GetFeesInformation(msg.d[0].StudentCode, msg.d[0].YY);
          //GetAddnlFeesInformation(msg.d[0].StudentCode, msg.d[0].YY);  
       }


          function GetFeesInformation(studentCode, AcadmicYearCode) {
            debugger;
            /*
            Get fees information for academic year selected.
            */
            //alert(studentCode + '\n ' + AcadmicYearCode);

            $.ajax({
                type: "POST",
                url: "PaidFees.aspx/GetFeesDetails",
                data: "{StudentCode:'" + studentCode + "', AcadmicYearCode: '" + AcadmicYearCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                cache: true,
                success: function (msg) {
                    debugger;
                    if (msg != null) {
                        if (msg.d != "null") {
                            if (msg.d.length > 0) {
                                //$('#autoCompleteStudentFee').hide();
                                //displayFees(msg);
                                $('#autoCompleteStudentFee').show();
                                $('#autoCompleteStudentFee2').hide();
                                $('#autoCompleteStudentFee3').hide();
                                $('#breakP1').show();
                                $('#breakP2').hide();
                                $('#btnFees').hide();

                                deleteRow('autoCompleteStudentFee');
                                addTableRow('#autoCompleteStudentFee', msg);
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert('Error: ' + msg);
                }
            });
        }

        function GetAddnlFeesInformation(studentCode, AcadmicYearCode) {
            //alert(studentCode + '\n ' + AcadmicYearCode);

            $.ajax({
                type: "POST",
                url: "StudentDetails.aspx/GetAddnlFeesDetails",
                data: "{StudentCode:'" + studentCode + "', AcadmicYearCode: '" + AcadmicYearCode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                cache: true,
                success: function(msg) {
                    if (msg != null) {
                        if (msg.d != "null") {
                            if (msg.d.length > 0) {
                                //$('#autoCompleteStudentFee').hide();
                                //displayFees(msg);
                                deleteRow('autoCompleteStudentFee2');
                                $('#breakP2').show();
                                $('#autoCompleteStudentFee2').show();
                                addTableRow2('#autoCompleteStudentFee2', msg);
                            }
                            if (msg.d.length == 0) {
                                deleteRow('autoCompleteStudentFee2');
                                $('#autoCompleteStudentFee2').hide();
                                $('#breakP2').hide();
                            }
                        }
                    }
                },
                error: function(msg) {
                    alert('Error: ' + msg);
                }
            });
        }


         function addTableRow(jQtable, msg) {
            debugger;
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            var grand_balance = 0, total_chk_bounce = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var total_amount = 0;
                var count = table.rows.length;
                jQtable.each(function() {
                    var $table = $(this);
                    var n = 11;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                //tds += "<td style='width:5%;'align='center'>";
                                //tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                //tds += "</td>";
                                tds += "<td class='table_value' style='text-align: center;'>";                                
                                tds += count;
                                tds += "</td>";
                                break;
                           
                            case 1:
                                tds += "<td class='table_value' style='text-align: center;'>";
                                if (z == 0)
                                    tds += msg.d[z].BatchCode;
                                else
                                    if (msg.d[z].BatchCode != msg.d[z - 1].BatchCode)
                                    tds += msg.d[z].BatchCode;
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td class='table_value' style='text-align: center;'>";
                                if (z == 0)
                                    tds += msg.d[z].RollNumber;
                                else
                                    if (msg.d[z].RollNumber != msg.d[z - 1].RollNumber)
                                    tds += msg.d[z].RollNumber;
                                else
                                    tds += "-";
                                tds += "</td>";
                                break;
                         
                            case 3:
                                tds += "<td class='table_value' style='text-align: center;'>";
                                if (z == 0) {
                                    tds += msg.d[z].TotalFee;
                                }
                                else {
                                    if (msg.d[z].StudentCode != msg.d[z - 1].StudentCode) {
                                        tds += msg.d[z].TotalFee;
                                    }
                                    else
                                        tds += "-";
                                }

                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td class='table_value' style='text-align: center;'>";
                                tds += msg.d[z].UserCount;
                                tds += "</td>";
                                break;

                            case 5:
                                tds += "<td class='table_value' style='text-align: center;'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td class='table_value' style='text-align: center;'>";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td class='table_value' style='text-align: center;'>";
                                if (msg.d[z].installmment_isbounced.toString().toUpperCase() == "0" || msg.d[z].MenuID == "1") {
                                    tds += msg.d[z].PaidFee;
                                }
                                else if (msg.d[z].installmment_isbounced.toString().toUpperCase() == "1" && msg.d[z].MenuID == "2") {
                                    tds += msg.d[z].PaidFeeNEW;
                                }
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td class='table_value' style='text-align: center;'>";
                                tds += msg.d[z].BalanceFee;
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td class='table_value'style='text-align: center;'>";
                                if (msg.d[z].installmment_isbounced.toString().toUpperCase() == "1") {
                                    tds += "CB";
                                    total_chk_bounce += 1;
                                    if (msg.d[z].MenuID == "1") {
                                        grand_balance += parseFloat(msg.d[z].PaidFee);
                                    }
                                }
                                else {
                                    tds += "-";
                                    grand_balance += parseFloat(msg.d[z].PaidFee);
                                }
                                tds += "</td>";
                                break;
                        }
                    }


                    if (msg.d[z].installmment_isbounced.toString().toUpperCase() == "1") {
                        total_amount += msg.d[z].PaidFeeNEW + 500 + msg.d[z].BalanceFee;


                        tds += "</tr>";
                        tds += "<tr class='odd'>";
                        tds += "<td class='table_value' style='text-align: center;'>";
                        tds += count + 1;
                        tds += "</td>";
                        tds += "<td class='table_value' style='color: red; text-align: center;' colspan='6'>";
                        tds += "Previous Fee Paid Cheque Bounce";
                        tds += "</td>";

                        if (msg.d[z].MenuID == "1") {
                            tds += "<td class='table_value'></td>";
                        }
                        else {
                            tds += "<td class='table_value'></td>";
                        }
                        if (msg.d[z].installmment_isbounced.toString().toUpperCase() == "1" && msg.d[z].MenuID == "1") {
                            tds += "<td class='table_value'  style='text-align: center;'>";
                            tds += parseFloat(msg.d[z].PaidFee) + parseFloat(msg.d[z].BalanceFee) + 500; tds += "</td>";
                        }
                        else {
                            tds += "<td class='table_value'  style='text-align: center;'>"; tds += total_amount; tds += "</td>";
                        }
                        tds += "<td class='table_value'  style='text-align: center;'>"; tds += "CBF 500"; tds += "</td>";
                        tds += "</tr>";
                    }
                    else
                        tds += "</tr>";

                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
            }
        }


        function addTableRow2(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            var grand_balance = 0, total_chk_bounce = 0;
            for (var z = 0; z < msg.d.length; z++) {
                var total_amount = 0;
                var count = table.rows.length;
                jQtable.each(function() {
                    var $table = $(this);
                    var n = 11;
                    var tds;
                    if (((count) % 2) === 0)
                        tds = "<tr class='odd'>";
                    else
                        tds = "<tr class='even'>";
                    for (var i = 0; i < n; i++) {
                        switch (i) {
                            case 0:
                                //tds += "<td style='width:5%;'align='center'>";
                                //tds += "<input type='checkbox'  class='checkbox1' name=checkbox" + count + " id='chk_" + count + "' value='' /> ";
                                //tds += "</td>";
                                tds += "<td class='table_value' style='text-align:center; width:15px;'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            case 1:
                                /*
                                tds += "<td style='width:20%;'align='left' >";
                                if (z == 0) {
                                tds += msg.d[z].Name;
                                }
                                else if (msg.d[z].StudentCode != msg.d[z - 1].StudentCode) {
                                tds += msg.d[z].Name;
                                }
                                else
                                tds += "-";
                                tds += "</td>";
                                */
                                break;
                            case 2:
                                tds += "<td class='table_value' style='text-align: center; width: 50px;'>";
                                tds += msg.d[z].BatchCode;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td class='table_value' style='text-align:center; width: 35px;'>";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 4:
                                /*
                                tds += "<td style='width:5%;' >";
                                if (z == 0)
                                tds += msg.d[z].SelfMobile;
                                else
                                if (msg.d[z].SelfMobile != msg.d[z - 1].SelfMobile)
                                tds += msg.d[z].SelfMobile;
                                else
                                tds += "-";
                                tds += "</td>";
                                */
                                break;
                            case 5:
                                tds += "<td class='table_value' style='text-align:center; width: 35px;'>";
                                tds += msg.d[z].ReceiptNo;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td class='table_value' style='text-align:center; width: 15px;'>";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td class='table_value' style='text-align:center; width: 20px;'>";
                                tds += msg.d[z].Amount;
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td class='table_value' style='text-align:center; width: 70px;'>";
                                tds += msg.d[z].Particulars;
                                /*
                                tds += "<input type='hidden' id='hiddenphn_" + count + "' value='" + msg.d[z].FatherMobile + "' enableviewstate='true' />"
                                tds += "<input type='hidden' id='hiddeemail_" + count + "' value='" + msg.d[z].SelfMail + "' enableviewstate='true' />"
                                */
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td class='table_value' style='text-align:center; width: 15px;'>";
                                tds += msg.d[z].Status
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td class='table_value' style='text-align:center; width: 15px;'>";
                                tds += msg.d[z].BankName;
                                break;
                        }
                    }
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

    </script>

<!-- Displaying student fee details of student-->
    <div id="studentFee" class="data-table" style="width: 100%; padding: 10px;">
        <table class="data-table" style="width: 100%;" id="studentFeeDetails">
            <tr>
                <td colspan="8" style="background-color: Silver; height: 20px; text-transform: uppercase;
                    color: White;">
                    Fees Status
                </td>
                <td style="background-color: Silver; height: 20px; text-transform: uppercase; text-align: right;
                    color: White;">
                    <span id="backFee">&lt;&nbsp;Back</span>
                </td>
            </tr>
            <tr>
                <td colspan="6">
                    <span class="form_label">Student Name&nbsp;&nbsp;&nbsp;</span> <span id="studCode2"
                        class="form_value"></span>
                </td>
                <td class="form_label" colspan="2">
                    Academic Year
                </td>
                <td class="form_value">
                    <select id="ddlAcadyear">
                        <option id="consolidate">--Consolidate--</option>
                    </select>
                </td>
            </tr>
        </table>
        <blockquote>
            <span class="form_value" style="color: #3773AF;" id="breakP1">Course Fees & Installment</span>
        </blockquote>
        <table class="data-table" style="width: 100%;" id="autoCompleteStudentFee">
            <tr style="text-align: center; background-color: Silver; color: #000000; height: 20px;"
                class="table_label">
                <td>
                    SR#
                </td>
                <td>
                    BATCH
                </td>
                <td>
                    ROLL NO.
                </td>
                <td>
                    TOTAL AMT.
                </td>
                <td>
                   DISCOUNT 
                </td>
                <td>
                    RECEIPT DATE
                </td>
                <td>
                    RECEIPT NO
                </td>
                <td>
                    FEE PAID
                </td>
                <td>
                    BALANCE
                </td>
                <td>
                    CHQ. BOUNCE
                </td>
            </tr>
        </table>
        <blockquote>
            <span class="form_value" style="color: #3773AF;" id="breakP2">Misc. Fee Receipts</span>
        </blockquote>
        <table class="data-table" style="width: 100%;" id="autoCompleteStudentFee2">
            <tr style="text-align: center; background-color: Silver; color: #000000; height: 20px;"
                class="table_label">
                <td width='5%'>
                    SR#
                </td>
                <td width='12%'>
                    BATCH CODE
                </td>
                <td width='10%'>
                    ROLL NO.
                </td>
                <td width='12%'>
                    RECEIPT NO.
                </td>
                <td width='10%'>
                    DATE
                </td>
                <td width='7%'>
                    AMOUNT
                </td>
                <td width='25%'>
                    PARTICULARS
                </td>
                <td width='10%'>
                    PAYMENT MODE
                </td>
                <td width='10%'>
                    CHEQUE/DD NO.
                </td>
            </tr>
        </table>
        <table class="data-table" style="width: 100%;" id="autoCompleteStudentFee3">
            <tr style="text-align: center; background-color: Silver; color: #000000; height: 20px;"
                class="table_label">
                <td>
                    SN#
                </td>
                <td>
                    ACADEMIC YEAR
                </td>
                <td>
                    BATCH NAME
                </td>
                <td>
                    ROLL NO.
                </td>
                <td>
                    TOTAL AMOUNT
                </td>
                 <td>
                    DISCOUNT
                </td>
                <td>
                    FEE PAID
                </td>
                <td>
                    BALANCE FEE
                </td>
                <td>
                    STATUS
                </td>
            </tr>
        </table>
        <div style="text-align: right;">
            <input type="button" id="btnFees" value="Download" style="background-color: #254B71;
                color: #FFFFFF; padding: 10px; font-family: Verdana; text-transform: uppercase;" onclick="downloadFees()"/>
        </div>
    
</asp:Content>


