<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage/MasterPage.master" AutoEventWireup="true"
    CodeFile="SummaryReports.aspx.cs" Inherits="Reports_SummaryReports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $('#wait').hide();
            fngetbatchcode("4");
            $('#txtstartdate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });
            $('#txtendate').mask("99/99/9999", { placeholder: 'dd/mm/yyyy' });

            $("#txtstartdate")[0].value = fngetDate();
            $("#txtendate")[0].value = fngetDate();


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
            $('#txtstudent').bind('keyup', function (e) {
                if ($('#txtstudent')[0].value != "") {
                    if ($('#txtstudent')[0].value.length >= 1) {
                        //                        fngetStudentCode($('#txtstudent')[0].value);
                    }
                }
            });
        });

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

        function fngetdata() {
            deleteRow('searchnew');
            debugger;
            $.ajax({
                type: "POST",
                url: "SummaryReports.aspx/feedetails",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtendate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                contentType: "application/json;charset=utf-8",
                datatype: "json",
                success: function (msg) {
                    if (msg.d.length > 0) {
                        debugger;
                        $('#searchnew').show();
                        deleteRow('searchnew');
                        AddTableRow('#searchnew', msg);

                    }
                },
                error: function (msg) {
                    alert(msg.d);
                }
            });
        }

        function fngetsummary() { // btnsubmit
            //$('#btnsubmit').attr('disabled', 'disabled');
            $('#searchnew').empty();
            debugger;
            $('#wait').show();
            deleteRow('searchnew');
            $.ajax({
                type: "POST",
                url: "SummaryReports.aspx/summaryfeedetails",
                data: "{startdate:'" + $('#txtstartdate')[0].value + "',enddate:'" + $('#txtendate')[0].value + "',student:'" + $('#txtstudent')[0].value + "',batchcode:'" + $('#ddlbatch option:selected').text() + "',ClassID:'" + $('#ddlclass option:selected').val() + "',Division:'" + $('#ddldivision option:selected').text() + "'}",
                contentType: "application/json;charset=utf-8",
                datatype: "json",
                success: function (msg) {
                    debugger;
                    if (msg.d != null && msg.d != '404') {
                        $('#searchnew').empty();
                        $('#searchnew').show();
                        $('#searchnew').append(msg.d);
                        $('#wait').hide();
                    }
                    else {
                        jAlert('Record Not Found', 'Information Message', function (r) {
                            $('#wait').hide();
                        });
                    }
                },
                error: function (msg) {
                    alert(msg.d);
                    $('#wait').hide();
                }
            });
        }


        //search Table



        function AddTableRow(jQtable, msg) {
            debugger

            var table = document.getElementById(jQtable.replace('#', ''));
            jQtable = $(jQtable);

            for (var z = 0; z < msg.d.length; z++) {
                var count = table.rows.length;
                jQtable.each(function () {
                    var $table = $(this);
                    var n = $('tr:last td', this).length + 1;
                    var tds;

                    if (msg.d[z].BranchName == "True") {
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'  style='color:red;'>";
                        else
                            tds = "<tr class='even'  style='color:red;'>";
                    }
                    else {
                        if (((count) % 2) === 0)
                            tds = "<tr class='odd'>";
                        else
                            tds = "<tr class='even'>";
                    }
                    for (var i = 0; i < n; i++) {
                        debugger;
                        switch (i) {
                            case 0:
                                tds += "<td style='width:2%;'align='center'>";
                                tds += count;
                                tds += "</td>";
                                break;
                            //						case 1:                           
                            //							tds += "<td style='width:2%;'align='center' >";                           
                            //							tds += msg.d[z].ReceiptNo;                           
                            //							tds += "</td>";                           
                            //							break;                           
                            case 1:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].Date;
                                tds += "</td>";
                                break;
                            case 2:
                                if (msg.d[z].BranchName == "True") {
                                    tds += "<td style='width:15%; text-transform: uppercase;'align='left' >";
                                    tds += msg.d[z].Name + " (Cancelled)";
                                    tds += "</td>";
                                }
                                else {
                                    tds += "<td style='width:15%; text-transform: uppercase;'align='left' >";
                                    tds += msg.d[z].Name;
                                    tds += "</td>";
                                }
                                break;
                            case 3:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].strClass;
                                tds += "</td>";
                                break;
                            case 4:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].StudentCode;
                                tds += "</td>";
                                break;
                            case 5:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].gr_number;
                                tds += "</td>";
                                break;
                            case 6:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].GrandAdmission + ".00";
                                tds += "</td>";
                                break;
                            case 7:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].GrandTuition + ".00";
                                tds += "</td>";
                                break;
                            case 8:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].ElectronicFee + ".00";
                                tds += "</td>";
                                break;
                            case 9:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += msg.d[z].GrandTermII + ".00";
                                tds += "</td>";
                                break;
                            case 10:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].GrandComputer + ".00";
                                tds += "</td>";
                                break;
                            case 11:
                                tds += "<td style='width:3%;'align='center' >";
                                tds += msg.d[z].GrandExam + ".00";
                                tds += "</td>";
                                break;
                            case 12:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += msg.d[z].GrandUniform + ".00";
                                tds += "</td>";
                                break;
                            //                        case 5:                         
                            //                            tds += "<td style='width:2%;'align='right' >";                         
                            //                            tds += msg.d[z].Bus;                         
                            //                            tds += "</td>";                         
                            //                            break;                         
                            case 13:
                                tds += "<td style='width:10%;'align='center' >";
                                tds += msg.d[z].GrandBook + ".00"; //uniform
                                tds += "</td>";
                                break;
                            case 14:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += msg.d[z].Grandsport + ".00";
                                tds += "</td>";
                                break;
                            case 15:
                                tds += "<td style='width:5%;'align='center' >";
                                tds += msg.d[z].GrandDance + ".00";
                                tds += "</td>";
                                break;
                            case 16:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += msg.d[z].GrandBus + ".00";  //installment
                                tds += "</td>";
                                break;

                            case 17:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += msg.d[z].OtherFee + ".00";
                                tds += "</td>";
                                break;

                            case 18:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += msg.d[z].GrandAdditionalFee + ".00";
                                tds += "</td>";
                                break;
                            case 19:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += msg.d[z].LateFee + ".00";
                                tds += "</td>";
                                break;
                            case 20:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += msg.d[z].GrandUniforms + ".00";
                                tds += "</td>";
                                break;
                            //                            case 19:      
                            //                                tds += "<td style='width:2%;'align='center' >";      
                            //                                tds += msg.d[z].Schoolfund + ".00";      
                            //                                tds += "</td>";      
                            //                                break;      
                            //                            case 20:      
                            //                                tds += "<td style='width:2%;'align='center' >";      
                            //                                tds += msg.d[z].Charitablefee + ".00";      
                            //                                tds += "</td>";      
                            //                                break;      
                            //                            case 21:      
                            //                                tds += "<td style='width:2%;'align='center' >";      
                            //                                tds += msg.d[z].NEWAmount + ".00";      
                            //                                tds += "</td>";      
                            //                                break;       
                            case 21:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += msg.d[z].UniformFee2 + ".00";
                                tds += "</td>";
                                break;
                            case 22:
                                tds += "<td style='width:2%;'align='center' >";
                                tds += msg.d[z].GrandTotalFee + ".00";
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
                    debugger;
                    switch (i) {
                        case 0:
                            tds += "<td colspan='6' align='center'><b>TOTAL</b>";
                            tds += "</td>";
                            break;

                        case 1:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].AdmissionFee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 2:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].monthfee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 3:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].TermFee1) + ".00</b>";
                            tds += "</td>";
                            break;

                        case 4:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].TermFee2) + ".00</b>";
                            tds += "</td>";
                            break;

                        case 5:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].ComputerFee) + ".00</b>";
                            tds += "</td>";
                            break;

                        case 6:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].ExamFee) + ".00</b>";
                            tds += "</td>";
                            break;

                        case 7:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandTermI) + ".00</b>";
                            tds += "</td>";
                            break;


                        case 8:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].bookfees) + ".00</b>";
                            tds += "</td>";
                            break;

                        case 9:
                            tds += "<td style='width:5%;'align='Center' >";
                            // tds += "<b>" + (msg.d[msg.d.length - 1].GrandOther) + ".00</b>";
                            tds += "<b>" + (msg.d[msg.d.length - 1].InstallmentFee) + ".00</b>";
                            tds += "</td>";
                            break;

                        case 10:
                            tds += "<td style='width:5%;'align='Center' >";
                           
                            tds += "<b>" + (msg.d[msg.d.length - 1].dancefee) + ".00</b>";
                            tds += "</td>";
                            break;

                        case 11:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].Busfee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 12:
                            tds += "<td style='width:5%;'align='Center' >";
                         
                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandOther) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 13:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].AdditionalFee) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 14:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].PaidFeeNEW) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 15:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].StuGender) + ".00</b>";
                            tds += "</td>";
                            break;
//                        case 16:
//                            tds += "<td style='width:5%;'align='Center' >";
//                            tds += "<b>" + (msg.d[msg.d.length - 1].RenewAmount) + ".00</b>";
//                            tds += "</td>";
//                            break;
//                        case 17:
//                            tds += "<td style='width:5%;'align='Center' >";
//                            tds += "<b>" + (msg.d[msg.d.length - 1].GrandMaterialCharge) + ".00</b>";
//                            tds += "</td>";
//                            break;
                        case 16:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].UniformFee2) + ".00</b>";
                            tds += "</td>";
                            break;
                        case 17:
                            tds += "<td style='width:5%;'align='Center' >";
                            tds += "<b>" + (msg.d[msg.d.length - 1].TotalFee) + ".00</b>";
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



        function showdownload() {

            $('#wait').show();
            debugger;
            window.location = 'SummaryReports.aspx?Heading=Summary Reports&Name=Summery Report';

            $('#wait').hide();
        }
        function ShowmodaldialogueBox() {
            debugger;
            $.ajax({
                type: "POST",
                url: "SummaryReports.aspx/ViewFile",
                contentType: "application/json;charset=utf-8",
                datatype: "json",
                success: function () {
                    window.open('ReportViewer.aspx?filename=SummaryReports.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');

                },
                error: function () {
                }

            });
        }

        function ShowmodalsummaryBox() {
            $('#wait').show();
            debugger;
            $.ajax({
                type: "POST",
                url: "SummaryReports.aspx/SummerViewFile",
                contentType: "application/json;charset=utf-8",
                datatype: "json",
                success: function () {
                    window.open('ReportViewer.aspx?filename=SummaryReports.html', null, 'status:no;dialogWidth:1024px;dialogHeight:700px;dialogHide:true;help:no;scroll:yes');
                    $('#wait').hide();
                },
                error: function () {
                    $('#wait').hide();
                }

            });
        }
        function fnclear() {
            $('#txtstartdate')[0].value = "";
            $('#txtendate')[0].value = "";
            $('#ddlbatch').val("0");
            $('#ddlclass').val("0");
            $('#ddldivision').val("0");
            $('#txtstudent')[0].value = "";
        }


   



    </script>
<%--    <span style="color: maroon; font-family: Book Antiqua; font-size: medium;" id="SpanTitle">
         Reports >> Summary Reports</span>--%>
        <%-- Reports >> Fee Chart Reports</span>--%>
    <div class="form">
        <table class="data-table" style="width: 100%" id="table1">
            <%--<tr>
     <td align="right" class="Label" style="width: 359px">
     Batch&nbsp;&nbsp; 
     </td>
     <td class="modal-lg" style="width: 919px">
      <select id="ddlbatch" style="width: 140px;" name="D1">
               <option value="0">Select</option>        
                    </select></td>
  </tr>
  <tr>
  <td align="right" class="Label" style="width:359px">
   Standard&nbsp;&nbsp;
  </td>
  <td class="modal-lg" style="width: 919px">
  <select id="ddlclass" style="width:140px;">
  <option value="0">Select</option>
  </select>
  </td>
  </tr>
  <tr>
  <td align="right" class="Label" style="width:359px">
  Division&nbsp;&nbsp;

  </td>
  <td class="modal-lg" style="width: 919px">
  <select id="ddldivision" style="width:140px";>
  <option value="0">Select</option>
  </select>
  </td>
   </tr>
   <tr>
  <td align="right" class="Label" style="width:359px">
   Student Code&nbsp;&nbsp;
   </td>
   <td class="modal-lg" style="width: 919px">
  <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY" class="inputText" style="width: 140px"/>
  
   </td>
    <td id="txtname" align="left" colspan="2" style="height: 31px"></td>
   </tr>--%>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Start Date
                </td>
                <td style="width: 10%;">
                    <input id="txtstartdate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 145px">
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    End Date
                </td>
                <td align="left">
                    <input id="txtendate" onfocus="DoFocus(this);" onblur="DoBlur(this);" class="form-control input-sm"
                        style="width: 145px">
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Section
                </td>
                <td style="width: 10%;">
                    <select id="ddlbatch" style="width: 145px;" name="D1" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    Standard
                </td>
                <td align="left">
                    <select id="ddlclass" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
            </tr>
            <tr>
                <td class="Label" align="right" style="width: 30%;">
                    Division
                </td>
                <td style="width: 10%;">
                    <select id="ddldivision" style="width: 145px;" class="form-control input-sm">
                        <option value="0">Select</option>
                    </select>
                </td>
                <td class="Label" align="right" style="width: 20%;">
                    Student Code
                </td>
                <td align="left">
                    <input id="txtstudent" onfocus="DoFocus(this);" onblur="DoBlur(this);" value="YYY"
                        class="form-control input-sm" style="width: 145px" />
                </td>
            </tr>
            <tr>
                <td colspan="9" align="center">
                    <input type="button" value="Submit" class="button" id="btnsubmit" onclick="fngetsummary()" />
                    <input class="button" id="btnview" value="Display" type="button" onclick="ShowmodalsummaryBox();" />
                    <input class="button" id="btndownload" value="Excel" type="button" onclick="showdownload();" />
                   <%-- <input type="button" value="Clear" class="button" id="btnclear" onclick="window.location='../Reports/SummaryReports.aspx'" />--%>
                     <input type="button" value="Clear" class="button" id="btnclear" onclick="location.reload();" />
                    <input class="button" id="btnexit" value="Exit" type="button" onclick="window.location='../Home/HomeDashboard'" />
                </td>
            </tr>
        </table>
        
        <div style="font-size: small; width: auto; height: auto; overflow: scroll;">
        <table id="searchnew" class="data-table" style="width: 105%;display:none;">
            <tr style=" font-weight:bold;">
                <td align='center' style="color: blue;">
                    Sr.No
                </td>
                <td align='center' style="color: blue;">
                    Date
                </td>
                <td align='center' style="color: blue;">
                    Name
                </td>
                <td align='center' style="color: blue;">
                    Standard/Div
                </td>
                <td align='center' style="color: blue;">
                    Student Code
                </td>
                <td align='center' style="color: blue;">
                    GR No
                </td>
                <%--<td>
  Name
  </td>--%>
                <td align='center' style="color: blue;">
                    Admission
                </td>
                <td align='center' style="color: blue;">
                    Tuition
                </td>
                <td align='center' style="color: blue;">
                    Term-I
                </td>
                <td align='center' style="color: blue;">
                    Term-II
                </td>
                <td align='center' style="color: blue;">
                    Computer
                </td>
                <%--<td align='center'>
                    ID Card
                </td>--%>
                <td align='center' style="color: blue;">
                    Exam
                </td>
                <%--<td>
  Bus
  </td>--%>
                <td align='center' style="color: blue;">
                    Uniform
                </td>
                <td align='center' style="color: blue;">
                    Books
                </td>
                <td align='center' style='display:none;color: blue;'>
                    Miscellaneous
                </td>
                <td align='center' style="color: blue;">
                    Installment
                </td>
                <td align='center' style="color: blue;">
                   Day Boarding 
                </td>
                <td align='center' style="color: blue;">
                    Bus
                </td>
                 <td align='center' style="color: blue;">
                    Other
                </td>
                <td align='center' style="color: blue;">
                    Miscellaneous
                </td>
                <td align='center' style="color: blue;">
                    LateFee
                </td>
                <td align='center' style="color: blue;">
                    ChequeBounce
                </td>
                <%--<td align='center'>
                    Smart
                </td>
                <td align='center'>
                    Lab
                </td>--%>
                <td align='center' style="color: blue;">
                    Total Paid
                </td>
                <td align='center' style="color: blue;">
                    Total
                </td>
            </tr>
        </table>
        </div>
    </div>

     <div align="center" id="wait" style="display: none;"> 
           <div id="ChaleKy" style="width: 100vw;height: 100vh;position: fixed;top: 0px;left: 0px;z-index: 1000;display: flex;justify-content: center;align-items: center;background-color: rgba(0, 0, 0, 0.5);">
        <img src="../img/loader.gif" style="width: 80px; height: 80px;"></div>  
        </div>
</asp:Content>
