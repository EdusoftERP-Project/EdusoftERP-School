<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="GstPaymentReport.aspx.cs" Inherits="Account_GstPaymentReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 <script src="../Content/Script/DefaultScript.js" type="text/javascript"></script>
    <script src="../Javascript/json2.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-1.7.1.min.js"></script>
    <script src="../Javascript/jquery.alerts.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery-ui-1.8.9.custom.min.js"></script>
    <script src="../Javascript/dateInputmask.js" type="text/javascript"></script>
    <script type="text/javascript" src="../Javascript/jquery.ajax_upload.0.6.min.js"></script>
    <link href="../Content/css/jquery-ui-1.8.9.custom.css" rel="stylesheet" type="text/css" />
    <link href="../Content/css/custom.css" rel="stylesheet" type="text/css" />
    <link rel="stylesheet" type="text/css" href="../fancyapps/source/jquery.fancybox.css?v=2.1.5"
        media="screen" />
    <script src="../fancyapps/source/jquery.fancybox_singlesms.js" type="text/javascript"></script>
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
<%--=======================================================JAVASCRIPT==============================================================--%>
    <script type="text/javascript">
        $(document).ready(function () {
            $('#wait').hide();

            $('#btndisplayandprint').prop('disabled', true);

            $("#txtstartdate").focus();
            $("#txtstartdate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtenddate").mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $("#txtstartdate")[0].value = fngetDate();
            $("#txtenddate")[0].value = fngetDate();

            $('#txtcompanyname').bind('keyup', function (e) {
                if ($('#txtcompanyname')[0].value != "") {
                    if ($('#txtcompanyname')[0].value.length >= 1) {
                        fngetCompany_NameOnKeyPress1($('#txtcompanyname'));
                    }
                }
            });
        });

        function fngetCompany_NameOnKeyPress1(control) {
            if ($('#txtcompanyname')[0].value == "") {
                jAlert('Please enter value', 'Warning Message', function (r) {
                    $('#txtcompanyname').focus();
                });
                return;
            }
            if ($(control)[0].value != "") {
                $.ajax({
                    type: "POST",

                    url: "GstPaymentReport.aspx/GetCompany_NamewithDetails",
                    data: "{CompanyExpense_Name:'" + $(control)[0].value + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (msg) {
                        $(control).autocomplete({ source: msg.d, selectFirst: true,
                            select: function (event, ui) {
                                var loc_array = ui.item.value.split('|');

                                $('#hiddenCompanyCode')[0].value = loc_array[0];
                                $(control)[0].value = loc_array[1];
                                return false;
                            }
                        });

                    },
                    error: function (msg) {
                        jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                            control.focus();
                        });
                        return;
                    }
                });
            }
        }

        function fnCheckDate() {
            debugger;
            $('#wait').show();
            $.ajax({
                type: "POST",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtenddate')[0].value + "',companyname:'" + $('#txtcompanyname')[0].value + "',ispaid:'" + $('#ddlsemester')[0].value + "'}",
                url: "GstPaymentReport.aspx/InsertUpdate",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                deleteRow('autocompleteTable1');
                                addTableRow('#autocompleteTable1', msg);
                                $('#tdrbillamount')[0].innerHTML = msg.d[msg.d.length - 1].TotalFee + ".00";
                                $("#wait").hide();
                                $('#btnsubmit').prop('disabled', true);
                                $('#btndisplayandprint').prop('disabled', null);
                                $('#btnview').prop('disabled', null);

                            } else {
                                $('#tdrbillamount')[0].innerHTML = "";
                                $('#btndisplayandprint').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                $("#wait").hide();
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtstartdate').focus();
                                });
                            }
                        }
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#btndisplayandprint').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                    $("#wait").hide();
                }
            });
        }
        function addTableRow(jQtable, msg) {
            if ($("#txtcompanyname")[0].value.length == 2 || $("#txtcompanyname")[0].value.toLowerCase() == "yyy" || $("#txtcompanyname")[0].value.length == 3) {
                $("#tdbatch").show();
            }
            else {
                $("#tdbatch").hide();
            }

            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length - 1;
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
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].CompanyExpense_Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].Bill_Invoice_No
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].GovtNumber;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:5%;' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Name
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%; display:none;'align='center'>";
                                tds += msg.d[z].Rate;
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Amount.toFixed(2);
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Status;
                                tds += "</td>";
                                break;

                            case 9:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].Caste;
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].BankName;
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].ChequeDate;
                                tds += "</td>";
                                break;



                        }
                    }
                    tds += '</tr>';
                    //total
                    if ($('tbody', this).length > 0) {
                        $('tbody', this).append(tds);
                    }
                    else {
                        $(this).append(tds);
                    }
                });
            }

            //For Total
            // TOTAL DETAIL ROW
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
                        case 3:
                            if ($("#txtcompanyname")[0].value.length > 3) {
                                tds += "<td colspan='3' align='center'>TOTAL";
                                tds += "</td>";
                            }
                            else {
                                tds += "<td colspan='5' align='center'>TOTAL";
                                tds += "</td>";
                            }
                            break;
                        case 5:
                            tds += "<td style='width:5%;' align='center' >";
                            tds += msg.d[msg.d.length - 1].GrandTotalFee.toFixed(2);
                            tds += "</td>";
                            break;

                        case 6:
                            tds += "<td style='width:5%;'align='center' >";
                            tds += msg.d[msg.d.length - 1].GrandTotalPaidFee.toFixed(2);
                            tds += "</td>";
                            break;
                        //                     
                        case 7:
                            tds += "<td style='width:5%;'align='center' colspan='7' >";

                            tds += "</td>";
                            break;

                    }
                }
                tds += '</tr>';
                //total
                if ($('tbody', this).length > 0) {
                    $('tbody', this).append(tds);
                }
                else {
                    $(this).append(tds);
                }
            });

        }

        function deleteRow(tableID) {
            try {
                var table = document.getElementById(tableID);
                var rowCount = table.rows.length;

                for (var i = 2; i < rowCount; i++) {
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
            $.ajax({
                type: "post",
                url: "GstPaymentReport.aspx/viewfile",

                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    window.open('../Reports/ReportViewer.aspx?filename=TDSREGISTER.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function (msg) {

                }

            });

        }
        
           </script>
        <%--=========================================================HTML===========================================================================--%>
          <input type="hidden" id="hiddenbankid" enableviewstate="true" />
    <input type="hidden" id="hiddenCompanyCode" enableviewstate="true" />
         <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
        Sales >> GST Payment Report </span>
        <div>
          <table class="data-table" width="100%" id="table1">
            <tr>
             <td class="Label" align="right">
                    Start Date&nbsp;&nbsp;
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" placeholder="DD/MM/YYYY" onblur="DoBlur(this);" class="inputText nalinee dateInput" />
                </td>
                <td class="Label" align="right" style="width: 25%;">
                    End Date&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtenddate" onfocus="DoFocus(this);"  placeholder="DD/MM/YYYY" onblur="DoBlur(this);" class="inputText nalinee dateInput" />
                </td>
                </tr>
                            <tr>
                <td class="Label" align="right">
                    For Company&nbsp;&nbsp;
                </td>
                <td>
                    <input id="txtcompanyname" onfocus="DoFocus(this);" onblur="disableMode();" class="inputText"
                        value="YYY" />
                </td>
                <td class="Label" align="right">
                    GST STATUS&nbsp;&nbsp;
                </td>
                <td>
                    <select class="inputText" id="ddlsemester" style="width: 200px;">
                        <option value="9">YYY</option>
                        <option value="1">PAID</option>
                        <option value="0">UNPAID</option>
                       
                    </select>
                </td>
             
                </tr>
                        

                </table>
                  <table class="data-table" id="tableexit" style="width: 100%;">
            <tr>
                <td align="center">
                    &nbsp&nbsp&nbsp
                    <input class="btn btn-github"  id="btnsubmit" value="SUBMIT" type="button" name="BtnSubmit" onclick="fnCheckDate();" />&nbsp&nbsp&nbsp&nbsp&nbsp
                  <input class="btn btn-github"  id="btndisplayandprint" value="DISPLAY & PRINT" type="button" onclick="ShowmodaldialogueBox()" />&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-github"  id="btnclear" value="CLEAR" type="button" onclick="window.location='../Account/TDSPAYMENTENTRY.aspx'"/>&nbsp&nbsp&nbsp&nbsp&nbsp&nbsp
                    <input class="btn btn-github"  id="btnexit" value="EXIT" type="button" onclick="window.location='../Home/HomPg.aspx'"/>
                </td>
            </tr>
        </table>
         <table id="autocompleteTable1" class="data-table" style="width: 100%;">
                        
                        <tr style='color:Blue;font-weight:bold;text-align:center;'>
                            <td>
                                Sr No
                            </td>
                            <td>
                                Company Name 
                            </td>
                            <td>
                                Sale Serial No
                            </td>
                            <td>
                                Pan card
                            </td>
                            <td>
                               Sale Date
                            </td>
                            
                            <td>
                                Sale Amount
                            </td>
                              <td style=" display:none;">
                               GST RATE
                            </td>
                             <td>
                               GST Amount
                            </td>
                           <td colspan="4" style='width: 90px; overflow: scroll'>
                                GST Payment Details
                           </td>                   
                            
                        </tr>
                        <tr>

<td></td>
<td></td>
<td></td>
<td></td>
<td></td><td></td><td></td>
                         <td>status</td>
                         <td> CHEQUE NO./TRANS.NO. </td>
                         <td>bank/AccountNo</td>  
                         <td>date</td>

                        </tr>
                    </table>
                            <table style="display: none; float: right;" id="Table3">
            <tr>
                <td>
                    TOTAL SALE AMOUNT :-
                </td>
                <td  id="tdrbillamount">
                </td>
                 <td>
                    TOTAL GST AMOUNT :-
                </td>
                <td  id="tdtdsamt">
                </td>
            </tr>
        </table>
    </div>

  <%--   <div align="center" id="wait" style="display: none;">
        <div style="text-align: center; vertical-align: middle; font-family: Verdana; color: #000000;
            position: absolute; top: 60%; left: 50%; margin-left: -88px; font-size: small;
            background-color: #3C8DBC" id="dvProgress" runat="server">
            <img src="../images/load.gif" style="vertical-align: middle" alt="Processing" />&nbsp;Please
            Wait ...
        </div>
    </div>--%>

                </asp:Content>

