<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true" CodeFile="OtherPendingFeeReport.aspx.cs" Inherits="Reports_OtherPendingFeeReport" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

 <style>
      a
      {
      	color:#E8FAFA;
      }
      a:hover 
      {
      	color:#ABD5DA;
      	text-decoration:none;
      }
    </style>


    <script type="text/javascript">
   


        $(document).ready(function () {
            $('#ddlbatch').focus();
            fngetbatchcode("3");
            var d = new Date();
            var n = (d.getMonth() + 1);
            $('#ddlmonth').val(n);
            fngetbatchcode($('input[name=radiobutton]:checked').val());
            $('#ddlbatch').bind('change', function () {
                if ($(this).val() != "0") {
                    fngetStandard($('#ddlbatch option:selected').text());
                }
            });
            $('#ddlclass').bind("change", function () {
                if ($(this).val() != "0") {
                    fngetDivison($('#ddlbatch option:selected').text(), $('#ddlclass option:selected')[0].text);
                }
            });
            $('#txtapplicant').bind('keydown', function (e) {
                if ($('#txtapplicant')[0].value > 0) {
                    if ($('#ddlbatch option:selected').val() != "0") {
                        fngetStudentCode($('#txtapplicant')[0].value);
                    }
                }
            });
        });
        function fngetStudentCode(control) {
            $.ajax({
                type: "POST",
                url: "../MasterPage/Default.aspx/GetStudentCode_Newwithstudencode",
                data: "{isCondition:4,surname:'" + control + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    $($('#txtapplicant')).autocomplete
                    ({
                        source: msg.d,
                        select: function (event, ui) {
                            var loc_array = ui.item.value.split('|');
                            $('#txtname')[0].innerHTML = LTrim(RTrim(loc_array[0])) + ' ' + LTrim(RTrim(loc_array[1]));
                            $('#txtapplicant')[0].value = LTrim(RTrim(loc_array[5]));
                            return false;
                        }
                    });
                },
                error: function (msg) {
                    jAlert('Error Description:' + msg.d, 'Error Message', function (r) {
                    });
                    return;
                }
            });
        }
        function fngetdata() {
           
            deleteRow('autocompleteTable');
            $.ajax({
                type: "POST",
                data: "{batchcode:'" + $('#ddlbatch option:selected').text() + "',classid:'" + $('#ddlclass option:selected').val() + "',division:'" + $('#ddldivision option:selected').text() + "',Applicant: '" + $('#txtapplicant')[0].value + "'}",
                url: "OtherPendingFeeReport.aspx/GetPendingfees",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function (msg) {
                    
                    if (msg != "null" && msg != null) {
                        if (msg.d != "null" && msg.d != null) {
                            if (msg.d.length > 0) {
                                addTableRow('#autocompleteTable', msg);
                                $('#autocompleteTable').show();
                                $('#btndownload').attr('disabled', null);
                                $('#btnview').attr('disabled', null);
                                //							$('#btnsubmit').attr('disabled','disabled');
                            }
                            else {
                                $('#btndownload').attr('disabled', 'disabled');
                                $('#btnview').attr('disabled', 'disabled');
                                jAlert('Record not found.', 'Information Message', function (r) {
                                    $('#txtstartdate').focus();
                                });
                            }
                        }
                    }
                },
                  error: function (msg) {
                    alert(msg.d);
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
                }
            });
        }
        function addTableRow(jQtable, msg) {
            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);
            var Totalfee = 0, examfee = 0;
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
                                tds += "<td style='width:21%;'align='left' >";
                                tds += msg.d[z].Name;
                                tds += "</td>";
                                break;
                            case 2:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].RollNumber;
                                tds += "</td>";
                                break;
                            case 3:
                                tds += "<td style='width:5%;'align='left' >";
                                tds += msg.d[z].ClassFor;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Other_G_Name;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:10%;'align='left' >";
                                tds += msg.d[z].Amount;
                                Totalfee += msg.d[z].Amount; 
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
                        case 1:
                            tds += "<td colspan='5' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='right' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTotal) + ".00</b>";
                            tds += "</td>";
                            break;
                        //                        case 3:  
                        //                            tds += "<td style='width:5%;' align='right' >";  
                        //                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandComputer) + ".00</b>";  
                        //                            tds += "</td>";  
                        //                            break;  
                        //                        case 4:  
                        //                            tds += "<td style='width:5%;' align='right' >";  
                        //                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTermII) + ".00</b>";  
                        //                            tds += "</td>";  
                        //                            break;  
                        //                        case 5:  
                        //                            tds += "<td style='width:5%;' align='right' >";  
                        //                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandSchoolfund) + ".00</b>";  
                        //                            tds += "</td>";  
                        //                            break;  
                        //                        case 6:  
                        //                            tds += "<td style='width:5%;' align='right' >";  
                        //                            tds += "<b>" + (msg.d[msg.d.length - 1].Grandsport) + ".00</b>";  
                        //                            tds += "</td>";  
                        //                            break;  
                        //                        case 7:  
                        //                            tds += "<td style='width:5%;' align='right' >";  
                        //                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandBus) + ".00</b>";  
                        //                            tds += "</td>";  
                        //                            break;  
                        //                        case 8:  
                        //                            tds += "<td style='width:5%;'align='right' >";  
                        //                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandDance) + ".00</b>";  
                        //                            tds += "</td>";  
                        //                            break;  

                        //                        case 9:  
                        //                            tds += "<td style='width:5%;'align='right' >";  
                        //                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandDance) + ".00</b>";  
                        //                            tds += "</td>";  
                        //                            break;  

                        //                        case 10:  
                        //                            tds += "<td style='width:5%;'align='right' >";  
                        //                            tds += "<b>" + Totalfee + ".00</b>";  
                        //                            tds += "</td>";  
                        //                            break;  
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
        function ShowmodaldialogueBox() {
            $.ajax({
                type: "POST",
                data: "{month: '" + $('#ddlmonth option:selected').val() + "'}",
                url: "PendingFeeReport.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                success: function () {
                    window.open('../reports/ReportViewer.aspx?FileName=AllFeePendingRegister.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                },
                error: function () {
                    $('#btndownload').attr('disabled', 'disabled');
                    $('#btnview').attr('disabled', 'disabled');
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
        function OnRadioClick() {
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#txtapplicant')[0].value = "YYY";
            deleteRow('autocompleteTable');
            $('#autocompleteTable').show();
        }
        function getdeatils() {
            window.location = 'Downloadfile.aspx/NormalExcelFilePendingALL?Heading=All Fee Pending Register&Name=FeePending';
        }
</script>

    <input type="hidden" id="hiddenBatchID" enableviewstate="true" />
   
    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
       Master Creation >>Other Pending Fee Report  </span>

        <div class="header" style="padding-left:1%; background-color: #060613; color: FloralWhite;">

         <div class="header" style="padding-left:0%;background-color:#060613">
                <table align="center" style="font-size: 16px;">
            <tr>
                <td id="g32"> <%--style="display:none;"--%>
                <a href="PendingFeeReport.aspx" > <input type="radio"  value="1" id="rbtmonth" class="inputRadio"
                    name="menu" onclick="window.open('PendingFeeReport.aspx','_self');" /> &nbsp;&nbsp;Pending Fees &nbsp;&nbsp;</a>&nbsp;&nbsp;
                </td>
                <td id="g33" ><%--style="display:none;"--%>
                <a href="OtherPendingFeeReport.aspx"><input type="radio" checked="checked" value="2"  id="rbtcomputer" class="inputRadio" 
                   name="menu" onclick="window.open('OtherPendingFeeReport.aspx','_self');" />&nbsp;&nbsp;Other Pending Fees</a>&nbsp;&nbsp;
               </td>
              
           </tr>
           </table>
            </div>
      
    </div>


        
    
    <div class="form">
        <table class="data-table" id="table1">
            <tr>
                <td align="right" class="Label" style="width: 43%">
                    Section
                </td>
                <td style="width: 236px">
                    <select id="ddlbatch" style="width: 134px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td id="txtbatch" align="left" colspan="2">
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 43%">
                    Standard
                </td>
                <td style="width: 236px">
                    <select id="ddlclass" style="width: 133px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td id="txtclass" align="left" colspan="2">
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 43%">
                    division
                </td>
                <td style="width: 236px">
                    <select id="ddldivision" style="width: 133px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td id="txtdivision" align="left" colspan="2">
                </td>
            </tr>
            <tr>
                <td align="right" class="Label" style="width: 43%">
                    Student Code
                </td>
                <td style="width: 236px">
                    <input id="txtapplicant"  onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="form-control input-sm" style="width: 133px" />
                </td>
                <td id="txtname" align="left" colspan="2">
                </td>
            </tr>
            <%--<tr id="trfee" style="display:none;">
                <td align="right" class="Label" style="width: 389px">
                    Fee Type
                </td>
                <td style="width: 236px">
                    <select class="form-control input-sm" id="ddlfeetype" style="width: 133px;">
                        <option value="0">SELECT</option>
                        <option value="20">ALL FEES</option>
                        <option value="9">TUITION</option>
                        <option value="3">COMPUTER</option>
                        <option value="4">TERM-II</option>
                        <option value="12">INSTALLMENT</option>
                        <option value="11">BUS</option>
                        <option value="10">DANCE</option>
                        <option value="13">EXAM</option>
                    </select>
                </td>
            </tr>--%>
            
            <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="fngetdata()" />
                    <input class="button" id="btnview" value="Display File" type="button" disabled="disabled"
                        onclick="ShowmodaldialogueBox();" />
                    <input class="button" id="btndownload" value="DownLoad File" type="button" onclick="getdeatils();"
                        disabled="disabled" />
                    <input type="button" value="Clear" class="button" id="btnclear" onclick="OnRadioClick();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        <div style="overflow: auto">
            <table id="autocompleteTable" class="data-table" style="width: 100%;">
                <tr>
                    <td style="width: 5%;">
                        <b>Sr No</b>
                    </td>
                    <td style="width: 19%;">
                        <b>Name</b>
                    </td>
                    <td style="width: 5%;">
                        <b>RN</b>
                    </td>
                    <td style="width: 5%;">
                        <b>Std</b>
                    </td>
                    <td style="width: 10%;">
                        <b>Other Type</b>
                    <
                    
                    <td style="width: 10%;">
                        <b>Total Other Fee Pending</b>
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>

